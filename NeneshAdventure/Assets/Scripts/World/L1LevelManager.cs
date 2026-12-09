using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.Enemies;
using NeneshAdventure.Player;
using NeneshAdventure.UI;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Coordinates campaign level lifecycle: initial run reset, tight camera framing/snap, elapsed timer,
    /// death/respawn at checkpoint with 25% Gold penalty, enemy/boss restoration, Victory transition,
    /// and seamless continuation to the next level (L1_Bosque -> L2_Pantano -> L3_Desierto).
    /// </summary>
    public class L1LevelManager : MonoBehaviour
    {
        [Header("Level Identity & Campaign Connection")]
        public int LevelNumber = 1;
        public string CurrentSceneName = "L1_Bosque";
        public string CurrentTitleKey = "biome_1_name";
        public string NextSceneName = "L2_Pantano";
        public string NextSceneTitleKey = "biome_2_name";
        public string AmbientMusicTag = "forest";
        public bool UseSwampAtmosphere;
        public bool UseDesertAtmosphere;
        public bool UseSnowAtmosphere;
        public bool UseVolcanoAtmosphere;
        public string NextLevelLabelKey = "";

        BiomeVfxMode LevelAtmosphere => UseVolcanoAtmosphere ? BiomeVfxMode.Volcano : UseSnowAtmosphere ? BiomeVfxMode.Snow : UseDesertAtmosphere ? BiomeVfxMode.Desert : UseSwampAtmosphere ? BiomeVfxMode.Swamp : BiomeVfxMode.Forest;

        [Header("Localization Keys")]
        public string ZoneBannerKey = "banner_level1";
        public string BossNameKey = "boss_name";
        public string BossSplashSubKey = "boss_splash_sub";
        public string DefeatTitleKey = "defeat_title";
        public string VictoryTitleKey = "victory_title";
        public string VictoryStatsKey = "victory_stats";
        public string VictoryReplayKey = "victory_replay";

        [Header("Spawn & Camera")]
        public Vector3 DefaultSpawnPosition = new Vector3(3.5f, 1.2f, 0f);
        public Vector4 MainForestCamBounds = new Vector4(7.5f, 204f, 3.45f, 12.5f);

        NeneshController2D _player;
        NeneshInputReader _input;
        HealthComponent _playerHp;
        GameplayUIManager _ui;
        EnemyBase2D[] _enemies;
        BossArenaTrigger2D _arena;
        bool _levelEnded;

        void Start()
        {
            Time.timeScale = 1f;
            var session = GameSessionState.Instance;
            session.ResetForNewLevelRun(DefaultSpawnPosition);
            GameAudioManager.Instance.PlayMusic(AmbientMusicTag);

            _player = FindAnyObjectByType<NeneshController2D>();
            _ui = FindAnyObjectByType<GameplayUIManager>();
            _enemies = FindObjectsByType<EnemyBase2D>(FindObjectsInactive.Include);
            _arena = FindAnyObjectByType<BossArenaTrigger2D>();

            if (_player != null)
            {
                _input = _player.GetComponent<NeneshInputReader>();
                _playerHp = _player.GetComponent<HealthComponent>();
                if (_playerHp != null)
                {
                    _playerHp.InitializeHealth(session.GetEffectiveMaxHealth());
                    _playerHp.OnDied += HandlePlayerDied;
                }
                _player.GetComponent<NeneshCombat2D>()?.ApplySessionEquipmentStats();
            }

            var cam = FindAnyObjectByType<CameraFollow2D>();
            if (cam != null)
            {
                cam.SetBounds(MainForestCamBounds.x, MainForestCamBounds.y, MainForestCamBounds.z, MainForestCamBounds.w);
                cam.SnapToTarget();
            }

            WorldVfxPool2D.Instance?.SetBiomeAtmosphere(LevelAtmosphere);
            _ui?.ShowZoneBanner(LocalizationTable.Get(ZoneBannerKey));
        }

        void Update()
        {
            if (!_levelEnded && Time.timeScale > 0f && GameSessionState.HasInstance)
                GameSessionState.Instance.LevelElapsedSeconds += Time.deltaTime;
        }

        void OnDestroy()
        {
            if (_playerHp != null)
                _playerHp.OnDied -= HandlePlayerDied;
        }

        void HandlePlayerDied()
        {
            _levelEnded = true;
            if (_player != null)
                SmokeDeathEffect.Spawn(_player.transform.position + Vector3.up * 0.85f, 2.0f);

            GameAudioManager.Instance.PlaySfx(SfxKind.Defeat);
            int lostGold = GameSessionState.Instance.ApplyDeathPenalty();
            _ui?.ShowDefeatScreen(lostGold);
        }

        public void RespawnAtCheckpoint()
        {
            _levelEnded = false;
            Time.timeScale = 1f;
            BossProjectile2D.ClearAllActive();
            var session = GameSessionState.Instance;
            Vector3 spawn = session.HasCheckpoint ? session.ActiveCheckpointPosition : DefaultSpawnPosition;

            if (_player != null)
            {
                _player.TeleportTo(spawn);
                _player.GetComponent<SwampSinkStatus2D>()?.ResetSinkState();
                _playerHp?.InitializeHealth(session.GetEffectiveMaxHealth());
            }
            if (_input != null) _input.GameplayBlocked = false;

            var cam = FindAnyObjectByType<CameraFollow2D>();
            if (cam != null)
            {
                cam.UnlockArena();
                cam.SetBounds(MainForestCamBounds.x, MainForestCamBounds.y, MainForestCamBounds.z, MainForestCamBounds.w);
                cam.SnapToTarget();
            }

            if (_enemies != null)
            {
                foreach (var e in _enemies)
                {
                    if (e != null && !(e is BossBase2D))
                        e.RespawnAtOrigin();
                }
            }

            if (_arena != null && !session.BossDefeated)
                _arena.ResetForRespawn();

            WorldVfxPool2D.Instance?.SetBiomeAtmosphere(LevelAtmosphere);
            GameAudioManager.Instance.PlayMusic(AmbientMusicTag);
            _ui?.HideAllOverlays();
        }

        public void RestartLevel()
        {
            GameSessionState.Instance.ResetForNewLevelRun(DefaultSpawnPosition);
            LoadingScreenOverlay.Instance.LoadSceneWithScreen(CurrentSceneName, CurrentTitleKey);
        }

        public void ProceedToNextLevel()
        {
            if (string.IsNullOrEmpty(NextSceneName))
            {
                LoadingScreenOverlay.Instance.LoadSceneWithScreen("MainMenu", "game_title");
                return;
            }
            GameSessionState.Instance.ResetForNewLevelRun(new Vector3(3.5f, 1.2f, 0f));
            LoadingScreenOverlay.Instance.LoadSceneWithScreen(NextSceneName, string.IsNullOrEmpty(NextSceneTitleKey) ? "loading_title" : NextSceneTitleKey);
        }

        public void TriggerVictory()
        {
            if (_levelEnded) return;
            _levelEnded = true;
            GameSessionState.Instance.MarkLevelCompleted(LevelNumber);
            GameAudioManager.Instance.PlaySfx(SfxKind.Victory);
            _ui?.ShowVictoryScreen();
        }
    }
}
