using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using NeneshAdventure.Animation;
using NeneshAdventure.Core;
using NeneshAdventure.UI;

namespace NeneshAdventure.Editor
{
    /// <summary>
    /// Builds Assets/Scenes/MainMenu.unity with animated 8-bit backdrop, Title Screen,
    /// 6-Biome Level Select, Options & Controls (Space = Jump), and Credits.
    /// Also updates EditorBuildSettings to [MainMenu, C1_IntroTupu, L1_Bosque].
    /// </summary>
    public static class MainMenuSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/MainMenu.unity";

        [MenuItem("Nenesh/Build MainMenu Scene")]
        public static void BuildMainMenuScene()
        {
            UiStyleFactory.EnsureTmpEssentials();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cat = SpriteCatalogBuilder.BuildCatalog();

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 1.5f, -10f);
            var cam = camGo.GetComponent<Camera>();
            cam.backgroundColor = new Color(0.11f, 0.17f, 0.22f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.orthographicSize = 5.4f;
            Sorting2DHelper.ConfigureOrthographicCamera(cam);

            BuildMenuBackdrop(cat);

            UiStyleFactory.EnsureEventSystem();
            var canvas = UiStyleFactory.CreateCanvas("MainMenuCanvas", 10);
            var ctrl = canvas.gameObject.AddComponent<MainMenuController>();

            BuildTitlePanel(canvas.transform, ctrl, cat);
            BuildLevelSelectPanel(canvas.transform, ctrl, cat);
            BuildOptionsPanel(canvas.transform, ctrl);
            BuildCreditsPanel(canvas.transform, ctrl);

            EditorSceneManager.SaveScene(scene, ScenePath);
            UpdateBuildSettings();
            AssetDatabase.SaveAssets();
            Debug.Log("[MainMenuSceneBuilder] Saved " + ScenePath);
        }

        static void BuildMenuBackdrop(SpriteCatalog cat)
        {
            if (cat == null) return;
            var root = new GameObject("MenuBackdrop");

            SpawnSprite(root.transform, "Sky", cat.BgForestSky, new Vector3(0f, 1.5f, 0f), new Vector3(2.8f, 2.8f, 1f), Sorting2DHelper.BandSky);
            SpawnSprite(root.transform, "Castle", cat.BgCastleSilhouette, new Vector3(5.6f, 2.1f, 0f), new Vector3(1.8f, 1.8f, 1f), Sorting2DHelper.BandFarBg, -1);
            SpawnSprite(root.transform, "TreesFar", cat.BgForestTreesFar, new Vector3(0f, 1.4f, 0f), new Vector3(2.6f, 2.2f, 1f), Sorting2DHelper.BandFarBg, 2);
            SpawnSprite(root.transform, "TreesMid", cat.BgForestTreesMid, new Vector3(0f, 0.7f, 0f), new Vector3(2.6f, 2.0f, 1f), Sorting2DHelper.BandMidBg);

            if (cat.TileForestGround != null)
            {
                var gGo = new GameObject("MenuGround", typeof(SpriteRenderer));
                gGo.transform.SetParent(root.transform, false);
                gGo.transform.position = new Vector3(0f, -3.0f, 0f);
                var gSr = gGo.GetComponent<SpriteRenderer>();
                gSr.sprite = cat.TileForestGround;
                gSr.drawMode = SpriteDrawMode.Tiled;
                gSr.size = new Vector2(22f, 1.0f);
                Sorting2DHelper.ApplyOrder(gSr, Sorting2DHelper.BandGround);

                var subGo = new GameObject("MenuSubSoil", typeof(SpriteRenderer));
                subGo.transform.SetParent(root.transform, false);
                subGo.transform.position = new Vector3(0f, -4.4f, 0f);
                subGo.transform.localScale = new Vector3(22f, 2.2f, 1f);
                var subSr = subGo.GetComponent<SpriteRenderer>();
                subSr.sprite = cat.TileForestGround;
                subSr.color = new Color(0.18f, 0.11f, 0.06f, 1f);
                Sorting2DHelper.ApplyOrder(subSr, Sorting2DHelper.BandGround, -2);
            }

            var neneshGo = new GameObject("MenuNenesh", typeof(SpriteRenderer), typeof(SpriteFrameAnimator2D));
            neneshGo.transform.SetParent(root.transform, false);
            neneshGo.transform.position = new Vector3(-6.2f, -2.5f, 0f);
            neneshGo.transform.localScale = Vector3.one * 1.85f;
            var nAnim = neneshGo.GetComponent<SpriteFrameAnimator2D>();
            nAnim.RegisterClip("Idle", cat.NeneshIdle, 3.5f, true);
            Sorting2DHelper.ApplyHierarchyOrder(neneshGo.transform, Sorting2DHelper.BandPlayer);

            var sicseGo = new GameObject("MenuSicse", typeof(SpriteRenderer), typeof(SpriteFrameAnimator2D));
            sicseGo.transform.SetParent(root.transform, false);
            sicseGo.transform.position = new Vector3(-4.2f, -2.5f, 0f);
            sicseGo.transform.localScale = new Vector3(-1.55f, 1.55f, 1f);
            var sAnim = sicseGo.GetComponent<SpriteFrameAnimator2D>();
            sAnim.RegisterClip("Idle", cat.SicseIdle, 3f, true);
            Sorting2DHelper.ApplyHierarchyOrder(sicseGo.transform, Sorting2DHelper.BandFauna);
        }

        static void SpawnSprite(Transform parent, string name, Sprite sp, Vector3 pos, Vector3 scale, int order, int sub = 0)
        {
            if (sp == null) return;
            var go = new GameObject(name, typeof(SpriteRenderer));
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = sp;
            Sorting2DHelper.ApplyOrder(sr, order, sub);
        }

        static void BuildTitlePanel(Transform root, MainMenuController ctrl, SpriteCatalog cat)
        {
            var panel = UiStyleFactory.CreateFullStretchPanel(root, "TitlePanel", new Color(0f, 0f, 0f, 0.12f));
            ctrl.TitlePanel = panel;

            if (cat != null && cat.UiTitleLogo != null)
            {
                var logoGo = new GameObject("LogoEmblem", typeof(RectTransform), typeof(Image));
                logoGo.transform.SetParent(panel.transform, false);
                var lRt = logoGo.GetComponent<RectTransform>();
                lRt.anchorMin = new Vector2(0.5f, 0.5f);
                lRt.anchorMax = new Vector2(0.5f, 0.5f);
                lRt.anchoredPosition = new Vector2(0f, 345f);
                lRt.sizeDelta = new Vector2(240f, 140f);
                var img = logoGo.GetComponent<Image>();
                img.sprite = cat.UiTitleLogo;
                img.preserveAspect = true;
            }

            var title = UiStyleFactory.CreateText(panel.transform, "GameTitle", "NENESH ADVENTURE", 68, Palette.BrassGold, new Vector2(0f, 232f), new Vector2(1100f, 84f), TMPro.TextAlignmentOptions.Center, true);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = title, Key = "game_title" });

            var sub = UiStyleFactory.CreateText(panel.transform, "GameSubtitle", "El Bosque de Tupu", 28, Palette.UiCream, new Vector2(0f, 174f), new Vector2(800f, 44f));
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = sub, Key = "game_subtitle" });

            var menuBox = UiStyleFactory.CreatePanel(panel.transform, "MenuButtons", new Vector2(460f, 460f), new Vector2(0f, -95f), UiStyleFactory.PanelDark);

            var (bPlay, lPlay) = UiStyleFactory.CreateButton(menuBox.transform, "BtnPlay", "JUGAR NIVEL 1", new Vector2(0f, 170f), new Vector2(390f, 62f), UiStyleFactory.BtnPrimary, 26f);
            UnityEventTools.AddPersistentListener(bPlay.onClick, ctrl.PlayLevel1);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lPlay, Key = "menu_play" });

            var (bLevels, lLevels) = UiStyleFactory.CreateButton(menuBox.transform, "BtnLevels", "MAPA DE NIVELES", new Vector2(0f, 96f), new Vector2(390f, 56f), UiStyleFactory.BtnDefault, 23f);
            UnityEventTools.AddPersistentListener(bLevels.onClick, ctrl.ShowLevelSelect);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lLevels, Key = "menu_levels" });

            var (bIntro, lIntro) = UiStyleFactory.CreateButton(menuBox.transform, "BtnIntro", "VER INTRO (C1)", new Vector2(0f, 26f), new Vector2(390f, 56f), UiStyleFactory.BtnDefault, 23f);
            UnityEventTools.AddPersistentListener(bIntro.onClick, ctrl.WatchIntroC1);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lIntro, Key = "menu_intro" });

            var (bOpt, lOpt) = UiStyleFactory.CreateButton(menuBox.transform, "BtnOptions", "OPCIONES Y CONTROLES", new Vector2(0f, -44f), new Vector2(390f, 56f), UiStyleFactory.BtnDefault, 22f);
            UnityEventTools.AddPersistentListener(bOpt.onClick, ctrl.ShowOptions);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lOpt, Key = "menu_options" });

            var (bCred, lCred) = UiStyleFactory.CreateButton(menuBox.transform, "BtnCredits", "CRÉDITOS", new Vector2(0f, -114f), new Vector2(390f, 56f), UiStyleFactory.BtnDefault, 23f);
            UnityEventTools.AddPersistentListener(bCred.onClick, ctrl.ShowCredits);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lCred, Key = "menu_credits" });

            var (bQuit, lQuit) = UiStyleFactory.CreateButton(menuBox.transform, "BtnQuit", "SALIR", new Vector2(0f, -184f), new Vector2(390f, 52f), UiStyleFactory.BtnDanger, 23f);
            UnityEventTools.AddPersistentListener(bQuit.onClick, ctrl.QuitGame);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lQuit, Key = "menu_quit" });
        }

        static void BuildLevelSelectPanel(Transform root, MainMenuController ctrl, SpriteCatalog cat)
        {
            var dim = UiStyleFactory.CreateFullStretchPanel(root, "LevelSelectPanel", new Color(0.04f, 0.06f, 0.10f, 0.88f));
            ctrl.LevelSelectPanel = dim;

            var card = UiStyleFactory.CreatePanel(dim.transform, "LevelSelectBox", new Vector2(1420f, 820f), Vector2.zero, UiStyleFactory.PanelDark);
            var header = UiStyleFactory.CreateText(card.transform, "Header", "MAPA DEL REINO", 44, Palette.BrassGold, new Vector2(0f, 355f), new Vector2(1000f, 60f), TMPro.TextAlignmentOptions.Center, true);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = header, Key = "levels_title" });

            string[] nameKeys = { "biome_1_name", "biome_2_name", "biome_3_name", "biome_4_name", "biome_5_name", "biome_6_name" };
            for (int i = 0; i < 6; i++)
            {
                int col = i % 3;
                int row = i / 3;
                Vector2 pos = new Vector2((col - 1) * 435f, row == 0 ? 125f : -165f);
                bool unlocked = (i == 0);

                var slot = UiStyleFactory.CreatePanel(card.transform, $"BiomeSlot_{i + 1}", new Vector2(390f, 255f), pos, UiStyleFactory.PanelCard);

                if (cat != null && cat.BiomeCards != null && i < cat.BiomeCards.Length && cat.BiomeCards[i] != null)
                {
                    var imgGo = new GameObject("Art", typeof(RectTransform), typeof(Image));
                    imgGo.transform.SetParent(slot.transform, false);
                    var aRt = imgGo.GetComponent<RectTransform>();
                    aRt.anchorMin = new Vector2(0.5f, 0.5f);
                    aRt.anchorMax = new Vector2(0.5f, 0.5f);
                    aRt.anchoredPosition = new Vector2(0f, 24f);
                    aRt.sizeDelta = new Vector2(350f, 138f);
                    var img = imgGo.GetComponent<Image>();
                    img.sprite = cat.BiomeCards[i];
                    img.preserveAspect = false;
                    if (!unlocked) img.color = new Color(0.45f, 0.45f, 0.52f, 1f);
                }

                var titleTmp = UiStyleFactory.CreateText(slot.transform, "Title", LocalizationTable.Get(nameKeys[i]), 24, Palette.BrassGold, new Vector2(0f, 106f), new Vector2(360f, 34f), TMPro.TextAlignmentOptions.Center, true);
                ctrl.TextBindings.Add(new LocalizedTextBinding { Target = titleTmp, Key = nameKeys[i] });

                if (unlocked)
                {
                    var (bGo, lGo) = UiStyleFactory.CreateButton(slot.transform, "PlayBtn", "JUGAR NIVEL 1", new Vector2(0f, -86f), new Vector2(330f, 48f), UiStyleFactory.BtnPrimary, 21f);
                    UnityEventTools.AddPersistentListener(bGo.onClick, ctrl.PlayLevel1);
                    ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lGo, Key = "menu_play" });
                }
                else
                {
                    if (cat != null && cat.IconLock != null)
                    {
                        var lockGo = new GameObject("Lock", typeof(RectTransform), typeof(Image));
                        lockGo.transform.SetParent(slot.transform, false);
                        var lkRt = lockGo.GetComponent<RectTransform>();
                        lkRt.anchoredPosition = new Vector2(0f, 24f);
                        lkRt.sizeDelta = new Vector2(46f, 46f);
                        lockGo.GetComponent<Image>().sprite = cat.IconLock;
                        lockGo.GetComponent<Image>().preserveAspect = true;
                    }
                    var soonTmp = UiStyleFactory.CreateText(slot.transform, "Locked", LocalizationTable.Get("coming_soon"), 21, new Color(0.75f, 0.78f, 0.85f, 1f), new Vector2(0f, -86f), new Vector2(330f, 42f));
                    ctrl.TextBindings.Add(new LocalizedTextBinding { Target = soonTmp, Key = "coming_soon" });
                }
            }

            var (bBack, lBack) = UiStyleFactory.CreateButton(card.transform, "BtnBack", "VOLVER", new Vector2(0f, -352f), new Vector2(280f, 54f), UiStyleFactory.BtnDanger, 24f);
            UnityEventTools.AddPersistentListener(bBack.onClick, ctrl.ShowTitle);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lBack, Key = "btn_back" });

            dim.SetActive(false);
        }

        static void BuildOptionsPanel(Transform root, MainMenuController ctrl)
        {
            var dim = UiStyleFactory.CreateFullStretchPanel(root, "OptionsPanel", new Color(0.04f, 0.06f, 0.10f, 0.88f));
            ctrl.OptionsPanel = dim;

            var card = UiStyleFactory.CreatePanel(dim.transform, "OptionsBox", new Vector2(1240f, 760f), Vector2.zero, UiStyleFactory.PanelDark);
            var hdr = UiStyleFactory.CreateText(card.transform, "Header", "OPCIONES Y CONTROLES", 42, Palette.BrassGold, new Vector2(0f, 322f), new Vector2(1000f, 56f), TMPro.TextAlignmentOptions.Center, true);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = hdr, Key = "opt_title" });

            var lMaster = UiStyleFactory.CreateText(card.transform, "LblMaster", "Volumen General", 24, Palette.UiCream, new Vector2(-310f, 215f), new Vector2(460f, 36f), TMPro.TextAlignmentOptions.Left);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lMaster, Key = "opt_master" });
            ctrl.MasterSlider = UiStyleFactory.CreateSlider(card.transform, "MasterSlider", new Vector2(-310f, 175f), new Vector2(460f, 34f));

            var lMusic = UiStyleFactory.CreateText(card.transform, "LblMusic", "Volumen Música", 24, Palette.UiCream, new Vector2(-310f, 110f), new Vector2(460f, 36f), TMPro.TextAlignmentOptions.Left);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lMusic, Key = "opt_music" });
            ctrl.MusicSlider = UiStyleFactory.CreateSlider(card.transform, "MusicSlider", new Vector2(-310f, 70f), new Vector2(460f, 34f));

            var lSfx = UiStyleFactory.CreateText(card.transform, "LblSfx", "Volumen Efectos", 24, Palette.UiCream, new Vector2(-310f, 5f), new Vector2(460f, 36f), TMPro.TextAlignmentOptions.Left);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lSfx, Key = "opt_sfx" });
            ctrl.SfxSlider = UiStyleFactory.CreateSlider(card.transform, "SfxSlider", new Vector2(-310f, -35f), new Vector2(460f, 34f));

            var lLang = UiStyleFactory.CreateText(card.transform, "LblLang", "Idioma", 24, Palette.UiCream, new Vector2(-310f, -110f), new Vector2(460f, 36f), TMPro.TextAlignmentOptions.Left);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lLang, Key = "opt_lang" });
            var (bLang, lLangVal) = UiStyleFactory.CreateButton(card.transform, "BtnLanguage", "ES", new Vector2(-310f, -162f), new Vector2(260f, 54f), UiStyleFactory.BtnPrimary, 26f);
            ctrl.LanguageValueText = lLangVal;
            UnityEventTools.AddPersistentListener(bLang.onClick, ctrl.CycleLanguage);

            var ctrlCard = UiStyleFactory.CreatePanel(card.transform, "ControlsCard", new Vector2(560f, 430f), new Vector2(275f, 30f), UiStyleFactory.PanelCard);
            var ctrlHdr = UiStyleFactory.CreateText(ctrlCard.transform, "CtrlHeader", "CONTROLES PC", 28, Palette.BrassGold, new Vector2(0f, 175f), new Vector2(500f, 42f), TMPro.TextAlignmentOptions.Center, true);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = ctrlHdr, Key = "ctrl_header" });

            var ctrlBody = UiStyleFactory.CreateText(ctrlCard.transform, "CtrlBody", LocalizationTable.Get("ctrl_list"), 23, Palette.UiCream, new Vector2(0f, -20f), new Vector2(500f, 320f), TMPro.TextAlignmentOptions.Left);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = ctrlBody, Key = "ctrl_list" });

            var (bBack, lBack) = UiStyleFactory.CreateButton(card.transform, "BtnBack", "VOLVER", new Vector2(0f, -310f), new Vector2(280f, 54f), UiStyleFactory.BtnDanger, 24f);
            UnityEventTools.AddPersistentListener(bBack.onClick, ctrl.ShowTitle);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lBack, Key = "btn_back" });

            dim.SetActive(false);
        }

        static void BuildCreditsPanel(Transform root, MainMenuController ctrl)
        {
            var dim = UiStyleFactory.CreateFullStretchPanel(root, "CreditsPanel", new Color(0.04f, 0.06f, 0.10f, 0.88f));
            ctrl.CreditsPanel = dim;

            var card = UiStyleFactory.CreatePanel(dim.transform, "CreditsBox", new Vector2(920f, 620f), Vector2.zero, UiStyleFactory.PanelDark);
            var hdr = UiStyleFactory.CreateText(card.transform, "Header", "CRÉDITOS", 42, Palette.BrassGold, new Vector2(0f, 242f), new Vector2(820f, 56f), TMPro.TextAlignmentOptions.Center, true);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = hdr, Key = "credits_title" });

            var body = UiStyleFactory.CreateText(card.transform, "Body", LocalizationTable.Get("credits_body"), 27, Palette.UiCream, new Vector2(0f, 10f), new Vector2(820f, 360f), TMPro.TextAlignmentOptions.Center);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = body, Key = "credits_body" });

            var (bBack, lBack) = UiStyleFactory.CreateButton(card.transform, "BtnBack", "VOLVER", new Vector2(0f, -238f), new Vector2(280f, 54f), UiStyleFactory.BtnDanger, 24f);
            UnityEventTools.AddPersistentListener(bBack.onClick, ctrl.ShowTitle);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lBack, Key = "btn_back" });

            dim.SetActive(false);
        }

        static void UpdateBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/C1_IntroTupu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/L1_Bosque.unity", true)
            };
        }
    }
}
