using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using NeneshAdventure.Core;

namespace NeneshAdventure.Editor
{
    /// <summary>
    /// Shared uGUI + TMP builder utilities for MainMenu, HUD, Pause, Inventory, Defeat, and Victory screens.
    /// </summary>
    public static class UiStyleFactory
    {
        public static readonly Color PanelDark = new Color(0.07f, 0.10f, 0.16f, 0.94f);
        public static readonly Color PanelCard = new Color(0.12f, 0.16f, 0.24f, 0.96f);
        public static readonly Color BtnDefault = new Color(0.16f, 0.23f, 0.31f, 1f);
        public static readonly Color BtnPrimary = new Color(0.16f, 0.44f, 0.34f, 1f);
        public static readonly Color BtnDanger = new Color(0.56f, 0.18f, 0.18f, 1f);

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

        public static GameObject CreatePanel(Transform parent, string name, Vector2 size, Vector2 pos, Color bg)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Outline));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;
            go.GetComponent<Image>().color = bg;
            var ol = go.GetComponent<Outline>();
            ol.effectColor = Palette.BrassGold;
            ol.effectDistance = new Vector2(3f, -3f);
            return go;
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
            return tmp;
        }

        public static (Button btn, TMP_Text label) CreateButton(Transform parent, string name, string text,
            Vector2 pos, Vector2 size, Color bgColor, float fontSize = 25f)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(Outline));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            go.GetComponent<Image>().color = bgColor;
            var ol = go.GetComponent<Outline>();
            ol.effectColor = Palette.BrassGold;
            ol.effectDistance = new Vector2(2f, -2f);

            var btn = go.GetComponent<Button>();
            var cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(1.18f, 1.15f, 1.0f, 1f);
            cb.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            btn.colors = cb;

            var lbl = CreateText(go.transform, "Label", text, fontSize, Palette.UiCream, Vector2.zero, size - new Vector2(18f, 6f), TextAlignmentOptions.Center, true);
            return (btn, lbl);
        }

        public static Image CreateBar(Transform parent, string name, Vector2 pos, Vector2 size, Color bgColor, Color fillColor)
        {
            var bgGo = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Outline));
            bgGo.transform.SetParent(parent, false);
            var rt = bgGo.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            bgGo.GetComponent<Image>().color = bgColor;
            var ol = bgGo.GetComponent<Outline>();
            ol.effectColor = Palette.ShadowInk;
            ol.effectDistance = new Vector2(2f, -2f);

            var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(bgGo.transform, false);
            var fRt = fillGo.GetComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = Vector2.one;
            fRt.offsetMin = new Vector2(3f, 3f);
            fRt.offsetMax = new Vector2(-3f, -3f);
            var img = fillGo.GetComponent<Image>();
            img.color = fillColor;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillAmount = 1f;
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
            bRt.anchorMin = new Vector2(0f, 0.32f);
            bRt.anchorMax = new Vector2(1f, 0.68f);
            bRt.offsetMin = Vector2.zero;
            bRt.offsetMax = Vector2.zero;
            bg.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.10f, 1f);

            var fillArea = new GameObject("FillArea", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var faRt = fillArea.GetComponent<RectTransform>();
            faRt.anchorMin = new Vector2(0f, 0.32f);
            faRt.anchorMax = new Vector2(1f, 0.68f);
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
            handle.GetComponent<RectTransform>().sizeDelta = new Vector2(22f, 32f);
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
