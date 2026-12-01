using System;
using UnityEngine;
using UnityEngine.UI;
using NeneshAdventure.Core;

namespace NeneshAdventure.Cutscenes
{
    /// <summary>
    /// Deterministic 87.00-second (01:27) director for C1: Nenesh Adventure Initial Cutscene.
    /// Drives all 8 narrative shots in hybrid 2D+3D Cuphead x Hi-Fi Rush style via ApplyAtTime(t),
    /// ensuring 100% frame-accurate synchronization with external narrator & voice tracks.
    /// </summary>
    public class C1IntroCutsceneDirector : MonoBehaviour
    {
        [Serializable]
        public struct VoiceCueSlot
        {
            public string CueId;
            public float StartTime;
            public float WindowEndTime;
            public AudioClip ExternalVoiceClip;
            [HideInInspector] public bool Triggered;
        }

        public const float TotalDuration = 87.0f;
        public const float FreezeFrameTime = 84.0f;

        [Header("Playback")]
        public bool AutoPlay = true;
        public float Elapsed { get; private set; }
        public bool IsFinished => Elapsed >= TotalDuration;

        [Header("Core Scene Rig")]
        public Transform CameraTransform;
        public Camera MainCamera;
        public Light MainLight;
        public Light FirePointLight;
        public Material SkyMaterial;
        public Material[] CutoutMaterials;

        [Header("Stage Roots")]
        public GameObject ValleyStageRoot;
        public GameObject VillageStageRoot;
        public GameObject ForestStageRoot;

        [Header("Shot 1 - Valley Overlook (X = -120)")]
        public Transform[] ValleyClouds;
        public ComicQuadrupedRig ValleyDeerA;
        public ComicQuadrupedRig ValleyDeerB;
        public Transform[] ValleyBirds;

        [Header("Shots 2, 3, 5 - Tupu Village Plaza (X = 0)")]
        public ComicHumanoidRig VillagerEaterA;
        public ComicHumanoidRig VillagerEaterB;
        public ComicHumanoidRig VillagerSmith;
        public ComicHumanoidRig VillagerCarrier;
        public Transform CarriedCrateVillage;
        public ComicHumanoidRig AlertWomanVillage;
        public Transform ScreamWaveQuad;
        public ComicHumanoidRig NeneshVillage;
        public Transform NeneshCameoBarrel;
        public Transform NeneshRevealCard2D;
        public ComicQuadrupedRig SicseVillage;
        public Transform ChickenVillage;
        public Transform[] DustPuffsVillage;
        public Transform CatapultBoulder;
        public Transform TallTowerRoofIntact;
        public Transform TallTowerRoofBroken;
        public Transform[] TowerDebrisChunks;
        public Transform TowerImpactDust;

        [Header("Shots 4, 6, 7, 8 - Village-Forest Border (X = +120)")]
        public ComicQuadrupedRig SicseForest;
        public Transform ChickenForest;
        public Transform[] ForestHideBushes;
        public Transform ForestTripDust;
        public Transform ShadowRaidersCard2D;
        public ComicHumanoidRig[] ShadowRaiders3D;
        public Transform AmbushSack3D;

        public ComicHumanoidRig[] RaidAttackers;
        public ComicHumanoidRig[] BorderVillagers;
        public Transform[] StolenLootProps;
        public Transform[] FirePlumesBorder;

        public ComicHumanoidRig NeneshBorder;
        public ComicHumanoidRig RaiderCaptor;
        public Transform StruggleSackRoot;
        public Transform RopeKnot3D;
        public ComicQuadrupedRig SicseHeadInSack;
        public Transform StruggleDustQuad;

        public Transform WorldBarrelLid;
        public Transform WorldForestStick;
        public Transform EquippedBarrelLid;
        public Transform EquippedForestStick;

        [Header("UI Overlays (Clean Freeze-Frame & Comic Impact)")]
        public CanvasGroup BurstOverlay;
        public RectTransform BurstRect;
        public Image FadeOverlay;

        [Header("External Voice Synchronization Slots (Leave empty until recorded)")]
        public VoiceCueSlot[] VoiceCueSlots;

        [Header("Materials Reference")]
        public Material BadgeExclaimMat;
        public Material BadgeQuestionMat;

        AudioSource _backingSource;
        AudioSource _voiceSource;

        void Awake()
        {
            _backingSource = gameObject.AddComponent<AudioSource>();
            _backingSource.playOnAwake = false;
            _backingSource.spatialBlend = 0f;
            _backingSource.loop = false;

            _voiceSource = gameObject.AddComponent<AudioSource>();
            _voiceSource.playOnAwake = false;
            _voiceSource.spatialBlend = 0f;
            _voiceSource.loop = false;
        }

        void Start()
        {
            if (AutoPlay)
                StartPlayback();
        }

        public void StartPlayback()
        {
            Elapsed = 0f;
            ResetVoiceTriggers();
            if (_backingSource != null)
            {
                _backingSource.clip = CutsceneBackingAudio.GetOrCreateBackingClip();
                _backingSource.time = 0f;
                _backingSource.Play();
            }
            ApplyAtTime(0f);
        }

        void ResetVoiceTriggers()
        {
            if (VoiceCueSlots == null) return;
            for (int i = 0; i < VoiceCueSlots.Length; i++)
                VoiceCueSlots[i].Triggered = false;
        }

        void Update()
        {
            if (!AutoPlay) return;
            Elapsed = Mathf.Min(Elapsed + Time.deltaTime, TotalDuration);
            TriggerExternalVoiceSlots(Elapsed);
            ApplyAtTime(Elapsed);
        }

        void TriggerExternalVoiceSlots(float t)
        {
            if (VoiceCueSlots == null || _voiceSource == null) return;
            for (int i = 0; i < VoiceCueSlots.Length; i++)
            {
                if (!VoiceCueSlots[i].Triggered && t >= VoiceCueSlots[i].StartTime)
                {
                    VoiceCueSlots[i].Triggered = true;
                    if (VoiceCueSlots[i].ExternalVoiceClip != null)
                        _voiceSource.PlayOneShot(VoiceCueSlots[i].ExternalVoiceClip, 1.0f);
                }
            }
        }

        /// <summary>
        /// Pure deterministic scene evaluation at exact timestamp rawTime in [0 .. 87.0].
        /// Can be scrubbed in Editor or stepped frame-by-frame at 30.00 fps for exact video export.
        /// </summary>
        public void ApplyAtTime(float rawTime)
        {
            rawTime = Mathf.Clamp(rawTime, 0f, TotalDuration);
            // Freeze world motion cleanly from 84.00s to 87.00s!
            float t = rawTime >= FreezeFrameTime ? FreezeFrameTime : rawTime;

            int shot = GetShotIndex(t);
            SetActiveSafe(ValleyStageRoot, shot == 1);
            SetActiveSafe(VillageStageRoot, shot == 2 || shot == 3 || shot == 5);
            SetActiveSafe(ForestStageRoot, shot == 4 || shot == 6 || shot == 7 || shot == 8);

            ApplyAtmosphere(t, shot);
            HideTransientProps();

            switch (shot)
            {
                case 1: EvalShot1_ValleyOverlook(t); break;
                case 2: EvalShot2_VillageDailyLife(t); break;
                case 3: EvalShot3_NeneshAndSicse(t); break;
                case 4: EvalShot4_ForestTripAndShadows(t); break;
                case 5: EvalShot5_BoulderAndWomanAlert(t); break;
                case 6: EvalShot6_BorderRaidChaos(t); break;
                case 7: EvalShot7_SearchAndSackStruggle(t); break;
                case 8: EvalShot8_ImprovisedWeaponsAndFreeze(t, rawTime); break;
            }

            ApplyOverlays(rawTime);
        }

        public static int GetShotIndex(float t)
        {
            if (t < 9.0f) return 1;
            if (t < 18.0f) return 2;
            if (t < 30.0f) return 3;
            if (t < 43.0f) return 4;
            if (t < 53.0f) return 5;
            if (t < 64.0f) return 6;
            if (t < 78.0f) return 7;
            return 8;
        }

        void ApplyAtmosphere(float t, int shot)
        {
            float storm = 0f;
            float fireGlow = 0f;

            if (shot == 4 && t >= 37.2f)
                storm = Ease.InOutSmooth((t - 37.2f) / 3.2f) * 0.82f;
            else if (shot == 5 && t >= 44.4f)
                storm = Ease.OutCubic((t - 44.4f) / 3.5f) * 0.45f;
            else if (shot >= 6)
            {
                storm = 0.85f;
                fireGlow = shot == 6 ? Ease.InOutSmooth((t - 56.0f) / 5.0f) : 1.0f;
            }

            if (MainLight != null)
            {
                Color targetLight = Color.Lerp(Palette.SunWarmKey, Palette.StormKey, storm);
                targetLight = Color.Lerp(targetLight, Palette.FireRimGlow, fireGlow * 0.38f);
                MainLight.color = targetLight;
                MainLight.intensity = Mathf.Lerp(1.25f, 0.92f, storm) + fireGlow * 0.16f;
                MainLight.transform.rotation = shot == 8
                    ? Quaternion.Euler(34f, -135f, 0f)
                    : Quaternion.Euler(42f, -35f, 0f);
            }

            if (FirePointLight != null)
            {
                bool fireOn = shot >= 6 && fireGlow > 0.05f;
                SetActiveSafe(FirePointLight.gameObject, fireOn);
                if (fireOn)
                {
                    float flicker = 1.0f + 0.18f * Mathf.Sin(t * 23f) + 0.10f * Mathf.Cos(t * 37f);
                    FirePointLight.intensity = 6.5f * fireGlow * flicker;
                    FirePointLight.color = Palette.FireOrange;
                }
            }

            if (SkyMaterial != null)
            {
                Color top = Color.Lerp(Palette.SkyDayTop, Palette.SkyStormTop, storm);
                Color hor = Color.Lerp(Palette.SkyDayHorizon,
                    Color.Lerp(Palette.SkyStormHorizon, Palette.SkyFireHorizon, fireGlow), storm);
                Color bot = Color.Lerp(Palette.SkyDayBottom, Palette.SkyStormBottom, storm);
                SkyMaterial.SetColor("_TopColor", top);
                SkyMaterial.SetColor("_HorizonColor", hor);
                SkyMaterial.SetColor("_BottomColor", bot);
            }

            if (CutoutMaterials != null)
            {
                for (int i = 0; i < CutoutMaterials.Length; i++)
                {
                    if (CutoutMaterials[i] != null)
                        CutoutMaterials[i].SetFloat("_StormAmount", storm * 0.55f);
                }
            }
        }

        void HideTransientProps()
        {
            SetActiveSafe(ScreamWaveQuad, false);
            SetActiveSafe(NeneshRevealCard2D, false);
            SetActiveSafe(CatapultBoulder, false);
            SetActiveSafe(TowerImpactDust, false);
            SetActiveSafe(ForestTripDust, false);
            SetActiveSafe(ShadowRaidersCard2D, false);
            SetActiveSafe(AmbushSack3D, false);
            SetActiveSafe(StruggleSackRoot, false);
            SetActiveSafe(StruggleDustQuad, false);
            if (SicseHeadInSack != null) SetActiveSafe(SicseHeadInSack.gameObject, false);

            if (DustPuffsVillage != null)
                for (int i = 0; i < DustPuffsVillage.Length; i++)
                    SetActiveSafe(DustPuffsVillage[i], false);

            if (ShadowRaiders3D != null)
                for (int i = 0; i < ShadowRaiders3D.Length; i++)
                    if (ShadowRaiders3D[i] != null) SetActiveSafe(ShadowRaiders3D[i].gameObject, false);
        }

        // =====================================================================
        // TOMA 1 (00:00 - 00:09): Valle de Tupu + Flora/Fauna + Zoom lento
        // =====================================================================
        void EvalShot1_ValleyOverlook(float t)
        {
            float u = Ease.InOutSmooth(t / 9.0f);
            Vector3 org = new Vector3(-120f, 0f, 0f);

            SetCam(
                org + Vector3.Lerp(new Vector3(0f, 4.9f, -5.2f), new Vector3(0f, 3.25f, 4.8f), u),
                Vector3.Lerp(new Vector3(7.5f, 0f, 0f), new Vector3(4.5f, 0f, 0f), u),
                Mathf.Lerp(50f, 39f, u));

            if (ValleyDeerA != null)
            {
                ValleyDeerA.transform.position = org + new Vector3(-4.4f, 0.05f, 7.2f);
                ValleyDeerA.transform.rotation = Quaternion.Euler(0f, 118f, 0f);
                ValleyDeerA.PoseGrazeIdle(t, 0.0f);
            }
            if (ValleyDeerB != null)
            {
                ValleyDeerB.transform.position = org + new Vector3(4.6f, 0.05f, 8.8f);
                ValleyDeerB.transform.rotation = Quaternion.Euler(0f, -112f, 0f);
                ValleyDeerB.PoseGrazeIdle(t, 1.8f);
            }

            if (ValleyClouds != null)
            {
                for (int i = 0; i < ValleyClouds.Length; i++)
                {
                    if (ValleyClouds[i] == null) continue;
                    float dir = i % 2 == 0 ? 1f : -1f;
                    ValleyClouds[i].position = org + new Vector3((i == 0 ? -8.5f : 8.2f) + dir * t * 0.28f, 10.2f + i * 0.8f, 26f + i * 1.5f);
                }
            }

            if (ValleyBirds != null)
            {
                for (int i = 0; i < ValleyBirds.Length; i++)
                {
                    if (ValleyBirds[i] == null) continue;
                    float bt = t * 1.25f + i * 0.85f;
                    float bx = Mathf.Lerp(-9.5f, 9.5f, (bt % 11f) / 11f);
                    float by = 5.4f + i * 0.65f + Mathf.Sin(t * 6.5f + i) * 0.25f;
                    float bz = 11.5f + i * 1.8f;
                    ValleyBirds[i].position = org + new Vector3(bx, by, bz);
                    float flap = 1f + 0.35f * Mathf.Sin(t * 16f + i * 2f);
                    ValleyBirds[i].localScale = new Vector3(0.45f, 0.16f * flap, 0.35f);
                }
            }
        }

        // =====================================================================
        // TOMA 2 (00:09 - 00:18): Vida tranquila dentro de la aldea Tupu
        // =====================================================================
        void EvalShot2_VillageDailyLife(float t)
        {
            float lt = t - 9.0f;
            float u = Ease.InOutSmooth(lt / 9.0f);

            SetTowerIntact(true);
            SetActiveSafe(NeneshVillage != null ? NeneshVillage.gameObject : null, false);
            SetActiveSafe(SicseVillage != null ? SicseVillage.gameObject : null, false);
            SetActiveSafe(ChickenVillage, false);

            SetCam(
                Vector3.Lerp(new Vector3(-2.6f, 2.15f, -6.6f), new Vector3(2.2f, 1.95f, -6.0f), u),
                Vector3.Lerp(new Vector3(7f, 8f, 0f), new Vector3(6f, -8f, 0f), u),
                46f);

            PlaceVillageResidentsPeaceful(t, lt);
        }

        void PlaceVillageResidentsPeaceful(float t, float walkProgress)
        {
            if (VillagerEaterA != null)
            {
                SetActiveSafe(VillagerEaterA.gameObject, true);
                VillagerEaterA.transform.position = new Vector3(-3.35f, 0f, 1.85f);
                VillagerEaterA.transform.rotation = Quaternion.Euler(0f, 112f, 0f);
                VillagerEaterA.PoseEatAndChat(t, 0f);
            }
            if (VillagerEaterB != null)
            {
                SetActiveSafe(VillagerEaterB.gameObject, true);
                VillagerEaterB.transform.position = new Vector3(-1.45f, 0f, 1.85f);
                VillagerEaterB.transform.rotation = Quaternion.Euler(0f, -112f, 0f);
                VillagerEaterB.PoseEatAndChat(t, 1.6f);
            }
            if (VillagerSmith != null)
            {
                SetActiveSafe(VillagerSmith.gameObject, true);
                VillagerSmith.transform.position = new Vector3(3.15f, 0f, 2.35f);
                VillagerSmith.transform.rotation = Quaternion.Euler(0f, 195f, 0f);
                VillagerSmith.PoseWorkCarryOrChop(t, false);
            }
            if (VillagerCarrier != null)
            {
                SetActiveSafe(VillagerCarrier.gameObject, true);
                float cx = Mathf.Lerp(-4.2f, 3.8f, (walkProgress % 9.5f) / 9.5f);
                VillagerCarrier.transform.position = new Vector3(cx, 0f, -0.35f);
                VillagerCarrier.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                VillagerCarrier.PoseWorkCarryOrChop(t, true);
                if (CarriedCrateVillage != null)
                {
                    SetActiveSafe(CarriedCrateVillage, true);
                    CarriedCrateVillage.position = VillagerCarrier.transform.position + new Vector3(0.42f, 1.02f + Mathf.Abs(Mathf.Sin(t * 7.5f)) * 0.06f, 0f);
                }
            }
            if (AlertWomanVillage != null)
            {
                SetActiveSafe(AlertWomanVillage.gameObject, true);
                AlertWomanVillage.transform.position = new Vector3(0.85f, 0f, 2.65f);
                AlertWomanVillage.transform.rotation = Quaternion.Euler(0f, 185f, 0f);
                AlertWomanVillage.PoseIdleLively(t, 0.7f);
            }
        }

        // =====================================================================
        // TOMA 3 (00:18 - 00:30): Cameo de Nenesh -> Nenesh trabajando -> Sicse y gallina
        // =====================================================================
        void EvalShot3_NeneshAndSicse(float t)
        {
            SetTowerIntact(true);
            PlaceVillageResidentsPeaceful(t, t - 16f);

            // Sub-shot 3A (18.0 - 21.6s): Discreet background appearance before formal presentation!
            if (t < 21.6f)
            {
                float u = Ease.InOutSmooth((t - 18.0f) / 3.6f);
                SetCam(
                    Vector3.Lerp(new Vector3(-1.4f, 1.72f, -4.8f), new Vector3(-0.3f, 1.72f, -4.4f), u),
                    new Vector3(4f, 10f, 0f),
                    45f);

                if (AlertWomanVillage != null)
                    AlertWomanVillage.transform.position = new Vector3(2.25f, 0f, 2.75f);
                if (VillagerCarrier != null)
                    VillagerCarrier.transform.position = new Vector3(Mathf.Lerp(-4.5f, -2.2f, u), 0f, -0.55f);
                if (CarriedCrateVillage != null && VillagerCarrier != null)
                    CarriedCrateVillage.position = VillagerCarrier.transform.position + new Vector3(0.42f, 1.02f, 0f);

                if (NeneshVillage != null)
                {
                    SetActiveSafe(NeneshVillage.gameObject, true);
                    float nx = Mathf.Lerp(2.1f, -0.4f, u);
                    NeneshVillage.transform.position = new Vector3(nx, 0f, 3.6f);
                    NeneshVillage.transform.rotation = Quaternion.Euler(0f, -95f, 0f);
                    NeneshVillage.PoseWorkCarryOrChop(t, true);
                    if (NeneshCameoBarrel != null)
                    {
                        SetActiveSafe(NeneshCameoBarrel, true);
                        NeneshCameoBarrel.position = NeneshVillage.transform.position + new Vector3(-0.42f, 1.12f, 0f);
                    }
                }
                SetActiveSafe(SicseVillage != null ? SicseVillage.gameObject : null, false);
                SetActiveSafe(ChickenVillage, false);
            }
            // Sub-shot 3B (21.6 - 25.2s): Heroic smooth reveal of Nenesh working!
            else if (t < 25.2f)
            {
                float lt = t - 21.6f;
                float zoomU = Ease.OutBack(Mathf.Clamp01(lt / 0.55f));
                SetCam(
                    Vector3.Lerp(new Vector3(0.15f, 1.65f, -3.9f), new Vector3(0.15f, 1.48f, -2.85f), zoomU),
                    new Vector3(4f, 0f, 0f),
                    43f);

                SetActiveSafe(CarriedCrateVillage, false);
                if (VillagerCarrier != null) SetActiveSafe(VillagerCarrier.gameObject, false);

                if (NeneshVillage != null)
                {
                    SetActiveSafe(NeneshVillage.gameObject, true);
                    NeneshVillage.transform.position = new Vector3(0.15f, 0f, 0.25f);
                    NeneshVillage.transform.rotation = Quaternion.Euler(0f, 174f, 0f);
                    NeneshVillage.PoseWorkCarryOrChop(t, false);
                    SetActiveSafe(NeneshCameoBarrel, true);
                    if (NeneshCameoBarrel != null)
                        NeneshCameoBarrel.position = new Vector3(0.85f, 0.52f, 0.15f);
                }

                // Hybrid 2D comic character card pop behind Nenesh on entrance!
                if (NeneshRevealCard2D != null && lt < 0.95f)
                {
                    SetActiveSafe(NeneshRevealCard2D, true);
                    float pop = Ease.OutBack(Mathf.Clamp01(lt / 0.28f));
                    NeneshRevealCard2D.position = new Vector3(-0.85f, 1.15f, 0.85f);
                    NeneshRevealCard2D.localScale = Vector3.one * (1.55f * pop);
                }

                SetActiveSafe(SicseVillage != null ? SicseVillage.gameObject : null, false);
                SetActiveSafe(ChickenVillage, false);
            }
            // Sub-shot 3C (25.2 - 30.0s): Sicse chasing the panicked Chicken across the plaza!
            else
            {
                float lt = t - 25.2f;
                float u = lt / 4.8f;

                SetCam(
                    Vector3.Lerp(new Vector3(-2.4f, 1.25f, -4.8f), new Vector3(2.8f, 1.25f, -4.6f), Ease.InOutSmooth(u)),
                    new Vector3(6f, Mathf.Lerp(-8f, 12f, u), 0f),
                    46f);

                if (NeneshVillage != null)
                {
                    SetActiveSafe(NeneshVillage.gameObject, true);
                    NeneshVillage.transform.position = new Vector3(-0.6f, 0f, 1.6f);
                    NeneshVillage.transform.rotation = Quaternion.Euler(0f, 155f, 0f);
                    NeneshVillage.PoseIdleLively(t, 0f);
                    SetActiveSafe(NeneshCameoBarrel, false);
                }

                float chicX = Mathf.Lerp(-4.4f, 5.8f, u);
                float sicseX = Mathf.Lerp(-6.0f, 4.1f, u);

                if (ChickenVillage != null)
                {
                    SetActiveSafe(ChickenVillage, true);
                    float hop = Mathf.Abs(Mathf.Sin(t * 20f)) * 0.36f;
                    ChickenVillage.position = new Vector3(chicX, 0.45f + hop, -0.75f);
                    //Cutout_Chicken2D beaks left by default; negative X scale flips it to run RIGHT (+X)!
                    ChickenVillage.localScale = new Vector3(-0.92f, 0.92f + hop * 0.18f, 1f);
                    ChickenVillage.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 24f) * 8f);
                }

                if (SicseVillage != null)
                {
                    SetActiveSafe(SicseVillage.gameObject, true);
                    SicseVillage.transform.position = new Vector3(sicseX, 0f, -0.75f);
                    SicseVillage.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                    SicseVillage.PoseGallopChase(t, 16f);
                }

                // Trailing 2D dust puffs!
                if (DustPuffsVillage != null)
                {
                    for (int i = 0; i < DustPuffsVillage.Length; i++)
                    {
                        if (DustPuffsVillage[i] == null) continue;
                        SetActiveSafe(DustPuffsVillage[i], true);
                        float pulse = 0.55f + 0.35f * Mathf.Abs(Mathf.Sin(t * 12f + i * 1.4f));
                        DustPuffsVillage[i].position = new Vector3(sicseX - 0.85f - i * 0.75f, 0.35f + i * 0.08f, -0.85f);
                        DustPuffsVillage[i].localScale = new Vector3(pulse * 1.2f, pulse * 0.9f, 1f);
                    }
                }
            }
        }

        // =====================================================================
        // TOMA 4 (00:30 - 00:43): Bosque -> Tropiezo de Sicse -> Gallina huye -> Sombras capturan
        // =====================================================================
        void EvalShot4_ForestTripAndShadows(float t)
        {
            Vector3 org = new Vector3(120f, 0f, 0f);
            SetBorderCrowdActive(false);
            SetActiveSafe(NeneshBorder != null ? NeneshBorder.gameObject : null, false);
            SetActiveSafe(RaiderCaptor != null ? RaiderCaptor.gameObject : null, false);
            SetActiveSafe(WorldBarrelLid, true);
            SetActiveSafe(WorldForestStick, true);

            // 4A (30.0 - 33.45s): Chasing out of village into forest
            if (t < 33.45f)
            {
                float u = (t - 30.0f) / 3.45f;
                SetCam(
                    org + Vector3.Lerp(new Vector3(-5.2f, 1.55f, -5.2f), new Vector3(0.4f, 1.45f, -4.8f), Ease.InOutSmooth(u)),
                    new Vector3(6f, 8f, 0f),
                    46f);

                if (ChickenForest != null)
                {
                    SetActiveSafe(ChickenForest, true);
                    float hop = Mathf.Abs(Mathf.Sin(t * 21f)) * 0.38f;
                    ChickenForest.position = org + new Vector3(Mathf.Lerp(-5.4f, 3.2f, u), 0.45f + hop, 0.25f);
                    ChickenForest.localScale = new Vector3(-0.92f, 0.95f, 1f);
                }
                if (SicseForest != null)
                {
                    SetActiveSafe(SicseForest.gameObject, true);
                    SicseForest.transform.position = org + new Vector3(Mathf.Lerp(-7.0f, 0.35f, u), 0f, 0.25f);
                    SicseForest.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                    SicseForest.PoseGallopChase(t, 16.5f);
                }
            }
            // 4B (33.45 - 35.60s): Sicse trips on root; Chicken dives into bushes and vanishes!
            else if (t < 35.60f)
            {
                float tripU = (t - 33.45f) / 2.15f;
                float shake = (t >= 33.75f && t <= 34.25f) ? 0.16f * Mathf.Exp(-(t - 33.75f) * 9f) : 0f;
                SetCam(
                    org + new Vector3(1.4f + Mathf.Sin(t * 70f) * shake, 1.38f + Mathf.Cos(t * 85f) * shake, -4.3f),
                    new Vector3(6f, 10f, 0f),
                    44f);

                if (SicseForest != null)
                {
                    SetActiveSafe(SicseForest.gameObject, true);
                    float skidX = Mathf.Lerp(0.35f, 1.55f, Ease.OutCubic(Mathf.Clamp01(tripU * 1.8f)));
                    SicseForest.transform.position = org + new Vector3(skidX, 0f, 0.25f);
                    SicseForest.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                    SicseForest.PoseComedicTrip(tripU);
                }

                if (ForestTripDust != null && tripU > 0.22f && tripU < 0.85f)
                {
                    SetActiveSafe(ForestTripDust, true);
                    float ds = Mathf.Sin(((tripU - 0.22f) / 0.63f) * Mathf.PI) * 1.65f;
                    ForestTripDust.position = org + new Vector3(1.55f, 0.45f, -0.15f);
                    ForestTripDust.localScale = new Vector3(ds * 1.25f, ds * 0.9f, 1f);
                }

                // Chicken dives into bushes at x = 3.85 and disappears at t = 34.55s!
                bool chickenStillVisible = t < 34.55f;
                if (ChickenForest != null)
                {
                    SetActiveSafe(ChickenForest, chickenStillVisible);
                    if (chickenStillVisible)
                    {
                        float cu = (t - 33.45f) / 1.10f;
                        ChickenForest.position = org + new Vector3(Mathf.Lerp(3.2f, 4.15f, cu), 0.45f + Mathf.Sin(cu * Mathf.PI) * 0.45f, 0.55f);
                        ChickenForest.localScale = Vector3.Lerp(new Vector3(-0.92f, 0.92f, 1f), new Vector3(-0.25f, 0.25f, 1f), cu * cu);
                    }
                }
                // Rustle bushes when chicken dives in!
                if (ForestHideBushes != null && t >= 34.15f && t <= 35.15f)
                {
                    for (int i = 0; i < ForestHideBushes.Length; i++)
                    {
                        if (ForestHideBushes[i] == null) continue;
                        float r = Mathf.Sin(t * 42f + i * 2f) * 7f * Mathf.Exp(-(t - 34.15f) * 2.5f);
                        ForestHideBushes[i].localRotation = Quaternion.Euler(0f, 0f, r);
                    }
                }
            }
            // 4C & 4D (35.60 - 43.00s): Sicse searches '?' -> Shadows emerge & capture her!
            else
            {
                SetActiveSafe(ChickenForest, false);
                bool shadowsActive = t >= 37.6f;
                float u = Ease.InOutSmooth((t - 35.6f) / 7.4f);

                SetCam(
                    org + Vector3.Lerp(new Vector3(1.8f, 1.35f, -3.8f), new Vector3(1.85f, 1.48f, -3.25f), u),
                    new Vector3(6f, 2f, 0f),
                    43f);

                bool capturedInSack = t >= 41.55f;
                if (SicseForest != null)
                {
                    SetActiveSafe(SicseForest.gameObject, !capturedInSack);
                    if (!capturedInSack)
                    {
                        SicseForest.transform.position = org + new Vector3(1.75f, 0f, 0.25f);
                        SicseForest.transform.rotation = Quaternion.Euler(0f, shadowsActive ? 175f : 115f, 0f);
                        SicseForest.PoseSearchConfused(t, shadowsActive);
                        SicseForest.SetBadge(shadowsActive ? BadgeExclaimMat : BadgeQuestionMat, 0.62f);
                    }
                }

                if (shadowsActive)
                {
                    float su = Ease.OutCubic(Mathf.Clamp01((t - 37.6f) / 3.4f));
                    if (ShadowRaidersCard2D != null)
                    {
                        SetActiveSafe(ShadowRaidersCard2D, true);
                        ShadowRaidersCard2D.position = org + new Vector3(1.85f, Mathf.Lerp(-1.2f, 1.35f, su), 1.65f);
                        ShadowRaidersCard2D.localScale = new Vector3(3.6f, 2.6f, 1f);
                    }
                    if (ShadowRaiders3D != null)
                    {
                        Vector3[] startOffsets = { new Vector3(-2.6f, 0f, 1.8f), new Vector3(0.1f, 0f, 2.3f), new Vector3(2.7f, 0f, 1.7f) };
                        Vector3[] endOffsets = { new Vector3(0.75f, 0f, 0.45f), new Vector3(1.85f, 0f, 0.85f), new Vector3(2.85f, 0f, 0.45f) };
                        for (int i = 0; i < ShadowRaiders3D.Length && i < 3; i++)
                        {
                            var sr = ShadowRaiders3D[i];
                            if (sr == null) continue;
                            SetActiveSafe(sr.gameObject, true);
                            sr.transform.position = org + Vector3.Lerp(startOffsets[i] + new Vector3(1.75f, 0f, 0f), endOffsets[i], su);
                            Vector3 lookDir = (org + new Vector3(1.75f, 0f, 0.25f)) - sr.transform.position;
                            lookDir.y = 0f;
                            if (lookDir.sqrMagnitude > 0.001f)
                                sr.transform.rotation = Quaternion.LookRotation(lookDir);
                            sr.PoseFightClashes(t * 0.45f, i * 1.1f, true);
                        }
                    }

                    if (t >= 41.2f && AmbushSack3D != null)
                    {
                        SetActiveSafe(AmbushSack3D, true);
                        float dropU = Ease.OutBounceSimple(Mathf.Clamp01((t - 41.2f) / 0.45f));
                        AmbushSack3D.position = org + new Vector3(1.75f, Mathf.Lerp(2.2f, 0.48f, dropU), 0.22f);
                        float wiggle = capturedInSack ? Mathf.Sin(t * 36f) * 10f : 0f;
                        AmbushSack3D.rotation = Quaternion.Euler(0f, 0f, wiggle);
                    }
                }
            }
        }

        // =====================================================================
        // TOMA 5 (00:43 - 00:53): Roca al edificio alto -> Mujer rubia estilizada grita alerta
        // =====================================================================
        void EvalShot5_BoulderAndWomanAlert(float t)
        {
            SetActiveSafe(NeneshVillage != null ? NeneshVillage.gameObject : null, false);
            SetActiveSafe(SicseVillage != null ? SicseVillage.gameObject : null, false);
            SetActiveSafe(ChickenVillage, false);
            SetActiveSafe(CarriedCrateVillage, false);

            bool impacted = t >= 44.40f;
            SetTowerIntact(!impacted);

            // Incoming giant boulder (43.65 .. 44.40s)
            if (t >= 43.65f && t < 44.55f && CatapultBoulder != null)
            {
                SetActiveSafe(CatapultBoulder, true);
                float bu = Mathf.Clamp01((t - 43.65f) / 0.75f);
                CatapultBoulder.position = Vector3.Lerp(new Vector3(7.8f, 15.5f, 12.5f), new Vector3(2.4f, 5.5f, 10.1f), bu);
                CatapultBoulder.rotation = Quaternion.Euler(t * 260f, t * 180f, 0f);
            }

            // Flying 3D stone & timber debris + dust cloud after impact!
            if (impacted)
            {
                float dt = t - 44.40f;
                if (TowerImpactDust != null && dt < 2.6f)
                {
                    SetActiveSafe(TowerImpactDust, true);
                    float ds = Mathf.Lerp(1.2f, 4.2f, Ease.OutCubic(dt / 2.6f));
                    TowerImpactDust.position = new Vector3(2.4f, 5.6f + dt * 0.45f, 9.2f);
                    TowerImpactDust.localScale = new Vector3(ds * 1.3f, ds, 1f);
                }
                if (TowerDebrisChunks != null)
                {
                    for (int i = 0; i < TowerDebrisChunks.Length; i++)
                    {
                        if (TowerDebrisChunks[i] == null) continue;
                        SetActiveSafe(TowerDebrisChunks[i], dt < 3.5f);
                        float ang = (i / (float)Mathf.Max(1, TowerDebrisChunks.Length)) * Mathf.PI * 2f;
                        Vector3 v0 = new Vector3(Mathf.Cos(ang) * 3.4f, 4.5f + (i % 3) * 1.4f, -Mathf.Abs(Mathf.Sin(ang)) * 3.2f);
                        Vector3 p = new Vector3(2.4f, 5.6f, 10.0f) + v0 * dt + new Vector3(0f, -0.5f * 13.5f * dt * dt, 0f);
                        p.y = Mathf.Max(0.2f, p.y);
                        TowerDebrisChunks[i].position = p;
                        TowerDebrisChunks[i].rotation = Quaternion.Euler(dt * 320f * (i % 2 == 0 ? 1 : -1), dt * 210f, dt * 150f);
                    }
                }
            }

            // 5A & 5B (43.0 - 47.4s): Wide plaza view -> Boulder smash -> Crowd shocked!
            if (t < 47.4f)
            {
                float shake = (impacted && t < 45.6f) ? 0.34f * Mathf.Exp(-(t - 44.40f) * 4.2f) : 0f;
                Vector3 camPos = new Vector3(-0.6f + Mathf.Sin(t * 82f) * shake, 2.35f + Mathf.Cos(t * 96f) * shake, -7.8f);
                SetCam(camPos, new Vector3(-6f, 9f, 0f), 48f);

                if (!impacted)
                {
                    PlaceVillageResidentsPeaceful(t, 3.0f);
                }
                else
                {
                    float shockT = t - 44.40f;
                    PoseVillagerShock(VillagerEaterA, new Vector3(-3.35f, 0f, 1.85f), 165f, shockT, 0.0f);
                    PoseVillagerShock(VillagerEaterB, new Vector3(-1.45f, 0f, 1.85f), 175f, shockT, 0.1f);
                    PoseVillagerShock(VillagerSmith, new Vector3(3.15f, 0f, 2.35f), 190f, shockT, 0.2f);
                    PoseVillagerShock(VillagerCarrier, new Vector3(-0.2f, 0f, 0.1f), 180f, shockT, 0.05f);
                    PoseVillagerShock(AlertWomanVillage, new Vector3(1.1f, 0f, 1.8f), 180f, shockT, 0.0f);
                }
            }
            // 5C (47.4 - 53.0s): Stylized Blonde Villager Woman rushes forward & screams alert!
            else
            {
                float lt = t - 47.4f;
                float enterU = Ease.OutBack(Mathf.Clamp01(lt / 0.55f));
                float vib = Mathf.Sin(t * 42f) * 0.018f;

                SetCam(
                    Vector3.Lerp(new Vector3(0.8f, 1.75f, -3.4f), new Vector3(0.85f + vib, 1.48f, -2.25f), enterU),
                    new Vector3(3f, 0f, Mathf.Sin(t * 10f) * 1.4f),
                    42f);

                if (AlertWomanVillage != null)
                {
                    SetActiveSafe(AlertWomanVillage.gameObject, true);
                    AlertWomanVillage.transform.position = Vector3.Lerp(new Vector3(0.85f, 0f, 1.2f), new Vector3(0.85f, 0f, -0.15f), enterU);
                    AlertWomanVillage.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                    AlertWomanVillage.PoseWomanScreamAlert(t);
                    AlertWomanVillage.SetBadge(BadgeExclaimMat, 0.52f);
                }

                if (ScreamWaveQuad != null)
                {
                    SetActiveSafe(ScreamWaveQuad, true);
                    float pulse = 2.35f + 0.28f * Mathf.Sin(t * 22f);
                    ScreamWaveQuad.position = new Vector3(0.85f, 1.28f, 0.45f);
                    ScreamWaveQuad.localScale = new Vector3(pulse, pulse, 1f);
                    ScreamWaveQuad.rotation = Quaternion.Euler(0f, 0f, t * 55f);
                }

                // Background villagers running in panic behind her!
                RunVillagerAcross(VillagerEaterA, lt, 3.8f, -4.5f, 2.8f, -90f);
                RunVillagerAcross(VillagerEaterB, lt, -3.8f, 4.4f, 3.4f, 90f);
                RunVillagerAcross(VillagerCarrier, lt, 4.2f, -4.2f, 4.1f, -90f);
                if (VillagerSmith != null) SetActiveSafe(VillagerSmith.gameObject, false);
            }
        }

        void PoseVillagerShock(ComicHumanoidRig rig, Vector3 pos, float yaw, float shockT, float phase)
        {
            if (rig == null) return;
            SetActiveSafe(rig.gameObject, true);
            rig.transform.position = pos;
            rig.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            rig.PoseShockedJump(shockT, phase);
            rig.SetBadge(BadgeExclaimMat, 0.55f);
        }

        void RunVillagerAcross(ComicHumanoidRig rig, float lt, float x0, float x1, float z, float yaw)
        {
            if (rig == null) return;
            SetActiveSafe(rig.gameObject, true);
            float u = (lt % 4.2f) / 4.2f;
            rig.transform.position = new Vector3(Mathf.Lerp(x0, x1, u), 0f, z);
            rig.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            rig.PoseRun(lt * 1.2f, 16f, panicArms: true);
        }

        void SetTowerIntact(bool intact)
        {
            SetActiveSafe(TallTowerRoofIntact, intact);
            SetActiveSafe(TallTowerRoofBroken, !intact);
            if (intact && TowerDebrisChunks != null)
            {
                for (int i = 0; i < TowerDebrisChunks.Length; i++)
                    SetActiveSafe(TowerDebrisChunks[i], false);
            }
        }

        // =====================================================================
        // TOMA 6 (00:53 - 01:04): Borde aldea-bosque -> Salen saqueadores (pelean, roban, queman)
        // =====================================================================
        void EvalShot6_BorderRaidChaos(float t)
        {
            Vector3 org = new Vector3(120f, 0f, 0f);
            float lt = t - 53.0f;

            SetActiveSafe(SicseForest != null ? SicseForest.gameObject : null, false);
            SetActiveSafe(ChickenForest, false);
            SetActiveSafe(NeneshBorder != null ? NeneshBorder.gameObject : null, false);
            SetActiveSafe(RaiderCaptor != null ? RaiderCaptor.gameObject : null, false);
            SetBorderCrowdActive(true);

            // 3 crisp Hi-Fi Rush camera cuts across the raid!
            if (t < 56.8f)
            {
                // 6A: Raiders charging out of the forest treeline
                float u = lt / 3.8f;
                SetCam(org + Vector3.Lerp(new Vector3(-4.2f, 2.25f, -6.2f), new Vector3(-2.6f, 2.0f, -5.6f), u),
                    new Vector3(9f, 20f, 0f), 48f);
            }
            else if (t < 60.4f)
            {
                // 6B: Melee clash + Raiders stealing barrels & loot sacks
                float u = (t - 56.8f) / 3.6f;
                SetCam(org + Vector3.Lerp(new Vector3(-3.4f, 1.65f, -4.4f), new Vector3(-0.8f, 1.65f, -4.4f), u),
                    new Vector3(7f, 4f, 0f), 45f);
            }
            else
            {
                // 6C: Wide chaos with fire plumes erupting across border cottages
                float u = (t - 60.4f) / 3.6f;
                SetCam(org + Vector3.Lerp(new Vector3(-1.5f, 2.15f, -6.4f), new Vector3(-3.2f, 2.35f, -6.8f), u),
                    new Vector3(8f, -8f, 0f), 49f);
            }

            // Raider 0 & BorderVillager 0: Sword/club duel!
            if (RaidAttackers != null && RaidAttackers.Length > 0 && RaidAttackers[0] != null)
            {
                float chargeIn = Mathf.Clamp01(lt / 1.4f);
                RaidAttackers[0].transform.position = org + Vector3.Lerp(new Vector3(3.5f, 0f, 0.2f), new Vector3(-2.1f, 0f, 0.1f), chargeIn);
                RaidAttackers[0].transform.rotation = Quaternion.Euler(0f, -90f, 0f);
                if (chargeIn < 1f) RaidAttackers[0].PoseRun(t, 16f);
                else RaidAttackers[0].PoseFightClashes(t, 0f, isRaider: true);
            }
            if (BorderVillagers != null && BorderVillagers.Length > 0 && BorderVillagers[0] != null)
            {
                BorderVillagers[0].transform.position = org + new Vector3(-3.15f, 0f, 0.1f);
                BorderVillagers[0].transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                BorderVillagers[0].PoseFightClashes(t, 1.5f, isRaider: false);
            }

            // Raider 1: Stealing loot sack & running back toward forest!
            if (RaidAttackers != null && RaidAttackers.Length > 1 && RaidAttackers[1] != null)
            {
                float loop = (lt % 5.5f) / 5.5f;
                float rx = loop < 0.45f ? Mathf.Lerp(4.2f, -1.2f, loop / 0.45f) : Mathf.Lerp(-1.2f, 4.6f, (loop - 0.45f) / 0.55f);
                RaidAttackers[1].transform.position = org + new Vector3(rx, 0f, -1.15f);
                RaidAttackers[1].transform.rotation = Quaternion.Euler(0f, loop < 0.45f ? -90f : 90f, 0f);
                RaidAttackers[1].PoseWorkCarryOrChop(t * 1.4f, carryCrate: loop >= 0.45f);
                if (StolenLootProps != null && StolenLootProps.Length > 0 && StolenLootProps[0] != null)
                {
                    SetActiveSafe(StolenLootProps[0], true);
                    StolenLootProps[0].position = loop >= 0.45f
                        ? RaidAttackers[1].transform.position + new Vector3(0.42f, 1.05f, 0f)
                        : org + new Vector3(-1.35f, 0.42f, -1.15f);
                }
            }

            // Raider 2: Stealing crate / chasing villager!
            if (RaidAttackers != null && RaidAttackers.Length > 2 && RaidAttackers[2] != null)
            {
                float rx = Mathf.Lerp(4.8f, -4.6f, (lt % 6.2f) / 6.2f);
                RaidAttackers[2].transform.position = org + new Vector3(rx, 0f, 1.75f);
                RaidAttackers[2].transform.rotation = Quaternion.Euler(0f, -90f, 0f);
                RaidAttackers[2].PoseRun(t, 15f);
            }
            if (BorderVillagers != null && BorderVillagers.Length > 1 && BorderVillagers[1] != null)
            {
                float vx = Mathf.Lerp(3.0f, -6.2f, (lt % 6.2f) / 6.2f);
                BorderVillagers[1].transform.position = org + new Vector3(vx, 0f, 1.75f);
                BorderVillagers[1].transform.rotation = Quaternion.Euler(0f, -90f, 0f);
                BorderVillagers[1].PoseRun(t, 17f, panicArms: true);
            }

            // Raider 3: Arson / mischief by cottages!
            if (RaidAttackers != null && RaidAttackers.Length > 3 && RaidAttackers[3] != null)
            {
                RaidAttackers[3].transform.position = org + new Vector3(-4.2f, 0f, 2.8f);
                RaidAttackers[3].transform.rotation = Quaternion.Euler(0f, 25f, 0f);
                RaidAttackers[3].PoseFightClashes(t * 1.2f, 0.7f, isRaider: true);
            }

            AnimateBorderFlames(t, lt > 1.8f ? Mathf.Clamp01((lt - 1.8f) / 2.5f) : 0.25f);
        }

        // =====================================================================
        // TOMA 7 (01:04 - 01:18): Nenesh busca -> Sicse pelea en el saco -> Baja guardia -> Amarra y huye
        // =====================================================================
        void EvalShot7_SearchAndSackStruggle(float t)
        {
            Vector3 org = new Vector3(120f, 0f, 0f);
            AnimateBorderFlames(t, 1.0f);
            SetActiveSafe(SicseForest != null ? SicseForest.gameObject : null, false);
            SetActiveSafe(ChickenForest, false);

            // Keep background chaos alive lightly
            SetBorderCrowdActive(false);

            // 7A (64.0 - 67.4s): Nenesh searches desperately -> spots Sicse ('!')
            if (t < 67.4f)
            {
                float lt = t - 64.0f;
                bool spotted = t >= 66.1f;
                float punch = spotted ? Ease.OutBack(Mathf.Clamp01((t - 66.1f) / 0.35f)) : 0f;

                SetCam(
                    org + Vector3.Lerp(new Vector3(-4.1f, 1.65f, -4.3f), new Vector3(-3.25f, 1.65f, -3.75f), punch * 0.65f + lt * 0.08f),
                    new Vector3(4f, 4f, 0f),
                    Mathf.Lerp(46f, 43f, punch));

                if (NeneshBorder != null)
                {
                    SetActiveSafe(NeneshBorder.gameObject, true);
                    float nx = spotted ? -3.15f : Mathf.Lerp(-4.3f, -3.15f, lt / 2.1f);
                    NeneshBorder.transform.position = org + new Vector3(nx, 0f, 0.15f);
                    NeneshBorder.transform.rotation = Quaternion.Euler(0f, spotted ? 152f : 172f, 0f);
                    NeneshBorder.PoseSearchDesperate(t, spotted);
                    NeneshBorder.SetBadge(spotted ? BadgeExclaimMat : null, spotted ? 0.56f : 0f);
                }
                SetActiveSafe(RaiderCaptor != null ? RaiderCaptor.gameObject : null, false);
            }
            // 7B, 7C, 7D (67.4 - 78.0s): Raider struggling with Sicse's head out of sack -> Guard down -> Tied & Run!
            else
            {
                SetActiveSafe(RaiderCaptor != null ? RaiderCaptor.gameObject : null, true);
                SetActiveSafe(StruggleSackRoot, true);

                if (NeneshBorder != null)
                {
                    SetActiveSafe(NeneshBorder.gameObject, true);
                    NeneshBorder.transform.position = org + new Vector3(-3.4f, 0f, 0.15f);
                    NeneshBorder.transform.rotation = Quaternion.Euler(0f, 92f, 0f);
                    NeneshBorder.PoseShockedJump(1.0f);
                }

                // 7B (67.4 - 72.2s): Sicse's head popped out of sack fighting Raider!
                if (t < 72.2f)
                {
                    SetCam(org + new Vector3(0.20f, 1.48f, -3.85f), new Vector3(5f, 3f, 0f), 44f);

                    RaiderCaptor.transform.position = org + new Vector3(0.72f, 0f, 0.15f);
                    RaiderCaptor.transform.rotation = Quaternion.Euler(0f, -105f, 0f);
                    RaiderCaptor.PoseRaiderSackStruggle(t, shovingDown: false);

                    if (StruggleSackRoot != null)
                    {
                        StruggleSackRoot.position = org + new Vector3(-0.08f, 0.54f + Mathf.Abs(Mathf.Sin(t * 16f)) * 0.06f, 0.12f);
                        StruggleSackRoot.rotation = Quaternion.Euler(0f, 0f, 10f + Mathf.Sin(t * 22f) * 10f);
                    }
                    SetActiveSafe(RopeKnot3D, false);
                    if (SicseHeadInSack != null)
                    {
                        SetActiveSafe(SicseHeadInSack.gameObject, true);
                        // Body sunk inside sack so ONLY head, bandana & front hooves poke out!
                        SicseHeadInSack.transform.position = StruggleSackRoot.position + new Vector3(0.02f, -0.18f, -0.04f);
                        SicseHeadInSack.transform.rotation = Quaternion.Euler(0f, 118f + Mathf.Sin(t * 18f) * 16f, 0f);
                        SicseHeadInSack.PoseGallopChase(t, 20f);
                        SicseHeadInSack.SetFace(SicseHeadInSack.FacePanic);
                    }
                    if (StruggleDustQuad != null)
                    {
                        SetActiveSafe(StruggleDustQuad, true);
                        float ds = 0.92f + 0.22f * Mathf.Sin(t * 24f);
                        StruggleDustQuad.position = org + new Vector3(0.32f, 0.72f, -0.35f);
                        StruggleDustQuad.localScale = new Vector3(ds * 1.1f, ds * 0.85f, 1f);
                    }
                }
                // 7C (72.2 - 73.9s): Sicse sees Nenesh and lowers her guard!
                else if (t < 73.9f)
                {
                    SetCam(org + new Vector3(-0.15f, 1.40f, -3.20f), new Vector3(4f, 0f, 0f), 42f);

                    RaiderCaptor.transform.position = org + new Vector3(0.72f, 0f, 0.15f);
                    RaiderCaptor.transform.rotation = Quaternion.Euler(0f, -112f, 0f);
                    RaiderCaptor.PoseIdleLively(t * 0.5f);

                    StruggleSackRoot.position = org + new Vector3(-0.08f, 0.52f, 0.12f);
                    StruggleSackRoot.rotation = Quaternion.Euler(0f, 0f, 4f);
                    SetActiveSafe(RopeKnot3D, false);

                    if (SicseHeadInSack != null)
                    {
                        SetActiveSafe(SicseHeadInSack.gameObject, true);
                        SicseHeadInSack.transform.position = StruggleSackRoot.position + new Vector3(-0.02f, -0.16f, -0.05f);
                        // Turns toward Nenesh (-X / camera-left) happily, dropping her guard!
                        SicseHeadInSack.transform.rotation = Quaternion.Euler(0f, -142f, 0f);
                        SicseHeadInSack.PoseGrazeIdle(t * 0.4f);
                        SicseHeadInSack.SetFace(SicseHeadInSack.FaceHappy);
                    }
                }
                // 7D (73.9 - 78.0s): Raider shoves Sicse into sack, ties rope knot, sprints into forest!
                else
                {
                    float subT = t - 73.9f;
                    bool runningAway = subT >= 1.45f;

                    SetCam(
                        org + (runningAway
                            ? Vector3.Lerp(new Vector3(0.2f, 1.45f, -3.6f), new Vector3(1.8f, 1.55f, -4.2f), (subT - 1.45f) / 2.65f)
                            : new Vector3(0.15f, 1.38f, -3.05f)),
                        new Vector3(5f, runningAway ? 18f : 4f, 0f),
                        43f);

                    // Head gets shoved down inside between 73.9 and 74.45s
                    if (SicseHeadInSack != null)
                    {
                        bool headOut = subT < 0.52f;
                        SetActiveSafe(SicseHeadInSack.gameObject, headOut);
                        if (headOut)
                        {
                            float sink = subT / 0.52f;
                            SicseHeadInSack.transform.position = org + new Vector3(-0.08f, Mathf.Lerp(0.86f, 0.32f, sink), 0.10f);
                            SicseHeadInSack.SetFace(SicseHeadInSack.FacePanic);
                        }
                    }

                    // Rope knot cinches tight at 74.45s!
                    SetActiveSafe(RopeKnot3D, subT >= 0.45f);

                    if (!runningAway)
                    {
                        RaiderCaptor.transform.position = org + new Vector3(0.55f, 0f, 0.15f);
                        RaiderCaptor.transform.rotation = Quaternion.Euler(0f, -100f, 0f);
                        RaiderCaptor.PoseRaiderSackStruggle(t, shovingDown: true, tieProgress: subT / 1.45f);

                        StruggleSackRoot.position = org + new Vector3(-0.05f, 0.48f, 0.12f);
                        StruggleSackRoot.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 32f) * 8f);
                    }
                    else
                    {
                        float runU = (subT - 1.45f) / 2.65f;
                        RaiderCaptor.transform.position = org + new Vector3(Mathf.Lerp(0.55f, 8.8f, Ease.InOutSmooth(runU)), 0f, Mathf.Lerp(0.15f, 1.2f, runU));
                        RaiderCaptor.transform.rotation = Quaternion.Euler(0f, 84f, 0f);
                        RaiderCaptor.PoseRun(t, 16.5f);

                        StruggleSackRoot.position = RaiderCaptor.transform.position + new Vector3(-0.42f, 1.08f, 0.0f);
                        StruggleSackRoot.rotation = Quaternion.Euler(18f, 0f, 28f + Mathf.Sin(t * 28f) * 9f);
                    }
                }
            }
        }

        // =====================================================================
        // TOMA 8 (01:18 - 01:27): Tapa de barril + palo -> Carrera -> FREEZE FRAME LIMPIO (84..87s)
        // =====================================================================
        void EvalShot8_ImprovisedWeaponsAndFreeze(float t, float rawTime)
        {
            Vector3 org = new Vector3(120f, 0f, 0f);
            AnimateBorderFlames(t, 1.0f);
            SetActiveSafe(RaiderCaptor != null ? RaiderCaptor.gameObject : null, false);
            SetActiveSafe(SicseForest != null ? SicseForest.gameObject : null, false);

            bool hasLid = t >= 79.3f;
            bool hasStick = t >= 80.2f;
            SetActiveSafe(WorldBarrelLid, !hasLid);
            SetActiveSafe(WorldForestStick, !hasStick);
            SetActiveSafe(EquippedBarrelLid, hasLid);
            SetActiveSafe(EquippedForestStick, hasStick);

            // 8A (78.0 - 81.3s): Furious Nenesh grabs Barrel Lid & Forest Stick!
            if (t < 81.3f)
            {
                SetBorderCrowdActive(false);
                SetActiveSafe(ChickenForest, false);

                float lt = t - 78.0f;
                float zoom = Ease.OutCubic(Mathf.Clamp01(lt / 2.4f));
                SetCam(
                    org + Vector3.Lerp(new Vector3(-3.3f, 1.52f, -3.8f), new Vector3(-3.05f, 1.45f, -3.25f), zoom),
                    new Vector3(5f, 4f, 0f),
                    45f);

                if (NeneshBorder != null)
                {
                    SetActiveSafe(NeneshBorder.gameObject, true);
                    NeneshBorder.transform.position = org + new Vector3(-3.05f, 0f, 0.15f);
                    NeneshBorder.transform.rotation = Quaternion.Euler(0f, 172f, 0f);
                    NeneshBorder.ResetNeutral();
                    NeneshBorder.SetFace(NeneshBorder.FaceAngry);

                    if (t < 79.3f)
                    {
                        float bend = Mathf.Sin((lt / 1.3f) * Mathf.PI);
                        if (NeneshBorder.BodyPivot != null)
                            NeneshBorder.BodyPivot.localRotation = Quaternion.Euler(bend * 32f, -18f, 0f);
                        if (NeneshBorder.ArmL != null)
                            NeneshBorder.ArmL.localRotation = Quaternion.Euler(-75f - bend * 35f, 0f, 20f);
                    }
                    else if (t < 80.2f)
                    {
                        float bend = Mathf.Sin(((t - 79.3f) / 0.9f) * Mathf.PI);
                        if (NeneshBorder.BodyPivot != null)
                            NeneshBorder.BodyPivot.localRotation = Quaternion.Euler(bend * 28f, 20f, 0f);
                        if (NeneshBorder.ArmL != null)
                            NeneshBorder.ArmL.localRotation = Quaternion.Euler(-72f, 28f, 20f);
                        if (NeneshBorder.ArmR != null)
                            NeneshBorder.ArmR.localRotation = Quaternion.Euler(-70f - bend * 40f, 0f, -20f);
                    }
                    else
                    {
                        float ready = Ease.OutBack(Mathf.Clamp01((t - 80.2f) / 0.35f));
                        if (NeneshBorder.BodyPivot != null)
                            NeneshBorder.BodyPivot.localScale = new Vector3(1f + 0.04f * ready, 1f + 0.04f * ready, 1f);
                        if (NeneshBorder.ArmL != null)
                            NeneshBorder.ArmL.localRotation = Quaternion.Euler(-68f, 32f, 22f);
                        if (NeneshBorder.ArmR != null)
                            NeneshBorder.ArmR.localRotation = Quaternion.Euler(-122f * ready, -14f, -26f);
                    }
                }
            }
            // 8B & 8C (81.3 - 87.0s, freezes cleanly at t = 84.0s):
            // Poster composition: Nenesh on foreground-right charging into forest; burning village, running people & flying chicken clear behind him!
            else
            {
                float runU = Mathf.Clamp01((t - 81.3f) / (FreezeFrameTime - 81.3f));

                SetCam(
                    org + new Vector3(3.85f, 1.78f, -4.55f),
                    new Vector3(5.5f, -38f, 0f),
                    48f);
                AnimateBorderFlames(t, 1.0f);

                // Foreground-Right Hero: Nenesh sprinting toward the forest (+X) with full-size Barrel Lid & Forest Stick!
                if (NeneshBorder != null)
                {
                    SetActiveSafe(NeneshBorder.gameObject, true);
                    Vector3 startRun = org + new Vector3(-1.8f, 0f, 0.25f);
                    Vector3 freezePos = org + new Vector3(2.35f, 0.08f, -1.35f);
                    NeneshBorder.transform.position = Vector3.Lerp(startRun, freezePos, Ease.InOutSmooth(runU));
                    NeneshBorder.transform.rotation = Quaternion.Euler(0f, 118f, 0f);
                    float stridePhase = (t - 81.3f) * 1.15f + 0.12f;
                    NeneshBorder.PoseRun(stridePhase, 14f, panicArms: false, armedHero: true);
                }

                // Background-Left & Center: Burning village under attack + villagers running!
                SetBorderCrowdActive(true);
                AnimateBorderFlames(t, 1.0f);

                if (BorderVillagers != null && BorderVillagers.Length > 0 && BorderVillagers[0] != null)
                {
                    BorderVillagers[0].transform.position = org + new Vector3(Mathf.Lerp(-0.5f, -3.4f, runU), 0f, 1.6f);
                    BorderVillagers[0].transform.rotation = Quaternion.Euler(0f, -110f, 0f);
                    BorderVillagers[0].PoseRun(t, 16f, panicArms: true);
                }
                if (BorderVillagers != null && BorderVillagers.Length > 1 && BorderVillagers[1] != null)
                {
                    BorderVillagers[1].transform.position = org + new Vector3(Mathf.Lerp(-5.8f, -1.4f, runU), 0f, 2.8f);
                    BorderVillagers[1].transform.rotation = Quaternion.Euler(0f, 115f, 0f);
                    BorderVillagers[1].PoseRun(t + 0.4f, 15.5f, panicArms: true);
                }
                if (RaidAttackers != null && RaidAttackers.Length > 0 && RaidAttackers[0] != null)
                {
                    RaidAttackers[0].transform.position = org + new Vector3(-2.6f, 0f, 2.4f);
                    RaidAttackers[0].transform.rotation = Quaternion.Euler(0f, 145f, 0f);
                    RaidAttackers[0].PoseFightClashes(t, 0.3f, isRaider: true);
                }
                if (RaidAttackers != null && RaidAttackers.Length > 1 && RaidAttackers[1] != null)
                {
                    RaidAttackers[1].transform.position = org + new Vector3(Mathf.Lerp(-5.2f, -4.1f, runU), 0f, 2.2f);
                    RaidAttackers[1].transform.rotation = Quaternion.Euler(0f, 130f, 0f);
                    RaidAttackers[1].PoseFightClashes(t, 0.9f, isRaider: true);
                }
                if (RaidAttackers != null && RaidAttackers.Length > 2 && RaidAttackers[2] != null)
                    SetActiveSafe(RaidAttackers[2].gameObject, false);
                if (RaidAttackers != null && RaidAttackers.Length > 3 && RaidAttackers[3] != null)
                {
                    RaidAttackers[3].transform.position = org + new Vector3(-5.0f, 0f, 3.6f);
                    RaidAttackers[3].transform.rotation = Quaternion.Euler(0f, 160f, 0f);
                    RaidAttackers[3].PoseFightClashes(t, 1.4f, isRaider: true);
                }

                // THE FLYING CHICKEN soaring clearly across the upper-center smoky sky!
                if (ChickenForest != null)
                {
                    SetActiveSafe(ChickenForest, true);
                    Vector3 chicStart = org + new Vector3(-5.2f, 2.45f, 2.8f);
                    Vector3 chicFreeze = org + new Vector3(-1.35f, 3.15f, 2.4f);
                    ChickenForest.position = Vector3.Lerp(chicStart, chicFreeze, runU)
                                             + new Vector3(0f, Mathf.Sin(t * 18f) * 0.12f, 0f);
                    ChickenForest.rotation = Quaternion.Euler(0f, -38f, -12f);
                    ChickenForest.localScale = new Vector3(-1.35f, 1.35f, 1f);
                }
            }
        }

        void SetBorderCrowdActive(bool active)
        {
            if (RaidAttackers != null)
                for (int i = 0; i < RaidAttackers.Length; i++)
                    if (RaidAttackers[i] != null) SetActiveSafe(RaidAttackers[i].gameObject, active);
            if (BorderVillagers != null)
                for (int i = 0; i < BorderVillagers.Length; i++)
                    if (BorderVillagers[i] != null) SetActiveSafe(BorderVillagers[i].gameObject, active);
            if (StolenLootProps != null)
                for (int i = 0; i < StolenLootProps.Length; i++)
                    SetActiveSafe(StolenLootProps[i], false);
            if (!active)
                AnimateBorderFlames(0f, 0f);
        }

        void AnimateBorderFlames(float t, float amount)
        {
            if (FirePlumesBorder == null) return;
            bool show = amount > 0.02f;
            float camYaw = CameraTransform != null ? CameraTransform.eulerAngles.y : 0f;
            for (int i = 0; i < FirePlumesBorder.Length; i++)
            {
                if (FirePlumesBorder[i] == null) continue;
                SetActiveSafe(FirePlumesBorder[i], show);
                if (show)
                {
                    float flk = 1f + 0.12f * Mathf.Sin(t * 19f + i * 1.7f);
                    float w = (2.2f + (i % 2) * 0.55f) * amount;
                    FirePlumesBorder[i].localScale = new Vector3(w * (i % 2 == 0 ? 1f : -1f), w * 1.25f * flk, 1f);
                    FirePlumesBorder[i].rotation = Quaternion.Euler(0f, camYaw, 0f);
                }
            }
        }

        void ApplyOverlays(float rawTime)
        {
            if (BurstOverlay != null)
            {
                float alpha = 0f;
                if (rawTime >= 44.40f && rawTime <= 45.15f)
                    alpha = 1f - (rawTime - 44.40f) / 0.75f;
                else if (rawTime >= 80.2f && rawTime <= 80.55f)
                    alpha = (1f - (rawTime - 80.2f) / 0.35f) * 0.55f;
                else if (rawTime >= FreezeFrameTime && rawTime <= FreezeFrameTime + 0.25f)
                {
                    // Quick comic impact snap at 84.0s, then 100% CLEAN freeze-frame ("congelado limpio")!
                    alpha = (1f - (rawTime - FreezeFrameTime) / 0.25f) * 0.75f;
                }
                BurstOverlay.alpha = alpha;
                if (BurstRect != null)
                    BurstRect.localScale = Vector3.one;
            }

            if (FadeOverlay != null)
            {
                float fade = 0f;
                if (rawTime < 0.65f)
                    fade = 1f - Ease.OutCubic(rawTime / 0.65f);
                Color c = Palette.ShadowInk;
                c.a = fade;
                FadeOverlay.color = c;
            }
        }

        void SetCam(Vector3 pos, Vector3 euler, float fov)
        {
            if (CameraTransform != null)
            {
                CameraTransform.position = pos;
                CameraTransform.rotation = Quaternion.Euler(euler);
            }
            if (MainCamera != null)
                MainCamera.fieldOfView = fov;
        }

        static void SetActiveSafe(GameObject go, bool active)
        {
            if (go != null && go.activeSelf != active)
                go.SetActive(active);
        }

        static void SetActiveSafe(Transform tr, bool active)
        {
            if (tr != null && tr.gameObject.activeSelf != active)
                tr.gameObject.SetActive(active);
        }
    }
}
