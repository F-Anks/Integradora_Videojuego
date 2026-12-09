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
        ComboHit,
        HitEnemy,
        Block,
        Parry,
        Hurt,
        EnemySmokeDeath,
        Pickup,
        Checkpoint,
        MineHit,
        WolfHowl,
        BossRoarLong,
        BossSlam,
        GateSlam,
        ArrowShoot,
        BoarSnort,
        FootstepGrass,
        LandSoft,
        HealChime,
        CookSizzle,
        UiHover,
        UiOpenPanel,
        UiClick,
        Victory,
        Defeat,
        FrogCroak,
        FrogKingRoar,
        MudSplash,
        TongueWhip,
        ForgeUpgrade,
        CoinBuy
    }

    /// <summary>
    /// Multi-layered procedural 8-bit/medieval PCM audio engine:
    /// Generates expressive 16-second A-B-A-C harmonic music tracks (menu, forest, cave, boss)
    /// plus crisp foley, combat, boss, cooking, and UI sound effects.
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
        AudioClip _swampLoop;
        AudioClip _caveLoop;
        AudioClip _bossLoop;
        AudioClip _bossFrogLoop;
        AudioClip _desertLoop;
        AudioClip _bossSandLoop;
        AudioClip _snowLoop;
        AudioClip _bossYetiLoop;
        AudioClip _calderaLoop;
        AudioClip _bossDragonLoop;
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
            if (!GameSessionState.HasInstance) return;
            var s = GameSessionState.Instance;
            if (_bgmSource != null) _bgmSource.volume = s.MasterVolume * s.MusicVolume * 0.44f;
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
                "swamp" => _swampLoop,
                "cave" => _caveLoop,
                "boss" => _bossLoop,
                "boss_frog" => _bossFrogLoop,
                "desert" => _desertLoop,
                "boss_sand" => _bossSandLoop,
                "snow" => _snowLoop,
                "boss_yeti" => _bossYetiLoop,
                "caldera" => _calderaLoop,
                "boss_dragon" => _bossDragonLoop,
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
            _sfxClips[SfxKind.Jump] = MakeSweep("Sfx_Jump", 0.14f, 220f, 520f, 0.26f, true);
            _sfxClips[SfxKind.DoubleJump] = MakeSweep("Sfx_DoubleJump", 0.16f, 360f, 820f, 0.25f, true);
            _sfxClips[SfxKind.Dash] = MakeNoiseWhoosh("Sfx_Dash", 0.17f, 0.30f);
            _sfxClips[SfxKind.AttackSwing] = MakeNoiseWhoosh("Sfx_Swing", 0.11f, 0.24f);
            _sfxClips[SfxKind.ComboHit] = MakeSweep("Sfx_ComboHit", 0.14f, 440f, 190f, 0.32f, true);
            _sfxClips[SfxKind.HitEnemy] = MakeSweep("Sfx_Hit", 0.10f, 190f, 75f, 0.36f, false);
            _sfxClips[SfxKind.Block] = MakeSweep("Sfx_Block", 0.12f, 280f, 145f, 0.32f, true);
            _sfxClips[SfxKind.Parry] = MakeChord("Sfx_Parry", 0.32f, new[] { 880f, 1318.5f, 1760f }, 0.36f);
            _sfxClips[SfxKind.Hurt] = MakeSweep("Sfx_Hurt", 0.20f, 210f, 80f, 0.38f, false);
            _sfxClips[SfxKind.EnemySmokeDeath] = MakeNoiseWhoosh("Sfx_SmokeDeath", 0.25f, 0.28f);
            _sfxClips[SfxKind.Pickup] = MakeChord("Sfx_Pickup", 0.16f, new[] { 659.25f, 987.77f }, 0.24f);
            _sfxClips[SfxKind.Checkpoint] = SynthesizedSfx.CreateMorningJingle(0.95f);
            _sfxClips[SfxKind.MineHit] = MakeChord("Sfx_Mine", 0.12f, new[] { 1046.5f, 1567.98f }, 0.26f);
            _sfxClips[SfxKind.WolfHowl] = MakeSweep("Sfx_WolfHowl", 0.65f, 250f, 440f, 0.34f, false);
            _sfxClips[SfxKind.BossRoarLong] = MakeBossRoar("Sfx_BossRoar", 1.15f);
            _sfxClips[SfxKind.BossSlam] = SynthesizedSfx.CreateThunderBoom(0.45f);
            _sfxClips[SfxKind.GateSlam] = SynthesizedSfx.CreateThunderBoom(0.28f);
            _sfxClips[SfxKind.ArrowShoot] = MakeSweep("Sfx_Arrow", 0.12f, 720f, 290f, 0.20f, false);
            _sfxClips[SfxKind.BoarSnort] = MakeSweep("Sfx_Boar", 0.24f, 125f, 92f, 0.30f, true);
            _sfxClips[SfxKind.FootstepGrass] = MakeNoiseWhoosh("Sfx_Step", 0.055f, 0.10f);
            _sfxClips[SfxKind.LandSoft] = MakeSweep("Sfx_Land", 0.09f, 130f, 65f, 0.18f, false);
            _sfxClips[SfxKind.HealChime] = MakeArpeggio("Sfx_Heal", 0.42f, new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.24f);
            _sfxClips[SfxKind.CookSizzle] = MakeNoiseWhoosh("Sfx_Cook", 0.35f, 0.22f);
            _sfxClips[SfxKind.UiHover] = MakeSweep("Sfx_Hover", 0.04f, 620f, 780f, 0.10f, false);
            _sfxClips[SfxKind.UiOpenPanel] = MakeArpeggio("Sfx_Open", 0.18f, new[] { 392f, 523.25f }, 0.16f);
            _sfxClips[SfxKind.UiClick] = MakeSweep("Sfx_Click", 0.06f, 520f, 740f, 0.18f, true);
            _sfxClips[SfxKind.Victory] = SynthesizedSfx.CreateMilestoneSting(1.1f);
            _sfxClips[SfxKind.Defeat] = MakeSweep("Sfx_Defeat", 0.75f, 280f, 95f, 0.32f, false);
            _sfxClips[SfxKind.FrogCroak] = MakeSweep("Sfx_FrogCroak", 0.22f, 118f, 168f, 0.30f, true);
            _sfxClips[SfxKind.FrogKingRoar] = MakeBossRoar("Sfx_FrogKingRoar", 1.1f);
            _sfxClips[SfxKind.MudSplash] = MakeNoiseWhoosh("Sfx_MudSplash", 0.16f, 0.18f);
            _sfxClips[SfxKind.TongueWhip] = MakeSweep("Sfx_Tongue", 0.14f, 680f, 220f, 0.28f, true);
            _sfxClips[SfxKind.ForgeUpgrade] = MakeArpeggio("Sfx_Forge", 0.44f, new[] { 587.33f, 880f, 1174.66f }, 0.30f);
            _sfxClips[SfxKind.CoinBuy] = MakeChord("Sfx_CoinBuy", 0.22f, new[] { 987.77f, 1318.51f }, 0.26f);

            // Rich 16-second polyphonic loops
            _menuLoop = MakePolyphonicLoop(
                "Music_Menu_Poly", 16.0f, 0.18f, false, false,
                new[] { 261.63f, 293.66f, 329.63f, 392f, 440f, 392f, 329.63f, 293.66f, 261.63f, 329.63f, 392f, 523.25f, 493.88f, 440f, 392f, 329.63f,
                        293.66f, 349.23f, 440f, 523.25f, 493.88f, 440f, 392f, 329.63f, 261.63f, 293.66f, 329.63f, 392f, 329.63f, 293.66f, 261.63f, 196f },
                new[] { 130.81f, 130.81f, 164.81f, 164.81f, 174.61f, 174.61f, 196f, 196f }
            );

            _forestLoop = MakePolyphonicLoop(
                "Music_Forest_Poly", 16.0f, 0.19f, true, false,
                new[] { 293.66f, 349.23f, 440f, 523.25f, 440f, 392f, 349.23f, 329.63f, 293.66f, 329.63f, 349.23f, 440f, 587.33f, 523.25f, 440f, 392f,
                        349.23f, 392f, 440f, 523.25f, 493.88f, 440f, 392f, 349.23f, 329.63f, 349.23f, 392f, 440f, 349.23f, 329.63f, 293.66f, 220f },
                new[] { 146.83f, 146.83f, 174.61f, 174.61f, 196f, 196f, 164.81f, 146.83f }
            );

            _caveLoop = MakePolyphonicLoop(
                "Music_Cave_Poly", 16.0f, 0.16f, false, true,
                new[] { 220f, 0f, 261.63f, 246.94f, 220f, 0f, 196f, 174.61f, 164.81f, 0f, 196f, 220f, 246.94f, 0f, 196f, 164.81f,
                        220f, 261.63f, 329.63f, 293.66f, 261.63f, 0f, 220f, 196f, 174.61f, 0f, 164.81f, 196f, 174.61f, 164.81f, 146.83f, 0f },
                new[] { 110f, 110f, 98f, 98f, 87.31f, 87.31f, 82.41f, 110f }
            );

            _bossLoop = MakePolyphonicLoop(
                "Music_Boss_Poly", 12.8f, 0.22f, true, false,
                new[] { 146.83f, 220f, 233.08f, 293.66f, 220f, 261.63f, 207.65f, 146.83f, 146.83f, 293.66f, 349.23f, 329.63f, 293.66f, 261.63f, 233.08f, 220f,
                        174.61f, 261.63f, 293.66f, 349.23f, 329.63f, 293.66f, 261.63f, 220f, 196f, 233.08f, 261.63f, 293.66f, 233.08f, 220f, 174.61f, 146.83f },
                new[] { 73.42f, 73.42f, 87.31f, 87.31f, 98f, 87.31f, 82.41f, 73.42f }
            );

            _swampLoop = MakePolyphonicLoop(
                "Music_Swamp_Poly", 16.0f, 0.18f, true, true,
                new[] { 246.94f, 0f, 293.66f, 329.63f, 293.66f, 261.63f, 246.94f, 220f, 246.94f, 0f, 329.63f, 369.99f, 392f, 369.99f, 329.63f, 293.66f,
                        220f, 246.94f, 293.66f, 329.63f, 293.66f, 0f, 261.63f, 246.94f, 196f, 220f, 246.94f, 293.66f, 261.63f, 246.94f, 220f, 185f },
                new[] { 123.47f, 123.47f, 146.83f, 146.83f, 164.81f, 146.83f, 130.81f, 110f }
            );

            _bossFrogLoop = MakePolyphonicLoop(
                "Music_BossFrog_Poly", 12.8f, 0.22f, true, false,
                new[] { 164.81f, 246.94f, 293.66f, 329.63f, 293.66f, 261.63f, 246.94f, 196f, 164.81f, 329.63f, 392f, 369.99f, 329.63f, 293.66f, 246.94f, 220f,
                        196f, 293.66f, 369.99f, 392f, 369.99f, 329.63f, 293.66f, 246.94f, 220f, 261.63f, 293.66f, 329.63f, 261.63f, 246.94f, 196f, 164.81f },
                new[] { 82.41f, 82.41f, 98f, 98f, 110f, 98f, 92.5f, 82.41f }
            );

            // Level 3 Desert: D Phrygian-dominant caravan theme
            _desertLoop = MakePolyphonicLoop(
                "Music_Desert_Poly", 16.0f, 0.18f, true, false,
                new[] { 293.66f, 311.13f, 369.99f, 392f, 440f, 0f, 392f, 369.99f, 311.13f, 293.66f, 0f, 220f, 293.66f, 369.99f, 440f, 466.16f,
                        440f, 392f, 369.99f, 392f, 440f, 523.25f, 466.16f, 440f, 392f, 369.99f, 311.13f, 369.99f, 293.66f, 0f, 311.13f, 293.66f },
                new[] { 146.83f, 146.83f, 155.56f, 146.83f, 130.81f, 116.54f, 110f, 146.83f }
            );

            // Level 4 Montaña: slow, crystalline E-minor music-box theme
            _snowLoop = MakePolyphonicLoop(
                "Music_Snow_Poly", 17.6f, 0.16f, true, false,
                new[] { 659.25f, 0f, 493.88f, 587.33f, 659.25f, 0f, 739.99f, 659.25f, 587.33f, 0f, 493.88f, 440f, 493.88f, 0f, 392f, 0f,
                        659.25f, 0f, 783.99f, 739.99f, 659.25f, 0f, 587.33f, 493.88f, 523.25f, 0f, 493.88f, 440f, 392f, 0f, 329.63f, 0f },
                new[] { 164.81f, 164.81f, 130.81f, 146.83f, 164.81f, 123.47f, 130.81f, 146.83f }
            );

            // Level 5 Caldera: heavy, ominous C-minor march
            _calderaLoop = MakePolyphonicLoop(
                "Music_Caldera_Poly", 14.4f, 0.18f, true, false,
                new[] { 261.63f, 0f, 311.13f, 261.63f, 392f, 0f, 369.99f, 311.13f, 261.63f, 0f, 233.08f, 261.63f, 311.13f, 0f, 293.66f, 0f,
                        261.63f, 0f, 311.13f, 349.23f, 392f, 0f, 415.3f, 392f, 349.23f, 0f, 311.13f, 293.66f, 261.63f, 0f, 196f, 0f },
                new[] { 65.41f, 65.41f, 77.78f, 65.41f, 58.27f, 65.41f, 51.91f, 65.41f }
            );

            _bossDragonLoop = MakePolyphonicLoop(
                "Music_BossDragon_Poly", 11.2f, 0.24f, true, false,
                new[] { 261.63f, 311.13f, 392f, 523.25f, 466.16f, 392f, 311.13f, 369.99f, 392f, 466.16f, 523.25f, 622.25f, 587.33f, 523.25f, 466.16f, 392f,
                        415.3f, 392f, 349.23f, 311.13f, 293.66f, 311.13f, 349.23f, 392f, 523.25f, 466.16f, 415.3f, 392f, 369.99f, 311.13f, 293.66f, 261.63f },
                new[] { 65.41f, 65.41f, 51.91f, 58.27f, 65.41f, 65.41f, 77.78f, 73.42f }
            );

            _bossYetiLoop = MakePolyphonicLoop(
                "Music_BossYeti_Poly", 12.0f, 0.22f, true, false,
                new[] { 329.63f, 329.63f, 392f, 329.63f, 293.66f, 329.63f, 246.94f, 0f, 329.63f, 392f, 440f, 392f, 369.99f, 329.63f, 293.66f, 246.94f,
                        329.63f, 493.88f, 440f, 392f, 369.99f, 392f, 440f, 493.88f, 523.25f, 493.88f, 440f, 392f, 369.99f, 329.63f, 293.66f, 246.94f },
                new[] { 82.41f, 82.41f, 98f, 82.41f, 73.42f, 82.41f, 61.74f, 82.41f }
            );

            _bossSandLoop = MakePolyphonicLoop(
                "Music_BossSand_Poly", 12.8f, 0.22f, true, false,
                new[] { 293.66f, 440f, 466.16f, 440f, 369.99f, 311.13f, 293.66f, 220f, 293.66f, 587.33f, 523.25f, 466.16f, 440f, 369.99f, 392f, 440f,
                        466.16f, 440f, 392f, 369.99f, 311.13f, 369.99f, 440f, 523.25f, 587.33f, 523.25f, 466.16f, 440f, 369.99f, 311.13f, 293.66f, 220f },
                new[] { 73.42f, 73.42f, 77.78f, 73.42f, 73.42f, 65.41f, 58.27f, 73.42f }
            );
        }

        static AudioClip MakeBossRoar(string name, float dur)
        {
            int count = Mathf.CeilToInt(SampleRate * dur);
            var data = new float[count];
            var rng = new System.Random(42);
            float phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                float u = t / dur;
                float freq = u < 0.25f ? Mathf.Lerp(180f, 360f, u / 0.25f) : Mathf.Lerp(360f, 135f, (u - 0.25f) / 0.75f);
                phase += 2f * Mathf.PI * freq / SampleRate;
                float growl = Mathf.Sin(phase) * 0.6f + Mathf.Sin(phase * 0.5f) * 0.4f;
                float grit = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.18f;
                float env = Mathf.Min(t / 0.06f, 1f) * Mathf.Sin(u * Mathf.PI * 0.9f + 0.1f);
                data[i] = (growl + grit) * env * 0.36f;
            }
            var clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        static AudioClip MakeArpeggio(string name, float dur, float[] notes, float amp)
        {
            int count = Mathf.CeilToInt(SampleRate * dur);
            var data = new float[count];
            float step = dur / notes.Length;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                int idx = Mathf.Min(Mathf.FloorToInt(t / step), notes.Length - 1);
                float lt = t - idx * step;
                float env = Mathf.Min(lt / 0.008f, 1f) * Mathf.Exp(-lt * 6f);
                data[i] = Mathf.Sin(2f * Mathf.PI * notes[idx] * t) * env * amp;
            }
            var clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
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

        static AudioClip MakePolyphonicLoop(string name, float dur, float amp, bool withDrums, bool airyCave, float[] melody, float[] bassNotes)
        {
            int count = Mathf.CeilToInt(SampleRate * dur);
            var data = new float[count];
            float step = dur / melody.Length;
            float bassStep = dur / bassNotes.Length;
            var rng = new System.Random(name.GetHashCode());
            float lpNoise = 0f;

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)SampleRate;
                int mIdx = Mathf.Min(Mathf.FloorToInt(t / step), melody.Length - 1);
                float mLt = t - mIdx * step;
                float mf = melody[mIdx];

                float mel = 0f;
                if (mf > 1f)
                {
                    float mEnv = Mathf.Min(mLt / 0.018f, 1f) * Mathf.Exp(-mLt * (airyCave ? 2.4f : 3.4f));
                    float tri = 2f * Mathf.Abs(2f * ((mLt * mf) % 1f) - 1f) - 1f;
                    float harm = Mathf.Sin(2f * Mathf.PI * (mf * 1.5f) * t) * 0.25f;
                    mel = (tri * 0.75f + harm) * mEnv;
                }

                int bIdx = Mathf.Min(Mathf.FloorToInt(t / bassStep), bassNotes.Length - 1);
                float bLt = t - bIdx * bassStep;
                float bf = bassNotes[bIdx];
                float bEnv = Mathf.Min(bLt / 0.03f, 1f) * Mathf.Exp(-bLt * 1.5f);
                float bass = Mathf.Sin(2f * Mathf.PI * bf * t) * bEnv * 0.45f;

                float drum = 0f;
                if (withDrums)
                {
                    float beatPos = (t % step) / step;
                    if (beatPos < 0.14f)
                    {
                        float kEnv = 1f - beatPos / 0.14f;
                        if (mIdx % 2 == 0)
                            drum = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(115f, 48f, beatPos / 0.14f) * (t % step)) * kEnv * 0.30f;
                        else
                            drum = (float)(rng.NextDouble() * 2.0 - 1.0) * kEnv * 0.10f;
                    }
                }

                float white = (float)(rng.NextDouble() * 2.0 - 1.0);
                lpNoise = lpNoise * 0.96f + white * 0.04f;
                float breeze = lpNoise * (airyCave ? 0.14f : 0.08f);

                float edgeFade = Mathf.Min(t / 0.03f, 1f) * Mathf.Min((dur - t) / 0.03f, 1f);
                data[i] = Mathf.Clamp((mel + bass + drum + breeze) * amp * edgeFade, -0.85f, 0.85f);
            }

            var clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
