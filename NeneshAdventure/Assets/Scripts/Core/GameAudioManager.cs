using System.Collections.Generic;
using UnityEngine;

namespace NeneshAdventure.Core
{
    public enum SfxKind
    {
        Jump,
        DoubleJump,
        Dash,
        AttackSwing,
        HitEnemy,
        Block,
        Parry,
        Hurt,
        EnemySmokeDeath,
        Pickup,
        Checkpoint,
        MineHit,
        WolfHowl,
        BossSlam,
        UiClick,
        Victory,
        Defeat
    }

    /// <summary>
    /// Procedural 8-bit/medieval PCM audio engine extending SynthesizedSfx so every action,
    /// menu interaction, boss cue, and ambient loop plays cleanly with volume control.
    /// </summary>
    public class GameAudioManager : MonoBehaviour
    {
        const int SampleRate = 44100;
        static GameAudioManager _instance;
        public static GameAudioManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindAnyObjectByType<GameAudioManager>();
                    if (_instance == null)
                    {
                        var go = new GameObject("GameAudioManager");
                        _instance = go.AddComponent<GameAudioManager>();
                    }
                }
                return _instance;
            }
        }

        AudioSource _bgmSource;
        AudioSource _sfxSource;
        readonly Dictionary<SfxKind, AudioClip> _sfxClips = new Dictionary<SfxKind, AudioClip>();
        AudioClip _menuLoop;
        AudioClip _forestLoop;
        AudioClip _bossLoop;
        string _currentMusicTag = string.Empty;

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);

            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.playOnAwake = false;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;

            BuildAllClips();
            SyncVolumes();
            GameSessionState.Instance.OnAudioSettingsChanged += SyncVolumes;
        }

        void OnDestroy()
        {
            if (_instance == this && GameSessionState.HasInstance)
            {
                var s = GameSessionState.Instance;
                if (s != null) s.OnAudioSettingsChanged -= SyncVolumes;
            }
        }

        public void SyncVolumes()
        {
            var s = GameSessionState.Instance;
            if (_bgmSource != null) _bgmSource.volume = s.MasterVolume * s.MusicVolume * 0.42f;
            if (_sfxSource != null) _sfxSource.volume = s.MasterVolume * s.SfxVolume;
        }

        public void PlaySfx(SfxKind kind, float pitchJitter = 0.05f)
        {
            if (_sfxSource == null || !_sfxClips.TryGetValue(kind, out var clip) || clip == null) return;
            SyncVolumes();
            _sfxSource.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
            _sfxSource.PlayOneShot(clip);
        }

        public void PlayMusic(string trackTag)
        {
            if (_bgmSource == null || _currentMusicTag == trackTag) return;
            _currentMusicTag = trackTag;
            AudioClip target = trackTag switch
            {
                "menu" => _menuLoop,
                "forest" => _forestLoop,
                "boss" => _bossLoop,
                _ => null
            };
            if (target == null)
            {
                _bgmSource.Stop();
                return;
            }
            _bgmSource.clip = target;
            SyncVolumes();
            _bgmSource.Play();
        }

        public void StopMusic()
        {
            _currentMusicTag = string.Empty;
            if (_bgmSource != null) _bgmSource.Stop();
        }

        void BuildAllClips()
        {
            _sfxClips[SfxKind.Jump] = MakeSweep("Sfx_Jump", 0.14f, 220f, 520f, 0.28f, true);
            _sfxClips[SfxKind.DoubleJump] = MakeSweep("Sfx_DoubleJump", 0.16f, 340f, 760f, 0.26f, true);
            _sfxClips[SfxKind.Dash] = MakeNoiseWhoosh("Sfx_Dash", 0.16f, 0.30f);
            _sfxClips[SfxKind.AttackSwing] = MakeNoiseWhoosh("Sfx_Swing", 0.11f, 0.25f);
            _sfxClips[SfxKind.HitEnemy] = MakeSweep("Sfx_Hit", 0.10f, 180f, 75f, 0.36f, false);
            _sfxClips[SfxKind.Block] = MakeSweep("Sfx_Block", 0.12f, 260f, 150f, 0.32f, true);
            _sfxClips[SfxKind.Parry] = MakeChord("Sfx_Parry", 0.28f, new[] { 880f, 1318.5f, 1760f }, 0.34f);
            _sfxClips[SfxKind.Hurt] = MakeSweep("Sfx_Hurt", 0.20f, 210f, 80f, 0.38f, false);
            _sfxClips[SfxKind.EnemySmokeDeath] = MakeNoiseWhoosh("Sfx_SmokeDeath", 0.25f, 0.28f);
            _sfxClips[SfxKind.Pickup] = MakeChord("Sfx_Pickup", 0.15f, new[] { 659.25f, 987.77f }, 0.22f);
            _sfxClips[SfxKind.Checkpoint] = SynthesizedSfx.CreateMorningJingle(0.95f);
            _sfxClips[SfxKind.MineHit] = MakeChord("Sfx_Mine", 0.12f, new[] { 1046.5f, 1567.98f }, 0.26f);
            _sfxClips[SfxKind.WolfHowl] = MakeSweep("Sfx_WolfHowl", 0.65f, 260f, 430f, 0.34f, false);
            _sfxClips[SfxKind.BossSlam] = SynthesizedSfx.CreateThunderBoom(0.45f);
            _sfxClips[SfxKind.UiClick] = MakeSweep("Sfx_Click", 0.06f, 520f, 740f, 0.18f, true);
            _sfxClips[SfxKind.Victory] = SynthesizedSfx.CreateMilestoneSting(1.1f);
            _sfxClips[SfxKind.Defeat] = MakeSweep("Sfx_Defeat", 0.75f, 280f, 95f, 0.32f, false);

            _menuLoop = MakeFolkLoop("Music_Menu", new[] { 261.63f, 329.63f, 392f, 440f, 392f, 329.63f, 293.66f, 261.63f }, 4.8f, 0.16f);
            _forestLoop = MakeFolkLoop("Music_Forest", new[] { 293.66f, 349.23f, 440f, 523.25f, 440f, 392f, 349.23f, 329.63f }, 4.0f, 0.18f);
            _bossLoop = MakeFolkLoop("Music_Boss", new[] { 146.83f, 220f, 233.08f, 293.66f, 220f, 261.63f, 207.65f, 146.83f }, 2.4f, 0.22f);
        }

        static AudioClip MakeSweep(string name, float dur, float f0, float f1, float amp, bool square)
        {
            int count = Mathf.CeilToInt(SampleRate * dur);
            var data = new float[count];
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float u = t / dur;
                float f = Mathf.Lerp(f0, f1, u);
                phase += 2f * Mathf.PI * f / SampleRate;
                float wave = square ? Mathf.Sign(Mathf.Sin(phase)) : Mathf.Sin(phase);
                float env = Mathf.Min(t / 0.008f, 1f) * (1f - u);
                data[i] = wave * env * amp;
            }
            var clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip MakeNoiseWhoosh(string name, float dur, float amp)
        {
            int count = Mathf.CeilToInt(SampleRate * dur);
            var data = new float[count];
            var rng = new System.Random(name.GetHashCode());
            float lp = 0f;
            for (int i = 0; i < count; i++)
            {
                float u = i / (float)count;
                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp = lp * 0.85f + white * 0.15f;
                float env = Mathf.Sin(u * Mathf.PI);
                data[i] = lp * env * amp * 2.0f;
            }
            var clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip MakeChord(string name, float dur, float[] freqs, float amp)
        {
            int count = Mathf.CeilToInt(SampleRate * dur);
            var data = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Min(t / 0.008f, 1f) * Mathf.Exp(-t * 6f);
                float s = 0f;
                for (int k = 0; k < freqs.Length; k++)
                    s += Mathf.Sin(2f * Mathf.PI * freqs[k] * t);
                data[i] = (s / freqs.Length) * env * amp;
            }
            var clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip MakeFolkLoop(string name, float[] notes, float dur, float amp)
        {
            int count = Mathf.CeilToInt(SampleRate * dur);
            var data = new float[count];
            float step = dur / notes.Length;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                int idx = Mathf.Min(Mathf.FloorToInt(t / step), notes.Length - 1);
                float lt = t - idx * step;
                float f = notes[idx];
                float env = Mathf.Min(lt / 0.02f, 1f) * Mathf.Exp(-lt * 3.2f);
                float tri = 2f * Mathf.Abs(2f * ((lt * f) % 1f) - 1f) - 1f;
                float bass = Mathf.Sin(2f * Mathf.PI * (f * 0.5f) * t) * 0.4f;
                data[i] = (tri * env + bass * 0.5f) * amp;
            }
            var clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
