using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using NeneshAdventure.Animation;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.Enemies;
using NeneshAdventure.Player;
using NeneshAdventure.World;

namespace NeneshAdventure.Editor
{
    /// <summary>
    /// Builds Level 2: El Pantano (Assets/Scenes/L2_Pantano.unity) applying all L1 polish standards:
    /// Aldea 1 Safe Hub (Blacksmith upgrades + Merchant Potion shop + Chef), Swamp Mud Sink status effect,
    /// Giant Swamp Frogs (tongue yank + Gold steal & refund), Double-Jump/Dash lily-pad gorges,
    /// natural mossy 2-tier Swamp Cavern, Living Twilight Marsh Parallax, and Boss Rey Rana Temple Arena.
    /// </summary>
    public static class L2PantanoSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/L2_Pantano.unity";

        struct TerrainSeg
        {
            public float XStart;
            public float XEnd;
            public float TopY;
            public bool IsMud;
        }

        static readonly TerrainSeg[] SwampSegments =
        {
            // Zone 0: Aldea 1 Safe Hub (dry village cobblestone)
            new TerrainSeg { XStart = -8f,   XEnd = 24f,   TopY = 0.0f, IsMud = false },
            // Zone 1: Sinking Marsh Flats (bog mud!)
            new TerrainSeg { XStart = 24f,   XEnd = 66f,   TopY = 0.0f, IsMud = true  },
            // Zone 2: Marsh Island Checkpoint 1 (dry cobble) -> short mud strip
            new TerrainSeg { XStart = 88f,   XEnd = 100f,  TopY = 2.0f, IsMud = false },
            new TerrainSeg { XStart = 100f,  XEnd = 108f,  TopY = 2.0f, IsMud = true  },
            // Zone 3: Cypress Hollow & Cave Outcrop
            new TerrainSeg { XStart = 108f,  XEnd = 132f,  TopY = 0.0f, IsMud = true  },
            new TerrainSeg { XStart = 132f,  XEnd = 141f,  TopY = 0.0f, IsMud = false },
            new TerrainSeg { XStart = 141f,  XEnd = 148f,  TopY = 0.8f, IsMud = true  },
            // Zone 4: Pre-Boss Causeway (dry stone)
            new TerrainSeg { XStart = 148f,  XEnd = 166f,  TopY = 0.0f, IsMud = false },
            // Zone 5: Rey Rana Marsh Arena (mud floor + elevated dry lily-pad/timber platforms!) + dry exit
            new TerrainSeg { XStart = 166f,  XEnd = 200f,  TopY = 0.0f, IsMud = true  },
            new TerrainSeg { XStart = 200f,  XEnd = 214f,  TopY = 0.0f, IsMud = false },
        };

        static readonly float[] DecorExclusionXs =
        {
            3.5f, 7.5f, 11.2f, 15.6f, 19.8f, 24.0f, 31.0f, 43.5f, 49.0f, 54.0f, 64.5f,
            89.5f, 95.5f, 102.0f, 117.0f, 128.0f, 136.5f, 141.0f,
            151.0f, 154.0f, 159.5f, 163.5f, 166.0f, 195.5f, 200.0f, 207.0f
        };

        [MenuItem("Nenesh/Build L2_Pantano Scene")]
        public static void BuildL2PantanoScene()
        {
            UiStyleFactory.EnsureTmpEssentials();
            Physics2DLayerSetup.ApplyLayersAndMatrix();
            EnsureDirs();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cat = SpriteCatalogBuilder.BuildCatalog();

            var mgrGo = new GameObject("L2LevelManager");
            var lvlMgr = mgrGo.AddComponent<L1LevelManager>();
            lvlMgr.LevelNumber = 2;
            lvlMgr.CurrentSceneName = "L2_Pantano";
            lvlMgr.CurrentTitleKey = "biome_2_name";
            lvlMgr.NextSceneName = "L3_Desierto";
            lvlMgr.NextSceneTitleKey = "biome_3_name";
            lvlMgr.NextLevelLabelKey = "victory_next_l3";
            lvlMgr.AmbientMusicTag = "swamp";
            lvlMgr.UseSwampAtmosphere = true;
            lvlMgr.ZoneBannerKey = "banner_level2";
            lvlMgr.BossNameKey = "boss2_name";
            lvlMgr.BossSplashSubKey = "boss2_splash_sub";
            lvlMgr.DefeatTitleKey = "defeat_title_l2";
            lvlMgr.VictoryTitleKey = "victory_title_l2";
            lvlMgr.VictoryStatsKey = "victory_stats_l2";
            lvlMgr.VictoryReplayKey = "victory_replay_l2";
            lvlMgr.DefaultSpawnPosition = new Vector3(3.5f, 1.2f, 0f);
            lvlMgr.MainForestCamBounds = new Vector4(7.5f, 204f, 3.45f, 12.5f);

            var vfxGo = new GameObject("WorldVfxPool", typeof(WorldVfxPool2D));
            vfxGo.GetComponent<WorldVfxPool2D>().SetBiomeAtmosphere(BiomeVfxMode.Swamp);

            var playerGo = SpawnPlayerWithSwampStatus(cat);

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow2D));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(7.5f, 3.45f, -10f);
            var cam = camGo.GetComponent<Camera>();
            cam.backgroundColor = new Color(0.07f, 0.09f, 0.16f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            Sorting2DHelper.ConfigureOrthographicCamera(cam);
            var camFollow = camGo.GetComponent<CameraFollow2D>();
            camFollow.Target = playerGo.transform;
            camFollow.DefaultOrthoSize = 5.2f;
            camFollow.MinX = 7.5f;
            camFollow.MaxX = 204f;
            camFollow.MinY = 3.45f;
            camFollow.MaxY = 12.5f;

            BuildSwampParallaxBackdrop(cat);
            BuildSwampWorldLayout(cat);
            L1BosqueSceneBuilder.BuildGameplayUi(cat);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[L2PantanoSceneBuilder] Built L2_Pantano at " + ScenePath);
        }

        static void EnsureDirs()
        {
            string[] dirs = { "Assets/Prefabs", "Assets/Prefabs/Enemies", "Assets/Prefabs/Environment" };
            foreach (var d in dirs)
            {
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            }
        }

        static GameObject SpawnPlayerWithSwampStatus(SpriteCatalog cat)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Nenesh_Player.prefab");
            GameObject go;
            if (prefab != null)
            {
                go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            }
            else
            {
                go = new GameObject("Nenesh_Player");
                go.tag = "Player";
                int pLayer = LayerMask.NameToLayer("Player");
                if (pLayer >= 0) go.layer = pLayer;
                var sr = go.AddComponent<SpriteRenderer>();
                if (cat != null && cat.NeneshIdle != null && cat.NeneshIdle.Length > 0) sr.sprite = cat.NeneshIdle[0];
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
            }
            go.transform.position = new Vector3(3.5f, 1.2f, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandPlayer));
            if (go.GetComponent<SwampSinkStatus2D>() == null)
                go.AddComponent<SwampSinkStatus2D>();
            Sorting2DHelper.ApplyHierarchyOrder(go.transform, Sorting2DHelper.BandPlayer);
            return go;
        }

        static void BuildSwampParallaxBackdrop(SpriteCatalog cat)
        {
            if (cat == null) return;
            var bgRoot = new GameObject("ParallaxBackdrop");

            var skyLayer = new GameObject("SkyLayer", typeof(ParallaxLayer2D));
            skyLayer.transform.SetParent(bgRoot.transform, false);
            skyLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.88f;
            for (int x = -20; x <= 240; x += 22)
                SpawnDecor(skyLayer.transform, $"SwampSky_{x}", cat.BgSwampSky, new Vector3(x, 5.2f, 0f), new Vector3(2.3f, 2.7f, 1f), Sorting2DHelper.BandSky);

            // Drifting twilight marsh mist clouds
            for (int i = 0; i < 16; i++)
            {
                var mistSr = SpawnDecor(skyLayer.transform, $"SwampMist_{i}", cat.BgSwampMistCloud,
                    new Vector3(-22f + i * 16.5f, 5.4f + (i % 3) * 0.95f, 0f),
                    new Vector3(1.5f + (i % 2) * 0.35f, 1.25f, 1f), Sorting2DHelper.BandSky, 2);
                if (mistSr != null)
                {
                    var drift = mistSr.gameObject.AddComponent<CloudDrift2D>();
                    drift.Speed = 0.38f + (i % 3) * 0.14f;
                    drift.MinX = -28f;
                    drift.MaxX = 248f;
                }
            }

            var farLayer = new GameObject("FarSwampTrees", typeof(ParallaxLayer2D));
            farLayer.transform.SetParent(bgRoot.transform, false);
            farLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.56f;
            for (int x = -18; x <= 230; x += 19)
                SpawnDecor(farLayer.transform, $"FarCypress_{x}", cat.BgSwampTreesFar, new Vector3(x, 3.2f, 0f), new Vector3(2.0f, 2.15f, 1f), Sorting2DHelper.BandFarBg, 0);

            var midLayer = new GameObject("MidSwampWillows", typeof(ParallaxLayer2D));
            midLayer.transform.SetParent(bgRoot.transform, false);
            midLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.30f;
            for (int x = -16; x <= 228; x += 17)
            {
                var trSr = SpawnDecor(midLayer.transform, $"MidWillow_{x}", cat.BgSwampTreesMid, new Vector3(x, 2.9f, 0f), new Vector3(1.85f, 2.0f, 1f), Sorting2DHelper.BandMidBg);
                if (trSr != null)
                {
                    var sw = trSr.gameObject.AddComponent<WindSway2D>();
                    sw.AngleAmplitude = 1.0f;
                    sw.Frequency = 0.9f;
                    sw.PhaseOffset = x * 0.22f;
                }
                if (x % 34 == 0)
                {
                    var shSr = SpawnDecor(midLayer.transform, $"SwampShafts_{x}", cat.BgSwampLightShafts, new Vector3(x + 4f, 4.4f, 0f), new Vector3(2.2f, 2.2f, 1f), Sorting2DHelper.BandMidBg, 4);
                    if (shSr != null)
                        shSr.gameObject.AddComponent<SunbeamShimmer2D>().PhaseOffset = x * 0.2f;
                }
            }

            var fgLayer = new GameObject("ForegroundSwampReeds", typeof(ParallaxLayer2D));
            fgLayer.transform.SetParent(bgRoot.transform, false);
            fgLayer.GetComponent<ParallaxLayer2D>().FactorX = -0.14f;
            for (int x = -12; x <= 220; x += 16)
            {
                var fgSr = SpawnDecor(fgLayer.transform, $"FgReeds_{x}", cat.FgSwampReeds, new Vector3(x, -1.15f, 0f), new Vector3(1.6f, 1.25f, 1f), Sorting2DHelper.BandForeground);
                if (fgSr != null)
                {
                    var sw = fgSr.gameObject.AddComponent<WindSway2D>();
                    sw.AngleAmplitude = 2.1f;
                    sw.Frequency = 1.4f;
                    sw.PhaseOffset = x * 0.31f;
                }
            }
        }

        static void BuildSwampWorldLayout(SpriteCatalog cat)
        {
            var worldRoot = new GameObject("SwampWorld");

            for (int i = 0; i < SwampSegments.Length; i++)
            {
                var seg = SwampSegments[i];
                Sprite topTile = seg.IsMud ? cat?.TileSwampMudGround : cat?.TileSwampStoneGround;
                CreateTerrainSegment(worldRoot.transform, $"SwampSeg_{i}", seg.XStart, seg.XEnd, seg.TopY, 8.0f, topTile, cat?.TileSwampSubMud);
                if (!seg.IsMud)
                    CreateSafeZoneTrigger(worldRoot.transform, $"SafeZone_{i}", seg.XStart, seg.XEnd, seg.TopY);
            }

            CreateSolidWall(worldRoot.transform, "LeftBoundary", -6f, 6f, 2f, 16f);
            CreateSolidWall(worldRoot.transform, "RightBoundary", 212f, 6f, 2f, 16f);

            // Zone 2: Wide Bubbling Bog Gorge (X=66..88) requiring Double-Jump + Dash over Lily Pads
            CreateTerrainSegment(worldRoot.transform, "BogGorge_Bed", 65.5f, 88.5f, -0.75f, 5.0f, cat?.TileSwampMudGround, cat?.TileSwampSubMud);
            CreateBogBubblePit(worldRoot.transform, "BogGorge_Bubbles", 66.2f, 87.8f, -0.80f, new Vector3(63.2f, 1.2f, 0f), cat);

            PopulateSwampDecor(worldRoot.transform, cat);

            var frogPrefab = CreateSwampFrogPrefab(cat);
            var raiderPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Enemy_Raider.prefab");
            var archerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Enemy_Archer.prefab");
            var cpPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Environment/Campfire_Checkpoint.prefab");

            // ZONE 0 (X=-8..24) — Aldea 1 Safe Hub (Dry Cobble, Forge Blacksmith, Potion Merchant, Chef)
            SpawnDecor(worldRoot.transform, "VillageSignStart", cat?.PropSwampSignpost, new Vector3(5.2f, 0f, 0f), Vector3.one * 1.15f, Sorting2DHelper.BandProps, 1);
            var cpStart = InstantiateAt(cpPrefab, worldRoot.transform, "L2_VillageCampfire", new Vector3(7.5f, 0f, 0f));
            cpStart.GetComponent<Checkpoint2D>().CheckpointId = "L2_Aldea1";
            SpawnNpc(worldRoot.transform, "CampNpc_Blacksmith", NpcKind.Blacksmith, new Vector3(11.2f, 0f, 0f), true);
            SpawnNpc(worldRoot.transform, "CampNpc_Merchant", NpcKind.Merchant, new Vector3(15.6f, 0f, 0f), false);
            SpawnNpc(worldRoot.transform, "CampNpc_Chef", NpcKind.Chef, new Vector3(19.8f, 0f, 0f), false);
            CreateLanternPost(worldRoot.transform, "Lantern_AldeaL", new Vector3(1.8f, 0f, 0f), cat);
            CreateLanternPost(worldRoot.transform, "Lantern_AldeaR", new Vector3(22.2f, 0f, 0f), cat);
            SpawnFauna(worldRoot.transform, "SwampFish_0", FaunaKind.Fish, new Vector3(28.5f, -0.32f, 0f), 2.4f);

            // ZONE 1 (X=24..66) — Sinking Mud Flats & Dry Boardwalk Perches
            CreateOneWayPlatform(worldRoot.transform, "Boardwalk_Z1_A", 31.0f, 2.35f, 6.2f, cat?.TileSwampBoardwalk);
            Pickup2D.Spawn(new Vector3(31.0f, 3.1f, 0f), ResourceType.Gold, 15);
            InstantiateAt(frogPrefab, worldRoot.transform, "SwampFrog_1", new Vector3(43.5f, 0f, 0f));
            CreateOneWayPlatform(worldRoot.transform, "LilyPad_Z1_High", 49.0f, 4.35f, 4.6f, cat?.TileLilyPadPlatform);
            Pickup2D.Spawn(new Vector3(48.3f, 5.1f, 0f), ResourceType.Gold, 25);
            Pickup2D.Spawn(new Vector3(49.7f, 5.1f, 0f), ResourceType.Coal, 2);
            if (raiderPrefab != null) InstantiateAt(raiderPrefab, worldRoot.transform, "Raider_Swamp_1", new Vector3(54.0f, 0f, 0f));
            CreateResourceNode(worldRoot.transform, "Wood_Z1", new Vector3(59.0f, 0f, 0f), cat?.PropWoodLog, ResourceType.Wood, 3, true);
            SpawnFauna(worldRoot.transform, "SwampFish_1", FaunaKind.Fish, new Vector3(69.5f, -0.35f, 0f), 2.8f);

            // ZONE 2 (X=66..108) — Bubbling Bog Gorge (Lily-pad Dash + Double-Jump) & Island CP1
            CreateOneWayPlatform(worldRoot.transform, "LilyPad_Gorge_1", 70.5f, 2.0f, 4.6f, cat?.TileLilyPadPlatform);
            CreateOneWayPlatform(worldRoot.transform, "LilyPad_Gorge_2", 77.0f, 3.7f, 4.8f, cat?.TileLilyPadPlatform);
            CreateOneWayPlatform(worldRoot.transform, "LilyPad_Gorge_3", 83.2f, 2.6f, 4.6f, cat?.TileLilyPadPlatform);
            CreateOneWayPlatform(worldRoot.transform, "LilyPad_Gorge_Secret", 77.0f, 6.25f, 4.2f, cat?.TileLilyPadPlatform);
            Pickup2D.Spawn(new Vector3(76.3f, 7.0f, 0f), ResourceType.Gold, 30);
            Pickup2D.Spawn(new Vector3(77.7f, 7.0f, 0f), ResourceType.Potion, 1);

            if (archerPrefab != null) InstantiateAt(archerPrefab, worldRoot.transform, "Archer_Swamp_1", new Vector3(89.5f, 2.0f, 0f));
            CreateLanternPost(worldRoot.transform, "Lantern_CP1", new Vector3(93.2f, 2.0f, 0f), cat);
            var cp1 = InstantiateAt(cpPrefab, worldRoot.transform, "L2_CP1_MarshIsland", new Vector3(95.5f, 2.0f, 0f));
            cp1.GetComponent<Checkpoint2D>().CheckpointId = "L2_CP1";
            InstantiateAt(frogPrefab, worldRoot.transform, "SwampFrog_2", new Vector3(102.0f, 2.0f, 0f));

            // ZONE 3 (X=108..148) — Cypress Hollow & Flooded Mossy Swamp Cave Mouth
            InstantiateAt(frogPrefab, worldRoot.transform, "SwampFrog_3", new Vector3(117.0f, 0f, 0f));
            CreateOneWayPlatform(worldRoot.transform, "Boardwalk_Z3", 122.0f, 2.85f, 5.2f, cat?.TileSwampBoardwalk);
            Pickup2D.Spawn(new Vector3(122.0f, 3.6f, 0f), ResourceType.Leather, 2);
            if (raiderPrefab != null) InstantiateAt(raiderPrefab, worldRoot.transform, "Raider_Swamp_2", new Vector3(128.0f, 0f, 0f));
            CreateResourceNode(worldRoot.transform, "Stone_Z3", new Vector3(132.8f, 0f, 0f), cat?.PropOreCoal, ResourceType.Stone, 3, false);

            SpawnDecor(worldRoot.transform, "SwampCaveMound", cat?.PropSwampCliffSupport, new Vector3(136.5f, 0f, 0f), new Vector3(2.15f, 0.86f, 1f), Sorting2DHelper.BandProps, -2);
            CreateSwampCavePortal(worldRoot.transform, "SwampCaveEntrance", new Vector3(136.5f, 0f, 0f),
                new Vector3(242.5f, 1.2f, 0f), true, new Vector4(243f, 288f, 3.65f, 7.6f), cat?.PropSwampArch);

            InstantiateAt(frogPrefab, worldRoot.transform, "SwampFrog_4", new Vector3(144.5f, 0.8f, 0f));

            BuildSwampCavePocket(worldRoot.transform, cat);

            // ZONE 4 (X=148..166) — Pre-Boss Stone Causeway
            CreateLanternPost(worldRoot.transform, "Lantern_PreBoss", new Vector3(151.0f, 0f, 0f), cat);
            var cp2 = InstantiateAt(cpPrefab, worldRoot.transform, "L2_CP2_PreBoss", new Vector3(154.0f, 0f, 0f));
            cp2.GetComponent<Checkpoint2D>().CheckpointId = "L2_CP2_PreBoss";
            Pickup2D.Spawn(new Vector3(156.8f, 0.9f, 0f), ResourceType.CookedMeat, 1);
            Pickup2D.Spawn(new Vector3(158.1f, 0.9f, 0f), ResourceType.Potion, 1);
            SpawnDecor(worldRoot.transform, "SwampTotem_L", cat?.PropSwampTotem, new Vector3(163.5f, 0f, 0f), Vector3.one * 1.35f, Sorting2DHelper.BandProps);

            // ZONE 5 (X=166..214) — Rey Rana Marsh Temple Arena
            CreateOneWayPlatform(worldRoot.transform, "BossArena_LilyL", 173.5f, 2.55f, 4.8f, cat?.TileLilyPadPlatform);
            CreateOneWayPlatform(worldRoot.transform, "BossArena_BoardMid", 183.0f, 3.65f, 5.2f, cat?.TileSwampBoardwalk);
            CreateOneWayPlatform(worldRoot.transform, "BossArena_LilyR", 191.5f, 2.55f, 4.6f, cat?.TileLilyPadPlatform);

            SpawnDecor(worldRoot.transform, "BossTempleCliff", cat?.PropSwampCliffSupport, new Vector3(195.5f, 0f, 0f), new Vector3(1.85f, 1.02f, 1f), Sorting2DHelper.BandProps, -1);
            CreateOneWayPlatform(worldRoot.transform, "BossTempleLedge", 195.5f, 4.9f, 5.2f, cat?.TileSwampBoardwalk);

            var frogBossPrefab = CreateFrogKingPrefab(cat);
            var bossGo = InstantiateAt(frogBossPrefab, worldRoot.transform, "FrogKing_Boss", new Vector3(195.5f, 5.2f, 0f));
            var boss = bossGo.GetComponent<FrogKingBoss2D>();
            boss.ArenaMinX = 169.0f;
            boss.ArenaMaxX = 197.5f;

            var leftGate = CreateBossGate(worldRoot.transform, "BossGate_Left", new Vector3(166f, 0f, 0f), cat?.PropBossGate);
            var rightGate = CreateBossGate(worldRoot.transform, "BossGate_Right", new Vector3(200f, 0f, 0f), cat?.PropBossGate);

            var triggerGo = new GameObject("BossArenaTrigger", typeof(BoxCollider2D), typeof(BossArenaTrigger2D));
            triggerGo.transform.SetParent(worldRoot.transform, false);
            triggerGo.transform.position = new Vector3(170.5f, 2.5f, 0f);
            triggerGo.GetComponent<BoxCollider2D>().size = new Vector2(3f, 7f);
            var trig = triggerGo.GetComponent<BossArenaTrigger2D>();
            trig.Boss = boss;
            trig.LeftGate = leftGate;
            trig.RightGate = rightGate;
            trig.ArenaLandingPos = new Vector3(187.5f, 0f, 0f);
            trig.ArenaCameraCenter = new Vector2(183f, 4.4f);
            trig.ArenaOrthoSize = 6.3f;
            trig.ArenaFloorY = 0f;
            trig.BossMusicTag = "boss_frog";
            trig.PostBossMusicTag = "swamp";
            trig.LevelNumber = 2;

            SpawnDecor(worldRoot.transform, "SwampTotem_R", cat?.PropSwampTotem, new Vector3(201.8f, 0f, 0f), Vector3.one * 1.35f, Sorting2DHelper.BandProps);

            var exitGo = new GameObject("VictoryGate", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(VictoryGate2D));
            exitGo.transform.SetParent(worldRoot.transform, false);
            exitGo.transform.position = new Vector3(207f, 0f, 0f);
            exitGo.transform.localScale = Vector3.one * 1.45f;
            int interLayer = LayerMask.NameToLayer("Interactable");
            if (interLayer >= 0) exitGo.layer = interLayer;
            if (cat != null) exitGo.GetComponent<SpriteRenderer>().sprite = cat.PropExitSign;
            exitGo.GetComponent<BoxCollider2D>().size = new Vector2(2.2f, 2.6f);
            exitGo.GetComponent<VictoryGate2D>().CustomPromptKey = "prompt_victory_l2";
            Sorting2DHelper.ApplyHierarchyOrder(exitGo.transform, Sorting2DHelper.BandInteractables);
        }

        static void BuildSwampCavePocket(Transform parent, SpriteCatalog cat)
        {
            var caveRoot = new GameObject("SwampCavePocket");
            caveRoot.transform.SetParent(parent, false);

            Sprite bgTile = cat != null && cat.TileSwampCaveWall != null ? cat.TileSwampCaveWall : cat?.TileSwampCaveRock;
            for (int x = 234; x <= 296; x += 2)
            {
                for (int y = -1; y <= 11; y += 2)
                {
                    var sr = SpawnDecor(caveRoot.transform, $"SwampCaveBg_{x}_{y}", bgTile, new Vector3(x, y, 0f), Vector3.one, Sorting2DHelper.BandCaveBg);
                    if (sr != null)
                    {
                        sr.flipX = ((x / 2 + y / 2) % 2) == 0;
                        sr.flipY = ((x / 2) % 3) == 0;
                    }
                }
            }

            CreateTerrainSegment(caveRoot.transform, "SwampCaveFloor", 234f, 296f, 0.0f, 3.0f, cat?.TileSwampCaveRock, cat?.TileSwampCaveWall);
            CreateTerrainSegment(caveRoot.transform, "SwampCaveCeiling", 234f, 296f, 11.2f, 2.0f, cat?.TileSwampCaveRock, cat?.TileSwampCaveWall);
            CreateSolidWall(caveRoot.transform, "SwampCaveWallL", 236.5f, 5f, 2f, 12f);
            CreateSolidWall(caveRoot.transform, "SwampCaveWallR", 293.5f, 5f, 2f, 12f);
            CreateSafeZoneTrigger(caveRoot.transform, "SafeZone_SwampCave", 234f, 296f, 0.0f);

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
                        anim.GlowBaseColor = new Color(0.45f, 0.96f, 0.68f, 0.52f);
                        Sorting2DHelper.ApplyOrder(gSr, Sorting2DHelper.BandProps, 0);
                    }
                }
            }

            // Hanging Stalactites: BottomCenter pivot -> positioned strictly beneath ceiling (9.2u)
            for (int x = 242; x <= 290; x += 6)
            {
                float s = 1.05f + ((x % 3) * 0.16f);
                SpawnDecor(caveRoot.transform, $"Stalactite_{x}", cat?.PropStalactite, new Vector3(x, 9.28f - 1.75f * s, 0f), Vector3.one * s, Sorting2DHelper.BandProps, 0);
            }

            SpawnDecor(caveRoot.transform, "CaveShrooms_1", cat?.PropSwampShrooms, new Vector3(250.5f, 0f, 0f), Vector3.one * 1.3f, Sorting2DHelper.BandProps, 1);
            SpawnDecor(caveRoot.transform, "CaveCrystal_1", cat?.PropCrystalCluster, new Vector3(253.0f, 0f, 0f), Vector3.one * 1.3f, Sorting2DHelper.BandProps, 1);
            SpawnDecor(caveRoot.transform, "CaveCrystal_2", cat?.PropCrystalCluster, new Vector3(289.0f, 4.2f, 0f), Vector3.one * 1.35f, Sorting2DHelper.BandProps, 1);

            CreateSwampCavePortal(caveRoot.transform, "SwampCaveExitPortal", new Vector3(240.5f, 0f, 0f),
                new Vector3(136.5f, 1.2f, 0f), false, new Vector4(7.5f, 204f, 3.45f, 12.5f), cat?.PropSwampArch);

            var skelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Enemy_Skeleton.prefab");
            CreateResourceNode(caveRoot.transform, "CaveCoal_1", new Vector3(248.5f, 0f, 0f), cat?.PropOreCoal, ResourceType.Coal, 3, false);
            if (skelPrefab != null) InstantiateAt(skelPrefab, caveRoot.transform, "SwampSkeleton_1", new Vector3(255.0f, 0f, 0f));

            CreateOneWayPlatform(caveRoot.transform, "CavePlat_A", 264.0f, 2.25f, 3.8f, cat?.TileSwampBoardwalk);
            CreateOneWayPlatform(caveRoot.transform, "CavePlat_B", 269.0f, 3.55f, 3.8f, cat?.TileSwampBoardwalk);
            CreateOneWayPlatform(caveRoot.transform, "CaveUpperLedge", 281.5f, 4.2f, 17.0f, cat?.TileSwampCaveRock);
            if (skelPrefab != null) InstantiateAt(skelPrefab, caveRoot.transform, "SwampSkeleton_2", new Vector3(278.5f, 4.55f, 0f));
            CreateResourceNode(caveRoot.transform, "CaveGold_1", new Vector3(285.5f, 4.2f, 0f), cat?.PropOreGold, ResourceType.Gold, 45, false);
            Pickup2D.Spawn(new Vector3(288.5f, 5.1f, 0f), ResourceType.Potion, 1);
            CreateResourceNode(caveRoot.transform, "CaveCoal_2", new Vector3(283.0f, 0f, 0f), cat?.PropOreCoal, ResourceType.Coal, 3, false);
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
            for (int i = 0; i < SwampSegments.Length; i++)
            {
                var s = SwampSegments[i];
                if (x >= s.XStart + 0.9f && x <= s.XEnd - 0.9f)
                {
                    topY = s.TopY;
                    return true;
                }
            }
            topY = 0f;
            return false;
        }

        static void PopulateSwampDecor(Transform parent, SpriteCatalog cat)
        {
            if (cat == null) return;
            var decRoot = new GameObject("SwampEnvironmentProps");
            decRoot.transform.SetParent(parent, false);

            float[] cypressXs = { 27.5f, 40.0f, 58.0f, 92.0f, 112.0f, 124.5f, 157.0f, 204.0f };
            for (int i = 0; i < cypressXs.Length; i++)
            {
                if (!TryGetSafeDecorGroundY(cypressXs[i], out float ty)) continue;
                var sr = SpawnDecor(decRoot.transform, $"HeroCypress_{i}", cat.PropSwampCypress, new Vector3(cypressXs[i], ty, 0f), Vector3.one * (1.28f + (i % 2) * 0.10f), Sorting2DHelper.BandProps, -2);
                if (sr != null)
                {
                    var sw = sr.gameObject.AddComponent<WindSway2D>();
                    sw.AngleAmplitude = 1.15f;
                    sw.PhaseOffset = i * 0.5f;
                }
            }

            float[] willowXs = { 34.5f, 47.0f, 62.5f, 105.0f, 121.0f, 145.0f, 178.0f };
            for (int i = 0; i < willowXs.Length; i++)
            {
                if (!TryGetSafeDecorGroundY(willowXs[i], out float ty)) continue;
                var sr = SpawnDecor(decRoot.transform, $"HeroWillow_{i}", cat.PropSwampWillow, new Vector3(willowXs[i], ty, 0f), Vector3.one * (1.26f + (i % 2) * 0.12f), Sorting2DHelper.BandProps, -3);
                if (sr != null)
                {
                    var sw = sr.gameObject.AddComponent<WindSway2D>();
                    sw.AngleAmplitude = 1.25f;
                    sw.PhaseOffset = i * 0.7f;
                }
            }

            for (int x = 25; x <= 209; x += 6)
            {
                if (!TryGetSafeDecorGroundY(x, out float ty)) continue;
                int mod = x % 3;
                if (mod == 0)
                {
                    var sr = SpawnDecor(decRoot.transform, $"Cattails_{x}", cat.PropCattails, new Vector3(x, ty, 0f), Vector3.one * 1.12f, Sorting2DHelper.BandProps, 2);
                    if (sr != null) sr.gameObject.AddComponent<WindSway2D>().AngleAmplitude = 2.0f;
                }
                else if (mod == 1)
                {
                    SpawnDecor(decRoot.transform, $"SwampShrooms_{x}", cat.PropSwampShrooms, new Vector3(x, ty, 0f), Vector3.one * 1.05f, Sorting2DHelper.BandProps, 2);
                }
                else
                {
                    SpawnDecor(decRoot.transform, $"MossyRock_{x}", cat.PropMossyRock, new Vector3(x, ty, 0f), Vector3.one * 1.05f, Sorting2DHelper.BandProps, 1);
                }
            }
        }

        static GameObject CreateSwampFrogPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Enemy_SwampFrog");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            go.transform.localScale = Vector3.one * 1.25f;

            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.SwampFrogIdle != null && cat.SwampFrogIdle.Length > 0) sr.sprite = cat.SwampFrogIdle[0];
            var col = go.AddComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 0.75f);
            col.size = new Vector2(1.45f, 1.35f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<SwampFrogEnemy2D>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Enemy_SwampFrog.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject CreateFrogKingPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Boss_FrogKing");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            go.transform.localScale = Vector3.one * 1.55f;

            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.FrogKingIdle != null && cat.FrogKingIdle.Length > 0) sr.sprite = cat.FrogKingIdle[0];
            var col = go.AddComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 1.15f);
            col.size = new Vector2(2.6f, 2.1f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<FrogKingBoss2D>();

            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Boss_FrogKing.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        internal static void CreateSafeZoneTrigger(Transform parent, string name, float xStart, float xEnd, float topY)
        {
            var go = new GameObject(name, typeof(BoxCollider2D), typeof(SwampSafeZone2D));
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3((xStart + xEnd) * 0.5f, topY + 2.5f, 0f);
            var col = go.GetComponent<BoxCollider2D>();
            col.size = new Vector2(Mathf.Max(2f, xEnd - xStart), 6.0f);
            col.isTrigger = true;
        }

        static void CreateBogBubblePit(Transform parent, string name, float xStart, float xEnd, float topY, Vector3 safeRespawn, SpriteCatalog cat)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);

            if (cat != null && cat.PropBogBubble != null && cat.PropBogBubble.Length > 0)
            {
                for (float bx = xStart + 0.9f; bx < xEnd - 0.3f; bx += 1.6f)
                {
                    var bGo = new GameObject($"BogBubble_{bx:F1}", typeof(SpriteRenderer), typeof(AnimatedProp2D));
                    bGo.transform.SetParent(root.transform, false);
                    bGo.transform.position = new Vector3(bx, topY, 0f);
                    bGo.transform.localScale = new Vector3(1.15f, 1.15f, 1f);
                    var anim = bGo.GetComponent<AnimatedProp2D>();
                    anim.Frames = cat.PropBogBubble;
                    anim.Fps = 5.5f;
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

        internal static void SpawnNpc(Transform parent, string name, NpcKind kind, Vector3 pos, bool enableForge)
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
            var npc = go.GetComponent<CampNpc2D>();
            npc.Kind = kind;
            npc.EnableVillageForge = enableForge;
        }

        internal static void CreateSwampCavePortal(Transform parent, string name, Vector3 pos, Vector3 dest, bool enters, Vector4 bounds, Sprite sp)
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
            portal.ReturnMusicTag = "swamp";
            portal.CaveBannerKey = "banner_swamp_cave";
            portal.ReturnBannerKey = "banner_level2";
            portal.ReturnToSwampAtmosphere = true;
            Sorting2DHelper.ApplyHierarchyOrder(go.transform, Sorting2DHelper.BandProps + 1);
        }

        internal static GameObject InstantiateAt(GameObject prefab, Transform parent, string name, Vector3 pos)
        {
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            inst.name = name;
            inst.transform.position = new Vector3(pos.x, pos.y, inst.transform.position.z);
            return inst;
        }

        internal static void CreateTerrainSegment(Transform parent, string name, float xStart, float xEnd, float topY, float depthBelow, Sprite tile, Sprite subTile = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            int gLayer = LayerMask.NameToLayer("Ground");
            if (gLayer >= 0) go.layer = gLayer;
            float width = xEnd - xStart;
            float cx = (xStart + xEnd) * 0.5f;
            float centerY = topY - depthBelow * 0.5f;
            go.transform.position = new Vector3(cx, centerY, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandGround));

            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(width, depthBelow);

            if (tile != null)
            {
                var topSrGo = new GameObject("TopTiles", typeof(SpriteRenderer));
                topSrGo.transform.SetParent(go.transform, false);
                topSrGo.transform.localPosition = new Vector3(0f, depthBelow * 0.5f - 1.0f, 0f);
                var sr = topSrGo.GetComponent<SpriteRenderer>();
                sr.sprite = tile;
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.size = new Vector2(width, 2.0f);
                Sorting2DHelper.ApplyOrder(sr, Sorting2DHelper.BandGround);

                if (depthBelow > 2.05f)
                {
                    var subGo = new GameObject("SubSoil", typeof(SpriteRenderer));
                    subGo.transform.SetParent(go.transform, false);
                    subGo.transform.localPosition = new Vector3(0f, -1.0f, 0f);
                    var subSr = subGo.GetComponent<SpriteRenderer>();
                    subSr.sprite = subTile != null ? subTile : tile;
                    subSr.drawMode = SpriteDrawMode.Tiled;
                    subSr.size = new Vector2(width, depthBelow - 2.0f);
                    Sorting2DHelper.ApplyOrder(subSr, Sorting2DHelper.BandGround, -2);
                }
            }
        }

        internal static void CreateOneWayPlatform(Transform parent, string name, float x, float y, float width, Sprite tile)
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

        internal static void CreateSolidWall(Transform parent, string name, float x, float y, float w, float h)
        {
            var go = new GameObject(name, typeof(BoxCollider2D));
            go.transform.SetParent(parent, false);
            int gLayer = LayerMask.NameToLayer("Ground");
            if (gLayer >= 0) go.layer = gLayer;
            go.transform.position = new Vector3(x, y, 0f);
            go.GetComponent<BoxCollider2D>().size = new Vector2(w, h);
        }

        internal static GameObject CreateBossGate(Transform parent, string name, Vector3 pos, Sprite sp)
        {
            var go = new GameObject(name, typeof(SpriteRenderer), typeof(BoxCollider2D));
            go.transform.SetParent(parent, false);
            int gLayer = LayerMask.NameToLayer("Ground");
            if (gLayer >= 0) go.layer = gLayer;
            go.transform.position = pos;
            go.transform.localScale = new Vector3(1.4f, 1.45f, 1f);
            if (sp != null) go.GetComponent<SpriteRenderer>().sprite = sp;
            var col = go.GetComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 7.5f);
            col.size = new Vector2(1.35f, 16.0f);
            Sorting2DHelper.ApplyHierarchyOrder(go.transform, Sorting2DHelper.BandProps);
            return go;
        }

        internal static void CreateResourceNode(Transform parent, string name, Vector3 pos, Sprite sp, ResourceType yield, int amount, bool isWood)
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

        internal static void CreateLanternPost(Transform parent, string name, Vector3 pos, SpriteCatalog cat)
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
                anim.GlowBaseColor = new Color(0.55f, 0.96f, 0.72f, 0.45f);
                Sorting2DHelper.ApplyOrder(gSr, Sorting2DHelper.BandProps, 1);
            }
        }

        static void SpawnFauna(Transform parent, string name, FaunaKind kind, Vector3 pos, float patrolDist)
        {
            var go = new GameObject(name, typeof(SpriteRenderer), typeof(SpriteFrameAnimator2D), typeof(AmbientFauna2D));
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * 1.0f;
            var f = go.GetComponent<AmbientFauna2D>();
            f.Kind = kind;
            f.PatrolDistance = patrolDist;
            Sorting2DHelper.ApplyHierarchyOrder(go.transform, Sorting2DHelper.BandFauna);
        }

        internal static SpriteRenderer SpawnDecor(Transform parent, string name, Sprite sp, Vector3 pos, Vector3 scale, int order, int sub = 0)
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
    }
}
