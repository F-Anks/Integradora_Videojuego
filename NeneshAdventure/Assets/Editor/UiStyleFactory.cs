using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using NeneshAdventure.Core;
using NeneshAdventure.UI;

namespace NeneshAdventure.Editor
{
    /// <summary>
    /// Shared uGUI + TMP builder utilities using custom 9-slice pixel-art frames,
    /// guaranteed valid Sprites on Filled bars (never null), and interactive UiButtonJuice.
    /// </summary>
    public static class UiStyleFactory
    {
        public static readonly Color PanelDark = new Color(0.08f, 0.11f, 0.17f, 0.94f);
        public static readonly Color PanelCard = new Color(0.13f, 0.17f, 0.25f, 0.96f);
        public static readonly Color BtnDefault = new Color(0.16f, 0.23f, 0.31f, 1f);
        public static readonly Color BtnPrimary = new Color(0.16f, 0.44f, 0.34f, 1f);
        public static readonly Color BtnDanger = new Color(0.56f, 0.18f, 0.18f, 1f);

        static Sprite _fallbackWhiteSprite;

        public static void EnsureTmpEssentials()
        {
            if (Directory.Exists("Assets/TextMesh Pro")) return;
            string pkgPath = "Library/PackageCache/com.unity.ugui@42f0bd825000/Package Resources/TMP Essential Resources.unitypackage";
            if (!File.Exists(pkgPath))
            {
                var found = Directory.GetFiles("Library/PackageCache", "TMP Essential Resources.unitypackage", SearchOption.AllDirectories);
                if (found.Length > 0) pkgPath = found[0];
            }
            if (File.Exists(pkgPath))
            {
                UnityEditor.AssetPackage.Package.Import(pkgPath, false);
                AssetDatabase.Refresh();
                Debug.Log("[UiStyleFactory] Imported TMP Essential Resources.");
            }
            else
            {
                Debug.LogWarning("[UiStyleFactory] Could not locate TMP Essential Resources.unitypackage.");
            }
        }

        public static Sprite GetSafeBarFillSprite(SpriteCatalog cat = null)
        {
            if (cat == null) cat = SpriteCatalog.Load();
            if (cat != null && cat.UiBarFillWhite != null) return cat.UiBarFillWhite;
            if (_fallbackWhiteSprite == null)
            {
                var tex = new Texture2D(4, 4, TextureFormat.ARGB32, false);
                var cols = new Color[16];
                for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
                tex.SetPixels(cols);
                tex.Apply();
                _fallbackWhiteSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            }
            return _fallbackWhiteSprite;
        }

        public static Canvas CreateCanvas(string name, int sortOrder = 10)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var c = go.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = sortOrder;

            var cs = go.GetComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920, 1080);
            cs.matchWidthOrHeight = 0.5f;
            return c;
        }

        public static void EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null) return;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        public static GameObject CreateFullStretchPanel(Transform parent, string name, Color bg)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = bg;
            return go;
        }

        public static GameObject CreatePanel(Transform parent, string name, Vector2 size, Vector2 pos, Color bg, bool isCard = false)
        {
            var cat = SpriteCatalog.Load();
            Sprite frameSp = cat != null ? (isCard ? cat.UiCardFrame : cat.UiPanelFrame) : null;

            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;

            var img = go.GetComponent<Image>();
            if (frameSp != null)
            {
                img.sprite = frameSp;
                img.type = Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = isCard ? 1.85f : 1.65f;
                img.color = Color.white;
            }
            else
            {
                img.color = bg;
                var ol = go.AddComponent<Outline>();
                ol.effectColor = Palette.BrassGold;
                ol.effectDistance = new Vector2(3f, -3f);
            }
            return go;
        }

        public static (GameObject ribbonGo, TMP_Text label) CreateHeaderRibbon(Transform parent, string name, string text,
            Vector2 pos, Vector2 size, float fontSize = 34f, Color? textColor = null)
        {
            var cat = SpriteCatalog.Load();
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            var img = go.GetComponent<Image>();
            if (cat != null && cat.UiHeaderRibbon != null)
            {
                img.sprite = cat.UiHeaderRibbon;
                img.type = Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = 1.6f;
                img.color = Color.white;
            }
            else
            {
                img.color = BtnDanger;
            }
            img.raycastTarget = false;

            var lbl = CreateText(go.transform, "Label", text, fontSize, textColor ?? Palette.BrassGold, Vector2.zero, size - new Vector2(46f, 8f), TextAlignmentOptions.Center, true);
            return (go, lbl);
        }

        public static ControlsRebindUI BuildControlsRebindWidget(Transform parent, string name, Vector2 pos, Vector2 size)
        {
            var cat = SpriteCatalog.Load();
            var card = CreatePanel(parent, name, size, pos, PanelCard, true);
            var rebind = card.AddComponent<ControlsRebindUI>();

            float halfH = size.y * 0.5f;
            float w = size.x;

            var (_, hdrLbl) = CreateHeaderRibbon(card.transform, "RebindHeaderRibbon", LocalizationTable.Get("bind_header"),
                new Vector2(0f, halfH - 28f), new Vector2(Mathf.Min(w - 30f, 520f), 46f), 22f);
            rebind.HeaderText = hdrLbl;

            rebind.HintText = CreateText(card.transform, "RebindHint", LocalizationTable.Get("bind_hint"), 15,
                new Color(0.84f, 0.88f, 0.94f, 1f), new Vector2(0f, halfH - 64f), new Vector2(w - 36f, 24f));

            string[] actionKeys =
            {
                "act_move_left", "act_move_right", "act_jump",
                "act_attack", "act_block", "act_dash",
                "act_interact", "act_heal", "act_inventory"
            };

            float rowTop = halfH - 96f;
            float rowStep = Mathf.Min(46f, (size.y - 166f) / 9f);
            float labelW = w * 0.52f;
            float keyW = w * 0.36f;

            for (int i = 0; i < 9; i++)
            {
                float ry = rowTop - i * rowStep;
                var actLbl = CreateText(card.transform, $"ActLbl_{i}", LocalizationTable.Get(actionKeys[i]), 18,
                    Palette.UiCream, new Vector2(-w * 0.21f, ry), new Vector2(labelW, 34f), TextAlignmentOptions.Left, true);
                rebind.ActionLabels[i] = actLbl;

                var kGo = new GameObject($"KeyBtn_{i}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(UiButtonJuice));
                kGo.transform.SetParent(card.transform, false);
                var kRt = kGo.GetComponent<RectTransform>();
                kRt.anchorMin = new Vector2(0.5f, 0.5f);
                kRt.anchorMax = new Vector2(0.5f, 0.5f);
                kRt.anchoredPosition = new Vector2(w * 0.24f, ry);
                kRt.sizeDelta = new Vector2(keyW, rowStep - 7f);

                var kImg = kGo.GetComponent<Image>();
                if (cat != null && cat.UiKeycapBadge != null)
                {
                    kImg.sprite = cat.UiKeycapBadge;
                    kImg.type = Image.Type.Sliced;
                    kImg.pixelsPerUnitMultiplier = 2.2f;
                    kImg.color = Color.white;
                }
                else
                {
                    kImg.color = BtnDefault;
                }

                var kLbl = CreateText(kGo.transform, "KeyTxt", $"[{ControlBindingsManager.GetKeyDisplayName((GameAction)i)}]",
                    17, Palette.UiCream, Vector2.zero, new Vector2(keyW - 14f, rowStep - 10f), TextAlignmentOptions.Center, true);

                rebind.KeyButtons[i] = kGo.GetComponent<Button>();
                rebind.KeyButtonImages[i] = kImg;
                rebind.KeyButtonLabels[i] = kLbl;
            }

            var (bReset, lReset) = CreateButton(card.transform, "BtnResetControls", LocalizationTable.Get("bind_reset"),
                new Vector2(0f, -halfH + 34f), new Vector2(320f, 42f), BtnDefault, 17f);
            rebind.ResetButton = bReset;
            rebind.ResetButtonLabel = lReset;

            return rebind;
        }

        public static TMP_Text CreateText(Transform parent, string name, string text, float size, Color color,
            Vector2 pos, Vector2 rectSize, TextAlignmentOptions align = TextAlignmentOptions.Center, bool bold = false)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = rectSize;

            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = color;
            tmp.alignment = align;
            tmp.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.raycastTarget = false;
            return tmp;
        }

        public static (Button btn, TMP_Text label) CreateButton(Transform parent, string name, string text,
            Vector2 pos, Vector2 size, Color bgColor, float fontSize = 25f)
        {
            var cat = SpriteCatalog.Load();
            Sprite btnSp = null;
            if (cat != null)
            {
                if (bgColor == BtnPrimary) btnSp = cat.UiButtonPrimary;
                else if (bgColor == BtnDanger) btnSp = cat.UiButtonDanger;
                else btnSp = cat.UiButtonDefault;
            }

            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(UiButtonJuice));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            var img = go.GetComponent<Image>();
            if (btnSp != null)
            {
                img.sprite = btnSp;
                img.type = Image.Type.Sliced;
                img.pixelsPerUnitMultiplier = 2.2f;
                img.color = Color.white;
            }
            else
            {
                img.color = bgColor;
                var ol = go.AddComponent<Outline>();
                ol.effectColor = Palette.BrassGold;
                ol.effectDistance = new Vector2(2f, -2f);
            }

            var btn = go.GetComponent<Button>();
            var cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.18f, 1.15f, 1.0f, 1f);
            cb.pressedColor = new Color(0.80f, 0.80f, 0.80f, 1f);
            cb.disabledColor = new Color(0.50f, 0.50f, 0.55f, 0.65f);
            btn.colors = cb;

            var lbl = CreateText(go.transform, "Label", text, fontSize, Palette.UiCream, Vector2.zero, size - new Vector2(20f, 8f), TextAlignmentOptions.Center, true);
            return (btn, lbl);
        }

        public static Image CreateBar(Transform parent, string name, Vector2 pos, Vector2 size, Color bgColor, Color fillColor, out Image trailFill)
        {
            var cat = SpriteCatalog.Load();
            Sprite frameSp = cat != null ? cat.UiBarFrame : null;
            Sprite fillSp = GetSafeBarFillSprite(cat);

            var bgGo = new GameObject(name, typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(parent, false);
            var rt = bgGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            var bgImg = bgGo.GetComponent<Image>();
            if (frameSp != null)
            {
                bgImg.sprite = frameSp;
                bgImg.type = Image.Type.Sliced;
                bgImg.pixelsPerUnitMultiplier = 2.8f;
                bgImg.color = Color.white;
            }
            else
            {
                bgImg.color = bgColor;
                var ol = bgGo.AddComponent<Outline>();
                ol.effectColor = Palette.ShadowInk;
                ol.effectDistance = new Vector2(2f, -2f);
            }

            // Secondary damage-trail fill bar behind primary fill
            var trailGo = new GameObject("TrailFill", typeof(RectTransform), typeof(Image));
            trailGo.transform.SetParent(bgGo.transform, false);
            var tRt = trailGo.GetComponent<RectTransform>();
            tRt.anchorMin = Vector2.zero;
            tRt.anchorMax = Vector2.one;
            tRt.offsetMin = new Vector2(5f, 5f);
            tRt.offsetMax = new Vector2(-5f, -5f);
            trailFill = trailGo.GetComponent<Image>();
            trailFill.sprite = fillSp;
            trailFill.color = new Color(1f, 0.85f, 0.36f, 0.85f);
            trailFill.type = Image.Type.Filled;
            trailFill.fillMethod = Image.FillMethod.Horizontal;
            trailFill.fillAmount = 1f;
            trailFill.raycastTarget = false;

            var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(bgGo.transform, false);
            var fRt = fillGo.GetComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = Vector2.one;
            fRt.offsetMin = new Vector2(5f, 5f);
            fRt.offsetMax = new Vector2(-5f, -5f);
            var img = fillGo.GetComponent<Image>();
            img.sprite = fillSp;
            img.color = fillColor;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillAmount = 1f;
            img.raycastTarget = false;
            return img;
        }

        public static Image CreateBar(Transform parent, string name, Vector2 pos, Vector2 size, Color bgColor, Color fillColor)
        {
            var img = CreateBar(parent, name, pos, size, bgColor, fillColor, out var trail);
            if (trail != null) trail.gameObject.SetActive(false);
            return img;
        }

        public static Slider CreateSlider(Transform parent, string name, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Slider));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            var bg = new GameObject("Bg", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(go.transform, false);
            var bRt = bg.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0f, 0.30f);
            bRt.anchorMax = new Vector2(1f, 0.70f);
            bRt.offsetMin = Vector2.zero;
            bRt.offsetMax = Vector2.zero;
            bg.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.10f, 1f);

            var fillArea = new GameObject("FillArea", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var faRt = fillArea.GetComponent<RectTransform>();
            faRt.anchorMin = new Vector2(0f, 0.30f);
            faRt.anchorMax = new Vector2(1f, 0.70f);
            faRt.offsetMin = Vector2.zero;
            faRt.offsetMax = Vector2.zero;

            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            var fRt = fill.GetComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = Vector2.one;
            fRt.offsetMin = Vector2.zero;
            fRt.offsetMax = Vector2.zero;
            fill.GetComponent<Image>().color = Palette.BrassGold;

            var handleArea = new GameObject("HandleArea", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            var haRt = handleArea.GetComponent<RectTransform>();
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.offsetMin = Vector2.zero;
            haRt.offsetMax = Vector2.zero;

            var handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handle.transform.SetParent(handleArea.transform, false);
            handle.GetComponent<RectTransform>().sizeDelta = new Vector2(22f, 34f);
            handle.GetComponent<Image>().color = Palette.UiCream;

            var sl = go.GetComponent<Slider>();
            sl.fillRect = fRt;
            sl.handleRect = handle.GetComponent<RectTransform>();
            sl.minValue = 0f;
            sl.maxValue = 1f;
            sl.value = 0.75f;
            return sl;
        }
    }
}
