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
    /// In interactive Play Mode, adds a corner Skip prompt and transitions smoothly to L1_Bosque when C1 ends.
    /// </summary>
    public class C1RuntimeBridge : MonoBehaviour
    {
        C1IntroCutsceneDirector _director;
        bool _transitionTriggered;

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
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;

            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            gameObject.AddComponent<GraphicRaycaster>();

            var btnGo = new GameObject("SkipIntroBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(transform, false);
            var rt = btnGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(1f, 0f);
            rt.anchoredPosition = new Vector2(-28f, 24f);
            rt.sizeDelta = new Vector2(460f, 48f);
            btnGo.GetComponent<Image>().color = new Color(0.08f, 0.10f, 0.16f, 0.78f);
            btnGo.GetComponent<Button>().onClick.AddListener(GoToLevel1);

            var txtGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtGo.transform.SetParent(btnGo.transform, false);
            var trt = txtGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            var tmp = txtGo.GetComponent<TextMeshProUGUI>();
            tmp.text = LocalizationTable.Get("c1_skip");
            tmp.fontSize = 20;
            tmp.color = Palette.UiCream;
            tmp.alignment = TextAlignmentOptions.Center;
        }

        void Update()
        {
            if (_transitionTriggered || _director == null) return;

            var kb = Keyboard.current;
            if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame))
            {
                GoToLevel1();
                return;
            }

            if (_director.IsFinished)
                GoToLevel1();
        }

        void GoToLevel1()
        {
            if (_transitionTriggered) return;
            _transitionTriggered = true;
            GameAudioManager.Instance.PlaySfx(SfxKind.UiClick);
            LoadingScreenOverlay.Instance.LoadSceneWithScreen("L1_Bosque", "biome_1_name");
        }
    }
}
