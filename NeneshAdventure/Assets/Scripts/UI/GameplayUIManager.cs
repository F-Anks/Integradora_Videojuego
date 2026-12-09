using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.Player;
using NeneshAdventure.World;

namespace NeneshAdventure.UI
{
    /// <summary>
    /// Complete gameplay UI manager for L1_Bosque:
    /// Sculpted HUD (Portrait Medallion, HP + damage trail, Dash bar, Shield Guard bar,
    /// dynamic keycaps from ControlBindingsManager, [E] prompt, toast),
    /// RPG NPC Portrait Dialogue Card, Zone/Boss Banners & Splash, Great Wolf Boss HP Bar,
    /// Pause + Interactive Rebind Options, RPG Inventory, Defeat, and Victory.
    /// </summary>
    public class GameplayUIManager : MonoBehaviour
    {
        [Header("HUD")]
        public Image PlayerHpFill;
        public Image PlayerHpTrailFill;
        public TMP_Text PlayerHpText;
        public Image DashFill;
        public TMP_Text DashLabelText;
        public Image GuardFill;
        public TMP_Text GuardLabelText;
        public Image GearWeaponIcon;
        public Image GearShieldIcon;
        public TMP_Text GearText;
        public GameObject SwampSinkRoot;
        public Image SwampSinkFill;
        public TMP_Text SwampSinkLabel;
        public TMP_Text HealCountText;
        public TMP_Text GoldText;
        public TMP_Text WoodCountText;
        public TMP_Text CoalCountText;
        public TMP_Text LeatherCountText;
        public TMP_Text MeatCountText;
        public TMP_Text ShortcutHintText;
        public GameObject PromptBox;
        public TMP_Text PromptText;
        public TMP_Text ToastText;

        [Header("RPG NPC Dialogue")]
        public GameObject NpcDialoguePanel;
        public Image NpcPortraitImage;
        public TMP_Text NpcNameText;
        public TMP_Text NpcBodyText;

        [Header("Banner & Boss Intro Splash")]
        public CanvasGroup BannerGroup;
        public TMP_Text BannerText;
        public CanvasGroup BossIntroSplashGroup;
        public TMP_Text BossSplashTitleText;
        public TMP_Text BossSplashSubText;

        [Header("Boss HUD")]
        public GameObject BossHudRoot;
        public Image BossHpFill;
        public Image BossHpTrailFill;
        public TMP_Text BossNameText;

        [Header("Overlay Screens")]
        public GameObject PausePanel;
        public GameObject PauseOptionsSubPanel;
        public Slider PauseMasterSlider;
        public Slider PauseMusicSlider;
        public Slider PauseSfxSlider;
        public TMP_Text PauseLangText;

        public GameObject InventoryPanel;
        public InventoryUIController InventoryController;

        public GameObject DefeatPanel;
        public TMP_Text DefeatTitleText;
        public TMP_Text DefeatDetailText;

        public GameObject VictoryPanel;
        public TMP_Text VictoryTitleText;
        public TMP_Text VictoryDetailText;
        public GameObject NextLevelButtonObj;
        public TMP_Text ReplayButtonLabel;

        public List<LocalizedTextBinding> StaticBindings = new List<LocalizedTextBinding>();

        NeneshController2D _player;
        NeneshInputReader _input;
        HealthComponent _playerHp;
        NeneshInteractor2D _interactor;
        NeneshCombat2D _combat;
        SwampSinkStatus2D _swampSink;
        L1LevelManager _levelMgr;

        bool _paused;
        bool _inventoryOpen;
        bool _endScreenOpen;
        float _playerHpTarget = 1f;
        float _bossHpTarget = 1f;
        float _npcDialogueTimer;
        Transform _activeNpcTransform;
        IInteractable2D _currentPromptTarget;
        Coroutine _bannerCo;
        Coroutine _toastCo;

        void Start()
        {
            _player = FindAnyObjectByType<NeneshController2D>();
            _levelMgr = FindAnyObjectByType<L1LevelManager>();

            if (_player != null)
            {
                _input = _player.GetComponent<NeneshInputReader>();
                _playerHp = _player.GetComponent<HealthComponent>();
                _interactor = _player.GetComponent<NeneshInteractor2D>();
                _combat = _player.GetComponent<NeneshCombat2D>();
                _swampSink = _player.GetComponent<SwampSinkStatus2D>();

                if (_playerHp != null)
                {
                    _playerHp.OnHealthChanged += UpdatePlayerHp;
                    UpdatePlayerHp(_playerHp.CurrentHealth, _playerHp.MaxHealth);
                    if (PlayerHpTrailFill != null) PlayerHpTrailFill.fillAmount = _playerHpTarget;
                }
                if (_interactor != null) _interactor.OnFocusedChanged += UpdatePrompt;
                if (_combat != null) _combat.OnPerfectParry += HandleParryToast;
            }

            var s = GameSessionState.Instance;
            s.OnInventoryChanged += RefreshResources;
            s.OnEquipmentChanged += RefreshGearHud;
            LocalizationTable.OnLanguageChanged += HandleLanguageChanged;
            ControlBindingsManager.OnBindingsChanged += HandleBindingsChanged;

            if (PauseMasterSlider != null)
            {
                PauseMasterSlider.SetValueWithoutNotify(s.MasterVolume);
                PauseMasterSlider.onValueChanged.AddListener(v => s.SetVolumes(v, s.MusicVolume, s.SfxVolume));
            }
            if (PauseMusicSlider != null)
            {
                PauseMusicSlider.SetValueWithoutNotify(s.MusicVolume);
                PauseMusicSlider.onValueChanged.AddListener(v => s.SetVolumes(s.MasterVolume, v, s.SfxVolume));
            }
            if (PauseSfxSlider != null)
            {
                PauseSfxSlider.SetValueWithoutNotify(s.SfxVolume);
                PauseSfxSlider.onValueChanged.AddListener(v => s.SetVolumes(s.MasterVolume, s.MusicVolume, v));
            }

            if (PromptBox != null) PromptBox.SetActive(false);
            if (SwampSinkRoot != null) SwampSinkRoot.SetActive(false);
            if (NpcDialoguePanel != null) NpcDialoguePanel.SetActive(false);
            if (BossHudRoot != null) BossHudRoot.SetActive(false);
            if (BossIntroSplashGroup != null) BossIntroSplashGroup.gameObject.SetActive(false);
            if (ToastText != null) ToastText.gameObject.SetActive(false);

            RefreshAllTexts();
            RefreshGearHud();
            RefreshResources();
            HideAllOverlays();
        }

        void OnDestroy()
        {
            if (_playerHp != null) _playerHp.OnHealthChanged -= UpdatePlayerHp;
            if (_interactor != null) _interactor.OnFocusedChanged -= UpdatePrompt;
            if (_combat != null) _combat.OnPerfectParry -= HandleParryToast;
            if (GameSessionState.HasInstance)
            {
                var s = GameSessionState.Instance;
                if (s != null)
                {
                    s.OnInventoryChanged -= RefreshResources;
                    s.OnEquipmentChanged -= RefreshGearHud;
                }
            }
            LocalizationTable.OnLanguageChanged -= HandleLanguageChanged;
            ControlBindingsManager.OnBindingsChanged -= HandleBindingsChanged;
        }

        void HandleLanguageChanged(GameLanguage _)
        {
            RefreshAllTexts();
            RefreshGearHud();
            RefreshResources();
            InventoryController?.RefreshAll();
            if (_currentPromptTarget != null) UpdatePrompt(_currentPromptTarget);
        }

        void HandleBindingsChanged()
        {
            RefreshDynamicKeycapTexts();
            RefreshResources();
            if (_currentPromptTarget != null) UpdatePrompt(_currentPromptTarget);
        }

        void RefreshAllTexts()
        {
            for (int i = 0; i < StaticBindings.Count; i++)
            {
                var b = StaticBindings[i];
                if (b.Target != null && !string.IsNullOrEmpty(b.Key))
                    b.Target.text = LocalizationTable.Get(b.Key);
            }
            string bossKey = _levelMgr != null && !string.IsNullOrEmpty(_levelMgr.BossNameKey) ? _levelMgr.BossNameKey : "boss_name";
            string subKey = _levelMgr != null && !string.IsNullOrEmpty(_levelMgr.BossSplashSubKey) ? _levelMgr.BossSplashSubKey : "boss_splash_sub";
            string defeatKey = _levelMgr != null && !string.IsNullOrEmpty(_levelMgr.DefeatTitleKey) ? _levelMgr.DefeatTitleKey : "defeat_title";
            string victoryKey = _levelMgr != null && !string.IsNullOrEmpty(_levelMgr.VictoryTitleKey) ? _levelMgr.VictoryTitleKey : "victory_title";
            string replayKey = _levelMgr != null && !string.IsNullOrEmpty(_levelMgr.VictoryReplayKey) ? _levelMgr.VictoryReplayKey : "victory_replay";

            if (GuardLabelText != null) GuardLabelText.text = LocalizationTable.Get("hud_guard_lbl");
            if (BossNameText != null) BossNameText.text = LocalizationTable.Get(bossKey);
            if (BossSplashTitleText != null) BossSplashTitleText.text = LocalizationTable.Get(bossKey);
            if (BossSplashSubText != null) BossSplashSubText.text = LocalizationTable.Get(subKey);
            if (DefeatTitleText != null) DefeatTitleText.text = LocalizationTable.Get(defeatKey);
            if (VictoryTitleText != null) VictoryTitleText.text = LocalizationTable.Get(victoryKey);
            if (ReplayButtonLabel != null) ReplayButtonLabel.text = LocalizationTable.Get(replayKey);
            if (SwampSinkLabel != null) SwampSinkLabel.text = LocalizationTable.Get(_levelMgr != null && _levelMgr.UseDesertAtmosphere ? "hud_quicksand_sink" : "hud_swamp_sink");
            if (PauseLangText != null) PauseLangText.text = LocalizationTable.CurrentLanguage.ToString();
            RefreshGearHud();
            RefreshDynamicKeycapTexts();
        }

        void RefreshGearHud()
        {
            if (!GameSessionState.HasInstance) return;
            var s = GameSessionState.Instance;
            var cat = SpriteCatalog.Load();
            string wName = s.EquippedWeapon != WeaponType.Stick
                ? LocalizationTable.Get("hud_gear_iron")
                : (LocalizationTable.CurrentLanguage == GameLanguage.ES ? "Palo" : "Stick");
            string shName = s.EquippedShield != ShieldType.BarrelLid
                ? LocalizationTable.Get("hud_gear_buckler")
                : (LocalizationTable.CurrentLanguage == GameLanguage.ES ? "Tapa de barril" : "Barrel Lid");
            if (GearText != null) GearText.text = $"{wName} + {shName}";
            if (GearWeaponIcon != null && cat != null)
                GearWeaponIcon.sprite = s.EquippedWeapon != WeaponType.Stick && cat.IconIronSword != null ? cat.IconIronSword : cat.IconStick;
            if (GearShieldIcon != null && cat != null)
                GearShieldIcon.sprite = s.EquippedShield != ShieldType.BarrelLid && cat.IconReinforcedBuckler != null ? cat.IconReinforcedBuckler : cat.IconBarrelLid;
        }

        void RefreshDynamicKeycapTexts()
        {
            if (ShortcutHintText != null)
            {
                string invKey = ControlBindingsManager.GetKeyDisplayName(GameAction.Inventory);
                string healKey = ControlBindingsManager.GetKeyDisplayName(GameAction.QuickHeal);
                string invLbl = LocalizationTable.Get("act_inventory");
                string healLbl = LocalizationTable.Get("act_heal");
                string pauseLbl = LocalizationTable.CurrentLanguage == GameLanguage.ES ? "Pausa" : "Pause";
                ShortcutHintText.text = $"[{invKey}] {invLbl}   ·   [{healKey}] {healLbl}   ·   [ESC] {pauseLbl}";
            }
        }

        void Update()
        {
            if (PlayerHpFill != null)
                PlayerHpFill.fillAmount = Mathf.MoveTowards(PlayerHpFill.fillAmount, _playerHpTarget, Time.unscaledDeltaTime * 3.5f);
            if (PlayerHpTrailFill != null)
                PlayerHpTrailFill.fillAmount = Mathf.MoveTowards(PlayerHpTrailFill.fillAmount, _playerHpTarget, Time.unscaledDeltaTime * 0.65f);

            if (BossHpFill != null && BossHudRoot != null && BossHudRoot.activeSelf)
                BossHpFill.fillAmount = Mathf.MoveTowards(BossHpFill.fillAmount, _bossHpTarget, Time.unscaledDeltaTime * 2.2f);
            if (BossHpTrailFill != null && BossHudRoot != null && BossHudRoot.activeSelf)
                BossHpTrailFill.fillAmount = Mathf.MoveTowards(BossHpTrailFill.fillAmount, _bossHpTarget, Time.unscaledDeltaTime * 0.65f);

            if (_player != null && DashFill != null)
            {
                float p = _player.DashCooldownProgress;
                DashFill.fillAmount = p;
                if (DashLabelText != null)
                    DashLabelText.text = LocalizationTable.Get(p >= 0.99f ? "hud_dash_ready" : "hud_dash_cd");
            }

            if (_combat != null && GuardFill != null)
            {
                GuardFill.fillAmount = Mathf.MoveTowards(GuardFill.fillAmount, _combat.GuardRatio, Time.unscaledDeltaTime * 6f);
                GuardFill.color = _combat.IsGuardBroken ? Palette.AccentComic : new Color(0.42f, 0.86f, 0.98f, 1f);
            }

            if (SwampSinkRoot != null)
            {
                float sink = _swampSink != null ? _swampSink.SinkRatio : 0f;
                bool showSink = sink > 0.03f && !_endScreenOpen;
                if (SwampSinkRoot.activeSelf != showSink) SwampSinkRoot.SetActive(showSink);
                if (showSink && SwampSinkFill != null)
                {
                    SwampSinkFill.fillAmount = sink;
                    SwampSinkFill.color = sink >= 0.70f ? Palette.AccentComic : new Color(0.56f, 0.86f, 0.28f, 1f);
                }
            }

            if (NpcDialoguePanel != null && NpcDialoguePanel.activeSelf)
            {
                _npcDialogueTimer -= Time.unscaledDeltaTime;
                bool walkedAway = _activeNpcTransform != null && _player != null &&
                                  Vector2.Distance(_player.transform.position, _activeNpcTransform.position) > 5.5f;
                if (_npcDialogueTimer <= 0f || walkedAway || _paused || _inventoryOpen || _endScreenOpen)
                    NpcDialoguePanel.SetActive(false);
            }

            if (_endScreenOpen || _input == null) return;

            if (_input.PausePressed)
            {
                if (_inventoryOpen) ToggleInventory(false);
                else TogglePause(!_paused);
            }
            else if (_input.InventoryPressed && !_paused)
            {
                ToggleInventory(!_inventoryOpen);
            }
        }

        void UpdatePlayerHp(int cur, int max)
        {
            _playerHpTarget = max > 0 ? Mathf.Clamp01((float)cur / max) : 0f;
            if (PlayerHpFill != null && cur >= max) PlayerHpFill.fillAmount = _playerHpTarget;
            if (PlayerHpText != null) PlayerHpText.text = $"{cur} / {max}";
            InventoryController?.RefreshAll();
        }

        void UpdatePrompt(IInteractable2D target)
        {
            _currentPromptTarget = target;
            if (PromptBox == null || PromptText == null) return;
            bool show = target != null && target.CanInteract;
            PromptBox.SetActive(show);
            if (show) PromptText.text = ControlBindingsManager.FormatPrompt(LocalizationTable.Get(target.PromptKey));
        }

        void HandleParryToast()
        {
            ShowToast(LocalizationTable.Get("hud_parry_nice"));
        }

        public void ShowNpcDialogue(NpcKind kind, string bodyKey, Transform npcTransform)
        {
            if (NpcDialoguePanel == null)
            {
                ShowToast(ControlBindingsManager.FormatPrompt(LocalizationTable.Get(bodyKey)));
                return;
            }
            var cat = SpriteCatalog.Load();
            if (NpcPortraitImage != null && cat != null)
            {
                NpcPortraitImage.sprite = kind switch
                {
                    NpcKind.Chef => cat.PortraitChef,
                    NpcKind.Merchant => cat.PortraitMerchant,
                    _ => cat.PortraitBlacksmith
                };
            }
            if (NpcNameText != null)
            {
                string nameKey = kind switch
                {
                    NpcKind.Chef => "npc_chef_name",
                    NpcKind.Merchant => "npc_merchant_name",
                    _ => "npc_smith_name"
                };
                NpcNameText.text = LocalizationTable.Get(nameKey);
            }
            if (NpcBodyText != null)
                NpcBodyText.text = ControlBindingsManager.FormatPrompt(LocalizationTable.Get(bodyKey));

            _activeNpcTransform = npcTransform;
            _npcDialogueTimer = 4.6f;
            NpcDialoguePanel.SetActive(true);
        }

        void RefreshResources()
        {
            if (!GameSessionState.HasInstance) return;
            var s = GameSessionState.Instance;
            int gold = s.GetResource(ResourceType.Gold);
            if (GoldText != null) GoldText.text = $"{LocalizationTable.Get("res_gold")}: {gold}";
            if (WoodCountText != null) WoodCountText.text = $"x{s.GetResource(ResourceType.Wood)}";
            if (CoalCountText != null) CoalCountText.text = $"x{s.GetResource(ResourceType.Coal)}";
            if (LeatherCountText != null) LeatherCountText.text = $"x{s.GetResource(ResourceType.Leather)}";
            if (MeatCountText != null) MeatCountText.text = $"x{s.GetResource(ResourceType.RawMeat)}";
            if (HealCountText != null)
            {
                string hint = ControlBindingsManager.FormatPrompt(LocalizationTable.Get("hud_heal_hint"));
                HealCountText.text = $"{hint} (x{s.GetTotalHealingItems()})";
            }
            InventoryController?.RefreshAll();
        }

        public void ShowZoneBanner(string text)
        {
            if (BannerGroup == null || BannerText == null) return;
            BannerText.text = text;
            if (_bannerCo != null) StopCoroutine(_bannerCo);
            _bannerCo = StartCoroutine(BannerRoutine());
        }

        IEnumerator BannerRoutine()
        {
            BannerGroup.gameObject.SetActive(true);
            for (float t = 0f; t < 0.30f; t += Time.unscaledDeltaTime)
            {
                float u = Mathf.Clamp01(t / 0.30f);
                BannerGroup.alpha = u;
                BannerGroup.transform.localScale = Vector3.one * Mathf.Lerp(0.88f, 1f, Ease.OutBack(u));
                yield return null;
            }
            BannerGroup.alpha = 1f;
            BannerGroup.transform.localScale = Vector3.one;
            yield return new WaitForSecondsRealtime(2.1f);
            for (float t = 0f; t < 0.40f; t += Time.unscaledDeltaTime)
            {
                BannerGroup.alpha = 1f - Mathf.Clamp01(t / 0.40f);
                yield return null;
            }
            BannerGroup.alpha = 0f;
            BannerGroup.gameObject.SetActive(false);
        }

        public void ShowBossIntroSplash(bool visible)
        {
            if (BossIntroSplashGroup == null) return;
            string bossKey = _levelMgr != null && !string.IsNullOrEmpty(_levelMgr.BossNameKey) ? _levelMgr.BossNameKey : "boss_name";
            string subKey = _levelMgr != null && !string.IsNullOrEmpty(_levelMgr.BossSplashSubKey) ? _levelMgr.BossSplashSubKey : "boss_splash_sub";
            if (BossSplashTitleText != null) BossSplashTitleText.text = LocalizationTable.Get(bossKey);
            if (BossSplashSubText != null) BossSplashSubText.text = LocalizationTable.Get(subKey);
            StartCoroutine(BossSplashRoutine(visible));
        }

        IEnumerator BossSplashRoutine(bool show)
        {
            if (show)
            {
                BossIntroSplashGroup.gameObject.SetActive(true);
                for (float t = 0f; t < 0.34f; t += Time.unscaledDeltaTime)
                {
                    float u = Mathf.Clamp01(t / 0.34f);
                    BossIntroSplashGroup.alpha = u;
                    BossIntroSplashGroup.transform.localScale = Vector3.one * Mathf.Lerp(0.72f, 1f, Ease.OutBack(u));
                    yield return null;
                }
                BossIntroSplashGroup.alpha = 1f;
                BossIntroSplashGroup.transform.localScale = Vector3.one;
            }
            else
            {
                for (float t = 0f; t < 0.25f; t += Time.unscaledDeltaTime)
                {
                    BossIntroSplashGroup.alpha = 1f - Mathf.Clamp01(t / 0.25f);
                    yield return null;
                }
                BossIntroSplashGroup.alpha = 0f;
                BossIntroSplashGroup.gameObject.SetActive(false);
            }
        }

        public void ShowToast(string msg)
        {
            if (ToastText == null) return;
            ToastText.text = msg;
            if (_toastCo != null) StopCoroutine(_toastCo);
            _toastCo = StartCoroutine(ToastRoutine());
        }

        IEnumerator ToastRoutine()
        {
            ToastText.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(2.2f);
            ToastText.gameObject.SetActive(false);
        }

        public void ShowBossHud(bool visible, int cur, int max)
        {
            if (BossHudRoot != null) BossHudRoot.SetActive(visible);
            string bossKey = _levelMgr != null && !string.IsNullOrEmpty(_levelMgr.BossNameKey) ? _levelMgr.BossNameKey : "boss_name";
            if (BossNameText != null) BossNameText.text = LocalizationTable.Get(bossKey);
            if (visible && BossHpFill != null) BossHpFill.fillAmount = 0f;
            if (visible && BossHpTrailFill != null) BossHpTrailFill.fillAmount = 0f;
            UpdateBossHud(cur, max);
        }

        public void UpdateBossHud(int cur, int max)
        {
            _bossHpTarget = max > 0 ? Mathf.Clamp01((float)cur / max) : 0f;
        }

        public void TogglePause(bool pause)
        {
            _paused = pause;
            if (PausePanel != null) PausePanel.SetActive(_paused);
            if (PauseOptionsSubPanel != null && !_paused) PauseOptionsSubPanel.SetActive(false);
            Time.timeScale = _paused ? 0f : 1f;
            if (_input != null) _input.GameplayBlocked = _paused || _inventoryOpen || _endScreenOpen;
            if (Application.isPlaying) GameAudioManager.Instance.PlaySfx(_paused ? SfxKind.UiOpenPanel : SfxKind.UiClick, 0.02f);
        }

        public void ToggleInventory(bool open)
        {
            _inventoryOpen = open;
            if (InventoryPanel != null) InventoryPanel.SetActive(_inventoryOpen);
            if (_inventoryOpen)
            {
                RefreshResources();
                InventoryController?.RefreshAll();
            }
            Time.timeScale = _inventoryOpen ? 0f : 1f;
            if (_input != null) _input.GameplayBlocked = _paused || _inventoryOpen || _endScreenOpen;
            if (Application.isPlaying) GameAudioManager.Instance.PlaySfx(_inventoryOpen ? SfxKind.UiOpenPanel : SfxKind.UiClick, 0.02f);
        }

        public void TogglePauseOptions(bool show)
        {
            if (PauseOptionsSubPanel != null) PauseOptionsSubPanel.SetActive(show);
            if (Application.isPlaying) GameAudioManager.Instance.PlaySfx(SfxKind.UiClick, 0.02f);
        }

        public void CycleLanguageFromPause()
        {
            int next = ((int)LocalizationTable.CurrentLanguage + 1) % 4;
            LocalizationTable.SetLanguage((GameLanguage)next);
            if (Application.isPlaying) GameAudioManager.Instance.PlaySfx(SfxKind.UiClick, 0.02f);
        }

        public void ShowDefeatScreen(int lostGold)
        {
            _endScreenOpen = true;
            Time.timeScale = 0f;
            if (_input != null) _input.GameplayBlocked = true;
            if (PausePanel != null) PausePanel.SetActive(false);
            if (InventoryPanel != null) InventoryPanel.SetActive(false);
            if (DefeatPanel != null) DefeatPanel.SetActive(true);
            string defeatKey = _levelMgr != null && !string.IsNullOrEmpty(_levelMgr.DefeatTitleKey) ? _levelMgr.DefeatTitleKey : "defeat_title";
            if (DefeatTitleText != null) DefeatTitleText.text = LocalizationTable.Get(defeatKey);
            if (DefeatDetailText != null)
            {
                int remaining = GameSessionState.Instance.GetResource(ResourceType.Gold);
                DefeatDetailText.text = string.Format(LocalizationTable.Get("defeat_lost_gold"), lostGold, remaining);
            }
        }

        public void ShowVictoryScreen()
        {
            _endScreenOpen = true;
            Time.timeScale = 0f;
            if (_input != null) _input.GameplayBlocked = true;
            if (PausePanel != null) PausePanel.SetActive(false);
            if (InventoryPanel != null) InventoryPanel.SetActive(false);
            if (VictoryPanel != null) VictoryPanel.SetActive(true);
            string victoryKey = _levelMgr != null && !string.IsNullOrEmpty(_levelMgr.VictoryTitleKey) ? _levelMgr.VictoryTitleKey : "victory_title";
            string statsKey = _levelMgr != null && !string.IsNullOrEmpty(_levelMgr.VictoryStatsKey) ? _levelMgr.VictoryStatsKey : "victory_stats";
            string replayKey = _levelMgr != null && !string.IsNullOrEmpty(_levelMgr.VictoryReplayKey) ? _levelMgr.VictoryReplayKey : "victory_replay";
            if (VictoryTitleText != null) VictoryTitleText.text = LocalizationTable.Get(victoryKey);
            if (ReplayButtonLabel != null) ReplayButtonLabel.text = LocalizationTable.Get(replayKey);
            if (NextLevelButtonObj != null)
                NextLevelButtonObj.SetActive(_levelMgr != null && !string.IsNullOrEmpty(_levelMgr.NextSceneName));
            if (NextLevelButtonObj != null && _levelMgr != null && !string.IsNullOrEmpty(_levelMgr.NextLevelLabelKey))
            {
                var nextLbl = NextLevelButtonObj.GetComponentInChildren<TMP_Text>(true);
                if (nextLbl != null) nextLbl.text = LocalizationTable.Get(_levelMgr.NextLevelLabelKey);
            }
            if (VictoryDetailText != null)
            {
                var s = GameSessionState.Instance;
                int mins = Mathf.FloorToInt(s.LevelElapsedSeconds / 60f);
                int secs = Mathf.FloorToInt(s.LevelElapsedSeconds % 60f);
                string timeStr = $"{mins:00}:{secs:00}";
                VictoryDetailText.text = string.Format(
                    LocalizationTable.Get(statsKey),
                    timeStr,
                    s.EnemiesDefeatedInLevel,
                    s.GetResource(ResourceType.Gold)
                );
            }
        }

        public void HideAllOverlays()
        {
            _paused = false;
            _inventoryOpen = false;
            _endScreenOpen = false;
            Time.timeScale = 1f;
            if (_input != null) _input.GameplayBlocked = false;
            if (PausePanel != null) PausePanel.SetActive(false);
            if (PauseOptionsSubPanel != null) PauseOptionsSubPanel.SetActive(false);
            if (InventoryPanel != null) InventoryPanel.SetActive(false);
            if (DefeatPanel != null) DefeatPanel.SetActive(false);
            if (VictoryPanel != null) VictoryPanel.SetActive(false);
        }

        public void OnResumeClicked() => TogglePause(false);
        public void OnOpenPauseOptionsClicked() => TogglePauseOptions(PauseOptionsSubPanel == null || !PauseOptionsSubPanel.activeSelf);
        public void OnCloseInventoryClicked() => ToggleInventory(false);
        public void OnRespawnCheckpointClicked() { HideAllOverlays(); _levelMgr?.RespawnAtCheckpoint(); }
        public void OnRestartLevelClicked() { HideAllOverlays(); _levelMgr?.RestartLevel(); }
        public void OnNextLevelClicked() { HideAllOverlays(); _levelMgr?.ProceedToNextLevel(); }
        public void OnMainMenuClicked()
        {
            Time.timeScale = 1f;
            LoadingScreenOverlay.Instance.LoadSceneWithScreen("MainMenu", "game_title");
        }
    }
}
