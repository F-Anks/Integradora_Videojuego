using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using NeneshAdventure.Animation;
using NeneshAdventure.Core;
using NeneshAdventure.UI;
using NeneshAdventure.World;

namespace NeneshAdventure.Editor
{
    /// <summary>
    /// Builds Assets/Scenes/MainMenu.unity with a living animated 2D forest backdrop
    /// (drifting sky clouds, wind-swaying foliage, shimmering sunbeams, autonomous battle showcase
    /// centered cleanly on the right 68%), left-aligned sculpted medieval Title UI,
    /// 6-Biome Level Select, Interactive Control Rebinding Options, and Credits.
    /// Sets EditorBuildSettings to [0: C1_IntroTupu, 1: MainMenu, 2: L1_Bosque].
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
            camGo.transform.position = new Vector3(0.6f, 1.15f, -10f);
            var cam = camGo.GetComponent<Camera>();
            cam.backgroundColor = new Color(0.08f, 0.16f, 0.22f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.orthographicSize = 5.0f;
            Sorting2DHelper.ConfigureOrthographicCamera(cam);

            var vfxGo = new GameObject("WorldVfxPool", typeof(WorldVfxPool2D));
            vfxGo.GetComponent<WorldVfxPool2D>().SetCaveAtmosphere(false);

            BuildLiveMenuBackdrop(cat, camGo.transform);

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
            Debug.Log("[MainMenuSceneBuilder] Built sculpted live MainMenu at " + ScenePath);
        }

        static void BuildLiveMenuBackdrop(SpriteCatalog cat, Transform camTransform)
        {
            if (cat == null) return;
            var root = new GameObject("MenuLiveBackdrop");

            var skyLayer = new GameObject("MenuSkyLayer", typeof(ParallaxLayer2D));
            skyLayer.transform.SetParent(root.transform, false);
            skyLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.88f;
            for (int x = -22; x <= 22; x += 22)
                SpawnSprite(skyLayer.transform, $"Sky_{x}", cat.BgForestSky, new Vector3(x, 1.8f, 0f), new Vector3(2.4f, 2.2f, 1f), Sorting2DHelper.BandSky);

            // Drifting Clouds
            for (int i = 0; i < 6; i++)
            {
                Sprite cldSp = (i % 2 == 0) ? cat.BgCloudDriftA : cat.BgCloudDriftB;
                if (cldSp == null) continue;
                var cldGo = SpawnSprite(skyLayer.transform, $"MenuCloud_{i}", cldSp,
                    new Vector3(-20f + i * 9.5f, 3.6f + (i % 3) * 0.9f, 0f),
                    Vector3.one * (1.25f + (i % 2) * 0.25f), Sorting2DHelper.BandSky, 2);
                var drift = cldGo.AddComponent<CloudDrift2D>();
                drift.Speed = 0.45f + (i % 3) * 0.16f;
                drift.MinX = -26f;
                drift.MaxX = 28f;
            }

            var ridgeLayer = new GameObject("MenuRidgeLayer", typeof(ParallaxLayer2D));
            ridgeLayer.transform.SetParent(root.transform, false);
            ridgeLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.70f;
            for (int x = -20; x <= 20; x += 20)
                SpawnSprite(ridgeLayer.transform, $"Ridge_{x}", cat.BgMountainRidgeFar, new Vector3(x, 0.8f, 0f), new Vector3(2.2f, 2.0f, 1f), Sorting2DHelper.BandFarBg, -3);
            SpawnSprite(ridgeLayer.transform, "Castle", cat.BgCastleSilhouette, new Vector3(7.5f, 1.4f, 0f), new Vector3(1.55f, 1.55f, 1f), Sorting2DHelper.BandFarBg, -1);

            var farTrees = new GameObject("MenuFarTrees", typeof(ParallaxLayer2D));
            farTrees.transform.SetParent(root.transform, false);
            farTrees.GetComponent<ParallaxLayer2D>().FactorX = 0.50f;
            for (int x = -20; x <= 20; x += 20)
                SpawnSprite(farTrees.transform, $"FarTrees_{x}", cat.BgForestTreesFar, new Vector3(x, 0.6f, 0f), new Vector3(2.1f, 1.9f, 1f), Sorting2DHelper.BandFarBg, 1);

            var midTrees = new GameObject("MenuMidTrees", typeof(ParallaxLayer2D));
            midTrees.transform.SetParent(root.transform, false);
            midTrees.GetComponent<ParallaxLayer2D>().FactorX = 0.25f;
            for (int x = -18; x <= 18; x += 18)
            {
                var mt = SpawnSprite(midTrees.transform, $"MidTrees_{x}", cat.BgForestTreesMid, new Vector3(x, 0.2f, 0f), new Vector3(2.0f, 1.85f, 1f), Sorting2DHelper.BandMidBg);
                var sw = mt.AddComponent<WindSway2D>();
                sw.AngleAmplitude = 1.0f;
                sw.Frequency = 1.0f;
                sw.PhaseOffset = x * 0.3f;

                var sh = SpawnSprite(midTrees.transform, $"Shafts_{x}", cat.BgCanopyLightShafts, new Vector3(x + 2f, 1.4f, 0f), new Vector3(2.2f, 1.8f, 1f), Sorting2DHelper.BandMidBg, 4);
                var shm = sh.AddComponent<SunbeamShimmer2D>();
                shm.PhaseOffset = x * 0.4f;
            }

            // Detailed Forest Ground + Textured SubSoil
            if (cat.TileForestGround != null)
            {
                var gGo = new GameObject("MenuGround", typeof(SpriteRenderer));
                gGo.transform.SetParent(root.transform, false);
                gGo.transform.position = new Vector3(0f, -2.9f, 0f);
                var gSr = gGo.GetComponent<SpriteRenderer>();
                gSr.sprite = cat.TileForestGround;
                gSr.drawMode = SpriteDrawMode.Tiled;
                gSr.size = new Vector2(52f, 2.0f);
                Sorting2DHelper.ApplyOrder(gSr, Sorting2DHelper.BandGround);

                var subSrGo = new GameObject("MenuSubSoil", typeof(SpriteRenderer));
                subSrGo.transform.SetParent(root.transform, false);
                subSrGo.transform.position = new Vector3(0f, -4.9f, 0f);
                var subSr = subSrGo.GetComponent<SpriteRenderer>();
                subSr.sprite = cat.TileSubSoilDeep != null ? cat.TileSubSoilDeep : cat.TileForestGround;
                subSr.drawMode = SpriteDrawMode.Tiled;
                subSr.size = new Vector2(52f, 2.2f);
                Sorting2DHelper.ApplyOrder(subSr, Sorting2DHelper.BandGround, -2);
            }

            // Swaying Hero Trees & Showcase Props framed on center-right
            AddSway(SpawnSprite(root.transform, "HeroOak_L", cat.PropHeroTreeOak, new Vector3(-3.8f, -2.4f, 0f), Vector3.one * 1.32f, Sorting2DHelper.BandProps, -1), 1.4f, 0.2f);
            AddSway(SpawnSprite(root.transform, "HeroPine_R", cat.PropHeroTreePine, new Vector3(12.2f, -2.4f, 0f), Vector3.one * 1.38f, Sorting2DHelper.BandProps, -1), 1.5f, 1.4f);
            AddSway(SpawnSprite(root.transform, "Bush_A", cat.PropBushBerry, new Vector3(-4.6f, -2.4f, 0f), Vector3.one * 1.15f, Sorting2DHelper.BandProps, 1), 2.0f, 0.8f);
            AddSway(SpawnSprite(root.transform, "Fern_A", cat.PropFernCluster, new Vector3(3.4f, -2.4f, 0f), Vector3.one * 1.15f, Sorting2DHelper.BandProps, 2), 2.4f, 1.9f);
            SpawnSprite(root.transform, "Rock_A", cat.PropMossyRock, new Vector3(12.8f, -2.4f, 0f), Vector3.one * 1.2f, Sorting2DHelper.BandProps, 1);
            SpawnSprite(root.transform, "Mush_A", cat.PropMushrooms, new Vector3(-1.2f, -2.4f, 0f), Vector3.one * 1.0f, Sorting2DHelper.BandProps, 2);

            if (cat.TileForestPlatform != null)
            {
                var pGo = new GameObject("MenuPlatform", typeof(SpriteRenderer));
                pGo.transform.SetParent(root.transform, false);
                pGo.transform.position = new Vector3(2.2f, -0.35f, 0f);
                var pSr = pGo.GetComponent<SpriteRenderer>();
                pSr.sprite = cat.TileForestPlatform;
                pSr.drawMode = SpriteDrawMode.Tiled;
                pSr.size = new Vector2(4.4f, 0.7f);
                Sorting2DHelper.ApplyOrder(pSr, Sorting2DHelper.BandGround, 1);
            }

            if (cat.PropCampfire != null && cat.PropCampfire.Length > 0)
            {
                var cfGo = new GameObject("MenuCampfire", typeof(SpriteRenderer), typeof(AnimatedProp2D));
                cfGo.transform.SetParent(root.transform, false);
                cfGo.transform.position = new Vector3(-0.2f, -2.4f, 0f);
                cfGo.transform.localScale = Vector3.one * 1.35f;
                var cfAnim = cfGo.GetComponent<AnimatedProp2D>();
                cfAnim.Frames = cat.PropCampfire;
                cfAnim.Fps = 8f;
                if (cat.VfxSoftGlow != null)
                {
                    var gGo = new GameObject("Glow", typeof(SpriteRenderer));
                    gGo.transform.SetParent(cfGo.transform, false);
                    gGo.transform.localPosition = new Vector3(0f, 0.7f, 0f);
                    var gSr = gGo.GetComponent<SpriteRenderer>();
                    gSr.sprite = cat.VfxSoftGlow;
                    cfAnim.GlowRenderer = gSr;
                    Sorting2DHelper.ApplyOrder(gSr, Sorting2DHelper.BandInteractables, -1);
                }
                Sorting2DHelper.ApplyOrder(cfGo.GetComponent<SpriteRenderer>(), Sorting2DHelper.BandInteractables);
            }

            var fgLayer = new GameObject("MenuFgSilhouettes", typeof(ParallaxLayer2D));
            fgLayer.transform.SetParent(root.transform, false);
            fgLayer.GetComponent<ParallaxLayer2D>().FactorX = -0.15f;
            for (int x = -16; x <= 18; x += 8)
                AddSway(SpawnSprite(fgLayer.transform, $"FgBush_{x}", cat.FgSilhouetteBush, new Vector3(x, -3.2f, 0f), new Vector3(1.6f, 1.35f, 1f), Sorting2DHelper.BandForeground), 2.2f, x * 0.35f);

            // Live Choreography Actors centered in open showcase space
            var neneshGo = new GameObject("MenuDemo_Nenesh", typeof(SpriteRenderer), typeof(SpriteFrameAnimator2D));
            neneshGo.transform.SetParent(root.transform, false);
            neneshGo.transform.position = new Vector3(-2.0f, -2.4f, 0f);
            neneshGo.transform.localScale = Vector3.one * 1.25f;
            Sorting2DHelper.ApplyHierarchyOrder(neneshGo.transform, Sorting2DHelper.BandPlayer);

            var sicseGo = new GameObject("MenuDemo_Sicse", typeof(SpriteRenderer), typeof(SpriteFrameAnimator2D));
            sicseGo.transform.SetParent(root.transform, false);
            sicseGo.transform.position = new Vector3(1.1f, -2.4f, 0f);
            sicseGo.transform.localScale = Vector3.one * 1.15f;
            var sAnim = sicseGo.GetComponent<SpriteFrameAnimator2D>();
            sAnim.RegisterClip("Idle", cat.SicseIdle, 4.5f, true);
            Sorting2DHelper.ApplyHierarchyOrder(sicseGo.transform, Sorting2DHelper.BandFauna);

            var wolfGo = new GameObject("MenuDemo_Wolf", typeof(SpriteRenderer), typeof(SpriteFrameAnimator2D));
            wolfGo.transform.SetParent(root.transform, false);
            wolfGo.transform.position = new Vector3(7.8f, -2.4f, 0f);
            wolfGo.transform.localScale = Vector3.one * 1.2f;
            Sorting2DHelper.ApplyHierarchyOrder(wolfGo.transform, Sorting2DHelper.BandEnemies);

            var raiderGo = new GameObject("MenuDemo_Raider", typeof(SpriteRenderer), typeof(SpriteFrameAnimator2D));
            raiderGo.transform.SetParent(root.transform, false);
            raiderGo.transform.position = new Vector3(10.8f, -2.4f, 0f);
            raiderGo.transform.localScale = Vector3.one * 1.2f;
            Sorting2DHelper.ApplyHierarchyOrder(raiderGo.transform, Sorting2DHelper.BandEnemies);

            var birdGo = new GameObject("MenuDemo_Bird", typeof(SpriteRenderer), typeof(SpriteFrameAnimator2D), typeof(AmbientFauna2D));
            birdGo.transform.SetParent(root.transform, false);
            birdGo.transform.position = new Vector3(4.5f, 3.3f, 0f);
            birdGo.GetComponent<AmbientFauna2D>().Kind = FaunaKind.Bird;
            birdGo.GetComponent<AmbientFauna2D>().PatrolDistance = 6.5f;

            var dirGo = new GameObject("MenuLiveBackdropDirector", typeof(MenuLiveBackdropDirector));
            var dir = dirGo.GetComponent<MenuLiveBackdropDirector>();
            dir.CameraTransform = camTransform;
            dir.DemoNenesh = neneshGo.transform;
            dir.DemoSicse = sicseGo.transform;
            dir.DemoWolf = wolfGo.transform;
            dir.DemoRaider = raiderGo.transform;
        }

        static GameObject SpawnSprite(Transform parent, string name, Sprite sp, Vector3 pos, Vector3 scale, int order, int sub = 0)
        {
            var go = new GameObject(name, typeof(SpriteRenderer));
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = sp;
            Sorting2DHelper.ApplyOrder(sr, order, sub);
            return go;
        }

        static void AddSway(GameObject go, float amp, float phase)
        {
            if (go == null) return;
            var sw = go.AddComponent<WindSway2D>();
            sw.AngleAmplitude = amp;
            sw.PhaseOffset = phase;
        }

        static void BuildTitlePanel(Transform root, MainMenuController ctrl, SpriteCatalog cat)
        {
            // Clear overlay so live forest combat shines completely unobstructed on center & right!
            var panel = UiStyleFactory.CreateFullStretchPanel(root, "TitlePanel", new Color(0f, 0f, 0f, 0f));
            ctrl.TitlePanel = panel;

            const float colX = -610f;

            if (cat != null && cat.UiTitleLogo != null)
            {
                var logoGo = new GameObject("LogoEmblem", typeof(RectTransform), typeof(Image));
                logoGo.transform.SetParent(panel.transform, false);
                var lRt = logoGo.GetComponent<RectTransform>();
                lRt.anchorMin = new Vector2(0.5f, 0.5f);
                lRt.anchorMax = new Vector2(0.5f, 0.5f);
                lRt.anchoredPosition = new Vector2(colX, 376f);
                lRt.sizeDelta = new Vector2(236f, 140f);
                var img = logoGo.GetComponent<Image>();
                img.sprite = cat.UiTitleLogo;
                img.preserveAspect = true;
                ctrl.LogoEmblemRect = lRt;
            }

            var title = UiStyleFactory.CreateText(panel.transform, "GameTitle", "NENESH ADVENTURE", 48, Palette.BrassGold,
                new Vector2(colX, 260f), new Vector2(620f, 68f), TMPro.TextAlignmentOptions.Center, true);
            ctrl.GameTitleRect = title.rectTransform;
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = title, Key = "game_title" });

            var (_, sub) = UiStyleFactory.CreateHeaderRibbon(panel.transform, "SubtitleRibbon", "El Bosque de Tupu",
                new Vector2(colX, 198f), new Vector2(430f, 48f), 22f, Palette.UiCream);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = sub, Key = "game_subtitle" });

            var menuBox = UiStyleFactory.CreatePanel(panel.transform, "MenuButtons", new Vector2(460f, 496f), new Vector2(colX, -98f), UiStyleFactory.PanelDark);

            var (bPlay, lPlay) = UiStyleFactory.CreateButton(menuBox.transform, "BtnPlay", "JUGAR NIVEL 1", new Vector2(0f, 178f), new Vector2(396f, 64f), UiStyleFactory.BtnPrimary, 25f);
            ctrl.PlayButtonRect = bPlay.GetComponent<RectTransform>();
            UnityEventTools.AddPersistentListener(bPlay.onClick, ctrl.PlayLevel1);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lPlay, Key = "menu_play" });

            var (bLevels, lLevels) = UiStyleFactory.CreateButton(menuBox.transform, "BtnLevels", "MAPA DE NIVELES", new Vector2(0f, 102f), new Vector2(396f, 56f), UiStyleFactory.BtnDefault, 22f);
            UnityEventTools.AddPersistentListener(bLevels.onClick, ctrl.ShowLevelSelect);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lLevels, Key = "menu_levels" });

            var (bIntro, lIntro) = UiStyleFactory.CreateButton(menuBox.transform, "BtnIntro", "VER INTRO (C1)", new Vector2(0f, 30f), new Vector2(396f, 56f), UiStyleFactory.BtnDefault, 22f);
            UnityEventTools.AddPersistentListener(bIntro.onClick, ctrl.WatchIntroC1);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lIntro, Key = "menu_intro" });

            var (bOpt, lOpt) = UiStyleFactory.CreateButton(menuBox.transform, "BtnOptions", "OPCIONES Y CONTROLES", new Vector2(0f, -42f), new Vector2(396f, 56f), UiStyleFactory.BtnDefault, 21f);
            UnityEventTools.AddPersistentListener(bOpt.onClick, ctrl.ShowOptions);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lOpt, Key = "menu_options" });

            var (bCred, lCred) = UiStyleFactory.CreateButton(menuBox.transform, "BtnCredits", "CRÉDITOS", new Vector2(0f, -114f), new Vector2(396f, 56f), UiStyleFactory.BtnDefault, 22f);
            UnityEventTools.AddPersistentListener(bCred.onClick, ctrl.ShowCredits);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lCred, Key = "menu_credits" });

            var (bQuit, lQuit) = UiStyleFactory.CreateButton(menuBox.transform, "BtnQuit", "SALIR", new Vector2(0f, -188f), new Vector2(396f, 54f), UiStyleFactory.BtnDanger, 22f);
            UnityEventTools.AddPersistentListener(bQuit.onClick, ctrl.QuitGame);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lQuit, Key = "menu_quit" });
        }

        static void BuildLevelSelectPanel(Transform root, MainMenuController ctrl, SpriteCatalog cat)
        {
            var dim = UiStyleFactory.CreateFullStretchPanel(root, "LevelSelectPanel", new Color(0.03f, 0.05f, 0.09f, 0.86f));
            ctrl.LevelSelectPanel = dim;

            var card = UiStyleFactory.CreatePanel(dim.transform, "LevelSelectBox", new Vector2(1440f, 840f), Vector2.zero, UiStyleFactory.PanelDark);
            var (_, header) = UiStyleFactory.CreateHeaderRibbon(card.transform, "HeaderRibbon", "MAPA DEL REINO",
                new Vector2(0f, 362f), new Vector2(680f, 62f), 34f);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = header, Key = "levels_title" });

            string[] nameKeys = { "biome_1_name", "biome_2_name", "biome_3_name", "biome_4_name", "biome_5_name", "biome_6_name" };
            for (int i = 0; i < 6; i++)
            {
                int col = i % 3;
                int row = i / 3;
                Vector2 pos = new Vector2((col - 1) * 440f, row == 0 ? 128f : -162f);
                bool unlocked = (i <= 4);

                var slot = UiStyleFactory.CreatePanel(card.transform, $"BiomeSlot_{i + 1}", new Vector2(396f, 258f), pos, UiStyleFactory.PanelCard, true);

                if (cat != null && cat.BiomeCards != null && i < cat.BiomeCards.Length && cat.BiomeCards[i] != null)
                {
                    var imgGo = new GameObject("Art", typeof(RectTransform), typeof(Image));
                    imgGo.transform.SetParent(slot.transform, false);
                    var aRt = imgGo.GetComponent<RectTransform>();
                    aRt.anchorMin = new Vector2(0.5f, 0.5f);
                    aRt.anchorMax = new Vector2(0.5f, 0.5f);
                    aRt.anchoredPosition = new Vector2(0f, 24f);
                    aRt.sizeDelta = new Vector2(346f, 134f);
                    var img = imgGo.GetComponent<Image>();
                    img.sprite = cat.BiomeCards[i];
                    img.preserveAspect = false;
                    if (!unlocked) img.color = new Color(0.45f, 0.45f, 0.52f, 1f);
                }

                var titleTmp = UiStyleFactory.CreateText(slot.transform, "Title", LocalizationTable.Get(nameKeys[i]), 23, Palette.BrassGold, new Vector2(0f, 106f), new Vector2(360f, 34f), TMPro.TextAlignmentOptions.Center, true);
                ctrl.TextBindings.Add(new LocalizedTextBinding { Target = titleTmp, Key = nameKeys[i] });

                if (unlocked)
                {
                    string btnKey = (i == 4) ? "menu_play_l5" : (i == 3) ? "menu_play_l4" : (i == 2) ? "menu_play_l3" : (i == 1) ? "menu_play_l2" : "menu_play";
                    var (bGo, lGo) = UiStyleFactory.CreateButton(slot.transform, "PlayBtn", LocalizationTable.Get(btnKey), new Vector2(0f, -88f), new Vector2(330f, 48f), UiStyleFactory.BtnPrimary, 21f);
                    UnityEngine.Events.UnityAction playAction = i == 4 ? ctrl.PlayLevel5 : i == 3 ? ctrl.PlayLevel4 : i == 2 ? ctrl.PlayLevel3 : i == 1 ? (UnityEngine.Events.UnityAction)ctrl.PlayLevel2 : ctrl.PlayLevel1;
                    UnityEventTools.AddPersistentListener(bGo.onClick, playAction);
                    ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lGo, Key = btnKey });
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
                    var soonTmp = UiStyleFactory.CreateText(slot.transform, "Locked", LocalizationTable.Get("coming_soon"), 21, new Color(0.75f, 0.78f, 0.85f, 1f), new Vector2(0f, -88f), new Vector2(330f, 42f));
                    ctrl.TextBindings.Add(new LocalizedTextBinding { Target = soonTmp, Key = "coming_soon" });
                }
            }

            var (bBack, lBack) = UiStyleFactory.CreateButton(card.transform, "BtnBack", "VOLVER", new Vector2(0f, -358f), new Vector2(280f, 54f), UiStyleFactory.BtnDanger, 24f);
            UnityEventTools.AddPersistentListener(bBack.onClick, ctrl.ShowTitle);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lBack, Key = "btn_back" });

            dim.SetActive(false);
        }

        static void BuildOptionsPanel(Transform root, MainMenuController ctrl)
        {
            var dim = UiStyleFactory.CreateFullStretchPanel(root, "OptionsPanel", new Color(0.03f, 0.05f, 0.09f, 0.86f));
            ctrl.OptionsPanel = dim;

            var card = UiStyleFactory.CreatePanel(dim.transform, "OptionsBox", new Vector2(1360f, 810f), Vector2.zero, UiStyleFactory.PanelDark);
            var (_, hdr) = UiStyleFactory.CreateHeaderRibbon(card.transform, "HeaderRibbon", "OPCIONES Y CONTROLES",
                new Vector2(0f, 344f), new Vector2(740f, 60f), 32f);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = hdr, Key = "opt_title" });

            // Left Audio & Language Card
            var leftCard = UiStyleFactory.CreatePanel(card.transform, "AudioLangCard", new Vector2(540f, 576f), new Vector2(-340f, 4f), UiStyleFactory.PanelCard, true);

            var lMaster = UiStyleFactory.CreateText(leftCard.transform, "LblMaster", "Volumen General", 23, Palette.UiCream, new Vector2(0f, 212f), new Vector2(460f, 34f), TMPro.TextAlignmentOptions.Left, true);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lMaster, Key = "opt_master" });
            ctrl.MasterSlider = UiStyleFactory.CreateSlider(leftCard.transform, "MasterSlider", new Vector2(0f, 170f), new Vector2(450f, 34f));

            var lMusic = UiStyleFactory.CreateText(leftCard.transform, "LblMusic", "Volumen Música", 23, Palette.UiCream, new Vector2(0f, 102f), new Vector2(460f, 34f), TMPro.TextAlignmentOptions.Left, true);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lMusic, Key = "opt_music" });
            ctrl.MusicSlider = UiStyleFactory.CreateSlider(leftCard.transform, "MusicSlider", new Vector2(0f, 60f), new Vector2(450f, 34f));

            var lSfx = UiStyleFactory.CreateText(leftCard.transform, "LblSfx", "Volumen Efectos", 23, Palette.UiCream, new Vector2(0f, -8f), new Vector2(460f, 34f), TMPro.TextAlignmentOptions.Left, true);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lSfx, Key = "opt_sfx" });
            ctrl.SfxSlider = UiStyleFactory.CreateSlider(leftCard.transform, "SfxSlider", new Vector2(0f, -50f), new Vector2(450f, 34f));

            var lLang = UiStyleFactory.CreateText(leftCard.transform, "LblLang", "Idioma", 23, Palette.UiCream, new Vector2(0f, -130f), new Vector2(460f, 34f), TMPro.TextAlignmentOptions.Left, true);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lLang, Key = "opt_lang" });
            var (bLang, lLangVal) = UiStyleFactory.CreateButton(leftCard.transform, "BtnLanguage", "ES", new Vector2(0f, -185f), new Vector2(280f, 54f), UiStyleFactory.BtnPrimary, 26f);
            ctrl.LanguageValueText = lLangVal;
            UnityEventTools.AddPersistentListener(bLang.onClick, ctrl.CycleLanguage);

            // Right Interactive 9-Row Key Rebinding Card
            UiStyleFactory.BuildControlsRebindWidget(card.transform, "ControlsRebindCard", new Vector2(296f, 4f), new Vector2(660f, 576f));

            var (bBack, lBack) = UiStyleFactory.CreateButton(card.transform, "BtnBack", "VOLVER", new Vector2(0f, -338f), new Vector2(280f, 54f), UiStyleFactory.BtnDanger, 24f);
            UnityEventTools.AddPersistentListener(bBack.onClick, ctrl.ShowTitle);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lBack, Key = "btn_back" });

            dim.SetActive(false);
        }

        static void BuildCreditsPanel(Transform root, MainMenuController ctrl)
        {
            var dim = UiStyleFactory.CreateFullStretchPanel(root, "CreditsPanel", new Color(0.03f, 0.05f, 0.09f, 0.86f));
            ctrl.CreditsPanel = dim;

            var card = UiStyleFactory.CreatePanel(dim.transform, "CreditsBox", new Vector2(920f, 640f), Vector2.zero, UiStyleFactory.PanelDark);
            var (_, hdr) = UiStyleFactory.CreateHeaderRibbon(card.transform, "HeaderRibbon", "CRÉDITOS",
                new Vector2(0f, 252f), new Vector2(560f, 58f), 34f);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = hdr, Key = "credits_title" });

            var bodyCard = UiStyleFactory.CreatePanel(card.transform, "BodyCard", new Vector2(820f, 370f), new Vector2(0f, 12f), UiStyleFactory.PanelCard, true);
            var body = UiStyleFactory.CreateText(bodyCard.transform, "Body", LocalizationTable.Get("credits_body"), 26, Palette.UiCream, Vector2.zero, new Vector2(760f, 340f), TMPro.TextAlignmentOptions.Center);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = body, Key = "credits_body" });

            var (bBack, lBack) = UiStyleFactory.CreateButton(card.transform, "BtnBack", "VOLVER", new Vector2(0f, -248f), new Vector2(280f, 54f), UiStyleFactory.BtnDanger, 24f);
            UnityEventTools.AddPersistentListener(bBack.onClick, ctrl.ShowTitle);
            ctrl.TextBindings.Add(new LocalizedTextBinding { Target = lBack, Key = "btn_back" });

            dim.SetActive(false);
        }

        static void UpdateBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/C1_IntroTupu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/L1_Bosque.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/L2_Pantano.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/L3_Desierto.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/L4_Montana.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/L5_Caldera.unity", true)
            };
        }
    }
}
