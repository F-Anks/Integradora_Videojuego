using System.Collections.Generic;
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
    /// Builds the complete 87-second hybrid 2D/3D Initial Cutscene scene (Assets/Scenes/C1_IntroTupu.unity)
    /// with persisted smooth procedural 3D meshes, 2D illustrated cutouts, facial expression cards,
    /// URP post-processing, and pre-configured external voice sync cue slots.
    /// </summary>
    public static class C1IntroSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/C1_IntroTupu.unity";
        const string VolumeProfilePath = "Assets/Settings/C1CutsceneVolume.asset";
        const string MatFolder = "Assets/Materials/C1Cutscene";
        const string MeshFolder = "Assets/Art/GeneratedMeshes";

        static Shader _toonShader;
        static Shader _cutoutShader;
        static Shader _skyShader;
        static List<Material> _cutoutMats;

        [MenuItem("Nenesh/Build Full C1 Initial Cutscene (87s)")]
        public static void BuildFullScene()
        {
            Directory.CreateDirectory(MatFolder);
            Directory.CreateDirectory(MeshFolder);
            Directory.CreateDirectory("Assets/Scenes");

            EnsureTextureImportSettings();
            ComicMeshLibrary.ClearCache();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            if (QualitySettings.names.Length > 0)
                QualitySettings.SetQualityLevel(QualitySettings.names.Length - 1, true);
            Application.runInBackground = true;

            _toonShader = Shader.Find("Nenesh/ComicToon");
            _cutoutShader = Shader.Find("Nenesh/Cutout2D");
            _skyShader = Shader.Find("Nenesh/SkyGradient");
            if (_toonShader == null || _cutoutShader == null || _skyShader == null)
                throw new System.Exception("Custom Nenesh shaders missing in Assets/Shaders/.");

            _cutoutMats = new List<Material>();

            // Skybox & Trilight Ambient
            Material skyMat = CreateOrUpdateMat($"{MatFolder}/Mat_C1Sky.mat", _skyShader);
            skyMat.SetColor("_TopColor", Palette.SkyDayTop);
            skyMat.SetColor("_HorizonColor", Palette.SkyDayHorizon);
            skyMat.SetColor("_BottomColor", Palette.SkyDayBottom);
            skyMat.SetColor("_SunColor", Palette.SunWarmKey);
            RenderSettings.skybox = skyMat;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Palette.SkyDayTop;
            RenderSettings.ambientEquatorColor = Palette.SkyDayHorizon;
            RenderSettings.ambientGroundColor = Palette.WoodProp;

            // Directional Sun Light
            Light mainLight = Object.FindAnyObjectByType<Light>();
            if (mainLight != null)
            {
                mainLight.type = LightType.Directional;
                mainLight.color = Palette.SunWarmKey;
                mainLight.intensity = 1.25f;
                mainLight.shadows = LightShadows.Soft;
                mainLight.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
            }

            // Main Camera + URP Post-Processing
            Camera cam = Camera.main;
            var camData = cam.GetComponent<UniversalAdditionalCameraData>();
            if (camData == null) camData = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camData.volumeLayerMask = ~0;
            camData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 140f;
            cam.fieldOfView = 46f;

            BuildGlobalVolume();

            // Director Root
            var dirGo = new GameObject("C1IntroCutsceneDirector");
            var dir = dirGo.AddComponent<C1IntroCutsceneDirector>();
            dir.CameraTransform = cam.transform;
            dir.MainCamera = cam;
            dir.MainLight = mainLight;
            dir.SkyMaterial = skyMat;

            dir.BadgeExclaimMat = LoadCutoutMat("BadgeExclaim", "Assets/Art/Cutouts/Cutout_Exclaim2D.png", false);
            dir.BadgeQuestionMat = LoadCutoutMat("BadgeQuestion", "Assets/Art/Cutouts/Cutout_Question2D.png", false);

            // Build all 3 theatrical hybrid 2D/3D stages
            BuildStageA_ValleyOverlook(dir);
            BuildStageB_VillagePlaza(dir);
            BuildStageC_ForestBorder(dir);

            dir.CutoutMaterials = _cutoutMats.ToArray();
            PopulateVoiceCueSlots(dir);
            BuildScreenSpaceUI(cam, dir);

            // Evaluate initial frame t=0 so Scene/Game View immediately displays Shot 1 cleanly!
            dir.ApplyAtTime(0.0f);

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log($"[C1IntroSceneBuilder] Successfully built {ScenePath} (87.0s, 8 shots).");
        }

        static void EnsureTextureImportSettings()
        {
            string[] folders = { "Assets/Art/Cutouts", "Assets/Art/Faces" };
            foreach (string folder in folders)
            {
                if (!Directory.Exists(folder)) continue;
                foreach (string file in Directory.GetFiles(folder, "*.png"))
                {
                    string assetPath = file.Replace('\\', '/');
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
                    var imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                    if (imp != null && (!imp.alphaIsTransparency || imp.wrapMode != TextureWrapMode.Clamp))
                    {
                        imp.alphaIsTransparency = true;
                        imp.wrapMode = TextureWrapMode.Clamp;
                        imp.mipmapEnabled = false;
                        imp.SaveAndReimport();
                    }
                }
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

            if (!profile.TryGet<Bloom>(out var bloom)) bloom = profile.Add<Bloom>(true);
            bloom.threshold.overrideState = true; bloom.threshold.value = 0.88f;
            bloom.intensity.overrideState = true; bloom.intensity.value = 0.42f;
            bloom.scatter.overrideState = true; bloom.scatter.value = 0.65f;

            if (!profile.TryGet<Vignette>(out var vig)) vig = profile.Add<Vignette>(true);
            vig.intensity.overrideState = true; vig.intensity.value = 0.20f;
            vig.color.overrideState = true; vig.color.value = Palette.ShadowInk;

            if (!profile.TryGet<ColorAdjustments>(out var ca)) ca = profile.Add<ColorAdjustments>(true);
            ca.saturation.overrideState = true; ca.saturation.value = 15f;
            ca.contrast.overrideState = true; ca.contrast.value = 10f;

            EditorUtility.SetDirty(profile);
            vol.sharedProfile = profile;
        }

        // =====================================================================
        // STAGE A: VALLEY OVERLOOK (X = -120) — Shot 1
        // =====================================================================
        static void BuildStageA_ValleyOverlook(C1IntroCutsceneDirector dir)
        {
            var root = new GameObject("StageA_ValleyOverlook");
            root.transform.position = new Vector3(-120f, 0f, 0f);
            dir.ValleyStageRoot = root.transform.gameObject;
            Transform p = root.transform;

            // Painted 2D Mountain Valley Panorama in deep Z
            SpawnCutoutQuad("ValleyBackdrop2D", "Assets/Art/Cutouts/Backdrop_Valley2D.png", p, new Vector3(0f, 8.2f, 33f), 25.5f);

            // 3D Meadow Floor + Sparkling Stream + Dirt Road
            SpawnSmoothMesh("ValleyGround", SaveMesh("Box_ValleyGround", ComicMeshLibrary.GetRoundedBox(36f, 0.5f, 36f, 0.15f)),
                p, new Vector3(0f, -0.25f, 12f), Vector3.one, Palette.GrassGround);
            SpawnSmoothMesh("ValleyStream", SaveMesh("Box_Stream", ComicMeshLibrary.GetRoundedBox(2.2f, 0.12f, 24f, 0.05f)),
                p, new Vector3(-1.1f, 0.02f, 13f), Vector3.one, Palette.RiverBlue, Quaternion.Euler(0f, 12f, 0f));
            SpawnSmoothMesh("ValleyPath", SaveMesh("Box_Path", ComicMeshLibrary.GetRoundedBox(1.8f, 0.10f, 22f, 0.04f)),
                p, new Vector3(1.2f, 0.01f, 13f), Vector3.one, Palette.DirtPath, Quaternion.Euler(0f, -8f, 0f));

            // 3D Flanking Mountains with Snow Caps
            Mesh mtnMesh = SaveMesh("MountainCone", ComicMeshLibrary.GetMountainCone());
            Vector3[] mtnPos = {
                new Vector3(-15.5f, -0.2f, 22f), new Vector3(-11.0f, -0.2f, 26f),
                new Vector3( 15.2f, -0.2f, 21f), new Vector3( 11.4f, -0.2f, 26.5f)
            };
            Vector3[] mtnScale = {
                new Vector3(7.5f, 11.5f, 7.5f), new Vector3(6.2f, 9.4f, 6.2f),
                new Vector3(7.8f, 12.0f, 7.8f), new Vector3(6.4f, 9.8f, 6.4f)
            };
            for (int i = 0; i < mtnPos.Length; i++)
            {
                var mtn = SpawnSmoothMesh($"Mountain3D_{i}", mtnMesh, p, mtnPos[i], mtnScale[i], Palette.MountainRock);
                SpawnSmoothMesh($"SnowCap_{i}", mtnMesh, mtn.transform, new Vector3(0f, 0.64f, 0f), new Vector3(0.38f, 0.37f, 0.38f), Palette.SnowCap);
            }

            // Miniature 3D Village of Tupu nestled in the valley mid-distance
            var miniVillage = new GameObject("MiniTupuCluster").transform;
            miniVillage.SetParent(p, false);
            miniVillage.localPosition = new Vector3(0.2f, 0f, 18.5f);
            Build3DCottage("MiniCottage_A", miniVillage, new Vector3(-2.1f, 0f, 0.5f), 0.42f, 18f);
            Build3DCottage("MiniCottage_B", miniVillage, new Vector3( 0.0f, 0f, 1.4f), 0.46f, -8f);
            Build3DCottage("MiniCottage_C", miniVillage, new Vector3( 2.2f, 0f, 0.3f), 0.40f, -24f);
            Build3DTower("MiniWatchtower", miniVillage, new Vector3(1.1f, 0f, 2.2f), 0.42f, out _, out _);

            // Drifting 2D Clouds
            var cA = SpawnCutoutQuad("ValleyCloud_A", "Assets/Art/Cutouts/Cutout_CloudA.png", p, new Vector3(-8f, 10.2f, 26f), 3.4f);
            var cB = SpawnCutoutQuad("ValleyCloud_B", "Assets/Art/Cutouts/Cutout_CloudB.png", p, new Vector3( 8f, 10.8f, 27.5f), 3.1f);
            dir.ValleyClouds = new[] { cA, cB };

            // Local Flora: 2D + 3D Trees & Foreground Framing Bushes
            SpawnCutoutQuad("ValleyTree_FG_L", "Assets/Art/Cutouts/Cutout_Tree.png", p, new Vector3(-5.8f, 2.7f, 2.2f), 5.6f);
            SpawnCutoutQuad("ValleyTree_FG_R", "Assets/Art/Cutouts/Cutout_Tree.png", p, new Vector3( 6.0f, 2.8f, 2.6f), 5.8f, flipX: true);
            SpawnCutoutQuad("ValleyBush_FG_L", "Assets/Art/Cutouts/Cutout_Bush.png", p, new Vector3(-3.8f, 0.7f, -0.8f), 1.9f);
            SpawnCutoutQuad("ValleyBush_FG_R", "Assets/Art/Cutouts/Cutout_Bush.png", p, new Vector3( 3.9f, 0.7f, -0.6f), 1.85f, flipX: true);
            Build3DStylizedTree("Valley3DTree_L", p, new Vector3(-6.8f, 0f, 10.5f), 1.15f);
            Build3DStylizedTree("Valley3DTree_R", p, new Vector3( 6.6f, 0f, 11.2f), 1.20f);

            // Local Fauna: 2 Grazing 3D Deer + 4 Gliding Birds
            dir.ValleyDeerA = BuildQuadrupedRig("ValleyDeer_A", p, isGoat: false);
            dir.ValleyDeerB = BuildQuadrupedRig("ValleyDeer_B", p, isGoat: false);

            Mesh puff = SaveMesh("PuffSphere", ComicMeshLibrary.GetPuffSphere());
            dir.ValleyBirds = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                var bird = SpawnSmoothMesh($"ValleyBird_{i}", puff, p, new Vector3(-6f + i * 3f, 6f, 12f), new Vector3(0.45f, 0.16f, 0.35f), Palette.ChickenWhite);
                dir.ValleyBirds[i] = bird.transform;
            }
        }

        // =====================================================================
        // STAGE B: TUPU VILLAGE PLAZA (X = 0) — Shots 2, 3, 5
        // =====================================================================
        static void BuildStageB_VillagePlaza(C1IntroCutsceneDirector dir)
        {
            var root = new GameObject("StageB_VillagePlaza");
            root.transform.position = Vector3.zero;
            dir.VillageStageRoot = root;
            Transform p = root.transform;

            // 2D Painted Village Backdrop + Clouds
            SpawnCutoutQuad("VillageBackdrop2D", "Assets/Art/Cutouts/Backdrop_Tupu2D.png", p, new Vector3(0f, 5.4f, 22f), 18.5f);
            SpawnCutoutQuad("PlazaCloud_A", "Assets/Art/Cutouts/Cutout_CloudA.png", p, new Vector3(-6.5f, 8.6f, 18.5f), 2.8f);
            SpawnCutoutQuad("PlazaCloud_B", "Assets/Art/Cutouts/Cutout_CloudB.png", p, new Vector3( 6.8f, 8.2f, 19.2f), 2.6f);

            // 3D Cobblestone Plaza & Grass Surround
            SpawnSmoothMesh("VillageGrassBase", SaveMesh("Box_VillageGrass", ComicMeshLibrary.GetRoundedBox(30f, 0.3f, 26f, 0.1f)),
                p, new Vector3(0f, -0.22f, 6f), Vector3.one, Palette.GrassGround);
            SpawnSmoothMesh("CobblePlaza", SaveMesh("Box_CobblePlaza", ComicMeshLibrary.GetRoundedBox(15f, 0.18f, 11f, 0.08f)),
                p, new Vector3(0f, -0.08f, 2.2f), Vector3.one, Palette.CobbleWarm);

            // Hybrid 3D Cottages + 2D Cottages + Trees
            Build3DCottage("PlazaCottage_L", p, new Vector3(-6.8f, 0f, 7.2f), 1.0f, 24f);
            Build3DCottage("PlazaCottage_R", p, new Vector3( 7.2f, 0f, 7.4f), 1.0f, -22f);
            SpawnCutoutQuad("CutoutCottage_MidL", "Assets/Art/Cutouts/Cutout_Cottage.png", p, new Vector3(-3.8f, 2.2f, 11.2f), 4.6f);
            SpawnCutoutQuad("CutoutTree_L", "Assets/Art/Cutouts/Cutout_Tree.png", p, new Vector3(-8.4f, 2.5f, 4.5f), 5.2f);
            SpawnCutoutQuad("CutoutTree_R", "Assets/Art/Cutouts/Cutout_Tree.png", p, new Vector3( 8.5f, 2.6f, 4.8f), 5.4f, flipX: true);
            SpawnCutoutQuad("PlazaBush_FGL", "Assets/Art/Cutouts/Cutout_Bush.png", p, new Vector3(-4.8f, 0.35f, -3.6f), 1.5f);
            SpawnCutoutQuad("PlazaBush_FGR", "Assets/Art/Cutouts/Cutout_Bush.png", p, new Vector3( 4.8f, 0.35f, -3.5f), 1.5f, flipX: true);

            // Tall 3D Watchtower / Granary Building (Target of Shot 5 Catapult Boulder!)
            Build3DTower("TallVillageTower", p, new Vector3(2.4f, 0f, 10.2f), 1.0f, out Transform intactRoof, out Transform brokenRoof);
            dir.TallTowerRoofIntact = intactRoof;
            dir.TallTowerRoofBroken = brokenRoof;

            // Giant 3D Catapult Boulder + Debris + Impact Dust
            Mesh boulderMesh = SaveMesh("Boulder", ComicMeshLibrary.GetBoulder());
            dir.CatapultBoulder = SpawnSmoothMesh("CatapultBoulder3D", boulderMesh, p, new Vector3(2.4f, 12f, 10f), Vector3.one * 1.15f, Palette.BoulderGray).transform;
            dir.TowerImpactDust = SpawnCutoutQuad("TowerImpactDust2D", "Assets/Art/Cutouts/Cutout_DustCloud2D.png", p, new Vector3(2.4f, 5.6f, 9.2f), 2.5f, registerStorm: false);

            Mesh debrisBox = SaveMesh("Box_Debris", ComicMeshLibrary.GetRoundedBox(0.55f, 0.35f, 0.45f, 0.08f));
            dir.TowerDebrisChunks = new Transform[8];
            for (int i = 0; i < 8; i++)
            {
                Color col = i % 2 == 0 ? Palette.RoofTerracotta : Palette.TimberBeam;
                dir.TowerDebrisChunks[i] = SpawnSmoothMesh($"TowerDebris_{i}", debrisBox, p, new Vector3(2.4f, 5.6f, 10f), Vector3.one, col).transform;
                dir.TowerDebrisChunks[i].gameObject.SetActive(false);
            }

            // Banquet Table + Bowls (Left Plaza) & Smith Workbench + Barrels (Right Plaza)
            BuildBanquetTable(p, new Vector3(-2.4f, 0f, 1.85f));
            BuildWorkbenchAndBarrels(p, new Vector3(3.15f, 0f, 1.65f));

            // Village Actors
            dir.VillagerEaterA = BuildHumanoidRig("VillagerEaterA", p, Palette.VillagerOlive, Palette.NeneshHair, false, false);
            dir.VillagerEaterB = BuildHumanoidRig("VillagerEaterB", p, Palette.VillagerOchre, Palette.LeatherBrown, false, false);
            dir.VillagerSmith = BuildHumanoidRig("VillagerSmith", p, Palette.VillagerRust, Palette.ShadowInk, false, false, addHammer: true);
            dir.VillagerCarrier = BuildHumanoidRig("VillagerCarrier", p, Palette.VillagerBlue, Palette.NeneshHair, false, false);
            dir.CarriedCrateVillage = SpawnSmoothMesh("CarriedCrate", SaveMesh("Box_Crate", ComicMeshLibrary.GetRoundedBox(0.68f, 0.62f, 0.68f, 0.07f)),
                p, Vector3.zero, Vector3.one, Palette.WoodLight).transform;

            // Stylized Blonde Alert Villager Woman (~40% inspired by photo: smooth 3D cream laced dress + wavy blonde hair + sky-blue 2D pie-eyes!)
            dir.AlertWomanVillage = BuildAlertWomanRig("AlertVillagerWoman", p);
            dir.ScreamWaveQuad = SpawnCutoutQuad("ScreamSonicWave2D", "Assets/Art/Cutouts/Cutout_ScreamWave2D.png", p, Vector3.zero, 2.2f, registerStorm: false);

            // Nenesh + Cameo Barrel + 2D Hybrid Reveal Card + Sicse + Chicken + Dust Puffs
            dir.NeneshVillage = BuildNeneshRig("Nenesh_Village", p, withEquippedWeapons: false, out _, out _);
            dir.NeneshCameoBarrel = SpawnBarrel("NeneshWorkBarrel", p, new Vector3(0.85f, 0.52f, 0.15f)).transform;
            dir.NeneshRevealCard2D = SpawnCutoutQuad("NeneshCard2D", "Assets/Art/Cutouts/Cutout_Nenesh2D.png", p, Vector3.zero, 1.8f);
            dir.SicseVillage = BuildQuadrupedRig("Sicse_Village", p, isGoat: true);
            dir.ChickenVillage = SpawnCutoutQuad("Chicken_Village2D", "Assets/Art/Cutouts/Cutout_Chicken2D.png", p, Vector3.zero, 0.92f);

            dir.DustPuffsVillage = new Transform[3];
            for (int i = 0; i < 3; i++)
                dir.DustPuffsVillage[i] = SpawnCutoutQuad($"ChaseDust_{i}", "Assets/Art/Cutouts/Cutout_DustCloud2D.png", p, Vector3.zero, 0.85f, registerStorm: false);
        }

        // =====================================================================
        // STAGE C: VILLAGE-FOREST BORDER (X = +120) — Shots 4, 6, 7, 8
        // =====================================================================
        static void BuildStageC_ForestBorder(C1IntroCutsceneDirector dir)
        {
            var root = new GameObject("StageC_ForestBorder");
            root.transform.position = new Vector3(120f, 0f, 0f);
            dir.ForestStageRoot = root;
            Transform p = root.transform;

            // Distant Village Backdrop on Left (-X) transitioning into Deep Forest on Right (+X)
            SpawnCutoutQuad("BorderVillageBG", "Assets/Art/Cutouts/Backdrop_Tupu2D.png", p, new Vector3(-4.5f, 5.2f, 20f), 17.0f);

            // Ground: Grass + Dirt Forest Trail + Village Cobble Edge
            SpawnSmoothMesh("BorderGround", SaveMesh("Box_BorderGround", ComicMeshLibrary.GetRoundedBox(36f, 0.3f, 28f, 0.1f)),
                p, new Vector3(0f, -0.22f, 5f), Vector3.one, Palette.GrassDark);
            SpawnSmoothMesh("ForestDirtTrail", SaveMesh("Box_DirtTrail", ComicMeshLibrary.GetRoundedBox(22f, 0.12f, 4.2f, 0.06f)),
                p, new Vector3(0.5f, -0.05f, 0.25f), Vector3.one, Palette.DirtPath);

            // Left Side (-X): Village Border Cottages, Wooden Fence, Barrels & Fire Light!
            Build3DCottage("BorderCottage_A", p, new Vector3(-6.2f, 0f, 5.2f), 0.96f, 16f);
            Build3DCottage("BorderCottage_B", p, new Vector3(-2.8f, 0f, 6.8f), 0.92f, -10f);
            Build3DTower("BorderTowerBG", p, new Vector3(-5.0f, 0f, 9.5f), 0.82f, out _, out _);
            SpawnCutoutQuad("BorderCottage2D", "Assets/Art/Cutouts/Cutout_Cottage.png", p, new Vector3(-8.4f, 2.2f, 7.8f), 4.5f);

            // Wooden Palisade Gate Posts marking Village-Forest Threshold
            Mesh postMesh = SaveMesh("Limb_Post", ComicMeshLibrary.GetLimb(0.16f, 0.18f, 1.8f));
            SpawnSmoothMesh("GatePost_Front", postMesh, p, new Vector3(-1.4f, 1.75f, -1.6f), Vector3.one, Palette.TimberBeam);
            SpawnSmoothMesh("GatePost_Back", postMesh, p, new Vector3(-1.4f, 1.75f,  2.2f), Vector3.one, Palette.TimberBeam);

            // Toppled Barrel + Improvised Weapons on the Ground (Barrel Lid + Forest Stick for Shot 8!)
            var brokenBarrel = SpawnBarrel("BorderBarrel_Side", p, new Vector3(-3.65f, 0.48f, 0.65f));
            brokenBarrel.transform.localRotation = Quaternion.Euler(0f, 18f, 78f);

            Mesh lidMesh = SaveMesh("BarrelLid", ComicMeshLibrary.GetBarrelLid());
            Mesh stickMesh = SaveMesh("StickMesh", ComicMeshLibrary.GetLimb(0.065f, 0.048f, 0.88f));
            dir.WorldBarrelLid = SpawnSmoothMesh("WorldBarrelLid", lidMesh, p, new Vector3(-3.42f, 0.14f, -0.10f), Vector3.one * 1.05f, Palette.WoodLight, Quaternion.Euler(68f, 25f, 12f)).transform;
            dir.WorldForestStick = SpawnSmoothMesh("WorldForestStick", stickMesh, p, new Vector3(-2.55f, 0.10f, -0.08f), Vector3.one, Palette.WoodProp, Quaternion.Euler(84f, 42f, 0f)).transform;

            // Fire Point Light + 5 Cartoon 2D Fire Plumes on Village Border!
            var fireLightGo = new GameObject("RaidFirePointLight");
            fireLightGo.transform.SetParent(p, false);
            fireLightGo.transform.localPosition = new Vector3(-4.0f, 3.2f, 4.2f);
            var fl = fireLightGo.AddComponent<Light>();
            fl.type = LightType.Point;
            fl.range = 18f;
            fl.color = Palette.FireOrange;
            fl.intensity = 0f;
            dir.FirePointLight = fl;

            Vector3[] firePositions = {
                new Vector3(-5.6f, 2.3f, 3.6f),
                new Vector3(-2.5f, 2.4f, 4.9f),
                new Vector3(-4.5f, 4.4f, 7.6f),
                new Vector3(-7.0f, 2.0f, 4.8f),
                new Vector3(-0.9f, 1.8f, 4.2f)
            };
            dir.FirePlumesBorder = new Transform[firePositions.Length];
            for (int i = 0; i < firePositions.Length; i++)
            {
                dir.FirePlumesBorder[i] = SpawnCutoutQuad($"BorderFirePlume_{i}", "Assets/Art/Cutouts/Cutout_FirePlume2D.png",
                    p, firePositions[i], 2.9f, flipX: i % 2 == 1, registerStorm: false);
                dir.FirePlumesBorder[i].gameObject.SetActive(false);
            }

            // Right Side (+X): Dense Forest Trees, Exposed Trip Root & Chicken Hide Bushes!
            SpawnSmoothMesh("TripRootRock", SaveMesh("Boulder", ComicMeshLibrary.GetBoulder()),
                p, new Vector3(0.35f, 0.08f, 0.25f), new Vector3(0.42f, 0.22f, 0.35f), Palette.TimberBeam);

            Build3DStylizedTree("ForestTree3D_A", p, new Vector3( 1.2f, 0f, 3.4f), 1.22f);
            Build3DStylizedTree("ForestTree3D_B", p, new Vector3( 4.6f, 0f, 3.1f), 1.30f);
            Build3DStylizedTree("ForestTree3D_C", p, new Vector3( 7.4f, 0f, 2.6f), 1.25f);
            SpawnCutoutQuad("ForestTree2D_A", "Assets/Art/Cutouts/Cutout_Tree.png", p, new Vector3( 2.8f, 2.7f, 4.6f), 5.6f);
            SpawnCutoutQuad("ForestTree2D_B", "Assets/Art/Cutouts/Cutout_Tree.png", p, new Vector3( 6.4f, 2.8f, 4.4f), 5.8f, flipX: true);
            SpawnCutoutQuad("ForestTree2D_C", "Assets/Art/Cutouts/Cutout_Tree.png", p, new Vector3( 9.5f, 2.8f, 3.8f), 5.8f);

            // Dense Bush Cluster where Chicken vanishes in Shot 4!
            var bush1 = SpawnCutoutQuad("HideBush_1", "Assets/Art/Cutouts/Cutout_Bush.png", p, new Vector3(3.75f, 0.65f, 0.45f), 1.65f);
            var bush2 = SpawnCutoutQuad("HideBush_2", "Assets/Art/Cutouts/Cutout_Bush.png", p, new Vector3(4.45f, 0.72f, 0.75f), 1.80f, flipX: true);
            var bush3 = SpawnCutoutQuad("HideBush_3", "Assets/Art/Cutouts/Cutout_Bush.png", p, new Vector3(4.05f, 0.58f, 0.15f), 1.45f);
            dir.ForestHideBushes = new[] { bush1, bush2, bush3 };

            // Shot 4 Actors: Sicse, Chicken, Trip Dust, 2D+3D Shadow Raiders & Ambush Sack
            dir.SicseForest = BuildQuadrupedRig("Sicse_Forest", p, isGoat: true);
            dir.ChickenForest = SpawnCutoutQuad("Chicken_Forest2D", "Assets/Art/Cutouts/Cutout_Chicken2D.png", p, Vector3.zero, 0.92f);
            dir.ForestTripDust = SpawnCutoutQuad("ForestTripDust2D", "Assets/Art/Cutouts/Cutout_DustCloud2D.png", p, Vector3.zero, 1.4f, registerStorm: false);
            dir.ShadowRaidersCard2D = SpawnCutoutQuad("ShadowRaiders2D", "Assets/Art/Cutouts/Cutout_ShadowRaiders2D.png", p, Vector3.zero, 2.5f, registerStorm: false);

            dir.ShadowRaiders3D = new ComicHumanoidRig[3];
            for (int i = 0; i < 3; i++)
                dir.ShadowRaiders3D[i] = BuildHumanoidRig($"ShadowRaider3D_{i}", p, Palette.ShadowCloak, Palette.ShadowCloak, isRaider: true, isShadowSilhouette: true);

            Mesh sackMesh = SaveMesh("BurlapSack", ComicMeshLibrary.GetBurlapSack());
            dir.AmbushSack3D = SpawnSmoothMesh("AmbushSack3D", sackMesh, p, Vector3.zero, Vector3.one * 1.15f, Palette.BurlapSack).transform;

            // Shot 6 & 8 Raid Crowd (4 Raiders + 2 Border Villagers + Stolen Loot Sack)
            dir.RaidAttackers = new ComicHumanoidRig[4];
            for (int i = 0; i < 4; i++)
                dir.RaidAttackers[i] = BuildHumanoidRig($"RaidAttacker_{i}", p, Palette.RaiderSteel, Palette.ShadowInk, isRaider: true, isShadowSilhouette: false, addHammer: true);

            dir.BorderVillagers = new ComicHumanoidRig[2];
            dir.BorderVillagers[0] = BuildHumanoidRig("BorderVillager_Defender", p, Palette.VillagerOlive, Palette.LeatherBrown, false, false, addHammer: true);
            dir.BorderVillagers[1] = BuildHumanoidRig("BorderVillager_Runner", p, Palette.VillagerOchre, Palette.NeneshHair, false, false);

            var lootSack = SpawnSmoothMesh("StolenGoldSack", sackMesh, p, Vector3.zero, Vector3.one * 0.78f, Palette.BrassGold).transform;
            dir.StolenLootProps = new[] { lootSack };

            // Shot 7 & 8 Key Actors: Nenesh (with Equipped Lid & Stick), RaiderCaptor, Struggle Sack + Rope + Sicse Poking Head!
            dir.NeneshBorder = BuildNeneshRig("Nenesh_Border", p, withEquippedWeapons: true, out Transform eqLid, out Transform eqStick);
            dir.EquippedBarrelLid = eqLid;
            dir.EquippedForestStick = eqStick;

            dir.RaiderCaptor = BuildHumanoidRig("RaiderCaptor", p, Palette.RaiderSteel, Palette.ShadowInk, isRaider: true, isShadowSilhouette: false);

            var struggleSackGo = SpawnSmoothMesh("StruggleSack3D", sackMesh, p, Vector3.zero, Vector3.one * 1.22f, Palette.BurlapSack);
            dir.StruggleSackRoot = struggleSackGo.transform;
            var ropeKnot = SpawnSmoothMesh("RopeKnot3D", SaveMesh("Box_Rope", ComicMeshLibrary.GetRoundedBox(0.52f, 0.12f, 0.52f, 0.05f)),
                struggleSackGo.transform, new Vector3(0f, 0.28f, 0f), Vector3.one, Palette.CrimsonScarf);
            dir.RopeKnot3D = ropeKnot.transform;

            dir.SicseHeadInSack = BuildQuadrupedRig("SicseHeadInSack", p, isGoat: true);
            dir.SicseHeadInSack.transform.localScale = Vector3.one * 0.84f;
            // Hide rear half so only Sicse's head, bandana & front hooves poke out of the sack mouth!
            if (dir.SicseHeadInSack.LegBL != null) dir.SicseHeadInSack.LegBL.gameObject.SetActive(false);
            if (dir.SicseHeadInSack.LegBR != null) dir.SicseHeadInSack.LegBR.gameObject.SetActive(false);
            if (dir.SicseHeadInSack.Tail != null) dir.SicseHeadInSack.Tail.gameObject.SetActive(false);
            dir.SicseHeadInSack.gameObject.SetActive(false);
            dir.StruggleDustQuad = SpawnCutoutQuad("StruggleDust2D", "Assets/Art/Cutouts/Cutout_DustCloud2D.png", p, Vector3.zero, 1.1f, registerStorm: false);
        }

        // =====================================================================
        // CHARACTER RIG FACTORIES (SMOOTH 3D + 2D EXPRESSIVE FACES)
        // =====================================================================
        static ComicHumanoidRig BuildNeneshRig(string name, Transform parent, bool withEquippedWeapons, out Transform eqLid, out Transform eqStick)
        {
            var rig = BuildHumanoidRig(name, parent, Palette.NeneshTunic, Palette.NeneshHair, isRaider: false, isShadowSilhouette: false);
            rig.FacePrimary = LoadCutoutMat("Face_Happy", "Assets/Art/Faces/Face_Happy.png", false);
            rig.FaceAlt = LoadCutoutMat("Face_WorkFocus", "Assets/Art/Faces/Face_WorkFocus.png", false);
            rig.FaceShock = LoadCutoutMat("Face_Shocked", "Assets/Art/Faces/Face_Shocked.png", false);
            rig.FaceAngry = LoadCutoutMat("Face_AngryHero", "Assets/Art/Faces/Face_AngryHero.png", false);
            rig.SetFace(rig.FacePrimary);

            // Red Scarf + Blue Bedroll + Backpack matching Nenesh's reference sheet!
            SpawnSmoothMesh("CrimsonScarf", SaveMesh("Box_Scarf", ComicMeshLibrary.GetRoundedBox(0.46f, 0.16f, 0.46f, 0.07f)),
                rig.Torso, new Vector3(0f, 0.34f, 0.02f), Vector3.one, Palette.CrimsonScarf);
            SpawnSmoothMesh("Backpack", SaveMesh("Box_Pack", ComicMeshLibrary.GetRoundedBox(0.42f, 0.48f, 0.24f, 0.06f)),
                rig.Torso, new Vector3(0f, 0.05f, -0.26f), Vector3.one, Palette.LeatherBrown);
            SpawnSmoothMesh("BedrollBlue", SaveMesh("Limb_Bedroll", ComicMeshLibrary.GetLimb(0.13f, 0.13f, 0.62f)),
                rig.Torso, new Vector3(-0.31f, 0.34f, -0.26f), Vector3.one, Palette.BedrollBlue, Quaternion.Euler(0f, 0f, -90f));

            eqLid = null;
            eqStick = null;
            if (withEquippedWeapons)
            {
                Mesh lidMesh = SaveMesh("BarrelLid", ComicMeshLibrary.GetBarrelLid());
                Mesh stickMesh = SaveMesh("StickMesh", ComicMeshLibrary.GetLimb(0.065f, 0.048f, 0.92f));
                var lidGo = SpawnSmoothMesh("EquippedBarrelLid", lidMesh, rig.HandSlotL, new Vector3(-0.10f, -0.02f, 0.16f),
                    Vector3.one * 0.96f, Palette.WoodLight, Quaternion.Euler(82f, 22f, 0f));
                SpawnSmoothMesh("LidRimIron", lidMesh, lidGo.transform, Vector3.zero,
                    new Vector3(1.05f, 0.55f, 1.05f), Palette.RaiderSteel);
                eqLid = lidGo.transform;

                eqStick = SpawnSmoothMesh("EquippedForestStick", stickMesh, rig.HandSlotR, new Vector3(0f, 0.04f, 0.06f),
                    Vector3.one, Palette.WoodLight, Quaternion.Euler(-110f, 0f, 0f)).transform;
                eqLid.gameObject.SetActive(false);
                eqStick.gameObject.SetActive(false);
            }
            return rig;
        }

        static ComicHumanoidRig BuildAlertWomanRig(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rig = go.AddComponent<ComicHumanoidRig>();

            var body = new GameObject("BodyPivot").transform;
            body.SetParent(go.transform, false);
            rig.BodyPivot = body;

            // Smooth 3D medieval cream peasant dress with lace bodice & cuffs (~40% ref nod!)
            var dress = SpawnSmoothMesh("CreamPeasantDress", SaveMesh("DressTorso", ComicMeshLibrary.GetDressTorso()),
                body, new Vector3(0f, 0.78f, 0f), Vector3.one, Palette.DressCream).transform;
            rig.Torso = dress;

            SpawnSmoothMesh("BodiceLaceTrim", SaveMesh("Box_LaceTrim", ComicMeshLibrary.GetRoundedBox(0.46f, 0.12f, 0.44f, 0.05f)),
                dress, new Vector3(0f, 0.22f, 0.03f), Vector3.one, Palette.DressLace);
            SpawnSmoothMesh("PearlNecklace", SaveMesh("Box_Necklace", ComicMeshLibrary.GetRoundedBox(0.28f, 0.05f, 0.28f, 0.02f)),
                dress, new Vector3(0f, 0.36f, 0.02f), Vector3.one, Palette.UiCream);

            // Smooth 3D Head + 2D Sky-Blue Pie-Eye Faces
            var headPivot = new GameObject("HeadPivot").transform;
            headPivot.SetParent(dress, false);
            headPivot.localPosition = new Vector3(0f, 0.68f, 0f);
            rig.HeadPivot = headPivot;

            SpawnSmoothMesh("Head3D", SaveMesh("Head", ComicMeshLibrary.GetHead()), headPivot, Vector3.zero, Vector3.one * 0.94f, Palette.SkinWarm);
            rig.FacePrimary = LoadCutoutMat("Face_WomanHappy", "Assets/Art/Faces/Face_WomanHappy.png", false);
            rig.FaceShock = LoadCutoutMat("Face_WomanScream", "Assets/Art/Faces/Face_WomanScream.png", false);
            rig.FaceRenderer = AttachFaceQuad(headPivot, rig.FacePrimary, new Vector3(0f, -0.02f, 0.345f), 0.52f);

            // Soft Wavy 3D Golden-Blonde Hair Locks framing face & shoulders!
            var hairRoot = new GameObject("WavyBlondeHair").transform;
            hairRoot.SetParent(headPivot, false);
            rig.HairRoot = hairRoot;
            Mesh puff = SaveMesh("PuffSphere", ComicMeshLibrary.GetPuffSphere());
            SpawnSmoothMesh("HairCrown", puff, hairRoot, new Vector3(0f, 0.16f, -0.05f), new Vector3(0.76f, 0.56f, 0.74f), Palette.BlondeWavy);
            SpawnSmoothMesh("HairWaveL1", puff, hairRoot, new Vector3(-0.31f, -0.02f, 0.02f), new Vector3(0.32f, 0.46f, 0.36f), Palette.BlondeWavy);
            SpawnSmoothMesh("HairWaveR1", puff, hairRoot, new Vector3( 0.31f, -0.02f, 0.02f), new Vector3(0.32f, 0.46f, 0.36f), Palette.BlondeWavy);
            SpawnSmoothMesh("HairWaveL2", puff, hairRoot, new Vector3(-0.34f, -0.32f, -0.04f), new Vector3(0.28f, 0.44f, 0.30f), Palette.BlondeWavy);
            SpawnSmoothMesh("HairWaveR2", puff, hairRoot, new Vector3( 0.34f, -0.32f, -0.04f), new Vector3(0.28f, 0.44f, 0.30f), Palette.BlondeWavy);

            // Lace-sleeved Arms + Boots
            Mesh armMesh = SaveMesh("Limb_WomanArm", ComicMeshLibrary.GetLimb(0.085f, 0.075f, 0.44f));
            rig.ArmL = CreateLimbWithHand("ArmL", dress, new Vector3(-0.27f, 0.28f, 0f), armMesh, Palette.DressLace, Palette.SkinWarm, out rig.HandSlotL);
            rig.ArmR = CreateLimbWithHand("ArmR", dress, new Vector3( 0.27f, 0.28f, 0f), armMesh, Palette.DressLace, Palette.SkinWarm, out rig.HandSlotR);

            Mesh bootMesh = SaveMesh("Boot", ComicMeshLibrary.GetBoot());
            var legL = new GameObject("LegL").transform; legL.SetParent(body, false); legL.localPosition = new Vector3(-0.13f, 0.38f, 0f);
            SpawnSmoothMesh("ShoeL", bootMesh, legL, new Vector3(0f, -0.26f, 0f), Vector3.one * 0.82f, Palette.LeatherBrown);
            var legR = new GameObject("LegR").transform; legR.SetParent(body, false); legR.localPosition = new Vector3( 0.13f, 0.38f, 0f);
            SpawnSmoothMesh("ShoeR", bootMesh, legR, new Vector3(0f, -0.26f, 0f), Vector3.one * 0.82f, Palette.LeatherBrown);
            rig.LegL = legL;
            rig.LegR = legR;

            AttachBadgeSlot(headPivot, rig);
            return rig;
        }

        static ComicHumanoidRig BuildHumanoidRig(string name, Transform parent, Color tunicCol, Color hairCol,
            bool isRaider, bool isShadowSilhouette, bool addHammer = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rig = go.AddComponent<ComicHumanoidRig>();

            var body = new GameObject("BodyPivot").transform;
            body.SetParent(go.transform, false);
            rig.BodyPivot = body;

            Color skin = isShadowSilhouette ? Palette.ShadowCloak : (isRaider ? Palette.RaiderSkin : Palette.SkinWarm);
            Color pants = isShadowSilhouette ? Palette.ShadowCloak : (isRaider ? Palette.RaiderAmber : Palette.NeneshTrousers);
            Color boots = isShadowSilhouette ? Palette.ShadowCloak : Palette.LeatherBrown;

            var torso = SpawnSmoothMesh("Torso3D", SaveMesh("TunicTorso", ComicMeshLibrary.GetTunicTorso()),
                body, new Vector3(0f, 0.92f, 0f), isRaider ? new Vector3(1.16f, 1.04f, 1.12f) : Vector3.one, tunicCol).transform;
            rig.Torso = torso;

            if (!isShadowSilhouette)
            {
                SpawnSmoothMesh("Belt", SaveMesh("Box_Belt", ComicMeshLibrary.GetRoundedBox(0.54f, 0.10f, 0.52f, 0.04f)),
                    torso, new Vector3(0f, -0.15f, 0f), Vector3.one, Palette.LeatherBrown);
            }

            if (isRaider)
            {
                Color pauldronCol = isShadowSilhouette ? Palette.ShadowCloak : Palette.RaiderAmber;
                Mesh puff = SaveMesh("PuffSphere", ComicMeshLibrary.GetPuffSphere());
                SpawnSmoothMesh("PauldronL", puff, torso, new Vector3(-0.34f, 0.28f, 0f), new Vector3(0.32f, 0.24f, 0.34f), pauldronCol);
                SpawnSmoothMesh("PauldronR", puff, torso, new Vector3( 0.34f, 0.28f, 0f), new Vector3(0.32f, 0.24f, 0.34f), pauldronCol);
            }

            var headPivot = new GameObject("HeadPivot").transform;
            headPivot.SetParent(torso, false);
            headPivot.localPosition = new Vector3(0f, 0.68f, 0f);
            rig.HeadPivot = headPivot;

            SpawnSmoothMesh("Head3D", SaveMesh("Head", ComicMeshLibrary.GetHead()), headPivot, Vector3.zero, Vector3.one, skin);

            if (isRaider)
            {
                Color helmCol = isShadowSilhouette ? Palette.ShadowCloak : Palette.RaiderSteel;
                SpawnSmoothMesh("KettleHelmet", SaveMesh("KettleHelmet", ComicMeshLibrary.GetKettleHelmet()),
                    headPivot, new Vector3(0f, 0.12f, 0f), Vector3.one * 1.04f, helmCol);
                if (isShadowSilhouette)
                {
                    Mesh eyePuff = SaveMesh("PuffSphere", ComicMeshLibrary.GetPuffSphere());
                    SpawnSmoothMesh("GlowEyeL", eyePuff, headPivot, new Vector3(-0.12f, 0.02f, 0.33f), new Vector3(0.13f, 0.09f, 0.06f), Palette.ShadowEyeGlow);
                    SpawnSmoothMesh("GlowEyeR", eyePuff, headPivot, new Vector3( 0.12f, 0.02f, 0.33f), new Vector3(0.13f, 0.09f, 0.06f), Palette.ShadowEyeGlow);
                }
                else
                {
                    rig.FacePrimary = LoadCutoutMat("Face_RaiderGrin", "Assets/Art/Faces/Face_RaiderGrin.png", false);
                    rig.FaceRenderer = AttachFaceQuad(headPivot, rig.FacePrimary, new Vector3(0f, -0.04f, 0.365f), 0.52f);
                }
            }
            else
            {
                Mesh puff = SaveMesh("PuffSphere", ComicMeshLibrary.GetPuffSphere());
                SpawnSmoothMesh("HairCap", puff, headPivot, new Vector3(0f, 0.18f, -0.03f), new Vector3(0.76f, 0.52f, 0.76f), hairCol);
                SpawnSmoothMesh("HairTuft", puff, headPivot, new Vector3(0.06f, 0.36f, 0.14f), new Vector3(0.36f, 0.24f, 0.36f), hairCol);

                rig.FacePrimary = LoadCutoutMat("Face_Happy", "Assets/Art/Faces/Face_Happy.png", false);
                rig.FaceAlt = LoadCutoutMat("Face_WorkFocus", "Assets/Art/Faces/Face_WorkFocus.png", false);
                rig.FaceShock = LoadCutoutMat("Face_Shocked", "Assets/Art/Faces/Face_Shocked.png", false);
                rig.FaceAngry = LoadCutoutMat("Face_AngryHero", "Assets/Art/Faces/Face_AngryHero.png", false);
                rig.FaceRenderer = AttachFaceQuad(headPivot, rig.FacePrimary, new Vector3(0f, -0.02f, 0.365f), 0.54f);
            }

            Mesh armMesh = SaveMesh("Limb_Arm", ComicMeshLibrary.GetLimb(0.095f, 0.080f, 0.46f));
            rig.ArmL = CreateLimbWithHand("ArmL", torso, new Vector3(-0.30f, 0.28f, 0f), armMesh, tunicCol, boots, out rig.HandSlotL);
            rig.ArmR = CreateLimbWithHand("ArmR", torso, new Vector3( 0.30f, 0.28f, 0f), armMesh, tunicCol, boots, out rig.HandSlotR);

            if (addHammer)
            {
                Mesh handleM = SaveMesh("StickMesh", ComicMeshLibrary.GetLimb(0.05f, 0.045f, 0.65f));
                var club = SpawnSmoothMesh("WeaponProp", handleM, rig.HandSlotR, new Vector3(0f, 0.02f, 0.05f),
                    Vector3.one, isRaider ? Palette.RaiderSteel : Palette.WoodProp, Quaternion.Euler(-105f, 0f, 0f));
                SpawnSmoothMesh("ClubHead", SaveMesh("Box_ClubHead", ComicMeshLibrary.GetRoundedBox(0.22f, 0.18f, 0.32f, 0.05f)),
                    club.transform, new Vector3(0f, -0.58f, 0f), Vector3.one, Palette.RaiderSteel);
            }

            Mesh legMesh = SaveMesh("Limb_Leg", ComicMeshLibrary.GetLimb(0.11f, 0.09f, 0.44f));
            Mesh bootMesh = SaveMesh("Boot", ComicMeshLibrary.GetBoot());
            rig.LegL = CreateLegWithBoot("LegL", body, new Vector3(-0.15f, 0.56f, 0f), legMesh, bootMesh, pants, boots);
            rig.LegR = CreateLegWithBoot("LegR", body, new Vector3( 0.15f, 0.56f, 0f), legMesh, bootMesh, pants, boots);

            AttachBadgeSlot(headPivot, rig);
            return rig;
        }

        static ComicQuadrupedRig BuildQuadrupedRig(string name, Transform parent, bool isGoat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rig = go.AddComponent<ComicQuadrupedRig>();

            var body = new GameObject("BodyPivot").transform;
            body.SetParent(go.transform, false);
            rig.BodyPivot = body;

            Color coat = isGoat ? Palette.SicseCream : Palette.DeerFur;
            Mesh puff = SaveMesh("PuffSphere", ComicMeshLibrary.GetPuffSphere());

            // Smooth Plump Body
            var torso = SpawnSmoothMesh("QuadBody", puff, body, new Vector3(0f, 0.62f, 0f),
                isGoat ? new Vector3(0.62f, 0.56f, 0.92f) : new Vector3(0.58f, 0.58f, 1.05f), coat).transform;

            if (isGoat)
            {
                // Sicse's signature Crimson Bandana!
                SpawnSmoothMesh("SicseBandana", SaveMesh("Box_GoatScarf", ComicMeshLibrary.GetRoundedBox(0.42f, 0.18f, 0.42f, 0.06f)),
                    torso, new Vector3(0f, 0.18f, 0.38f), Vector3.one, Palette.CrimsonScarf, Quaternion.Euler(22f, 0f, 0f));
            }

            var neckHead = new GameObject("NeckHeadPivot").transform;
            neckHead.SetParent(body, false);
            neckHead.localPosition = new Vector3(0f, 0.88f, 0.36f);
            rig.NeckHeadPivot = neckHead;

            SpawnSmoothMesh("QuadHead", SaveMesh("Head", ComicMeshLibrary.GetHead()), neckHead,
                new Vector3(0f, 0.12f, 0.10f), Vector3.one * (isGoat ? 0.78f : 0.70f), coat);

            if (isGoat)
            {
                // Fluffy tuft + Curved Horns + Floppy Ears + 2D Pie-Eyes!
                SpawnSmoothMesh("WoolTuft", puff, neckHead, new Vector3(0f, 0.38f, 0.12f), new Vector3(0.32f, 0.24f, 0.32f), Palette.SicseCream);
                Mesh hornM = SaveMesh("CurvedHorn", ComicMeshLibrary.GetCurvedHorn());
                SpawnSmoothMesh("HornL", hornM, neckHead, new Vector3(-0.12f, 0.34f, 0.06f), Vector3.one * 0.95f, Palette.SicseHorn, Quaternion.Euler(0f, -16f, 14f));
                SpawnSmoothMesh("HornR", hornM, neckHead, new Vector3( 0.12f, 0.34f, 0.06f), Vector3.one * 0.95f, Palette.SicseHorn, Quaternion.Euler(0f,  16f, -14f));

                rig.FaceHappy = LoadCutoutMat("Face_GoatHappy", "Assets/Art/Faces/Face_GoatHappy.png", false);
                rig.FacePanic = LoadCutoutMat("Face_GoatPanic", "Assets/Art/Faces/Face_GoatPanic.png", false);
                rig.FaceRenderer = AttachFaceQuad(neckHead, rig.FaceHappy, new Vector3(0f, 0.10f, 0.39f), 0.42f);
            }
            else
            {
                Mesh antlerM = SaveMesh("CurvedHorn", ComicMeshLibrary.GetCurvedHorn());
                SpawnSmoothMesh("AntlerL", antlerM, neckHead, new Vector3(-0.10f, 0.32f, 0.05f), Vector3.one * 0.85f, Palette.WoodProp, Quaternion.Euler(0f, -35f, 22f));
                SpawnSmoothMesh("AntlerR", antlerM, neckHead, new Vector3( 0.10f, 0.32f, 0.05f), Vector3.one * 0.85f, Palette.WoodProp, Quaternion.Euler(0f,  35f, -22f));
            }

            var earL = new GameObject("EarL").transform; earL.SetParent(neckHead, false); earL.localPosition = new Vector3(-0.24f, 0.18f, 0.08f);
            SpawnSmoothMesh("EarMeshL", puff, earL, new Vector3(-0.12f, 0f, 0f), new Vector3(0.28f, 0.10f, 0.14f), coat);
            var earR = new GameObject("EarR").transform; earR.SetParent(neckHead, false); earR.localPosition = new Vector3( 0.24f, 0.18f, 0.08f);
            SpawnSmoothMesh("EarMeshR", puff, earR, new Vector3( 0.12f, 0f, 0f), new Vector3(0.28f, 0.10f, 0.14f), coat);
            rig.EarL = earL;
            rig.EarR = earR;

            var tail = new GameObject("Tail").transform; tail.SetParent(body, false); tail.localPosition = new Vector3(0f, 0.72f, -0.44f);
            SpawnSmoothMesh("TailPuff", puff, tail, new Vector3(0f, 0.08f, -0.06f), new Vector3(0.18f, 0.22f, 0.18f), Palette.SicseCream);
            rig.Tail = tail;

            Mesh legM = SaveMesh("Limb_QuadLeg", ComicMeshLibrary.GetLimb(0.075f, 0.055f, 0.48f));
            rig.LegFL = CreateQuadLeg("LegFL", body, new Vector3(-0.16f, 0.50f,  0.26f), legM, coat);
            rig.LegFR = CreateQuadLeg("LegFR", body, new Vector3( 0.16f, 0.50f,  0.26f), legM, coat);
            rig.LegBL = CreateQuadLeg("LegBL", body, new Vector3(-0.16f, 0.50f, -0.26f), legM, coat);
            rig.LegBR = CreateQuadLeg("LegBR", body, new Vector3( 0.16f, 0.50f, -0.26f), legM, coat);

            // Badge Slot
            var badgeGo = GameObject.CreatePrimitive(PrimitiveType.Quad);
            badgeGo.name = "BadgeQuad";
            Object.DestroyImmediate(badgeGo.GetComponent<Collider>());
            badgeGo.transform.SetParent(neckHead, false);
            badgeGo.transform.localPosition = new Vector3(0f, 0.72f, 0.10f);
            badgeGo.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            rig.BadgeQuad = badgeGo.transform;
            rig.BadgeRenderer = badgeGo.GetComponent<Renderer>();
            badgeGo.SetActive(false);

            return rig;
        }

        // =====================================================================
        // ARCHITECTURE & PROP HELPERS
        // =====================================================================
        static void Build3DCottage(string name, Transform parent, Vector3 pos, float scale, float yaw)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            root.localPosition = pos;
            root.localRotation = Quaternion.Euler(0f, yaw, 0f);
            root.localScale = Vector3.one * scale;

            SpawnSmoothMesh("Walls", SaveMesh("Box_CottageWalls", ComicMeshLibrary.GetRoundedBox(3.4f, 2.5f, 3.0f, 0.10f)),
                root, new Vector3(0f, 1.25f, 0f), Vector3.one, Palette.PlasterWall);
            SpawnSmoothMesh("Door", SaveMesh("Box_CottageDoor", ComicMeshLibrary.GetRoundedBox(0.85f, 1.55f, 0.16f, 0.04f)),
                root, new Vector3(0f, 0.78f, -1.48f), Vector3.one, Palette.TimberBeam);
            SpawnSmoothMesh("Roof", SaveMesh("Gable_CottageRoof", ComicMeshLibrary.GetGableRoof(4.0f, 1.85f, 3.5f)),
                root, new Vector3(0f, 3.30f, 0f), Vector3.one, Palette.ThatchGold);
        }

        static void Build3DTower(string name, Transform parent, Vector3 pos, float scale, out Transform intactRoof, out Transform brokenRoof)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            root.localPosition = pos;
            root.localScale = Vector3.one * scale;

            SpawnSmoothMesh("StoneBase", SaveMesh("Box_TowerBase", ComicMeshLibrary.GetRoundedBox(2.9f, 4.2f, 2.9f, 0.12f)),
                root, new Vector3(0f, 2.1f, 0f), Vector3.one, Palette.StoneTower);
            SpawnSmoothMesh("TimberUpper", SaveMesh("Box_TowerUpper", ComicMeshLibrary.GetRoundedBox(3.2f, 1.6f, 3.2f, 0.10f)),
                root, new Vector3(0f, 4.9f, 0f), Vector3.one, Palette.PlasterWall);

            Mesh towerRoofM = SaveMesh("Gable_TowerRoof", ComicMeshLibrary.GetGableRoof(3.7f, 2.1f, 3.7f));
            intactRoof = SpawnSmoothMesh("RoofIntact", towerRoofM, root, new Vector3(0f, 6.65f, 0f), Vector3.one, Palette.RoofTerracotta).transform;

            var brokenRoot = new GameObject("RoofBroken").transform;
            brokenRoot.SetParent(root, false);
            brokenRoot.localPosition = new Vector3(0f, 5.95f, 0f);
            SpawnSmoothMesh("BrokenRoofHalf", towerRoofM, brokenRoot, new Vector3(-0.35f, 0.1f, 0f),
                new Vector3(0.82f, 0.58f, 0.85f), Palette.RoofTerracotta, Quaternion.Euler(14f, 8f, 26f));
            SpawnSmoothMesh("BrokenBeam", SaveMesh("Box_Debris", ComicMeshLibrary.GetRoundedBox(0.55f, 0.35f, 0.45f, 0.08f)),
                brokenRoot, new Vector3(0.55f, 0.25f, -0.35f), new Vector3(2.4f, 0.6f, 0.6f), Palette.TimberBeam, Quaternion.Euler(0f, 20f, -35f));
            brokenRoot.gameObject.SetActive(false);
            brokenRoof = brokenRoot;
        }

        static void Build3DStylizedTree(string name, Transform parent, Vector3 pos, float scale)
        {
            var root = new GameObject(name).transform;
            root.SetParent(parent, false);
            root.localPosition = pos;
            root.localScale = Vector3.one * scale;

            SpawnSmoothMesh("Trunk", SaveMesh("Limb_TreeTrunk", ComicMeshLibrary.GetLimb(0.24f, 0.34f, 2.4f)),
                root, new Vector3(0f, 2.35f, 0f), Vector3.one, Palette.TimberBeam);
            Mesh puff = SaveMesh("PuffSphere", ComicMeshLibrary.GetPuffSphere());
            SpawnSmoothMesh("CanopyMain", puff, root, new Vector3(0f, 3.1f, 0f), new Vector3(2.4f, 1.9f, 2.4f), Palette.GrassGround);
            SpawnSmoothMesh("CanopyLeft", puff, root, new Vector3(-0.9f, 2.6f, 0.2f), new Vector3(1.6f, 1.4f, 1.6f), Palette.GrassDark);
            SpawnSmoothMesh("CanopyRight", puff, root, new Vector3( 0.9f, 2.7f, -0.1f), new Vector3(1.7f, 1.5f, 1.7f), Palette.GrassGround);
        }

        static void BuildBanquetTable(Transform parent, Vector3 pos)
        {
            var t = new GameObject("BanquetTable3D").transform;
            t.SetParent(parent, false);
            t.localPosition = pos;

            SpawnSmoothMesh("TableTop", SaveMesh("Box_TableTop", ComicMeshLibrary.GetRoundedBox(2.2f, 0.16f, 1.15f, 0.05f)),
                t, new Vector3(0f, 0.82f, 0f), Vector3.one, Palette.WoodProp);
            Mesh leg = SaveMesh("Limb_TableLeg", ComicMeshLibrary.GetLimb(0.08f, 0.08f, 0.80f));
            SpawnSmoothMesh("Leg1", leg, t, new Vector3(-0.88f, 0.80f, -0.40f), Vector3.one, Palette.TimberBeam);
            SpawnSmoothMesh("Leg2", leg, t, new Vector3( 0.88f, 0.80f, -0.40f), Vector3.one, Palette.TimberBeam);
            SpawnSmoothMesh("Leg3", leg, t, new Vector3(-0.88f, 0.80f,  0.40f), Vector3.one, Palette.TimberBeam);
            SpawnSmoothMesh("Leg4", leg, t, new Vector3( 0.88f, 0.80f,  0.40f), Vector3.one, Palette.TimberBeam);

            Mesh bowl = SaveMesh("BarrelLid", ComicMeshLibrary.GetBarrelLid());
            SpawnSmoothMesh("BowlA", bowl, t, new Vector3(-0.55f, 0.94f, 0f), new Vector3(0.45f, 1.4f, 0.45f), Palette.BrassGold);
            SpawnSmoothMesh("BowlB", bowl, t, new Vector3( 0.55f, 0.94f, 0f), new Vector3(0.45f, 1.4f, 0.45f), Palette.BrassGold);
        }

        static void BuildWorkbenchAndBarrels(Transform parent, Vector3 pos)
        {
            var w = new GameObject("WorkbenchCluster3D").transform;
            w.SetParent(parent, false);
            w.localPosition = pos;

            SpawnSmoothMesh("AnvilBase", SaveMesh("Box_Anvil", ComicMeshLibrary.GetRoundedBox(0.95f, 0.78f, 0.65f, 0.07f)),
                w, new Vector3(0f, 0.39f, 0f), Vector3.one, Palette.RaiderSteel);
            SpawnBarrel("PlazaBarrel_1", w, new Vector3(1.15f, 0.52f, 0.25f));
            SpawnBarrel("PlazaBarrel_2", w, new Vector3(1.75f, 0.52f, 0.65f));
        }

        static GameObject SpawnBarrel(string name, Transform parent, Vector3 pos)
        {
            return SpawnSmoothMesh(name, SaveMesh("Barrel", ComicMeshLibrary.GetBarrel()), parent, pos, Vector3.one, Palette.WoodProp);
        }

        static Transform CreateLimbWithHand(string name, Transform parent, Vector3 pos, Mesh limbMesh, Color sleeveCol, Color handCol, out Transform handSlot)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = pos;
            SpawnSmoothMesh("Upper", limbMesh, pivot, Vector3.zero, Vector3.one, sleeveCol);
            SpawnSmoothMesh("Hand", SaveMesh("PuffSphere", ComicMeshLibrary.GetPuffSphere()),
                pivot, new Vector3(0f, -0.45f, 0f), Vector3.one * 0.21f, handCol);
            // Unscaled (1,1,1) attachment socket so held weapons & shields keep true 1:1 world scale!
            var slot = new GameObject("HandSlot").transform;
            slot.SetParent(pivot, false);
            slot.localPosition = new Vector3(0f, -0.45f, 0f);
            handSlot = slot;
            return pivot;
        }

        static Transform CreateLegWithBoot(string name, Transform parent, Vector3 pos, Mesh legMesh, Mesh bootMesh, Color pantsCol, Color bootCol)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = pos;
            SpawnSmoothMesh("Thigh", legMesh, pivot, Vector3.zero, Vector3.one, pantsCol);
            SpawnSmoothMesh("Boot", bootMesh, pivot, new Vector3(0f, -0.44f, 0.04f), Vector3.one, bootCol);
            return pivot;
        }

        static Transform CreateQuadLeg(string name, Transform parent, Vector3 pos, Mesh legMesh, Color coatCol)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = pos;
            SpawnSmoothMesh("Leg", legMesh, pivot, Vector3.zero, Vector3.one, coatCol);
            SpawnSmoothMesh("Hoof", SaveMesh("PuffSphere", ComicMeshLibrary.GetPuffSphere()),
                pivot, new Vector3(0f, -0.47f, 0f), new Vector3(0.14f, 0.10f, 0.16f), Palette.SicseHoof);
            return pivot;
        }

        static Renderer AttachFaceQuad(Transform headPivot, Material faceMat, Vector3 localPos, float size)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = "Face2D";
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.transform.SetParent(headPivot, false);
            q.transform.localPosition = localPos;
            // Rotate 180 Y so Quad faces outward along +Z (character forward)!
            q.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            q.transform.localScale = new Vector3(size, size, 1f);
            var r = q.GetComponent<Renderer>();
            r.sharedMaterial = faceMat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            return r;
        }

        static void AttachBadgeSlot(Transform headPivot, ComicHumanoidRig rig)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = "ComicBadgeQuad";
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.transform.SetParent(headPivot, false);
            q.transform.localPosition = new Vector3(0f, 0.72f, 0f);
            q.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            rig.BadgeQuad = q.transform;
            rig.BadgeRenderer = q.GetComponent<Renderer>();
            q.SetActive(false);
        }

        static Transform SpawnCutoutQuad(string name, string texPath, Transform parent, Vector3 localPos, float height, bool flipX = false, bool registerStorm = true)
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = name;
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.transform.SetParent(parent, false);
            q.transform.localPosition = localPos;
            float aspect = tex != null ? (float)tex.width / Mathf.Max(1, tex.height) : 1f;
            q.transform.localScale = new Vector3((flipX ? -1f : 1f) * height * aspect, height, 1f);

            var mat = LoadCutoutMat(name, texPath, registerStorm);
            var r = q.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            return q.transform;
        }

        static Material LoadCutoutMat(string key, string texPath, bool registerStorm)
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            var mat = CreateOrUpdateMat($"{MatFolder}/Mat_Cutout_{key}.mat", _cutoutShader);
            if (tex != null) mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetColor("_StormColor", Palette.ShadowBandTint);
            mat.SetFloat("_StormAmount", 0f);
            if (registerStorm && !_cutoutMats.Contains(mat))
                _cutoutMats.Add(mat);
            return mat;
        }

        static GameObject SpawnSmoothMesh(string name, Mesh mesh, Transform parent, Vector3 localPos, Vector3 localScale, Color color, Quaternion? localRot = null)
        {
            var go = new GameObject(name);
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            if (localRot.HasValue) go.transform.localRotation = localRot.Value;

            var mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = mesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = GetSmoothToonMat(color);
            return go;
        }

        static Material GetSmoothToonMat(Color color)
        {
            string hex = ColorUtility.ToHtmlStringRGB(color);
            var mat = CreateOrUpdateMat($"{MatFolder}/Mat_SmoothToon_{hex}.mat", _toonShader);
            mat.SetColor("_BaseColor", color);
            mat.SetColor("_ShadowTint", Palette.ShadowBandTint);
            mat.SetColor("_OutlineColor", Palette.ShadowInk);
            mat.SetColor("_RimColor", Palette.RimWarmGold);
            mat.SetFloat("_BandSoftness", 0.08f); // Softened 3D cel transition!
            mat.SetFloat("_HalftoneScale", 9.5f);
            mat.SetFloat("_HalftoneStrength", 0.34f);
            mat.SetFloat("_OutlineWidth", 2.4f);
            return mat;
        }

        static Mesh SaveMesh(string assetName, Mesh sourceMesh)
        {
            string path = $"{MeshFolder}/Mesh_{assetName}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing != null)
            {
                existing.Clear();
                existing.vertices = sourceMesh.vertices;
                existing.normals = sourceMesh.normals;
                existing.uv = sourceMesh.uv;
                existing.triangles = sourceMesh.triangles;
                existing.RecalculateBounds();
                EditorUtility.SetDirty(existing);
                return existing;
            }
            var copy = Object.Instantiate(sourceMesh);
            copy.name = $"Mesh_{assetName}";
            AssetDatabase.CreateAsset(copy, path);
            return copy;
        }

        static Material CreateOrUpdateMat(string path, Shader shader)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
            }
            return mat;
        }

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

            // Comic Speed-Lines Burst Overlay (Clean: zero text!)
            var burstGo = new GameObject("ComicBurstOverlay");
            burstGo.transform.SetParent(canvasGo.transform, false);
            var burstImg = burstGo.AddComponent<Image>();
            var burstTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Cutouts/Comic_Burst2D.png");
            if (burstTex != null)
                burstImg.sprite = Sprite.Create(burstTex, new Rect(0, 0, burstTex.width, burstTex.height), new Vector2(0.5f, 0.5f));
            var burstRect = burstGo.GetComponent<RectTransform>();
            burstRect.anchorMin = Vector2.zero; burstRect.anchorMax = Vector2.one;
            burstRect.offsetMin = Vector2.zero; burstRect.offsetMax = Vector2.zero;
            var burstCg = burstGo.AddComponent<CanvasGroup>();
            burstCg.alpha = 0f;
            dir.BurstOverlay = burstCg;
            dir.BurstRect = burstRect;

            // Cinematic Letterbox Bars (Top & Bottom)
            CreateLetterboxBar(canvasGo.transform, "LetterboxTop", true);
            CreateLetterboxBar(canvasGo.transform, "LetterboxBottom", false);

            // Opening Fade Overlay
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

        static void CreateLetterboxBar(Transform parent, string name, bool top)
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
            rt.sizeDelta = new Vector2(0f, 44f);
        }
    }
}
