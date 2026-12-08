using TMPro;
using UnityEngine;
using UnityEngine.UI;
using NeneshAdventure.Core;
using NeneshAdventure.Player;

namespace NeneshAdventure.UI
{
    /// <summary>
    /// Custom 3-column 8-bit RPG Inventory & Campfire Cooking UI:
    /// Left: Animated Nenesh portrait + live HP/Stats + 4 clickable Gear cards.
    /// Center: 4x3 (12 slots) pixel-art Backpack Grid with item icons & stack badges.
    /// Right: Selected Item Inspector + Consume (+HP) + Roast Meat (1 RawMeat + 1 Coal -> 1 CookedMeat).
    /// Runs on unscaledDeltaTime while the game is paused.
    /// </summary>
    public class InventoryUIController : MonoBehaviour
    {
        [System.Serializable]
        public class BagSlotWidgets
        {
            public Button Button;
            public Image FrameImage;
            public Image IconImage;
            public TMP_Text CountText;
        }

        [Header("Left Column — Character & Gear")]
        public Image PortraitImage;
        public Image HpFillImage;
        public TMP_Text StatsText;
        public Button[] GearButtons = new Button[4];

        [Header("Center Column — 4x3 Bag Grid")]
        public BagSlotWidgets[] BagSlots = new BagSlotWidgets[12];

        [Header("Right Column — Inspector & Campfire")]
        public Image DetailIconImage;
        public TMP_Text DetailTitleText;
        public TMP_Text DetailDescText;
        public Button ConsumeButton;
        public TMP_Text ConsumeButtonLabel;
        public Button CookButton;
        public TMP_Text CookButtonLabel;
        public TMP_Text CookRecipeText;
        public TMP_Text FeedbackText;

        static readonly ResourceType[] SlotOrder =
        {
            ResourceType.Gold,
            ResourceType.Wood,
            ResourceType.Stone,
            ResourceType.Coal,
            ResourceType.Flint,
            ResourceType.Rope,
            ResourceType.Leather,
            ResourceType.RawMeat,
            ResourceType.CookedMeat,
            ResourceType.Potion
        };

        int _selectedBagIndex;
        int _selectedGearIndex = -1;
        float _portraitAnimT;
        float _feedbackTimer;

        void Awake()
        {
            for (int i = 0; i < BagSlots.Length; i++)
            {
                int idx = i;
                if (BagSlots[i] != null && BagSlots[i].Button != null)
                    BagSlots[i].Button.onClick.AddListener(() => SelectBagSlot(idx));
            }
            for (int i = 0; i < GearButtons.Length; i++)
            {
                int gIdx = i;
                if (GearButtons[i] != null)
                    GearButtons[i].onClick.AddListener(() => SelectGearSlot(gIdx));
            }
            if (ConsumeButton != null) ConsumeButton.onClick.AddListener(OnConsumeClicked);
            if (CookButton != null) CookButton.onClick.AddListener(OnCookClicked);
        }

        void OnEnable()
        {
            RefreshAll();
            if (FeedbackText != null) FeedbackText.text = string.Empty;
        }

        void Update()
        {
            var cat = SpriteCatalog.Load();
            if (PortraitImage != null && cat != null && cat.NeneshIdle != null && cat.NeneshIdle.Length > 0)
            {
                _portraitAnimT += Time.unscaledDeltaTime * 5.5f;
                PortraitImage.sprite = cat.NeneshIdle[Mathf.FloorToInt(_portraitAnimT) % cat.NeneshIdle.Length];
            }

            if (_feedbackTimer > 0f)
            {
                _feedbackTimer -= Time.unscaledDeltaTime;
                if (_feedbackTimer <= 0f && FeedbackText != null)
                    FeedbackText.text = string.Empty;
            }
        }

        public void SelectBagSlot(int idx)
        {
            _selectedBagIndex = idx;
            _selectedGearIndex = -1;
            if (Application.isPlaying) GameAudioManager.Instance.PlaySfx(SfxKind.UiClick, 0.03f);
            RefreshAll();
        }

        public void SelectGearSlot(int gearIdx)
        {
            _selectedGearIndex = gearIdx;
            if (Application.isPlaying) GameAudioManager.Instance.PlaySfx(SfxKind.UiClick, 0.03f);
            RefreshAll();
        }

        public void RefreshAll()
        {
            if (!GameSessionState.HasInstance) return;
            var s = GameSessionState.Instance;
            var cat = SpriteCatalog.Load();

            // 1. Left column stats, HP bar & dynamic Gear cards
            if (HpFillImage != null)
                HpFillImage.fillAmount = s.MaxHealth > 0 ? Mathf.Clamp01((float)s.CurrentHealth / s.MaxHealth) : 1f;
            if (StatsText != null)
                StatsText.text = string.Format(
                    LocalizationTable.Get("inv_stats_fmt_dyn"),
                    s.CurrentHealth, s.MaxHealth,
                    s.GetBaseAttackDamage(), s.GetComboAttackDamage(),
                    s.GetResource(ResourceType.Gold)
                );

            string[] gearTextKeys =
            {
                s.EquippedWeapon != WeaponType.Stick ? "inv_eq_weapon_iron" : "inv_eq_weapon",
                s.EquippedShield != ShieldType.BarrelLid ? "inv_eq_shield_buckler" : "inv_eq_shield",
                s.EquippedArmor != ArmorType.VillagerTunic ? "inv_eq_armor_gambeson" : "inv_eq_armor",
                "inv_eq_tool"
            };
            Sprite[] gearIcons =
            {
                s.EquippedWeapon != WeaponType.Stick && cat?.IconIronSword != null ? cat.IconIronSword : cat?.IconStick,
                s.EquippedShield != ShieldType.BarrelLid && cat?.IconReinforcedBuckler != null ? cat.IconReinforcedBuckler : cat?.IconBarrelLid,
                s.EquippedArmor != ArmorType.VillagerTunic && cat?.IconGambeson != null ? cat.IconGambeson : cat?.IconArmorTunic,
                cat?.IconPickaxe
            };
            for (int g = 0; g < GearButtons.Length; g++)
            {
                var gb = GearButtons[g];
                if (gb == null) continue;
                var lbl = gb.GetComponentInChildren<TMP_Text>();
                if (lbl != null) lbl.text = LocalizationTable.Get(gearTextKeys[g]);
                var icTr = gb.transform.Find("Icon");
                if (icTr != null && gearIcons[g] != null)
                {
                    var img = icTr.GetComponent<Image>();
                    if (img != null) img.sprite = gearIcons[g];
                }
            }

            // 2. Center column 4x3 slots
            for (int i = 0; i < BagSlots.Length; i++)
            {
                var slot = BagSlots[i];
                if (slot == null) continue;

                bool hasItem = i < SlotOrder.Length;
                int qty = hasItem ? s.GetResource(SlotOrder[i]) : 0;

                if (slot.FrameImage != null && cat != null)
                {
                    bool selected = (_selectedGearIndex < 0 && i == _selectedBagIndex);
                    Sprite frameSp = selected ? cat.UiSlotSelected : cat.UiSlotFrame;
                    if (frameSp != null) slot.FrameImage.sprite = frameSp;
                }

                if (slot.IconImage != null)
                {
                    if (hasItem)
                    {
                        slot.IconImage.enabled = true;
                        slot.IconImage.sprite = ResolveIcon(cat, SlotOrder[i]);
                        slot.IconImage.color = qty > 0 ? Color.white : new Color(0.55f, 0.58f, 0.65f, 0.45f);
                    }
                    else
                    {
                        slot.IconImage.enabled = false;
                    }
                }

                if (slot.CountText != null)
                {
                    slot.CountText.text = hasItem && qty > 0 ? $"x{qty}" : string.Empty;
                    slot.CountText.color = qty > 0 ? Palette.UiCream : new Color(0.5f, 0.5f, 0.55f, 0.5f);
                }
            }

            // 3. Right column inspector & buttons
            if (_selectedGearIndex >= 0 && _selectedGearIndex < 4)
            {
                PopulateGearInspector(cat, _selectedGearIndex);
            }
            else if (_selectedBagIndex >= 0 && _selectedBagIndex < SlotOrder.Length)
            {
                PopulateItemInspector(cat, s, SlotOrder[_selectedBagIndex]);
            }
            else
            {
                if (DetailIconImage != null) DetailIconImage.enabled = false;
                if (DetailTitleText != null) DetailTitleText.text = LocalizationTable.Get("inv_bag_hdr");
                if (DetailDescText != null) DetailDescText.text = LocalizationTable.Get("inv_cook_recipe");
                if (ConsumeButton != null) ConsumeButton.interactable = false;
            }

            bool canCook = s.GetResource(ResourceType.RawMeat) > 0 && s.GetResource(ResourceType.Coal) > 0;
            if (CookButton != null) CookButton.interactable = canCook;
            if (CookButtonLabel != null) CookButtonLabel.text = LocalizationTable.Get("inv_btn_cook");
            if (CookRecipeText != null) CookRecipeText.text = LocalizationTable.Get("inv_cook_recipe");
            if (ConsumeButtonLabel != null) ConsumeButtonLabel.text = LocalizationTable.Get("inv_btn_use");
        }

        void PopulateGearInspector(SpriteCatalog cat, int gearIdx)
        {
            var s = GameSessionState.Instance;
            Sprite sp = null;
            string titleKey = "inv_eq_weapon";
            switch (gearIdx)
            {
                case 0:
                    sp = s.EquippedWeapon != WeaponType.Stick && cat?.IconIronSword != null ? cat.IconIronSword : cat?.IconStick;
                    titleKey = s.EquippedWeapon != WeaponType.Stick ? "inv_eq_weapon_iron" : "inv_eq_weapon";
                    break;
                case 1:
                    sp = s.EquippedShield != ShieldType.BarrelLid && cat?.IconReinforcedBuckler != null ? cat.IconReinforcedBuckler : cat?.IconBarrelLid;
                    titleKey = s.EquippedShield != ShieldType.BarrelLid ? "inv_eq_shield_buckler" : "inv_eq_shield";
                    break;
                case 2:
                    sp = s.EquippedArmor != ArmorType.VillagerTunic && cat?.IconGambeson != null ? cat.IconGambeson : cat?.IconArmorTunic;
                    titleKey = s.EquippedArmor != ArmorType.VillagerTunic ? "inv_eq_armor_gambeson" : "inv_eq_armor";
                    break;
                case 3:
                    sp = cat?.IconPickaxe;
                    titleKey = "inv_eq_tool";
                    break;
            }
            if (DetailIconImage != null)
            {
                DetailIconImage.enabled = sp != null;
                DetailIconImage.sprite = sp;
            }
            if (DetailTitleText != null) DetailTitleText.text = LocalizationTable.Get(titleKey);
            if (DetailDescText != null) DetailDescText.text = LocalizationTable.Get("inv_cook_recipe");
            if (ConsumeButton != null) ConsumeButton.interactable = false;
        }

        void PopulateItemInspector(SpriteCatalog cat, GameSessionState s, ResourceType rt)
        {
            if (DetailIconImage != null)
            {
                DetailIconImage.enabled = true;
                DetailIconImage.sprite = ResolveIcon(cat, rt);
            }
            if (DetailTitleText != null)
                DetailTitleText.text = $"{LocalizationTable.Get(ResourceNameKey(rt))}  (x{s.GetResource(rt)})";
            if (DetailDescText != null)
                DetailDescText.text = LocalizationTable.Get(ResourceDescKey(rt));

            bool isConsumable = rt == ResourceType.CookedMeat || rt == ResourceType.Potion || rt == ResourceType.RawMeat;
            if (ConsumeButton != null)
                ConsumeButton.interactable = isConsumable && s.GetResource(rt) > 0 && s.CurrentHealth < s.MaxHealth;
        }

        void OnConsumeClicked()
        {
            if (_selectedGearIndex >= 0 || _selectedBagIndex < 0 || _selectedBagIndex >= SlotOrder.Length) return;
            var rt = SlotOrder[_selectedBagIndex];
            var s = GameSessionState.Instance;
            if (s.CurrentHealth >= s.MaxHealth)
            {
                SetFeedback(LocalizationTable.Get("inv_full_hp"), Palette.ComicYellow);
                return;
            }

            var player = FindAnyObjectByType<NeneshController2D>();
            bool ok;
            if (player != null)
            {
                ok = player.TryQuickHeal(rt);
            }
            else
            {
                ok = s.TryConsumeItem(rt, out _);
                if (ok) GameAudioManager.Instance.PlaySfx(SfxKind.HealChime);
            }

            if (ok)
            {
                SetFeedback("+PV!", new Color(0.45f, 0.96f, 0.52f, 1f));
                RefreshAll();
            }
        }

        void OnCookClicked()
        {
            var s = GameSessionState.Instance;
            if (s.TryCookMeat())
            {
                GameAudioManager.Instance.PlaySfx(SfxKind.CookSizzle);
                SetFeedback(LocalizationTable.Get("inv_cooked_toast"), Palette.BrassGold);
                _selectedBagIndex = System.Array.IndexOf(SlotOrder, ResourceType.CookedMeat);
                _selectedGearIndex = -1;
                RefreshAll();
            }
            else
            {
                GameAudioManager.Instance.PlaySfx(SfxKind.UiClick);
                SetFeedback(LocalizationTable.Get("inv_no_ingredients"), Palette.AccentComic);
            }
        }

        void SetFeedback(string msg, Color col)
        {
            if (FeedbackText == null) return;
            FeedbackText.text = msg;
            FeedbackText.color = col;
            _feedbackTimer = 2.4f;
        }

        static Sprite ResolveIcon(SpriteCatalog cat, ResourceType t)
        {
            if (cat == null) return null;
            return t switch
            {
                ResourceType.Gold => cat.IconGold,
                ResourceType.Wood => cat.IconWood,
                ResourceType.Coal => cat.IconCoal,
                ResourceType.Stone => cat.IconStone,
                ResourceType.Rope => cat.IconRope,
                ResourceType.Flint => cat.IconFlint,
                ResourceType.Leather => cat.IconLeather,
                ResourceType.RawMeat => cat.IconRawMeat,
                ResourceType.CookedMeat => cat.IconCookedMeat,
                ResourceType.Potion => cat.IconPotion,
                _ => cat.IconGold
            };
        }

        static string ResourceNameKey(ResourceType t) => t switch
        {
            ResourceType.Gold => "res_gold",
            ResourceType.Wood => "res_wood",
            ResourceType.Coal => "res_coal",
            ResourceType.Stone => "res_stone",
            ResourceType.Rope => "res_rope",
            ResourceType.Flint => "res_flint",
            ResourceType.Leather => "res_leather",
            ResourceType.RawMeat => "res_rawmeat",
            ResourceType.CookedMeat => "res_cookedmeat",
            ResourceType.Potion => "res_potion",
            _ => "res_gold"
        };

        static string ResourceDescKey(ResourceType t) => t switch
        {
            ResourceType.Gold => "desc_gold",
            ResourceType.Wood => "desc_wood",
            ResourceType.Coal => "desc_coal",
            ResourceType.Stone => "desc_stone",
            ResourceType.Rope => "desc_rope",
            ResourceType.Flint => "desc_flint",
            ResourceType.Leather => "desc_leather",
            ResourceType.RawMeat => "desc_rawmeat",
            ResourceType.CookedMeat => "desc_cookedmeat",
            ResourceType.Potion => "desc_potion",
            _ => "desc_gold"
        };
    }
}
