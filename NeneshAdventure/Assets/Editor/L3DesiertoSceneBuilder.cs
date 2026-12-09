using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using NeneshAdventure.Animation;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.Enemies;
using NeneshAdventure.World;
using L2 = NeneshAdventure.Editor.L2PantanoSceneBuilder;

namespace NeneshAdventure.Editor
{
    /// <summary>
    /// Builds Level 3: El Desierto (Assets/Scenes/L3_Desierto.unity), same standards as L1/L2:
    /// Aldea 2 oasis Safe Hub (Blacksmith + Merchant + Chef), Quicksand status effect (stand still = sink),
    /// Sandstorm gust zones (wind pushes Nenesh back — block to brace), Sand Golems + Bandits + Archers,
    /// sandstone-platform canyon, elevated ruins plateau, the "Tumba bajo las Dunas" cave pocket,
    /// sunset Desert parallax and the Boss Arena of the Hombre Arena (Señor de las Dunas).
    /// </summary>
    public static class L3DesiertoSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/L3_Desierto.unity";

        struct TerrainSeg
        {
            public float XStart;
            public float XEnd;
            public float TopY;
            public bool IsQuicksand;
            public bool IsRuin;
        }

        static readonly TerrainSeg[] DesertSegments =
        {
            // Zone 0: Aldea 2 — Oasis village (carved sandstone floor)
            new TerrainSeg { XStart = -8f,  XEnd = 26f,  TopY = 0f, IsRuin = true },
            // Zone 1: Open dunes with quicksand patches + sandstorm
            new TerrainSeg { XStart = 26f,  XEnd = 40f,  TopY = 0f },
            new TerrainSeg { XStart = 40f,  XEnd = 47f,  TopY = 0f, IsQuicksand = true },
            new TerrainSeg { XStart = 47f,  XEnd = 58f,  TopY = 0f },
            new TerrainSeg { XStart = 58f,  XEnd = 64f,  TopY = 0f, IsQuicksand = true },
            new TerrainSeg { XStart = 64f,  XEnd = 70f,  TopY = 0f },
            // Zone 2: Canyon (gap 70..86 handled separately)
            // Zone 3: Elevated ruins plateau (CP1)
            new TerrainSeg { XStart = 86f,  XEnd = 112f, TopY = 2f, IsRuin = true },
            // Zone 4: Dune valley + tomb entrance
            new TerrainSeg { XStart = 112f, XEnd = 120f, TopY = 0f },
            new TerrainSeg { XStart = 120f, XEnd = 128f, TopY = 0f, IsQuicksand = true },
            new TerrainSeg { XStart = 128f, XEnd = 148f, TopY = 0f },
            // Zone 5: Pre-boss causeway
            new TerrainSeg { XStart = 148f, XEnd = 166f, TopY = 0f, IsRuin = true },
            // Zone 6: Arena + exit
            new TerrainSeg { XStart = 166f, XEnd = 200f, TopY = 0f },
            new TerrainSeg { XStart = 200f, XEnd = 214f, TopY = 0f, IsRuin = true },
        };

        static readonly float[] DecorExclusionXs =
        {
            3.5f, 7.5f, 11.2f, 15.6f, 19.8f, 26.0f, 36.0f, 43.5f, 52.0f, 61.0f,
            88.0f, 96.0f, 104.0f, 116.0f, 124.0f, 136.5f, 142.0f,
            151.0f, 154.0f, 159.5f, 163.5f, 166.0f, 185.0f, 200.0f, 207.0f
        };

        [MenuItem("Nenesh/Build L3_Desierto Scene")]
        public static void BuildL3DesiertoScene()
        {
            UiStyleFactory.EnsureTmpEssentials();
            Physics2DLayerSetup.ApplyLayersAndMatrix();
            EnsureDirs();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cat = SpriteCatalogBuilder.BuildCatalog();

            var mgrGo = new GameObject("L3LevelManager");
            var lvlMgr = mgrGo.AddComponent<L1LevelManager>();
            lvlMgr.LevelNumber = 3;
            lvlMgr.CurrentSceneName = "L3_Desierto";
            lvlMgr.CurrentTitleKey = "biome_3_name";
            lvlMgr.NextSceneName = "L4_Montana";
            lvlMgr.NextSceneTitleKey = "biome_4_name";
            lvlMgr.NextLevelLabelKey = "victory_next_l4";
            lvlMgr.AmbientMusicTag = "desert";
            lvlMgr.UseSwampAtmosphere = false;
            lvlMgr.UseDesertAtmosphere = true;
            lvlMgr.ZoneBannerKey = "banner_level3";
            lvlMgr.BossNameKey = "boss3_name";
            lvlMgr.BossSplashSubKey = "boss3_splash_sub";
            lvlMgr.DefeatTitleKey = "defeat_title_l3";
            lvlMgr.VictoryTitleKey = "victory_title_l3";
            lvlMgr.VictoryStatsKey = "victory_stats_l3";
            lvlMgr.VictoryReplayKey = "victory_replay_l3";
            lvlMgr.DefaultSpawnPosition = new Vector3(3.5f, 1.2f, 0f);
            lvlMgr.MainForestCamBounds = new Vector4(7.5f, 204f, 3.45f, 12.5f);

            var vfxGo = new GameObject("WorldVfxPool", typeof(WorldVfxPool2D));
            vfxGo.GetComponent<WorldVfxPool2D>().SetBiomeAtmosphere(BiomeVfxMode.Desert);

            var playerGo = SpawnPlayerWithQuicksand(cat);

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow2D));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(7.5f, 3.45f, -10f);
            var cam = camGo.GetComponent<Camera>();
            cam.backgroundColor = new Color(0.98f, 0.72f, 0.45f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            Sorting2DHelper.ConfigureOrthographicCamera(cam);
            var camFollow = camGo.GetComponent<CameraFollow2D>();
            camFollow.Target = playerGo.transform;
            camFollow.DefaultOrthoSize = 5.2f;
            camFollow.MinX = 7.5f;
            camFollow.MaxX = 204f;
            camFollow.MinY = 3.45f;
            camFollow.MaxY = 12.5f;

            BuildDesertParallaxBackdrop(cat);
            BuildDesertWorldLayout(cat);
            L1BosqueSceneBuilder.BuildGameplayUi(cat);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[L3DesiertoSceneBuilder] Built L3_Desierto at " + ScenePath);
        }

        static void EnsureDirs()
        {
            string[] dirs = { "Assets/Prefabs", "Assets/Prefabs/Enemies", "Assets/Prefabs/Environment" };
            foreach (var d in dirs)
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
        }

        static void AddToBuildSettings(string path)
        {
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var s in list)
                if (s.path == path) return;
            list.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = list.ToArray();
        }

        static GameObject SpawnPlayerWithQuicksand(SpriteCatalog cat)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Nenesh_Player.prefab");
            if (prefab == null)
            {
                Debug.LogError("[L3DesiertoSceneBuilder] Missing Nenesh_Player prefab — build L1_Bosque first.");
                return new GameObject("Nenesh_Player_MISSING");
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.transform.position = new Vector3(3.5f, 1.2f, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandPlayer));
            var sink = go.GetComponent<SwampSinkStatus2D>();
            if (sink == null) sink = go.AddComponent<SwampSinkStatus2D>();
            // Quicksand: slightly slower build-up than swamp mud, sandy tint/splash
            sink.SinkBuildSeconds = 2.2f;
            sink.SinkDamagePerTick = 7;
            sink.SplashColor = new Color(0.96f, 0.78f, 0.48f, 0.95f);
            sink.SinkTint = new Color(0.95f, 0.82f, 0.60f, 1f);
            sink.PopTextColor = new Color(1f, 0.82f, 0.42f, 1f);
            Sorting2DHelper.ApplyHierarchyOrder(go.transform, Sorting2DHelper.BandPlayer);
            return go;
        }

        // ---------------------------------------------------------------- Parallax
        static void BuildDesertParallaxBackdrop(SpriteCatalog cat)
        {
            if (cat == null) return;
            var bgRoot = new GameObject("ParallaxBackdrop");

            var skyLayer = new GameObject("SkyLayer", typeof(ParallaxLayer2D));
            skyLayer.transform.SetParent(bgRoot.transform, false);
            skyLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.90f;
            for (int x = -20; x <= 240; x += 22)
                L2.SpawnDecor(skyLayer.transform, $"DesertSky_{x}", cat.BgDesertSky, new Vector3(x, 5.6f, 0f), new Vector3(2.3f, 2.7f, 1f), Sorting2DHelper.BandSky);

            for (int i = 0; i < 12; i++)
            {
                var hz = L2.SpawnDecor(skyLayer.transform, $"DesertHaze_{i}", cat.BgDesertHaze,
                    new Vector3(-20f + i * 22f, 4.6f + (i % 3) * 0.8f, 0f), new Vector3(1.7f, 1.2f, 1f), Sorting2DHelper.BandSky, 2);
                if (hz != null)
                {
                    var drift = hz.gameObject.AddComponent<CloudDrift2D>();
                    drift.Speed = 0.55f + (i % 3) * 0.18f;
                    drift.MinX = -28f;
                    drift.MaxX = 248f;
                }
            }

            var farLayer = new GameObject("FarDunes", typeof(ParallaxLayer2D));
            farLayer.transform.SetParent(bgRoot.transform, false);
            farLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.62f;
            for (int x = -18; x <= 230; x += 19)
                L2.SpawnDecor(farLayer.transform, $"FarDunes_{x}", cat.BgDesertDunesFar, new Vector3(x, 2.6f, 0f), new Vector3(1.9f, 2.0f, 1f), Sorting2DHelper.BandFarBg, 0);

            var midLayer = new GameObject("MidMesas", typeof(ParallaxLayer2D));
            midLayer.transform.SetParent(bgRoot.transform, false);
            midLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.34f;
            for (int x = -16; x <= 228; x += 19)
                L2.SpawnDecor(midLayer.transform, $"MidMesas_{x}", cat.BgDesertMesasMid, new Vector3(x, 2.4f, 0f), new Vector3(1.9f, 2.0f, 1f), Sorting2DHelper.BandMidBg);

            var fgLayer = new GameObject("ForegroundDryGrass", typeof(ParallaxLayer2D));
            fgLayer.transform.SetParent(bgRoot.transform, false);
            fgLayer.GetComponent<ParallaxLayer2D>().FactorX = -0.14f;
            for (int x = -12; x <= 220; x += 18)
            {
                var fg = L2.SpawnDecor(fgLayer.transform, $"FgGrass_{x}", cat.FgDesertGrass, new Vector3(x, -1.15f, 0f), new Vector3(1.6f, 1.25f, 1f), Sorting2DHelper.BandForeground);
                if (fg != null)
                {
                    var sw = fg.gameObject.AddComponent<WindSway2D>();
                    sw.AngleAmplitude = 2.6f;
                    sw.Frequency = 1.8f;
                    sw.PhaseOffset = x * 0.31f;
                }
            }
        }

        // ---------------------------------------------------------------- World
        static void BuildDesertWorldLayout(SpriteCatalog cat)
        {
            var worldRoot = new GameObject("DesertWorld");

            for (int i = 0; i < DesertSegments.Length; i++)
            {
                var seg = DesertSegments[i];
                Sprite top = seg.IsRuin ? cat?.TileDesertRuinFloor : cat?.TileDesertSandGround;
                L2.CreateTerrainSegment(worldRoot.transform, $"DesertSeg_{i}", seg.XStart, seg.XEnd, seg.TopY, 8.0f + seg.TopY, top, cat?.TileDesertSubSand);
                if (seg.IsQuicksand) CreateQuicksandDecor(worldRoot.transform, $"Quicksand_{i}", seg.XStart, seg.XEnd, seg.TopY, cat);
                else L2.CreateSafeZoneTrigger(worldRoot.transform, $"SafeZone_{i}", seg.XStart, seg.XEnd, seg.TopY);
            }

            L2.CreateSolidWall(worldRoot.transform, "LeftBoundary", -6f, 6f, 2f, 16f);
            L2.CreateSolidWall(worldRoot.transform, "RightBoundary", 212f, 6f, 2f, 16f);

            // Zone 2: Canyon pit (X=70..86) — falling in = quicksand pit damage + respawn on the rim
            L2.CreateTerrainSegment(worldRoot.transform, "Canyon_Bed", 69.5f, 86.5f, -0.75f, 5.0f, cat?.TileDesertSandGround, cat?.TileDesertSubSand);
            CreateQuicksandPit(worldRoot.transform, "Canyon_Quicksand", 70.2f, 85.8f, -0.80f, new Vector3(67.5f, 1.2f, 0f), cat);

            // Plateau cliff faces
            L2.SpawnDecor(worldRoot.transform, "PlateauCliffL", cat?.PropDesertCliffSupport, new Vector3(87.2f, -2.6f, 0f), new Vector3(0.55f, 0.95f, 1f), Sorting2DHelper.BandProps, -2);
            L2.SpawnDecor(worldRoot.transform, "PlateauCliffR", cat?.PropDesertCliffSupport, new Vector3(110.8f, -2.6f, 0f), new Vector3(0.55f, 0.95f, 1f), Sorting2DHelper.BandProps, -2);

            PopulateDesertDecor(worldRoot.transform, cat);

            var golemPrefab = CreateSandGolemPrefab(cat);
            var raiderPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Enemy_Raider.prefab");
            var archerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Enemy_Archer.prefab");
            var cpPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Environment/Campfire_Checkpoint.prefab");

            // ZONE 0 — Aldea 2 (Oasis)
            L2.SpawnDecor(worldRoot.transform, "VillageSignStart", cat?.PropDesertSignpost, new Vector3(5.2f, 0f, 0f), Vector3.one * 1.15f, Sorting2DHelper.BandProps, 1);
            var cpStart = L2.InstantiateAt(cpPrefab, worldRoot.transform, "L3_VillageCampfire", new Vector3(7.5f, 0f, 0f));
            cpStart.GetComponent<Checkpoint2D>().CheckpointId = "L3_Aldea2";
            L2.SpawnNpc(worldRoot.transform, "CampNpc_Blacksmith", NpcKind.Blacksmith, new Vector3(11.2f, 0f, 0f), true);
            L2.SpawnNpc(worldRoot.transform, "CampNpc_Merchant", NpcKind.Merchant, new Vector3(15.6f, 0f, 0f), false);
            L2.SpawnNpc(worldRoot.transform, "CampNpc_Chef", NpcKind.Chef, new Vector3(19.8f, 0f, 0f), false);
            L2.SpawnDecor(worldRoot.transform, "Tent_A", cat?.PropDesertTent, new Vector3(13.4f, 0f, 0f), Vector3.one * 1.25f, Sorting2DHelper.BandProps, -4);
            L2.SpawnDecor(worldRoot.transform, "Tent_B", cat?.PropDesertTent, new Vector3(21.8f, 0f, 0f), Vector3.one * 1.1f, Sorting2DHelper.BandProps, -4);
            L2.SpawnDecor(worldRoot.transform, "OasisPalm_A", cat?.PropPalmTree, new Vector3(1.0f, 0f, 0f), Vector3.one * 1.3f, Sorting2DHelper.BandProps, -3);
            L2.SpawnDecor(worldRoot.transform, "OasisPalm_B", cat?.PropPalmTree, new Vector3(24.2f, 0f, 0f), Vector3.one * 1.15f, Sorting2DHelper.BandProps, -3);
            L2.SpawnDecor(worldRoot.transform, "Pot_A", cat?.PropClayPot, new Vector3(9.4f, 0f, 0f), Vector3.one * 1.1f, Sorting2DHelper.BandProps, 2);
            L2.SpawnDecor(worldRoot.transform, "Pot_B", cat?.PropClayPot, new Vector3(17.6f, 0f, 0f), Vector3.one * 0.95f, Sorting2DHelper.BandProps, 2);
            L2.CreateLanternPost(worldRoot.transform, "Lantern_AldeaR", new Vector3(25.0f, 0f, 0f), cat);

            // ZONE 1 — Open dunes (sandstorm, quicksand, bandits, golem)
            CreateSandstormZone(worldRoot.transform, "Sandstorm_Dunes", 28f, 69f, 0f);
            if (raiderPrefab != null) L2.InstantiateAt(raiderPrefab, worldRoot.transform, "Bandit_Desert_1", new Vector3(36.0f, 0f, 0f));
            L2.CreateOneWayPlatform(worldRoot.transform, "Stone_Z1_A", 43.5f, 2.4f, 5.0f, cat?.TileSandstonePlatform);
            Pickup2D.Spawn(new Vector3(43.5f, 3.2f, 0f), ResourceType.Gold, 20);
            L2.InstantiateAt(golemPrefab, worldRoot.transform, "SandGolem_1", new Vector3(52.0f, 0f, 0f));
            L2.CreateOneWayPlatform(worldRoot.transform, "Stone_Z1_High", 61.0f, 4.3f, 4.6f, cat?.TileSandstonePlatform);
            if (archerPrefab != null) L2.InstantiateAt(archerPrefab, worldRoot.transform, "Archer_Desert_1", new Vector3(61.0f, 4.6f, 0f));
            Pickup2D.Spawn(new Vector3(60.2f, 5.2f, 0f), ResourceType.Leather, 2);
            L2.CreateResourceNode(worldRoot.transform, "Stone_Z1", new Vector3(66.0f, 0f, 0f), cat?.PropDesertRock, ResourceType.Stone, 3, false);

            // ZONE 2 — Canyon crossing on sandstone slabs (Double-Jump + Dash)
            L2.CreateOneWayPlatform(worldRoot.transform, "Slab_Canyon_1", 73.8f, 2.0f, 4.0f, cat?.TileSandstonePlatform);
            L2.CreateOneWayPlatform(worldRoot.transform, "Slab_Canyon_2", 79.2f, 3.6f, 4.0f, cat?.TileSandstonePlatform);
            L2.CreateOneWayPlatform(worldRoot.transform, "Slab_Canyon_3", 84.0f, 2.9f, 3.6f, cat?.TileSandstonePlatform);
            L2.CreateOneWayPlatform(worldRoot.transform, "Slab_Canyon_Secret", 79.2f, 6.3f, 3.8f, cat?.TileSandstonePlatform);
            Pickup2D.Spawn(new Vector3(78.6f, 7.0f, 0f), ResourceType.Gold, 35);
            Pickup2D.Spawn(new Vector3(79.8f, 7.0f, 0f), ResourceType.Potion, 1);

            // ZONE 3 — Ruins plateau (CP1)
            L2.CreateLanternPost(worldRoot.transform, "Lantern_CP1", new Vector3(93.0f, 2.0f, 0f), cat);
            var cp1 = L2.InstantiateAt(cpPrefab, worldRoot.transform, "L3_CP1_Ruins", new Vector3(96.0f, 2.0f, 0f));
            cp1.GetComponent<Checkpoint2D>().CheckpointId = "L3_CP1";
            L2.SpawnDecor(worldRoot.transform, "Ruin_Obelisk", cat?.PropObelisk, new Vector3(99.5f, 2.0f, 0f), Vector3.one * 1.3f, Sorting2DHelper.BandProps, -2);
            L2.InstantiateAt(golemPrefab, worldRoot.transform, "SandGolem_2", new Vector3(104.0f, 2.0f, 0f));
            if (raiderPrefab != null) L2.InstantiateAt(raiderPrefab, worldRoot.transform, "Bandit_Desert_2", new Vector3(108.5f, 2.0f, 0f));
            L2.CreateResourceNode(worldRoot.transform, "Gold_Z3", new Vector3(110.0f, 2.0f, 0f), cat?.PropOreGold, ResourceType.Gold, 30, false);

            // ZONE 4 — Dune valley + tomb
            if (archerPrefab != null) L2.InstantiateAt(archerPrefab, worldRoot.transform, "Archer_Desert_2", new Vector3(116.0f, 0f, 0f));
            L2.CreateOneWayPlatform(worldRoot.transform, "Stone_Z4", 124.0f, 2.6f, 5.6f, cat?.TileSandstonePlatform);
            Pickup2D.Spawn(new Vector3(124.0f, 3.4f, 0f), ResourceType.CookedMeat, 1);
            CreateDesertCavePortal(worldRoot.transform, "TombEntrance", new Vector3(136.5f, 0f, 0f),
                new Vector3(242.5f, 1.2f, 0f), true, new Vector4(243f, 288f, 3.65f, 7.6f), cat?.PropSandArch);
            L2.InstantiateAt(golemPrefab, worldRoot.transform, "SandGolem_3", new Vector3(142.0f, 0f, 0f));
            CreateSandstormZone(worldRoot.transform, "Sandstorm_Valley", 128f, 147f, 0f);

            BuildTombCavePocket(worldRoot.transform, cat);

            // ZONE 5 — Pre-boss causeway
            L2.CreateLanternPost(worldRoot.transform, "Lantern_PreBoss", new Vector3(151.0f, 0f, 0f), cat);
            var cp2 = L2.InstantiateAt(cpPrefab, worldRoot.transform, "L3_CP2_PreBoss", new Vector3(154.0f, 0f, 0f));
            cp2.GetComponent<Checkpoint2D>().CheckpointId = "L3_CP2_PreBoss";
            Pickup2D.Spawn(new Vector3(156.8f, 0.9f, 0f), ResourceType.CookedMeat, 1);
            Pickup2D.Spawn(new Vector3(158.1f, 0.9f, 0f), ResourceType.Potion, 1);
            L2.SpawnDecor(worldRoot.transform, "DesertTotem_L", cat?.PropDesertTotem, new Vector3(163.5f, 0f, 0f), Vector3.one * 1.35f, Sorting2DHelper.BandProps);

            // ZONE 6 — Hombre Arena arena
            L2.CreateOneWayPlatform(worldRoot.transform, "Arena_SlabL", 173.5f, 2.6f, 4.2f, cat?.TileSandstonePlatform);
            L2.CreateOneWayPlatform(worldRoot.transform, "Arena_SlabMid", 185.0f, 4.1f, 4.4f, cat?.TileSandstonePlatform);
            L2.CreateOneWayPlatform(worldRoot.transform, "Arena_SlabR", 196.0f, 2.6f, 4.2f, cat?.TileSandstonePlatform);
            L2.SpawnDecor(worldRoot.transform, "Arena_ColumnL", cat?.PropSandColumn, new Vector3(168.6f, 0f, 0f), Vector3.one * 1.4f, Sorting2DHelper.BandProps, -4);
            L2.SpawnDecor(worldRoot.transform, "Arena_ColumnR", cat?.PropSandColumn, new Vector3(197.8f, 0f, 0f), Vector3.one * 1.4f, Sorting2DHelper.BandProps, -4);
            L2.SpawnDecor(worldRoot.transform, "Arena_ObeliskBack", cat?.PropObelisk, new Vector3(179.0f, 0f, 0f), Vector3.one * 1.55f, Sorting2DHelper.BandProps, -5);
            L2.SpawnDecor(worldRoot.transform, "Arena_Bones", cat?.PropBones, new Vector3(190.5f, 0f, 0f), Vector3.one * 1.2f, Sorting2DHelper.BandProps, -1);

            var bossPrefab = CreateSandManPrefab(cat);
            var bossGo = L2.InstantiateAt(bossPrefab, worldRoot.transform, "SandMan_Boss", new Vector3(185.0f, 0f, 0f));
            var boss = bossGo.GetComponent<SandManBoss2D>();
            boss.ArenaMinX = 167.5f;
            boss.ArenaMaxX = 198.5f;
            boss.ArenaFloorY = 0f;

            var leftGate = L2.CreateBossGate(worldRoot.transform, "BossGate_Left", new Vector3(166f, 0f, 0f), cat?.PropBossGate);
            var rightGate = L2.CreateBossGate(worldRoot.transform, "BossGate_Right", new Vector3(200f, 0f, 0f), cat?.PropBossGate);

            var triggerGo = new GameObject("BossArenaTrigger", typeof(BoxCollider2D), typeof(BossArenaTrigger2D));
            triggerGo.transform.SetParent(worldRoot.transform, false);
            triggerGo.transform.position = new Vector3(170.5f, 2.5f, 0f);
            triggerGo.GetComponent<BoxCollider2D>().size = new Vector2(3f, 7f);
            var trig = triggerGo.GetComponent<BossArenaTrigger2D>();
            trig.Boss = boss;
            trig.LeftGate = leftGate;
            trig.RightGate = rightGate;
            trig.ArenaLandingPos = new Vector3(188.0f, 0f, 0f);
            trig.ArenaCameraCenter = new Vector2(183f, 4.4f);
            trig.ArenaOrthoSize = 6.3f;
            trig.ArenaFloorY = 0f;
            trig.BossMusicTag = "boss_sand";
            trig.PostBossMusicTag = "desert";
            trig.LevelNumber = 3;

            L2.SpawnDecor(worldRoot.transform, "DesertTotem_R", cat?.PropDesertTotem, new Vector3(201.8f, 0f, 0f), Vector3.one * 1.35f, Sorting2DHelper.BandProps);

            var exitGo = new GameObject("VictoryGate", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(VictoryGate2D));
            exitGo.transform.SetParent(worldRoot.transform, false);
            exitGo.transform.position = new Vector3(207f, 0f, 0f);
            exitGo.transform.localScale = Vector3.one * 1.45f;
            int interLayer = LayerMask.NameToLayer("Interactable");
            if (interLayer >= 0) exitGo.layer = interLayer;
            if (cat != null) exitGo.GetComponent<SpriteRenderer>().sprite = cat.PropExitSign;
            exitGo.GetComponent<BoxCollider2D>().size = new Vector2(2.2f, 2.6f);
            exitGo.GetComponent<VictoryGate2D>().CustomPromptKey = "prompt_victory_l3";
            Sorting2DHelper.ApplyHierarchyOrder(exitGo.transform, Sorting2DHelper.BandInteractables);
        }

        static void BuildTombCavePocket(Transform parent, SpriteCatalog cat)
        {
            var caveRoot = new GameObject("TombCavePocket");
            caveRoot.transform.SetParent(parent, false);

            Sprite bgTile = cat != null && cat.TileDesertCaveWall != null ? cat.TileDesertCaveWall : cat?.TileDesertCaveRock;
            for (int x = 234; x <= 296; x += 2)
            {
                for (int y = -1; y <= 11; y += 2)
                {
                    var sr = L2.SpawnDecor(caveRoot.transform, $"TombBg_{x}_{y}", bgTile, new Vector3(x, y, 0f), Vector3.one, Sorting2DHelper.BandCaveBg);
                    if (sr != null)
                    {
                        sr.flipX = ((x / 2 + y / 2) % 2) == 0;
                        sr.flipY = ((x / 2) % 3) == 0;
                    }
                }
            }

            L2.CreateTerrainSegment(caveRoot.transform, "TombFloor", 234f, 296f, 0f, 3f, cat?.TileDesertRuinFloor, cat?.TileDesertCaveRock);
            L2.CreateTerrainSegment(caveRoot.transform, "TombCeiling", 234f, 296f, 11.2f, 2f, cat?.TileDesertCaveRock, cat?.TileDesertCaveWall);
            L2.CreateSolidWall(caveRoot.transform, "TombWallL", 236.5f, 5f, 2f, 12f);
            L2.CreateSolidWall(caveRoot.transform, "TombWallR", 293.5f, 5f, 2f, 12f);
            L2.CreateSafeZoneTrigger(caveRoot.transform, "SafeZone_Tomb", 234f, 296f, 0f);

            int[] colXs = { 246, 258, 275, 287 };
            foreach (int x in colXs)
            {
                L2.SpawnDecor(caveRoot.transform, $"TombColumn_{x}", cat?.PropSandColumn, new Vector3(x, 0f, 0f), new Vector3(1.3f, 1.45f, 1f), Sorting2DHelper.BandProps, -2);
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
                        anim.GlowBaseColor = new Color(1f, 0.74f, 0.36f, 0.55f);
                        Sorting2DHelper.ApplyOrder(gSr, Sorting2DHelper.BandProps, 0);
                    }
                }
            }

            for (int x = 242; x <= 290; x += 6)
            {
                float s = 1.05f + ((x % 3) * 0.16f);
                L2.SpawnDecor(caveRoot.transform, $"Stalactite_{x}", cat?.PropStalactite, new Vector3(x, 9.28f - 1.75f * s, 0f), Vector3.one * s, Sorting2DHelper.BandProps, 0);
            }

            L2.SpawnDecor(caveRoot.transform, "TombBones_1", cat?.PropBones, new Vector3(250.5f, 0f, 0f), Vector3.one * 1.2f, Sorting2DHelper.BandProps, 1);
            L2.SpawnDecor(caveRoot.transform, "TombCrystal_1", cat?.PropCrystalCluster, new Vector3(253.0f, 0f, 0f), Vector3.one * 1.3f, Sorting2DHelper.BandProps, 1);
            L2.SpawnDecor(caveRoot.transform, "TombCrystal_2", cat?.PropCrystalCluster, new Vector3(289.0f, 4.2f, 0f), Vector3.one * 1.35f, Sorting2DHelper.BandProps, 1);
            L2.SpawnDecor(caveRoot.transform, "TombPot_1", cat?.PropClayPot, new Vector3(268.0f, 0f, 0f), Vector3.one * 1.1f, Sorting2DHelper.BandProps, 1);

            CreateDesertCavePortal(caveRoot.transform, "TombExitPortal", new Vector3(240.5f, 0f, 0f),
                new Vector3(136.5f, 1.2f, 0f), false, new Vector4(7.5f, 204f, 3.45f, 12.5f), cat?.PropSandArch);

            var skelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Enemy_Skeleton.prefab");
            L2.CreateResourceNode(caveRoot.transform, "TombCoal_1", new Vector3(248.5f, 0f, 0f), cat?.PropOreCoal, ResourceType.Coal, 3, false);
            if (skelPrefab != null) L2.InstantiateAt(skelPrefab, caveRoot.transform, "TombSkeleton_1", new Vector3(255.0f, 0f, 0f));
            L2.CreateOneWayPlatform(caveRoot.transform, "TombPlat_A", 264.0f, 2.25f, 3.8f, cat?.TileSandstonePlatform);
            L2.CreateOneWayPlatform(caveRoot.transform, "TombPlat_B", 269.0f, 3.55f, 3.8f, cat?.TileSandstonePlatform);
            L2.CreateOneWayPlatform(caveRoot.transform, "TombUpperLedge", 281.5f, 4.2f, 17.0f, cat?.TileDesertRuinFloor);
            if (skelPrefab != null) L2.InstantiateAt(skelPrefab, caveRoot.transform, "TombSkeleton_2", new Vector3(278.5f, 4.55f, 0f));
            L2.CreateResourceNode(caveRoot.transform, "TombGold_1", new Vector3(285.5f, 4.2f, 0f), cat?.PropOreGold, ResourceType.Gold, 55, false);
            Pickup2D.Spawn(new Vector3(288.5f, 5.1f, 0f), ResourceType.Potion, 1);
            L2.CreateResourceNode(caveRoot.transform, "TombCoal_2", new Vector3(283.0f, 0f, 0f), cat?.PropOreCoal, ResourceType.Coal, 3, false);
        }

        static void CreateDesertCavePortal(Transform parent, string name, Vector3 pos, Vector3 dest, bool enters, Vector4 bounds, Sprite sp)
        {
            L2.CreateSwampCavePortal(parent, name, pos, dest, enters, bounds, sp);
            var go = parent.Find(name);
            if (go == null) return;
            var portal = go.GetComponent<CavePortal2D>();
            portal.ReturnMusicTag = "desert";
            portal.CaveBannerKey = "banner_desert_cave";
            portal.ReturnBannerKey = "banner_level3";
            portal.ReturnToSwampAtmosphere = false;
            portal.ReturnToDesertAtmosphere = true;
            portal.ExitPromptKey = "prompt_desert_cave_exit";
        }

        // ---------------------------------------------------------------- Hazards
        static void CreateQuicksandDecor(Transform parent, string name, float xStart, float xEnd, float topY, SpriteCatalog cat)
        {
            if (cat == null || cat.PropQuicksand == null || cat.PropQuicksand.Length == 0) return;
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            for (float x = xStart + 0.9f; x < xEnd - 0.4f; x += 1.7f)
            {
                var go = new GameObject($"QuicksandSwirl_{x:F1}", typeof(SpriteRenderer), typeof(AnimatedProp2D));
                go.transform.SetParent(root.transform, false);
                go.transform.position = new Vector3(x, topY - 0.35f, 0f);
                go.transform.localScale = new Vector3(1.25f, 1.1f, 1f);
                var anim = go.GetComponent<AnimatedProp2D>();
                anim.Frames = cat.PropQuicksand;
                anim.Fps = 4.5f;
                Sorting2DHelper.ApplyOrder(go.GetComponent<SpriteRenderer>(), Sorting2DHelper.BandGround, 3);
            }
        }

        static void CreateQuicksandPit(Transform parent, string name, float xStart, float xEnd, float topY, Vector3 safeRespawn, SpriteCatalog cat)
        {
            CreateQuicksandDecor(parent, name + "_Swirls", xStart, xEnd, topY + 0.4f, cat);
            var trig = new GameObject($"{name}_HazardTrigger", typeof(BoxCollider2D), typeof(HazardBramble2D));
            trig.transform.SetParent(parent, false);
            trig.transform.position = new Vector3((xStart + xEnd) * 0.5f, topY + 0.52f, 0f);
            var col = trig.GetComponent<BoxCollider2D>();
            col.size = new Vector2(Mathf.Max(1.5f, xEnd - xStart - 0.3f), 1.0f);
            col.isTrigger = true;
            var hb = trig.GetComponent<HazardBramble2D>();
            hb.Damage = 15;
            hb.SafeRespawnPoint = safeRespawn;
        }

        static void CreateSandstormZone(Transform parent, string name, float xStart, float xEnd, float floorY)
        {
            var go = new GameObject(name, typeof(BoxCollider2D), typeof(SandstormGust2D));
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3((xStart + xEnd) * 0.5f, floorY + 4f, 0f);
            var col = go.GetComponent<BoxCollider2D>();
            col.size = new Vector2(xEnd - xStart, 9f);
            col.isTrigger = true;
            var g = go.GetComponent<SandstormGust2D>();
            g.WindDirection = -1f;
            g.PushSpeed = 3.0f;
        }

        // ---------------------------------------------------------------- Decor
        static bool TryGetSafeDecorGroundY(float x, out float topY)
        {
            foreach (var ex in DecorExclusionXs)
            {
                if (Mathf.Abs(x - ex) < 2.25f) { topY = 0f; return false; }
            }
            foreach (var s in DesertSegments)
            {
                if (!s.IsQuicksand && x >= s.XStart + 0.9f && x <= s.XEnd - 0.9f)
                {
                    topY = s.TopY;
                    return true;
                }
            }
            topY = 0f;
            return false;
        }

        static void PopulateDesertDecor(Transform parent, SpriteCatalog cat)
        {
            if (cat == null) return;
            var decRoot = new GameObject("DesertEnvironmentProps");
            decRoot.transform.SetParent(parent, false);

            float[] saguaroXs = { 30.0f, 49.5f, 67.5f, 114.0f, 131.0f, 145.5f, 160.5f, 204.5f };
            for (int i = 0; i < saguaroXs.Length; i++)
            {
                if (!TryGetSafeDecorGroundY(saguaroXs[i], out float ty)) continue;
                L2.SpawnDecor(decRoot.transform, $"Saguaro_{i}", cat.PropSaguaro, new Vector3(saguaroXs[i], ty, 0f), Vector3.one * (1.15f + (i % 2) * 0.15f), Sorting2DHelper.BandProps, -3);
            }

            float[] ruinXs = { 90.5f, 101.5f, 107.0f, 149.5f };
            for (int i = 0; i < ruinXs.Length; i++)
            {
                if (!TryGetSafeDecorGroundY(ruinXs[i], out float ty)) continue;
                L2.SpawnDecor(decRoot.transform, $"RuinColumn_{i}", cat.PropSandColumn, new Vector3(ruinXs[i], ty, 0f), Vector3.one * (1.2f + (i % 2) * 0.2f), Sorting2DHelper.BandProps, -3);
            }

            for (int x = 27; x <= 209; x += 5)
            {
                if (!TryGetSafeDecorGroundY(x, out float ty)) continue;
                int mod = x % 4;
                if (mod == 0) L2.SpawnDecor(decRoot.transform, $"Cactus_{x}", cat.PropCactusSmall, new Vector3(x, ty, 0f), Vector3.one * 1.05f, Sorting2DHelper.BandProps, 2);
                else if (mod == 1) L2.SpawnDecor(decRoot.transform, $"Rock_{x}", cat.PropDesertRock, new Vector3(x, ty, 0f), Vector3.one * 1.05f, Sorting2DHelper.BandProps, 1);
                else if (mod == 2 && x % 3 == 0) L2.SpawnDecor(decRoot.transform, $"Bones_{x}", cat.PropBones, new Vector3(x, ty, 0f), Vector3.one, Sorting2DHelper.BandProps, 1);
            }

            // Rolling tumbleweeds
            if (cat.PropTumbleweed != null)
            {
                float[] tx = { 40f, 95f, 150f };
                for (int i = 0; i < tx.Length; i++)
                {
                    var tw = L2.SpawnDecor(decRoot.transform, $"Tumbleweed_{i}", cat.PropTumbleweed, new Vector3(tx[i], 0.4f, 0f), Vector3.one * 1.2f, Sorting2DHelper.BandFauna);
                    if (tw == null) continue;
                    var roll = tw.gameObject.AddComponent<TumbleweedRoll2D>();
                    roll.Speed = 2.0f + i * 0.5f;
                    roll.MinX = 26f;
                    roll.MaxX = 165f;
                    roll.GroundY = 0f;
                }
            }
        }

        // ---------------------------------------------------------------- Prefabs
        static GameObject CreateSandGolemPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Enemy_SandGolem");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;

            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.SandGolemIdle != null && cat.SandGolemIdle.Length > 0) sr.sprite = cat.SandGolemIdle[0];
            var col = go.AddComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 1.15f);
            col.size = new Vector2(1.5f, 2.2f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<SandGolemEnemy2D>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Enemy_SandGolem.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject CreateSandManPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Boss_SandMan");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;

            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.SandManIdle != null && cat.SandManIdle.Length > 0) sr.sprite = cat.SandManIdle[0];
            var col = go.AddComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 2.4f);
            col.size = new Vector2(2.6f, 4.4f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<SandManBoss2D>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Boss_SandMan.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }
    }
}
