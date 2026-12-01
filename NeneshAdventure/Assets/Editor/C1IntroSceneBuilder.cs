using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using NeneshAdventure.Core;
using NeneshAdventure.Cutscenes;

namespace NeneshAdventure.Editor
{
    /// <summary>
    /// Builds the 100% 2D orthographic hybrid-puppet scene (Assets/Scenes/C1_IntroTupu.unity)
    /// configuring exact custom Sprite pivots for every segmented limb and illustrated 2D prop.
    /// </summary>
    public static class C1IntroSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/C1_IntroTupu.unity";
        const string VolumeProfilePath = "Assets/Settings/C1CutsceneVolume.asset";
        const string Sprites2D = "Assets/Art/Sprites2D";
        const string Cutouts = "Assets/Art/Cutouts";

        [MenuItem("Nenesh/Build 100% 2D C1 Initial Cutscene (87s)")]
        public static void BuildFullScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            ConfigureAll2DSprites();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            if (QualitySettings.names.Length > 0)
                QualitySettings.SetQualityLevel(QualitySettings.names.Length - 1, true);
            Application.runInBackground = true;

            // Remove 3D default directional light if not needed for pure 2D SpriteRenderer scene
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
                Object.DestroyImmediate(l.gameObject);

            RenderSettings.skybox = null;

            Camera cam = Camera.main;
            cam.orthographic = true;
            cam.orthographicSize = 4.5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.SkyDayTop;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 40f;

            var camData = cam.GetComponent<UniversalAdditionalCameraData>();
            if (camData == null) camData = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camData.volumeLayerMask = ~0;
            camData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;

            BuildGlobalVolume();

            var dirGo = new GameObject("C1IntroCutsceneDirector");
            var dir = dirGo.AddComponent<C1IntroCutsceneDirector>();
            dir.CameraTransform = cam.transform;
            dir.MainCamera = cam;
            dir.BackingTrackNoVoices = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/C1_OrganicBacking_NoVoices.ogg");

            dir.ExclaimSprite = LoadSprite($"{Cutouts}/Cutout_Exclaim2D.png");
            dir.QuestionSprite = LoadSprite($"{Cutouts}/Cutout_Question2D.png");
            dir.SicseHeadHappySprite = LoadSprite($"{Sprites2D}/Sicse_HeadHappy.png");
            dir.SicseHeadPanicSprite = LoadSprite($"{Sprites2D}/Sicse_HeadPanic.png");

            BuildStageA_Valley2D(dir);
            BuildStageB_VillagePlaza2D(dir);
            BuildStageC_ForestBorder2D(dir);

            PopulateVoiceCueSlots(dir);
            BuildScreenSpaceUI(cam, dir);

            dir.ApplyAtTime(0.0f);

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log($"[C1IntroSceneBuilder] Built 100% 2D {ScenePath}");
        }

        static void ConfigureAll2DSprites()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            // Default center pivot for cutouts
            if (Directory.Exists(Cutouts))
            {
                foreach (string f in Directory.GetFiles(Cutouts, "*.png"))
                {
                    Vector2 piv = new Vector2(0.5f, 0.5f);
                    string fn = Path.GetFileName(f);
                    if (fn.Contains("Tree") || fn.Contains("Cottage") || fn.Contains("Bush") || fn.Contains("FirePlume"))
                        piv = new Vector2(0.5f, 0.05f);
                    ImportAsSprite(f.Replace('\\', '/'), piv);
                }
            }

            if (Directory.Exists(Sprites2D))
            {
                foreach (string f in Directory.GetFiles(Sprites2D, "*.png"))
                {
                    string fn = Path.GetFileName(f);
                    Vector2 piv = new Vector2(0.5f, 0.5f);

                    if (fn.Contains("_Arm") || fn.Contains("_Leg"))
                        piv = new Vector2(0.5f, 0.88f); // Shoulder / Hip top pivot!
                    else if (fn.Contains("_Head"))
                        piv = new Vector2(0.5f, 0.14f); // Neck bottom pivot!
                    else if (fn == "Woman_HairBack.png")
                        piv = new Vector2(0.5f, 0.62f);
                    else if (fn == "Chicken_WingL.png")
                        piv = new Vector2(0.86f, 0.34f); // Root near body left!
                    else if (fn == "Chicken_WingR.png")
                        piv = new Vector2(0.14f, 0.32f); // Root near body right!
                    else if (fn == "Chicken_LegL.png")
                        piv = new Vector2(0.75f, 0.85f);
                    else if (fn == "Chicken_LegR.png")
                        piv = new Vector2(0.25f, 0.85f);
                    else if (fn == "Fauna_DeerHead2D.png")
                        piv = new Vector2(0.35f, 0.15f);
                    else if (fn == "Prop_ForestStick2D.png")
                        piv = new Vector2(0.5f, 0.12f); // Grip at handle!
                    else if (fn == "Prop_IronClub2D.png" || fn == "Prop_Torch2D.png")
                        piv = new Vector2(0.5f, 0.14f);
                    else if (fn.Contains("Prop_Tower") || fn == "Prop_BanquetTable2D.png" || fn == "Prop_AnvilForge2D.png")
                        piv = new Vector2(0.5f, 0.02f);

                    ImportAsSprite(f.Replace('\\', '/'), piv);
                }
            }
        }

        static void ImportAsSprite(string assetPath, Vector2 pivot)
        {
            var imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp == null)
            {
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
                imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            }
            if (imp == null) return;

            var settings = new TextureImporterSettings();
            imp.ReadTextureSettings(settings);

            bool dirty = imp.textureType != TextureImporterType.Sprite
                      || settings.spriteMode != (int)SpriteImportMode.Single
                      || !Mathf.Approximately(settings.spritePixelsPerUnit, 100f)
                      || !imp.alphaIsTransparency
                      || imp.mipmapEnabled
                      || settings.spriteAlignment != (int)SpriteAlignment.Custom
                      || Vector2.Distance(settings.spritePivot, pivot) > 0.01f;

            if (dirty)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.alphaIsTransparency = true;
                imp.mipmapEnabled = false;
                imp.wrapMode = TextureWrapMode.Clamp;

                imp.ReadTextureSettings(settings);
                settings.spriteMode = (int)SpriteImportMode.Single;
                settings.spritePixelsPerUnit = 100f;
                settings.alphaIsTransparency = true;
                settings.mipmapEnabled = false;
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = pivot;
                imp.SetTextureSettings(settings);
                imp.SaveAndReimport();
            }
        }

        static void BuildGlobalVolume()
        {
            var volGo = new GameObject("GlobalVolume");
            var vol = volGo.AddComponent<Volume>();
            vol.isGlobal = true;
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, VolumeProfilePath);
            }
            if (!profile.TryGet<Tonemapping>(out var tone)) tone = profile.Add<Tonemapping>(true);
            tone.mode.overrideState = true;
            tone.mode.value = TonemappingMode.Neutral;

            if (!profile.TryGet<Vignette>(out var vig)) vig = profile.Add<Vignette>(true);
            vig.intensity.overrideState = true; vig.intensity.value = 0.18f;
            vig.color.overrideState = true; vig.color.value = Palette.ShadowInk;

            if (!profile.TryGet<ColorAdjustments>(out var ca)) ca = profile.Add<ColorAdjustments>(true);
            ca.saturation.overrideState = true; ca.saturation.value = 10f;
            ca.contrast.overrideState = true; ca.contrast.value = 6f;

            EditorUtility.SetDirty(profile);
            vol.sharedProfile = profile;
        }

        // =====================================================================
        // STAGE A: VALLEY OVERLOOK 2D (X = -120)
        // =====================================================================
        static void BuildStageA_Valley2D(C1IntroCutsceneDirector dir)
        {
            var root = new GameObject("StageA_Valley2D");
            root.transform.position = new Vector3(-120f, 0f, 0f);
            dir.ValleyStageRoot = root;
            Transform p = root.transform;

            dir.ValleyBackdrop = SpawnSprite("ValleyBackdrop", $"{Cutouts}/Backdrop_Valley2D.png", p, Vector3.zero, 1.32f, 0).transform;
            dir.ValleyCloudA = SpawnSprite("ValleyCloudA", $"{Cutouts}/Cutout_CloudA.png", p, new Vector3(-4.5f, 3.5f, 0f), 0.45f, 4).transform;
            dir.ValleyCloudB = SpawnSprite("ValleyCloudB", $"{Cutouts}/Cutout_CloudB.png", p, new Vector3( 4.5f, 3.3f, 0f), 0.42f, 4).transform;

            dir.ValleyTreeL = SpawnSprite("ValleyTreeL", $"{Cutouts}/Cutout_Tree.png", p, new Vector3(-6.8f, -3.65f, 0f), 0.68f, 30).transform;
            dir.ValleyTreeR = SpawnSprite("ValleyTreeR", $"{Cutouts}/Cutout_Tree.png", p, new Vector3( 6.8f, -3.65f, 0f), 0.68f, 30, flipX: true).transform;
            dir.ValleyBushL = SpawnSprite("ValleyBushL", $"{Cutouts}/Cutout_Bush.png", p, new Vector3(-5.2f, -4.25f, 0f), 0.45f, 35).transform;
            dir.ValleyBushR = SpawnSprite("ValleyBushR", $"{Cutouts}/Cutout_Bush.png", p, new Vector3( 5.2f, -4.25f, 0f), 0.45f, 35, flipX: true).transform;

            dir.ValleyDeerA = BuildDeer2D("ValleyDeerA", p, 12);
            dir.ValleyDeerB = BuildDeer2D("ValleyDeerB", p, 12);

            dir.ValleyBirds = new Puppet2DAnimal[4];
            for (int i = 0; i < 4; i++)
                dir.ValleyBirds[i] = BuildBird2D($"ValleyBird_{i}", p, 10);
        }

        // =====================================================================
        // STAGE B: TUPU VILLAGE PLAZA 2D (X = 0)
        // =====================================================================
        static void BuildStageB_VillagePlaza2D(C1IntroCutsceneDirector dir)
        {
            var root = new GameObject("StageB_VillagePlaza2D");
            dir.VillageStageRoot = root;
            Transform p = root.transform;

            // Overscanned 2D backdrop covering all pans & zooms (cobble ground + village horizon built into art!)
            var bgSR = SpawnSprite("VillageBackdrop", $"{Cutouts}/Backdrop_Tupu2D.png", p, new Vector3(0f, 0.25f, 0f), 2.45f, 0);
            dir.VillageBackdropSR = bgSR;

            // Cottages & Trees framing left & right (pushed wide so plaza actors & table sit clearly on cobbles!)
            SpawnSprite("PlazaCottageL", $"{Cutouts}/Cutout_Cottage.png", p, new Vector3(-7.9f, -2.15f, 0f), 0.56f, 7);
            SpawnSprite("PlazaCottageR", $"{Cutouts}/Cutout_Cottage.png", p, new Vector3( 7.9f, -2.15f, 0f), 0.56f, 7, flipX: true);
            SpawnSprite("PlazaTreeL", $"{Cutouts}/Cutout_Tree.png", p, new Vector3(-9.4f, -2.45f, 0f), 0.80f, 10);
            SpawnSprite("PlazaTreeR", $"{Cutouts}/Cutout_Tree.png", p, new Vector3( 9.4f, -2.45f, 0f), 0.80f, 10, flipX: true);
            SpawnSprite("PlazaBushL", $"{Cutouts}/Cutout_Bush.png", p, new Vector3(-6.4f, -4.45f, 0f), 0.40f, 34);
            SpawnSprite("PlazaBushR", $"{Cutouts}/Cutout_Bush.png", p, new Vector3( 6.4f, -4.45f, 0f), 0.40f, 34, flipX: true);

            // Tall Medieval Tower (Intact & Broken swap in Shot 5!)
            dir.TowerIntact2D = SpawnSprite("TowerIntact2D", $"{Sprites2D}/Prop_TowerIntact2D.png", p, new Vector3(2.45f, -1.95f, 0f), 0.68f, 6).transform;
            dir.TowerBroken2D = SpawnSprite("TowerBroken2D", $"{Sprites2D}/Prop_TowerBroken2D.png", p, new Vector3(2.45f, -1.95f, 0f), 0.68f, 6).transform;
            dir.TowerBroken2D.gameObject.SetActive(false);

            dir.Boulder2D = SpawnSprite("CatapultBoulder2D", $"{Sprites2D}/Prop_Boulder2D.png", p, Vector3.zero, 0.85f, 28).transform;
            dir.TowerImpactDust2D = SpawnSprite("TowerImpactDust2D", $"{Cutouts}/Cutout_DustCloud2D.png", p, Vector3.zero, 0.45f, 29).transform;
            dir.TowerDebrisTiles = new Transform[7];
            for (int i = 0; i < 7; i++)
                dir.TowerDebrisTiles[i] = SpawnSprite($"RoofDebris_{i}", $"{Sprites2D}/Prop_RoofDebris2D.png", p, Vector3.zero, 0.72f, 29).transform;

            // Furniture & Work Props (aligned on cobble lane, zero cottage overlap)
            dir.BanquetTable2D = SpawnSprite("BanquetTable2D", $"{Sprites2D}/Prop_BanquetTable2D.png", p, new Vector3(-2.75f, -2.95f, 0f), 0.78f, 15).transform;
            dir.AnvilForge2D = SpawnSprite("AnvilForge2D", $"{Sprites2D}/Prop_AnvilForge2D.png", p, new Vector3(3.35f, -2.95f, 0f), 0.58f, 16).transform;
            dir.PlazaExtraBarrel2D = SpawnSprite("PlazaBarrel2D", $"{Sprites2D}/Prop_Barrel2D.png", p, new Vector3(5.15f, -2.75f, 0f), 0.65f, 16).transform;
            dir.CarriedCrate2D = SpawnSprite("CarriedCrate2D", $"{Sprites2D}/Prop_Crate2D.png", p, Vector3.zero, 0.62f, 19).transform;
            dir.NeneshWorkBarrel2D = SpawnSprite("NeneshWorkBarrel2D", $"{Sprites2D}/Prop_Barrel2D.png", p, Vector3.zero, 0.72f, 21).transform;

            // Characters
            dir.VillagerEaterA = BuildVillager2D("VillagerEaterA", p, "VillagerA_Torso.png", "Villager_HeadHappy.png", "Villager_HeadShock.png", false, 14);
            dir.VillagerEaterB = BuildVillager2D("VillagerEaterB", p, "VillagerB_Torso.png", "Villager_HeadHappy.png", "Villager_HeadShock.png", false, 14);
            dir.VillagerSmith = BuildVillager2D("VillagerSmith", p, "VillagerC_Torso.png", "Villager_HeadSmith.png", "Villager_HeadShock.png", true, 15);
            dir.VillagerCarrier = BuildVillager2D("VillagerCarrier", p, "VillagerB_Torso.png", "Villager_HeadHappy.png", "Villager_HeadShock.png", false, 18);

            dir.AlertWomanVillage = BuildAlertWoman2D("AlertWomanVillage", p, 13);
            dir.ScreamWave2D = SpawnSprite("ScreamWave2D", $"{Cutouts}/Cutout_ScreamWave2D.png", p, Vector3.zero, 0.90f, 24).transform;

            dir.NeneshVillage = BuildNenesh2D("NeneshVillage", p, false, 10);
            dir.SicseVillage = BuildSicse2D("SicseVillage", p, 25);
            dir.ChickenVillage = BuildChicken2D("ChickenVillage", p, 26);

            dir.ChaseDustVillage = new Transform[3];
            for (int i = 0; i < 3; i++)
                dir.ChaseDustVillage[i] = SpawnSprite($"ChaseDust_{i}", $"{Cutouts}/Cutout_DustCloud2D.png", p, Vector3.zero, 0.65f, 24).transform;
        }

        // =====================================================================
        // STAGE C: VILLAGE-FOREST BORDER 2D (X = +120)
        // =====================================================================
        static void BuildStageC_ForestBorder2D(C1IntroCutsceneDirector dir)
        {
            var root = new GameObject("StageC_ForestBorder2D");
            root.transform.position = new Vector3(120f, 0f, 0f);
            dir.ForestStageRoot = root;
            Transform p = root.transform;

            // Overscanned 2D Village-to-Forest Backdrop (zero flat color bands!)
            dir.BorderSkyBackdropSR = SpawnSprite("BorderVillageBackdrop", $"{Cutouts}/Backdrop_Tupu2D.png", p, new Vector3(-1.0f, 0.20f, 0f), 2.50f, 0);

            // Left (-X): Village Border Cottages + Tower (pushed left & modest size so center/left foreground stays open!)
            SpawnSprite("BorderCottageL", $"{Cutouts}/Cutout_Cottage.png", p, new Vector3(-6.8f, -2.20f, 0f), 0.56f, 6);
            SpawnSprite("BorderCottageMid", $"{Cutouts}/Cutout_Cottage.png", p, new Vector3(-3.5f, -2.10f, 0f), 0.48f, 5, flipX: true);
            SpawnSprite("BorderTowerBG", $"{Sprites2D}/Prop_TowerIntact2D.png", p, new Vector3(-5.2f, -1.95f, 0f), 0.52f, 4);

            // Fire Plumes over burning village roofs (proportioned so roofs burn visibly without blocking foreground action!)
            Vector3[] firePos = {
                new Vector3(-6.8f, -0.45f, 0f),
                new Vector3(-3.5f, -0.55f, 0f),
                new Vector3(-5.2f,  0.65f, 0f),
                new Vector3(-2.4f, -0.75f, 0f),
            };
            dir.FirePlumesBorder = new Transform[firePos.Length];
            for (int i = 0; i < firePos.Length; i++)
            {
                dir.FirePlumesBorder[i] = SpawnSprite($"BorderFirePlume_{i}", $"{Cutouts}/Cutout_FirePlume2D.png", p, firePos[i], 0.32f, 8 + (i % 2), flipX: i % 2 == 1).transform;
                dir.FirePlumesBorder[i].gameObject.SetActive(false);
            }

            // Right (+X): Lush Forest Trees & Layered Chicken-Hide Bushes
            SpawnSprite("ForestTree_A", $"{Cutouts}/Cutout_Tree.png", p, new Vector3(3.2f, -2.35f, 0f), 0.78f, 7);
            SpawnSprite("ForestTree_B", $"{Cutouts}/Cutout_Tree.png", p, new Vector3(6.4f, -2.40f, 0f), 0.84f, 8, flipX: true);
            SpawnSprite("ForestTree_FG", $"{Cutouts}/Cutout_Tree.png", p, new Vector3(9.2f, -2.65f, 0f), 0.90f, 32);

            dir.ForestRootProp2D = SpawnSprite("TreeRootTrip2D", $"{Sprites2D}/Prop_TreeRoot2D.png", p, new Vector3(0.35f, -2.75f, 0f), 0.65f, 18).transform;
            dir.HideBushBack2D = SpawnSprite("HideBushBack2D", $"{Cutouts}/Cutout_Bush.png", p, new Vector3(3.95f, -2.70f, 0f), 0.34f, 19, flipX: true).transform;
            dir.HideBushFront2D = SpawnSprite("HideBushFront2D", $"{Cutouts}/Cutout_Bush.png", p, new Vector3(4.25f, -2.95f, 0f), 0.38f, 26).transform;

            // Shot 4 Actors
            dir.SicseForest = BuildSicse2D("SicseForest", p, 25);
            dir.ChickenForest = BuildChicken2D("ChickenForest", p, 24);
            dir.ForestTripDust2D = SpawnSprite("ForestTripDust2D", $"{Cutouts}/Cutout_DustCloud2D.png", p, Vector3.zero, 0.75f, 21).transform;
            dir.ShadowRaidersCluster2D = SpawnSprite("ShadowCluster2D", $"{Cutouts}/Cutout_ShadowRaiders2D.png", p, Vector3.zero, 0.72f, 20).transform;
            dir.ShadowRaiders2D = new Puppet2DHumanoid[3];
            for (int i = 0; i < 3; i++)
                dir.ShadowRaiders2D[i] = BuildRaider2D($"ShadowRaider_{i}", p, false, 23);

            var ambushSack = SpawnSprite("AmbushSack2D", $"{Sprites2D}/Prop_SackFrontRim2D.png", p, Vector3.zero, 0.95f, 27);
            dir.AmbushSackOverlay2D = ambushSack.transform;

            // Shot 6 & 8 Raid Crowd + Loot Props
            dir.RaidAttackers = new Puppet2DHumanoid[4];
            for (int i = 0; i < 4; i++)
                dir.RaidAttackers[i] = BuildRaider2D($"RaidAttacker_{i}", p, i != 1, 22);

            dir.BorderVillagers = new Puppet2DHumanoid[2];
            dir.BorderVillagers[0] = BuildVillager2D("BorderDefender", p, "VillagerA_Torso.png", "Villager_HeadSmith.png", "Villager_HeadShock.png", true, 21);
            dir.BorderVillagers[1] = BuildVillager2D("BorderRunner", p, "VillagerB_Torso.png", "Villager_HeadHappy.png", "Villager_HeadShock.png", false, 16);

            dir.StolenBarrelProp2D = SpawnSprite("StolenBarrel2D", $"{Sprites2D}/Prop_Barrel2D.png", p, Vector3.zero, 0.68f, 19).transform;
            dir.StolenGoldSackProp2D = SpawnSprite("StolenGoldSack2D", $"{Sprites2D}/Prop_GoldSack2D.png", p, Vector3.zero, 0.65f, 26).transform;

            // Shot 7 Layered Burlap Sack (Back 20 < SicseHead 22 < FrontRim 24 < RopeKnot 25, all x20)
            var sackRoot = new GameObject("StruggleSackRoot").transform;
            sackRoot.SetParent(p, false);
            dir.StruggleSackRoot = sackRoot;
            SpawnSprite("SackBack2D", $"{Sprites2D}/Prop_SackBack2D.png", sackRoot, Vector3.zero, 0.82f, 20);
            var sHeadSR = SpawnSprite("SicseHeadInSack2D", $"{Sprites2D}/Sicse_HeadPanic.png", sackRoot, new Vector3(0f, 0.54f, 0f), 0.38f, 22);
            dir.SicseHeadInSackSR = sHeadSR;
            SpawnSprite("SackFrontRim2D", $"{Sprites2D}/Prop_SackFrontRim2D.png", sackRoot, new Vector3(0f, -0.04f, 0f), 0.82f, 24);
            dir.RopeKnot2D = SpawnSprite("RopeKnot2D", $"{Sprites2D}/Prop_RopeKnot2D.png", sackRoot, new Vector3(0f, 0.38f, 0f), 0.68f, 25).transform;

            dir.RaiderCaptor = BuildRaider2D("RaiderCaptor", p, false, 23);
            dir.StruggleDust2D = SpawnSprite("StruggleDust2D", $"{Cutouts}/Cutout_DustCloud2D.png", p, Vector3.zero, 0.45f, 25).transform;

            // Shot 8 Hero + Ground Barrel Lid & Forest Stick
            SpawnSprite("BrokenBarrelGround2D", $"{Sprites2D}/Prop_Barrel2D.png", p, new Vector3(-3.85f, -3.05f, 0f), 0.68f, 16).transform.rotation = Quaternion.Euler(0f, 0f, -72f);
            dir.WorldBarrelLid2D = SpawnSprite("WorldBarrelLid2D", $"{Sprites2D}/Prop_BarrelLid2D.png", p, new Vector3(-3.45f, -3.22f, 0f), 0.62f, 20).transform;
            dir.WorldForestStick2D = SpawnSprite("WorldForestStick2D", $"{Sprites2D}/Prop_ForestStick2D.png", p, new Vector3(-1.85f, -3.22f, 0f), 0.56f, 20).transform;
            dir.WorldForestStick2D.rotation = Quaternion.Euler(0f, 0f, 76f);

            dir.NeneshBorder = BuildNenesh2D("NeneshBorder", p, true, 28);
        }

        // =====================================================================
        // 2D ARTICULATED PUPPET FACTORIES
        // =====================================================================
        static Puppet2DHumanoid BuildNenesh2D(string name, Transform parent, bool withWeapons, int sortOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<SortingGroup>();
            var rig = go.AddComponent<Puppet2DHumanoid>();

            var body = new GameObject("BodyRoot").transform;
            body.SetParent(go.transform, false);
            rig.BodyRoot = body;

            // Uniform coherent puppet scale (~2.1 units tall) with seamless neck/shoulder/hip joints
            var tSR = SpawnPartSprite("Torso", $"{Sprites2D}/Nenesh_Torso.png", body, new Vector3(0f, 0.84f, 0f), 0.25f, 4);
            rig.TorsoSR = tSR;

            rig.HeadCalm = LoadSprite($"{Sprites2D}/Nenesh_Head.png");
            rig.HeadAltA = LoadSprite($"{Sprites2D}/Nenesh_Head_Work.png");
            rig.HeadShock = LoadSprite($"{Sprites2D}/Nenesh_Head_Shock.png");
            rig.HeadAngry = LoadSprite($"{Sprites2D}/Nenesh_Head_Angry.png");

            var headSR = SpawnPartSprite("Head", $"{Sprites2D}/Nenesh_Head.png", tSR.transform, new Vector3(0f, 1.05f, 0f), 1.0f, 6);
            rig.HeadPivot = headSR.transform;
            rig.HeadSR = headSR;

            var legL = SpawnPartSprite("LegL", $"{Sprites2D}/Nenesh_LegL.png", body, new Vector3(-0.17f, 0.56f, 0f), 0.25f, 2);
            var legR = SpawnPartSprite("LegR", $"{Sprites2D}/Nenesh_LegR.png", body, new Vector3( 0.17f, 0.56f, 0f), 0.25f, 3);
            rig.LegLPivot = legL.transform;
            rig.LegRPivot = legR.transform;

            var armL = SpawnPartSprite("ArmL", $"{Sprites2D}/Nenesh_ArmL.png", tSR.transform, new Vector3(-0.94f, 0.78f, 0f), 0.92f, 7);
            var armR = SpawnPartSprite("ArmR", $"{Sprites2D}/Nenesh_ArmR.png", tSR.transform, new Vector3( 0.94f, 0.78f, 0f), 0.92f, 1);
            rig.ArmLPivot = armL.transform;
            rig.ArmRPivot = armR.transform;

            if (withWeapons)
            {
                var lid = SpawnPartSprite("HandBarrelLid", $"{Sprites2D}/Prop_BarrelLid2D.png", armL.transform, new Vector3(0.05f, -2.55f, 0f), 2.15f, 9);
                lid.gameObject.SetActive(false);
                rig.HandPropL = lid;

                var stk = SpawnPartSprite("HandForestStick", $"{Sprites2D}/Prop_ForestStick2D.png", armR.transform, new Vector3(0f, -2.45f, 0f), 2.35f, 8);
                stk.transform.localRotation = Quaternion.Euler(0f, 0f, -55f);
                stk.gameObject.SetActive(false);
                rig.HandPropR = stk;
            }

            rig.BadgeSR = AttachBadge2D(headSR.transform, new Vector3(0f, 2.75f, 0f), 1.4f, 12);
            rig.SetSortingOrder(sortOrder);
            return rig;
        }

        static Puppet2DHumanoid BuildRaider2D(string name, Transform parent, bool withClub, int sortOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<SortingGroup>();
            var rig = go.AddComponent<Puppet2DHumanoid>();

            var body = new GameObject("BodyRoot").transform;
            body.SetParent(go.transform, false);
            rig.BodyRoot = body;

            var tSR = SpawnPartSprite("Torso", $"{Sprites2D}/Raider_Torso.png", body, new Vector3(0f, 0.92f, 0f), 0.25f, 4);
            rig.TorsoSR = tSR;

            rig.HeadCalm = LoadSprite($"{Sprites2D}/Raider_Head.png");
            var headSR = SpawnPartSprite("Head", $"{Sprites2D}/Raider_Head.png", tSR.transform, new Vector3(0f, 1.06f, 0f), 1.0f, 6);
            rig.HeadPivot = headSR.transform;
            rig.HeadSR = headSR;

            rig.LegLPivot = SpawnPartSprite("LegL", $"{Sprites2D}/Raider_LegL.png", body, new Vector3(-0.22f, 0.56f, 0f), 0.25f, 2).transform;
            rig.LegRPivot = SpawnPartSprite("LegR", $"{Sprites2D}/Raider_LegR.png", body, new Vector3( 0.22f, 0.56f, 0f), 0.25f, 3).transform;

            var armL = SpawnPartSprite("ArmL", $"{Sprites2D}/Raider_ArmL.png", tSR.transform, new Vector3(-1.20f, 0.88f, 0f), 0.94f, 7);
            var armR = SpawnPartSprite("ArmR", $"{Sprites2D}/Raider_ArmR.png", tSR.transform, new Vector3( 1.20f, 0.88f, 0f), 0.94f, 1);
            rig.ArmLPivot = armL.transform;
            rig.ArmRPivot = armR.transform;

            if (withClub)
            {
                var club = SpawnPartSprite("IronClub", $"{Sprites2D}/Prop_IronClub2D.png", armR.transform, new Vector3(0f, -2.65f, 0f), 2.15f, 8);
                club.transform.localRotation = Quaternion.Euler(0f, 0f, -65f);
                rig.HandPropR = club;
            }
            rig.SetSortingOrder(sortOrder);
            return rig;
        }

        static Puppet2DHumanoid BuildAlertWoman2D(string name, Transform parent, int sortOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<SortingGroup>();
            var rig = go.AddComponent<Puppet2DHumanoid>();

            var body = new GameObject("BodyRoot").transform;
            body.SetParent(go.transform, false);
            rig.BodyRoot = body;

            var legL = SpawnPartSprite("LegL", $"{Sprites2D}/Villager_Leg.png", body, new Vector3(-0.13f, 0.44f, 0f), 0.23f, 2);
            var legR = SpawnPartSprite("LegR", $"{Sprites2D}/Villager_Leg.png", body, new Vector3( 0.13f, 0.44f, 0f), 0.23f, 3);
            rig.LegLPivot = legL.transform;
            rig.LegRPivot = legR.transform;

            var dress = SpawnPartSprite("DressTorso", $"{Sprites2D}/Woman_DressTorso.png", body, new Vector3(0f, 0.66f, 0f), 0.28f, 4);
            rig.TorsoSR = dress;

            rig.HeadCalm = LoadSprite($"{Sprites2D}/Woman_HeadCalm.png");
            rig.HeadShock = LoadSprite($"{Sprites2D}/Woman_HeadScreamA.png");
            rig.HeadAltB = LoadSprite($"{Sprites2D}/Woman_HeadScreamB.png");

            var hairBack = SpawnPartSprite("HairBack", $"{Sprites2D}/Woman_HairBack.png", dress.transform, new Vector3(0f, 2.28f, 0f), 1.0f, 3);
            rig.HairBackPivot = hairBack.transform;

            var headSR = SpawnPartSprite("Head", $"{Sprites2D}/Woman_HeadCalm.png", dress.transform, new Vector3(0f, 1.44f, 0f), 0.94f, 6);
            rig.HeadPivot = headSR.transform;
            rig.HeadSR = headSR;

            rig.ArmLPivot = SpawnPartSprite("ArmL", $"{Sprites2D}/Woman_ArmLace.png", dress.transform, new Vector3(-0.54f, 0.96f, 0f), 0.92f, 7).transform;
            rig.ArmRPivot = SpawnPartSprite("ArmR", $"{Sprites2D}/Woman_ArmLace.png", dress.transform, new Vector3( 0.54f, 0.96f, 0f), 0.92f, 1).transform;

            rig.BadgeSR = AttachBadge2D(headSR.transform, new Vector3(0f, 2.65f, 0f), 1.2f, 12);
            rig.SetSortingOrder(sortOrder);
            return rig;
        }

        static Puppet2DHumanoid BuildVillager2D(string name, Transform parent, string torsoFile, string calmHead, string shockHead, bool withHammer, int sortOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<SortingGroup>();
            var rig = go.AddComponent<Puppet2DHumanoid>();

            var body = new GameObject("BodyRoot").transform;
            body.SetParent(go.transform, false);
            rig.BodyRoot = body;

            rig.LegLPivot = SpawnPartSprite("LegL", $"{Sprites2D}/Villager_Leg.png", body, new Vector3(-0.14f, 0.46f, 0f), 0.26f, 2).transform;
            rig.LegRPivot = SpawnPartSprite("LegR", $"{Sprites2D}/Villager_Leg.png", body, new Vector3( 0.14f, 0.46f, 0f), 0.26f, 3).transform;

            var tSR = SpawnPartSprite("Torso", $"{Sprites2D}/{torsoFile}", body, new Vector3(0f, 0.60f, 0f), 0.27f, 4);
            rig.TorsoSR = tSR;

            rig.HeadCalm = LoadSprite($"{Sprites2D}/{calmHead}");
            rig.HeadShock = LoadSprite($"{Sprites2D}/{shockHead}");
            var headSR = SpawnPartSprite("Head", $"{Sprites2D}/{calmHead}", tSR.transform, new Vector3(0f, 0.92f, 0f), 1.0f, 6);
            rig.HeadPivot = headSR.transform;
            rig.HeadSR = headSR;

            var armL = SpawnPartSprite("ArmL", $"{Sprites2D}/Villager_Arm.png", tSR.transform, new Vector3(-0.62f, 0.62f, 0f), 0.95f, 7);
            var armR = SpawnPartSprite("ArmR", $"{Sprites2D}/Villager_Arm.png", tSR.transform, new Vector3( 0.62f, 0.62f, 0f), 0.95f, 1);
            rig.ArmLPivot = armL.transform;
            rig.ArmRPivot = armR.transform;

            if (withHammer)
            {
                var clb = SpawnPartSprite("Hammer", $"{Sprites2D}/Prop_IronClub2D.png", armR.transform, new Vector3(0f, -1.35f, 0f), 1.65f, 8);
                clb.transform.localRotation = Quaternion.Euler(0f, 0f, -65f);
                rig.HandPropR = clb;
            }

            rig.BadgeSR = AttachBadge2D(headSR.transform, new Vector3(0f, 2.35f, 0f), 1.25f, 12);
            rig.SetSortingOrder(sortOrder);
            return rig;
        }

        static Puppet2DAnimal BuildSicse2D(string name, Transform parent, int sortOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<SortingGroup>();
            var rig = go.AddComponent<Puppet2DAnimal>();

            var body = new GameObject("BodyRoot").transform;
            body.SetParent(go.transform, false);
            rig.BodyRoot = body;

            var bSR = SpawnPartSprite("SicseBody", $"{Sprites2D}/Sicse_Body.png", body, new Vector3(0f, 0.62f, 0f), 0.25f, 4);
            rig.BodySR = bSR;

            rig.HeadHappy = LoadSprite($"{Sprites2D}/Sicse_HeadHappy.png");
            rig.HeadPanic = LoadSprite($"{Sprites2D}/Sicse_HeadPanic.png");
            var hSR = SpawnPartSprite("SicseHead", $"{Sprites2D}/Sicse_HeadHappy.png", bSR.transform, new Vector3(1.15f, -0.35f, 0f), 0.85f, 6);
            rig.HeadPivot = hSR.transform;
            rig.HeadSR = hSR;

            rig.LegBLPivot = SpawnPartSprite("LegBL", $"{Sprites2D}/Sicse_LegBL.png", bSR.transform, new Vector3(-1.35f, -0.75f, 0f), 0.95f, 2).transform;
            rig.LegBRPivot = SpawnPartSprite("LegBR", $"{Sprites2D}/Sicse_LegBR.png", bSR.transform, new Vector3(-0.78f, -0.82f, 0f), 0.95f, 3).transform;
            rig.LegFLPivot = SpawnPartSprite("LegFL", $"{Sprites2D}/Sicse_LegFL.png", bSR.transform, new Vector3( 0.45f, -0.85f, 0f), 0.95f, 5).transform;
            rig.LegFRPivot = SpawnPartSprite("LegFR", $"{Sprites2D}/Sicse_LegFR.png", bSR.transform, new Vector3( 1.05f, -0.85f, 0f), 0.95f, 3).transform;

            rig.BadgeSR = AttachBadge2D(hSR.transform, new Vector3(0.45f, 4.45f, 0f), 1.45f, 12);
            rig.SetSortingOrder(sortOrder);
            return rig;
        }

        static Puppet2DAnimal BuildChicken2D(string name, Transform parent, int sortOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<SortingGroup>();
            var rig = go.AddComponent<Puppet2DAnimal>();

            var body = new GameObject("BodyRoot").transform;
            body.SetParent(go.transform, false);
            rig.BodyRoot = body;

            var bSR = SpawnPartSprite("ChickenBody", $"{Sprites2D}/Chicken_Body.png", body, new Vector3(0f, 0.52f, 0f), 0.22f, 4);
            rig.BodySR = bSR;
            rig.WingLPivot = SpawnPartSprite("WingL", $"{Sprites2D}/Chicken_WingL.png", bSR.transform, new Vector3(-0.45f, 0.05f, 0f), 1.0f, 7).transform;
            rig.WingRPivot = SpawnPartSprite("WingR", $"{Sprites2D}/Chicken_WingR.png", bSR.transform, new Vector3( 0.28f, 0.05f, 0f), 1.0f, 2).transform;
            rig.LegFLPivot = SpawnPartSprite("LegL", $"{Sprites2D}/Chicken_LegL.png", bSR.transform, new Vector3(-0.25f, -1.25f, 0f), 0.95f, 5).transform;
            rig.LegFRPivot = SpawnPartSprite("LegR", $"{Sprites2D}/Chicken_LegR.png", bSR.transform, new Vector3( 0.65f, -1.15f, 0f), 0.95f, 3).transform;
            rig.SetSortingOrder(sortOrder);
            return rig;
        }

        static Puppet2DAnimal BuildDeer2D(string name, Transform parent, int sortOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<SortingGroup>();
            var rig = go.AddComponent<Puppet2DAnimal>();
            var body = new GameObject("BodyRoot").transform;
            body.SetParent(go.transform, false);
            rig.BodyRoot = body;

            var bSR = SpawnPartSprite("DeerBody", $"{Sprites2D}/Fauna_DeerBody2D.png", body, Vector3.zero, 0.42f, 4);
            rig.BodySR = bSR;
            var hSR = SpawnPartSprite("DeerHead", $"{Sprites2D}/Fauna_DeerHead2D.png", bSR.transform, new Vector3(0.75f, 0.28f, 0f), 0.92f, 6);
            rig.HeadPivot = hSR.transform;
            rig.HeadSR = hSR;
            rig.SetSortingOrder(sortOrder);
            return rig;
        }

        static Puppet2DAnimal BuildBird2D(string name, Transform parent, int sortOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<SortingGroup>();
            var rig = go.AddComponent<Puppet2DAnimal>();
            var body = new GameObject("BodyRoot").transform;
            body.SetParent(go.transform, false);
            rig.BodyRoot = body;

            rig.WingUpSprite = LoadSprite($"{Sprites2D}/Fauna_BirdWingUp2D.png");
            rig.WingDownSprite = LoadSprite($"{Sprites2D}/Fauna_BirdWingDown2D.png");
            rig.BodySR = SpawnPartSprite("Bird", $"{Sprites2D}/Fauna_BirdWingUp2D.png", body, Vector3.zero, 0.36f, 4);
            rig.SetSortingOrder(sortOrder);
            return rig;
        }

        // =====================================================================
        // HELPERS & UI
        // =====================================================================
        static SpriteRenderer SpawnSprite(string name, string assetPath, Transform parent, Vector3 localPos, float scale, int order, bool flipX = false)
            => SpawnPartSprite(name, assetPath, parent, localPos, scale, order * 20, flipX);

        static SpriteRenderer SpawnPartSprite(string name, string assetPath, Transform parent, Vector3 localPos, float scale, int rawOrder, bool flipX = false)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = new Vector3((flipX ? -1f : 1f) * scale, scale, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = LoadSprite(assetPath);
            sr.sortingOrder = rawOrder;
            return sr;
        }

        static SpriteRenderer AttachBadge2D(Transform head, Vector3 localPos, float scale, int rawOrder)
        {
            var sr = SpawnPartSprite("ReactionBadge", $"{Cutouts}/Cutout_Exclaim2D.png", head, localPos, scale, rawOrder);
            sr.gameObject.SetActive(false);
            return sr;
        }

        static Sprite LoadSprite(string assetPath) => AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);

        static void PopulateVoiceCueSlots(C1IntroCutsceneDirector dir)
        {
            dir.VoiceCueSlots = new[]
            {
                new C1IntroCutsceneDirector.VoiceCueSlot { CueId = "NARRATOR_01_VALLEY_INTRO",       StartTime = 0.80f,  WindowEndTime = 8.40f  },
                new C1IntroCutsceneDirector.VoiceCueSlot { CueId = "NARRATOR_02_VILLAGE_LIFE",       StartTime = 9.60f,  WindowEndTime = 17.40f },
                new C1IntroCutsceneDirector.VoiceCueSlot { CueId = "NARRATOR_03_NENESH_AND_SICSE",   StartTime = 18.60f, WindowEndTime = 29.40f },
                new C1IntroCutsceneDirector.VoiceCueSlot { CueId = "NARRATOR_04_SHADOW_CAPTURE",     StartTime = 37.00f, WindowEndTime = 42.80f },
                new C1IntroCutsceneDirector.VoiceCueSlot { CueId = "VOICE_05_WOMAN_SCREAM_ALERT",    StartTime = 47.60f, WindowEndTime = 52.40f },
                new C1IntroCutsceneDirector.VoiceCueSlot { CueId = "VOICE_07_NENESH_CALL_SHOCK",     StartTime = 64.80f, WindowEndTime = 67.20f },
                new C1IntroCutsceneDirector.VoiceCueSlot { CueId = "VOICE_07_SICSE_SACK_BLEAT",      StartTime = 68.00f, WindowEndTime = 72.00f },
                new C1IntroCutsceneDirector.VoiceCueSlot { CueId = "VOICE_07_RAIDER_TIE_LAUGH",      StartTime = 74.00f, WindowEndTime = 76.50f },
            };
        }

        static void BuildScreenSpaceUI(Camera cam, C1IntroCutsceneDirector dir)
        {
            var canvasGo = new GameObject("C1CutsceneCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 0.5f;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            canvasGo.AddComponent<GraphicRaycaster>();

            var burstGo = new GameObject("ComicBurstOverlay");
            burstGo.transform.SetParent(canvasGo.transform, false);
            var burstImg = burstGo.AddComponent<Image>();
            burstImg.sprite = LoadSprite($"{Cutouts}/Comic_Burst2D.png");
            var burstRect = burstGo.GetComponent<RectTransform>();
            burstRect.anchorMin = Vector2.zero; burstRect.anchorMax = Vector2.one;
            burstRect.offsetMin = Vector2.zero; burstRect.offsetMax = Vector2.zero;
            var burstCg = burstGo.AddComponent<CanvasGroup>();
            burstCg.alpha = 0f;
            dir.BurstOverlay = burstCg;
            dir.BurstRect = burstRect;

            CreateBar(canvasGo.transform, "LetterboxTop", true);
            CreateBar(canvasGo.transform, "LetterboxBottom", false);

            var fadeGo = new GameObject("FadeOverlay");
            fadeGo.transform.SetParent(canvasGo.transform, false);
            var fadeImg = fadeGo.AddComponent<Image>();
            fadeImg.color = new Color(Palette.ShadowInk.r, Palette.ShadowInk.g, Palette.ShadowInk.b, 0f);
            fadeImg.raycastTarget = false;
            var fadeRect = fadeGo.GetComponent<RectTransform>();
            fadeRect.anchorMin = Vector2.zero; fadeRect.anchorMax = Vector2.one;
            fadeRect.offsetMin = Vector2.zero; fadeRect.offsetMax = Vector2.zero;
            dir.FadeOverlay = fadeImg;
        }

        static void CreateBar(Transform parent, string name, bool top)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = Palette.ShadowInk;
            img.raycastTarget = false;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, top ? 1f : 0f);
            rt.anchorMax = new Vector2(1f, top ? 1f : 0f);
            rt.pivot = new Vector2(0.5f, top ? 1f : 0f);
            rt.sizeDelta = new Vector2(0f, 40f);
        }
    }
}
