using System;
using System.IO;
using UnityEngine;

namespace NeneshAdventure.Cutscenes
{
    /// <summary>
    /// Synthesizes the deterministic 87.00-second instrumental music & environmental SFX backing track
    /// for C1 (Initial Cutscene). Contains ZERO voices so external narrator and character voice recordings
    /// drop cleanly onto the exact cue windows. Also exports 16-bit PCM WAV for frame-accurate MP4 muxing.
    /// </summary>
    public static class CutsceneBackingAudio
    {
        public const int SampleRate = 44100;
        public const float TotalSeconds = 87.0f;

        static AudioClip _cachedClip;

        public static AudioClip GetOrCreateBackingClip()
        {
            if (_cachedClip != null) return _cachedClip;
            float[] samples = SynthesizeMonoSamples();
            _cachedClip = AudioClip.Create("C1_IntroBackingTrack_NoVoices", samples.Length, 1, SampleRate, false);
            _cachedClip.SetData(samples, 0);
            return _cachedClip;
        }

        public static void WriteWavFile(string filePath)
        {
            float[] samples = SynthesizeMonoSamples();
            Directory.CreateDirectory(Path.GetDirectoryName(filePath) ?? ".");
            using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
            using (var bw = new BinaryWriter(fs))
            {
                int dataBytes = samples.Length * 2;
                bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + dataBytes);
                bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                bw.Write(16);
                bw.Write((short)1); // PCM
                bw.Write((short)1); // Mono
                bw.Write(SampleRate);
                bw.Write(SampleRate * 2);
                bw.Write((short)2);
                bw.Write((short)16);
                bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                bw.Write(dataBytes);
                for (int i = 0; i < samples.Length; i++)
                {
                    float clamped = Mathf.Clamp(samples[i], -0.98f, 0.98f);
                    short pcm = (short)Mathf.RoundToInt(clamped * 32767f);
                    bw.Write(pcm);
                }
            }
        }

        public static float[] SynthesizeMonoSamples()
        {
            int total = Mathf.CeilToInt(SampleRate * TotalSeconds);
            var buf = new float[total];
            var rng = new System.Random(193006);

            // Pastoral medieval scale (C major / G mixolydian) for Shots 1-4a (0..37.5s)
            float[] pastoralMelody = {
                523.25f, 587.33f, 659.25f, 783.99f, 659.25f, 587.33f, 523.25f, 392.00f,
                440.00f, 523.25f, 587.33f, 659.25f, 587.33f, 523.25f, 493.88f, 392.00f
            };
            float[] pastoralBass = { 130.81f, 196.00f, 146.83f, 196.00f, 110.00f, 164.81f, 146.83f, 196.00f };

            // Hi-Fi Rush energetic raid riff (D minor / A phrygian) for Shots 6-8 (53..84s)
            float[] raidRiff = {
                146.83f, 146.83f, 174.61f, 196.00f, 220.00f, 196.00f, 174.61f, 164.81f,
                146.83f, 146.83f, 220.00f, 233.08f, 220.00f, 196.00f, 174.61f, 130.81f
            };

            float lpNoise = 0f;

            for (int i = 0; i < total; i++)
            {
                float t = i / (float)SampleRate;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lpNoise = lpNoise * 0.93f + white * 0.07f;

                float music = 0f;
                float sfx = 0f;

                // --- ACT 1: Peaceful Valley, Village, Nenesh & Sicse Chase (0.0 .. 37.5s) ---
                if (t < 37.5f)
                {
                    float beatDur = t < 25.2f ? 0.48f : 0.30f; // Speeds up playfully when Sicse chases chicken!
                    int step = Mathf.FloorToInt(t / beatDur);
                    float lt = t - step * beatDur;
                    float fMel = pastoralMelody[step % pastoralMelody.Length];
                    float fBass = pastoralBass[(step / 2) % pastoralBass.Length];

                    float pluckEnv = Mathf.Min(lt / 0.012f, 1f) * Mathf.Exp(-lt * 5.2f);
                    float lute = (Mathf.Sin(2f * Mathf.PI * fMel * t) + 0.35f * Mathf.Sin(4f * Mathf.PI * fMel * t)) * pluckEnv;
                    float bassEnv = Mathf.Min(lt / 0.015f, 1f) * Mathf.Exp(-lt * 3.8f);
                    float bass = Triangle(t * fBass) * bassEnv * 0.55f;
                    music = (lute * 0.16f + bass * 0.14f);

                    // Subtle breeze & birds in Shot 1 (0..9s)
                    if (t < 8.8f)
                    {
                        float chirpGate = Mathf.Max(0f, Mathf.Sin(t * 2.3f) * Mathf.Sin(t * 7.1f));
                        if (chirpGate > 0.72f)
                            sfx += Mathf.Sin(2f * Mathf.PI * (1900f + 450f * Mathf.Sin(t * 38f)) * t) * 0.03f;
                    }
                }
                // --- ACT 1B: Ominous Forest Shadows (37.5 .. 42.85s) ---
                else if (t < 42.85f)
                {
                    float fade = Mathf.Clamp01((42.85f - t) / 0.35f);
                    float trem = 0.65f + 0.35f * Mathf.Sin(t * 28f);
                    float drone = (Saw(t * 73.42f) * 0.4f + Saw(t * 110.0f) * 0.35f + Mathf.Sin(2f * Mathf.PI * 155.56f * t) * 0.4f);
                    music = drone * trem * 0.11f * fade;
                }
                // --- ACT 2A: Quiet Village Contrast -> Catapult Impact -> Woman Alert (43.0 .. 53.0s) ---
                else if (t >= 43.0f && t < 53.0f)
                {
                    if (t < 44.38f)
                    {
                        // Calm pastoral echo right before boulder hits
                        music = Mathf.Sin(2f * Mathf.PI * 523.25f * t) * Mathf.Exp(-(t - 43.0f) * 1.8f) * 0.07f;
                    }
                    else if (t >= 45.8f)
                    {
                        // Tense pulsing low timpani under Woman's scream window (ducked clean for voice!)
                        float bt = (t - 45.8f) % 0.55f;
                        float env = Mathf.Min(bt / 0.01f, 1f) * Mathf.Exp(-bt * 6.5f);
                        music = Mathf.Sin(2f * Mathf.PI * 82.4f * bt) * env * 0.12f;
                    }
                }
                // --- ACT 2B: Hi-Fi Rush Raid Groove + Sack Struggle + Hero Sprint (53.0 .. 84.0s) ---
                else if (t >= 53.0f && t < 84.0f)
                {
                    // Pause groove briefly at 72.2..73.8s when Sicse sees Nenesh and lowers her guard!
                    bool tenderPause = t >= 72.2f && t < 73.8f;
                    if (tenderPause)
                    {
                        float pt = t - 72.2f;
                        music = Mathf.Sin(2f * Mathf.PI * 587.33f * pt) * Mathf.Exp(-pt * 2.2f) * 0.10f;
                    }
                    else
                    {
                        float stepDur = t >= 81.2f ? 0.18f : 0.22f; // Accelerates on final charge!
                        int step = Mathf.FloorToInt((t - 53.0f) / stepDur);
                        float lt = (t - 53.0f) - step * stepDur;
                        float fRiff = raidRiff[step % raidRiff.Length];
                        if (t >= 78.0f) fRiff *= 1.3348f; // Lift up a fourth for heroic determination in Shot 8!

                        float riffEnv = Mathf.Min(lt / 0.008f, 1f) * Mathf.Exp(-lt * 6.5f);
                        float guitar = Mathf.Clamp(Saw(t * fRiff) * 1.8f, -1f, 1f) * riffEnv * 0.14f;

                        // Kick on even steps, crisp snare on odd steps
                        float drum = 0f;
                        if (step % 2 == 0)
                        {
                            float kEnv = Mathf.Exp(-lt * 18f);
                            drum = Mathf.Sin(2f * Mathf.PI * (115f * Mathf.Exp(-lt * 12f) + 48f) * lt) * kEnv * 0.24f;
                        }
                        else
                        {
                            float sEnv = Mathf.Exp(-lt * 22f);
                            drum = (white * 0.65f + Mathf.Sin(2f * Mathf.PI * 185f * lt) * 0.35f) * sEnv * 0.16f;
                        }
                        music = guitar + drum;
                    }

                    // Gentle fire crackle bed from 55s onward
                    if (t >= 55.0f)
                        sfx += lpNoise * 0.035f;
                }
                // --- FREEZE-FRAME FINAL CHORD (84.0 .. 87.0s) ---
                else if (t >= 84.0f)
                {
                    float ft = t - 84.0f;
                    float env = Mathf.Min(ft / 0.008f, 1f) * Mathf.Exp(-ft * 1.35f);
                    float[] chord = { 146.83f, 220.00f, 293.66f, 369.99f, 440.00f, 587.33f };
                    float sum = 0f;
                    for (int c = 0; c < chord.Length; c++)
                        sum += Triangle(t * chord[c]) / chord.Length;
                    float crash = white * Mathf.Exp(-ft * 5.5f) * 0.18f;
                    music = sum * env * 0.42f + crash;
                }

                // --- KEY DETERMINISTIC FOLEY / SFX CUES ---
                // Carpentry hammer taps in Shot 2 & 3b
                foreach (float ht in new[] { 10.6f, 12.2f, 13.8f, 15.4f, 22.4f, 23.6f })
                    sfx += WoodTap(t - ht) * 0.16f;

                // Comedic slip + thud when Sicse trips in Shot 4 (33.55s) + bush rustle (34.4s)
                if (t >= 33.45f && t <= 34.35f)
                {
                    float st = t - 33.45f;
                    if (st < 0.32f)
                        sfx += Mathf.Sin(2f * Mathf.PI * (420f + st * 1400f) * st) * 0.16f;
                    else
                        sfx += ImpactBoom(st - 0.32f, 95f, 9f, lpNoise) * 0.32f;
                }
                if (t >= 34.3f && t <= 35.1f)
                    sfx += white * Mathf.Exp(-(t - 34.3f) * 5f) * 0.11f;

                // Sack snatch whoosh at 41.4s
                if (t >= 41.3f && t <= 42.0f)
                    sfx += lpNoise * Mathf.Sin(((t - 41.3f) / 0.7f) * Mathf.PI) * 0.25f;

                // Incoming boulder whistle (43.85..44.40s) + MASSIVE BOULDER CRASH (44.40s)
                if (t >= 43.85f && t < 44.40f)
                {
                    float wt = (t - 43.85f) / 0.55f;
                    sfx += Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(980f, 260f, wt) * t) * wt * 0.18f;
                }
                if (t >= 44.40f && t <= 46.50f)
                    sfx += ImpactBoom(t - 44.40f, 62f, 2.2f, lpNoise) * 0.68f;

                // Sword clashes in Shot 6
                foreach (float ct in new[] { 55.2f, 57.6f, 60.1f, 62.3f })
                    sfx += MetalClash(t - ct, white) * 0.22f;

                // Nenesh '!' discovery sting at 66.1s
                if (t >= 66.1f && t <= 66.6f)
                {
                    float dt = t - 66.1f;
                    sfx += Triangle(t * 880f) * Mathf.Exp(-dt * 9f) * 0.22f;
                }

                // Raider shove + rope tie zip at 74.0s & 74.8s
                sfx += ImpactBoom(t - 74.0f, 110f, 10f, lpNoise) * 0.26f;
                if (t >= 74.75f && t <= 75.25f)
                {
                    float rt = t - 74.75f;
                    sfx += Mathf.Sin(2f * Mathf.PI * (320f + rt * 950f) * rt) * Mathf.Exp(-rt * 5f) * 0.18f;
                }

                // Nenesh grabs Barrel Lid (79.3s) & Stick (80.2s)
                sfx += WoodTap(t - 79.3f) * 0.34f;
                sfx += WoodTap(t - 80.2f) * 0.34f;

                // Duck music smoothly during Narrator & Voice Windows so external voices sit crystal-clear!
                float voiceDuck = IsInsideVoiceWindow(t) ? 0.52f : 1.0f;
                buf[i] = Mathf.Clamp(music * voiceDuck + sfx, -0.95f, 0.95f);
            }

            // Clean fade-in / fade-out
            int edge = SampleRate / 20;
            for (int i = 0; i < edge; i++)
            {
                float g = i / (float)edge;
                buf[i] *= g;
                buf[buf.Length - 1 - i] *= g;
            }
            return buf;
        }

        static bool IsInsideVoiceWindow(float t)
        {
            return (t >= 0.8f && t <= 8.4f)     // Narrator Block 1 (Valley)
                || (t >= 9.6f && t <= 17.4f)    // Narrator Block 2 (Village life)
                || (t >= 18.6f && t <= 29.4f)   // Narrator Block 3 (Nenesh & Sicse)
                || (t >= 37.0f && t <= 42.8f)   // Narrator Block 4 (Shadow capture)
                || (t >= 47.6f && t <= 52.4f)   // Woman Scream / Alert
                || (t >= 64.8f && t <= 73.6f);  // Nenesh / Sicse / Raider reaction window
        }

        static float Triangle(float phase) => 2f * Mathf.Abs(2f * (phase - Mathf.Floor(phase)) - 1f) - 1f;
        static float Saw(float phase) => 2f * (phase - Mathf.Floor(phase)) - 1f;

        static float WoodTap(float dt)
        {
            if (dt < 0f || dt > 0.16f) return 0f;
            return Mathf.Sin(2f * Mathf.PI * 310f * dt) * Mathf.Exp(-dt * 34f);
        }

        static float MetalClash(float dt, float white)
        {
            if (dt < 0f || dt > 0.32f) return 0f;
            float ring = Mathf.Sin(2f * Mathf.PI * 1480f * dt) + 0.6f * Mathf.Sin(2f * Mathf.PI * 2210f * dt);
            return (ring * 0.45f + white * 0.55f) * Mathf.Exp(-dt * 14f);
        }

        static float ImpactBoom(float dt, float subFreq, float decay, float lpNoise)
        {
            if (dt < 0f || dt > 2.2f) return 0f;
            float env = Mathf.Min(dt / 0.008f, 1f) * Mathf.Exp(-dt * decay);
            float sub = Mathf.Sin(2f * Mathf.PI * subFreq * Mathf.Exp(-dt * 1.6f) * dt);
            return (lpNoise * 1.5f + sub * 0.65f) * env;
        }
    }
}
