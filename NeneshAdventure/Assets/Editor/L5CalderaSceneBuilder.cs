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
    /// Builds Level 5: La Caldera (Assets/Scenes/L5_Caldera.unity):
    /// Blacksmith camp Safe Hub, ash fields with lava pits and fire geysers, a lava river crossed on basalt slabs,
    /// an obsidian ledge (CP1), the "Cámara de Magma" cave pocket, a pre-boss causeway (CP2) and the Dragon arena
    /// whose lava vents erupt during the fight. Enemies: Lava Goblins, Fire Salamanders and Magma Golems.
    /// </summary>
    public static class L5CalderaSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/L5_Caldera.unity";

        struct TerrainSeg
        {
            public float XStart;
            public float XEnd;
            public float TopY;
        }

        static readonly TerrainSeg[] CalderaSegments =
        {
            // Zone 0: Campamento (blacksmith camp at the foot of the volcano)
            new TerrainSeg { XStart = -8f,  XEnd = 24f,  TopY = 0f },
            // Zone 1: Ash fields with two lava pits (34..38, 50..54)
            new TerrainSeg { XStart = 24f,  XEnd = 34f,  TopY = 0f },
            new TerrainSeg { XStart = 38f,  XEnd = 50f,  TopY = 0f },
            new TerrainSeg { XStart = 54f,  XEnd = 66f,  TopY = 0f },
            // Zone 2: lava river 66..86 crossed on basalt slabs
            new TerrainSeg { XStart = 86f,  XEnd = 92f,  TopY = 0f },
            // Zone 3: Obsidian ledge (CP1)
            new TerrainSeg { XStart = 92f,  XEnd = 118f, TopY = 2.2f },
            // Zone 4: Magma valley + chamber entrance
            new TerrainSeg { XStart = 118f, XEnd = 150f, TopY = 0f },
            // Zone 5: Pre-boss causeway
            new TerrainSeg { XStart = 150f, XEnd = 166f, TopY = 0f },
            // Zone 6: Dragon arena + exit
            new TerrainSeg { XStart = 166f, XEnd = 214f, TopY = 0f },
        };

        static readonly float[] DecorExclusionXs =
        {
            3.5f, 6.0f, 7.5f, 11.2f, 15.6f, 19.8f, 24.0f, 30.0f, 34.0f, 38.0f, 42.0f, 45.0f, 50.0f, 54.0f, 57.0f, 66.0f,
            86.0f, 92.0f, 96.0f, 104.0f, 112.0f, 118.0f, 122.0f, 128.0f, 134.5f, 140.0f, 144.0f,
            151.0f, 154.0f, 157.5f, 163.5f, 166.0f, 172.0f, 180.0f, 185.0f, 188.0f, 196.0f, 200.0f, 207.0f
        };

        [MenuItem("Nenesh/Build L5_Caldera Scene")]
        public static void BuildL5CalderaScene()
        {
            UiStyleFactory.EnsureTmpEssentials();
            Physics2DLayerSetup.ApplyLayersAndMatrix();
            foreach (var d in new[] { "Assets/Prefabs", "Assets/Prefabs/Enemies", "Assets/Prefabs/Environment" })
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cat = SpriteCatalogBuilder.BuildCatalog();

            var mgrGo = new GameObject("L4LevelManager");
            var lvlMgr = mgrGo.AddComponent<L1LevelManager>();
            lvlMgr.LevelNumber = 5;
            lvlMgr.CurrentSceneName = "L5_Caldera";
            lvlMgr.CurrentTitleKey = "biome_5_name";
            lvlMgr.NextSceneName = "";
            lvlMgr.NextSceneTitleKey = "game_title";
            lvlMgr.AmbientMusicTag = "caldera";
            lvlMgr.UseSwampAtmosphere = false;
            lvlMgr.UseDesertAtmosphere = false;
            lvlMgr.UseSnowAtmosphere = false;
            lvlMgr.UseVolcanoAtmosphere = true;
            lvlMgr.ZoneBannerKey = "banner_level5";
            lvlMgr.BossNameKey = "boss5_name";
            lvlMgr.BossSplashSubKey = "boss5_splash_sub";
            lvlMgr.DefeatTitleKey = "defeat_title_l5";
            lvlMgr.VictoryTitleKey = "victory_title_l5";
            lvlMgr.VictoryStatsKey = "victory_stats_l5";
            lvlMgr.VictoryReplayKey = "victory_replay_l5";
            lvlMgr.DefaultSpawnPosition = new Vector3(3.5f, 1.2f, 0f);
            lvlMgr.MainForestCamBounds = new Vector4(7.5f, 204f, 3.45f, 12.5f);

            var vfxGo = new GameObject("WorldVfxPool", typeof(WorldVfxPool2D));
            vfxGo.GetComponent<WorldVfxPool2D>().SetBiomeAtmosphere(BiomeVfxMode.Volcano);

            var playerGo = SpawnPlayer();

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow2D));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(7.5f, 3.45f, -10f);
            var cam = camGo.GetComponent<Camera>();
            cam.backgroundColor = new Color(0.2f, 0.06f, 0.08f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            Sorting2DHelper.ConfigureOrthographicCamera(cam);
            var camFollow = camGo.GetComponent<CameraFollow2D>();
            camFollow.Target = playerGo.transform;
            camFollow.DefaultOrthoSize = 5.2f;
            camFollow.MinX = 7.5f;
            camFollow.MaxX = 204f;
            camFollow.MinY = 3.45f;
            camFollow.MaxY = 12.5f;

            BuildCalderaParallaxBackdrop(cat);
            BuildCalderaWorldLayout(cat);
            L1BosqueSceneBuilder.BuildGameplayUi(cat);

            EditorSceneManager.SaveScene(scene, ScenePath);
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!list.Exists(s => s.path == ScenePath))
            {
                list.Add(new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = list.ToArray();
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[L5CalderaSceneBuilder] Built L5_Caldera at " + ScenePath);
        }

        static GameObject SpawnPlayer()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Player/Nenesh_Player.prefab");
            if (prefab == null)
            {
                Debug.LogError("[L5CalderaSceneBuilder] Missing Nenesh_Player prefab — build L1_Bosque first.");
                return new GameObject("Nenesh_Player_MISSING");
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.transform.position = new Vector3(3.5f, 1.2f, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandPlayer));
            Sorting2DHelper.ApplyHierarchyOrder(go.transform, Sorting2DHelper.BandPlayer);
            return go;
        }

        // ---------------------------------------------------------------- Parallax
        static void BuildCalderaParallaxBackdrop(SpriteCatalog cat)
        {
            if (cat == null) return;
            var bgRoot = new GameObject("ParallaxBackdrop");

            var skyLayer = new GameObject("SkyLayer", typeof(ParallaxLayer2D));
            skyLayer.transform.SetParent(bgRoot.transform, false);
            skyLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.92f;
            for (int x = -20; x <= 240; x += 22)
                L2.SpawnDecor(skyLayer.transform, $"CalderaSky_{x}", cat.BgCalderaSky, new Vector3(x, 5.6f, 0f), new Vector3(2.3f, 2.7f, 1f), Sorting2DHelper.BandSky);
            for (int i = 0; i < 12; i++)
            {
                var ash = L2.SpawnDecor(skyLayer.transform, $"AshCloud_{i}", cat.BgAshCloud,
                    new Vector3(-20f + i * 22f, 5.2f + (i % 3) * 0.9f, 0f), new Vector3(1.7f, 1.2f, 1f), Sorting2DHelper.BandSky, 2);
                if (ash != null)
                {
                    var drift = ash.gameObject.AddComponent<CloudDrift2D>();
                    drift.Speed = 0.35f + (i % 3) * 0.12f;
                    drift.MinX = -28f;
                    drift.MaxX = 248f;
                }
            }

            var farLayer = new GameObject("FarVolcanoes", typeof(ParallaxLayer2D));
            farLayer.transform.SetParent(bgRoot.transform, false);
            farLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.64f;
            for (int x = -18; x <= 230; x += 19)
                L2.SpawnDecor(farLayer.transform, $"FarVolcano_{x}", cat.BgVolcanoFar, new Vector3(x, 2.8f, 0f), new Vector3(1.9f, 2.1f, 1f), Sorting2DHelper.BandFarBg, 0);

            var midLayer = new GameObject("MidBasalt", typeof(ParallaxLayer2D));
            midLayer.transform.SetParent(bgRoot.transform, false);
            midLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.34f;
            for (int x = -16; x <= 228; x += 19)
                L2.SpawnDecor(midLayer.transform, $"MidBasalt_{x}", cat.BgBasaltMid, new Vector3(x, 2.2f, 0f), new Vector3(1.9f, 2.0f, 1f), Sorting2DHelper.BandMidBg);

            var fgLayer = new GameObject("ForegroundSpikes", typeof(ParallaxLayer2D));
            fgLayer.transform.SetParent(bgRoot.transform, false);
            fgLayer.GetComponent<ParallaxLayer2D>().FactorX = -0.14f;
            for (int x = -12; x <= 220; x += 18)
                L2.SpawnDecor(fgLayer.transform, $"FgSpikes_{x}", cat.FgBasaltSpikes, new Vector3(x, -1.2f, 0f), new Vector3(1.6f, 1.25f, 1f), Sorting2DHelper.BandForeground);
        }

        // ---------------------------------------------------------------- World
        static void BuildCalderaWorldLayout(SpriteCatalog cat)
        {
            var worldRoot = new GameObject("CalderaWorld");
            for (int i = 0; i < CalderaSegments.Length; i++)
            {
                var seg = CalderaSegments[i];
                L2.CreateTerrainSegment(worldRoot.transform, $"BasaltSeg_{i}", seg.XStart, seg.XEnd, seg.TopY, 8.0f + seg.TopY, cat?.TileBasaltGround, cat?.TileBasaltSub);
            }
            L2.CreateSolidWall(worldRoot.transform, "LeftBoundary", -6f, 6f, 2f, 16f);
            L2.CreateSolidWall(worldRoot.transform, "RightBoundary", 212f, 6f, 2f, 16f);

            // Lava pits / river (fall in = burn + back to the last ledge)
            CreateLavaPit(worldRoot.transform, "LavaPit_A", 34f, 38f, new Vector3(31.5f, 1.2f, 0f), cat);
            CreateLavaPit(worldRoot.transform, "LavaPit_B", 50f, 54f, new Vector3(47.5f, 1.2f, 0f), cat);
            CreateLavaPit(worldRoot.transform, "LavaRiver", 66f, 86f, new Vector3(63.5f, 1.2f, 0f), cat);
            L2.SpawnDecor(worldRoot.transform, "LedgeCliffL", cat?.PropCalderaCliffSupport, new Vector3(93.2f, -2.6f, 0f), new Vector3(0.55f, 0.98f, 1f), Sorting2DHelper.BandProps, -2);
            L2.SpawnDecor(worldRoot.transform, "LedgeCliffR", cat?.PropCalderaCliffSupport, new Vector3(116.8f, -2.6f, 0f), new Vector3(0.55f, 0.98f, 1f), Sorting2DHelper.BandProps, -2);

            PopulateCalderaDecor(worldRoot.transform, cat);

            var goblinPrefab = CreateLavaGoblinPrefab(cat);
            var salamanderPrefab = CreateSalamanderPrefab(cat);
            var golemPrefab = CreateMagmaGolemPrefab(cat);
            var cpPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Environment/Campfire_Checkpoint.prefab");

            // ZONE 0 — Campamento
            L2.SpawnDecor(worldRoot.transform, "CampSign", cat?.PropCalderaSign, new Vector3(6.0f, 0f, 0f), Vector3.one * 1.15f, Sorting2DHelper.BandProps, 1);
            var cpStart = L2.InstantiateAt(cpPrefab, worldRoot.transform, "L5_CampFire", new Vector3(7.5f, 0f, 0f));
            cpStart.GetComponent<Checkpoint2D>().CheckpointId = "L5_Campamento";
            L2.SpawnNpc(worldRoot.transform, "CampNpc_Blacksmith", NpcKind.Blacksmith, new Vector3(11.2f, 0f, 0f), true);
            L2.SpawnNpc(worldRoot.transform, "CampNpc_Merchant", NpcKind.Merchant, new Vector3(15.6f, 0f, 0f), false);
            L2.SpawnNpc(worldRoot.transform, "CampNpc_Chef", NpcKind.Chef, new Vector3(19.8f, 0f, 0f), false);
            L2.SpawnDecor(worldRoot.transform, "Brazier_A", cat?.PropEmberBrazier, new Vector3(13.4f, 0f, 0f), Vector3.one * 1.2f, Sorting2DHelper.BandProps, -2);
            L2.SpawnDecor(worldRoot.transform, "Brazier_B", cat?.PropEmberBrazier, new Vector3(22.0f, 0f, 0f), Vector3.one * 1.2f, Sorting2DHelper.BandProps, -2);
            L2.CreateLanternPost(worldRoot.transform, "Lantern_Camp", new Vector3(24.0f, 0f, 0f), cat);

            // ZONE 1 — Ash fields
            L2.InstantiateAt(salamanderPrefab, worldRoot.transform, "Salamander_1", new Vector3(30.0f, 0f, 0f));
            L2.CreateOneWayPlatform(worldRoot.transform, "Slab_PitA", 36.0f, 2.0f, 3.6f, cat?.TileBasaltPlatform);
            CreateGeyser(worldRoot.transform, "Geyser_Z1_A", new Vector3(42.0f, 0f, 0f), true, 0f, cat);
            L2.InstantiateAt(goblinPrefab, worldRoot.transform, "LavaGoblin_1", new Vector3(45.0f, 0f, 0f));
            L2.CreateOneWayPlatform(worldRoot.transform, "Slab_PitB", 52.0f, 2.2f, 3.6f, cat?.TileBasaltPlatform);
            Pickup2D.Spawn(new Vector3(52.0f, 3.0f, 0f), ResourceType.Gold, 25);
            CreateGeyser(worldRoot.transform, "Geyser_Z1_B", new Vector3(57.0f, 0f, 0f), true, 1.2f, cat);
            L2.InstantiateAt(salamanderPrefab, worldRoot.transform, "Salamander_2", new Vector3(61.0f, 0f, 0f));

            // ZONE 2 — Lava river crossing
            L2.CreateOneWayPlatform(worldRoot.transform, "RiverSlab_1", 69.0f, 1.9f, 3.4f, cat?.TileBasaltPlatform);
            L2.CreateOneWayPlatform(worldRoot.transform, "RiverSlab_2", 73.5f, 3.3f, 3.4f, cat?.TileBasaltPlatform);
            L2.CreateOneWayPlatform(worldRoot.transform, "RiverSlab_3", 78.5f, 3.0f, 3.8f, cat?.TileBasaltPlatform);
            L2.InstantiateAt(goblinPrefab, worldRoot.transform, "LavaGoblin_River", new Vector3(78.5f, 3.4f, 0f));
            L2.CreateOneWayPlatform(worldRoot.transform, "RiverSlab_4", 83.0f, 2.0f, 3.4f, cat?.TileBasaltPlatform);
            L2.CreateOneWayPlatform(worldRoot.transform, "RiverSlab_Secret", 76.0f, 6.0f, 3.8f, cat?.TileBasaltPlatform);
            Pickup2D.Spawn(new Vector3(75.4f, 6.8f, 0f), ResourceType.Gold, 40);
            Pickup2D.Spawn(new Vector3(76.6f, 6.8f, 0f), ResourceType.Potion, 1);
            SpawnLavaFall(worldRoot.transform, "LavaFall_River", new Vector3(71.0f, -0.6f, 0f), cat);

            // ZONE 3 — Obsidian ledge (CP1)
            L2.CreateLanternPost(worldRoot.transform, "Lantern_CP1", new Vector3(93.8f, 2.2f, 0f), cat);
            var cp1 = L2.InstantiateAt(cpPrefab, worldRoot.transform, "L5_CP1_Ledge", new Vector3(96.0f, 2.2f, 0f));
            cp1.GetComponent<Checkpoint2D>().CheckpointId = "L5_CP1";
            L2.InstantiateAt(golemPrefab, worldRoot.transform, "MagmaGolem_1", new Vector3(104.0f, 2.2f, 0f));
            L2.InstantiateAt(salamanderPrefab, worldRoot.transform, "Salamander_3", new Vector3(112.0f, 2.2f, 0f));
            L2.CreateResourceNode(worldRoot.transform, "Coal_Z3", new Vector3(115.5f, 2.2f, 0f), cat?.PropOreCoal, ResourceType.Coal, 4, false);

            // ZONE 4 — Magma valley + chamber
            CreateGeyser(worldRoot.transform, "Geyser_Z4_A", new Vector3(122.0f, 0f, 0f), true, 0.5f, cat);
            L2.InstantiateAt(golemPrefab, worldRoot.transform, "MagmaGolem_2", new Vector3(128.0f, 0f, 0f));
            CreateMagmaCavePortal(worldRoot.transform, "ChamberEntrance", new Vector3(134.5f, 0f, 0f),
                new Vector3(242.5f, 1.2f, 0f), true, new Vector4(243f, 288f, 3.65f, 7.6f), cat?.PropObsidianArch);
            CreateGeyser(worldRoot.transform, "Geyser_Z4_B", new Vector3(140.0f, 0f, 0f), true, 1.6f, cat);
            L2.InstantiateAt(goblinPrefab, worldRoot.transform, "LavaGoblin_2", new Vector3(144.0f, 0f, 0f));
            BuildMagmaChamber(worldRoot.transform, cat, salamanderPrefab);

            // ZONE 5 — Pre-boss causeway (CP2)
            L2.CreateLanternPost(worldRoot.transform, "Lantern_PreBoss", new Vector3(151.0f, 0f, 0f), cat);
            var cp2 = L2.InstantiateAt(cpPrefab, worldRoot.transform, "L5_CP2_PreBoss", new Vector3(154.0f, 0f, 0f));
            cp2.GetComponent<Checkpoint2D>().CheckpointId = "L5_CP2_PreBoss";
            Pickup2D.Spawn(new Vector3(156.8f, 0.9f, 0f), ResourceType.CookedMeat, 1);
            Pickup2D.Spawn(new Vector3(158.1f, 0.9f, 0f), ResourceType.Potion, 1);
            L2.SpawnDecor(worldRoot.transform, "DragonStatue_L", cat?.PropDragonStatue, new Vector3(163.5f, 0f, 0f), Vector3.one * 1.3f, Sorting2DHelper.BandProps);

            // ZONE 6 — Dragon arena
            L2.CreateOneWayPlatform(worldRoot.transform, "Arena_SlabL", 175.5f, 2.8f, 4.0f, cat?.TileBasaltPlatform);
            L2.CreateOneWayPlatform(worldRoot.transform, "Arena_SlabR", 192.5f, 2.8f, 4.0f, cat?.TileBasaltPlatform);
            L2.SpawnDecor(worldRoot.transform, "Arena_SpireL", cat?.PropObsidianSpire, new Vector3(168.6f, 0f, 0f), Vector3.one * 1.5f, Sorting2DHelper.BandProps, -5);
            L2.SpawnDecor(worldRoot.transform, "Arena_SpireR", cat?.PropObsidianSpire, new Vector3(197.8f, 0f, 0f), Vector3.one * 1.5f, Sorting2DHelper.BandProps, -5);
            SpawnLavaFall(worldRoot.transform, "Arena_LavaFall", new Vector3(183.0f, 1.2f, 0f), cat, -8);
            var vents = new List<FireGeyser2D>();
            foreach (float vx in new[] { 172f, 180f, 188f, 196f })
                vents.Add(CreateGeyser(worldRoot.transform, $"ArenaVent_{vx}", new Vector3(vx, 0f, 0f), false, 0f, cat));

            var bossPrefab = CreateDragonPrefab(cat);
            var bossGo = L2.InstantiateAt(bossPrefab, worldRoot.transform, "Dragon_Boss", new Vector3(190.0f, 0f, 0f));
            var boss = bossGo.GetComponent<DragonBoss2D>();
            boss.ArenaMinX = 167.5f;
            boss.ArenaMaxX = 198.5f;
            boss.ArenaFloorY = 0f;
            boss.ArenaVents = vents.ToArray();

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
            trig.ArenaLandingPos = new Vector3(190.0f, 0f, 0f);
            trig.ArenaCameraCenter = new Vector2(183f, 4.6f);
            trig.ArenaOrthoSize = 6.3f;
            trig.ArenaFloorY = 0f;
            trig.BossMusicTag = "boss_dragon";
            trig.PostBossMusicTag = "caldera";
            trig.LevelNumber = 5;

            L2.SpawnDecor(worldRoot.transform, "DragonStatue_R", cat?.PropDragonStatue, new Vector3(202.0f, 0f, 0f), Vector3.one * 1.3f, Sorting2DHelper.BandProps);
            var exitGo = new GameObject("VictoryGate", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(VictoryGate2D));
            exitGo.transform.SetParent(worldRoot.transform, false);
            exitGo.transform.position = new Vector3(207f, 0f, 0f);
            exitGo.transform.localScale = Vector3.one * 1.45f;
            int interLayer = LayerMask.NameToLayer("Interactable");
            if (interLayer >= 0) exitGo.layer = interLayer;
            if (cat != null) exitGo.GetComponent<SpriteRenderer>().sprite = cat.PropExitSign;
            exitGo.GetComponent<BoxCollider2D>().size = new Vector2(2.2f, 2.6f);
            exitGo.GetComponent<VictoryGate2D>().CustomPromptKey = "prompt_victory_l5";
            Sorting2DHelper.ApplyHierarchyOrder(exitGo.transform, Sorting2DHelper.BandInteractables);
        }

        static void BuildMagmaChamber(Transform parent, SpriteCatalog cat, GameObject salamanderPrefab)
        {
            var caveRoot = new GameObject("MagmaChamberPocket");
            caveRoot.transform.SetParent(parent, false);
            Sprite bgTile = cat != null && cat.TileObsidianCaveWall != null ? cat.TileObsidianCaveWall : cat?.TileObsidianCaveRock;
            for (int x = 234; x <= 296; x += 2)
                for (int y = -1; y <= 11; y += 2)
                {
                    var sr = L2.SpawnDecor(caveRoot.transform, $"ChamberBg_{x}_{y}", bgTile, new Vector3(x, y, 0f), Vector3.one, Sorting2DHelper.BandCaveBg);
                    if (sr != null) { sr.flipX = ((x / 2 + y / 2) % 2) == 0; sr.flipY = ((x / 2) % 3) == 0; }
                }
            L2.CreateTerrainSegment(caveRoot.transform, "ChamberFloorA", 234f, 258f, 0f, 3f, cat?.TileObsidianCaveRock, cat?.TileBasaltSub);
            L2.CreateTerrainSegment(caveRoot.transform, "ChamberFloorB", 262f, 296f, 0f, 3f, cat?.TileObsidianCaveRock, cat?.TileBasaltSub);
            CreateLavaPit(caveRoot.transform, "ChamberLava", 258f, 262f, new Vector3(255.5f, 1.2f, 0f), cat);
            L2.CreateOneWayPlatform(caveRoot.transform, "ChamberSlab", 260.0f, 2.0f, 3.4f, cat?.TileBasaltPlatform);
            L2.CreateTerrainSegment(caveRoot.transform, "ChamberCeiling", 234f, 296f, 11.2f, 2f, cat?.TileObsidianCaveRock, cat?.TileObsidianCaveWall);
            L2.CreateSolidWall(caveRoot.transform, "ChamberWallL", 236.5f, 5f, 2f, 12f);
            L2.CreateSolidWall(caveRoot.transform, "ChamberWallR", 293.5f, 5f, 2f, 12f);
            foreach (int x in new[] { 246, 268, 289 })
                L2.SpawnDecor(caveRoot.transform, $"ChamberSpire_{x}", cat?.PropObsidianSpire, new Vector3(x, 0f, 0f), Vector3.one * 1.2f, Sorting2DHelper.BandProps, -2);
            SpawnLavaFall(caveRoot.transform, "ChamberLavaFall", new Vector3(272.0f, 1.0f, 0f), cat, -3);

            CreateMagmaCavePortal(caveRoot.transform, "ChamberExitPortal", new Vector3(240.5f, 0f, 0f),
                new Vector3(134.5f, 1.2f, 0f), false, new Vector4(7.5f, 204f, 3.45f, 12.5f), cat?.PropObsidianArch);
            L2.CreateResourceNode(caveRoot.transform, "ChamberCoal_1", new Vector3(249.5f, 0f, 0f), cat?.PropOreCoal, ResourceType.Coal, 4, false);
            if (salamanderPrefab != null) L2.InstantiateAt(salamanderPrefab, caveRoot.transform, "ChamberSalamander", new Vector3(266.0f, 0f, 0f));
            L2.CreateOneWayPlatform(caveRoot.transform, "ChamberUpperLedge", 281.5f, 4.2f, 17.0f, cat?.TileBasaltPlatform);
            var skelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Enemy_Skeleton.prefab");
            if (skelPrefab != null) L2.InstantiateAt(skelPrefab, caveRoot.transform, "ChamberSkeleton", new Vector3(278.5f, 4.55f, 0f));
            L2.CreateResourceNode(caveRoot.transform, "ChamberGold_1", new Vector3(285.5f, 4.2f, 0f), cat?.PropOreGold, ResourceType.Gold, 80, false);
            Pickup2D.Spawn(new Vector3(288.5f, 5.1f, 0f), ResourceType.Potion, 1);
        }

        static void CreateMagmaCavePortal(Transform parent, string name, Vector3 pos, Vector3 dest, bool enters, Vector4 bounds, Sprite sp)
        {
            L2.CreateSwampCavePortal(parent, name, pos, dest, enters, bounds, sp);
            var go = parent.Find(name);
            if (go == null) return;
            var portal = go.GetComponent<CavePortal2D>();
            portal.ReturnMusicTag = "caldera";
            portal.CaveBannerKey = "banner_magma_cave";
            portal.ReturnBannerKey = "banner_level5";
            portal.ReturnToSwampAtmosphere = false;
            portal.ReturnToDesertAtmosphere = false;
            portal.ReturnToSnowAtmosphere = false;
            portal.ReturnToVolcanoAtmosphere = true;
            portal.ExitPromptKey = "prompt_magma_cave_exit";
        }

        // ---------------------------------------------------------------- Hazards
        static void CreateLavaPit(Transform parent, string name, float xStart, float xEnd, Vector3 safeRespawn, SpriteCatalog cat)
        {
            L2.CreateTerrainSegment(parent, name + "_Bed", xStart - 0.5f, xEnd + 0.5f, -0.75f, 5.0f, cat?.TileBasaltSub, cat?.TileBasaltSub);
            if (cat != null && cat.TileLava != null && cat.TileLava.Length > 0)
            {
                for (float x = xStart + 1f; x < xEnd; x += 2f)
                {
                    var go = new GameObject($"{name}_Lava_{x:F1}", typeof(SpriteRenderer), typeof(AnimatedProp2D));
                    go.transform.SetParent(parent, false);
                    go.transform.position = new Vector3(x, -0.85f, 0f);
                    go.transform.localScale = new Vector3(1f, 0.55f, 1f);
                    var anim = go.GetComponent<AnimatedProp2D>();
                    anim.Frames = cat.TileLava;
                    anim.Fps = 3f + (x % 3f) * 0.3f;
                    Sorting2DHelper.ApplyOrder(go.GetComponent<SpriteRenderer>(), Sorting2DHelper.BandGround, 4);
                }
            }
            var trig = new GameObject($"{name}_HazardTrigger", typeof(BoxCollider2D), typeof(HazardBramble2D));
            trig.transform.SetParent(parent, false);
            trig.transform.position = new Vector3((xStart + xEnd) * 0.5f, -0.25f, 0f);
            var col = trig.GetComponent<BoxCollider2D>();
            col.size = new Vector2(Mathf.Max(1.5f, xEnd - xStart - 0.2f), 1.0f);
            col.isTrigger = true;
            var hb = trig.GetComponent<HazardBramble2D>();
            hb.Damage = 20;
            hb.SafeRespawnPoint = safeRespawn;
        }

        static FireGeyser2D CreateGeyser(Transform parent, string name, Vector3 pos, bool auto, float delay, SpriteCatalog cat)
        {
            var go = new GameObject(name, typeof(SpriteRenderer), typeof(FireGeyser2D));
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * 1.2f;
            var sr = go.GetComponent<SpriteRenderer>();
            if (cat != null) sr.sprite = cat.PropFireVent;
            Sorting2DHelper.ApplyOrder(sr, Sorting2DHelper.BandProps, 3);

            var pillar = new GameObject("Pillar", typeof(SpriteRenderer));
            pillar.transform.SetParent(go.transform, false);
            pillar.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            var psr = pillar.GetComponent<SpriteRenderer>();
            if (cat != null && cat.VfxFirePillar != null && cat.VfxFirePillar.Length > 0) psr.sprite = cat.VfxFirePillar[0];
            Sorting2DHelper.ApplyOrder(psr, Sorting2DHelper.BandVfx, 1);

            var g = go.GetComponent<FireGeyser2D>();
            g.AutoCycle = auto;
            g.StartDelay = delay;
            g.PillarRenderer = psr;
            g.PillarFrames = cat?.VfxFirePillar;
            g.PillarHeight = 3.6f;
            return g;
        }

        static void SpawnLavaFall(Transform parent, string name, Vector3 pos, SpriteCatalog cat, int order = -6)
        {
            if (cat == null || cat.PropLavaFall == null || cat.PropLavaFall.Length == 0) return;
            var go = new GameObject(name, typeof(SpriteRenderer), typeof(AnimatedProp2D));
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * 1.4f;
            var anim = go.GetComponent<AnimatedProp2D>();
            anim.Frames = cat.PropLavaFall;
            anim.Fps = 7f;
            Sorting2DHelper.ApplyOrder(go.GetComponent<SpriteRenderer>(), Sorting2DHelper.BandProps, order);
        }

        // ---------------------------------------------------------------- Decor
        static bool TryGetSafeDecorGroundY(float x, out float topY)
        {
            foreach (var ex in DecorExclusionXs)
                if (Mathf.Abs(x - ex) < 2.25f) { topY = 0f; return false; }
            foreach (var s in CalderaSegments)
                if (x >= s.XStart + 0.9f && x <= s.XEnd - 0.9f) { topY = s.TopY; return true; }
            topY = 0f;
            return false;
        }

        static void PopulateCalderaDecor(Transform parent, SpriteCatalog cat)
        {
            if (cat == null) return;
            var decRoot = new GameObject("CalderaEnvironmentProps");
            decRoot.transform.SetParent(parent, false);
            float[] treeXs = { -2.0f, 27.0f, 46.5f, 60.0f, 99.5f, 108.0f, 121.0f, 147.5f, 160.0f, 205.0f };
            for (int i = 0; i < treeXs.Length; i++)
            {
                if (!TryGetSafeDecorGroundY(treeXs[i], out float ty)) continue;
                var sp = (i % 2 == 0) ? cat.PropCharredTree : cat.PropObsidianSpire;
                L2.SpawnDecor(decRoot.transform, $"Volcanic_{i}", sp, new Vector3(treeXs[i], ty, 0f), Vector3.one * 1.3f, Sorting2DHelper.BandProps, -3);
            }
            for (int x = 25; x <= 209; x += 5)
            {
                if (!TryGetSafeDecorGroundY(x, out float ty)) continue;
                if (x % 4 == 0) L2.SpawnDecor(decRoot.transform, $"LavaRock_{x}", cat.PropLavaRock, new Vector3(x, ty, 0f), Vector3.one * 1.05f, Sorting2DHelper.BandProps, 1);
            }
        }

        // ---------------------------------------------------------------- Prefabs
        static GameObject CreateLavaGoblinPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Enemy_LavaGoblin");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            go.transform.localScale = Vector3.one * 1.1f;
            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.LavaGoblinIdle != null && cat.LavaGoblinIdle.Length > 0) sr.sprite = cat.LavaGoblinIdle[0];
            var col = go.AddComponent<CapsuleCollider2D>();
            col.offset = new Vector2(0f, 0.8f);
            col.size = new Vector2(0.85f, 1.6f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<IceGoblinEnemy2D>().FireVariant = true;
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Enemy_LavaGoblin.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject CreateSalamanderPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Enemy_Salamander");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            go.transform.localScale = Vector3.one * 1.15f;
            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.SalamanderIdle != null && cat.SalamanderIdle.Length > 0) sr.sprite = cat.SalamanderIdle[0];
            var col = go.AddComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 0.45f);
            col.size = new Vector2(1.9f, 0.9f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<SalamanderEnemy2D>();
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Enemy_Salamander.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject CreateMagmaGolemPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Enemy_MagmaGolem");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.MagmaGolemIdle != null && cat.MagmaGolemIdle.Length > 0) sr.sprite = cat.MagmaGolemIdle[0];
            var col = go.AddComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 1.2f);
            col.size = new Vector2(1.6f, 2.3f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<SandGolemEnemy2D>().MagmaVariant = true;
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Enemy_MagmaGolem.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }

        static GameObject CreateDragonPrefab(SpriteCatalog cat)
        {
            var go = new GameObject("Boss_Dragon");
            int layer = LayerMask.NameToLayer("Enemy");
            if (layer >= 0) go.layer = layer;
            var sr = go.AddComponent<SpriteRenderer>();
            if (cat != null && cat.DragonIdle != null && cat.DragonIdle.Length > 0) sr.sprite = cat.DragonIdle[0];
            var col = go.AddComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 2.0f);
            col.size = new Vector2(3.6f, 3.4f);
            go.AddComponent<Rigidbody2D>();
            go.AddComponent<HealthComponent>();
            go.AddComponent<SpriteFrameAnimator2D>();
            go.AddComponent<DragonBoss2D>();
            var prefab = PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Enemies/Boss_Dragon.prefab");
            Object.DestroyImmediate(go);
            return prefab;
        }
    }
}
