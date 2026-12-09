using UnityEngine;

namespace NeneshAdventure.Core
{
    /// <summary>
    /// Procedural PCM audio placeholders for the 10s cutscene & UI shell (never silent).
    /// </summary>
    public static class SynthesizedSfx
    {
        const int SampleRate = 44100;

        public static AudioClip CreateMorningJingle(float duration = 3.2f)
        {
            int count = Mathf.CeilToInt(SampleRate * duration);
            var data = new float[count];
            float[] notes = { 523.25f, 659.25f, 783.99f, 880f, 783.99f, 659.25f, 587.33f, 523.25f };
            float step = duration / notes.Length;

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                int idx = Mathf.Min(Mathf.FloorToInt(t / step), notes.Length - 1);
                float lt = t - idx * step;
                float f = notes[idx];
                float env = Mathf.Min(lt / 0.015f, 1f) * Mathf.Exp(-lt * 4.5f);
                float tri = 2f * Mathf.Abs(2f * ((lt * f) % 1f) - 1f) - 1f;
                data[i] = tri * env * 0.22f;
            }

            ApplyEdgeFade(data, 0.005f);
            var clip = AudioClip.Create("MorningJingle", count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateGoatBleat(float baseFreq = 360f, float duration = 0.42f)
        {
            int count = Mathf.CeilToInt(SampleRate * duration);
            var data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float vib = 1f + 0.08f * Mathf.Sin(2f * Mathf.PI * 24f * t);
                float env = Mathf.Min(t / 0.02f, 1f) * Mathf.Exp(-t * 3.5f);
                float s = Mathf.Sin(2f * Mathf.PI * baseFreq * vib * t)
                        + 0.35f * Mathf.Sin(2f * Mathf.PI * baseFreq * 2f * vib * t);
                data[i] = s * env * 0.24f;
            }
            ApplyEdgeFade(data, 0.005f);
            var clip = AudioClip.Create("GoatBleat", count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateThunderBoom(float duration = 1.1f)
        {
            int count = Mathf.CeilToInt(SampleRate * duration);
            var data = new float[count];
            var rng = new System.Random(1930);
            float lp = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = lp * 0.94f + white * 0.06f;
                float sub = Mathf.Sin(2f * Mathf.PI * 75f * Mathf.Exp(-t * 2f) * t);
                float env = Mathf.Min(t / 0.01f, 1f) * Mathf.Exp(-t * 2.8f);
                data[i] = (lp * 1.6f + sub * 0.4f) * env * 0.5f;
            }
            ApplyEdgeFade(data, 0.005f);
            var clip = AudioClip.Create("ThunderBoom", count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateMilestoneSting(float duration = 0.95f)
        {
            int count = Mathf.CeilToInt(SampleRate * duration);
            var data = new float[count];
            float[] freqs = { 261.63f, 523.25f, 659.25f, 783.99f };
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Min(t / 0.01f, 1f) * Mathf.Exp(-t * 2.4f);
                float sum = 0f;
                foreach (float f in freqs)
                    sum += Mathf.Sign(Mathf.Sin(2f * Mathf.PI * f * t)) * 0.25f;
                data[i] = sum * env * 0.28f;
            }
            ApplyEdgeFade(data, 0.005f);
            var clip = AudioClip.Create("MilestoneSting", count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static void ApplyEdgeFade(float[] data, float seconds)
        {
            int fade = Mathf.Min(Mathf.CeilToInt(SampleRate * seconds), data.Length / 4);
            for (int i = 0; i < fade; i++)
            {
                float g = i / (float)fade;
                data[i] *= g;
                data[data.Length - 1 - i] *= g;
            }
        }
    }
}
