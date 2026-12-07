using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using NeneshAdventure.Cutscenes;

namespace NeneshAdventure.Core
{
    /// <summary>
    /// Non-invasive runtime bridge for C1_IntroTupu.unity:
    /// Never modifies C1_IntroTupu.unity and remains inactive in batch/export mode.
    /// In interactive Play Mode, adds a styled progress strip + Skip button and transitions
    /// cleanly to MainMenu (or TargetSceneAfterC1) on Space/Esc/Enter/Click or cutscene completion.
    /// </summary>
    public class C1RuntimeBridge : MonoBehaviour
    {
        public static string TargetSceneAfterC1 = "MainMenu";

        C1IntroCutsceneDirector _director;
        Image _progressFill;
        CanvasGroup _skipCg;
        TMP_Text _skipLabel;
        bool _transitionTriggered;
        float _age;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void HookSceneLoaded()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            TryAttach(SceneManager.GetActiveScene());
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            TryAttach(scene);
        }

        static void TryAttach(Scene scene)
        {
            if (!Application.isPlaying || Application.isBatchMode) return;
            if (scene.name != "C1_IntroTupu") return;

            GameSessionState.BootIntroPlayedThisSession = true;

            if (FindAnyObjectByType<C1RuntimeBridge>() != null) return;
            var dir = FindAnyObjectByType<C1IntroCutsceneDirector>();
            if (dir == null || !dir.AutoPlay) return;

            var go = new GameObject("C1RuntimeBridge");
            var bridge = go.AddComponent<C1RuntimeBridge>();
            bridge._director = dir;
            bridge.BuildSkipBanner();
        }

        void BuildSkipBanner()
        {
            var cat = SpriteCatalog.Load();

            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;

            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            gameObject.AddComponent<GraphicRaycaster>();

            // Thin top/bottom cinematic progress bar
            var progBg = new GameObject("C1ProgressBg", typeof(RectTransform), typeof(Image));
            progBg.transform.SetParent(transform, false);
            var pRt = progBg.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(0f, 0f);
            pRt.anchorMax = new Vector2(1f, 0f);
            pRt.pivot = new Vector2(0.5f, 0f);
            pRt.anchoredPosition = Vector2.zero;
            pRt.sizeDelta = new Vector2(0f, 6f);
            progBg.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.10f, 0.72f);

            var fillGo = new GameObject("C1ProgressFill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(progBg.transform, false);
            var fRt = fillGo.GetComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = Vector2.one;
            fRt.offsetMin = Vector2.zero;
            fRt.offsetMax = Vector2.zero;
            _progressFill = fillGo.GetComponent<Image>();
            if (cat != null && cat.UiBarFillWhite != null)
                _progressFill.sprite = cat.UiBarFillWhite;
            _progressFill.color = Palette.BrassGold;
            _progressFill.type = Image.Type.Filled;
            _progressFill.fillMethod = Image.FillMethod.Horizontal;
            _progressFill.fillAmount = 0f;

            // Styled clickable Skip button pill
            var btnGo = new GameObject("SkipIntroBtn", typeof(RectTransform), typeof(Image), typeof(Button), typeof(CanvasGroup));
            btnGo.transform.SetParent(transform, false);
            var rt = btnGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(1f, 0f);
            rt.anchoredPosition = new Vector2(-32f, 24f);
            rt.sizeDelta = new Vector2(540f, 56f);

            var btnImg = btnGo.GetComponent<Image>();
            if (cat != null && cat.UiButtonDefault != null)
            {
                btnImg.sprite = cat.UiButtonDefault;
                btnImg.type = Image.Type.Sliced;
                btnImg.pixelsPerUnitMultiplier = 2.2f;
                btnImg.color = Color.white;
            }
            else
            {
                btnImg.color = new Color(0.08f, 0.11f, 0.18f, 0.88f);
            }

            _skipCg = btnGo.GetComponent<CanvasGroup>();
            btnGo.GetComponent<Button>().onClick.AddListener(ProceedAfterIntro);

            var txtGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtGo.transform.SetParent(btnGo.transform, false);
            var trt = txtGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(16f, 4f);
            trt.offsetMax = new Vector2(-16f, -4f);
            _skipLabel = txtGo.GetComponent<TextMeshProUGUI>();
            _skipLabel.text = LocalizationTable.Get("c1_skip");
            _skipLabel.fontSize = 21;
            _skipLabel.fontStyle = FontStyles.Bold;
            _skipLabel.color = Palette.BrassGold;
            _skipLabel.alignment = TextAlignmentOptions.Center;
        }

        void Update()
        {
            if (_transitionTriggered || _director == null) return;

            _age += Time.unscaledDeltaTime;
            if (_progressFill != null)
                _progressFill.fillAmount = Mathf.Clamp01(_director.Elapsed / C1IntroCutsceneDirector.TotalDuration);

            if (_skipCg != null)
                _skipCg.alpha = 0.74f + 0.26f * Mathf.Sin(_age * 3.2f);

            var kb = Keyboard.current;
            if (_age > 0.25f && kb != null && (kb.spaceKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame))
            {
                ProceedAfterIntro();
                return;
            }

            if (_director.IsFinished)
                ProceedAfterIntro();
        }

        public void ProceedAfterIntro()
        {
            if (_transitionTriggered) return;
            _transitionTriggered = true;
            GameAudioManager.Instance.PlaySfx(SfxKind.UiClick);
            string dest = string.IsNullOrEmpty(TargetSceneAfterC1) ? "MainMenu" : TargetSceneAfterC1;
            TargetSceneAfterC1 = "MainMenu";
            string titleKey = dest == "L1_Bosque" ? "biome_1_name" : "game_title";
            LoadingScreenOverlay.Instance.LoadSceneWithScreen(dest, titleKey);
        }
    }
}
