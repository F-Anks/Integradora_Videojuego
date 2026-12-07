using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using NeneshAdventure.Core;

namespace NeneshAdventure.UI
{
    [System.Serializable]
    public struct LocalizedTextBinding
    {
        public TMP_Text Target;
        public string Key;
    }

    /// <summary>
    /// Full Game Shell Controller for MainMenu.unity:
    /// Title Screen, Level Select (6-biome World Map), Options + Controls Screen (Audio + ES/EN/JA/DE),
    /// and Credits Screen.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Screen Panels")]
        public GameObject TitlePanel;
        public GameObject LevelSelectPanel;
        public GameObject OptionsPanel;
        public GameObject CreditsPanel;

        [Header("Options Controls")]
        public Slider MasterSlider;
        public Slider MusicSlider;
        public Slider SfxSlider;
        public TMP_Text LanguageValueText;

        [Header("Localized Bindings")]
        public List<LocalizedTextBinding> TextBindings = new List<LocalizedTextBinding>();

        void Start()
        {
            Time.timeScale = 1f;
            var s = GameSessionState.Instance;
            GameAudioManager.Instance.PlayMusic("menu");

            if (MasterSlider != null)
            {
                MasterSlider.SetValueWithoutNotify(s.MasterVolume);
                MasterSlider.onValueChanged.AddListener(v => s.SetVolumes(v, s.MusicVolume, s.SfxVolume));
            }
            if (MusicSlider != null)
            {
                MusicSlider.SetValueWithoutNotify(s.MusicVolume);
                MusicSlider.onValueChanged.AddListener(v => s.SetVolumes(s.MasterVolume, v, s.SfxVolume));
            }
            if (SfxSlider != null)
            {
                SfxSlider.SetValueWithoutNotify(s.SfxVolume);
                SfxSlider.onValueChanged.AddListener(v => s.SetVolumes(s.MasterVolume, s.MusicVolume, v));
            }

            LocalizationTable.OnLanguageChanged += HandleLanguageChanged;
            RefreshLocalizedTexts();
            ShowTitle();
        }

        void OnDestroy()
        {
            LocalizationTable.OnLanguageChanged -= HandleLanguageChanged;
        }

        void HandleLanguageChanged(GameLanguage _)
        {
            RefreshLocalizedTexts();
        }

        public void RefreshLocalizedTexts()
        {
            for (int i = 0; i < TextBindings.Count; i++)
            {
                var b = TextBindings[i];
                if (b.Target != null && !string.IsNullOrEmpty(b.Key))
                    b.Target.text = LocalizationTable.Get(b.Key);
            }
            if (LanguageValueText != null)
                LanguageValueText.text = LocalizationTable.CurrentLanguage.ToString();
        }

        void SetActivePanel(GameObject target)
        {
            if (TitlePanel != null) TitlePanel.SetActive(target == TitlePanel);
            if (LevelSelectPanel != null) LevelSelectPanel.SetActive(target == LevelSelectPanel);
            if (OptionsPanel != null) OptionsPanel.SetActive(target == OptionsPanel);
            if (CreditsPanel != null) CreditsPanel.SetActive(target == CreditsPanel);
        }

        public void ShowTitle()       { ClickSfx(); SetActivePanel(TitlePanel); }
        public void ShowLevelSelect() { ClickSfx(); SetActivePanel(LevelSelectPanel); }
        public void ShowOptions()     { ClickSfx(); SetActivePanel(OptionsPanel); }
        public void ShowCredits()     { ClickSfx(); SetActivePanel(CreditsPanel); }

        public void PlayLevel1()
        {
            ClickSfx();
            GameSessionState.Instance.ResetFullCampaign();
            LoadingScreenOverlay.Instance.LoadSceneWithScreen("L1_Bosque", "biome_1_name");
        }

        public void WatchIntroC1()
        {
            ClickSfx();
            GameAudioManager.Instance.StopMusic();
            LoadingScreenOverlay.Instance.LoadSceneWithScreen("C1_IntroTupu", "loading_title");
        }

        public void CycleLanguage()
        {
            ClickSfx();
            int next = ((int)LocalizationTable.CurrentLanguage + 1) % 4;
            LocalizationTable.SetLanguage((GameLanguage)next);
        }

        public void QuitGame()
        {
            ClickSfx();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        static void ClickSfx()
        {
            if (Application.isPlaying)
                GameAudioManager.Instance.PlaySfx(SfxKind.UiClick, 0.02f);
        }
    }
}
