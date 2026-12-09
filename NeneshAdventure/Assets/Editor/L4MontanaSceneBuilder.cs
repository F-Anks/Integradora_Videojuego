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
    /// Builds Level 4: La Montaña (Assets/Scenes/L4_Montana.unity):
    /// Mountain lodge Safe Hub (Blacksmith + Merchant + Chef), snowy pine slopes with Snow Wolves and Ice Goblins,
    /// falling icicles, a slippery frozen lake that ends in an ice crevasse, an elevated cliff ledge (CP1),
    /// the "Gruta de Hielo" cave pocket, a pre-boss causeway (CP2) and the Giant Yeti arena.
    /// </summary>
    public static class L4MontanaSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/L4_Montana.unity";

        struct TerrainSeg
        {
            public float XStart;
            public float XEnd;
            public float TopY;
            public bool IsIce;
        }

        static readonly TerrainSeg[] MountainSegments =
        {
            // Zone 0: El Refugio (mountain lodge)
            new TerrainSeg { XStart = -8f,  XEnd = 24f,  TopY = 0f },
            // Zone 1: Pine slopes (stepped)
            new TerrainSeg { XStart = 24f,  XEnd = 34f,  TopY = 0f },
            new TerrainSeg { XStart = 34f,  XEnd = 44f,  TopY = 1.8f },
            new TerrainSeg { XStart = 44f,  XEnd = 62f,  TopY = 0f },
            // Zone 2: Frozen lake (slippery) — crevasse at 84..92
            new TerrainSeg { XStart = 62f,  XEnd = 84f,  TopY = 0f, IsIce = true },
            // Zone 3: Cliff ledge (CP1)
            new TerrainSeg { XStart = 92f,  XEnd = 118f, TopY = 2.2f },
            // Zone 4: Valley + ice grotto entrance
            new TerrainSeg { XStart = 118f, XEnd = 150f, TopY = 0f },
            // Zone 5: Pre-boss causeway
            new TerrainSeg { XStart = 150f, XEnd = 166f, TopY = 0f },
            // Zone 6: Yeti arena + exit
            new TerrainSeg { XStart = 166f, XEnd = 214f, TopY = 0f },
        };

        static readonly float[] DecorExclusionXs =
        {
            3.5f, 6.0f, 7.5f, 11.2f, 15.6f, 19.8f, 24.0f, 34.0f, 38.0f, 44.0f, 50.0f, 55.0f, 62.0f,
            70.0f, 78.0f, 92.0f, 96.0f, 104.0f, 118.0f, 124.0f, 134.5f, 144.0f,
            151.0f, 154.0f, 157.5f, 163.5f, 166.0f, 185.0f, 200.0f, 207.0f
        };

        [MenuItem("Nenesh/Build L4_Montana Scene")]
        public static void BuildL4MontanaScene()
        {
            UiStyleFactory.EnsureTmpEssentials();
            Physics2DLayerSetup.ApplyLayersAndMatrix();
            foreach (var d in new[] { "Assets/Prefabs", "Assets/Prefabs/Enemies", "Assets/Prefabs/Environment" })
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cat = SpriteCatalogBuilder.BuildCatalog();

            var mgrGo = new GameObject("L4LevelManager");
            var lvlMgr = mgrGo.AddComponent<L1LevelManager>();
            lvlMgr.LevelNumber = 4;
            lvlMgr.CurrentSceneName = "L4_Montana";
            lvlMgr.CurrentTitleKey = "biome_4_name";
            lvlMgr.NextSceneName = "L5_Caldera";
            lvlMgr.NextSceneTitleKey = "biome_5_name";
            lvlMgr.NextLevelLabelKey = "victory_next_l5";
            lvlMgr.AmbientMusicTag = "snow";
            lvlMgr.UseSwampAtmosphere = false;
            lvlMgr.UseDesertAtmosphere = false;
            lvlMgr.UseSnowAtmosphere = true;
            lvlMgr.ZoneBannerKey = "banner_level4";
            lvlMgr.BossNameKey = "boss4_name";
            lvlMgr.BossSplashSubKey = "boss4_splash_sub";
            lvlMgr.DefeatTitleKey = "defeat_title_l4";
            lvlMgr.VictoryTitleKey = "victory_title_l4";
            lvlMgr.VictoryStatsKey = "victory_stats_l4";
            lvlMgr.VictoryReplayKey = "victory_replay_l4";
            lvlMgr.DefaultSpawnPosition = new Vector3(3.5f, 1.2f, 0f);
            lvlMgr.MainForestCamBounds = new Vector4(7.5f, 204f, 3.45f, 12.5f);

            var vfxGo = new GameObject("WorldVfxPool", typeof(WorldVfxPool2D));
            vfxGo.GetComponent<WorldVfxPool2D>().SetBiomeAtmosphere(BiomeVfxMode.Snow);

            var playerGo = SpawnPlayer();

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow2D));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(7.5f, 3.45f, -10f);
            var cam = camGo.GetComponent<Camera>();
            cam.backgroundColor = new Color(0.12f, 0.15f, 0.34f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            Sorting2DHelper.ConfigureOrthographicCamera(cam);
            var camFollow = camGo.GetComponent<CameraFollow2D>();
            camFollow.Target = playerGo.transform;
            camFollow.DefaultOrthoSize = 5.2f;
            camFollow.MinX = 7.5f;
            camFollow.MaxX = 204f;
            camFollow.MinY = 3.45f;
            camFollow.MaxY = 12.5f;

            BuildSnowParallaxBackdrop(cat);
            BuildMountainWorldLayout(cat);
            L1BosqueSceneBuilder.BuildGameplayUi(cat);

            EditorSceneManager.SaveScene(scene, ScenePath);
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!list.Exists(s => s.path == ScenePath))
            {
                list.Add(new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = list.ToArray();
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[L4MontanaSceneBuilder] Built L4_Montana at " + ScenePath);
        }

        static GameObject SpawnPlayer()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Nenesh_Player.prefab");
            if (prefab == null)
            {
                Debug.LogError("[L4MontanaSceneBuilder] Missing Nenesh_Player prefab — build L1_Bosque first.");
                return new GameObject("Nenesh_Player_MISSING");
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.transform.position = new Vector3(3.5f, 1.2f, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandPlayer));
            Sorting2DHelper.ApplyHierarchyOrder(go.transform, Sorting2DHelper.BandPlayer);
            return go;
        }

        // ---------------------------------------------------------------- Parallax
        static void BuildSnowParallaxBackdrop(SpriteCatalog cat)
        {
            if (cat == null) return;
            var bgRoot = new GameObject("ParallaxBackdrop");

            var skyLayer = new GameObject("SkyLayer", typeof(ParallaxLayer2D));
            skyLayer.transform.SetParent(bgRoot.transform, false);
            skyLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.92f;
            for (int x = -20; x <= 240; x += 22)
                L2.SpawnDecor(skyLayer.transform, $"SnowSky_{x}", cat.BgSnowSky, new Vector3(x, 5.6f, 0f), new Vector3(2.3f, 2.7f, 1f), Sorting2DHelper.BandSky);

            for (int i = 0; i < 12; i++)
            {
                var mist = L2.SpawnDecor(skyLayer.transform, $"SnowMist_{i}", cat.BgSnowMist,
                    new Vector3(-20f + i * 22f, 3.8f + (i % 3) * 0.9f, 0f), new Vector3(1.7f, 1.2f, 1f), Sorting2DHelper.BandSky, 2);
                if (mist != null)
                {
                    var drift = mist.gameObject.AddComponent<CloudDrift2D>();
                    drift.Speed = 0.4f + (i % 3) * 0.15f;
                    drift.MinX = -28f;
                    drift.MaxX = 248f;
                }
            }

            var farLayer = new GameObject("FarPeaks", typeof(ParallaxLayer2D));
            farLayer.transform.SetParent(bgRoot.transform, false);
            farLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.64f;
            for (int x = -18; x <= 230; x += 19)
                L2.SpawnDecor(farLayer.transform, $"FarPeaks_{x}", cat.BgSnowPeaksFar, new Vector3(x, 2.8f, 0f), new Vector3(1.9f, 2.1f, 1f), Sorting2DHelper.BandFarBg, 0);

            var midLayer = new GameObject("MidPines", typeof(ParallaxLayer2D));
            midLayer.transform.SetParent(bgRoot.transform, false);
            midLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.34f;
            for (int x = -16; x <= 228; x += 19)
                L2.SpawnDecor(midLayer.transform, $"MidPines_{x}", cat.BgSnowPinesMid, new Vector3(x, 2.2f, 0f), new Vector3(1.9f, 2.0f, 1f), Sorting2DHelper.BandMidBg);

            var fgLayer = new GameObject("ForegroundDrifts", typeof(ParallaxLayer2D));
            fgLayer.transform.SetParent(bgRoot.transform, false);
            fgLayer.GetComponent<ParallaxLayer2D>().FactorX = -0.14f;
            for (int x = -12; x <= 220; x += 18)
                L2.SpawnDecor(fgLayer.transform, $"FgDrift_{x}", cat.FgSnowDrift, new Vector3(x, -1.2f, 0f), new Vector3(1.6f, 1.25f, 1f), Sorting2DHelper.BandForeground);
        }

        // ---------------------------------------------------------------- World
        static void BuildMountainWorldLayout(SpriteCatalog cat)
        {
            var worldRoot = new GameObject("MountainWorld");

            for (int i = 0; i < MountainSegments.Length; i++)
            {
                var seg = MountainSegments[i];
                Sprite top = seg.IsIce ? cat?.TileIceFloor : cat?.TileSnowGround;
                L2.CreateTerrainSegment(worldRoot.transform, $"SnowSeg_{i}", seg.XStart, seg.XEnd, seg.TopY, 8.0f + seg.TopY, top, cat?.TileSnowSubRock);
                if (seg.IsIce) CreateIceFloorZone(worldRoot.transform, $"FrozenLake_{i}", seg.XStart, seg.XEnd, seg.TopY);
            }
            L2.CreateSolidWall(worldRoot.transform, "LeftBoundary", -6f, 6f, 2f, 16f);
            L2.CreateSolidWall(worldRoot.transform, "RightBoundary", 212f, 6f, 2f, 16f);

            // Ice crevasse at the end of the frozen lake (slide in = damage + back to the lake shore)
            L2.CreateTerrainSegment(worldRoot.transform, "Crevasse_Bed", 83.5f, 92.5f, -0.75f, 5.0f, cat?.TileIceCaveRock, cat?.TileSnowSubRock);
            CreateIceSpikePit(worldRoot.transform, "Crevasse_Spikes", 84.2f, 91.8f, -0.8f, new Vector3(80.0f, 1.2f, 0f), cat);
            L2.CreateOneWayPlatform(worldRoot.transform, "Crevasse_Plank", 88.0f, 2.2f, 3.4f, cat?.TileSnowWoodPlatform);
            L2.SpawnDecor(worldRoot.transform, "LedgeCliffL", cat?.PropSnowCliffSupport, new Vector3(93.2f, -2.6f, 0f), new Vector3(0.55f, 0.98f, 1f), Sorting2DHelper.BandProps, -2);
            L2.SpawnDecor(worldRoot.transform, "LedgeCliffR", cat?.PropSnowCliffSupport, new Vector3(116.8f, -2.6f, 0f), new Vector3(0.55f, 0.98f, 1f), Sorting2DHelper.BandProps, -2);
            L2.SpawnDecor(worldRoot.transform, "StepCliff", cat?.PropSnowCliffSupport, new Vector3(34.8f, -3.0f, 0f), new Vector3(0.5f, 0.92f, 1f), Sorting2DHelper.BandProps, -2);

            PopulateSnowDecor(worldRoot.transform, cat);

            var wolfPrefab = CreateSnowWolfPrefab(cat);
            var goblinPrefab = CreateIceGoblinPrefab(cat);
            var cpPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Environment/Campfire_Checkpoint.prefab");

            // ZONE 0 — El Refugio
            L2.SpawnDecor(worldRoot.transform, "Lodge", cat?.PropMountainCabin, new Vector3(13.5f, 0f, 0f), Vector3.one * 1.5f, Sorting2DHelper.BandProps, -5);
            L2.SpawnDecor(worldRoot.transform, "RefugioSign", cat?.PropSnowSignpost, new Vector3(6.0f, 0f, 0f), Vector3.one * 1.15f, Sorting2DHelper.BandProps, 1);
            var cpStart = L2.InstantiateAt(cpPrefab, worldRoot.transform, "L4_LodgeCampfire", new Vector3(7.5f, 0f, 0f));
            cpStart.GetComponent<Checkpoint2D>().CheckpointId = "L4_Refugio";
            L2.SpawnNpc(worldRoot.transform, "CampNpc_Blacksmith", NpcKind.Blacksmith, new Vector3(11.2f, 0f, 0f), true);
            L2.SpawnNpc(worldRoot.transform, "CampNpc_Merchant", NpcKind.Merchant, new Vector3(15.6f, 0f, 0f), false);
            L2.SpawnNpc(worldRoot.transform, "CampNpc_Chef", NpcKind.Chef, new Vector3(19.8f, 0f, 0f), false);
            L2.SpawnDecor(worldRoot.transform, "Snowman", cat?.PropSnowman, new Vector3(22.2f, 0f, 0f), Vector3.one * 1.2f, Sorting2DHelper.BandProps, 2);
            L2.CreateLanternPost(worldRoot.transform, "Lantern_Refugio", new Vector3(24.0f, 0f, 0f), cat);

            // ZONE 1 — Pine slopes
            L2.InstantiateAt(wolfPrefab, worldRoot.transform, "SnowWolf_1", new Vector3(38.0f, 1.8f, 0f));
            L2.CreateOneWayPlatform(worldRoot.transform, "Wood_Z1_A", 29.0f, 2.6f, 4.4f, cat?.TileSnowWoodPlatform);
            Pickup2D.Spawn(new Vector3(29.0f, 3.4f, 0f), ResourceType.Gold, 20);
            L2.InstantiateAt(goblinPrefab, worldRoot.transform, "IceGoblin_1", new Vector3(50.0f, 0f, 0f));
            L2.CreateOneWayPlatform(worldRoot.transform, "Wood_Z1_Over", 55.0f, 4.8f, 6.0f, cat?.TileSnowWoodPlatform);
            CreateIcicle(worldRoot.transform, "Icicle_Z1_A", new Vector3(53.6f, 4.55f, 0f), 0f, cat);
            CreateIcicle(worldRoot.transform, "Icicle_Z1_B", new Vector3(56.4f, 4.55f, 0f), 0f, cat);
            Pickup2D.Spawn(new Vector3(55.0f, 5.6f, 0f), ResourceType.Leather, 2);
            L2.InstantiateAt(wolfPrefab, worldRoot.transform, "SnowWolf_2", new Vector3(58.5f, 0f, 0f));

            // ZONE 2 — Frozen lake (slide!) ending in the crevasse
            L2.InstantiateAt(goblinPrefab, worldRoot.transform, "IceGoblin_Lake", new Vector3(70.0f, 0f, 0f));
            L2.CreateOneWayPlatform(worldRoot.transform, "IceFloe_A", 74.0f, 2.4f, 4.0f, cat?.TileIcePlatform);
            L2.CreateOneWayPlatform(worldRoot.transform, "IceFloe_B", 79.5f, 4.0f, 4.0f, cat?.TileIcePlatform);
            Pickup2D.Spawn(new Vector3(79.5f, 4.8f, 0f), ResourceType.Gold, 30);
            L2.CreateResourceNode(worldRoot.transform, "Crystal_Lake", new Vector3(66.5f, 0f, 0f), cat?.PropIceCrystal, ResourceType.Stone, 3, false);

            // ZONE 3 — Cliff ledge (CP1)
            L2.CreateLanternPost(worldRoot.transform, "Lantern_CP1", new Vector3(93.8f, 2.2f, 0f), cat);
            var cp1 = L2.InstantiateAt(cpPrefab, worldRoot.transform, "L4_CP1_Ledge", new Vector3(96.0f, 2.2f, 0f));
            cp1.GetComponent<Checkpoint2D>().CheckpointId = "L4_CP1";
            L2.InstantiateAt(goblinPrefab, worldRoot.transform, "IceGoblin_2", new Vector3(104.0f, 2.2f, 0f));
            L2.CreateOneWayPlatform(worldRoot.transform, "Wood_Z3_Over", 109.0f, 6.6f, 6.0f, cat?.TileSnowWoodPlatform);
            CreateIcicle(worldRoot.transform, "Icicle_Z3_A", new Vector3(107.4f, 6.35f, 0f), 2.2f, cat);
            CreateIcicle(worldRoot.transform, "Icicle_Z3_B", new Vector3(109.0f, 6.35f, 0f), 2.2f, cat);
            CreateIcicle(worldRoot.transform, "Icicle_Z3_C", new Vector3(110.6f, 6.35f, 0f), 2.2f, cat);
            L2.InstantiateAt(wolfPrefab, worldRoot.transform, "SnowWolf_3", new Vector3(113.0f, 2.2f, 0f));
            L2.CreateResourceNode(worldRoot.transform, "Gold_Z3", new Vector3(115.5f, 2.2f, 0f), cat?.PropOreGold, ResourceType.Gold, 35, false);

            // ZONE 4 — Valley + Gruta de Hielo
            L2.InstantiateAt(goblinPrefab, worldRoot.transform, "IceGoblin_3", new Vector3(124.0f, 0f, 0f));
            L2.CreateOneWayPlatform(worldRoot.transform, "Wood_Z4", 129.0f, 2.6f, 5.0f, cat?.TileSnowWoodPlatform);
            Pickup2D.Spawn(new Vector3(129.0f, 3.4f, 0f), ResourceType.CookedMeat, 1);
            CreateIceCavePortal(worldRoot.transform, "GrottoEntrance", new Vector3(134.5f, 0f, 0f),
                new Vector3(242.5f, 1.2f, 0f), true, new Vector4(243f, 288f, 3.65f, 7.6f), cat?.PropIceArch);
            L2.InstantiateAt(wolfPrefab, worldRoot.transform, "SnowWolf_4", new Vector3(144.0f, 0f, 0f));
            BuildIceGrotto(worldRoot.transform, cat, goblinPrefab);

            // ZONE 5 — Pre-boss causeway (CP2)
            L2.CreateLanternPost(worldRoot.transform, "Lantern_PreBoss", new Vector3(151.0f, 0f, 0f), cat);
            var cp2 = L2.InstantiateAt(cpPrefab, worldRoot.transform, "L4_CP2_PreBoss", new Vector3(154.0f, 0f, 0f));
            cp2.GetComponent<Checkpoint2D>().CheckpointId = "L4_CP2_PreBoss";
            Pickup2D.Spawn(new Vector3(156.8f, 0.9f, 0f), ResourceType.CookedMeat, 1);
            Pickup2D.Spawn(new Vector3(158.1f, 0.9f, 0f), ResourceType.Potion, 1);
            L2.SpawnDecor(worldRoot.transform, "FrozenPillar_L", cat?.PropFrozenPillar, new Vector3(163.5f, 0f, 0f), Vector3.one * 1.35f, Sorting2DHelper.BandProps);

            // ZONE 6 — Giant Yeti arena
            L2.CreateOneWayPlatform(worldRoot.transform, "Arena_FloeL", 173.5f, 2.6f, 4.2f, cat?.TileIcePlatform);
            L2.CreateOneWayPlatform(worldRoot.transform, "Arena_FloeMid", 185.0f, 4.2f, 4.4f, cat?.TileIcePlatform);
            L2.CreateOneWayPlatform(worldRoot.transform, "Arena_FloeR", 196.0f, 2.6f, 4.2f, cat?.TileIcePlatform);
            L2.SpawnDecor(worldRoot.transform, "Arena_PineL", cat?.PropSnowPine, new Vector3(169.0f, 0f, 0f), Vector3.one * 1.5f, Sorting2DHelper.BandProps, -5);
            L2.SpawnDecor(worldRoot.transform, "Arena_PineR", cat?.PropSnowPine, new Vector3(198.0f, 0f, 0f), Vector3.one * 1.5f, Sorting2DHelper.BandProps, -5);
            L2.SpawnDecor(worldRoot.transform, "Arena_Cliff", cat?.PropSnowCliffSupport, new Vector3(183.0f, 0f, 0f), new Vector3(1.6f, 1.2f, 1f), Sorting2DHelper.BandProps, -8);

            var bossPrefab = CreateYetiPrefab(cat);
            var bossGo = L2.InstantiateAt(bossPrefab, worldRoot.transform, "Yeti_Boss", new Vector3(188.0f, 0f, 0f));
            var boss = bossGo.GetComponent<YetiBoss2D>();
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
            trig.BossMusicTag = "boss_yeti";
            trig.PostBossMusicTag = "snow";
            trig.LevelNumber = 4;

            L2.SpawnDecor(worldRoot.transform, "FrozenPillar_R", cat?.PropFrozenPillar, new Vector3(201.8f, 0f, 0f), Vector3.one * 1.35f, Sorting2DHelper.BandProps);

            var exitGo = new GameObject("VictoryGate", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(VictoryGate2D));
            exitGo.transform.SetParent(worldRoot.transform, false);
            exitGo.transform.position = new Vector3(207f, 0f, 0f);
            exitGo.transform.localScale = Vector3.one * 1.45f;
            int interLayer = LayerMask.NameToLayer("Interactable");
            if (interLayer >= 0) exitGo.layer = interLayer;
            if (cat != null) exitGo.GetComponent<SpriteRenderer>().sprite = cat.PropExitSign;
            exitGo.GetComponent<BoxCollider2D>().size = new Vector2(2.2f, 2.6f);
            exitGo.GetComponent<VictoryGate2D>().CustomPromptKey = "prompt_victory_l4";
            Sorting2DHelper.ApplyHierarchyOrder(exitGo.transform, Sorting2DHelper.BandInteractables);
        }

        static void BuildIceGrotto(Transform parent, SpriteCatalog cat, GameObject goblinPrefab)
        {
            var caveRoot = new GameObject("IceGrottoPocket");
            caveRoot.transform.SetParent(parent, false);
            Sprite bgTile = cat != null && cat.TileIceCaveWall != null ? cat.TileIceCaveWall : cat?.TileIceCaveRock;
            for (int x = 234; x <= 296; x += 2)
                for (int y = -1; y <= 11; y += 2)
                {
                    var sr = L2.SpawnDecor(caveRoot.transform, $"GrottoBg_{x}_{y}", bgTile, new Vector3(x, y, 0f), Vector3.one, Sorting2DHelper.BandCaveBg);
                    if (sr != null) { sr.flipX = ((x / 2 + y / 2) % 2) == 0; sr.flipY = ((x / 2) % 3) == 0; }
                }
            L2.CreateTerrainSegment(caveRoot.transform, "GrottoFloor", 234f, 296f, 0f, 3f, cat?.TileIceCaveRock, cat?.TileSnowSubRock);
            L2.CreateTerrainSegment(caveRoot.transform, "GrottoCeiling", 234f, 296f, 11.2f, 2f, cat?.TileIceCaveRock, cat?.TileIceCaveWall);
            L2.CreateSolidWall(caveRoot.transform, "GrottoWallL", 236.5f, 5f, 2f, 12f);
            L2.CreateSolidWall(caveRoot.transform, "GrottoWallR", 293.5f, 5f, 2f, 12f);

            for (int x = 240; x <= 290; x += 7)
                L2.SpawnDecor(caveRoot.transform, $"CeilingIcicles_{x}", cat?.PropIcicleCluster, new Vector3(x, 10.45f, 0f), Vector3.one * 1.4f, Sorting2DHelper.BandProps, 0);
            int[] crystals = { 246, 253, 262, 277, 289 };
            foreach (int x in crystals)
                L2.SpawnDecor(caveRoot.transform, $"GrottoCrystal_{x}", cat?.PropIceCrystal, new Vector3(x, x == 289 ? 4.2f : 0f, 0f), Vector3.one * 1.4f, Sorting2DHelper.BandProps, 1);

            CreateIceCavePortal(caveRoot.transform, "GrottoExitPortal", new Vector3(240.5f, 0f, 0f),
                new Vector3(134.5f, 1.2f, 0f), false, new Vector4(7.5f, 204f, 3.45f, 12.5f), cat?.PropIceArch);

            var skelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Enemy_Skeleton.prefab");
            L2.CreateResourceNode(caveRoot.transform, "GrottoCoal_1", new Vector3(249.5f, 0f, 0f), cat?.PropOreCoal, ResourceType.Coal, 3, false);
            if (skelPrefab != null) L2.InstantiateAt(skelPrefab, caveRoot.transform, "GrottoSkeleton_1", new Vector3(256.0f, 0f, 0f));
            L2.CreateOneWayPlatform(caveRoot.transform, "GrottoPlat_A", 264.0f, 2.25f, 3.8f, cat?.TileIcePlatform);
            L2.CreateOneWayPlatform(caveRoot.transform, "GrottoPlat_B", 269.0f, 3.55f, 3.8f, cat?.TileIcePlatform);
            L2.CreateOneWayPlatform(caveRoot.transform, "GrottoUpperLedge", 281.5f, 4.2f, 17.0f, cat?.TileIcePlatform);
            if (goblinPrefab != null) L2.InstantiateAt(goblinPrefab, caveRoot.transform, "GrottoGoblin", new Vector3(278.5f, 4.55f, 0f));
            L2.CreateResourceNode(caveRoot.transform, "GrottoGold_1", new Vector3(285.5f, 4.2f, 0f), cat?.PropOreGold, ResourceType.Gold, 60, false);
            Pickup2D.Spawn(new Vector3(288.5f, 5.1f, 0f), ResourceType.Potion, 1);
            L2.CreateResourceNode(caveRoot.transform, "GrottoStone", new Vector3(283.0f, 0f, 0f), cat?.PropIceCrystal, ResourceType.Stone, 4, false);
        }

        static void CreateIceCavePortal(Transform parent, string name, Vector3 pos, Vector3 dest, bool enters, Vector4 bounds, Sprite sp)
        {
            L2.CreateSwampCavePortal(parent, name, pos, dest, enters, bounds, sp);
            var go = parent.Find(name);
            if (go == null) return;
            var portal = go.GetComponent<CavePortal2D>();
            portal.ReturnMusicTag = "snow";
            portal.CaveBannerKey = "banner_ice_cave";
            portal.ReturnBannerKey = "banner_level4";
            portal.ReturnToSwampAtmosphere = false;
            portal.ReturnToDesertAtmosphere = false;
            portal.ReturnToSnowAtmosphere = true;
            portal.ExitPromptKey = "prompt_ice_cave_exit";
        }

        // ---------------------------------------------------------------- Hazards
        static void CreateIceFloorZone(Transform parent, string name, float xStart, float xEnd, float topY)
        {
            var go = new GameObject(name, typeof(BoxCollider2D), typeof(IceFloorZone2D));
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3((xStart + xEnd) * 0.5f, topY + 0.9f, 0f);
            var col = go.GetComponent<BoxCollider2D>();
            col.size = new Vector2(xEnd - xStart, 1.8f);
            col.isTrigger = true;
            go.GetComponent<IceFloorZone2D>().Traction = 0.12f;
        }

        static void CreateIcicle(Transform parent, string name, Vector3 hangPos, float groundY, SpriteCatalog cat)
        {
            if (cat == null || cat.PropIcicle == null) return;
            var go = new GameObject(name, typeof(SpriteRenderer), typeof(IcicleHazard2D));
            go.transform.SetParent(parent, false);
            // sprite pivot is bottom-centre (tip): place the tip just under the ledge
            go.transform.position = hangPos - new Vector3(0f, 1.3f, 0f);
            go.transform.localScale = Vector3.one * 1.05f;
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = cat.PropIcicle;
            Sorting2DHelper.ApplyOrder(sr, Sorting2DHelper.BandProps, 4);
            var ic = go.GetComponent<IcicleHazard2D>();
            ic.GroundY = groundY;
            ic.TriggerDepth = hangPos.y - groundY + 1f;
        }

        static void CreateIceSpikePit(Transform parent, string name, float xStart, float xEnd, float topY, Vector3 safeRespawn, SpriteCatalog cat)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);
            if (cat != null && cat.VfxIceShockwave != null)
                for (float x = xStart + 0.6f; x < xEnd; x += 1.35f)
                {
                    var sr = L2.SpawnDecor(root.transform, $"IceSpikes_{x:F1}", cat.VfxIceShockwave, new Vector3(x, topY + 0.55f, 0f), Vector3.one * 1.2f, Sorting2DHelper.BandProps, 2);
                }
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

        // ---------------------------------------------------------------- Decor
        static bool TryGetSafeDecorGroundY(float x, out float topY)
        {
            foreach (var ex in DecorExclusionXs)
                if (Mathf.Abs(x - ex) < 2.25f) { topY = 0f; return false; }
            foreach (var s in MountainSegments)
                if (!s.IsIce && x >= s.XStart + 0.9f && x <= s.XEnd - 0.9f) { topY = s.TopY; return true; }
            topY = 0f;
            return false;
        }

        static void PopulateSnowDecor(Transform parent, SpriteCatalog cat)
        {
            if (cat == null) return;
            var decRoot = new GameObject("SnowEnvironmentProps");
            decRoot.transform.SetParent(parent, false);
            float[] pineXs = { -2.0f, 27.0f, 41.0f, 47.5f, 60.0f, 99.5f, 107.0f, 121.0f, 139.0f, 147.5f, 160.0f, 205.0f };
            for (int i = 0; i < pineXs.Length; i++)
            {
                if (!TryGetSafeDecorGroundY(pineXs[i], out float ty)) continue;
                var sp = (i % 3 == 1) ? cat.PropSnowPineSmall : cat.PropSnowPine;
                L2.SpawnDecor(decRoot.transform, $"SnowPine_{i}", sp, new Vector3(pineXs[i], ty, 0f), Vector3.one * (1.25f + (i % 2) * 0.2f), Sorting2DHelper.BandProps, -3);
            }
            for (int x = 25; x <= 209; x += 5)
            {
                if (!TryGetSafeDecorGroundY(x, out float ty)) continue;
                int mod = x % 4;
                if (mod == 0) L2.SpawnDecor(decRoot.transform, $"SnowRock_{x}", cat.PropSnowRock, new Vector3(x, ty, 0f), Vector3.one * 1.05f, Sorting2DHelper.BandProps, 1);
                else if (mod == 1 && x % 3 == 0) L2.SpawnDecor(decRoot.transform, $"FrozenLog_{x}", cat.PropFrozenLog, new Vector3(x, ty, 0f), Vector3.one, Sorting2DHelper.BandProps, 1);
                else if (mod == 2 && x % 3 == 1) L2.SpawnDecor(decRoot.transform, $"IceCrystal_{x}", cat.PropIceCrystal, new Vector3(x, ty, 0f), Vector3.one * 0.9f, Sorting2DHelper.BandProps, 1);
            }
        }

        // ---------------------------------------------------------------- Prefabs
        static GameObject CreateSnowWolfPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Enemy_SnowWolf");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            go.transform.localScale = Vector3.one * 1.15f;
            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.SnowWolfIdle != null && cat.SnowWolfIdle.Length > 0) sr.sprite = cat.SnowWolfIdle[0];
            var col = go.AddComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 0.65f);
            col.size = new Vector2(1.5f, 1.25f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<WildWolfEnemy2D>().SnowVariant = true;
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Enemy_SnowWolf.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject CreateIceGoblinPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Enemy_IceGoblin");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            go.transform.localScale = Vector3.one * 1.1f;
            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.IceGoblinIdle != null && cat.IceGoblinIdle.Length > 0) sr.sprite = cat.IceGoblinIdle[0];
            var col = go.AddComponent<CapsuleCollider2D>();
            col.offset = new Vector2(0f, 0.8f);
            col.size = new Vector2(0.85f, 1.6f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<IceGoblinEnemy2D>();
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Enemy_IceGoblin.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject CreateYetiPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Boss_Yeti");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.YetiIdle != null && cat.YetiIdle.Length > 0) sr.sprite = cat.YetiIdle[0];
            var col = go.AddComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 2.2f);
            col.size = new Vector2(2.8f, 4.2f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<YetiBoss2D>();
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Boss_Yeti.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }
    }
}
