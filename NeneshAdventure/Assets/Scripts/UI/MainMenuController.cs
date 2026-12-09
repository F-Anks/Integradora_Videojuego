using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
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
    /// Auto-launches mandatory C1 Intro Cutscene on first boot of session (skip-able),
    /// animates floating Logo Emblem & Title Banner, pops panel cards with Ease.OutBack,
    /// and drives Title, 6-Biome Level Select, Options + Controls, and Credits.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Screen Panels")]
        public GameObject TitlePanel;
        public GameObject LevelSelectPanel;
        public GameObject OptionsPanel;
        public GameObject CreditsPanel;

        [Header("Animated Title Visuals")]
        public RectTransform LogoEmblemRect;
        public RectTransform GameTitleRect;
        public RectTransform PlayButtonRect;

        [Header("Options Controls")]
        public Slider MasterSlider;
        public Slider MusicSlider;
        public Slider SfxSlider;
        public TMP_Text LanguageValueText;

        [Header("Localized Bindings")]
        public List<LocalizedTextBinding> TextBindings = new List<LocalizedTextBinding>();

        bool _redirectingToIntro;
        Vector2 _logoBasePos;
        Vector2 _titleBasePos;

        void Awake()
        {
            if (Application.isPlaying && !Application.isBatchMode &&
                !GameSessionState.BootIntroPlayedThisSession &&
                !GameSessionState.DebugBypassBootIntro)
            {
                _redirectingToIntro = true;
                GameSessionState.BootIntroPlayedThisSession = true;
                C1RuntimeBridge.TargetSceneAfterC1 = "MainMenu";
                SceneManager.LoadScene("C1_IntroTupu");
            }
        }

        void Start()
        {
            if (_redirectingToIntro) return;

            Time.timeScale = 1f;
            var s = GameSessionState.Instance;
            GameAudioManager.Instance.PlayMusic("menu");

            if (LogoEmblemRect != null) _logoBasePos = LogoEmblemRect.anchoredPosition;
            if (GameTitleRect != null) _titleBasePos = GameTitleRect.anchoredPosition;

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

        void Update()
        {
            if (_redirectingToIntro) return;
            float t = Time.unscaledTime;
            if (LogoEmblemRect != null)
                LogoEmblemRect.anchoredPosition = _logoBasePos + new Vector2(0f, Mathf.Sin(t * 2.1f) * 6.5f);
            if (GameTitleRect != null)
                GameTitleRect.anchoredPosition = _titleBasePos + new Vector2(0f, Mathf.Sin(t * 2.1f - 0.5f) * 3.0f);
            if (PlayButtonRect != null && TitlePanel != null && TitlePanel.activeSelf)
            {
                float s = 1f + 0.025f * Mathf.Sin(t * 3.4f);
                PlayButtonRect.localScale = new Vector3(s, s, 1f);
            }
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

            if (target != null && target != TitlePanel && target.transform.childCount > 0)
                StartCoroutine(PopCardRoutine(target.transform.GetChild(0)));
        }

        static IEnumerator PopCardRoutine(Transform card)
        {
            for (float t = 0f; t < 0.24f; t += Time.unscaledDeltaTime)
            {
                float u = Mathf.Clamp01(t / 0.24f);
                card.localScale = Vector3.one * Mathf.Lerp(0.86f, 1f, Ease.OutBack(u));
                yield return null;
            }
            card.localScale = Vector3.one;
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

        public void PlayLevel2()
        {
            ClickSfx();
            GameSessionState.Instance.ResetForLevel2Direct();
            LoadingScreenOverlay.Instance.LoadSceneWithScreen("L2_Pantano", "biome_2_name");
        }

        public void PlayLevel3()
        {
            ClickSfx();
            GameSessionState.Instance.ResetForLevel3Direct();
            LoadingScreenOverlay.Instance.LoadSceneWithScreen("L3_Desierto", "biome_3_name");
        }

        public void PlayLevel4()
        {
            ClickSfx();
            GameSessionState.Instance.ResetForLevel4Direct();
            LoadingScreenOverlay.Instance.LoadSceneWithScreen("L4_Montana", "biome_4_name");
        }

        public void PlayLevel5()
        {
            ClickSfx();
            GameSessionState.Instance.ResetForLevel5Direct();
            LoadingScreenOverlay.Instance.LoadSceneWithScreen("L5_Caldera", "biome_5_name");
        }

        public void WatchIntroC1()
        {
            ClickSfx();
            GameAudioManager.Instance.StopMusic();
            C1RuntimeBridge.TargetSceneAfterC1 = "MainMenu";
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
