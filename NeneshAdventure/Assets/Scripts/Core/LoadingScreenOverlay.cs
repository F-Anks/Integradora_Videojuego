using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace NeneshAdventure.Core
{
    /// <summary>
    /// Persistent full-screen Loading Screen overlay (100% opaque — zero bleed-through),
    /// sculpted medieval oak & brass frame, biome illustration card preview, header ribbon,
    /// sliding articulated 8-bit Nenesh runner, and localized key-aware tips.
    /// </summary>
    public class LoadingScreenOverlay : MonoBehaviour
    {
        static LoadingScreenOverlay _instance;
        static Sprite _fallbackWhite;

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
        Image _biomePreviewImg;
        RectTransform _runnerRt;
        TMP_Text _titleText;
        TMP_Text _tipText;
        TMP_Text _pctText;
        bool _isLoading;

        const float BarWidth = 820f;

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

        static Sprite GetWhiteSprite(SpriteCatalog cat)
        {
            if (cat != null && cat.UiBarFillWhite != null) return cat.UiBarFillWhite;
            if (_fallbackWhite == null)
            {
                var tex = new Texture2D(4, 4, TextureFormat.ARGB32, false);
                var cols = new Color[16];
                for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
                tex.SetPixels(cols);
                tex.Apply();
                _fallbackWhite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            }
            return _fallbackWhite;
        }

        void BuildOverlay()
        {
            var cat = SpriteCatalog.Load();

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

            // 100% OPAQUE backdrop so background menus NEVER bleed through
            var bg = new GameObject("Bg", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(transform, false);
            var bgRt = bg.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            bg.GetComponent<Image>().color = new Color(0.05f, 0.07f, 0.11f, 1.0f);

            // Sculpted medieval oak & hammered-brass loading card
            var card = new GameObject("Card", typeof(RectTransform), typeof(Image));
            card.transform.SetParent(bg.transform, false);
            var cRt = card.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0.5f, 0.5f);
            cRt.anchorMax = new Vector2(0.5f, 0.5f);
            cRt.sizeDelta = new Vector2(1040f, 540f);
            var cardImg = card.GetComponent<Image>();
            if (cat != null && cat.UiPanelFrame != null)
            {
                cardImg.sprite = cat.UiPanelFrame;
                cardImg.type = Image.Type.Sliced;
                cardImg.pixelsPerUnitMultiplier = 1.65f;
                cardImg.color = Color.white;
            }
            else
            {
                cardImg.color = new Color(0.14f, 0.10f, 0.08f, 1f);
            }

            // Swallowtail header ribbon banner
            var ribbon = new GameObject("HeaderRibbon", typeof(RectTransform), typeof(Image));
            ribbon.transform.SetParent(card.transform, false);
            var ribRt = ribbon.GetComponent<RectTransform>();
            ribRt.anchorMin = new Vector2(0.5f, 0.5f);
            ribRt.anchorMax = new Vector2(0.5f, 0.5f);
            ribRt.anchoredPosition = new Vector2(0f, 224f);
            ribRt.sizeDelta = new Vector2(740f, 64f);
            var ribImg = ribbon.GetComponent<Image>();
            if (cat != null && cat.UiHeaderRibbon != null)
            {
                ribImg.sprite = cat.UiHeaderRibbon;
                ribImg.type = Image.Type.Sliced;
                ribImg.pixelsPerUnitMultiplier = 1.6f;
                ribImg.color = Color.white;
            }
            else
            {
                ribImg.color = new Color(0.48f, 0.12f, 0.14f, 1f);
            }
            _titleText = CreateTmp(ribbon.transform, "Title", Vector2.zero, new Vector2(680f, 52f), 34, Palette.BrassGold, true);

            // Framed Biome Preview Card
            var artFrame = new GameObject("BiomeArtFrame", typeof(RectTransform), typeof(Image));
            artFrame.transform.SetParent(card.transform, false);
            var afRt = artFrame.GetComponent<RectTransform>();
            afRt.anchorMin = new Vector2(0.5f, 0.5f);
            afRt.anchorMax = new Vector2(0.5f, 0.5f);
            afRt.anchoredPosition = new Vector2(0f, 76f);
            afRt.sizeDelta = new Vector2(560f, 192f);
            var afImg = artFrame.GetComponent<Image>();
            if (cat != null && cat.UiCardFrame != null)
            {
                afImg.sprite = cat.UiCardFrame;
                afImg.type = Image.Type.Sliced;
                afImg.pixelsPerUnitMultiplier = 1.8f;
                afImg.color = Color.white;
            }
            else
            {
                afImg.color = new Color(0.10f, 0.14f, 0.22f, 1f);
            }

            var preview = new GameObject("BiomePreview", typeof(RectTransform), typeof(Image));
            preview.transform.SetParent(artFrame.transform, false);
            var prRt = preview.GetComponent<RectTransform>();
            prRt.anchorMin = Vector2.zero;
            prRt.anchorMax = Vector2.one;
            prRt.offsetMin = new Vector2(12f, 12f);
            prRt.offsetMax = new Vector2(-12f, -12f);
            _biomePreviewImg = preview.GetComponent<Image>();
            if (cat != null && cat.BiomeCards != null && cat.BiomeCards.Length > 0)
                _biomePreviewImg.sprite = cat.BiomeCards[0];
            _biomePreviewImg.preserveAspect = false;

            // Articulated Nenesh runner sprite above progress bar
            var runGo = new GameObject("NeneshRunner", typeof(RectTransform), typeof(Image));
            runGo.transform.SetParent(card.transform, false);
            _runnerRt = runGo.GetComponent<RectTransform>();
            _runnerRt.anchorMin = new Vector2(0.5f, 0.5f);
            _runnerRt.anchorMax = new Vector2(0.5f, 0.5f);
            _runnerRt.anchoredPosition = new Vector2(-BarWidth * 0.45f, -38f);
            _runnerRt.sizeDelta = new Vector2(96f, 82f);
            _runnerImg = runGo.GetComponent<Image>();
            _runnerImg.preserveAspect = true;

            var barBg = new GameObject("BarBg", typeof(RectTransform), typeof(Image));
            barBg.transform.SetParent(card.transform, false);
            var bbRt = barBg.GetComponent<RectTransform>();
            bbRt.anchorMin = new Vector2(0.5f, 0.5f);
            bbRt.anchorMax = new Vector2(0.5f, 0.5f);
            bbRt.anchoredPosition = new Vector2(0f, -94f);
            bbRt.sizeDelta = new Vector2(BarWidth, 36f);
            var barBgImg = barBg.GetComponent<Image>();
            if (cat != null && cat.UiBarFrame != null)
            {
                barBgImg.sprite = cat.UiBarFrame;
                barBgImg.type = Image.Type.Sliced;
                barBgImg.pixelsPerUnitMultiplier = 2.6f;
                barBgImg.color = Color.white;
            }
            else
            {
                barBgImg.color = new Color(0.04f, 0.06f, 0.10f, 1f);
            }

            var barFill = new GameObject("BarFill", typeof(RectTransform), typeof(Image));
            barFill.transform.SetParent(barBg.transform, false);
            var bfRt = barFill.GetComponent<RectTransform>();
            bfRt.anchorMin = Vector2.zero;
            bfRt.anchorMax = Vector2.one;
            bfRt.offsetMin = new Vector2(5f, 5f);
            bfRt.offsetMax = new Vector2(-5f, -5f);
            _progressFill = barFill.GetComponent<Image>();
            _progressFill.sprite = GetWhiteSprite(cat);
            _progressFill.color = Palette.GrassGround;
            _progressFill.type = Image.Type.Filled;
            _progressFill.fillMethod = Image.FillMethod.Horizontal;
            _progressFill.fillAmount = 0f;

            _pctText = CreateTmp(card.transform, "Percent", new Vector2(0f, -94f), new Vector2(220f, 32f), 20, Color.white, true);

            // Framed Tip Card strip at bottom
            var tipBox = new GameObject("TipBox", typeof(RectTransform), typeof(Image));
            tipBox.transform.SetParent(card.transform, false);
            var tbRt = tipBox.GetComponent<RectTransform>();
            tbRt.anchorMin = new Vector2(0.5f, 0.5f);
            tbRt.anchorMax = new Vector2(0.5f, 0.5f);
            tbRt.anchoredPosition = new Vector2(0f, -184f);
            tbRt.sizeDelta = new Vector2(880f, 76f);
            var tbImg = tipBox.GetComponent<Image>();
            if (cat != null && cat.UiCardFrame != null)
            {
                tbImg.sprite = cat.UiCardFrame;
                tbImg.type = Image.Type.Sliced;
                tbImg.pixelsPerUnitMultiplier = 2.0f;
                tbImg.color = Color.white;
            }
            else
            {
                tbImg.color = new Color(0.09f, 0.12f, 0.18f, 1f);
            }
            _tipText = CreateTmp(tipBox.transform, "Tip", Vector2.zero, new Vector2(830f, 58f), 21, Palette.UiCream, false);
        }

        static TMP_Text CreateTmp(Transform parent, string name, Vector2 pos, Vector2 size, float fontSize, Color color, bool bold)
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
            tmp.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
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
            bool isSwamp = sceneName == "L2_Pantano";
            bool isDesert = sceneName == "L3_Desierto";
            bool isSnow = sceneName == "L4_Montana";
            bool isVolcano = sceneName == "L5_Caldera";
            string[] tips = isVolcano ? new[] { "tip_volcano_1", "tip_volcano_2", "tip_1", "tip_3" } : isSnow ? new[] { "tip_snow_1", "tip_snow_2", "tip_1", "tip_3" } : isDesert ? new[] { "tip_desert_1", "tip_desert_2", "tip_1", "tip_3" } : isSwamp ? new[] { "tip_5", "tip_5", "tip_1", "tip_2", "tip_3" } : new[] { "tip_1", "tip_2", "tip_3", "tip_4" };
            _tipText.text = ControlBindingsManager.FormatPrompt(LocalizationTable.Get(tips[Random.Range(0, tips.Length)]));
            _progressFill.fillAmount = 0f;
            _pctText.text = "0%";
            if (_runnerRt != null) _runnerRt.anchoredPosition = new Vector2(-BarWidth * 0.45f, -38f);

            var cat = SpriteCatalog.Load();
            int cardIdx = isVolcano ? 4 : isSnow ? 3 : isDesert ? 2 : isSwamp ? 1 : 0;
            if (_biomePreviewImg != null && cat != null && cat.BiomeCards != null && cat.BiomeCards.Length > cardIdx && cat.BiomeCards[cardIdx] != null)
                _biomePreviewImg.sprite = cat.BiomeCards[cardIdx];
            Sprite[] runFrames = cat != null ? cat.NeneshRun : null;
            float animT = 0f;

            for (float t = 0f; t < 0.16f; t += Time.unscaledDeltaTime)
            {
                _cg.alpha = Mathf.Clamp01(t / 0.16f);
                UpdateRunner(runFrames, 0f, ref animT);
                yield return null;
            }
            _cg.alpha = 1f;

            var op = SceneManager.LoadSceneAsync(sceneName);
            op.allowSceneActivation = false;

            float elapsed = 0f;
            const float minDuration = 0.72f;
            while (op.progress < 0.9f || elapsed < minDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float realP = Mathf.Clamp01(op.progress / 0.9f);
                float timedP = Mathf.Clamp01(elapsed / minDuration);
                float p = Mathf.Min(realP, timedP);
                _progressFill.fillAmount = p;
                _pctText.text = $"{Mathf.RoundToInt(p * 100f)}%";
                UpdateRunner(runFrames, p, ref animT);
                yield return null;
            }

            _progressFill.fillAmount = 1f;
            _pctText.text = "100%";
            UpdateRunner(runFrames, 1f, ref animT);
            op.allowSceneActivation = true;
            while (!op.isDone)
            {
                UpdateRunner(runFrames, 1f, ref animT);
                yield return null;
            }

            yield return null;
            for (float t = 0f; t < 0.22f; t += Time.unscaledDeltaTime)
            {
                _cg.alpha = 1f - Mathf.Clamp01(t / 0.22f);
                UpdateRunner(runFrames, 1f, ref animT);
                yield return null;
            }

            _cg.alpha = 0f;
            _cg.blocksRaycasts = false;
            _isLoading = false;
        }

        void UpdateRunner(Sprite[] frames, float progress, ref float animT)
        {
            if (_runnerImg == null || frames == null || frames.Length == 0) return;
            animT += Time.unscaledDeltaTime * 13f;
            _runnerImg.sprite = frames[Mathf.FloorToInt(animT) % frames.Length];
            if (_runnerRt != null)
            {
                float x = Mathf.Lerp(-BarWidth * 0.45f, BarWidth * 0.45f, progress);
                _runnerRt.anchoredPosition = new Vector2(x, -38f);
            }
        }
    }
}
