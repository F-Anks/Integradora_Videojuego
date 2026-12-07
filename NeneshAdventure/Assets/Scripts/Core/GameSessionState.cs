using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeneshAdventure.Core
{
    public enum ResourceType
    {
        Gold,
        Wood,
        Coal,
        Stone,
        Rope,
        Flint,
        Leather,
        RawMeat,
        CookedMeat,
        Potion
    }

    public enum WeaponType { Stick, IronShortSword, Falchion, SteelLongsword }
    public enum ShieldType { BarrelLid, ReinforcedBuckler, HeraldicShield }
    public enum ArmorType { VillagerTunic, Gambeson, FullLeather, Chainmail }

    /// <summary>
    /// Persistent session singleton across menus and levels.
    /// Stores HP, equipment, resources, active checkpoint, level progress, and audio preferences.
    /// </summary>
    public class GameSessionState : MonoBehaviour
    {
        static GameSessionState _instance;
        static bool _quitting;
        public static bool BootIntroPlayedThisSession { get; set; }
        public static bool DebugBypassBootIntro { get; set; }
        public static bool HasInstance => !_quitting && _instance != null;
        public static GameSessionState Instance
        {
            get
            {
                if (_quitting) return null;
                if (_instance == null)
                {
                    _instance = FindAnyObjectByType<GameSessionState>();
                    if (_instance == null)
                    {
                        var go = new GameObject("GameSessionState");
                        _instance = go.AddComponent<GameSessionState>();
                    }
                }
                return _instance;
            }
        }

        public int MaxHealth { get; set; } = 100;
        public int CurrentHealth { get; set; } = 100;

        public WeaponType EquippedWeapon { get; set; } = WeaponType.Stick;
        public ShieldType EquippedShield { get; set; } = ShieldType.BarrelLid;
        public ArmorType EquippedArmor { get; set; } = ArmorType.VillagerTunic;
        public bool HasBasicPickaxe { get; set; } = true;

        public string ActiveCheckpointId { get; private set; } = string.Empty;
        public Vector3 ActiveCheckpointPosition { get; private set; }
        public bool HasCheckpoint { get; private set; }

        public int EnemiesDefeatedInLevel { get; set; }
        public float LevelElapsedSeconds { get; set; }
        public bool BossDefeated { get; set; }
        public bool Level1Completed { get; set; }

        public float MasterVolume { get; private set; } = 0.85f;
        public float MusicVolume { get; private set; } = 0.65f;
        public float SfxVolume { get; private set; } = 0.85f;

        readonly Dictionary<ResourceType, int> _resources = new Dictionary<ResourceType, int>();

        public event Action OnInventoryChanged;
        public event Action OnAudioSettingsChanged;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Bootstrap()
        {
            _quitting = false;
            BootIntroPlayedThisSession = false;
            DebugBypassBootIntro = false;
            _ = Instance;
        }

        void OnApplicationQuit()
        {
            _quitting = true;
        }

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);

            LocalizationTable.LoadSavedLanguage();
            MasterVolume = PlayerPrefs.GetFloat("nenesh_vol_master", 0.85f);
            MusicVolume = PlayerPrefs.GetFloat("nenesh_vol_music", 0.65f);
            SfxVolume = PlayerPrefs.GetFloat("nenesh_vol_sfx", 0.85f);
            Level1Completed = PlayerPrefs.GetInt("nenesh_lvl1_done", 0) == 1;

            InitResources();
        }

        void InitResources()
        {
            foreach (ResourceType t in Enum.GetValues(typeof(ResourceType)))
            {
                if (!_resources.ContainsKey(t))
                    _resources[t] = 0;
            }
        }

        public int GetResource(ResourceType type)
        {
            return _resources.TryGetValue(type, out int v) ? v : 0;
        }

        public void AddResource(ResourceType type, int amount)
        {
            if (amount == 0) return;
            _resources[type] = Mathf.Max(0, GetResource(type) + amount);
            OnInventoryChanged?.Invoke();
        }

        public int GetTotalHealingItems()
        {
            return GetResource(ResourceType.CookedMeat) + GetResource(ResourceType.Potion) + GetResource(ResourceType.RawMeat);
        }

        public bool TryConsumeItem(ResourceType type, out int healAmount)
        {
            healAmount = type switch
            {
                ResourceType.CookedMeat => 35,
                ResourceType.Potion => 60,
                ResourceType.RawMeat => 12,
                _ => 0
            };
            if (healAmount <= 0 || GetResource(type) <= 0 || CurrentHealth >= MaxHealth)
                return false;

            _resources[type] = GetResource(type) - 1;
            CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + healAmount);
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool TryCookMeat()
        {
            if (GetResource(ResourceType.RawMeat) <= 0 || GetResource(ResourceType.Coal) <= 0)
                return false;
            _resources[ResourceType.RawMeat] = GetResource(ResourceType.RawMeat) - 1;
            _resources[ResourceType.Coal] = GetResource(ResourceType.Coal) - 1;
            _resources[ResourceType.CookedMeat] = GetResource(ResourceType.CookedMeat) + 1;
            OnInventoryChanged?.Invoke();
            return true;
        }

        public void SetCheckpoint(string id, Vector3 worldPos)
        {
            ActiveCheckpointId = id;
            ActiveCheckpointPosition = worldPos;
            HasCheckpoint = true;
            CurrentHealth = MaxHealth;
        }

        public void ResetForNewLevelRun(Vector3 defaultSpawnPos)
        {
            CurrentHealth = MaxHealth;
            ActiveCheckpointId = "Start";
            ActiveCheckpointPosition = defaultSpawnPos;
            HasCheckpoint = true;
            EnemiesDefeatedInLevel = 0;
            LevelElapsedSeconds = 0f;
            BossDefeated = false;
            OnInventoryChanged?.Invoke();
        }

        public void ResetFullCampaign()
        {
            InitResources();
            foreach (ResourceType t in Enum.GetValues(typeof(ResourceType)))
                _resources[t] = 0;
            EquippedWeapon = WeaponType.Stick;
            EquippedShield = ShieldType.BarrelLid;
            EquippedArmor = ArmorType.VillagerTunic;
            CurrentHealth = MaxHealth;
            HasCheckpoint = false;
            EnemiesDefeatedInLevel = 0;
            LevelElapsedSeconds = 0f;
            BossDefeated = false;
            OnInventoryChanged?.Invoke();
        }

        /// <summary>
        /// GDD Rule: On death, lose 25% of current Gold while keeping gear and gathered crafting resources.
        /// </summary>
        public int ApplyDeathPenalty()
        {
            int gold = GetResource(ResourceType.Gold);
            int lost = Mathf.FloorToInt(gold * 0.25f);
            _resources[ResourceType.Gold] = Mathf.Max(0, gold - lost);
            CurrentHealth = MaxHealth;
            OnInventoryChanged?.Invoke();
            return lost;
        }

        public void MarkLevel1Completed()
        {
            BossDefeated = true;
            Level1Completed = true;
            PlayerPrefs.SetInt("nenesh_lvl1_done", 1);
            PlayerPrefs.Save();
        }

        public void SetVolumes(float master, float music, float sfx)
        {
            MasterVolume = Mathf.Clamp01(master);
            MusicVolume = Mathf.Clamp01(music);
            SfxVolume = Mathf.Clamp01(sfx);
            PlayerPrefs.SetFloat("nenesh_vol_master", MasterVolume);
            PlayerPrefs.SetFloat("nenesh_vol_music", MusicVolume);
            PlayerPrefs.SetFloat("nenesh_vol_sfx", SfxVolume);
            PlayerPrefs.Save();
            OnAudioSettingsChanged?.Invoke();
        }
    }
}
