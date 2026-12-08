using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using NeneshAdventure.Animation;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.Enemies;
using NeneshAdventure.Player;
using NeneshAdventure.UI;
using NeneshAdventure.World;

namespace NeneshAdventure.Editor
{
    /// <summary>
    /// Builds modular prefabs under Assets/Prefabs/ and constructs the redesigned Level 1 scene:
    /// Assets/Scenes/L1_Bosque.unity (Multi-elevation Double-Jump & Dash terrain, Thorny Bramble ravines,
    /// Living drifting-cloud/wind-swaying backdrop, Organic 2-tier Forest Cavern, Grounded Boss Cliff,
    /// Sculpted Medieval HUD + RPG Portrait Dialogue + Interactive Control Rebinding).
    /// Leaves C1_IntroTupu.unity completely untouched.
    /// </summary>
    public static class L1BosqueSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/L1_Bosque.unity";

        struct TerrainSeg
        {
            public float XStart;
            public float XEnd;
            public float TopY;
        }

        static readonly TerrainSeg[] ForestSegments =
        {
            new TerrainSeg { XStart = -8f,   XEnd = 22f,   TopY = 0.0f },
            new TerrainSeg { XStart = 22f,   XEnd = 30f,   TopY = 1.85f },
            new TerrainSeg { XStart = 30f,   XEnd = 41f,   TopY = 4.45f },
            new TerrainSeg { XStart = 48.5f, XEnd = 76f,   TopY = 1.15f },
            new TerrainSeg { XStart = 76f,   XEnd = 90f,   TopY = 2.0f },
            new TerrainSeg { XStart = 112f,  XEnd = 142f,  TopY = 0.0f },
            new TerrainSeg { XStart = 142f,  XEnd = 150f,  TopY = 1.5f },
            new TerrainSeg { XStart = 150f,  XEnd = 162f,  TopY = 0.0f },
            new TerrainSeg { XStart = 162f,  XEnd = 214f,  TopY = 0.0f },
        };

        static readonly float[] DecorExclusionXs =
        {
            3.5f, 5.4f, 9.0f, 12.6f, 22.0f, 30.0f, 34.5f, 38.5f, 41.0f,
            48.5f, 58.5f, 66.0f, 77.6f, 80.5f, 84.5f, 90.0f,
            112.0f, 123.5f, 129.5f, 134.5f, 142.0f, 150.0f, 152.0f, 155.5f,
            160.4f, 162.0f, 191.5f, 196.0f, 197.8f, 204.0f
        };

        [MenuItem("Nenesh/Build L1_Bosque Scene")]
        public static void BuildL1BosqueScene()
        {
            UiStyleFactory.EnsureTmpEssentials();
            Physics2DLayerSetup.ApplyLayersAndMatrix();
            EnsurePrefabDirs();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cat = SpriteCatalogBuilder.BuildCatalog();

            var mgrGo = new GameObject("L1LevelManager");
            var lvlMgr = mgrGo.AddComponent<L1LevelManager>();
            lvlMgr.LevelNumber = 1;
            lvlMgr.CurrentSceneName = "L1_Bosque";
            lvlMgr.CurrentTitleKey = "biome_1_name";
            lvlMgr.NextSceneName = "L2_Pantano";
            lvlMgr.NextSceneTitleKey = "biome_2_name";
            lvlMgr.AmbientMusicTag = "forest";
            lvlMgr.UseSwampAtmosphere = false;
            lvlMgr.DefaultSpawnPosition = new Vector3(3.5f, 1.2f, 0f);
            lvlMgr.MainForestCamBounds = new Vector4(7.5f, 204f, 3.45f, 12.5f);

            var vfxGo = new GameObject("WorldVfxPool", typeof(WorldVfxPool2D));
            vfxGo.GetComponent<WorldVfxPool2D>().SetCaveAtmosphere(false);

            var playerGo = BuildPlayerPrefabAndInstance(cat);

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow2D));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(7.5f, 3.45f, -10f);
            var cam = camGo.GetComponent<Camera>();
            cam.backgroundColor = new Color(0.07f, 0.16f, 0.23f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            Sorting2DHelper.ConfigureOrthographicCamera(cam);
            var camFollow = camGo.GetComponent<CameraFollow2D>();
            camFollow.Target = playerGo.transform;
            camFollow.DefaultOrthoSize = 5.2f;
            camFollow.MinX = 7.5f;
            camFollow.MaxX = 204f;
            camFollow.MinY = 3.45f;
            camFollow.MaxY = 12.5f;

            BuildParallaxBackdrop(cat);
            BuildForestLayout(cat);
            BuildGameplayUi(cat);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[L1BosqueSceneBuilder] Built redesigned multi-elevation L1_Bosque at " + ScenePath);
        }

        static void EnsurePrefabDirs()
        {
            string[] dirs =
            {
                "Assets/Prefabs",
                "Assets/Prefabs/Player",
                "Assets/Prefabs/Enemies",
                "Assets/Prefabs/Environment",
                "Assets/Prefabs/UI"
            };
            foreach (var d in dirs)
            {
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            }
        }

        static GameObject BuildPlayerPrefabAndInstance(SpriteCatalog cat)
        {
            var go = new GameObject("Nenesh_Player");
            go.tag = "Player";
            int playerLayer = LayerMask.NameToLayer("Player");
            if (playerLayer >= 0) go.layer = playerLayer;
            go.transform.position = new Vector3(3.5f, 1.2f, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandPlayer));
            go.transform.localScale = Vector3.one * 1.1f;

            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.NeneshIdle != null && cat.NeneshIdle.Length > 0)
                sr.sprite = cat.NeneshIdle[0];

            var col = go.AddComponent<CapsuleCollider2D>();
            col.offset = new Vector2(0f, 0.9f);
            col.size = new Vector2(0.85f, 1.8f);

            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            var reader = go.AddComponent<NeneshInputReader>();
            reader.ActionsAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
            go.AddComponent<NeneshController2D>();
            go.AddComponent<NeneshCombat2D>();
            go.AddComponent<NeneshInteractor2D>();

            Sorting2DHelper.ApplyHierarchyOrder(go.transform, Sorting2DHelper.BandPlayer);
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Player/Nenesh_Player.prefab");
            Object.DestroyImmediate(go);
            return (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        }

        static void BuildParallaxBackdrop(SpriteCatalog cat)
        {
            if (cat == null) return;
            var bgRoot = new GameObject("ParallaxBackdrop");

            var skyLayer = new GameObject("SkyLayer", typeof(ParallaxLayer2D));
            skyLayer.transform.SetParent(bgRoot.transform, false);
            skyLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.88f;
            for (int x = -20; x <= 240; x += 22)
                SpawnDecor(skyLayer.transform, $"Sky_{x}", cat.BgForestSky, new Vector3(x, 5.2f, 0f), new Vector3(2.3f, 2.7f, 1f), Sorting2DHelper.BandSky);

            // Continuous drifting clouds even when camera is still
            for (int i = 0; i < 18; i++)
            {
                Sprite cldSp = (i % 2 == 0) ? cat.BgCloudDriftA : cat.BgCloudDriftB;
                if (cldSp == null) continue;
                var cldSr = SpawnDecor(skyLayer.transform, $"SkyCloud_{i}", cldSp,
                    new Vector3(-22f + i * 15.0f, 6.2f + (i % 3) * 1.15f, 0f),
                    Vector3.one * (1.25f + (i % 3) * 0.22f), Sorting2DHelper.BandSky, 2);
                if (cldSr != null)
                {
                    var drift = cldSr.gameObject.AddComponent<CloudDrift2D>();
                    drift.Speed = 0.45f + (i % 4) * 0.14f;
                    drift.MinX = -30f;
                    drift.MaxX = 248f;
                }
            }

            var ridgeLayer = new GameObject("RidgeLayer", typeof(ParallaxLayer2D));
            ridgeLayer.transform.SetParent(bgRoot.transform, false);
            ridgeLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.72f;
            for (int x = -18; x <= 230; x += 20)
                SpawnDecor(ridgeLayer.transform, $"Ridge_{x}", cat.BgMountainRidgeFar, new Vector3(x, 3.8f, 0f), new Vector3(2.1f, 2.2f, 1f), Sorting2DHelper.BandFarBg, -3);
            SpawnDecor(ridgeLayer.transform, "TupuCastleDist", cat.BgCastleSilhouette, new Vector3(-2f, 3.4f, 0f), new Vector3(1.65f, 1.65f, 1f), Sorting2DHelper.BandFarBg, -1);

            var farLayer = new GameObject("FarTreesLayer", typeof(ParallaxLayer2D));
            farLayer.transform.SetParent(bgRoot.transform, false);
            farLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.52f;
            for (int x = -18; x <= 230; x += 19)
                SpawnDecor(farLayer.transform, $"FarTrees_{x}", cat.BgForestTreesFar, new Vector3(x, 3.3f, 0f), new Vector3(2.0f, 2.1f, 1f), Sorting2DHelper.BandFarBg, 1);

            var midLayer = new GameObject("MidTreesLayer", typeof(ParallaxLayer2D));
            midLayer.transform.SetParent(bgRoot.transform, false);
            midLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.28f;
            for (int x = -16; x <= 228; x += 17)
            {
                var treeSr = SpawnDecor(midLayer.transform, $"MidTrees_{x}", cat.BgForestTreesMid, new Vector3(x, 2.8f, 0f), new Vector3(1.85f, 2.0f, 1f), Sorting2DHelper.BandMidBg);
                if (treeSr != null)
                {
                    var sw = treeSr.gameObject.AddComponent<WindSway2D>();
                    sw.AngleAmplitude = 0.9f;
                    sw.Frequency = 1.0f;
                    sw.PhaseOffset = x * 0.25f;
                }
                if (x % 34 == 0)
                {
                    var shSr = SpawnDecor(midLayer.transform, $"Shafts_{x}", cat.BgCanopyLightShafts, new Vector3(x + 4f, 4.4f, 0f), new Vector3(2.2f, 2.2f, 1f), Sorting2DHelper.BandMidBg, 4);
                    if (shSr != null)
                    {
                        var shm = shSr.gameObject.AddComponent<SunbeamShimmer2D>();
                        shm.PhaseOffset = x * 0.18f;
                    }
                }
            }

            var fgLayer = new GameObject("ForegroundSilhouettes", typeof(ParallaxLayer2D));
            fgLayer.transform.SetParent(bgRoot.transform, false);
            fgLayer.GetComponent<ParallaxLayer2D>().FactorX = -0.14f;
            for (int x = -12; x <= 220; x += 18)
            {
                var fgSr = SpawnDecor(fgLayer.transform, $"FgBush_{x}", cat.FgSilhouetteBush, new Vector3(x, -1.22f, 0f), new Vector3(1.55f, 1.15f, 1f), Sorting2DHelper.BandForeground);
                if (fgSr != null)
                {
                    var sw = fgSr.gameObject.AddComponent<WindSway2D>();
                    sw.AngleAmplitude = 1.8f;
                    sw.Frequency = 1.35f;
                    sw.PhaseOffset = x * 0.35f;
                }
            }
        }

        static void BuildForestLayout(SpriteCatalog cat)
        {
            var worldRoot = new GameObject("ForestWorld");

            // Stepped Multi-Elevation Ground Segments
            for (int i = 0; i < ForestSegments.Length; i++)
            {
                var seg = ForestSegments[i];
                CreateTerrainSegment(worldRoot.transform, $"ForestSeg_{i}", seg.XStart, seg.XEnd, seg.TopY, 8.0f, cat?.TileForestGround, cat?.TileSubSoilDeep);
            }
            CreateSolidWall(worldRoot.transform, "LeftBoundary", -6f, 6f, 2f, 16f);
            CreateSolidWall(worldRoot.transform, "RightBoundary", 212f, 6f, 2f, 16f);

            // Ravine 1 (X=41..48.5): Thorny Bramble Pit requiring Jump + Dash / Double Jump
            CreateTerrainSegment(worldRoot.transform, "Ravine1_Bed", 40.5f, 49.0f, -0.75f, 5.0f, cat?.TileForestGround, cat?.TileSubSoilDeep);
            CreateBrambleRavine(worldRoot.transform, "Ravine1_Brambles", 41.2f, 48.3f, -0.80f, new Vector3(38.8f, 5.25f, 0f), cat);

            // Ravine 2 (X=90..112): Wide Canopy Dash Gorge
            CreateTerrainSegment(worldRoot.transform, "Ravine2_Bed", 89.5f, 112.5f, -0.75f, 5.0f, cat?.TileForestGround, cat?.TileSubSoilDeep);
            CreateBrambleRavine(worldRoot.transform, "Ravine2_Brambles", 90.2f, 111.8f, -0.80f, new Vector3(88.0f, 2.95f, 0f), cat);

            PopulateForestDecor(worldRoot.transform, cat);

            var raiderPrefab = CreateRaiderPrefab(cat);
            var archerPrefab = CreateArcherPrefab(cat);
            var boarPrefab = CreateWildBoarPrefab(cat);
            var wolfPrefab = CreateWildWolfPrefab(cat);
            var cpPrefab = CreateCheckpointPrefab(cat);

            // ZONE 1 (X=0..41) — Outpost, Blacksmith Mentor & Stepped Double-Jump Cliffs
            CreateLanternPost(worldRoot.transform, "Lantern_Start", new Vector3(5.4f, 0f, 0f), cat);
            SpawnNpc(worldRoot.transform, "CampNpc_Blacksmith", NpcKind.Blacksmith, new Vector3(9.0f, 0f, 0f));
            CreateResourceNode(worldRoot.transform, "Wood_T1", new Vector3(12.6f, 0f, 0f), cat?.PropWoodLog, ResourceType.Wood, 3, true);
            CreateOneWayPlatform(worldRoot.transform, "Plat_T1_A", 15.5f, 2.4f, 4.8f, cat?.TileForestPlatform);
            Pickup2D.Spawn(new Vector3(15.5f, 3.1f, 0f), ResourceType.Gold, 10);
            SpawnFauna(worldRoot.transform, "Deer_1", FaunaKind.Deer, new Vector3(17.2f, 0f, 0f), 3.2f);

            SpawnFauna(worldRoot.transform, "Rabbit_1", FaunaKind.Rabbit, new Vector3(25.5f, 1.85f, 0f), 2.5f);
            Pickup2D.Spawn(new Vector3(26.0f, 2.65f, 0f), ResourceType.Gold, 10);

            Pickup2D.Spawn(new Vector3(32.0f, 5.2f, 0f), ResourceType.Gold, 15);
            CreateResourceNode(worldRoot.transform, "Coal_T1", new Vector3(34.5f, 4.45f, 0f), cat?.PropOreCoal, ResourceType.Coal, 2, false);
            CreateLanternPost(worldRoot.transform, "Lantern_Cliff", new Vector3(38.5f, 4.45f, 0f), cat);

            SpawnFauna(worldRoot.transform, "Bird_1", FaunaKind.Bird, new Vector3(16f, 6.2f, 0f), 5.5f);
            SpawnFauna(worldRoot.transform, "Bird_2", FaunaKind.Bird, new Vector3(62f, 7.6f, 0f), 6.0f);

            // ZONE 2 (X=48.5..90) — Raiders, Grounded Archer Watchtower & Mid Sanctuary
            InstantiateAt(raiderPrefab, worldRoot.transform, "Raider_1", new Vector3(53.0f, 1.15f, 0f));
            SpawnDecor(worldRoot.transform, "CliffSup_WatchL", cat?.PropCliffSupport, new Vector3(58.5f, 1.15f, 0f), new Vector3(1.1f, 0.72f, 1f), Sorting2DHelper.BandProps, -2);
            CreateOneWayPlatform(worldRoot.transform, "Plat_T2_A", 58.5f, 3.75f, 5.2f, cat?.TileForestPlatform);
            InstantiateAt(archerPrefab, worldRoot.transform, "Archer_1", new Vector3(58.5f, 4.15f, 0f));

            InstantiateAt(raiderPrefab, worldRoot.transform, "Raider_2", new Vector3(65.0f, 1.15f, 0f));
            SpawnDecor(worldRoot.transform, "CliffSup_WatchR", cat?.PropCliffSupport, new Vector3(66.0f, 1.15f, 0f), new Vector3(1.05f, 1.10f, 1f), Sorting2DHelper.BandProps, -3);
            CreateOneWayPlatform(worldRoot.transform, "Plat_T2_B", 66.0f, 5.35f, 4.8f, cat?.TileForestPlatform);
            Pickup2D.Spawn(new Vector3(66.0f, 6.1f, 0f), ResourceType.Gold, 15);
            InstantiateAt(boarPrefab, worldRoot.transform, "WildBoar_1", new Vector3(71.5f, 1.15f, 0f));

            CreateLanternPost(worldRoot.transform, "Lantern_Mid", new Vector3(77.6f, 2.0f, 0f), cat);
            var cp1 = InstantiateAt(cpPrefab, worldRoot.transform, "Checkpoint_1", new Vector3(80.5f, 2.0f, 0f));
            cp1.GetComponent<Checkpoint2D>().CheckpointId = "L1_CP1";
            SpawnNpc(worldRoot.transform, "CampNpc_Chef", NpcKind.Chef, new Vector3(84.5f, 2.0f, 0f));
            SpawnFauna(worldRoot.transform, "Rabbit_2", FaunaKind.Rabbit, new Vector3(87.5f, 2.0f, 0f), 2.2f);

            // ZONE 3 (X=90..142) — Canopy Dash Gorge + Natural Hillside Cave Mouth
            CreateOneWayPlatform(worldRoot.transform, "Plat_Gorge_1", 95.5f, 2.8f, 4.6f, cat?.TileForestPlatform);
            CreateOneWayPlatform(worldRoot.transform, "Plat_Gorge_2", 102.0f, 4.7f, 4.6f, cat?.TileForestPlatform);
            CreateOneWayPlatform(worldRoot.transform, "Plat_Gorge_3", 108.0f, 3.3f, 4.6f, cat?.TileForestPlatform);
            CreateOneWayPlatform(worldRoot.transform, "Plat_Gorge_Secret", 102.0f, 7.25f, 4.2f, cat?.TileForestPlatform);
            Pickup2D.Spawn(new Vector3(101.2f, 8.0f, 0f), ResourceType.Gold, 25);
            Pickup2D.Spawn(new Vector3(102.8f, 8.0f, 0f), ResourceType.Potion, 1);

            InstantiateAt(wolfPrefab, worldRoot.transform, "WildWolf_1", new Vector3(116.5f, 0f, 0f));
            SpawnDecor(worldRoot.transform, "CaveHillsideMound", cat?.PropCliffSupport, new Vector3(123.5f, 0f, 0f), new Vector3(2.2f, 0.92f, 1f), Sorting2DHelper.BandProps, -2);
            CreateCavePortal(worldRoot.transform, "CaveEntrancePortal", new Vector3(123.5f, 0f, 0f),
                new Vector3(242.5f, 1.2f, 0f), true, new Vector4(243f, 288f, 3.65f, 7.6f), cat?.PropCaveArch);

            CreateResourceNode(worldRoot.transform, "Wood_T3", new Vector3(129.5f, 0f, 0f), cat?.PropWoodLog, ResourceType.Wood, 3, true);
            SpawnDecor(worldRoot.transform, "CliffSup_CavePerch", cat?.PropCliffSupport, new Vector3(134.5f, 0f, 0f), new Vector3(1.1f, 0.72f, 1f), Sorting2DHelper.BandProps, -2);
            CreateOneWayPlatform(worldRoot.transform, "Plat_T3_C", 134.5f, 2.8f, 4.6f, cat?.TileForestPlatform);
            InstantiateAt(archerPrefab, worldRoot.transform, "Archer_2", new Vector3(134.5f, 3.2f, 0f));
            InstantiateAt(boarPrefab, worldRoot.transform, "WildBoar_2", new Vector3(138.0f, 0f, 0f));

            BuildForestCavePocket(worldRoot.transform, cat);

            // ZONE 4 (X=142..162) — Pre-Boss Cliff Step & Sanctuary Camp
            InstantiateAt(wolfPrefab, worldRoot.transform, "WildWolf_2", new Vector3(145.6f, 1.5f, 0f));
            SpawnFauna(worldRoot.transform, "Deer_2", FaunaKind.Deer, new Vector3(148.2f, 1.5f, 0f), 2.5f);

            CreateLanternPost(worldRoot.transform, "Lantern_PreBoss", new Vector3(152.0f, 0f, 0f), cat);
            var cp2 = InstantiateAt(cpPrefab, worldRoot.transform, "Checkpoint_2", new Vector3(155.5f, 0f, 0f));
            cp2.GetComponent<Checkpoint2D>().CheckpointId = "L1_CP2_PreBoss";
            Pickup2D.Spawn(new Vector3(158.0f, 0.9f, 0f), ResourceType.RawMeat, 1);
            Pickup2D.Spawn(new Vector3(159.3f, 0.9f, 0f), ResourceType.Potion, 1);
            SpawnDecor(worldRoot.transform, "ArenaTotem_L", cat?.PropArenaTotem, new Vector3(160.4f, 0f, 0f), Vector3.one * 1.35f, Sorting2DHelper.BandProps);

            // ZONE 5 (X=162..214) — Great Wolf Boss Arena with Solid Rock Cliff Perch & Tall Gates
            CreateOneWayPlatform(worldRoot.transform, "BossArena_PlatL", 169.5f, 2.75f, 4.6f, cat?.TileForestPlatform);
            CreateOneWayPlatform(worldRoot.transform, "BossArena_PlatMid", 179.0f, 4.45f, 4.6f, cat?.TileForestPlatform);
            CreateOneWayPlatform(worldRoot.transform, "BossArena_PlatR", 186.0f, 2.75f, 4.4f, cat?.TileForestPlatform);

            SpawnDecor(worldRoot.transform, "BossCliffRockColumn", cat?.PropCliffSupport, new Vector3(191.5f, 0f, 0f), new Vector3(1.85f, 1.16f, 1f), Sorting2DHelper.BandProps, -1);
            CreateOneWayPlatform(worldRoot.transform, "BossCliffLedge", 191.5f, 4.9f, 5.2f, cat?.TileForestPlatform);

            var bossPrefab = CreateGreatWolfPrefab(cat);
            var bossGo = InstantiateAt(bossPrefab, worldRoot.transform, "GreatWolf_Boss", new Vector3(191.5f, 5.2f, 0f));
            var boss = bossGo.GetComponent<GreatWolfBoss2D>();
            boss.ArenaMinX = 164.2f;
            boss.ArenaMaxX = 193.8f;

            var leftGate = CreateBossGate(worldRoot.transform, "BossGate_Left", new Vector3(162f, 0f, 0f), cat?.PropBossGate);
            var rightGate = CreateBossGate(worldRoot.transform, "BossGate_Right", new Vector3(196f, 0f, 0f), cat?.PropBossGate);

            var triggerGo = new GameObject("BossArenaTrigger", typeof(BoxCollider2D), typeof(BossArenaTrigger2D));
            triggerGo.transform.SetParent(worldRoot.transform, false);
            triggerGo.transform.position = new Vector3(165.2f, 2.5f, 0f);
            triggerGo.GetComponent<BoxCollider2D>().size = new Vector2(3f, 7f);
            var trig = triggerGo.GetComponent<BossArenaTrigger2D>();
            trig.Boss = boss;
            trig.LeftGate = leftGate;
            trig.RightGate = rightGate;
            trig.ArenaLandingPos = new Vector3(184.5f, 0f, 0f);
            trig.ArenaCameraCenter = new Vector2(179f, 4.4f);
            trig.ArenaOrthoSize = 6.3f;

            SpawnDecor(worldRoot.transform, "ArenaTotem_R", cat?.PropArenaTotem, new Vector3(197.8f, 0f, 0f), Vector3.one * 1.35f, Sorting2DHelper.BandProps);

            var exitGo = new GameObject("VictoryGate", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(VictoryGate2D));
            exitGo.transform.SetParent(worldRoot.transform, false);
            exitGo.transform.position = new Vector3(204f, 0f, 0f);
            exitGo.transform.localScale = Vector3.one * 1.45f;
            int interLayer = LayerMask.NameToLayer("Interactable");
            if (interLayer >= 0) exitGo.layer = interLayer;
            if (cat != null) exitGo.GetComponent<SpriteRenderer>().sprite = cat.PropExitSign;
            exitGo.GetComponent<BoxCollider2D>().size = new Vector2(2.2f, 2.6f);
            Sorting2DHelper.ApplyHierarchyOrder(exitGo.transform, Sorting2DHelper.BandInteractables);
        }

        static bool TryGetSafeDecorGroundY(float x, out float topY)
        {
            for (int i = 0; i < DecorExclusionXs.Length; i++)
            {
                if (Mathf.Abs(x - DecorExclusionXs[i]) < 2.25f)
                {
                    topY = 0f;
                    return false;
                }
            }
            for (int i = 0; i < ForestSegments.Length; i++)
            {
                var s = ForestSegments[i];
                if (x >= s.XStart + 0.9f && x <= s.XEnd - 0.9f)
                {
                    topY = s.TopY;
                    return true;
                }
            }
            topY = 0f;
            return false;
        }

        static void PopulateForestDecor(Transform parent, SpriteCatalog cat)
        {
            if (cat == null) return;
            var decRoot = new GameObject("ForestEnvironmentProps");
            decRoot.transform.SetParent(parent, false);

            float[] oakXs = { 1.4f, 19.5f, 36.2f, 55.5f, 73.5f, 82.5f, 114.5f, 132.0f, 153.8f, 200.5f };
            for (int i = 0; i < oakXs.Length; i++)
            {
                if (!TryGetSafeDecorGroundY(oakXs[i], out float ty)) continue;
                var sr = SpawnDecor(decRoot.transform, $"HeroOak_{i}", cat.PropHeroTreeOak, new Vector3(oakXs[i], ty, 0f), Vector3.one * (1.28f + (i % 2) * 0.12f), Sorting2DHelper.BandProps, -2);
                if (sr != null)
                {
                    var sw = sr.gameObject.AddComponent<WindSway2D>();
                    sw.AngleAmplitude = 1.2f;
                    sw.PhaseOffset = i * 0.6f;
                }
            }

            float[] pineXs = { 14.8f, 27.5f, 50.8f, 62.5f, 68.8f, 86.2f, 120.2f, 144.0f, 148.0f, 174.0f };
            for (int i = 0; i < pineXs.Length; i++)
            {
                if (!TryGetSafeDecorGroundY(pineXs[i], out float ty)) continue;
                var sr = SpawnDecor(decRoot.transform, $"HeroPine_{i}", cat.PropHeroTreePine, new Vector3(pineXs[i], ty, 0f), Vector3.one * (1.30f + (i % 2) * 0.12f), Sorting2DHelper.BandProps, -3);
                if (sr != null)
                {
                    var sw = sr.gameObject.AddComponent<WindSway2D>();
                    sw.AngleAmplitude = 1.3f;
                    sw.PhaseOffset = i * 0.8f;
                }
            }

            TrySpawnProp(decRoot.transform, "StartFence", cat.PropWoodenFence, 2.2f, Vector3.one * 1.15f, 1);
            TrySpawnProp(decRoot.transform, "StartSign", cat.PropSignpost, 14.5f, Vector3.one * 1.15f, 1);
            TrySpawnProp(decRoot.transform, "RuinedPillar_1", cat.PropRuinedPillar, 51.0f, Vector3.one * 1.22f, -1);
            TrySpawnProp(decRoot.transform, "RuinedPillar_2", cat.PropRuinedPillar, 143.8f, Vector3.one * 1.22f, -1);

            for (int x = 2; x <= 208; x += 7)
            {
                if (TryGetSafeDecorGroundY(x, out float ty))
                {
                    int mod = x % 4;
                    if (mod == 0)
                    {
                        var fSr = SpawnDecor(decRoot.transform, $"Fern_{x}", cat.PropFernCluster, new Vector3(x, ty, 0f), Vector3.one * 1.1f, Sorting2DHelper.BandProps, 2);
                        if (fSr != null) fSr.gameObject.AddComponent<WindSway2D>().AngleAmplitude = 2.2f;
                    }
                    else if (mod == 1)
                    {
                        var bSr = SpawnDecor(decRoot.transform, $"Berry_{x}", cat.PropBushBerry, new Vector3(x, ty, 0f), Vector3.one * 1.08f, Sorting2DHelper.BandProps, 1);
                        if (bSr != null) bSr.gameObject.AddComponent<WindSway2D>().AngleAmplitude = 1.6f;
                    }
                    else if (mod == 2)
                    {
                        SpawnDecor(decRoot.transform, $"Mush_{x}", cat.PropMushrooms, new Vector3(x, ty, 0f), Vector3.one * 0.95f, Sorting2DHelper.BandProps, 3);
                    }
                    else
                    {
                        SpawnDecor(decRoot.transform, $"Rock_{x}", cat.PropMossyRock, new Vector3(x, ty, 0f), Vector3.one * 1.08f, Sorting2DHelper.BandProps, 1);
                    }
                }
            }
        }

        static void TrySpawnProp(Transform parent, string name, Sprite sp, float x, Vector3 scale, int sub)
        {
            if (TryGetSafeDecorGroundY(x, out float ty))
                SpawnDecor(parent, name, sp, new Vector3(x, ty, 0f), scale, Sorting2DHelper.BandProps, sub);
        }

        static void CreateBrambleRavine(Transform parent, string name, float xStart, float xEnd, float topY, Vector3 safeRespawn, SpriteCatalog cat)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);

            if (cat != null && cat.PropThornBramble != null && cat.PropThornBramble.Length > 0)
            {
                for (float bx = xStart + 1.0f; bx < xEnd - 0.3f; bx += 1.9f)
                {
                    var bGo = new GameObject($"Bramble_{bx:F1}", typeof(SpriteRenderer), typeof(AnimatedProp2D));
                    bGo.transform.SetParent(root.transform, false);
                    bGo.transform.position = new Vector3(bx, topY, 0f);
                    bGo.transform.localScale = new Vector3(1.1f, 1.15f, 1f);
                    var anim = bGo.GetComponent<AnimatedProp2D>();
                    anim.Frames = cat.PropThornBramble;
                    anim.Fps = 4.5f;
                    Sorting2DHelper.ApplyOrder(bGo.GetComponent<SpriteRenderer>(), Sorting2DHelper.BandProps, 3);
                }
            }

            var trig = new GameObject($"{name}_HazardTrigger", typeof(BoxCollider2D), typeof(HazardBramble2D));
            trig.transform.SetParent(root.transform, false);
            trig.transform.position = new Vector3((xStart + xEnd) * 0.5f, topY + 0.52f, 0f);
            var col = trig.GetComponent<BoxCollider2D>();
            col.size = new Vector2(Mathf.Max(1.5f, xEnd - xStart - 0.3f), 1.0f);
            col.isTrigger = true;
            var hb = trig.GetComponent<HazardBramble2D>();
            hb.Damage = 15;
            hb.SafeRespawnPoint = safeRespawn;
        }

        static void CreateLanternPost(Transform parent, string name, Vector3 pos, SpriteCatalog cat)
        {
            if (cat == null || cat.PropLanternPost == null || cat.PropLanternPost.Length == 0) return;
            var go = new GameObject(name, typeof(SpriteRenderer), typeof(AnimatedProp2D));
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * 1.25f;
            var anim = go.GetComponent<AnimatedProp2D>();
            anim.Frames = cat.PropLanternPost;
            anim.Fps = 6f;
            Sorting2DHelper.ApplyOrder(go.GetComponent<SpriteRenderer>(), Sorting2DHelper.BandProps, 2);

            if (cat.VfxSoftGlow != null)
            {
                var gGo = new GameObject("Glow", typeof(SpriteRenderer));
                gGo.transform.SetParent(go.transform, false);
                gGo.transform.localPosition = new Vector3(0.28f, 1.55f, 0f);
                var gSr = gGo.GetComponent<SpriteRenderer>();
                gSr.sprite = cat.VfxSoftGlow;
                anim.GlowRenderer = gSr;
                anim.GlowBaseColor = new Color(1f, 0.78f, 0.34f, 0.48f);
                Sorting2DHelper.ApplyOrder(gSr, Sorting2DHelper.BandProps, 1);
            }
        }

        static void BuildForestCavePocket(Transform parent, SpriteCatalog cat)
        {
            var caveRoot = new GameObject("ForestCavePocket");
            caveRoot.transform.SetParent(parent, false);

            // Organic non-brick craggy subterranean rock wall with varied flipX/flipY
            Sprite bgTile = cat != null && cat.TileCaveBgBrick != null ? cat.TileCaveBgBrick : cat?.TileCaveStone;
            for (int x = 234; x <= 296; x += 2)
            {
                for (int y = -1; y <= 11; y += 2)
                {
                    var sr = SpawnDecor(caveRoot.transform, $"CaveBg_{x}_{y}", bgTile, new Vector3(x, y, 0f), Vector3.one, Sorting2DHelper.BandCaveBg);
                    if (sr != null)
                    {
                        sr.flipX = ((x / 2 + y / 2) % 2) == 0;
                        sr.flipY = ((x / 2) % 3) == 0;
                    }
                }
            }

            CreateTerrainSegment(caveRoot.transform, "CaveFloor", 234f, 296f, 0.0f, 3.0f, cat?.TileCaveStone, cat?.TileCaveBgBrick);
            CreateTerrainSegment(caveRoot.transform, "CaveCeiling", 234f, 296f, 11.2f, 2.0f, cat?.TileCaveStone, cat?.TileCaveBgBrick); // bottomY = 9.2f
            CreateSolidWall(caveRoot.transform, "CaveWallL", 236.5f, 5f, 2f, 12f);
            CreateSolidWall(caveRoot.transform, "CaveWallR", 293.5f, 5f, 2f, 12f);

            // Compact Mine Timber Frames (height ~2.88u — never clips 9.2u ceiling!), Hanging Stalactites & Wall Torches
            int[] beamXs = { 246, 258, 275, 287 };
            for (int i = 0; i < beamXs.Length; i++)
            {
                int x = beamXs[i];
                SpawnDecor(caveRoot.transform, $"CaveBeam_{x}", cat?.PropWoodenSupport, new Vector3(x, 0f, 0f), new Vector3(1.18f, 1.15f, 1f), Sorting2DHelper.BandProps, -2);
                if (cat != null && cat.PropWallTorch != null && cat.PropWallTorch.Length > 0)
                {
                    var tGo = new GameObject($"WallTorch_{x}", typeof(SpriteRenderer), typeof(AnimatedProp2D));
                    tGo.transform.SetParent(caveRoot.transform, false);
                    tGo.transform.position = new Vector3(x + 3.0f, 2.4f, 0f);
                    tGo.transform.localScale = Vector3.one * 1.28f;
                    var anim = tGo.GetComponent<AnimatedProp2D>();
                    anim.Frames = cat.PropWallTorch;
                    anim.Fps = 9f;
                    Sorting2DHelper.ApplyOrder(tGo.GetComponent<SpriteRenderer>(), Sorting2DHelper.BandProps, 1);
                    if (cat.VfxSoftGlow != null)
                    {
                        var gGo = new GameObject("Glow", typeof(SpriteRenderer));
                        gGo.transform.SetParent(tGo.transform, false);
                        gGo.transform.localPosition = new Vector3(0f, 0.55f, 0f);
                        var gSr = gGo.GetComponent<SpriteRenderer>();
                        gSr.sprite = cat.VfxSoftGlow;
                        anim.GlowRenderer = gSr;
                        anim.GlowBaseColor = new Color(1f, 0.65f, 0.25f, 0.55f);
                        Sorting2DHelper.ApplyOrder(gSr, Sorting2DHelper.BandProps, 0);
                    }
                }
            }

            // Hanging Stalactites: BottomCenter pivot -> position at ceilingY - (1.75u * scaleY)
            for (int x = 242; x <= 290; x += 6)
            {
                float s = 1.05f + ((x % 3) * 0.16f);
                SpawnDecor(caveRoot.transform, $"Stalactite_{x}", cat?.PropStalactite, new Vector3(x, 9.28f - 1.75f * s, 0f), Vector3.one * s, Sorting2DHelper.BandProps, 0);
            }

            SpawnDecor(caveRoot.transform, "CaveCrystal_1", cat?.PropCrystalCluster, new Vector3(252f, 0f, 0f), Vector3.one * 1.30f, Sorting2DHelper.BandProps, 1);
            SpawnDecor(caveRoot.transform, "CaveCrystal_2", cat?.PropCrystalCluster, new Vector3(289f, 4.2f, 0f), Vector3.one * 1.35f, Sorting2DHelper.BandProps, 1);

            CreateCavePortal(caveRoot.transform, "CaveExitPortal", new Vector3(240.5f, 0f, 0f),
                new Vector3(123.5f, 1.2f, 0f), false, new Vector4(7.5f, 204f, 3.45f, 12.5f), cat?.PropCaveArch);

            var skelPrefab = CreateSkeletonPrefab(cat);
            CreateResourceNode(caveRoot.transform, "CaveCoal_1", new Vector3(248.5f, 0f, 0f), cat?.PropOreCoal, ResourceType.Coal, 3, false);
            InstantiateAt(skelPrefab, caveRoot.transform, "Skeleton_1", new Vector3(255.0f, 0f, 0f));

            // Crystal/Stalagmite hazard pocket crossed by platforms up to the Upper Mineral Ledge!
            for (float sx = 262.0f; sx <= 266.0f; sx += 1.35f)
                SpawnDecor(caveRoot.transform, $"Stalagmite_{sx:F1}", cat?.PropStalagmite, new Vector3(sx, 0f, 0f), Vector3.one * 1.05f, Sorting2DHelper.BandProps, 2);
            var caveHaz = new GameObject("CaveStalagmiteHazard", typeof(BoxCollider2D), typeof(HazardBramble2D));
            caveHaz.transform.SetParent(caveRoot.transform, false);
            caveHaz.transform.position = new Vector3(264.0f, 0.55f, 0f);
            caveHaz.GetComponent<BoxCollider2D>().size = new Vector2(4.8f, 1.1f);
            var chb = caveHaz.GetComponent<HazardBramble2D>();
            chb.Damage = 15;
            chb.SafeRespawnPoint = new Vector3(259.5f, 1.1f, 0f);

            CreateOneWayPlatform(caveRoot.transform, "Plat_Cave_A", 264.0f, 2.25f, 3.8f, cat?.TileCaveStone);
            CreateOneWayPlatform(caveRoot.transform, "Plat_Cave_B", 269.0f, 3.55f, 3.8f, cat?.TileCaveStone);
            CreateOneWayPlatform(caveRoot.transform, "CaveUpperLedge", 281.5f, 4.2f, 17.0f, cat?.TileCaveStone);

            InstantiateAt(skelPrefab, caveRoot.transform, "Skeleton_2", new Vector3(278.5f, 4.55f, 0f));
            CreateResourceNode(caveRoot.transform, "CaveGold_1", new Vector3(285.5f, 4.2f, 0f), cat?.PropOreGold, ResourceType.Gold, 40, false);
            Pickup2D.Spawn(new Vector3(288.5f, 5.1f, 0f), ResourceType.Potion, 1);

            // Lower tunnel mineral reward below Upper Ledge
            CreateResourceNode(caveRoot.transform, "CaveCoal_2", new Vector3(283.0f, 0f, 0f), cat?.PropOreCoal, ResourceType.Coal, 3, false);
        }

        static void SpawnNpc(Transform parent, string name, NpcKind kind, Vector3 pos)
        {
            var go = new GameObject(name, typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(SpriteFrameAnimator2D), typeof(CampNpc2D));
            go.transform.SetParent(parent, false);
            int layer = LayerMask.NameToLayer("Interactable");
            if (layer >= 0) go.layer = layer;
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * 1.15f;
            var col = go.GetComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 0.9f);
            col.size = new Vector2(1.6f, 1.9f);
            col.isTrigger = true;
            go.GetComponent<CampNpc2D>().Kind = kind;
        }

        static GameObject CreateRaiderPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Enemy_Raider");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            go.transform.localScale = Vector3.one * 1.15f;

            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.RaiderIdle != null && cat.RaiderIdle.Length > 0) sr.sprite = cat.RaiderIdle[0];
            var col = go.AddComponent<CapsuleCollider2D>();
            col.offset = new Vector2(0f, 0.9f);
            col.size = new Vector2(0.9f, 1.8f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<RaiderEnemy2D>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Enemy_Raider.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject CreateArcherPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Enemy_Archer");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            go.transform.localScale = Vector3.one * 1.15f;

            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.ArcherIdle != null && cat.ArcherIdle.Length > 0) sr.sprite = cat.ArcherIdle[0];
            var col = go.AddComponent<CapsuleCollider2D>();
            col.offset = new Vector2(0f, 0.9f);
            col.size = new Vector2(0.9f, 1.8f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<ArcherEnemy2D>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Enemy_Archer.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject CreateWildWolfPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Enemy_WildWolf");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            go.transform.localScale = Vector3.one * 1.15f;

            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.WildWolfIdle != null && cat.WildWolfIdle.Length > 0) sr.sprite = cat.WildWolfIdle[0];
            var col = go.AddComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 0.65f);
            col.size = new Vector2(1.5f, 1.25f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<WildWolfEnemy2D>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Enemy_WildWolf.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject CreateWildBoarPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Enemy_WildBoar");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            go.transform.localScale = Vector3.one * 1.18f;

            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.BoarIdle != null && cat.BoarIdle.Length > 0) sr.sprite = cat.BoarIdle[0];
            var col = go.AddComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 0.65f);
            col.size = new Vector2(1.5f, 1.25f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<WildBoarEnemy2D>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Enemy_WildBoar.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject CreateSkeletonPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Enemy_Skeleton");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            go.transform.localScale = Vector3.one * 1.15f;

            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.SkeletonIdle != null && cat.SkeletonIdle.Length > 0) sr.sprite = cat.SkeletonIdle[0];
            var col = go.AddComponent<CapsuleCollider2D>();
            col.offset = new Vector2(0f, 0.9f);
            col.size = new Vector2(0.9f, 1.8f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<SkeletonEnemy2D>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Enemy_Skeleton.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject CreateGreatWolfPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Boss_GreatWolf");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            go.transform.localScale = Vector3.one * 1.55f;

            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.GreatWolfIdle != null && cat.GreatWolfIdle.Length > 0) sr.sprite = cat.GreatWolfIdle[0];
            var col = go.AddComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 1.0f);
            col.size = new Vector2(2.4f, 1.8f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<GreatWolfBoss2D>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Boss_GreatWolf.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject CreateCheckpointPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Campfire_Checkpoint");
            int layer = LayerMask.NameToLayer("Interactable");
            if (layer >= 0) go.layer = layer;
            go.transform.localScale = Vector3.one * 1.3f;

            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.PropCampfire != null && cat.PropCampfire.Length > 0) sr.sprite = cat.PropCampfire[0];
            var col = go.AddComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 0.7f);
            col.size = new Vector2(1.8f, 1.8f);
            col.isTrigger = true;
            go.AddComponent<Checkpoint2D>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Environment/Campfire_Checkpoint.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject InstantiateAt(GameObject prefab, Transform parent, string name, Vector3 pos)
        {
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            inst.name = name;
            inst.transform.position = new Vector3(pos.x, pos.y, inst.transform.position.z);
            return inst;
        }

        static void CreateTerrainSegment(Transform parent, string name, float xStart, float xEnd, float topY, float depthBelow, Sprite tile, Sprite subTile = null)
        {
            CreateGroundStrip(parent, name, xStart, xEnd, topY - depthBelow * 0.5f, depthBelow, tile, subTile);
        }

        static void CreateGroundStrip(Transform parent, string name, float xStart, float xEnd, float centerY, float height, Sprite tile, Sprite subTile = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            int gLayer = LayerMask.NameToLayer("Ground");
            if (gLayer >= 0) go.layer = gLayer;
            float width = xEnd - xStart;
            float cx = (xStart + xEnd) * 0.5f;
            go.transform.position = new Vector3(cx, centerY, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandGround));

            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(width, height);

            if (tile != null)
            {
                var topSrGo = new GameObject("TopTiles", typeof(SpriteRenderer));
                topSrGo.transform.SetParent(go.transform, false);
                topSrGo.transform.localPosition = new Vector3(0f, height * 0.5f - 1.0f, 0f);
                var sr = topSrGo.GetComponent<SpriteRenderer>();
                sr.sprite = tile;
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.size = new Vector2(width, 2.0f);
                Sorting2DHelper.ApplyOrder(sr, Sorting2DHelper.BandGround);

                if (height > 2.05f)
                {
                    var subGo = new GameObject("SubSoil", typeof(SpriteRenderer));
                    subGo.transform.SetParent(go.transform, false);
                    subGo.transform.localPosition = new Vector3(0f, -1.0f, 0f);
                    var subSr = subGo.GetComponent<SpriteRenderer>();
                    subSr.sprite = subTile != null ? subTile : tile;
                    subSr.drawMode = SpriteDrawMode.Tiled;
                    subSr.size = new Vector2(width, height - 2.0f);
                    Sorting2DHelper.ApplyOrder(subSr, Sorting2DHelper.BandGround, -2);
                }
            }
        }

        static void CreateOneWayPlatform(Transform parent, string name, float x, float y, float width, Sprite tile)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            int layer = LayerMask.NameToLayer("OneWayPlatform");
            if (layer >= 0) go.layer = layer;
            go.transform.position = new Vector3(x, y, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandGround, 1));

            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(width, 0.55f);
            col.usedByEffector = true;

            var eff = go.AddComponent<PlatformEffector2D>();
            eff.useOneWay = true;
            eff.surfaceArc = 160f;

            if (tile != null)
            {
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = tile;
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.size = new Vector2(width, 0.65f);
                Sorting2DHelper.ApplyOrder(sr, Sorting2DHelper.BandGround, 1);
            }
        }

        static void CreateSolidWall(Transform parent, string name, float x, float y, float w, float h)
        {
            var go = new GameObject(name, typeof(BoxCollider2D));
            go.transform.SetParent(parent, false);
            int gLayer = LayerMask.NameToLayer("Ground");
            if (gLayer >= 0) go.layer = gLayer;
            go.transform.position = new Vector3(x, y, 0f);
            go.GetComponent<BoxCollider2D>().size = new Vector2(w, h);
        }

        static GameObject CreateBossGate(Transform parent, string name, Vector3 pos, Sprite sp)
        {
            var go = new GameObject(name, typeof(SpriteRenderer), typeof(BoxCollider2D));
            go.transform.SetParent(parent, false);
            int gLayer = LayerMask.NameToLayer("Ground");
            if (gLayer >= 0) go.layer = gLayer;
            go.transform.position = pos;
            go.transform.localScale = new Vector3(1.4f, 1.45f, 1f);
            if (sp != null) go.GetComponent<SpriteRenderer>().sprite = sp;
            // Full 16u vertical barrier collider so player cannot double-jump over closed gates
            var col = go.GetComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 7.5f);
            col.size = new Vector2(1.35f, 16.0f);
            Sorting2DHelper.ApplyHierarchyOrder(go.transform, Sorting2DHelper.BandProps);
            return go;
        }

        static void CreateResourceNode(Transform parent, string name, Vector3 pos, Sprite sp, ResourceType yield, int amount, bool isWood)
        {
            var go = new GameObject(name, typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(ResourceNode2D));
            go.transform.SetParent(parent, false);
            int layer = LayerMask.NameToLayer("Interactable");
            if (layer >= 0) go.layer = layer;
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * 1.25f;
            if (sp != null) go.GetComponent<SpriteRenderer>().sprite = sp;
            var col = go.GetComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 0.5f);
            col.size = new Vector2(1.7f, 1.5f);
            col.isTrigger = true;
            var node = go.GetComponent<ResourceNode2D>();
            node.YieldType = yield;
            node.YieldAmount = amount;
            node.IsWood = isWood;
            Sorting2DHelper.ApplyHierarchyOrder(go.transform, Sorting2DHelper.BandInteractables);
        }

        static void CreateCavePortal(Transform parent, string name, Vector3 pos, Vector3 dest, bool enters, Vector4 bounds, Sprite sp)
        {
            var go = new GameObject(name, typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(CavePortal2D));
            go.transform.SetParent(parent, false);
            int layer = LayerMask.NameToLayer("Interactable");
            if (layer >= 0) go.layer = layer;
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * 1.55f;
            if (sp != null) go.GetComponent<SpriteRenderer>().sprite = sp;
            var col = go.GetComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 1.1f);
            col.size = new Vector2(2.1f, 2.5f);
            col.isTrigger = true;
            var portal = go.GetComponent<CavePortal2D>();
            portal.DestinationPosition = dest;
            portal.EntersCave = enters;
            portal.DestinationCamBounds = bounds;
            Sorting2DHelper.ApplyHierarchyOrder(go.transform, Sorting2DHelper.BandProps + 1);
        }

        static void SpawnFauna(Transform parent, string name, FaunaKind kind, Vector3 pos, float patrolDist)
        {
            var go = new GameObject(name, typeof(SpriteRenderer), typeof(SpriteFrameAnimator2D), typeof(AmbientFauna2D));
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * (kind == FaunaKind.Deer ? 1.15f : (kind == FaunaKind.Rabbit ? 0.92f : 0.95f));
            var f = go.GetComponent<AmbientFauna2D>();
            f.Kind = kind;
            f.PatrolDistance = patrolDist;
            Sorting2DHelper.ApplyHierarchyOrder(go.transform, Sorting2DHelper.BandFauna);
        }

        static SpriteRenderer SpawnDecor(Transform parent, string name, Sprite sp, Vector3 pos, Vector3 scale, int order, int sub = 0)
        {
            if (sp == null) return null;
            var go = new GameObject(name, typeof(SpriteRenderer));
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = scale;
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = sp;
            Sorting2DHelper.ApplyOrder(sr, order, sub);
            return sr;
        }

        public static void BuildGameplayUi(SpriteCatalog cat)
        {
            UiStyleFactory.EnsureEventSystem();
            var canvas = UiStyleFactory.CreateCanvas("GameplayHUD_Canvas", 20);
            var ui = canvas.gameObject.AddComponent<GameplayUIManager>();

            // Top-Left Player Status Card with Octagonal Medallion Portrait, HP + Trail, Dash, Shield Guard
            var topLeft = UiStyleFactory.CreatePanel(canvas.transform, "PlayerHudCard", new Vector2(560f, 184f), new Vector2(-650f, 412f), UiStyleFactory.PanelDark);

            var medalGo = new GameObject("PortraitMedallion", typeof(RectTransform), typeof(Image));
            medalGo.transform.SetParent(topLeft.transform, false);
            var mRt = medalGo.GetComponent<RectTransform>();
            mRt.anchorMin = new Vector2(0.5f, 0.5f);
            mRt.anchorMax = new Vector2(0.5f, 0.5f);
            mRt.anchoredPosition = new Vector2(-206f, 14f);
            mRt.sizeDelta = new Vector2(114f, 114f);
            var mImg = medalGo.GetComponent<Image>();
            if (cat != null && cat.UiHudMedallion != null) mImg.sprite = cat.UiHudMedallion;
            else mImg.color = UiStyleFactory.PanelCard;

            Sprite nenPort = cat != null ? (cat.PortraitNenesh != null ? cat.PortraitNenesh : (cat.NeneshIdle != null && cat.NeneshIdle.Length > 0 ? cat.NeneshIdle[0] : null)) : null;
            if (nenPort != null)
                AddUiIcon(medalGo.transform, "PortraitImg", nenPort, Vector2.zero, new Vector2(84f, 84f));

            if (cat != null && cat.IconHeart != null)
                AddUiIcon(topLeft.transform, "HeartIcon", cat.IconHeart, new Vector2(-120f, 54f), new Vector2(32f, 32f));
            ui.PlayerHpFill = UiStyleFactory.CreateBar(topLeft.transform, "HpBar", new Vector2(68f, 54f), new Vector2(332f, 30f), new Color(0.18f, 0.06f, 0.06f, 1f), new Color(0.84f, 0.22f, 0.22f, 1f), out ui.PlayerHpTrailFill);
            ui.PlayerHpText = UiStyleFactory.CreateText(topLeft.transform, "HpText", "100 / 100", 18, Color.white, new Vector2(68f, 54f), new Vector2(200f, 26f), TextAlignmentOptions.Center, true);

            if (cat != null && cat.IconDash != null)
                AddUiIcon(topLeft.transform, "DashIcon", cat.IconDash, new Vector2(-120f, 16f), new Vector2(26f, 26f));
            ui.DashFill = UiStyleFactory.CreateBar(topLeft.transform, "DashBar", new Vector2(-4f, 16f), new Vector2(188f, 20f), new Color(0.08f, 0.12f, 0.18f, 1f), Palette.RiverBlue);
            ui.DashLabelText = UiStyleFactory.CreateText(topLeft.transform, "DashLbl", "DASH LISTO", 15, Palette.UiCream, new Vector2(168f, 16f), new Vector2(142f, 22f), TextAlignmentOptions.Left, true);

            if (cat != null && (cat.IconBarrelLid != null || cat.IconShield != null))
                AddUiIcon(topLeft.transform, "GuardIcon", cat.IconBarrelLid != null ? cat.IconBarrelLid : cat.IconShield, new Vector2(-120f, -18f), new Vector2(26f, 26f));
            ui.GuardFill = UiStyleFactory.CreateBar(topLeft.transform, "GuardBar", new Vector2(-4f, -18f), new Vector2(188f, 18f), new Color(0.08f, 0.14f, 0.18f, 1f), new Color(0.42f, 0.86f, 0.98f, 1f));
            ui.GuardLabelText = UiStyleFactory.CreateText(topLeft.transform, "GuardLbl", "ESCUDO", 15, new Color(0.65f, 0.92f, 1f, 1f), new Vector2(168f, -18f), new Vector2(142f, 22f), TextAlignmentOptions.Left, true);

            if (cat != null && cat.IconStick != null)
                ui.GearWeaponIcon = AddUiIcon(topLeft.transform, "StickBadge", cat.IconStick, new Vector2(-240f, -58f), new Vector2(28f, 28f));
            if (cat != null && cat.IconBarrelLid != null)
                ui.GearShieldIcon = AddUiIcon(topLeft.transform, "LidBadge", cat.IconBarrelLid, new Vector2(-208f, -58f), new Vector2(28f, 28f));
            ui.GearText = UiStyleFactory.CreateText(topLeft.transform, "GearTxt", "Palo + Tapa de barril", 16, Palette.BrassGold, new Vector2(-46f, -58f), new Vector2(280f, 24f), TextAlignmentOptions.Left, true);
            ui.HealCountText = UiStyleFactory.CreateText(topLeft.transform, "HealHint", "[Q] Curar (x0)", 16, new Color(0.55f, 0.95f, 0.62f, 1f), new Vector2(166f, -58f), new Vector2(180f, 24f), TextAlignmentOptions.Right, true);

            // Level 2 Swamp Mud Sink Warning Meter (auto-hidden unless sinking in mud)
            var sinkPanel = UiStyleFactory.CreatePanel(canvas.transform, "SwampSinkRoot", new Vector2(360f, 44f), new Vector2(-750f, 290f), UiStyleFactory.PanelDark);
            ui.SwampSinkRoot = sinkPanel;
            ui.SwampSinkLabel = UiStyleFactory.CreateText(sinkPanel.transform, "SinkLbl", "¡LODO! MUÉVETE", 15, new Color(0.72f, 0.98f, 0.45f, 1f), new Vector2(-90f, 0f), new Vector2(158f, 26f), TextAlignmentOptions.Left, true);
            ui.SwampSinkFill = UiStyleFactory.CreateBar(sinkPanel.transform, "SinkBar", new Vector2(72f, 0f), new Vector2(178f, 18f), new Color(0.10f, 0.14f, 0.08f, 1f), new Color(0.56f, 0.86f, 0.28f, 1f));
            sinkPanel.SetActive(false);

            // Top-Right Resource Pill Card
            var topRight = UiStyleFactory.CreatePanel(canvas.transform, "ResourcesCard", new Vector2(560f, 138f), new Vector2(650f, 434f), UiStyleFactory.PanelDark);
            if (cat != null && cat.IconGold != null)
                AddUiIcon(topRight.transform, "GoldIcon", cat.IconGold, new Vector2(-235f, 34f), new Vector2(36f, 36f));
            ui.GoldText = UiStyleFactory.CreateText(topRight.transform, "GoldText", "Oro: 0", 26, Palette.BrassGold, new Vector2(-10f, 34f), new Vector2(390f, 36f), TextAlignmentOptions.Left, true);

            if (cat != null)
            {
                AddUiIcon(topRight.transform, "WoodIcon", cat.IconWood, new Vector2(-232f, -10f), new Vector2(28f, 28f));
                ui.WoodCountText = UiStyleFactory.CreateText(topRight.transform, "WoodCnt", "x0", 19, Palette.UiCream, new Vector2(-180f, -10f), new Vector2(64f, 26f), TextAlignmentOptions.Left, true);

                AddUiIcon(topRight.transform, "CoalIcon", cat.IconCoal, new Vector2(-105f, -10f), new Vector2(28f, 28f));
                ui.CoalCountText = UiStyleFactory.CreateText(topRight.transform, "CoalCnt", "x0", 19, Palette.UiCream, new Vector2(-53f, -10f), new Vector2(64f, 26f), TextAlignmentOptions.Left, true);

                AddUiIcon(topRight.transform, "LeatherIcon", cat.IconLeather, new Vector2(24f, -10f), new Vector2(28f, 28f));
                ui.LeatherCountText = UiStyleFactory.CreateText(topRight.transform, "LeatherCnt", "x0", 19, Palette.UiCream, new Vector2(76f, -10f), new Vector2(64f, 26f), TextAlignmentOptions.Left, true);

                AddUiIcon(topRight.transform, "MeatIcon", cat.IconRawMeat, new Vector2(152f, -10f), new Vector2(28f, 28f));
                ui.MeatCountText = UiStyleFactory.CreateText(topRight.transform, "MeatCnt", "x0", 19, Palette.UiCream, new Vector2(204f, -10f), new Vector2(64f, 26f), TextAlignmentOptions.Left, true);
            }
            ui.ShortcutHintText = UiStyleFactory.CreateText(topRight.transform, "ShortcutHint", "[TAB] Mochila RPG   ·   [Q] Curar   ·   [ESC] Pausa", 15, new Color(0.80f, 0.85f, 0.92f, 1f), new Vector2(0f, -45f), new Vector2(520f, 24f));

            // Zone Ribbon Banner
            var (banner, bannerTxt) = UiStyleFactory.CreateHeaderRibbon(canvas.transform, "ZoneBanner", "NIVEL 1: EL BOSQUE DE TUPU", new Vector2(0f, 412f), new Vector2(760f, 68f), 26f);
            var bannerCg = banner.AddComponent<CanvasGroup>();
            bannerCg.alpha = 0f;
            ui.BannerGroup = bannerCg;
            ui.BannerText = bannerTxt;
            banner.SetActive(false);

            // Boss Cinematic Intro Splash Card (upper sky)
            var splash = UiStyleFactory.CreatePanel(canvas.transform, "BossIntroSplash", new Vector2(920f, 156f), new Vector2(0f, 275f), UiStyleFactory.PanelDark);
            if (cat != null && cat.UiBossBannerFrame != null)
            {
                var spImg = splash.GetComponent<Image>();
                spImg.sprite = cat.UiBossBannerFrame;
                spImg.type = Image.Type.Sliced;
                spImg.pixelsPerUnitMultiplier = 1.6f;
            }
            var splashCg = splash.AddComponent<CanvasGroup>();
            splashCg.alpha = 0f;
            ui.BossIntroSplashGroup = splashCg;
            ui.BossSplashTitleText = UiStyleFactory.CreateText(splash.transform, "SplashTitle", "GRAN LOBO — LÍDER DE LA MANADA", 36, Palette.BrassGold, new Vector2(0f, 24f), new Vector2(860f, 52f), TextAlignmentOptions.Center, true);
            ui.BossSplashSubText = UiStyleFactory.CreateText(splash.transform, "SplashSub", "GUARDIÁN SALVAJE DEL BOSQUE", 22, Palette.UiCream, new Vector2(0f, -28f), new Vector2(820f, 36f), TextAlignmentOptions.Center, true);
            splash.SetActive(false);

            ui.ToastText = UiStyleFactory.CreateText(canvas.transform, "ToastText", "", 24, Palette.ComicYellow, new Vector2(0f, 325f), new Vector2(880f, 48f), TextAlignmentOptions.Center, true);

            // RPG Portrait NPC Dialogue Card (lower-center)
            var dlg = UiStyleFactory.CreatePanel(canvas.transform, "NpcDialoguePanel", new Vector2(880f, 168f), new Vector2(0f, -276f), UiStyleFactory.PanelDark);
            ui.NpcDialoguePanel = dlg;
            var pFrame = UiStyleFactory.CreatePanel(dlg.transform, "NpcPortraitBox", new Vector2(126f, 126f), new Vector2(-354f, 0f), UiStyleFactory.PanelCard, true);
            ui.NpcPortraitImage = AddUiIcon(pFrame.transform, "NpcPortraitImg", cat?.PortraitBlacksmith, Vector2.zero, new Vector2(104f, 104f));
            var (_, spkLbl) = UiStyleFactory.CreateHeaderRibbon(dlg.transform, "SpeakerRibbon", "HERRERO DE TUPU", new Vector2(-92f, 52f), new Vector2(360f, 42f), 20f);
            ui.NpcNameText = spkLbl;
            ui.NpcBodyText = UiStyleFactory.CreateText(dlg.transform, "NpcBodyText", "", 21, Palette.UiCream, new Vector2(64f, -16f), new Vector2(660f, 88f), TextAlignmentOptions.Left, false);
            dlg.SetActive(false);

            var prompt = UiStyleFactory.CreatePanel(canvas.transform, "InteractPrompt", new Vector2(540f, 58f), new Vector2(0f, -388f), UiStyleFactory.PanelDark);
            ui.PromptBox = prompt;
            ui.PromptText = UiStyleFactory.CreateText(prompt.transform, "PromptTxt", "[E] Interactuar", 21, Palette.ComicYellow, Vector2.zero, new Vector2(500f, 40f), TextAlignmentOptions.Center, true);

            var bossHud = UiStyleFactory.CreatePanel(canvas.transform, "BossHudRoot", new Vector2(880f, 96f), new Vector2(0f, -445f), UiStyleFactory.PanelDark);
            ui.BossHudRoot = bossHud;
            ui.BossNameText = UiStyleFactory.CreateText(bossHud.transform, "BossName", "GRAN LOBO — LÍDER DE LA MANADA", 24, Palette.BrassGold, new Vector2(0f, 24f), new Vector2(820f, 32f), TextAlignmentOptions.Center, true);
            ui.BossHpFill = UiStyleFactory.CreateBar(bossHud.transform, "BossHpBar", new Vector2(0f, -14f), new Vector2(790f, 30f), new Color(0.18f, 0.05f, 0.08f, 1f), new Color(0.88f, 0.24f, 0.16f, 1f), out ui.BossHpTrailFill);

            BuildPauseOverlay(canvas.transform, ui);
            BuildCustomInventoryOverlay(canvas.transform, ui, cat);
            BuildDefeatOverlay(canvas.transform, ui);
            BuildVictoryOverlay(canvas.transform, ui);

            PrefabUtility.SaveAsPrefabAsset(canvas.gameObject, "Assets/Prefabs/UI/GameplayHUD_Canvas.prefab");
        }

        static Image AddUiIcon(Transform parent, string name, Sprite sp, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var img = go.GetComponent<Image>();
            img.sprite = sp;
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        static void BuildPauseOverlay(Transform root, GameplayUIManager ui)
        {
            var dim = UiStyleFactory.CreateFullStretchPanel(root, "PausePanel", new Color(0.03f, 0.05f, 0.09f, 0.84f));
            ui.PausePanel = dim;

            var card = UiStyleFactory.CreatePanel(dim.transform, "PauseCard", new Vector2(560f, 580f), Vector2.zero, UiStyleFactory.PanelDark);
            var (_, hdr) = UiStyleFactory.CreateHeaderRibbon(card.transform, "PauseRibbon", "JUEGO EN PAUSA", new Vector2(0f, 228f), new Vector2(460f, 56f), 30f);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = hdr, Key = "pause_title" });

            var (bRes, lRes) = UiStyleFactory.CreateButton(card.transform, "BtnResume", "REANUDAR", new Vector2(0f, 134f), new Vector2(410f, 58f), UiStyleFactory.BtnPrimary, 24f);
            UnityEventTools.AddPersistentListener(bRes.onClick, ui.OnResumeClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lRes, Key = "pause_resume" });

            var (bOpt, lOpt) = UiStyleFactory.CreateButton(card.transform, "BtnPauseOptions", "OPCIONES Y CONTROLES", new Vector2(0f, 58f), new Vector2(410f, 54f), UiStyleFactory.BtnDefault, 22f);
            UnityEventTools.AddPersistentListener(bOpt.onClick, ui.OnOpenPauseOptionsClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lOpt, Key = "menu_options" });

            var (bCp, lCp) = UiStyleFactory.CreateButton(card.transform, "BtnCheckpoint", "VOLVER AL CHECKPOINT", new Vector2(0f, -18f), new Vector2(410f, 54f), UiStyleFactory.BtnDefault, 22f);
            UnityEventTools.AddPersistentListener(bCp.onClick, ui.OnRespawnCheckpointClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lCp, Key = "pause_checkpoint" });

            var (bRst, lRst) = UiStyleFactory.CreateButton(card.transform, "BtnRestart", "REINICIAR NIVEL", new Vector2(0f, -94f), new Vector2(410f, 54f), UiStyleFactory.BtnDefault, 22f);
            UnityEventTools.AddPersistentListener(bRst.onClick, ui.OnRestartLevelClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lRst, Key = "pause_restart" });

            var (bMenu, lMenu) = UiStyleFactory.CreateButton(card.transform, "BtnMenu", "MENÚ PRINCIPAL", new Vector2(0f, -176f), new Vector2(410f, 54f), UiStyleFactory.BtnDanger, 22f);
            UnityEventTools.AddPersistentListener(bMenu.onClick, ui.OnMainMenuClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lMenu, Key = "pause_menu" });

            // Expanded Pause Options + Interactive Key Rebinding Panel
            var sub = UiStyleFactory.CreatePanel(dim.transform, "PauseOptionsSubPanel", new Vector2(1280f, 760f), Vector2.zero, UiStyleFactory.PanelDark);
            ui.PauseOptionsSubPanel = sub;
            var (_, sHdr) = UiStyleFactory.CreateHeaderRibbon(sub.transform, "SubRibbon", "OPCIONES Y CONTROLES", new Vector2(0f, 322f), new Vector2(680f, 56f), 28f);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = sHdr, Key = "opt_title" });

            var leftCard = UiStyleFactory.CreatePanel(sub.transform, "PauseAudioCard", new Vector2(510f, 548f), new Vector2(-330f, 6f), UiStyleFactory.PanelCard, true);

            var lm = UiStyleFactory.CreateText(leftCard.transform, "LblM", "Volumen General", 21, Palette.UiCream, new Vector2(0f, 200f), new Vector2(430f, 30f), TextAlignmentOptions.Left, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lm, Key = "opt_master" });
            ui.PauseMasterSlider = UiStyleFactory.CreateSlider(leftCard.transform, "PMaster", new Vector2(0f, 160f), new Vector2(420f, 30f));

            var lmu = UiStyleFactory.CreateText(leftCard.transform, "LblMu", "Volumen Música", 21, Palette.UiCream, new Vector2(0f, 95f), new Vector2(430f, 30f), TextAlignmentOptions.Left, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lmu, Key = "opt_music" });
            ui.PauseMusicSlider = UiStyleFactory.CreateSlider(leftCard.transform, "PMusic", new Vector2(0f, 55f), new Vector2(420f, 30f));

            var ls = UiStyleFactory.CreateText(leftCard.transform, "LblS", "Volumen Efectos", 21, Palette.UiCream, new Vector2(0f, -10f), new Vector2(430f, 30f), TextAlignmentOptions.Left, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = ls, Key = "opt_sfx" });
            ui.PauseSfxSlider = UiStyleFactory.CreateSlider(leftCard.transform, "PSfx", new Vector2(0f, -50f), new Vector2(420f, 30f));

            var lLg = UiStyleFactory.CreateText(leftCard.transform, "LblLg", "Idioma", 21, Palette.UiCream, new Vector2(0f, -122f), new Vector2(430f, 30f), TextAlignmentOptions.Left, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lLg, Key = "opt_lang" });
            var (bLang, lLang) = UiStyleFactory.CreateButton(leftCard.transform, "BtnLangPause", "ES", new Vector2(0f, -172f), new Vector2(250f, 48f), UiStyleFactory.BtnPrimary, 24f);
            ui.PauseLangText = lLang;
            UnityEventTools.AddPersistentListener(bLang.onClick, ui.CycleLanguageFromPause);

            UiStyleFactory.BuildControlsRebindWidget(sub.transform, "PauseControlsRebindCard", new Vector2(280f, 6f), new Vector2(630f, 548f));

            var (bCloseSub, lCloseSub) = UiStyleFactory.CreateButton(sub.transform, "BtnCloseSub", "VOLVER", new Vector2(0f, -314f), new Vector2(260f, 50f), UiStyleFactory.BtnDanger, 22f);
            UnityEventTools.AddPersistentListener(bCloseSub.onClick, ui.OnOpenPauseOptionsClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lCloseSub, Key = "btn_back" });

            sub.SetActive(false);
            dim.SetActive(false);
        }

        static void BuildCustomInventoryOverlay(Transform root, GameplayUIManager ui, SpriteCatalog cat)
        {
            var dim = UiStyleFactory.CreateFullStretchPanel(root, "InventoryPanel", new Color(0.03f, 0.04f, 0.08f, 0.86f));
            ui.InventoryPanel = dim;

            var card = UiStyleFactory.CreatePanel(dim.transform, "InventoryCard", new Vector2(1480f, 830f), Vector2.zero, UiStyleFactory.PanelDark);
            var invCtrl = card.AddComponent<InventoryUIController>();
            ui.InventoryController = invCtrl;

            var (_, hdr) = UiStyleFactory.CreateHeaderRibbon(card.transform, "InvRibbon", "MOCHILA Y EQUIPO DE NENESH", new Vector2(0f, 358f), new Vector2(760f, 58f), 30f);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = hdr, Key = "inv_title" });

            var leftCol = UiStyleFactory.CreatePanel(card.transform, "LeftGearCol", new Vector2(410f, 610f), new Vector2(-490f, 2f), UiStyleFactory.PanelCard, true);
            var eqHdr = UiStyleFactory.CreateText(leftCol.transform, "EqHdr", "EQUIPO EQUIPADO", 22, Palette.BrassGold, new Vector2(0f, 274f), new Vector2(370f, 32f), TextAlignmentOptions.Center, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = eqHdr, Key = "inv_gear_hdr" });

            var portraitBox = UiStyleFactory.CreatePanel(leftCol.transform, "PortraitFrame", new Vector2(180f, 180f), new Vector2(0f, 152f), UiStyleFactory.PanelDark, true);
            Sprite pSp = cat?.PortraitNenesh != null ? cat.PortraitNenesh : (cat?.NeneshIdle != null && cat.NeneshIdle.Length > 0 ? cat.NeneshIdle[0] : null);
            var pImg = AddUiIcon(portraitBox.transform, "NeneshPortrait", pSp, Vector2.zero, new Vector2(148f, 148f));
            invCtrl.PortraitImage = pImg;

            invCtrl.HpFillImage = UiStyleFactory.CreateBar(leftCol.transform, "InvHpBar", new Vector2(0f, 38f), new Vector2(340f, 24f), new Color(0.18f, 0.06f, 0.06f, 1f), new Color(0.84f, 0.22f, 0.22f, 1f));
            invCtrl.StatsText = UiStyleFactory.CreateText(leftCol.transform, "StatsText", "PV: 100/100 · Ataque: 25-32 · Oro: 0", 17, Palette.UiCream, new Vector2(0f, 6f), new Vector2(370f, 26f), TextAlignmentOptions.Center, true);

            Sprite[] gearIcons = { cat?.IconStick, cat?.IconBarrelLid, cat?.IconArmorTunic, cat?.IconPickaxe };
            string[] gearKeys = { "inv_eq_weapon", "inv_eq_shield", "inv_eq_armor", "inv_eq_tool" };
            for (int g = 0; g < 4; g++)
            {
                float gy = -42f - g * 64f;
                var (gBtn, gLbl) = UiStyleFactory.CreateButton(leftCol.transform, $"GearBtn_{g}", LocalizationTable.Get(gearKeys[g]), new Vector2(0f, gy), new Vector2(364f, 54f), UiStyleFactory.BtnDefault, 15f);
                gLbl.rectTransform.anchoredPosition = new Vector2(24f, 0f);
                gLbl.rectTransform.sizeDelta = new Vector2(290f, 44f);
                gLbl.alignment = TextAlignmentOptions.Left;
                ui.StaticBindings.Add(new LocalizedTextBinding { Target = gLbl, Key = gearKeys[g] });
                AddUiIcon(gBtn.transform, "Icon", gearIcons[g], new Vector2(-148f, 0f), new Vector2(36f, 36f));
                invCtrl.GearButtons[g] = gBtn;
            }

            var midCol = UiStyleFactory.CreatePanel(card.transform, "CenterBagCol", new Vector2(520f, 610f), new Vector2(0f, 2f), UiStyleFactory.PanelCard, true);
            var bagHdr = UiStyleFactory.CreateText(midCol.transform, "BagHdr", "MOCHILA (4×3)", 24, Palette.BrassGold, new Vector2(0f, 272f), new Vector2(460f, 34f), TextAlignmentOptions.Center, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = bagHdr, Key = "inv_bag_hdr" });

            for (int i = 0; i < 12; i++)
            {
                int col = i % 4;
                int row = i / 4;
                Vector2 sPos = new Vector2((col - 1.5f) * 114f, 152f - row * 124f);

                var slotGo = new GameObject($"Slot_{i}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(UiButtonJuice));
                slotGo.transform.SetParent(midCol.transform, false);
                var sRt = slotGo.GetComponent<RectTransform>();
                sRt.anchorMin = new Vector2(0.5f, 0.5f);
                sRt.anchorMax = new Vector2(0.5f, 0.5f);
                sRt.anchoredPosition = sPos;
                sRt.sizeDelta = new Vector2(102f, 102f);

                var sImg = slotGo.GetComponent<Image>();
                if (cat != null && cat.UiSlotFrame != null)
                {
                    sImg.sprite = cat.UiSlotFrame;
                    sImg.type = Image.Type.Sliced;
                    sImg.pixelsPerUnitMultiplier = 2.2f;
                    sImg.color = Color.white;
                }
                else
                {
                    sImg.color = UiStyleFactory.PanelDark;
                }

                var iconImg = AddUiIcon(slotGo.transform, "Icon", null, new Vector2(0f, 6f), new Vector2(60f, 60f));
                var cntTxt = UiStyleFactory.CreateText(slotGo.transform, "Count", "", 18, Palette.UiCream, new Vector2(22f, -30f), new Vector2(54f, 24f), TextAlignmentOptions.Right, true);

                invCtrl.BagSlots[i] = new InventoryUIController.BagSlotWidgets
                {
                    Button = slotGo.GetComponent<Button>(),
                    FrameImage = sImg,
                    IconImage = iconImg,
                    CountText = cntTxt
                };
            }

            var rightCol = UiStyleFactory.CreatePanel(card.transform, "RightInspectorCol", new Vector2(420f, 610f), new Vector2(495f, 2f), UiStyleFactory.PanelCard, true);
            var insHdr = UiStyleFactory.CreateText(rightCol.transform, "InsHdr", "INSPECTOR Y FOGÓN", 22, Palette.BrassGold, new Vector2(0f, 272f), new Vector2(380f, 32f), TextAlignmentOptions.Center, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = insHdr, Key = "inv_inspector_hdr" });

            var detIconBox = UiStyleFactory.CreatePanel(rightCol.transform, "DetailIconBox", new Vector2(116f, 116f), new Vector2(0f, 180f), UiStyleFactory.PanelDark, true);
            invCtrl.DetailIconImage = AddUiIcon(detIconBox.transform, "DetailIcon", cat?.IconGold, Vector2.zero, new Vector2(76f, 76f));
            invCtrl.DetailTitleText = UiStyleFactory.CreateText(rightCol.transform, "DetailTitle", "Oro", 24, Palette.BrassGold, new Vector2(0f, 96f), new Vector2(380f, 36f), TextAlignmentOptions.Center, true);
            invCtrl.DetailDescText = UiStyleFactory.CreateText(rightCol.transform, "DetailDesc", "", 18, Palette.UiCream, new Vector2(0f, 18f), new Vector2(376f, 106f), TextAlignmentOptions.Center);

            var (bUse, lUse) = UiStyleFactory.CreateButton(rightCol.transform, "BtnConsume", "CONSUMIR (+PV)", new Vector2(0f, -68f), new Vector2(356f, 52f), UiStyleFactory.BtnPrimary, 20f);
            invCtrl.ConsumeButton = bUse;
            invCtrl.ConsumeButtonLabel = lUse;

            var (bCook, lCook) = UiStyleFactory.CreateButton(rightCol.transform, "BtnCook", "ASAR CARNE (1 Cruda + 1 Carbón)", new Vector2(0f, -138f), new Vector2(356f, 52f), UiStyleFactory.BtnDefault, 17f);
            invCtrl.CookButton = bCook;
            invCtrl.CookButtonLabel = lCook;

            invCtrl.CookRecipeText = UiStyleFactory.CreateText(rightCol.transform, "CookRecipe", "", 16, new Color(0.80f, 0.86f, 0.94f, 1f), new Vector2(0f, -204f), new Vector2(364f, 56f), TextAlignmentOptions.Center);
            invCtrl.FeedbackText = UiStyleFactory.CreateText(rightCol.transform, "InvFeedback", "", 19, Palette.BrassGold, new Vector2(0f, -264f), new Vector2(364f, 36f), TextAlignmentOptions.Center, true);

            var (bClose, lClose) = UiStyleFactory.CreateButton(card.transform, "BtnCloseInv", "VOLVER", new Vector2(0f, -356f), new Vector2(280f, 54f), UiStyleFactory.BtnDanger, 24f);
            UnityEventTools.AddPersistentListener(bClose.onClick, ui.OnCloseInventoryClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lClose, Key = "btn_back" });

            dim.SetActive(false);
        }

        static void BuildDefeatOverlay(Transform root, GameplayUIManager ui)
        {
            var dim = UiStyleFactory.CreateFullStretchPanel(root, "DefeatPanel", new Color(0.14f, 0.03f, 0.04f, 0.86f));
            ui.DefeatPanel = dim;

            var card = UiStyleFactory.CreatePanel(dim.transform, "DefeatCard", new Vector2(780f, 460f), Vector2.zero, UiStyleFactory.PanelDark);
            var (_, hdr) = UiStyleFactory.CreateHeaderRibbon(card.transform, "DefeatRibbon", "HAS CAÍDO EN EL BOSQUE", new Vector2(0f, 152f), new Vector2(640f, 58f), 30f, Palette.UiCream);
            ui.DefeatTitleText = hdr;
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = hdr, Key = "defeat_title" });

            ui.DefeatDetailText = UiStyleFactory.CreateText(card.transform, "DefeatDetail", "", 25, Palette.UiCream, new Vector2(0f, 42f), new Vector2(680f, 70f));

            var (bRetry, lRetry) = UiStyleFactory.CreateButton(card.transform, "BtnRespawn", "REAPARECER EN CHECKPOINT", new Vector2(0f, -60f), new Vector2(440f, 58f), UiStyleFactory.BtnPrimary, 23f);
            UnityEventTools.AddPersistentListener(bRetry.onClick, ui.OnRespawnCheckpointClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lRetry, Key = "defeat_respawn" });

            var (bMenu, lMenu) = UiStyleFactory.CreateButton(card.transform, "BtnDefeatMenu", "MENÚ PRINCIPAL", new Vector2(0f, -140f), new Vector2(360f, 52f), UiStyleFactory.BtnDanger, 22f);
            UnityEventTools.AddPersistentListener(bMenu.onClick, ui.OnMainMenuClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lMenu, Key = "pause_menu" });

            dim.SetActive(false);
        }

        static void BuildVictoryOverlay(Transform root, GameplayUIManager ui)
        {
            var dim = UiStyleFactory.CreateFullStretchPanel(root, "VictoryPanel", new Color(0.03f, 0.10f, 0.07f, 0.86f));
            ui.VictoryPanel = dim;

            var card = UiStyleFactory.CreatePanel(dim.transform, "VictoryCard", new Vector2(880f, 560f), Vector2.zero, UiStyleFactory.PanelDark);
            var (_, hdr) = UiStyleFactory.CreateHeaderRibbon(card.transform, "VictoryRibbon", "¡VICTORIA! EL BOSQUE ES SEGURO", new Vector2(0f, 204f), new Vector2(760f, 60f), 28f);
            ui.VictoryTitleText = hdr;
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = hdr, Key = "victory_title" });

            ui.VictoryDetailText = UiStyleFactory.CreateText(card.transform, "VictoryDetail", "", 23, Palette.UiCream, new Vector2(0f, 82f), new Vector2(780f, 110f));

            var (bNext, lNext) = UiStyleFactory.CreateButton(card.transform, "BtnNextLevel", "CONTINUAR A NIVEL 2: EL PANTANO >>", new Vector2(0f, -26f), new Vector2(540f, 60f), UiStyleFactory.BtnPrimary, 22f);
            UnityEventTools.AddPersistentListener(bNext.onClick, ui.OnNextLevelClicked);
            ui.NextLevelButtonObj = bNext.gameObject;
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lNext, Key = "victory_next_l2" });

            var (bRep, lRep) = UiStyleFactory.CreateButton(card.transform, "BtnReplay", "REJUGAR NIVEL 1", new Vector2(0f, -106f), new Vector2(400f, 54f), UiStyleFactory.BtnDefault, 22f);
            UnityEventTools.AddPersistentListener(bRep.onClick, ui.OnRestartLevelClicked);
            ui.ReplayButtonLabel = lRep;
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lRep, Key = "victory_replay" });

            var (bMenu, lMenu) = UiStyleFactory.CreateButton(card.transform, "BtnVictoryMenu", "MENÚ PRINCIPAL", new Vector2(0f, -180f), new Vector2(400f, 52f), UiStyleFactory.BtnDanger, 21f);
            UnityEventTools.AddPersistentListener(bMenu.onClick, ui.OnMainMenuClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lMenu, Key = "pause_menu" });

            dim.SetActive(false);
        }
    }
}
