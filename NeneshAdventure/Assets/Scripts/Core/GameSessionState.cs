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
        public bool Level2Completed { get; set; }
        public bool Level3Completed { get; set; }
        public bool Level4Completed { get; set; }
        public bool Level5Completed { get; set; }

        public float MasterVolume { get; private set; } = 0.85f;
        public float MusicVolume { get; private set; } = 0.65f;
        public float SfxVolume { get; private set; } = 0.85f;

        readonly Dictionary<ResourceType, int> _resources = new Dictionary<ResourceType, int>();

        public event Action OnInventoryChanged;
        public event Action OnEquipmentChanged;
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
            Level2Completed = PlayerPrefs.GetInt("nenesh_lvl2_done", 0) == 1;
            Level3Completed = PlayerPrefs.GetInt("nenesh_lvl3_done", 0) == 1;
            Level4Completed = PlayerPrefs.GetInt("nenesh_lvl4_done", 0) == 1;
            Level5Completed = PlayerPrefs.GetInt("nenesh_lvl5_done", 0) == 1;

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

        public int GetBaseAttackDamage() => EquippedWeapon switch
        {
            WeaponType.IronShortSword => 35,
            WeaponType.Falchion => 42,
            WeaponType.SteelLongsword => 50,
            _ => 25
        };

        public int GetComboAttackDamage() => EquippedWeapon switch
        {
            WeaponType.IronShortSword => 45,
            WeaponType.Falchion => 54,
            WeaponType.SteelLongsword => 65,
            _ => 32
        };

        public int GetEffectiveMaxHealth() => EquippedArmor switch
        {
            ArmorType.Gambeson => 125,
            ArmorType.FullLeather => 145,
            ArmorType.Chainmail => 170,
            _ => 100
        };

        public float GetEffectiveMaxGuardStamina() => EquippedShield switch
        {
            ShieldType.ReinforcedBuckler => 135f,
            ShieldType.HeraldicShield => 170f,
            _ => 100f
        };

        public bool TryForgeNextUpgrade(out string dialogueKey, out string shortPopupKey)
        {
            shortPopupKey = "forge_done_short";
            if (EquippedWeapon == WeaponType.Stick)
            {
                if (GetResource(ResourceType.Gold) >= 30 && GetResource(ResourceType.Wood) >= 3 && GetResource(ResourceType.Stone) >= 2)
                {
                    _resources[ResourceType.Gold] -= 30;
                    _resources[ResourceType.Wood] -= 3;
                    _resources[ResourceType.Stone] -= 2;
                    EquippedWeapon = WeaponType.IronShortSword;
                    dialogueKey = "npc_smith_forged_sword";
                    OnInventoryChanged?.Invoke();
                    OnEquipmentChanged?.Invoke();
                    return true;
                }
                dialogueKey = "npc_smith_need_sword";
                return false;
            }

            if (EquippedShield == ShieldType.BarrelLid)
            {
                if (GetResource(ResourceType.Gold) >= 25 && GetResource(ResourceType.Wood) >= 3)
                {
                    _resources[ResourceType.Gold] -= 25;
                    _resources[ResourceType.Wood] -= 3;
                    EquippedShield = ShieldType.ReinforcedBuckler;
                    dialogueKey = "npc_smith_forged_shield";
                    OnInventoryChanged?.Invoke();
                    OnEquipmentChanged?.Invoke();
                    return true;
                }
                dialogueKey = "npc_smith_need_shield";
                return false;
            }

            if (EquippedArmor == ArmorType.VillagerTunic)
            {
                if (GetResource(ResourceType.Gold) >= 35 && GetResource(ResourceType.Leather) >= 3)
                {
                    _resources[ResourceType.Gold] -= 35;
                    _resources[ResourceType.Leather] -= 3;
                    EquippedArmor = ArmorType.Gambeson;
                    MaxHealth = GetEffectiveMaxHealth();
                    CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + 25);
                    dialogueKey = "npc_smith_forged_armor";
                    OnInventoryChanged?.Invoke();
                    OnEquipmentChanged?.Invoke();
                    return true;
                }
                dialogueKey = "npc_smith_need_armor";
                return false;
            }

            dialogueKey = "npc_smith_all_forged";
            return false;
        }

        public bool TryBuyPotion()
        {
            if (GetResource(ResourceType.Gold) < 20) return false;
            _resources[ResourceType.Gold] -= 20;
            _resources[ResourceType.Potion] = GetResource(ResourceType.Potion) + 1;
            OnInventoryChanged?.Invoke();
            return true;
        }

        public int TryStealGold(int maxAmount)
        {
            int cur = GetResource(ResourceType.Gold);
            int stolen = Mathf.Min(cur, Mathf.Max(0, maxAmount));
            if (stolen > 0)
            {
                _resources[ResourceType.Gold] = cur - stolen;
                OnInventoryChanged?.Invoke();
            }
            return stolen;
        }

        public void SetCheckpoint(string id, Vector3 worldPos)
        {
            ActiveCheckpointId = id;
            ActiveCheckpointPosition = worldPos;
            HasCheckpoint = true;
            MaxHealth = GetEffectiveMaxHealth();
            CurrentHealth = MaxHealth;
        }

        public void ResetForNewLevelRun(Vector3 defaultSpawnPos)
        {
            MaxHealth = GetEffectiveMaxHealth();
            CurrentHealth = MaxHealth;
            ActiveCheckpointId = "Start";
            ActiveCheckpointPosition = defaultSpawnPos;
            HasCheckpoint = true;
            EnemiesDefeatedInLevel = 0;
            LevelElapsedSeconds = 0f;
            BossDefeated = false;
            OnInventoryChanged?.Invoke();
            OnEquipmentChanged?.Invoke();
        }

        public void ResetForLevel2Direct()
        {
            InitResources();
            foreach (ResourceType t in Enum.GetValues(typeof(ResourceType)))
                _resources[t] = 0;
            // Level 1 clear starter pack so Aldea 1 Blacksmith & Merchant work immediately from Level Select
            _resources[ResourceType.Gold] = 45;
            _resources[ResourceType.Wood] = 4;
            _resources[ResourceType.Stone] = 3;
            _resources[ResourceType.Coal] = 2;
            _resources[ResourceType.Leather] = 3;
            _resources[ResourceType.RawMeat] = 1;
            EquippedWeapon = WeaponType.Stick;
            EquippedShield = ShieldType.BarrelLid;
            EquippedArmor = ArmorType.VillagerTunic;
            MaxHealth = GetEffectiveMaxHealth();
            CurrentHealth = MaxHealth;
            HasCheckpoint = false;
            EnemiesDefeatedInLevel = 0;
            LevelElapsedSeconds = 0f;
            BossDefeated = false;
            OnInventoryChanged?.Invoke();
            OnEquipmentChanged?.Invoke();
        }

        /// <summary>Level Select shortcut to Level 3 (Desierto): Level 1+2 clear starter pack.</summary>
        public void ResetForLevel3Direct()
        {
            ResetForLevel2Direct();
            _resources[ResourceType.Gold] = 120;
            _resources[ResourceType.Wood] = 6;
            _resources[ResourceType.Stone] = 6;
            _resources[ResourceType.Coal] = 4;
            _resources[ResourceType.Leather] = 5;
            _resources[ResourceType.Potion] = 1;
            EquippedWeapon = WeaponType.IronShortSword;
            EquippedShield = ShieldType.ReinforcedBuckler;
            EquippedArmor = ArmorType.Gambeson;
            MaxHealth = GetEffectiveMaxHealth();
            CurrentHealth = MaxHealth;
            OnInventoryChanged?.Invoke();
            OnEquipmentChanged?.Invoke();
        }

        /// <summary>Level Select shortcut to Level 4 (Montaña): Level 1-3 clear starter pack.</summary>
        public void ResetForLevel4Direct()
        {
            ResetForLevel3Direct();
            _resources[ResourceType.Gold] = 180;
            _resources[ResourceType.Stone] = 8;
            _resources[ResourceType.Coal] = 6;
            _resources[ResourceType.Leather] = 6;
            _resources[ResourceType.Potion] = 2;
            EquippedWeapon = WeaponType.Falchion;
            EquippedArmor = ArmorType.FullLeather;
            MaxHealth = GetEffectiveMaxHealth();
            CurrentHealth = MaxHealth;
            OnInventoryChanged?.Invoke();
            OnEquipmentChanged?.Invoke();
        }

        /// <summary>Level Select shortcut to Level 5 (Caldera): Level 1-4 clear starter pack.</summary>
        public void ResetForLevel5Direct()
        {
            ResetForLevel4Direct();
            _resources[ResourceType.Gold] = 240;
            _resources[ResourceType.Coal] = 8;
            _resources[ResourceType.Potion] = 3;
            EquippedWeapon = WeaponType.SteelLongsword;
            EquippedShield = ShieldType.HeraldicShield;
            EquippedArmor = ArmorType.Chainmail;
            MaxHealth = GetEffectiveMaxHealth();
            CurrentHealth = MaxHealth;
            OnInventoryChanged?.Invoke();
            OnEquipmentChanged?.Invoke();
        }

        public void ResetFullCampaign()
        {
            InitResources();
            foreach (ResourceType t in Enum.GetValues(typeof(ResourceType)))
                _resources[t] = 0;
            EquippedWeapon = WeaponType.Stick;
            EquippedShield = ShieldType.BarrelLid;
            EquippedArmor = ArmorType.VillagerTunic;
            MaxHealth = GetEffectiveMaxHealth();
            CurrentHealth = MaxHealth;
            HasCheckpoint = false;
            EnemiesDefeatedInLevel = 0;
            LevelElapsedSeconds = 0f;
            BossDefeated = false;
            OnInventoryChanged?.Invoke();
            OnEquipmentChanged?.Invoke();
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

        public void MarkLevel2Completed()
        {
            BossDefeated = true;
            Level2Completed = true;
            PlayerPrefs.SetInt("nenesh_lvl2_done", 1);
            PlayerPrefs.Save();
        }

        public void MarkLevel5Completed()
        {
            BossDefeated = true;
            Level5Completed = true;
            PlayerPrefs.SetInt("nenesh_lvl5_done", 1);
            PlayerPrefs.Save();
        }

        public void MarkLevel4Completed()
        {
            BossDefeated = true;
            Level4Completed = true;
            PlayerPrefs.SetInt("nenesh_lvl4_done", 1);
            PlayerPrefs.Save();
        }

        public void MarkLevel3Completed()
        {
            BossDefeated = true;
            Level3Completed = true;
            PlayerPrefs.SetInt("nenesh_lvl3_done", 1);
            PlayerPrefs.Save();
        }

        public void MarkLevelCompleted(int levelNumber)
        {
            if (levelNumber == 5) MarkLevel5Completed();
            else if (levelNumber == 4) MarkLevel4Completed();
            else if (levelNumber == 3) MarkLevel3Completed();
            else if (levelNumber == 2) MarkLevel2Completed();
            else MarkLevel1Completed();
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
