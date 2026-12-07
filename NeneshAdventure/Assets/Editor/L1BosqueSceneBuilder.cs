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
    /// Builds modular prefabs under Assets/Prefabs/ and constructs the richly detailed Level 1 scene:
    /// Assets/Scenes/L1_Bosque.unity (5 Forest tranches + Forest Cave + Cliff-drop Great Wolf Boss + Complete Custom UI).
    /// Leaves C1_IntroTupu.unity completely untouched.
    /// </summary>
    public static class L1BosqueSceneBuilder
    {
        const string ScenePath = "Assets/Scenes/L1_Bosque.unity";

        [MenuItem("Nenesh/Build L1_Bosque Scene")]
        public static void BuildL1BosqueScene()
        {
            UiStyleFactory.EnsureTmpEssentials();
            Physics2DLayerSetup.ApplyLayersAndMatrix();
            EnsurePrefabDirs();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cat = SpriteCatalogBuilder.BuildCatalog();

            var mgrGo = new GameObject("L1LevelManager");
            mgrGo.AddComponent<L1LevelManager>();

            var vfxGo = new GameObject("WorldVfxPool", typeof(WorldVfxPool2D));
            vfxGo.GetComponent<WorldVfxPool2D>().SetCaveAtmosphere(false);

            var playerGo = BuildPlayerPrefabAndInstance(cat);

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow2D));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(7.5f, 3.55f, -10f);
            var cam = camGo.GetComponent<Camera>();
            cam.backgroundColor = new Color(0.07f, 0.16f, 0.23f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            Sorting2DHelper.ConfigureOrthographicCamera(cam);
            var camFollow = camGo.GetComponent<CameraFollow2D>();
            camFollow.Target = playerGo.transform;
            camFollow.DefaultOrthoSize = 5.2f;
            camFollow.MinX = 7.5f;
            camFollow.MaxX = 202f;
            camFollow.MinY = 3.55f;
            camFollow.MaxY = 11.5f;

            BuildParallaxBackdrop(cat);
            BuildForestLayout(cat);
            BuildGameplayUi(cat);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[L1BosqueSceneBuilder] Built rich L1_Bosque at " + ScenePath);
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
            go.transform.position = new Vector3(4f, 1.5f, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandPlayer));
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
                SpawnDecor(skyLayer.transform, $"Sky_{x}", cat.BgForestSky, new Vector3(x, 4.6f, 0f), new Vector3(2.3f, 2.4f, 1f), Sorting2DHelper.BandSky);

            var ridgeLayer = new GameObject("RidgeLayer", typeof(ParallaxLayer2D));
            ridgeLayer.transform.SetParent(bgRoot.transform, false);
            ridgeLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.72f;
            for (int x = -18; x <= 230; x += 20)
                SpawnDecor(ridgeLayer.transform, $"Ridge_{x}", cat.BgMountainRidgeFar, new Vector3(x, 3.6f, 0f), new Vector3(2.1f, 2.0f, 1f), Sorting2DHelper.BandFarBg, -3);
            SpawnDecor(ridgeLayer.transform, "TupuCastleDist", cat.BgCastleSilhouette, new Vector3(-2f, 3.3f, 0f), new Vector3(1.65f, 1.65f, 1f), Sorting2DHelper.BandFarBg, -1);

            var farLayer = new GameObject("FarTreesLayer", typeof(ParallaxLayer2D));
            farLayer.transform.SetParent(bgRoot.transform, false);
            farLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.52f;
            for (int x = -18; x <= 230; x += 19)
                SpawnDecor(farLayer.transform, $"FarTrees_{x}", cat.BgForestTreesFar, new Vector3(x, 3.1f, 0f), new Vector3(2.0f, 1.9f, 1f), Sorting2DHelper.BandFarBg, 1);

            var midLayer = new GameObject("MidTreesLayer", typeof(ParallaxLayer2D));
            midLayer.transform.SetParent(bgRoot.transform, false);
            midLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.28f;
            for (int x = -16; x <= 228; x += 17)
            {
                SpawnDecor(midLayer.transform, $"MidTrees_{x}", cat.BgForestTreesMid, new Vector3(x, 2.5f, 0f), new Vector3(1.85f, 1.85f, 1f), Sorting2DHelper.BandMidBg);
                if (x % 34 == 0)
                    SpawnDecor(midLayer.transform, $"Shafts_{x}", cat.BgCanopyLightShafts, new Vector3(x + 4f, 4.2f, 0f), new Vector3(2.2f, 2.0f, 1f), Sorting2DHelper.BandMidBg, 4);
            }

            var fgLayer = new GameObject("ForegroundSilhouettes", typeof(ParallaxLayer2D));
            fgLayer.transform.SetParent(bgRoot.transform, false);
            fgLayer.GetComponent<ParallaxLayer2D>().FactorX = -0.14f;
            for (int x = -12; x <= 220; x += 18)
                SpawnDecor(fgLayer.transform, $"FgBush_{x}", cat.FgSilhouetteBush, new Vector3(x, -0.78f, 0f), new Vector3(1.55f, 1.25f, 1f), Sorting2DHelper.BandForeground);
        }

        static void BuildForestLayout(SpriteCatalog cat)
        {
            var worldRoot = new GameObject("ForestWorld");

            CreateGroundStrip(worldRoot.transform, "ForestFloor", -8f, 216f, -3.0f, 6.0f, cat?.TileForestGround, cat?.TileSubSoilDeep);
            CreateSolidWall(worldRoot.transform, "LeftBoundary", -6f, 5f, 2f, 14f);
            CreateSolidWall(worldRoot.transform, "RightBoundary", 212f, 5f, 2f, 14f);

            // Rich scenic props along main forest trail (X = 0..195)
            PopulateForestDecor(worldRoot.transform, cat);

            // =====================================================================
            // TRAMO 1 (X: 0..38) — Safe Start, Blacksmith Mentor, Fauna & Basics
            // =====================================================================
            SpawnNpc(worldRoot.transform, "CampNpc_Blacksmith", NpcKind.Blacksmith, new Vector3(7.6f, 0f, 0f));
            CreateLanternPost(worldRoot.transform, "Lantern_Start", new Vector3(6.0f, 0f, 0f), cat);
            CreateLanternPost(worldRoot.transform, "Lantern_T1B", new Vector3(26.5f, 0f, 0f), cat);

            CreateOneWayPlatform(worldRoot.transform, "Plat_T1_A", 14f, 2.5f, 5.5f, cat?.TileForestPlatform);
            CreateOneWayPlatform(worldRoot.transform, "Plat_T1_B", 22f, 4.5f, 5.2f, cat?.TileForestPlatform);
            Pickup2D.Spawn(new Vector3(14f, 3.2f, 0f), ResourceType.Gold, 10);
            Pickup2D.Spawn(new Vector3(22f, 5.2f, 0f), ResourceType.Gold, 15);

            CreateResourceNode(worldRoot.transform, "Wood_T1", new Vector3(9.8f, 0f, 0f), cat?.PropWoodLog, ResourceType.Wood, 3, true);
            CreateResourceNode(worldRoot.transform, "Coal_T1", new Vector3(29f, 0f, 0f), cat?.PropOreCoal, ResourceType.Coal, 2, false);

            SpawnFauna(worldRoot.transform, "Deer_1", FaunaKind.Deer, new Vector3(18f, 0f, 0f), 3.5f);
            SpawnFauna(worldRoot.transform, "Rabbit_1", FaunaKind.Rabbit, new Vector3(24.5f, 0f, 0f), 2.8f);
            SpawnFauna(worldRoot.transform, "Bird_1", FaunaKind.Bird, new Vector3(16f, 5.8f, 0f), 5.5f);
            SpawnFauna(worldRoot.transform, "Bird_2", FaunaKind.Bird, new Vector3(58f, 6.2f, 0f), 6.0f);

            // =====================================================================
            // TRAMO 2 (X: 38..84) — Raiders, First Archer & Wild Boar + Campfire Checkpoint 1
            // =====================================================================
            CreateOneWayPlatform(worldRoot.transform, "Plat_T2_A", 48f, 2.7f, 6.0f, cat?.TileForestPlatform);
            CreateOneWayPlatform(worldRoot.transform, "Plat_T2_B", 64f, 3.1f, 5.5f, cat?.TileForestPlatform);
            Pickup2D.Spawn(new Vector3(64f, 3.85f, 0f), ResourceType.Gold, 15);

            var raiderPrefab = CreateRaiderPrefab(cat);
            var archerPrefab = CreateArcherPrefab(cat);
            var boarPrefab = CreateWildBoarPrefab(cat);

            InstantiateAt(raiderPrefab, worldRoot.transform, "Raider_1", new Vector3(44f, 0f, 0f));
            InstantiateAt(archerPrefab, worldRoot.transform, "Archer_1", new Vector3(48f, 3.1f, 0f));
            InstantiateAt(raiderPrefab, worldRoot.transform, "Raider_2", new Vector3(60f, 0f, 0f));
            InstantiateAt(boarPrefab, worldRoot.transform, "WildBoar_1", new Vector3(70f, 0f, 0f));

            var cpPrefab = CreateCheckpointPrefab(cat);
            var cp1 = InstantiateAt(cpPrefab, worldRoot.transform, "Checkpoint_1", new Vector3(78f, 0f, 0f));
            cp1.GetComponent<Checkpoint2D>().CheckpointId = "L1_CP1";
            SpawnNpc(worldRoot.transform, "CampNpc_Chef", NpcKind.Chef, new Vector3(80.8f, 0f, 0f));

            // =====================================================================
            // TRAMO 3 (X: 84..134) — Wolves, Boar, High Archer & Cave Entrance
            // =====================================================================
            CreateOneWayPlatform(worldRoot.transform, "Plat_T3_A", 92f, 2.7f, 6.0f, cat?.TileForestPlatform);
            CreateOneWayPlatform(worldRoot.transform, "Plat_T3_B", 104f, 4.2f, 5.5f, cat?.TileForestPlatform);
            Pickup2D.Spawn(new Vector3(104f, 4.9f, 0f), ResourceType.Potion, 1);

            var wolfPrefab = CreateWildWolfPrefab(cat);
            InstantiateAt(wolfPrefab, worldRoot.transform, "WildWolf_1", new Vector3(90f, 0f, 0f));
            InstantiateAt(archerPrefab, worldRoot.transform, "Archer_2", new Vector3(104f, 4.6f, 0f));
            InstantiateAt(boarPrefab, worldRoot.transform, "WildBoar_2", new Vector3(108f, 0f, 0f));
            InstantiateAt(wolfPrefab, worldRoot.transform, "WildWolf_2", new Vector3(124f, 0f, 0f));

            CreateResourceNode(worldRoot.transform, "Wood_T3", new Vector3(120f, 0f, 0f), cat?.PropWoodLog, ResourceType.Wood, 3, true);
            SpawnFauna(worldRoot.transform, "Deer_2", FaunaKind.Deer, new Vector3(130f, 0f, 0f), 4.0f);
            SpawnFauna(worldRoot.transform, "Rabbit_2", FaunaKind.Rabbit, new Vector3(86f, 0f, 0f), 3.0f);

            CreateCavePortal(worldRoot.transform, "CaveEntrancePortal", new Vector3(114f, 0f, 0f),
                new Vector3(242f, 1.2f, 0f), true, new Vector4(242f, 276f, 3.55f, 8.2f), cat?.PropCaveArch);

            BuildForestCavePocket(worldRoot.transform, cat);

            // =====================================================================
            // TRAMO 4 (X: 134..156) — Pre-Boss Rest Camp & Totem Warning
            // =====================================================================
            CreateLanternPost(worldRoot.transform, "Lantern_PreBoss", new Vector3(145.5f, 0f, 0f), cat);
            var cp2 = InstantiateAt(cpPrefab, worldRoot.transform, "Checkpoint_2", new Vector3(148f, 0f, 0f));
            cp2.GetComponent<Checkpoint2D>().CheckpointId = "L1_CP2_PreBoss";
            Pickup2D.Spawn(new Vector3(143.5f, 0.9f, 0f), ResourceType.RawMeat, 1);
            Pickup2D.Spawn(new Vector3(151.0f, 0.9f, 0f), ResourceType.Potion, 1);

            // =====================================================================
            // TRAMO 5 (X: 156..206) — Great Wolf Boss Arena with Cliff Perch Entrance
            // =====================================================================
            SpawnDecor(worldRoot.transform, "ArenaTotem_L", cat?.PropArenaTotem, new Vector3(159f, 0f, 0f), Vector3.one * 1.35f, Sorting2DHelper.BandProps);
            SpawnDecor(worldRoot.transform, "ArenaTotem_R", cat?.PropArenaTotem, new Vector3(193f, 0f, 0f), Vector3.one * 1.35f, Sorting2DHelper.BandProps);

            CreateOneWayPlatform(worldRoot.transform, "BossArena_PlatL", 167f, 2.9f, 4.5f, cat?.TileForestPlatform);
            CreateOneWayPlatform(worldRoot.transform, "BossArena_PlatR", 185f, 2.9f, 4.5f, cat?.TileForestPlatform);
            CreateOneWayPlatform(worldRoot.transform, "BossCliffLedge", 188.5f, 5.2f, 5.5f, cat?.TileForestPlatform);

            var bossPrefab = CreateGreatWolfPrefab(cat);
            var bossGo = InstantiateAt(bossPrefab, worldRoot.transform, "GreatWolf_Boss", new Vector3(188.5f, 5.5f, 0f));
            var boss = bossGo.GetComponent<GreatWolfBoss2D>();
            boss.ArenaMinX = 160f;
            boss.ArenaMaxX = 192f;

            var leftGate = CreateBossGate(worldRoot.transform, "BossGate_Left", new Vector3(157f, 0f, 0f), cat?.PropBossGate);
            var rightGate = CreateBossGate(worldRoot.transform, "BossGate_Right", new Vector3(195f, 0f, 0f), cat?.PropBossGate);

            var triggerGo = new GameObject("BossArenaTrigger", typeof(BoxCollider2D), typeof(BossArenaTrigger2D));
            triggerGo.transform.SetParent(worldRoot.transform, false);
            triggerGo.transform.position = new Vector3(163f, 2.5f, 0f);
            triggerGo.GetComponent<BoxCollider2D>().size = new Vector2(3f, 6f);
            var trig = triggerGo.GetComponent<BossArenaTrigger2D>();
            trig.Boss = boss;
            trig.LeftGate = leftGate;
            trig.RightGate = rightGate;
            trig.ArenaLandingPos = new Vector3(184f, 0f, 0f);
            trig.ArenaCameraCenter = new Vector2(176f, 4.65f);
            trig.ArenaOrthoSize = 7.0f;

            var exitGo = new GameObject("VictoryGate", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(VictoryGate2D));
            exitGo.transform.SetParent(worldRoot.transform, false);
            exitGo.transform.position = new Vector3(202f, 0f, 0f);
            exitGo.transform.localScale = Vector3.one * 1.45f;
            int interLayer = LayerMask.NameToLayer("Interactable");
            if (interLayer >= 0) exitGo.layer = interLayer;
            if (cat != null) exitGo.GetComponent<SpriteRenderer>().sprite = cat.PropExitSign;
            exitGo.GetComponent<BoxCollider2D>().size = new Vector2(2.2f, 2.6f);
            Sorting2DHelper.ApplyHierarchyOrder(exitGo.transform, Sorting2DHelper.BandInteractables);
        }

        static void PopulateForestDecor(Transform parent, SpriteCatalog cat)
        {
            if (cat == null) return;
            var decRoot = new GameObject("ForestEnvironmentProps");
            decRoot.transform.SetParent(parent, false);

            // Hero Trees along back edge of play trail
            float[] oakXs = { 1.8f, 21f, 36f, 56f, 82f, 102f, 136f, 153f, 198f };
            for (int i = 0; i < oakXs.Length; i++)
                SpawnDecor(decRoot.transform, $"HeroOak_{i}", cat.PropHeroTreeOak, new Vector3(oakXs[i], 0f, 0f), Vector3.one * (1.28f + (i % 2) * 0.14f), Sorting2DHelper.BandProps, -2);

            float[] pineXs = { 14f, 28f, 49f, 68f, 94f, 126f, 142f, 174f };
            for (int i = 0; i < pineXs.Length; i++)
                SpawnDecor(decRoot.transform, $"HeroPine_{i}", cat.PropHeroTreePine, new Vector3(pineXs[i], 0f, 0f), Vector3.one * (1.32f + (i % 2) * 0.12f), Sorting2DHelper.BandProps, -3);

            // Ruined pillars, fences, signposts, berry bushes, ferns, mushrooms, mossy rocks
            SpawnDecor(decRoot.transform, "StartFence", cat.PropWoodenFence, new Vector3(2.8f, 0f, 0f), Vector3.one * 1.15f, Sorting2DHelper.BandProps, 1);
            SpawnDecor(decRoot.transform, "StartSign", cat.PropSignpost, new Vector3(12.8f, 0f, 0f), Vector3.one * 1.15f, Sorting2DHelper.BandProps, 1);
            SpawnDecor(decRoot.transform, "RuinedPillar_1", cat.PropRuinedPillar, new Vector3(41f, 0f, 0f), Vector3.one * 1.25f, Sorting2DHelper.BandProps, -1);
            SpawnDecor(decRoot.transform, "RuinedPillar_2", cat.PropRuinedPillar, new Vector3(139f, 0f, 0f), Vector3.one * 1.25f, Sorting2DHelper.BandProps, -1);

            for (int x = 5; x <= 190; x += 13)
            {
                SpawnDecor(decRoot.transform, $"Fern_{x}", cat.PropFernCluster, new Vector3(x, 0f, 0f), Vector3.one * 1.1f, Sorting2DHelper.BandProps, 2);
                if (x % 26 == 5)
                    SpawnDecor(decRoot.transform, $"Berry_{x}", cat.PropBushBerry, new Vector3(x + 4.2f, 0f, 0f), Vector3.one * 1.1f, Sorting2DHelper.BandProps, 1);
                if (x % 3 == 0)
                    SpawnDecor(decRoot.transform, $"Mush_{x}", cat.PropMushrooms, new Vector3(x + 2.1f, 0f, 0f), Vector3.one * 0.95f, Sorting2DHelper.BandProps, 3);
                else
                    SpawnDecor(decRoot.transform, $"Rock_{x}", cat.PropMossyRock, new Vector3(x + 6.5f, 0f, 0f), Vector3.one * 1.1f, Sorting2DHelper.BandProps, 1);
            }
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

            Sprite bgTile = cat != null && cat.TileCaveBgBrick != null ? cat.TileCaveBgBrick : cat?.TileCaveStone;
            for (int x = 232; x <= 284; x += 2)
            {
                for (int y = 0; y <= 10; y += 2)
                    SpawnDecor(caveRoot.transform, $"CaveBg_{x}_{y}", bgTile, new Vector3(x, y, 0f), Vector3.one, Sorting2DHelper.BandCaveBg);
            }

            CreateGroundStrip(caveRoot.transform, "CaveFloor", 232f, 284f, -1.0f, 2.0f, cat?.TileCaveStone, cat?.TileCaveBgBrick);
            CreateGroundStrip(caveRoot.transform, "CaveCeiling", 232f, 284f, 10.5f, 2.0f, cat?.TileCaveStone, cat?.TileCaveBgBrick);
            CreateSolidWall(caveRoot.transform, "CaveWallL", 234f, 5f, 2f, 12f);
            CreateSolidWall(caveRoot.transform, "CaveWallR", 282f, 5f, 2f, 12f);

            // Wooden mine supports, wall torches with glow halos, stalactites, glowing crystals
            for (int x = 244; x <= 278; x += 10)
            {
                SpawnDecor(caveRoot.transform, $"CaveBeam_{x}", cat?.PropWoodenSupport, new Vector3(x, 0f, 0f), new Vector3(1.5f, 2.8f, 1f), Sorting2DHelper.BandProps, -2);
                SpawnDecor(caveRoot.transform, $"Stalactite_{x}", cat?.PropStalactite, new Vector3(x + 4f, 9.5f, 0f), Vector3.one * 1.25f, Sorting2DHelper.BandProps);
                if (cat != null && cat.PropWallTorch != null && cat.PropWallTorch.Length > 0)
                {
                    var tGo = new GameObject($"WallTorch_{x}", typeof(SpriteRenderer), typeof(AnimatedProp2D));
                    tGo.transform.SetParent(caveRoot.transform, false);
                    tGo.transform.position = new Vector3(x + 2.5f, 2.6f, 0f);
                    tGo.transform.localScale = Vector3.one * 1.35f;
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
            SpawnDecor(caveRoot.transform, "CaveCrystal_1", cat?.PropCrystalCluster, new Vector3(261f, 0f, 0f), Vector3.one * 1.35f, Sorting2DHelper.BandProps);
            SpawnDecor(caveRoot.transform, "CaveCrystal_2", cat?.PropCrystalCluster, new Vector3(278f, 0f, 0f), Vector3.one * 1.45f, Sorting2DHelper.BandProps);

            CreateCavePortal(caveRoot.transform, "CaveExitPortal", new Vector3(239f, 0f, 0f),
                new Vector3(114f, 1.2f, 0f), false, new Vector4(7.5f, 202f, 3.55f, 11.5f), cat?.PropCaveArch);

            var skelPrefab = CreateSkeletonPrefab(cat);
            InstantiateAt(skelPrefab, caveRoot.transform, "Skeleton_1", new Vector3(255f, 0f, 0f));
            InstantiateAt(skelPrefab, caveRoot.transform, "Skeleton_2", new Vector3(270f, 0f, 0f));

            CreateResourceNode(caveRoot.transform, "CaveCoal_1", new Vector3(250f, 0f, 0f), cat?.PropOreCoal, ResourceType.Coal, 3, false);
            CreateResourceNode(caveRoot.transform, "CaveCoal_2", new Vector3(264f, 0f, 0f), cat?.PropOreCoal, ResourceType.Coal, 3, false);
            CreateResourceNode(caveRoot.transform, "CaveGold_1", new Vector3(276f, 0f, 0f), cat?.PropOreGold, ResourceType.Gold, 35, false);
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
            go.transform.localScale = new Vector3(1.4f, 1.35f, 1f);
            if (sp != null) go.GetComponent<SpriteRenderer>().sprite = sp;
            var col = go.GetComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 2.0f);
            col.size = new Vector2(1.2f, 4.2f);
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
            Sorting2DHelper.ApplyHierarchyOrder(go.transform, Sorting2DHelper.BandProps);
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

        static void BuildGameplayUi(SpriteCatalog cat)
        {
            UiStyleFactory.EnsureEventSystem();
            var canvas = UiStyleFactory.CreateCanvas("GameplayHUD_Canvas", 20);
            var ui = canvas.gameObject.AddComponent<GameplayUIManager>();

            // Top-Left Player Status Card (anchored inside clean 30px safe margin)
            var topLeft = UiStyleFactory.CreatePanel(canvas.transform, "PlayerHudCard", new Vector2(490f, 166f), new Vector2(-685f, 420f), UiStyleFactory.PanelDark);
            if (cat != null && cat.IconHeart != null)
                AddUiIcon(topLeft.transform, "HeartIcon", cat.IconHeart, new Vector2(-202f, 44f), new Vector2(42f, 42f));

            ui.PlayerHpFill = UiStyleFactory.CreateBar(topLeft.transform, "HpBar", new Vector2(26f, 44f), new Vector2(376f, 34f), new Color(0.18f, 0.06f, 0.06f, 1f), new Color(0.84f, 0.22f, 0.22f, 1f), out ui.PlayerHpTrailFill);
            ui.PlayerHpText = UiStyleFactory.CreateText(topLeft.transform, "HpText", "100 / 100", 20, Color.white, new Vector2(26f, 44f), new Vector2(200f, 28f), TextAlignmentOptions.Center, true);

            if (cat != null && cat.IconDash != null)
                AddUiIcon(topLeft.transform, "DashIcon", cat.IconDash, new Vector2(-202f, -2f), new Vector2(30f, 30f));
            ui.DashFill = UiStyleFactory.CreateBar(topLeft.transform, "DashBar", new Vector2(-72f, -2f), new Vector2(204f, 22f), new Color(0.08f, 0.12f, 0.18f, 1f), Palette.RiverBlue);
            ui.DashLabelText = UiStyleFactory.CreateText(topLeft.transform, "DashLbl", "DASH LISTO", 16, Palette.UiCream, new Vector2(126f, -2f), new Vector2(165f, 24f), TextAlignmentOptions.Left, true);

            if (cat != null && cat.IconStick != null)
                AddUiIcon(topLeft.transform, "StickBadge", cat.IconStick, new Vector2(-202f, -48f), new Vector2(30f, 30f));
            if (cat != null && cat.IconBarrelLid != null)
                AddUiIcon(topLeft.transform, "LidBadge", cat.IconBarrelLid, new Vector2(-168f, -48f), new Vector2(30f, 30f));
            ui.GearText = UiStyleFactory.CreateText(topLeft.transform, "GearTxt", "Palo + Tapa de barril", 17, Palette.BrassGold, new Vector2(-36f, -48f), new Vector2(220f, 26f), TextAlignmentOptions.Left, true);
            ui.HealCountText = UiStyleFactory.CreateText(topLeft.transform, "HealHint", "[Q] Curar (x0)", 17, new Color(0.55f, 0.95f, 0.62f, 1f), new Vector2(150f, -48f), new Vector2(160f, 26f), TextAlignmentOptions.Right, true);

            // Top-Right Resource Pill Card with pixel icons
            var topRight = UiStyleFactory.CreatePanel(canvas.transform, "ResourcesCard", new Vector2(560f, 134f), new Vector2(650f, 436f), UiStyleFactory.PanelDark);
            if (cat != null && cat.IconGold != null)
                AddUiIcon(topRight.transform, "GoldIcon", cat.IconGold, new Vector2(-235f, 32f), new Vector2(36f, 36f));
            ui.GoldText = UiStyleFactory.CreateText(topRight.transform, "GoldText", "Oro: 0", 26, Palette.BrassGold, new Vector2(-10f, 32f), new Vector2(390f, 36f), TextAlignmentOptions.Left, true);

            if (cat != null)
            {
                AddUiIcon(topRight.transform, "WoodIcon", cat.IconWood, new Vector2(-232f, -12f), new Vector2(28f, 28f));
                ui.WoodCountText = UiStyleFactory.CreateText(topRight.transform, "WoodCnt", "x0", 19, Palette.UiCream, new Vector2(-180f, -12f), new Vector2(64f, 26f), TextAlignmentOptions.Left, true);

                AddUiIcon(topRight.transform, "CoalIcon", cat.IconCoal, new Vector2(-105f, -12f), new Vector2(28f, 28f));
                ui.CoalCountText = UiStyleFactory.CreateText(topRight.transform, "CoalCnt", "x0", 19, Palette.UiCream, new Vector2(-53f, -12f), new Vector2(64f, 26f), TextAlignmentOptions.Left, true);

                AddUiIcon(topRight.transform, "LeatherIcon", cat.IconLeather, new Vector2(24f, -12f), new Vector2(28f, 28f));
                ui.LeatherCountText = UiStyleFactory.CreateText(topRight.transform, "LeatherCnt", "x0", 19, Palette.UiCream, new Vector2(76f, -12f), new Vector2(64f, 26f), TextAlignmentOptions.Left, true);

                AddUiIcon(topRight.transform, "MeatIcon", cat.IconRawMeat, new Vector2(152f, -12f), new Vector2(28f, 28f));
                ui.MeatCountText = UiStyleFactory.CreateText(topRight.transform, "MeatCnt", "x0", 19, Palette.UiCream, new Vector2(204f, -12f), new Vector2(64f, 26f), TextAlignmentOptions.Left, true);
            }
            UiStyleFactory.CreateText(topRight.transform, "ShortcutHint", "[TAB] Mochila RPG   ·   [Q] Curar   ·   [ESC] Pausa", 16, new Color(0.75f, 0.80f, 0.88f, 1f), new Vector2(0f, -45f), new Vector2(520f, 24f));

            // Zone Banner
            var banner = UiStyleFactory.CreatePanel(canvas.transform, "ZoneBanner", new Vector2(840f, 76f), new Vector2(0f, 412f), UiStyleFactory.PanelDark);
            var bannerCg = banner.AddComponent<CanvasGroup>();
            bannerCg.alpha = 0f;
            ui.BannerGroup = bannerCg;
            ui.BannerText = UiStyleFactory.CreateText(banner.transform, "BannerText", "NIVEL 1: EL BOSQUE DE TUPU", 28, Palette.BrassGold, Vector2.zero, new Vector2(790f, 52f), TextAlignmentOptions.Center, true);
            banner.SetActive(false);

            // Boss Cinematic Intro Splash Card (positioned in upper sky so Wolf & roar rings stay clear!)
            var splash = UiStyleFactory.CreatePanel(canvas.transform, "BossIntroSplash", new Vector2(920f, 152f), new Vector2(0f, 275f), UiStyleFactory.PanelDark);
            if (cat != null && cat.UiBossBannerFrame != null)
            {
                var spImg = splash.GetComponent<Image>();
                spImg.sprite = cat.UiBossBannerFrame;
                spImg.type = Image.Type.Sliced;
                spImg.pixelsPerUnitMultiplier = 1.75f;
            }
            var splashCg = splash.AddComponent<CanvasGroup>();
            splashCg.alpha = 0f;
            ui.BossIntroSplashGroup = splashCg;
            ui.BossSplashTitleText = UiStyleFactory.CreateText(splash.transform, "SplashTitle", "GRAN LOBO — LÍDER DE LA MANADA", 38, Palette.BrassGold, new Vector2(0f, 24f), new Vector2(860f, 52f), TextAlignmentOptions.Center, true);
            ui.BossSplashSubText = UiStyleFactory.CreateText(splash.transform, "SplashSub", "GUARDIÁN SALVAJE DEL BOSQUE", 22, Palette.UiCream, new Vector2(0f, -28f), new Vector2(820f, 36f), TextAlignmentOptions.Center, true);
            splash.SetActive(false);

            ui.ToastText = UiStyleFactory.CreateText(canvas.transform, "ToastText", "", 24, Palette.ComicYellow, new Vector2(0f, 325f), new Vector2(880f, 48f), TextAlignmentOptions.Center, true);

            var prompt = UiStyleFactory.CreatePanel(canvas.transform, "InteractPrompt", new Vector2(520f, 58f), new Vector2(0f, -310f), UiStyleFactory.PanelDark);
            ui.PromptBox = prompt;
            ui.PromptText = UiStyleFactory.CreateText(prompt.transform, "PromptTxt", "[E] Interactuar", 22, Palette.ComicYellow, Vector2.zero, new Vector2(480f, 40f), TextAlignmentOptions.Center, true);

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

            var card = UiStyleFactory.CreatePanel(dim.transform, "PauseCard", new Vector2(540f, 560f), Vector2.zero, UiStyleFactory.PanelDark);
            var hdr = UiStyleFactory.CreateText(card.transform, "PauseTitle", "JUEGO EN PAUSA", 40, Palette.BrassGold, new Vector2(0f, 222f), new Vector2(480f, 54f), TextAlignmentOptions.Center, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = hdr, Key = "pause_title" });

            var (bRes, lRes) = UiStyleFactory.CreateButton(card.transform, "BtnResume", "REANUDAR", new Vector2(0f, 130f), new Vector2(410f, 58f), UiStyleFactory.BtnPrimary, 24f);
            UnityEventTools.AddPersistentListener(bRes.onClick, ui.OnResumeClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lRes, Key = "pause_resume" });

            var (bOpt, lOpt) = UiStyleFactory.CreateButton(card.transform, "BtnPauseOptions", "OPCIONES Y CONTROLES", new Vector2(0f, 55f), new Vector2(410f, 54f), UiStyleFactory.BtnDefault, 22f);
            UnityEventTools.AddPersistentListener(bOpt.onClick, ui.OnOpenPauseOptionsClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lOpt, Key = "menu_options" });

            var (bCp, lCp) = UiStyleFactory.CreateButton(card.transform, "BtnCheckpoint", "VOLVER AL CHECKPOINT", new Vector2(0f, -20f), new Vector2(410f, 54f), UiStyleFactory.BtnDefault, 22f);
            UnityEventTools.AddPersistentListener(bCp.onClick, ui.OnRespawnCheckpointClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lCp, Key = "pause_checkpoint" });

            var (bRst, lRst) = UiStyleFactory.CreateButton(card.transform, "BtnRestart", "REINICIAR NIVEL", new Vector2(0f, -95f), new Vector2(410f, 54f), UiStyleFactory.BtnDefault, 22f);
            UnityEventTools.AddPersistentListener(bRst.onClick, ui.OnRestartLevelClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lRst, Key = "pause_restart" });

            var (bMenu, lMenu) = UiStyleFactory.CreateButton(card.transform, "BtnMenu", "MENÚ PRINCIPAL", new Vector2(0f, -175f), new Vector2(410f, 54f), UiStyleFactory.BtnDanger, 22f);
            UnityEventTools.AddPersistentListener(bMenu.onClick, ui.OnMainMenuClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lMenu, Key = "pause_menu" });

            var sub = UiStyleFactory.CreatePanel(dim.transform, "PauseOptionsSubPanel", new Vector2(740f, 580f), Vector2.zero, UiStyleFactory.PanelCard, true);
            ui.PauseOptionsSubPanel = sub;
            var sHdr = UiStyleFactory.CreateText(sub.transform, "SubHeader", "OPCIONES Y CONTROLES", 34, Palette.BrassGold, new Vector2(0f, 240f), new Vector2(660f, 44f), TextAlignmentOptions.Center, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = sHdr, Key = "opt_title" });

            var lm = UiStyleFactory.CreateText(sub.transform, "LblM", "Volumen General", 20, Palette.UiCream, new Vector2(-150f, 175f), new Vector2(300f, 28f), TextAlignmentOptions.Left);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lm, Key = "opt_master" });
            ui.PauseMasterSlider = UiStyleFactory.CreateSlider(sub.transform, "PMaster", new Vector2(120f, 175f), new Vector2(300f, 28f));

            var lmu = UiStyleFactory.CreateText(sub.transform, "LblMu", "Volumen Música", 20, Palette.UiCream, new Vector2(-150f, 128f), new Vector2(300f, 28f), TextAlignmentOptions.Left);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lmu, Key = "opt_music" });
            ui.PauseMusicSlider = UiStyleFactory.CreateSlider(sub.transform, "PMusic", new Vector2(120f, 128f), new Vector2(300f, 28f));

            var ls = UiStyleFactory.CreateText(sub.transform, "LblS", "Volumen Efectos", 20, Palette.UiCream, new Vector2(-150f, 81f), new Vector2(300f, 28f), TextAlignmentOptions.Left);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = ls, Key = "opt_sfx" });
            ui.PauseSfxSlider = UiStyleFactory.CreateSlider(sub.transform, "PSfx", new Vector2(120f, 81f), new Vector2(300f, 28f));

            var (bLang, lLang) = UiStyleFactory.CreateButton(sub.transform, "BtnLangPause", "ES", new Vector2(0f, 24f), new Vector2(220f, 44f), UiStyleFactory.BtnPrimary, 22f);
            ui.PauseLangText = lLang;
            UnityEventTools.AddPersistentListener(bLang.onClick, ui.CycleLanguageFromPause);

            ui.PauseControlsBodyText = UiStyleFactory.CreateText(sub.transform, "CtrlBody", LocalizationTable.Get("ctrl_list"), 19, Palette.UiCream, new Vector2(0f, -108f), new Vector2(650f, 200f), TextAlignmentOptions.Left);

            var (bCloseSub, lCloseSub) = UiStyleFactory.CreateButton(sub.transform, "BtnCloseSub", "VOLVER", new Vector2(0f, -236f), new Vector2(240f, 46f), UiStyleFactory.BtnDanger, 22f);
            UnityEventTools.AddPersistentListener(bCloseSub.onClick, ui.OnOpenPauseOptionsClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lCloseSub, Key = "btn_back" });

            sub.SetActive(false);
            dim.SetActive(false);
        }

        static void BuildCustomInventoryOverlay(Transform root, GameplayUIManager ui, SpriteCatalog cat)
        {
            var dim = UiStyleFactory.CreateFullStretchPanel(root, "InventoryPanel", new Color(0.03f, 0.04f, 0.08f, 0.86f));
            ui.InventoryPanel = dim;

            var card = UiStyleFactory.CreatePanel(dim.transform, "InventoryCard", new Vector2(1480f, 820f), Vector2.zero, UiStyleFactory.PanelDark);
            var invCtrl = card.AddComponent<InventoryUIController>();
            ui.InventoryController = invCtrl;

            var hdr = UiStyleFactory.CreateText(card.transform, "InvTitle", "MOCHILA Y EQUIPO DE NENESH", 38, Palette.BrassGold, new Vector2(0f, 358f), new Vector2(1100f, 52f), TextAlignmentOptions.Center, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = hdr, Key = "inv_title" });

            // LEFT COLUMN: Portrait + Stats + 4 Equipment Slots
            var leftCol = UiStyleFactory.CreatePanel(card.transform, "LeftGearCol", new Vector2(410f, 610f), new Vector2(-490f, 4f), UiStyleFactory.PanelCard, true);
            var eqHdr = UiStyleFactory.CreateText(leftCol.transform, "EqHdr", "EQUIPO EQUIPADO", 22, Palette.BrassGold, new Vector2(0f, 274f), new Vector2(370f, 32f), TextAlignmentOptions.Center, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = eqHdr, Key = "inv_gear_hdr" });

            var portraitBox = UiStyleFactory.CreatePanel(leftCol.transform, "PortraitFrame", new Vector2(180f, 180f), new Vector2(0f, 152f), UiStyleFactory.PanelDark, true);
            var pImg = AddUiIcon(portraitBox.transform, "NeneshPortrait", cat?.NeneshIdle != null && cat.NeneshIdle.Length > 0 ? cat.NeneshIdle[0] : null, Vector2.zero, new Vector2(148f, 148f));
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

            // CENTER COLUMN: 4x3 Backpack Grid (12 custom pixel slots)
            var midCol = UiStyleFactory.CreatePanel(card.transform, "CenterBagCol", new Vector2(520f, 610f), new Vector2(0f, 4f), UiStyleFactory.PanelCard, true);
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

            // RIGHT COLUMN: Item Inspector + Consume (+HP) + Campfire Roast Button
            var rightCol = UiStyleFactory.CreatePanel(card.transform, "RightInspectorCol", new Vector2(420f, 610f), new Vector2(495f, 4f), UiStyleFactory.PanelCard, true);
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

            var (bClose, lClose) = UiStyleFactory.CreateButton(card.transform, "BtnCloseInv", "VOLVER", new Vector2(0f, -352f), new Vector2(280f, 54f), UiStyleFactory.BtnDanger, 24f);
            UnityEventTools.AddPersistentListener(bClose.onClick, ui.OnCloseInventoryClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lClose, Key = "btn_back" });

            dim.SetActive(false);
        }

        static void BuildDefeatOverlay(Transform root, GameplayUIManager ui)
        {
            var dim = UiStyleFactory.CreateFullStretchPanel(root, "DefeatPanel", new Color(0.14f, 0.03f, 0.04f, 0.86f));
            ui.DefeatPanel = dim;

            var card = UiStyleFactory.CreatePanel(dim.transform, "DefeatCard", new Vector2(760f, 440f), Vector2.zero, UiStyleFactory.PanelDark);
            var hdr = UiStyleFactory.CreateText(card.transform, "DefeatTitle", "HAS CAÍDO EN EL BOSQUE", 40, Palette.AccentComic, new Vector2(0f, 140f), new Vector2(700f, 56f), TextAlignmentOptions.Center, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = hdr, Key = "defeat_title" });

            ui.DefeatDetailText = UiStyleFactory.CreateText(card.transform, "DefeatDetail", "", 25, Palette.UiCream, new Vector2(0f, 40f), new Vector2(680f, 70f));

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

            var card = UiStyleFactory.CreatePanel(dim.transform, "VictoryCard", new Vector2(840f, 480f), Vector2.zero, UiStyleFactory.PanelDark);
            var hdr = UiStyleFactory.CreateText(card.transform, "VictoryTitle", "¡VICTORIA! EL BOSQUE ES SEGURO", 40, Palette.BrassGold, new Vector2(0f, 165f), new Vector2(780f, 56f), TextAlignmentOptions.Center, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = hdr, Key = "victory_title" });

            ui.VictoryDetailText = UiStyleFactory.CreateText(card.transform, "VictoryDetail", "", 24, Palette.UiCream, new Vector2(0f, 50f), new Vector2(760f, 110f));

            var (bRep, lRep) = UiStyleFactory.CreateButton(card.transform, "BtnReplay", "REJUGAR NIVEL 1", new Vector2(0f, -72f), new Vector2(400f, 58f), UiStyleFactory.BtnPrimary, 23f);
            UnityEventTools.AddPersistentListener(bRep.onClick, ui.OnRestartLevelClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lRep, Key = "victory_replay" });

            var (bMenu, lMenu) = UiStyleFactory.CreateButton(card.transform, "BtnVictoryMenu", "MENÚ PRINCIPAL", new Vector2(0f, -152f), new Vector2(400f, 54f), UiStyleFactory.BtnDefault, 22f);
            UnityEventTools.AddPersistentListener(bMenu.onClick, ui.OnMainMenuClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lMenu, Key = "pause_menu" });

            dim.SetActive(false);
        }
    }
}
