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
    /// Permanent HUD (HP bar, Dash readiness, Gold/Wood/Coal/Meat counters, [E] prompt, toast),
    /// Animated Zone/Boss Banner, Great Wolf Boss HP Bar,
    /// Pause Screen (ESC + integrated Options/Controls), Inventory Screen (Tab),
    /// Defeat Screen (-25% Gold), and Level Victory Screen.
    /// </summary>
    public class GameplayUIManager : MonoBehaviour
    {
        [Header("HUD")]
        public Image PlayerHpFill;
        public TMP_Text PlayerHpText;
        public Image DashFill;
        public TMP_Text DashLabelText;
        public TMP_Text GearText;
        public TMP_Text GoldText;
        public TMP_Text QuickResourcesText;
        public GameObject PromptBox;
        public TMP_Text PromptText;
        public TMP_Text ToastText;

        [Header("Banner")]
        public CanvasGroup BannerGroup;
        public TMP_Text BannerText;

        [Header("Boss HUD")]
        public GameObject BossHudRoot;
        public Image BossHpFill;
        public TMP_Text BossNameText;

        [Header("Overlay Screens")]
        public GameObject PausePanel;
        public GameObject PauseOptionsSubPanel;
        public Slider PauseMasterSlider;
        public Slider PauseMusicSlider;
        public Slider PauseSfxSlider;
        public TMP_Text PauseLangText;
        public TMP_Text PauseControlsBodyText;

        public GameObject InventoryPanel;
        public TMP_Text InventoryGearText;
        public TMP_Text InventoryResourcesText;

        public GameObject DefeatPanel;
        public TMP_Text DefeatDetailText;

        public GameObject VictoryPanel;
        public TMP_Text VictoryDetailText;

        public List<LocalizedTextBinding> StaticBindings = new List<LocalizedTextBinding>();

        NeneshController2D _player;
        NeneshInputReader _input;
        HealthComponent _playerHp;
        NeneshInteractor2D _interactor;
        NeneshCombat2D _combat;
        L1LevelManager _levelMgr;

        bool _paused;
        bool _inventoryOpen;
        bool _endScreenOpen;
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

                if (_playerHp != null)
                {
                    _playerHp.OnHealthChanged += UpdatePlayerHp;
                    UpdatePlayerHp(_playerHp.CurrentHealth, _playerHp.MaxHealth);
                }
                if (_interactor != null) _interactor.OnFocusedChanged += UpdatePrompt;
                if (_combat != null) _combat.OnPerfectParry += HandleParryToast;
            }

            var s = GameSessionState.Instance;
            s.OnInventoryChanged += RefreshResources;
            LocalizationTable.OnLanguageChanged += HandleLanguageChanged;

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
            if (BossHudRoot != null) BossHudRoot.SetActive(false);
            if (ToastText != null) ToastText.gameObject.SetActive(false);

            RefreshAllTexts();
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
                if (s != null) s.OnInventoryChanged -= RefreshResources;
            }
            LocalizationTable.OnLanguageChanged -= HandleLanguageChanged;
        }

        void HandleLanguageChanged(GameLanguage _)
        {
            RefreshAllTexts();
            RefreshResources();
        }

        void RefreshAllTexts()
        {
            for (int i = 0; i < StaticBindings.Count; i++)
            {
                var b = StaticBindings[i];
                if (b.Target != null && !string.IsNullOrEmpty(b.Key))
                    b.Target.text = LocalizationTable.Get(b.Key);
            }
            if (GearText != null) GearText.text = LocalizationTable.Get("hud_gear");
            if (BossNameText != null) BossNameText.text = LocalizationTable.Get("boss_name");
            if (PauseLangText != null) PauseLangText.text = LocalizationTable.CurrentLanguage.ToString();
            if (PauseControlsBodyText != null) PauseControlsBodyText.text = LocalizationTable.Get("ctrl_list");
        }

        void Update()
        {
            if (_player != null && DashFill != null)
            {
                float p = _player.DashCooldownProgress;
                DashFill.fillAmount = p;
                if (DashLabelText != null)
                    DashLabelText.text = LocalizationTable.Get(p >= 0.99f ? "hud_dash_ready" : "hud_dash_cd");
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
            if (PlayerHpFill != null) PlayerHpFill.fillAmount = max > 0 ? (float)cur / max : 0f;
            if (PlayerHpText != null) PlayerHpText.text = $"{cur} / {max}";
        }

        void UpdatePrompt(IInteractable2D target)
        {
            if (PromptBox == null || PromptText == null) return;
            bool show = target != null && target.CanInteract;
            PromptBox.SetActive(show);
            if (show) PromptText.text = LocalizationTable.Get(target.PromptKey);
        }

        void HandleParryToast()
        {
            ShowToast(LocalizationTable.Get("hud_parry_nice"));
        }

        void RefreshResources()
        {
            var s = GameSessionState.Instance;
            int gold = s.GetResource(ResourceType.Gold);
            if (GoldText != null) GoldText.text = $"{LocalizationTable.Get("res_gold")}: {gold}";
            if (QuickResourcesText != null)
            {
                QuickResourcesText.text =
                    $"{LocalizationTable.Get("res_wood")}: {s.GetResource(ResourceType.Wood)}   " +
                    $"{LocalizationTable.Get("res_coal")}: {s.GetResource(ResourceType.Coal)}   " +
                    $"{LocalizationTable.Get("res_leather")}: {s.GetResource(ResourceType.Leather)}   " +
                    $"{LocalizationTable.Get("res_rawmeat")}: {s.GetResource(ResourceType.RawMeat)}";
            }

            if (InventoryGearText != null)
                InventoryGearText.text = LocalizationTable.Get("inv_gear_summary");

            if (InventoryResourcesText != null)
            {
                InventoryResourcesText.text =
                    $"• {LocalizationTable.Get("res_gold")}: {gold}\n" +
                    $"• {LocalizationTable.Get("res_wood")}: {s.GetResource(ResourceType.Wood)}    " +
                    $"• {LocalizationTable.Get("res_stone")}: {s.GetResource(ResourceType.Stone)}    " +
                    $"• {LocalizationTable.Get("res_coal")}: {s.GetResource(ResourceType.Coal)}\n" +
                    $"• {LocalizationTable.Get("res_rope")}: {s.GetResource(ResourceType.Rope)}    " +
                    $"• {LocalizationTable.Get("res_flint")}: {s.GetResource(ResourceType.Flint)}    " +
                    $"• {LocalizationTable.Get("res_leather")}: {s.GetResource(ResourceType.Leather)}\n" +
                    $"• {LocalizationTable.Get("res_rawmeat")}: {s.GetResource(ResourceType.RawMeat)}    " +
                    $"• {LocalizationTable.Get("res_cookedmeat")}: {s.GetResource(ResourceType.CookedMeat)}    " +
                    $"• {LocalizationTable.Get("res_potion")}: {s.GetResource(ResourceType.Potion)}";
            }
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
            for (float t = 0f; t < 0.35f; t += Time.unscaledDeltaTime)
            {
                BannerGroup.alpha = Mathf.Clamp01(t / 0.35f);
                yield return null;
            }
            BannerGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(2.1f);
            for (float t = 0f; t < 0.45f; t += Time.unscaledDeltaTime)
            {
                BannerGroup.alpha = 1f - Mathf.Clamp01(t / 0.45f);
                yield return null;
            }
            BannerGroup.alpha = 0f;
            BannerGroup.gameObject.SetActive(false);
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
            yield return new WaitForSecondsRealtime(2.0f);
            ToastText.gameObject.SetActive(false);
        }

        public void ShowBossHud(bool visible, int cur, int max)
        {
            if (BossHudRoot != null) BossHudRoot.SetActive(visible);
            if (BossNameText != null) BossNameText.text = LocalizationTable.Get("boss_name");
            UpdateBossHud(cur, max);
        }

        public void UpdateBossHud(int cur, int max)
        {
            if (BossHpFill != null) BossHpFill.fillAmount = max > 0 ? (float)cur / max : 0f;
        }

        public void TogglePause(bool pause)
        {
            _paused = pause;
            if (PausePanel != null) PausePanel.SetActive(_paused);
            if (PauseOptionsSubPanel != null && !_paused) PauseOptionsSubPanel.SetActive(false);
            Time.timeScale = _paused ? 0f : 1f;
            if (_input != null) _input.GameplayBlocked = _paused || _inventoryOpen || _endScreenOpen;
            if (Application.isPlaying) GameAudioManager.Instance.PlaySfx(SfxKind.UiClick, 0.02f);
        }

        public void ToggleInventory(bool open)
        {
            _inventoryOpen = open;
            if (_inventoryOpen) RefreshResources();
            if (InventoryPanel != null) InventoryPanel.SetActive(_inventoryOpen);
            Time.timeScale = _inventoryOpen ? 0f : 1f;
            if (_input != null) _input.GameplayBlocked = _paused || _inventoryOpen || _endScreenOpen;
            if (Application.isPlaying) GameAudioManager.Instance.PlaySfx(SfxKind.UiClick, 0.02f);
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
            if (VictoryDetailText != null)
            {
                var s = GameSessionState.Instance;
                int mins = Mathf.FloorToInt(s.LevelElapsedSeconds / 60f);
                int secs = Mathf.FloorToInt(s.LevelElapsedSeconds % 60f);
                string timeStr = $"{mins:00}:{secs:00}";
                VictoryDetailText.text = string.Format(
                    LocalizationTable.Get("victory_stats"),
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

        // UI Button callbacks
        public void OnResumeClicked() => TogglePause(false);
        public void OnOpenPauseOptionsClicked() => TogglePauseOptions(PauseOptionsSubPanel == null || !PauseOptionsSubPanel.activeSelf);
        public void OnCloseInventoryClicked() => ToggleInventory(false);
        public void OnRespawnCheckpointClicked() { HideAllOverlays(); _levelMgr?.RespawnAtCheckpoint(); }
        public void OnRestartLevelClicked() { HideAllOverlays(); _levelMgr?.RestartLevel(); }
        public void OnMainMenuClicked()
        {
            Time.timeScale = 1f;
            LoadingScreenOverlay.Instance.LoadSceneWithScreen("MainMenu", "game_title");
        }
    }
}
