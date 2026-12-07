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
    /// Builds modular prefabs under Assets/Prefabs/ and constructs the playable Level 1 scene:
    /// Assets/Scenes/L1_Bosque.unity (5 Forest tranches + Forest Cave + Great Wolf Boss + Complete UI).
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

            var playerGo = BuildPlayerPrefabAndInstance(cat);

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow2D));
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(8f, 3.2f, -10f);
            var cam = camGo.GetComponent<Camera>();
            cam.backgroundColor = new Color(0.11f, 0.22f, 0.24f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            Sorting2DHelper.ConfigureOrthographicCamera(cam);
            var camFollow = camGo.GetComponent<CameraFollow2D>();
            camFollow.Target = playerGo.transform;

            BuildParallaxBackdrop(cat);
            BuildForestLayout(cat);
            BuildGameplayUi(cat);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[L1BosqueSceneBuilder] Built " + ScenePath + " cleanly.");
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
            skyLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.85f;
            for (int x = -20; x <= 230; x += 19)
                SpawnDecor(skyLayer.transform, $"Sky_{x}", cat.BgForestSky, new Vector3(x, 4.5f, 0f), new Vector3(2.5f, 3.2f, 1f), Sorting2DHelper.BandSky);

            SpawnDecor(skyLayer.transform, "TupuCastleDist", cat.BgCastleSilhouette, new Vector3(-1f, 3.4f, 0f), new Vector3(1.6f, 1.6f, 1f), Sorting2DHelper.BandFarBg, -2);

            var farLayer = new GameObject("FarTreesLayer", typeof(ParallaxLayer2D));
            farLayer.transform.SetParent(bgRoot.transform, false);
            farLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.55f;
            for (int x = -16; x <= 230; x += 15)
                SpawnDecor(farLayer.transform, $"FarTrees_{x}", cat.BgForestTreesFar, new Vector3(x, 3.2f, 0f), new Vector3(2.0f, 2.0f, 1f), Sorting2DHelper.BandFarBg);

            var midLayer = new GameObject("MidTreesLayer", typeof(ParallaxLayer2D));
            midLayer.transform.SetParent(bgRoot.transform, false);
            midLayer.GetComponent<ParallaxLayer2D>().FactorX = 0.25f;
            for (int x = -14; x <= 226; x += 12)
                SpawnDecor(midLayer.transform, $"MidTrees_{x}", cat.BgForestTreesMid, new Vector3(x, 2.5f, 0f), new Vector3(1.8f, 1.8f, 1f), Sorting2DHelper.BandMidBg);
        }

        static void BuildForestLayout(SpriteCatalog cat)
        {
            var worldRoot = new GameObject("ForestWorld");

            CreateGroundStrip(worldRoot.transform, "ForestFloor", -8f, 216f, -3.0f, 6.0f, cat?.TileForestGround);
            CreateSolidWall(worldRoot.transform, "LeftBoundary", -6f, 5f, 2f, 14f);
            CreateSolidWall(worldRoot.transform, "RightBoundary", 212f, 5f, 2f, 14f);

            // TRAMO 1 (X: 0..38)
            CreateOneWayPlatform(worldRoot.transform, "Plat_T1_A", 14f, 2.6f, 5.5f, cat?.TileForestPlatform);
            CreateOneWayPlatform(worldRoot.transform, "Plat_T1_B", 22f, 4.8f, 5.0f, cat?.TileForestPlatform);
            Pickup2D.Spawn(new Vector3(22f, 5.7f, 0f), ResourceType.Gold, 15);
            Pickup2D.Spawn(new Vector3(14f, 3.4f, 0f), ResourceType.Gold, 10);

            CreateResourceNode(worldRoot.transform, "Wood_T1", new Vector3(10f, 0f, 0f), cat?.PropWoodLog, ResourceType.Wood, 3, true);
            CreateResourceNode(worldRoot.transform, "Coal_T1", new Vector3(29f, 0f, 0f), cat?.PropOreCoal, ResourceType.Coal, 2, false);

            SpawnFauna(worldRoot.transform, "Deer_1", FaunaKind.Deer, new Vector3(18f, 0f, 0f), 3.5f);
            SpawnFauna(worldRoot.transform, "Bird_1", FaunaKind.Bird, new Vector3(16f, 6.4f, 0f), 5.5f);
            SpawnFauna(worldRoot.transform, "Bird_2", FaunaKind.Bird, new Vector3(58f, 7.2f, 0f), 6.0f);

            // TRAMO 2 (X: 38..84)
            CreateOneWayPlatform(worldRoot.transform, "Plat_T2_A", 48f, 2.8f, 6.0f, cat?.TileForestPlatform);
            CreateOneWayPlatform(worldRoot.transform, "Plat_T2_B", 64f, 3.2f, 5.5f, cat?.TileForestPlatform);

            var raiderPrefab = CreateRaiderPrefab(cat);
            InstantiateAt(raiderPrefab, worldRoot.transform, "Raider_1", new Vector3(44f, 0f, 0f));
            InstantiateAt(raiderPrefab, worldRoot.transform, "Raider_2", new Vector3(60f, 0f, 0f));
            InstantiateAt(raiderPrefab, worldRoot.transform, "Raider_3", new Vector3(71f, 0f, 0f));

            var cpPrefab = CreateCheckpointPrefab(cat);
            var cp1 = InstantiateAt(cpPrefab, worldRoot.transform, "Checkpoint_1", new Vector3(78f, 0f, 0f));
            cp1.GetComponent<Checkpoint2D>().CheckpointId = "L1_CP1";

            // TRAMO 3 (X: 84..134)
            CreateOneWayPlatform(worldRoot.transform, "Plat_T3_A", 92f, 2.9f, 6.0f, cat?.TileForestPlatform);
            CreateOneWayPlatform(worldRoot.transform, "Plat_T3_B", 104f, 4.4f, 5.5f, cat?.TileForestPlatform);
            Pickup2D.Spawn(new Vector3(104f, 5.3f, 0f), ResourceType.Gold, 20);

            var wolfPrefab = CreateWildWolfPrefab(cat);
            InstantiateAt(wolfPrefab, worldRoot.transform, "WildWolf_1", new Vector3(90f, 0f, 0f));
            InstantiateAt(wolfPrefab, worldRoot.transform, "WildWolf_2", new Vector3(106f, 0f, 0f));
            InstantiateAt(wolfPrefab, worldRoot.transform, "WildWolf_3", new Vector3(124f, 0f, 0f));

            CreateResourceNode(worldRoot.transform, "Wood_T3", new Vector3(120f, 0f, 0f), cat?.PropWoodLog, ResourceType.Wood, 3, true);
            SpawnFauna(worldRoot.transform, "Deer_2", FaunaKind.Deer, new Vector3(130f, 0f, 0f), 4.0f);

            CreateCavePortal(worldRoot.transform, "CaveEntrancePortal", new Vector3(112f, 0f, 0f),
                new Vector3(242f, 1.2f, 0f), true, new Vector4(242f, 276f, 1.5f, 9f), cat?.PropCaveArch);

            BuildForestCavePocket(worldRoot.transform, cat);

            // TRAMO 4 (X: 134..156)
            var cp2 = InstantiateAt(cpPrefab, worldRoot.transform, "Checkpoint_2", new Vector3(148f, 0f, 0f));
            cp2.GetComponent<Checkpoint2D>().CheckpointId = "L1_CP2_PreBoss";
            Pickup2D.Spawn(new Vector3(144f, 1.0f, 0f), ResourceType.RawMeat, 1);

            // TRAMO 5 (X: 156..206) — Great Wolf Boss Arena
            CreateOneWayPlatform(worldRoot.transform, "BossArena_PlatL", 167f, 3.0f, 4.5f, cat?.TileForestPlatform);
            CreateOneWayPlatform(worldRoot.transform, "BossArena_PlatR", 185f, 3.0f, 4.5f, cat?.TileForestPlatform);

            var bossPrefab = CreateGreatWolfPrefab(cat);
            var bossGo = InstantiateAt(bossPrefab, worldRoot.transform, "GreatWolf_Boss", new Vector3(186f, 0f, 0f));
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
            trig.ArenaCameraCenter = new Vector2(176f, 3.8f);
            trig.ArenaOrthoSize = 7.4f;

            var exitGo = new GameObject("VictoryGate", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(VictoryGate2D));
            exitGo.transform.SetParent(worldRoot.transform, false);
            exitGo.transform.position = new Vector3(202f, 0f, 0f);
            exitGo.transform.localScale = Vector3.one * 1.4f;
            int interLayer = LayerMask.NameToLayer("Interactable");
            if (interLayer >= 0) exitGo.layer = interLayer;
            if (cat != null) exitGo.GetComponent<SpriteRenderer>().sprite = cat.PropExitSign;
            exitGo.GetComponent<BoxCollider2D>().size = new Vector2(2.2f, 2.6f);
            Sorting2DHelper.ApplyHierarchyOrder(exitGo.transform, Sorting2DHelper.BandInteractables);
        }

        static void BuildForestCavePocket(Transform parent, SpriteCatalog cat)
        {
            var caveRoot = new GameObject("ForestCavePocket");
            caveRoot.transform.SetParent(parent, false);

            for (int x = 232; x <= 284; x += 2)
            {
                for (int y = 0; y <= 10; y += 2)
                {
                    var bg = SpawnDecor(caveRoot.transform, $"CaveBg_{x}_{y}", cat?.TileCaveStone, new Vector3(x, y, 0f), Vector3.one, Sorting2DHelper.BandCaveBg);
                    if (bg != null) bg.color = new Color(0.32f, 0.34f, 0.42f, 1f);
                }
            }

            CreateGroundStrip(caveRoot.transform, "CaveFloor", 232f, 284f, -1.0f, 2.0f, cat?.TileCaveStone);
            CreateGroundStrip(caveRoot.transform, "CaveCeiling", 232f, 284f, 10.5f, 2.0f, cat?.TileCaveStone);
            CreateSolidWall(caveRoot.transform, "CaveWallL", 234f, 5f, 2f, 12f);
            CreateSolidWall(caveRoot.transform, "CaveWallR", 282f, 5f, 2f, 12f);

            CreateCavePortal(caveRoot.transform, "CaveExitPortal", new Vector3(239f, 0f, 0f),
                new Vector3(112f, 1.2f, 0f), false, new Vector4(8f, 204f, 1.5f, 12f), cat?.PropCaveArch);

            var skelPrefab = CreateSkeletonPrefab(cat);
            InstantiateAt(skelPrefab, caveRoot.transform, "Skeleton_1", new Vector3(255f, 0f, 0f));
            InstantiateAt(skelPrefab, caveRoot.transform, "Skeleton_2", new Vector3(270f, 0f, 0f));

            CreateResourceNode(caveRoot.transform, "CaveCoal_1", new Vector3(250f, 0f, 0f), cat?.PropOreCoal, ResourceType.Coal, 3, false);
            CreateResourceNode(caveRoot.transform, "CaveCoal_2", new Vector3(264f, 0f, 0f), cat?.PropOreCoal, ResourceType.Coal, 3, false);
            CreateResourceNode(caveRoot.transform, "CaveGold_1", new Vector3(276f, 0f, 0f), cat?.PropOreGold, ResourceType.Gold, 35, false);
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
            go.transform.localScale = Vector3.one * 1.6f;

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

        static void CreateGroundStrip(Transform parent, string name, float xStart, float xEnd, float centerY, float height, Sprite tile)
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
                // Top grass+dirt 1-unit tile strip (top edge aligns with centerY + height * 0.5f = 0)
                var topSrGo = new GameObject("TopTiles", typeof(SpriteRenderer));
                topSrGo.transform.SetParent(go.transform, false);
                topSrGo.transform.localPosition = new Vector3(0f, height * 0.5f - 0.5f, 0f);
                var sr = topSrGo.GetComponent<SpriteRenderer>();
                sr.sprite = tile;
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.size = new Vector2(width, 1.0f);
                Sorting2DHelper.ApplyOrder(sr, Sorting2DHelper.BandGround);

                // Solid sub-soil fill below the 1-unit tile so grass never repeats vertically
                if (height > 1.05f)
                {
                    var subGo = new GameObject("SubSoil", typeof(SpriteRenderer));
                    subGo.transform.SetParent(go.transform, false);
                    subGo.transform.localPosition = new Vector3(0f, -0.5f, 0f);
                    var subSr = subGo.GetComponent<SpriteRenderer>();
                    subSr.sprite = tile;
                    subSr.color = new Color(0.18f, 0.11f, 0.06f, 1f);
                    subSr.drawMode = SpriteDrawMode.Simple;
                    subGo.transform.localScale = new Vector3(width, height - 0.5f, 1f);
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
                sr.size = new Vector2(width, 0.5f);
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
            go.transform.localScale = new Vector3(1.5f, 3.2f, 1f);
            if (sp != null) go.GetComponent<SpriteRenderer>().sprite = sp;
            var col = go.GetComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 1.2f);
            col.size = new Vector2(1.1f, 3.0f);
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
            go.transform.localScale = Vector3.one * 1.65f;
            if (sp != null) go.GetComponent<SpriteRenderer>().sprite = sp;
            var col = go.GetComponent<BoxCollider2D>();
            col.offset = new Vector2(0f, 0.9f);
            col.size = new Vector2(2.0f, 2.2f);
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
            go.transform.localScale = Vector3.one * (kind == FaunaKind.Deer ? 1.15f : 0.95f);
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

            var topLeft = UiStyleFactory.CreatePanel(canvas.transform, "PlayerHudCard", new Vector2(460f, 146f), new Vector2(-700f, 445f), UiStyleFactory.PanelDark);
            if (cat != null && cat.IconHeart != null)
            {
                var hGo = new GameObject("HeartIcon", typeof(RectTransform), typeof(Image));
                hGo.transform.SetParent(topLeft.transform, false);
                var hRt = hGo.GetComponent<RectTransform>();
                hRt.anchoredPosition = new Vector2(-190f, 36f);
                hRt.sizeDelta = new Vector2(42f, 42f);
                hGo.GetComponent<Image>().sprite = cat.IconHeart;
                hGo.GetComponent<Image>().preserveAspect = true;
            }
            ui.PlayerHpFill = UiStyleFactory.CreateBar(topLeft.transform, "HpBar", new Vector2(30f, 36f), new Vector2(360f, 32f), new Color(0.18f, 0.06f, 0.06f, 1f), new Color(0.84f, 0.22f, 0.22f, 1f));
            ui.PlayerHpText = UiStyleFactory.CreateText(topLeft.transform, "HpText", "100 / 100", 20, Color.white, new Vector2(30f, 36f), new Vector2(200f, 28f), TextAlignmentOptions.Center, true);

            ui.DashFill = UiStyleFactory.CreateBar(topLeft.transform, "DashBar", new Vector2(-50f, -8f), new Vector2(200f, 18f), new Color(0.08f, 0.12f, 0.18f, 1f), Palette.RiverBlue);
            ui.DashLabelText = UiStyleFactory.CreateText(topLeft.transform, "DashLbl", "DASH LISTO", 16, Palette.UiCream, new Vector2(130f, -8f), new Vector2(140f, 22f), TextAlignmentOptions.Left);
            ui.GearText = UiStyleFactory.CreateText(topLeft.transform, "GearTxt", "Palo + Tapa de barril", 18, Palette.BrassGold, new Vector2(0f, -44f), new Vector2(420f, 28f), TextAlignmentOptions.Left);

            var topRight = UiStyleFactory.CreatePanel(canvas.transform, "ResourcesCard", new Vector2(540f, 118f), new Vector2(660f, 458f), UiStyleFactory.PanelDark);
            if (cat != null && cat.IconGold != null)
            {
                var gGo = new GameObject("GoldIcon", typeof(RectTransform), typeof(Image));
                gGo.transform.SetParent(topRight.transform, false);
                var gRt = gGo.GetComponent<RectTransform>();
                gRt.anchoredPosition = new Vector2(-230f, 24f);
                gRt.sizeDelta = new Vector2(36f, 36f);
                gGo.GetComponent<Image>().sprite = cat.IconGold;
                gGo.GetComponent<Image>().preserveAspect = true;
            }
            ui.GoldText = UiStyleFactory.CreateText(topRight.transform, "GoldText", "Oro: 0", 26, Palette.BrassGold, new Vector2(-10f, 24f), new Vector2(380f, 36f), TextAlignmentOptions.Left, true);
            ui.QuickResourcesText = UiStyleFactory.CreateText(topRight.transform, "QuickResText", "Madera: 0   Carbón: 0   Cuero: 0", 18, Palette.UiCream, new Vector2(0f, -18f), new Vector2(500f, 28f), TextAlignmentOptions.Center);
            UiStyleFactory.CreateText(topRight.transform, "ShortcutHint", "[TAB] Inventario   ·   [ESC] Pausa", 16, new Color(0.75f, 0.80f, 0.88f, 1f), new Vector2(0f, -43f), new Vector2(500f, 22f));

            var banner = UiStyleFactory.CreatePanel(canvas.transform, "ZoneBanner", new Vector2(720f, 76f), new Vector2(0f, 410f), UiStyleFactory.PanelDark);
            var bannerCg = banner.AddComponent<CanvasGroup>();
            bannerCg.alpha = 0f;
            ui.BannerGroup = bannerCg;
            ui.BannerText = UiStyleFactory.CreateText(banner.transform, "BannerText", "NIVEL 1: EL BOSQUE DE TUPU", 32, Palette.BrassGold, Vector2.zero, new Vector2(680f, 56f), TextAlignmentOptions.Center, true);
            banner.SetActive(false);

            ui.ToastText = UiStyleFactory.CreateText(canvas.transform, "ToastText", "", 24, Palette.ComicYellow, new Vector2(0f, 325f), new Vector2(820f, 44f), TextAlignmentOptions.Center, true);

            var prompt = UiStyleFactory.CreatePanel(canvas.transform, "InteractPrompt", new Vector2(460f, 54f), new Vector2(0f, -310f), UiStyleFactory.PanelDark);
            ui.PromptBox = prompt;
            ui.PromptText = UiStyleFactory.CreateText(prompt.transform, "PromptTxt", "[E] Interactuar", 22, Palette.ComicYellow, Vector2.zero, new Vector2(430f, 40f), TextAlignmentOptions.Center, true);

            var bossHud = UiStyleFactory.CreatePanel(canvas.transform, "BossHudRoot", new Vector2(860f, 92f), new Vector2(0f, -445f), UiStyleFactory.PanelDark);
            ui.BossHudRoot = bossHud;
            ui.BossNameText = UiStyleFactory.CreateText(bossHud.transform, "BossName", "GRAN LOBO — LÍDER DE LA MANADA", 24, Palette.BrassGold, new Vector2(0f, 24f), new Vector2(800f, 32f), TextAlignmentOptions.Center, true);
            ui.BossHpFill = UiStyleFactory.CreateBar(bossHud.transform, "BossHpBar", new Vector2(0f, -14f), new Vector2(780f, 28f), new Color(0.18f, 0.05f, 0.08f, 1f), new Color(0.88f, 0.24f, 0.16f, 1f));

            BuildPauseOverlay(canvas.transform, ui);
            BuildInventoryOverlay(canvas.transform, ui);
            BuildDefeatOverlay(canvas.transform, ui);
            BuildVictoryOverlay(canvas.transform, ui);

            PrefabUtility.SaveAsPrefabAsset(canvas.gameObject, "Assets/Prefabs/UI/GameplayHUD_Canvas.prefab");
        }

        static void BuildPauseOverlay(Transform root, GameplayUIManager ui)
        {
            var dim = UiStyleFactory.CreateFullStretchPanel(root, "PausePanel", new Color(0.03f, 0.05f, 0.09f, 0.82f));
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

            var sub = UiStyleFactory.CreatePanel(dim.transform, "PauseOptionsSubPanel", new Vector2(720f, 560f), Vector2.zero, UiStyleFactory.PanelCard);
            ui.PauseOptionsSubPanel = sub;
            var sHdr = UiStyleFactory.CreateText(sub.transform, "SubHeader", "OPCIONES Y CONTROLES", 34, Palette.BrassGold, new Vector2(0f, 232f), new Vector2(640f, 44f), TextAlignmentOptions.Center, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = sHdr, Key = "opt_title" });

            var lm = UiStyleFactory.CreateText(sub.transform, "LblM", "Volumen General", 20, Palette.UiCream, new Vector2(-150f, 165f), new Vector2(300f, 28f), TextAlignmentOptions.Left);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lm, Key = "opt_master" });
            ui.PauseMasterSlider = UiStyleFactory.CreateSlider(sub.transform, "PMaster", new Vector2(120f, 165f), new Vector2(300f, 28f));

            var lmu = UiStyleFactory.CreateText(sub.transform, "LblMu", "Volumen Música", 20, Palette.UiCream, new Vector2(-150f, 118f), new Vector2(300f, 28f), TextAlignmentOptions.Left);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lmu, Key = "opt_music" });
            ui.PauseMusicSlider = UiStyleFactory.CreateSlider(sub.transform, "PMusic", new Vector2(120f, 118f), new Vector2(300f, 28f));

            var ls = UiStyleFactory.CreateText(sub.transform, "LblS", "Volumen Efectos", 20, Palette.UiCream, new Vector2(-150f, 71f), new Vector2(300f, 28f), TextAlignmentOptions.Left);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = ls, Key = "opt_sfx" });
            ui.PauseSfxSlider = UiStyleFactory.CreateSlider(sub.transform, "PSfx", new Vector2(120f, 71f), new Vector2(300f, 28f));

            var (bLang, lLang) = UiStyleFactory.CreateButton(sub.transform, "BtnLangPause", "ES", new Vector2(0f, 14f), new Vector2(220f, 44f), UiStyleFactory.BtnPrimary, 22f);
            ui.PauseLangText = lLang;
            UnityEventTools.AddPersistentListener(bLang.onClick, ui.CycleLanguageFromPause);

            ui.PauseControlsBodyText = UiStyleFactory.CreateText(sub.transform, "CtrlBody", LocalizationTable.Get("ctrl_list"), 20, Palette.UiCream, new Vector2(0f, -110f), new Vector2(640f, 190f), TextAlignmentOptions.Left);

            var (bCloseSub, lCloseSub) = UiStyleFactory.CreateButton(sub.transform, "BtnCloseSub", "VOLVER", new Vector2(0f, -230f), new Vector2(240f, 46f), UiStyleFactory.BtnDanger, 22f);
            UnityEventTools.AddPersistentListener(bCloseSub.onClick, ui.OnOpenPauseOptionsClicked);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = lCloseSub, Key = "btn_back" });

            sub.SetActive(false);
            dim.SetActive(false);
        }

        static void BuildInventoryOverlay(Transform root, GameplayUIManager ui)
        {
            var dim = UiStyleFactory.CreateFullStretchPanel(root, "InventoryPanel", new Color(0.03f, 0.05f, 0.09f, 0.82f));
            ui.InventoryPanel = dim;

            var card = UiStyleFactory.CreatePanel(dim.transform, "InventoryCard", new Vector2(920f, 560f), Vector2.zero, UiStyleFactory.PanelDark);
            var hdr = UiStyleFactory.CreateText(card.transform, "InvTitle", "INVENTARIO Y EQUIPO", 38, Palette.BrassGold, new Vector2(0f, 222f), new Vector2(820f, 50f), TextAlignmentOptions.Center, true);
            ui.StaticBindings.Add(new LocalizedTextBinding { Target = hdr, Key = "inv_title" });

            ui.InventoryGearText = UiStyleFactory.CreateText(card.transform, "GearSummary", LocalizationTable.Get("inv_gear_summary"), 22, Palette.ComicYellow, new Vector2(0f, 140f), new Vector2(840f, 64f), TextAlignmentOptions.Center);
            ui.InventoryResourcesText = UiStyleFactory.CreateText(card.transform, "ResourcesBody", "", 24, Palette.UiCream, new Vector2(0f, -20f), new Vector2(820f, 240f), TextAlignmentOptions.Left);

            var (bClose, lClose) = UiStyleFactory.CreateButton(card.transform, "BtnCloseInv", "VOLVER", new Vector2(0f, -215f), new Vector2(260f, 52f), UiStyleFactory.BtnPrimary, 23f);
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
