using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace NeneshAdventure.Core
{
    /// <summary>
    /// Persistent full-screen Loading Screen overlay with async scene loading,
    /// animated running 8-bit Nenesh sprite, real progress bar, and rotating localized tips.
    /// </summary>
    public class LoadingScreenOverlay : MonoBehaviour
    {
        static LoadingScreenOverlay _instance;
        public static LoadingScreenOverlay Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindAnyObjectByType<LoadingScreenOverlay>();
                    if (_instance == null)
                    {
                        var go = new GameObject("LoadingScreenOverlay");
                        _instance = go.AddComponent<LoadingScreenOverlay>();
                    }
                }
                return _instance;
            }
        }

        CanvasGroup _cg;
        Image _progressFill;
        Image _runnerImg;
        TMP_Text _titleText;
        TMP_Text _tipText;
        TMP_Text _pctText;
        bool _isLoading;

        void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
            BuildOverlay();
        }

        void BuildOverlay()
        {
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 999;

            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            gameObject.AddComponent<GraphicRaycaster>();
            _cg = gameObject.AddComponent<CanvasGroup>();
            _cg.alpha = 0f;
            _cg.blocksRaycasts = false;
            _cg.interactable = false;

            var bg = new GameObject("Bg", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(transform, false);
            var bgRt = bg.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            bg.GetComponent<Image>().color = new Color(0.06f, 0.08f, 0.13f, 0.98f);

            // Decorative medieval border card
            var card = new GameObject("Card", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(bg.transform, false);
            var cRt = card.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.5f, 0.5f);
            cRt.anchorMax = new Vector2(0.5f, 0.5f);
            cRt.sizeDelta = new Vector2(900f, 340f);
            card.GetComponent<Image>().color = new Color(0.11f, 0.14f, 0.22f, 1f);

            var runGo = new GameObject("NeneshRunner", typeof(RectTransform), typeof(Image));
            runGo.transform.SetParent(card.transform, false);
            var rRt = runGo.GetComponent<RectTransform>();
            rRt.anchorMin = new Vector2(0.5f, 1f);
            rRt.anchorMax = new Vector2(0.5f, 1f);
            rRt.anchoredPosition = new Vector2(0f, -68f);
            rRt.sizeDelta = new Vector2(96f, 96f);
            _runnerImg = runGo.GetComponent<Image>();
            _runnerImg.preserveAspect = true;

            _titleText = CreateTmp(card.transform, "Title", new Vector2(0f, 24f), new Vector2(820f, 54f), 38, Palette.BrassGold);
            _tipText = CreateTmp(card.transform, "Tip", new Vector2(0f, -112f), new Vector2(820f, 64f), 22, Palette.UiCream);

            var barBg = new GameObject("BarBg", typeof(RectTransform), typeof(Image));
            barBg.transform.SetParent(card.transform, false);
            var bbRt = barBg.GetComponent<RectTransform>();
            bbRt.anchorMin = new Vector2(0.5f, 0.5f);
            bbRt.anchorMax = new Vector2(0.5f, 0.5f);
            bbRt.anchoredPosition = new Vector2(0f, -42f);
            bbRt.sizeDelta = new Vector2(720f, 28f);
            barBg.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.10f, 1f);

            var barFill = new GameObject("BarFill", typeof(RectTransform), typeof(Image));
            barFill.transform.SetParent(barBg.transform, false);
            var bfRt = barFill.GetComponent<RectTransform>();
            bfRt.anchorMin = Vector2.zero;
            bfRt.anchorMax = Vector2.one;
            bfRt.offsetMin = new Vector2(4f, 4f);
            bfRt.offsetMax = new Vector2(-4f, -4f);
            _progressFill = barFill.GetComponent<Image>();
            _progressFill.color = Palette.GrassGround;
            _progressFill.type = Image.Type.Filled;
            _progressFill.fillMethod = Image.FillMethod.Horizontal;
            _progressFill.fillAmount = 0f;

            _pctText = CreateTmp(card.transform, "Percent", new Vector2(0f, -42f), new Vector2(200f, 28f), 18, Color.white);
        }

        static TMP_Text CreateTmp(Transform parent, string name, Vector2 pos, Vector2 size, float fontSize, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            return tmp;
        }

        public void LoadSceneWithScreen(string sceneName, string titleKey = "loading_title")
        {
            if (_isLoading) return;
            Time.timeScale = 1f;
            StartCoroutine(LoadRoutine(sceneName, titleKey));
        }

        IEnumerator LoadRoutine(string sceneName, string titleKey)
        {
            _isLoading = true;
            _cg.blocksRaycasts = true;

            _titleText.text = LocalizationTable.Get(titleKey);
            string[] tips = { "tip_1", "tip_2", "tip_3" };
            _tipText.text = LocalizationTable.Get(tips[Random.Range(0, tips.Length)]);
            _progressFill.fillAmount = 0f;
            _pctText.text = "0%";

            var cat = SpriteCatalog.Load();
            Sprite[] runFrames = cat != null ? cat.NeneshRun : null;
            float animT = 0f;

            // Fade in
            for (float t = 0f; t < 0.18f; t += Time.unscaledDeltaTime)
            {
                _cg.alpha = Mathf.Clamp01(t / 0.18f);
                UpdateRunner(runFrames, ref animT);
                yield return null;
            }
            _cg.alpha = 1f;

            var op = SceneManager.LoadSceneAsync(sceneName);
            op.allowSceneActivation = false;

            float elapsed = 0f;
            const float minDuration = 0.65f;
            while (op.progress < 0.9f || elapsed < minDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float realP = Mathf.Clamp01(op.progress / 0.9f);
                float timedP = Mathf.Clamp01(elapsed / minDuration);
                float p = Mathf.Min(realP, timedP);
                _progressFill.fillAmount = p;
                _pctText.text = $"{Mathf.RoundToInt(p * 100f)}%";
                UpdateRunner(runFrames, ref animT);
                yield return null;
            }

            _progressFill.fillAmount = 1f;
            _pctText.text = "100%";
            op.allowSceneActivation = true;
            while (!op.isDone)
            {
                UpdateRunner(runFrames, ref animT);
                yield return null;
            }

            yield return null;
            for (float t = 0f; t < 0.20f; t += Time.unscaledDeltaTime)
            {
                _cg.alpha = 1f - Mathf.Clamp01(t / 0.20f);
                UpdateRunner(runFrames, ref animT);
                yield return null;
            }

            _cg.alpha = 0f;
            _cg.blocksRaycasts = false;
            _isLoading = false;
        }

        void UpdateRunner(Sprite[] frames, ref float animT)
        {
            if (_runnerImg == null || frames == null || frames.Length == 0) return;
            animT += Time.unscaledDeltaTime * 9f;
            _runnerImg.sprite = frames[Mathf.FloorToInt(animT) % frames.Length];
        }
    }
}
