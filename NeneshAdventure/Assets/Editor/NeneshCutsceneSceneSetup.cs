using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using NeneshAdventure.Core;
using NeneshAdventure.Cutscenes;

namespace NeneshAdventure.Editor
{
    public static class NeneshCutsceneSceneSetup
    {
        const string ScenePath = "Assets/Scenes/IntroCutsceneTest.unity";
        const string VolumeProfilePath = "Assets/Settings/NeneshCutsceneVolume.asset";
        const string MatFolder = "Assets/Materials/Cutscene";

        [MenuItem("Nenesh/Build 10s Hybrid Cutscene Scene")]
        public static void BuildScene()
        {
            Directory.CreateDirectory(MatFolder);
            Directory.CreateDirectory("Assets/Scenes");

            // Ensure TMP essentials exist before adding TextMeshProUGUI
            var tmpSettings = AssetDatabase.LoadAssetAtPath<Object>("Assets/TextMesh Pro/Resources/TMP Settings.asset");
            if (tmpSettings == null)
                TMP_PackageResourceImporter.ImportResources(true, false, false);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Quality tier: highest desktop tier
            if (QualitySettings.names.Length > 0)
                QualitySettings.SetQualityLevel(QualitySettings.names.Length - 1, true);
            Application.runInBackground = true;

            Shader toonShader = Shader.Find("Nenesh/ComicToon");
            Shader cutoutShader = Shader.Find("Nenesh/Cutout2D");
            Shader skyShader = Shader.Find("Nenesh/SkyGradient");
            if (toonShader == null || cutoutShader == null || skyShader == null)
                throw new System.Exception("Custom Nenesh shaders not found. Check Assets/Shaders/.");

            // Skybox & Ambient Gradient
            Material skyMat = CreateOrUpdateMaterial($"{MatFolder}/Mat_SkyGradient.mat", skyShader);
            skyMat.SetColor("_TopColor", Palette.SkyDayTop);
            skyMat.SetColor("_HorizonColor", Palette.SkyDayHorizon);
            skyMat.SetColor("_BottomColor", Palette.SkyDayBottom);
            skyMat.SetColor("_SunColor", Palette.SunWarmKey);
            RenderSettings.skybox = skyMat;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Palette.SkyDayTop;
            RenderSettings.ambientEquatorColor = Palette.SkyDayHorizon;
            RenderSettings.ambientGroundColor = Palette.WoodProp;

            // Main Light
            Light mainLight = Object.FindFirstObjectByType<Light>();
            if (mainLight != null)
            {
                mainLight.type = LightType.Directional;
                mainLight.color = Palette.SunWarmKey;
                mainLight.intensity = 1.25f;
                mainLight.shadows = LightShadows.Soft;
                mainLight.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
            }

            // Camera + Post-Processing
            Camera cam = Camera.main;
            var camData = cam.GetComponent<UniversalAdditionalCameraData>();
            if (camData == null) camData = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            camData.renderPostProcessing = true;
            camData.volumeLayerMask = ~0;
            cam.fieldOfView = 48f;
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 100f;

            // Global Volume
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
            bloom.threshold.overrideState = true; bloom.threshold.value = 0.9f;
            bloom.intensity.overrideState = true; bloom.intensity.value = 0.45f;
            bloom.scatter.overrideState = true; bloom.scatter.value = 0.65f;

            if (!profile.TryGet<Vignette>(out var vig)) vig = profile.Add<Vignette>(true);
            vig.intensity.overrideState = true; vig.intensity.value = 0.22f;
            vig.color.overrideState = true; vig.color.value = Palette.ShadowInk;

            if (!profile.TryGet<ColorAdjustments>(out var ca)) ca = profile.Add<ColorAdjustments>(true);
            ca.saturation.overrideState = true; ca.saturation.value = 14f;
            ca.contrast.overrideState = true; ca.contrast.value = 9f;

            EditorUtility.SetDirty(profile);
            vol.sharedProfile = profile;

            // Root Director
            var dirGo = new GameObject("HybridIntroDirector");
            var director = dirGo.AddComponent<HybridIntroDirector>();
            director.CameraRig = cam.transform;
            director.MainLight = mainLight;
            director.SkyMaterial = skyMat;

            // 2D Cutouts layered in 3D Z-space
            var cutoutMats = new System.Collections.Generic.List<Material>();
            cutoutMats.Add(SpawnCutout("Backdrop_Tupu2D", "Assets/Art/Cutouts/Backdrop_Tupu2D.png", cutoutShader, new Vector3(0f, 3.2f, 14.0f), 13.5f));
            cutoutMats.Add(SpawnCutout("Cloud_A", "Assets/Art/Cutouts/Cutout_CloudA.png", cutoutShader, new Vector3(-4.2f, 4.4f, 10.5f), 2.2f));
            cutoutMats.Add(SpawnCutout("Cloud_B", "Assets/Art/Cutouts/Cutout_CloudB.png", cutoutShader, new Vector3(4.0f, 4.1f, 11.2f), 2.0f));
            cutoutMats.Add(SpawnCutout("Cottage_2D", "Assets/Art/Cutouts/Cutout_Cottage.png", cutoutShader, new Vector3(-4.3f, 2.0f, 5.2f), 4.2f));
            cutoutMats.Add(SpawnCutout("Tree_2D", "Assets/Art/Cutouts/Cutout_Tree.png", cutoutShader, new Vector3(4.6f, 2.2f, 4.8f), 4.6f));
            cutoutMats.Add(SpawnCutout("Bush_FG_L", "Assets/Art/Cutouts/Cutout_Bush.png", cutoutShader, new Vector3(-3.9f, 0.35f, -3.1f), 1.65f));
            cutoutMats.Add(SpawnCutout("Bush_FG_R", "Assets/Art/Cutouts/Cutout_Bush.png", cutoutShader, new Vector3(3.9f, 0.35f, -3.0f), 1.60f, true));

            // 3D Cel-Shaded Stage Props
            var propsRoot = new GameObject("Stage3D");
            CreateToonBox("CobbleTrim", propsRoot.transform, new Vector3(0, -0.18f, 0.5f), new Vector3(11.7f, 0.08f, 5.4f), toonShader, Palette.WoodProp);
            CreateToonBox("StonePlaza", propsRoot.transform, new Vector3(0, -0.09f, 0.5f), new Vector3(11.5f, 0.18f, 5.2f), toonShader, Palette.CobbleWarm);

            // Table (behind actors at z = 1.35)
            var table = new GameObject("Table3D");
            table.transform.SetParent(propsRoot.transform);
            CreateToonBox("TableTop", table.transform, new Vector3(0, 0.88f, 1.35f), new Vector3(2.6f, 0.16f, 1.25f), toonShader, Palette.WoodProp);
            foreach (var lx in new[] { -1.05f, 1.05f })
            {
                foreach (var lz in new[] { -0.44f, 0.44f })
                    CreateToonBox("Leg", table.transform, new Vector3(lx, 0.43f, 1.35f + lz), new Vector3(0.18f, 0.85f, 0.18f), toonShader, Palette.LeatherBrown);
            }
            CreateToonCylinder("Bowl_L", table.transform, new Vector3(-0.55f, 1.05f, 1.30f), new Vector3(0.55f, 0.12f, 0.55f), toonShader, Palette.BrassGold);
            CreateToonCylinder("Bowl_R", table.transform, new Vector3(0.55f, 1.05f, 1.30f), new Vector3(0.55f, 0.12f, 0.55f), toonShader, Palette.BrassGold);

            // Barrel + removable lid + stick + crate
            CreateToonBox("Crate3D", propsRoot.transform, new Vector3(3.2f, 0.43f, 1.5f), new Vector3(0.85f, 0.85f, 0.85f), toonShader, Palette.WoodLight, Quaternion.Euler(0, 20f, 0));
            CreateToonCylinder("BarrelBody", propsRoot.transform, new Vector3(-2.7f, 0.54f, 0.25f), new Vector3(1.10f, 0.54f, 1.10f), toonShader, Palette.WoodProp);
            CreateToonCylinder("BarrelHoopBot", propsRoot.transform, new Vector3(-2.7f, 0.26f, 0.25f), new Vector3(1.14f, 0.06f, 1.14f), toonShader, Palette.RaiderSteel);
            CreateToonCylinder("BarrelHoopTop", propsRoot.transform, new Vector3(-2.7f, 0.82f, 0.25f), new Vector3(1.14f, 0.06f, 1.14f), toonShader, Palette.RaiderSteel);

            var lidWorld = CreateToonCylinder("BarrelLid_World", propsRoot.transform, new Vector3(-2.7f, 1.12f, 0.25f), new Vector3(1.08f, 0.06f, 1.08f), toonShader, Palette.WoodLight);
            var stickWorld = CreateToonCylinder("Stick_World", propsRoot.transform, new Vector3(-2.05f, 0.65f, 0.05f), new Vector3(0.11f, 0.74f, 0.11f), toonShader, Palette.WoodLight, Quaternion.Euler(5f, 0, 24f));
            director.BarrelLidWorld = lidWorld.transform;
            director.StickWorld = stickWorld.transform;

            // Actors (2.5D cutouts on 3D rigged bases + 3D sack/equipped props)
            var neneshRoot = new GameObject("NeneshRoot");
            cutoutMats.Add(SpawnCutout("Nenesh_Sprite", "Assets/Art/Cutouts/Cutout_Nenesh2D.png", cutoutShader, new Vector3(0, 1.02f, 0), 2.05f, parent: neneshRoot.transform));
            var eqLid = CreateToonCylinder("EquippedLid", neneshRoot.transform, new Vector3(-0.62f, 0.94f, -0.22f), new Vector3(1.05f, 0.06f, 1.05f), toonShader, Palette.WoodLight, Quaternion.Euler(82f, 20f, 10f));
            var eqStick = CreateToonCylinder("EquippedStick", neneshRoot.transform, new Vector3(0.62f, 1.32f, -0.22f), new Vector3(0.12f, 0.74f, 0.12f), toonShader, Palette.WoodLight, Quaternion.Euler(10f, 0, -34f));
            eqLid.SetActive(false);
            eqStick.SetActive(false);
            director.NeneshRoot = neneshRoot.transform;
            director.EquippedLid = eqLid.transform;
            director.EquippedStick = eqStick.transform;

            var sicseRoot = new GameObject("SicseRoot");
            cutoutMats.Add(SpawnCutout("Sicse_Sprite", "Assets/Art/Cutouts/Cutout_Sicse2D.png", cutoutShader, new Vector3(0, 0.69f, 0), 1.38f, flipX: true, parent: sicseRoot.transform));
            director.SicseRoot = sicseRoot.transform;

            var raiderRoot = new GameObject("RaiderRoot");
            cutoutMats.Add(SpawnCutout("Raider_Sprite", "Assets/Art/Cutouts/Cutout_Raider2D.png", cutoutShader, new Vector3(0, 1.12f, 0), 2.25f, parent: raiderRoot.transform));
            raiderRoot.SetActive(false);
            director.RaiderRoot = raiderRoot.transform;

            var sackRoot = CreateToonCylinder("Sack3D", null, new Vector3(0, 0.8f, 0), new Vector3(0.95f, 0.48f, 0.95f), toonShader, Palette.BurlapSack);
            sackRoot.SetActive(false);
            director.SackRoot = sackRoot.transform;

            // Arrows
            var arrows = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                var arr = new GameObject($"Arrow3D_{i}");
                CreateToonCylinder("Shaft", arr.transform, new Vector3(0, 0.55f, 0), new Vector3(0.07f, 0.55f, 0.07f), toonShader, Palette.WoodLight);
                CreateToonBox("Tip", arr.transform, new Vector3(0, 0.08f, 0), new Vector3(0.16f, 0.20f, 0.16f), toonShader, Palette.RaiderSteel);
                arr.transform.rotation = Quaternion.Euler(12f, 0, i % 2 == 0 ? -18f : 14f);
                arr.SetActive(false);
                arrows[i] = arr.transform;
            }
            director.ArrowDrops = arrows;
            director.CutoutMaterials = cutoutMats.ToArray();

            // ScreenSpaceCamera UI Canvas (visible in every capture path!)
            BuildOverlayUI(cam, director);

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log($"[NeneshCutsceneSceneSetup] Built {ScenePath}");
        }

        static Material SpawnCutout(string name, string texPath, Shader shader, Vector3 localPos, float worldHeight, bool flipX = false, Transform parent = null)
        {
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            float aspect = tex != null ? (float)tex.width / Mathf.Max(1, tex.height) : 1f;
            go.transform.localScale = new Vector3((flipX ? -1f : 1f) * worldHeight * aspect, worldHeight, 1f);

            var mat = CreateOrUpdateMaterial($"{MatFolder}/Mat_{name}.mat", shader);
            if (tex != null) mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetColor("_StormColor", Palette.ShadowBandTint);
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return mat;
        }

        static GameObject CreateToonBox(string name, Transform parent, Vector3 pos, Vector3 scale, Shader shader, Color color, Quaternion? rot = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (rot.HasValue) go.transform.localRotation = rot.Value;
            go.GetComponent<Renderer>().sharedMaterial = GetToonMat(name, shader, color);
            return go;
        }

        static GameObject CreateToonCylinder(string name, Transform parent, Vector3 pos, Vector3 scale, Shader shader, Color color, Quaternion? rot = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            if (parent != null) go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (rot.HasValue) go.transform.localRotation = rot.Value;
            go.GetComponent<Renderer>().sharedMaterial = GetToonMat(name, shader, color);
            return go;
        }

        static Material GetToonMat(string key, Shader shader, Color color)
        {
            string safe = key.Split('_')[0];
            var mat = CreateOrUpdateMaterial($"{MatFolder}/Mat_Toon_{safe}_{ColorUtility.ToHtmlStringRGB(color)}.mat", shader);
            mat.SetColor("_BaseColor", color);
            mat.SetColor("_ShadowTint", Palette.ShadowBandTint);
            mat.SetColor("_OutlineColor", Palette.ShadowInk);
            mat.SetColor("_RimColor", Palette.RimWarmGold);
            return mat;
        }

        static Material CreateOrUpdateMaterial(string assetPath, Shader shader)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, assetPath);
            }
            else
            {
                mat.shader = shader;
            }
            return mat;
        }

        static void BuildOverlayUI(Camera cam, HybridIntroDirector director)
        {
            var canvasGo = new GameObject("CutsceneCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 1f;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            canvasGo.AddComponent<GraphicRaycaster>();

            // Burst overlay
            var burstGo = new GameObject("BurstOverlay");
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
            director.BurstOverlay = burstCg;
            director.BurstRect = burstRect;

            // Letterbox bars
            CreateBar(canvasGo.transform, "TopBar", true);
            CreateBar(canvasGo.transform, "BottomBar", false);

            // Speech bubble "¡MEEEE!"
            var bubbleGo = new GameObject("SicseBubble");
            bubbleGo.transform.SetParent(canvasGo.transform, false);
            var bImg = bubbleGo.AddComponent<Image>();
            bImg.color = Palette.UiCream;
            var bRect = bubbleGo.GetComponent<RectTransform>();
            bRect.anchoredPosition = new Vector2(240f, 175f);
            bRect.sizeDelta = new Vector2(220f, 84f);
            var bCg = bubbleGo.AddComponent<CanvasGroup>();
            bCg.alpha = 0f;
            var bTxt = CreateStyledTMP("BubbleText", bubbleGo.transform, "¡MEEEE!", 34, Palette.AccentComic);
            director.BubbleGroup = bCg;

            // Subtitle
            var subGo = new GameObject("Subtitle");
            subGo.transform.SetParent(canvasGo.transform, false);
            var sRect = subGo.GetComponent<RectTransform>();
            sRect.anchorMin = new Vector2(0.5f, 0f); sRect.anchorMax = new Vector2(0.5f, 0f);
            sRect.anchoredPosition = new Vector2(0f, 64f);
            sRect.sizeDelta = new Vector2(960f, 48f);
            director.SubtitleText = CreateStyledTMP("SubtitleTMP", subGo.transform, "", 26, Palette.UiCream);

            // Title Slam
            var titleGo = new GameObject("TitleSlam");
            titleGo.transform.SetParent(canvasGo.transform, false);
            var tRect = titleGo.GetComponent<RectTransform>();
            tRect.anchorMin = new Vector2(0.5f, 1f); tRect.anchorMax = new Vector2(0.5f, 1f);
            tRect.anchoredPosition = new Vector2(0f, -105f);
            tRect.sizeDelta = new Vector2(900f, 96f);
            var tCg = titleGo.AddComponent<CanvasGroup>();
            tCg.alpha = 0f;
            CreateStyledTMP("TitleTMP", titleGo.transform, "NENESH ADVENTURE", 58, Palette.ComicYellow);
            director.TitleGroup = tCg;
            director.TitleRect = tRect;

            // Iris fade
            var irisGo = new GameObject("IrisOverlay");
            irisGo.transform.SetParent(canvasGo.transform, false);
            var irisImg = irisGo.AddComponent<Image>();
            irisImg.color = new Color(Palette.ShadowInk.r, Palette.ShadowInk.g, Palette.ShadowInk.b, 0f);
            var iRect = irisGo.GetComponent<RectTransform>();
            iRect.anchorMin = Vector2.zero; iRect.anchorMax = Vector2.one;
            iRect.offsetMin = Vector2.zero; iRect.offsetMax = Vector2.zero;
            director.IrisOverlay = irisImg;
        }

        static void CreateBar(Transform parent, string name, bool top)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var img = go.AddComponent<Image>();
            img.color = Palette.ShadowInk;
            var r = go.GetComponent<RectTransform>();
            r.anchorMin = new Vector2(0f, top ? 1f : 0f);
            r.anchorMax = new Vector2(1f, top ? 1f : 0f);
            r.pivot = new Vector2(0.5f, top ? 1f : 0f);
            r.sizeDelta = new Vector2(0f, 34f);
        }

        static TextMeshProUGUI CreateStyledTMP(string name, Transform parent, string text, float size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var r = go.AddComponent<RectTransform>();
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
            r.offsetMin = Vector2.zero; r.offsetMax = Vector2.zero;
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.fontStyle = FontStyles.Bold;
            tmp.characterSpacing = 3f;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.outlineWidth = 0.2f;
            tmp.outlineColor = Palette.ShadowInk;
            return tmp;
        }
    }
}
