using System;
using UnityEngine;
using UnityEngine.UI;
using NeneshAdventure.Core;

namespace NeneshAdventure.Cutscenes
{
    /// <summary>
    /// Deterministic 87.00-second (01:27) 100% 2D orthographic director for C1: Nenesh Adventure Initial Cutscene.
    /// Drives multiplane Cuphead x Hi-Fi Rush 2D puppets, props, and parallax backgrounds via ApplyAtTime(t)
    /// for exact frame-accurate synchronization with external narrator & character voice tracks.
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

        [Header("Playback & Audio")]
        public bool AutoPlay = true;
        public AudioClip BackingTrackNoVoices;
        public float Elapsed { get; private set; }
        public bool IsFinished => Elapsed >= TotalDuration;

        [Header("2D Orthographic Camera")]
        public Transform CameraTransform;
        public Camera MainCamera;

        [Header("Stage Roots")]
        public GameObject ValleyStageRoot;
        public GameObject VillageStageRoot;
        public GameObject ForestStageRoot;

        [Header("Shot 1 - Valley Overlook (X = -120)")]
        public Transform ValleyBackdrop;
        public Transform ValleyCloudA;
        public Transform ValleyCloudB;
        public Transform ValleyTreeL;
        public Transform ValleyTreeR;
        public Transform ValleyBushL;
        public Transform ValleyBushR;
        public Puppet2DAnimal ValleyDeerA;
        public Puppet2DAnimal ValleyDeerB;
        public Puppet2DAnimal[] ValleyBirds;

        [Header("Shots 2, 3, 5 - Tupu Village Plaza (X = 0)")]
        public SpriteRenderer VillageBackdropSR;
        public Transform TowerIntact2D;
        public Transform TowerBroken2D;
        public Transform Boulder2D;
        public Transform TowerImpactDust2D;
        public Transform[] TowerDebrisTiles;
        public Transform BanquetTable2D;
        public Transform AnvilForge2D;
        public Transform CarriedCrate2D;
        public Transform NeneshWorkBarrel2D;
        public Transform PlazaExtraBarrel2D;

        public Puppet2DHumanoid VillagerEaterA;
        public Puppet2DHumanoid VillagerEaterB;
        public Puppet2DHumanoid VillagerSmith;
        public Puppet2DHumanoid VillagerCarrier;
        public Puppet2DHumanoid AlertWomanVillage;
        public Transform ScreamWave2D;
        public Puppet2DHumanoid NeneshVillage;
        public Puppet2DAnimal SicseVillage;
        public Puppet2DAnimal ChickenVillage;
        public Transform[] ChaseDustVillage;

        [Header("Shots 4, 6, 7, 8 - Village-Forest Border (X = +120)")]
        public SpriteRenderer BorderSkyBackdropSR;
        public Transform ForestRootProp2D;
        public Transform HideBushBack2D;
        public Transform HideBushFront2D;
        public Transform ForestTripDust2D;
        public Transform ShadowRaidersCluster2D;
        public Puppet2DHumanoid[] ShadowRaiders2D;
        public Transform AmbushSackOverlay2D;

        public Puppet2DAnimal SicseForest;
        public Puppet2DAnimal ChickenForest;

        public Puppet2DHumanoid[] RaidAttackers;
        public Puppet2DHumanoid[] BorderVillagers;
        public Transform StolenBarrelProp2D;
        public Transform StolenGoldSackProp2D;
        public Transform[] FirePlumesBorder;

        public Puppet2DHumanoid NeneshBorder;
        public Puppet2DHumanoid RaiderCaptor;
        public Transform StruggleSackRoot;
        public SpriteRenderer SicseHeadInSackSR;
        public Transform RopeKnot2D;
        public Transform StruggleDust2D;

        public Transform WorldBarrelLid2D;
        public Transform WorldForestStick2D;
        public Transform BrokenBarrelGround2D;

        [Header("UI Overlays (Clean Freeze-Frame & Impact Snap)")]
        public CanvasGroup BurstOverlay;
        public RectTransform BurstRect;
        public Image FadeOverlay;

        [Header("External Voice Cue Slots")]
        public VoiceCueSlot[] VoiceCueSlots;

        [Header("Shared Reaction Sprites")]
        public Sprite ExclaimSprite;
        public Sprite QuestionSprite;
        public Sprite SicseHeadHappySprite;
        public Sprite SicseHeadPanicSprite;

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
            if (_backingSource != null && BackingTrackNoVoices != null)
            {
                _backingSource.clip = BackingTrackNoVoices;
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
        /// Pure deterministic evaluation of the entire 87.00-second 2D cutscene at timestamp rawTime.
        /// </summary>
        public void ApplyAtTime(float rawTime)
        {
            rawTime = Mathf.Clamp(rawTime, 0f, TotalDuration);
            float t = rawTime >= FreezeFrameTime ? FreezeFrameTime : rawTime;

            int shot = GetShotIndex(t);
            SetActiveSafe(ValleyStageRoot, shot == 1);
            SetActiveSafe(VillageStageRoot, shot == 2 || shot == 3 || shot == 5);
            SetActiveSafe(ForestStageRoot, shot == 4 || shot == 6 || shot == 7 || shot == 8);

            HideTransientProps();
            UpdateSkyTint(t, shot);

            switch (shot)
            {
                case 1: EvalShot1_ValleyOverlook(t); break;
                case 2: EvalShot2_VillageDailyLife(t); break;
                case 3: EvalShot3_NeneshAndSicse(t); break;
                case 4: EvalShot4_ForestTripAndShadows(t); break;
                case 5: EvalShot5_BoulderAndWomanAlert(t); break;
                case 6: EvalShot6_BorderRaidChaos(t); break;
                case 7: EvalShot7_SearchAndSackStruggle(t); break;
                case 8: EvalShot8_ImprovisedWeaponsAndFreeze(t); break;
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

        void UpdateSkyTint(float t, int shot)
        {
            if (MainCamera == null) return;
            Color bg = Palette.SkyDayTop;
            float dusk = 0f;
            float fire = 0f;

            if (shot == 4 && t >= 37.5f)
                dusk = Ease.InOutSmooth((t - 37.5f) / 3.2f) * 0.78f;
            else if (shot == 5 && t >= 44.7f)
                dusk = Ease.OutCubic((t - 44.7f) / 3.0f) * 0.35f;
            else if (shot >= 6)
            {
                dusk = 0.80f;
                fire = shot == 6 ? Ease.InOutSmooth((t - 56.5f) / 4.5f) : 1.0f;
            }

            bg = Color.Lerp(Palette.SkyDayTop, Palette.SkyStormTop, dusk);
            bg = Color.Lerp(bg, Palette.SkyFireHorizon, fire * 0.55f);
            MainCamera.backgroundColor = bg;

            if (VillageBackdropSR != null)
                VillageBackdropSR.color = Color.Lerp(Color.white, new Color(0.84f, 0.78f, 0.90f, 1f), dusk);
            if (BorderSkyBackdropSR != null)
            {
                Color c = Color.Lerp(Color.white, new Color(0.56f, 0.48f, 0.74f, 1f), dusk);
                c = Color.Lerp(c, new Color(1.00f, 0.68f, 0.52f, 1f), fire * 0.65f);
                BorderSkyBackdropSR.color = c;
            }
        }

        void HideTransientProps()
        {
            SetActiveSafe(ScreamWave2D, false);
            SetActiveSafe(Boulder2D, false);
            SetActiveSafe(TowerImpactDust2D, false);
            SetActiveSafe(ForestTripDust2D, false);
            SetActiveSafe(ShadowRaidersCluster2D, false);
            SetActiveSafe(AmbushSackOverlay2D, false);
            SetActiveSafe(StruggleSackRoot, false);
            SetActiveSafe(StruggleDust2D, false);
            SetActiveSafe(StolenBarrelProp2D, false);
            SetActiveSafe(StolenGoldSackProp2D, false);
            SetActiveSafe(BrokenBarrelGround2D, false);
            SetActiveSafe(WorldBarrelLid2D, false);
            SetActiveSafe(WorldForestStick2D, false);

            if (TowerDebrisTiles != null)
                for (int i = 0; i < TowerDebrisTiles.Length; i++) SetActiveSafe(TowerDebrisTiles[i], false);
            if (ChaseDustVillage != null)
                for (int i = 0; i < ChaseDustVillage.Length; i++) SetActiveSafe(ChaseDustVillage[i], false);
            if (ShadowRaiders2D != null)
                for (int i = 0; i < ShadowRaiders2D.Length; i++)
                    if (ShadowRaiders2D[i] != null) SetActiveSafe(ShadowRaiders2D[i].gameObject, false);
        }

        // =====================================================================
        // TOMA 1 (00:00 - 00:09): Valle 2D de Tupu + Flora + Fauna + Zoom lento
        // =====================================================================
        void EvalShot1_ValleyOverlook(float t)
        {
            float u = Ease.InOutSmooth(t / 9.0f);
            Vector3 org = new Vector3(-120f, 0f, 0f);

            // Smooth orthographic zoom into the village in the center of the valley (always inside 20x11.25 backdrop!)
            SetOrthoCam(org + new Vector3(0f, Mathf.Lerp(0.15f, -0.35f, u), -10f), Mathf.Lerp(4.85f, 3.15f, u));

            // Multiplane parallax trees & bushes anchored along bottom foreground slopes as camera pushes in
            if (ValleyTreeL != null) SetXY(ValleyTreeL, org + new Vector3(-7.4f - u * 0.9f, -4.35f, 0f));
            if (ValleyTreeR != null) SetXY(ValleyTreeR, org + new Vector3( 7.4f + u * 0.9f, -4.35f, 0f));
            if (ValleyBushL != null) SetXY(ValleyBushL, org + new Vector3(-4.8f - u * 1.1f, -4.45f - u * 0.25f, 0f));
            if (ValleyBushR != null) SetXY(ValleyBushR, org + new Vector3( 4.8f + u * 1.1f, -4.45f - u * 0.25f, 0f));

            if (ValleyCloudA != null) SetXY(ValleyCloudA, org + new Vector3(-4.6f + t * 0.16f, 3.55f, 0f));
            if (ValleyCloudB != null) SetXY(ValleyCloudB, org + new Vector3( 4.8f - t * 0.14f, 3.35f, 0f));

            // Two 2D deer grazing peacefully together on open sunlit foreground green pasture (zero houses or bushes under hooves!)
            if (ValleyDeerA != null)
            {
                SetXY(ValleyDeerA.transform, org + new Vector3(-3.90f, -3.20f, 0f));
                ValleyDeerA.SetSortingOrder(12);
                ValleyDeerA.SetFacingRight(true);
                ValleyDeerA.PoseDeerGraze2D(t, 0.0f);
            }
            if (ValleyDeerB != null)
            {
                SetXY(ValleyDeerB.transform, org + new Vector3(-2.25f, -3.05f, 0f));
                ValleyDeerB.SetSortingOrder(12);
                ValleyDeerB.SetFacingRight(false);
                ValleyDeerB.PoseDeerGraze2D(t, 1.8f);
            }

            // Articulated 2D birds gliding across the valley sky
            if (ValleyBirds != null)
            {
                for (int i = 0; i < ValleyBirds.Length; i++)
                {
                    if (ValleyBirds[i] == null) continue;
                    float bt = t * 1.05f + i * 1.6f;
                    float bx = Mathf.Lerp(-7.8f, 7.8f, (bt % 10f) / 10f);
                    float by = 1.65f + (i % 3) * 0.55f + Mathf.Sin(t * 5f + i) * 0.16f;
                    SetXY(ValleyBirds[i].transform, org + new Vector3(bx, by, 0f));
                    ValleyBirds[i].SetSortingOrder(10);
                    ValleyBirds[i].SetFacingRight(true);
                    ValleyBirds[i].PoseBirdFlap2D(t, i * 0.8f);
                }
            }
        }

        // =====================================================================
        // TOMA 2 (00:09 - 00:18): Vida cotidiana dentro de Tupu (100% 2D)
        // =====================================================================
        void EvalShot2_VillageDailyLife(float t)
        {
            float lt = t - 9.0f;
            float u = Ease.InOutSmooth(lt / 9.0f);

            SetTowerIntact(true);
            SetActiveSafe(NeneshVillage != null ? NeneshVillage.gameObject : null, false);
            SetActiveSafe(NeneshWorkBarrel2D, false);
            SetActiveSafe(PlazaExtraBarrel2D, true);
            SetActiveSafe(SicseVillage != null ? SicseVillage.gameObject : null, false);
            SetActiveSafe(ChickenVillage != null ? ChickenVillage.gameObject : null, false);

            SetOrthoCam(new Vector3(Mathf.Lerp(-0.95f, 0.95f, u), -0.35f, -10f), 3.95f);
            PlaceVillageResidents(t, lt);
        }

        void PlaceVillageResidents(float t, float walkTime)
        {
            SetActiveSafe(BanquetTable2D, true);
            SetActiveSafe(AnvilForge2D, true);

            if (VillagerEaterA != null)
            {
                SetActiveSafe(VillagerEaterA.gameObject, true);
                SetXY(VillagerEaterA.transform, new Vector3(-3.95f, -3.15f, 0f));
                VillagerEaterA.SetSortingOrder(14);
                VillagerEaterA.SetFacingRight(true);
                VillagerEaterA.PoseEatAtBench2D(t, 0.0f);
            }
            if (VillagerEaterB != null)
            {
                SetActiveSafe(VillagerEaterB.gameObject, true);
                SetXY(VillagerEaterB.transform, new Vector3(-2.25f, -3.15f, 0f));
                VillagerEaterB.SetSortingOrder(14);
                VillagerEaterB.SetFacingRight(false);
                VillagerEaterB.PoseEatAtBench2D(t, 1.5f);
            }
            if (VillagerSmith != null)
            {
                SetActiveSafe(VillagerSmith.gameObject, true);
                SetXY(VillagerSmith.transform, new Vector3(4.20f, -3.10f, 0f));
                VillagerSmith.SetSortingOrder(15);
                VillagerSmith.SetFacingRight(false);
                VillagerSmith.PoseSmithHammer2D(t);
            }
            if (VillagerCarrier != null)
            {
                SetActiveSafe(VillagerCarrier.gameObject, true);
                float cx = Mathf.Lerp(-5.5f, 5.2f, (walkTime % 9.5f) / 9.5f);
                SetXY(VillagerCarrier.transform, new Vector3(cx, -3.95f, 0f));
                VillagerCarrier.SetSortingOrder(18);
                VillagerCarrier.SetFacingRight(true);
                VillagerCarrier.PoseCarryBarrel2D(t);
                if (CarriedCrate2D != null)
                {
                    SetActiveSafe(CarriedCrate2D, true);
                    SetXY(CarriedCrate2D, new Vector3(cx + 0.46f, -3.95f + 0.72f + Mathf.Abs(Mathf.Sin(t * 7.5f)) * 0.05f, 0f));
                }
            }
            if (AlertWomanVillage != null)
            {
                SetActiveSafe(AlertWomanVillage.gameObject, true);
                SetXY(AlertWomanVillage.transform, new Vector3(1.15f, -2.85f, 0f));
                AlertWomanVillage.SetSortingOrder(13);
                AlertWomanVillage.SetFacingRight(false);
                AlertWomanVillage.PoseIdle2D(t, 0.6f);
            }
        }

        // =====================================================================
        // TOMA 3 (00:18 - 00:30): Aparicion discreta Nenesh -> Trabaja -> Sicse y gallina
        // =====================================================================
        void EvalShot3_NeneshAndSicse(float t)
        {
            SetTowerIntact(true);
            PlaceVillageResidents(t, t - 14.0f);

            // 3A (18.0 - 21.6s): Discreet background cameo before formal introduction!
            if (t < 21.6f)
            {
                float u = Ease.InOutSmooth((t - 18.0f) / 3.6f);
                SetOrthoCam(new Vector3(Mathf.Lerp(-0.55f, 0.25f, u), -0.40f, -10f), 3.95f);

                if (NeneshVillage != null)
                {
                    SetActiveSafe(NeneshVillage.gameObject, true);
                    NeneshVillage.SetTint(new Color(0.84f, 0.80f, 0.84f, 1f)); // Subtle mid-ground shade!
                    NeneshVillage.transform.localScale = Vector3.one * 0.68f;
                    SetXY(NeneshVillage.transform, new Vector3(Mathf.Lerp(1.6f, -0.7f, u), -2.45f, 0f));
                    NeneshVillage.SetSortingOrder(9);
                    NeneshVillage.SetFacingRight(false);
                    NeneshVillage.PoseCarryBarrel2D(t);

                    if (NeneshWorkBarrel2D != null)
                    {
                        SetActiveSafe(NeneshWorkBarrel2D, true);
                        NeneshWorkBarrel2D.localScale = Vector3.one * 0.56f;
                        SetSpriteOrderZ(NeneshWorkBarrel2D, 9 * 20 + 5, -9 * 0.04f - 0.010f);
                        SetXY(NeneshWorkBarrel2D, new Vector3(NeneshVillage.transform.position.x - 0.30f, -2.45f + 0.56f, 0f));
                    }
                }
                SetActiveSafe(SicseVillage != null ? SicseVillage.gameObject : null, false);
                SetActiveSafe(ChickenVillage != null ? ChickenVillage.gameObject : null, false);
            }
            // 3B (21.6 - 25.2s): Hero spotlight reveal of Nenesh working cleanly on center cobble plaza!
            else if (t < 25.2f)
            {
                float lt = t - 21.6f;
                float zoomU = Ease.OutBack(Mathf.Clamp01(lt / 0.55f));
                SetOrthoCam(new Vector3(0.05f, -1.65f, -10f), Mathf.Lerp(3.75f, 2.75f, zoomU));

                if (VillagerCarrier != null) SetActiveSafe(VillagerCarrier.gameObject, false);
                SetActiveSafe(CarriedCrate2D, false);
                if (AlertWomanVillage != null)
                {
                    SetXY(AlertWomanVillage.transform, new Vector3(2.10f, -2.85f, 0f));
                    AlertWomanVillage.SetSortingOrder(13);
                }

                if (NeneshVillage != null)
                {
                    SetActiveSafe(NeneshVillage.gameObject, true);
                    NeneshVillage.SetTint(Color.white);
                    NeneshVillage.transform.localScale = Vector3.one;
                    SetXY(NeneshVillage.transform, new Vector3(0.0f, -3.35f, 0f));
                    NeneshVillage.SetSortingOrder(22);
                    NeneshVillage.SetFacingRight(true);
                    NeneshVillage.PoseCarryBarrel2D(t, 6.2f);
                    if (NeneshWorkBarrel2D != null)
                    {
                        SetActiveSafe(NeneshWorkBarrel2D, true);
                        NeneshWorkBarrel2D.localScale = Vector3.one * 0.68f;
                        SetSpriteOrderZ(NeneshWorkBarrel2D, 22 * 20 + 5, -22 * 0.04f - 0.010f);
                        SetXY(NeneshWorkBarrel2D, new Vector3(0.40f, -2.52f + Mathf.Abs(Mathf.Sin(t * 6.2f)) * 0.12f, 0f));
                    }
                }
                SetActiveSafe(SicseVillage != null ? SicseVillage.gameObject : null, false);
                SetActiveSafe(ChickenVillage != null ? ChickenVillage.gameObject : null, false);
            }
            // 3C (25.2 - 30.0s): Sicse galloping playfully chasing the panicked Chicken across foreground cobbles!
            else
            {
                float lt = t - 25.2f;
                float u = lt / 4.8f;
                SetOrthoCam(new Vector3(Mathf.Lerp(-2.2f, 2.4f, Ease.InOutSmooth(u)), -1.55f, -10f), 3.65f);

                if (VillagerCarrier != null) SetActiveSafe(VillagerCarrier.gameObject, false);
                SetActiveSafe(CarriedCrate2D, false);
                if (AlertWomanVillage != null)
                {
                    SetXY(AlertWomanVillage.transform, new Vector3(2.10f, -2.85f, 0f));
                    AlertWomanVillage.SetSortingOrder(13);
                }
                if (NeneshVillage != null)
                {
                    SetActiveSafe(NeneshVillage.gameObject, true);
                    NeneshVillage.SetTint(Color.white);
                    NeneshVillage.transform.localScale = Vector3.one * 0.90f;
                    SetXY(NeneshVillage.transform, new Vector3(0.0f, -2.90f, 0f));
                    NeneshVillage.SetSortingOrder(13);
                    NeneshVillage.PoseIdle2D(t);
                    SetActiveSafe(NeneshWorkBarrel2D, false);
                }

                float chicX = Mathf.Lerp(-4.5f, 6.8f, u);
                float sicseX = Mathf.Lerp(-6.5f, 4.7f, u);

                if (ChickenVillage != null)
                {
                    SetActiveSafe(ChickenVillage.gameObject, true);
                    SetXY(ChickenVillage.transform, new Vector3(chicX, -3.85f, 0f));
                    ChickenVillage.SetSortingOrder(27);
                    ChickenVillage.PoseChickenPanic2D(t, facingRight: true);
                }
                if (SicseVillage != null)
                {
                    SetActiveSafe(SicseVillage.gameObject, true);
                    SetXY(SicseVillage.transform, new Vector3(sicseX, -3.85f, 0f));
                    SicseVillage.SetSortingOrder(26);
                    SicseVillage.PoseGoatGallop2D(t, 16f);
                }
                if (ChaseDustVillage != null)
                {
                    for (int i = 0; i < ChaseDustVillage.Length; i++)
                    {
                        if (ChaseDustVillage[i] == null) continue;
                        SetActiveSafe(ChaseDustVillage[i], true);
                        float pulse = 0.22f + 0.10f * Mathf.Abs(Mathf.Sin(t * 12f + i * 1.4f));
                        SetXY(ChaseDustVillage[i], new Vector3(sicseX - 0.85f - i * 0.52f, -3.72f + i * 0.04f, 0f));
                        ChaseDustVillage[i].localScale = new Vector3(pulse * 1.1f, pulse * 0.85f, 1f);
                    }
                }
            }
        }

        // =====================================================================
        // TOMA 4 (00:30 - 00:43): Bosque -> Tropiezo claro -> Gallina huye -> Sombras capturan
        // =====================================================================
        void EvalShot4_ForestTripAndShadows(float t)
        {
            Vector3 org = new Vector3(120f, 0f, 0f);
            SetBorderCrowdActive(false);
            SetActiveSafe(NeneshBorder != null ? NeneshBorder.gameObject : null, false);
            SetActiveSafe(RaiderCaptor != null ? RaiderCaptor.gameObject : null, false);
            SetActiveSafe(ForestRootProp2D, true);
            SetActiveSafe(BrokenBarrelGround2D, false); // Zero post-raid broken barrels during calm chase!
            SetActiveSafe(WorldBarrelLid2D, false);
            SetActiveSafe(WorldForestStick2D, false);
            AnimateBorderFlames(0f, 0f);

            // 4A (30.0 - 33.2s): Gallop out of village into forest trail
            if (t < 33.2f)
            {
                float u = (t - 30.0f) / 3.2f;
                SetOrthoCam(org + new Vector3(Mathf.Lerp(-2.6f, 0.5f, Ease.InOutSmooth(u)), -1.40f, -10f), 3.75f);

                if (ChickenForest != null)
                {
                    SetActiveSafe(ChickenForest.gameObject, true);
                    ChickenForest.transform.localScale = Vector3.one;
                    SetXY(ChickenForest.transform, org + new Vector3(Mathf.Lerp(-4.8f, 2.2f, u), -3.40f, 0f));
                    ChickenForest.SetSortingOrder(24);
                    ChickenForest.PoseChickenPanic2D(t, facingRight: true);
                }
                if (SicseForest != null)
                {
                    SetActiveSafe(SicseForest.gameObject, true);
                    SetXY(SicseForest.transform, org + new Vector3(Mathf.Lerp(-6.8f, -0.85f, u), -3.40f, 0f));
                    SicseForest.SetSortingOrder(25);
                    SicseForest.PoseGoatGallop2D(t, 16f);
                }
            }
            // 4B (33.2 - 35.8s): FULL CLEAR 2.6-SECOND SLAPSTICK TRIP on root + Chicken dives INTO bushes!
            else if (t < 35.8f)
            {
                float tripU = (t - 33.2f) / 2.6f;
                float shake = (t >= 34.10f && t <= 34.65f) ? 0.14f * Mathf.Exp(-(t - 34.10f) * 8f) : 0f;
                SetOrthoCam(org + new Vector3(1.25f + Mathf.Sin(t * 70f) * shake, -1.45f + Mathf.Cos(t * 82f) * shake, -10f), 3.45f);

                if (SicseForest != null)
                {
                    SetActiveSafe(SicseForest.gameObject, true);
                    float skidX = Mathf.Lerp(-0.85f, 1.05f, Ease.OutCubic(Mathf.Clamp01(tripU * 1.45f)));
                    float tripY = Mathf.Lerp(-3.40f, -2.92f, Ease.OutCubic(Mathf.Clamp01(tripU * 3.0f)));
                    SetXY(SicseForest.transform, org + new Vector3(skidX, tripY, 0f));
                    SicseForest.SetSortingOrder(25); // Clearly in FRONT of trail & root!
                    SicseForest.PoseGoatTrip2D(tripU);
                }
                if (ForestTripDust2D != null && tripU > 0.34f && tripU < 0.84f)
                {
                    SetActiveSafe(ForestTripDust2D, true);
                    float ds = Mathf.Sin(((tripU - 0.34f) / 0.50f) * Mathf.PI) * 0.42f;
                    SetXY(ForestTripDust2D, org + new Vector3(1.15f, -3.30f, 0f));
                    ForestTripDust2D.localScale = new Vector3(ds * 1.15f, ds * 0.85f, 1f);
                }

                // Chicken dives neatly BETWEEN HideBushBack2D (3.95f) and HideBushFront2D (4.15f) at x=4.05 and disappears!
                bool chicVis = t < 34.65f;
                if (ChickenForest != null)
                {
                    SetActiveSafe(ChickenForest.gameObject, chicVis);
                    if (chicVis)
                    {
                        float cu = (t - 33.2f) / 1.45f;
                        SetXY(ChickenForest.transform, org + new Vector3(Mathf.Lerp(2.2f, 4.05f, cu), -3.35f + Mathf.Sin(cu * Mathf.PI) * 0.72f, 0f));
                        ChickenForest.SetSortingOrder(22);
                        ChickenForest.PoseChickenPanic2D(t, facingRight: true, speed: 24f);
                        ChickenForest.transform.localScale = Vector3.one * Mathf.Lerp(1.0f, 0.35f, cu * cu);
                    }
                }
                if (t >= 34.15f && t <= 35.40f)
                {
                    float r = Mathf.Sin(t * 36f) * 5.5f * Mathf.Exp(-(t - 34.15f) * 2.5f);
                    if (HideBushBack2D != null) HideBushBack2D.localRotation = Quaternion.Euler(0f, 0f, r);
                    if (HideBushFront2D != null) HideBushFront2D.localRotation = Quaternion.Euler(0f, 0f, -r);
                }
            }
            // 4C & 4D (35.8 - 43.0s): Confused '?' -> Dark shadows emerge & bag Sicse!
            else
            {
                if (HideBushBack2D != null) HideBushBack2D.localRotation = Quaternion.identity;
                if (HideBushFront2D != null) HideBushFront2D.localRotation = Quaternion.identity;
                SetActiveSafe(ChickenForest != null ? ChickenForest.gameObject : null, false);

                bool shadowsOn = t >= 37.8f;
                float u = Ease.InOutSmooth((t - 35.8f) / 7.2f);
                SetOrthoCam(org + new Vector3(Mathf.Lerp(1.65f, 1.45f, u), -1.50f, -10f), Mathf.Lerp(3.35f, 3.05f, u));

                bool bagged = t >= 41.55f;
                if (SicseForest != null)
                {
                    SetActiveSafe(SicseForest.gameObject, !bagged);
                    if (!bagged)
                    {
                        SetXY(SicseForest.transform, org + new Vector3(1.45f, -3.35f, 0f));
                        SicseForest.SetSortingOrder(24);
                        SicseForest.PoseGoatSearch2D(t, shadowsOn, shadowsOn ? ExclaimSprite : QuestionSprite);
                    }
                }

                if (shadowsOn)
                {
                    float su = Ease.OutCubic(Mathf.Clamp01((t - 37.8f) / 3.2f));
                    SetActiveSafe(ShadowRaidersCluster2D, false);
                    if (ShadowRaiders2D != null)
                    {
                        float[] startX = { -1.6f, 4.6f, 2.2f };
                        float[] endX = { 0.45f, 2.75f, 1.55f };
                        for (int i = 0; i < ShadowRaiders2D.Length && i < 3; i++)
                        {
                            var sr = ShadowRaiders2D[i];
                            if (sr == null) continue;
                            SetActiveSafe(sr.gameObject, true);
                            SetXY(sr.transform, org + new Vector3(Mathf.Lerp(startX[i], endX[i], su), -3.35f + (i == 2 ? 0.15f : 0f), 0f));
                            sr.SetSortingOrder(i == 2 ? 21 : 23);
                            sr.SetFacingRight(sr.transform.position.x < org.x + 1.45f);
                            sr.PoseWalkRun2D(t * 0.45f, 8f);
                            sr.SetTint(new Color(0.08f, 0.06f, 0.14f, 0.96f));
                        }
                    }

                    // Sack descends cleanly covering Sicse (y=-3.35 -> y=-2.80 center of sack)
                    if (t >= 41.15f && AmbushSackOverlay2D != null)
                    {
                        SetActiveSafe(AmbushSackOverlay2D, true);
                        float drop = Ease.OutCubic(Mathf.Clamp01((t - 41.15f) / 0.55f));
                        float wiggle = bagged ? Mathf.Sin(t * 36f) * 8f : 0f;
                        SetXY(AmbushSackOverlay2D, org + new Vector3(1.45f, Mathf.Lerp(-0.6f, -2.85f, drop), 0f));
                        AmbushSackOverlay2D.localScale = Vector3.one * 0.96f;
                        AmbushSackOverlay2D.rotation = Quaternion.Euler(0f, 0f, wiggle);
                    }
                }
            }
        }

        // =====================================================================
        // TOMA 5 (00:43 - 00:53): Roca visible en torre + Mujer rubia 2D gritando alerta
        // =====================================================================
        void EvalShot5_BoulderAndWomanAlert(float t)
        {
            SetActiveSafe(NeneshVillage != null ? NeneshVillage.gameObject : null, false);
            SetActiveSafe(NeneshWorkBarrel2D, false);
            SetActiveSafe(PlazaExtraBarrel2D, true);
            SetActiveSafe(SicseVillage != null ? SicseVillage.gameObject : null, false);
            SetActiveSafe(ChickenVillage != null ? ChickenVillage.gameObject : null, false);
            SetActiveSafe(CarriedCrate2D, false);

            bool impacted = t >= 44.70f;
            SetTowerIntact(!impacted);

            // Clear 1.25-second parabolic boulder flight (43.45 .. 44.70s) straight into the tall tower roof!
            if (t >= 43.45f && t < 44.82f && Boulder2D != null)
            {
                SetActiveSafe(Boulder2D, true);
                float bu = Mathf.Clamp01((t - 43.45f) / 1.25f);
                Vector3 p0 = new Vector3(7.2f, 3.6f, 0f);
                Vector3 p1 = new Vector3(4.8f, 3.0f, 0f);
                Vector3 p2 = new Vector3(2.55f, 0.35f, 0f);
                Vector3 arc = Mathf.Pow(1f - bu, 2) * p0 + 2f * (1f - bu) * bu * p1 + bu * bu * p2;
                SetXY(Boulder2D, arc);
                Boulder2D.rotation = Quaternion.Euler(0f, 0f, -t * 320f);
                Boulder2D.localScale = Vector3.one * Mathf.Lerp(0.70f, 0.95f, bu);
            }

            // Flying terracotta tile debris & modest dust on impact so shattered tower stays visible!
            if (impacted)
            {
                float dt = t - 44.70f;
                if (TowerImpactDust2D != null && dt < 1.8f)
                {
                    SetActiveSafe(TowerImpactDust2D, true);
                    float ds = Mathf.Lerp(0.38f, 0.72f, Ease.OutCubic(dt / 1.8f));
                    SetXY(TowerImpactDust2D, new Vector3(2.55f, 0.35f + dt * 0.20f, 0f));
                    TowerImpactDust2D.localScale = new Vector3(ds * 1.15f, ds * 0.90f, 1f);
                }
                if (TowerDebrisTiles != null && dt < 2.8f)
                {
                    for (int i = 0; i < TowerDebrisTiles.Length; i++)
                    {
                        if (TowerDebrisTiles[i] == null) continue;
                        SetActiveSafe(TowerDebrisTiles[i], true);
                        float ang = 0.35f + (i / (float)Mathf.Max(1, TowerDebrisTiles.Length)) * Mathf.PI * 1.3f;
                        Vector2 vel = new Vector2(Mathf.Cos(ang) * 3.4f, Mathf.Sin(ang) * 4.2f + 1.4f);
                        Vector3 pos = new Vector3(2.55f, 0.35f, 0f) + new Vector3(vel.x * dt, vel.y * dt - 6.5f * dt * dt, 0f);
                        pos.y = Mathf.Max(-2.55f, pos.y);
                        SetXY(TowerDebrisTiles[i], pos);
                        TowerDebrisTiles[i].rotation = Quaternion.Euler(0f, 0f, dt * 360f * (i % 2 == 0 ? 1f : -1f));
                    }
                }
            }

            // 5A & 5B (43.0 - 47.4s): Wide plaza view -> Clear boulder crash -> Crowd leaps shocked!
            if (t < 47.4f)
            {
                float shake = (impacted && t < 45.8f) ? 0.22f * Mathf.Exp(-(t - 44.70f) * 4.5f) : 0f;
                SetOrthoCam(new Vector3(-0.10f + Mathf.Sin(t * 82f) * shake, -0.45f + Mathf.Cos(t * 95f) * shake, -10f), 4.00f);

                if (!impacted)
                {
                    PlaceVillageResidents(t, 3.0f);
                }
                else
                {
                    float sT = t - 44.70f;
                    PoseVillagerShock2D(VillagerEaterA, new Vector3(-3.95f, -3.15f, 0f), true, sT, 0f);
                    PoseVillagerShock2D(VillagerEaterB, new Vector3(-2.25f, -3.15f, 0f), false, sT, 0.1f);
                    PoseVillagerShock2D(VillagerCarrier, new Vector3(-0.35f, -3.90f, 0f), true, sT, 0.05f);
                    PoseVillagerShock2D(VillagerSmith, new Vector3(4.20f, -3.10f, 0f), false, sT, 0.15f);
                    PoseVillagerShock2D(AlertWomanVillage, new Vector3(1.15f, -2.85f, 0f), false, sT, 0f);
                }
            }
            // 5C (47.4 - 53.0s): Stylized Blonde Villager Woman rushes center & screams alarm!
            else
            {
                float lt = t - 47.4f;
                float enterU = Ease.OutBack(Mathf.Clamp01(lt / 0.55f));
                float vib = Mathf.Sin(t * 42f) * 0.02f;

                SetOrthoCam(new Vector3(0.35f + vib, Mathf.Lerp(-1.10f, -1.45f, enterU), -10f), Mathf.Lerp(3.3f, 2.55f, enterU));

                if (AlertWomanVillage != null)
                {
                    SetActiveSafe(AlertWomanVillage.gameObject, true);
                    SetXY(AlertWomanVillage.transform, Vector3.Lerp(new Vector3(1.15f, -2.85f, 0f), new Vector3(0.35f, -3.20f, 0f), enterU));
                    AlertWomanVillage.SetSortingOrder(26);
                    AlertWomanVillage.SetFacingRight(true);
                    AlertWomanVillage.PoseWomanScreamAnimated2D(t, ExclaimSprite);
                }

                if (ScreamWave2D != null)
                {
                    SetActiveSafe(ScreamWave2D, true);
                    float pulse = 0.36f + 0.06f * Mathf.Sin(t * 22f);
                    SetXY(ScreamWave2D, new Vector3(0.35f, -1.72f, 0f));
                    ScreamWave2D.localScale = new Vector3(pulse, pulse, 1f);
                    ScreamWave2D.rotation = Quaternion.Euler(0f, 0f, t * 48f);
                }

                // Panicked villagers running cleanly OUTSIDE AlertWoman's sunburst frame & in FRONT of anvil!
                RunVillagerLinear2D(VillagerEaterA, lt, 5.6f, -3.95f, -7.4f, -2.65f, false, 11);
                RunVillagerLinear2D(VillagerEaterB, lt, 5.6f, -2.25f, -7.8f, -2.90f, false, 11);
                RunVillagerLinear2D(VillagerCarrier, lt, 5.6f,  1.25f,  7.5f, -3.95f, true, 24);
                if (VillagerSmith != null) SetActiveSafe(VillagerSmith.gameObject, false);
            }
        }

        void PoseVillagerShock2D(Puppet2DHumanoid rig, Vector3 pos, bool right, float sT, float phase)
        {
            if (rig == null) return;
            int ord = rig == AlertWomanVillage ? 13 : (rig == VillagerCarrier ? 18 : 14);
            SetActiveSafe(rig.gameObject, true);
            SetXY(rig.transform, pos);
            rig.SetSortingOrder(ord);
            rig.SetFacingRight(right);
            rig.PoseShockJump2D(sT, phase, ExclaimSprite);
        }

        void RunVillagerLinear2D(Puppet2DHumanoid rig, float lt, float dur, float x0, float x1, float y, bool right, int sortOrder = 11)
        {
            if (rig == null) return;
            SetActiveSafe(rig.gameObject, true);
            float u = Mathf.Clamp01(lt / dur);
            SetXY(rig.transform, new Vector3(Mathf.Lerp(x0, x1, u), y, 0f));
            rig.SetSortingOrder(sortOrder);
            rig.SetFacingRight(right);
            rig.PoseWalkRun2D(lt * 1.25f, 15.5f, panicArms: true);
        }

        void SetTowerIntact(bool intact)
        {
            SetActiveSafe(TowerIntact2D, intact);
            SetActiveSafe(TowerBroken2D, !intact);
        }

        // =====================================================================
        // TOMA 6 (00:53 - 01:04): Borde aldea-bosque -> Saqueadores pelean, roban, queman
        // =====================================================================
        void EvalShot6_BorderRaidChaos(float t)
        {
            Vector3 org = new Vector3(120f, 0f, 0f);
            float lt = t - 53.0f;

            SetActiveSafe(SicseForest != null ? SicseForest.gameObject : null, false);
            SetActiveSafe(ChickenForest != null ? ChickenForest.gameObject : null, false);
            SetActiveSafe(NeneshBorder != null ? NeneshBorder.gameObject : null, false);
            SetActiveSafe(RaiderCaptor != null ? RaiderCaptor.gameObject : null, false);
            SetActiveSafe(ForestRootProp2D, false);
            SetActiveSafe(BrokenBarrelGround2D, true);
            SetActiveSafe(WorldBarrelLid2D, false);
            SetActiveSafe(WorldForestStick2D, false);
            SetBorderCrowdActive(true);

            // Clean wide unobstructed 2D camera showing Village Left + Open Dirt Plaza + Forest Edge Right!
            SetOrthoCam(org + new Vector3(Mathf.Lerp(1.0f, -0.8f, Ease.InOutSmooth(lt / 11.0f)), -0.75f, -10f), 4.05f);

            // Raider 0 vs Villager 0: Mid-left plaza duel!
            if (RaidAttackers != null && RaidAttackers.Length > 0 && RaidAttackers[0] != null)
            {
                float charge = Mathf.Clamp01(lt / 1.8f);
                SetXY(RaidAttackers[0].transform, org + Vector3.Lerp(new Vector3(3.15f, -2.85f, 0f), new Vector3(-1.90f, -2.85f, 0f), charge));
                RaidAttackers[0].SetSortingOrder(22);
                RaidAttackers[0].SetFacingRight(false);
                if (charge < 1f) RaidAttackers[0].PoseWalkRun2D(t, 15f);
                else RaidAttackers[0].PoseSwordClash2D(t, 0f, isRaider: true);
            }
            if (BorderVillagers != null && BorderVillagers.Length > 0 && BorderVillagers[0] != null)
            {
                if (BorderVillagers[0].HandPropR != null) BorderVillagers[0].HandPropR.gameObject.SetActive(true);
                SetXY(BorderVillagers[0].transform, org + new Vector3(-3.30f, -2.85f, 0f));
                BorderVillagers[0].SetSortingOrder(21);
                BorderVillagers[0].SetFacingRight(true);
                BorderVillagers[0].PoseSwordClash2D(t, 1.4f, isRaider: false);
            }

            // Raider 1: Stealing barrel cleanly along open dirt plaza (-0.4f..2.3f) unobstructed by bushes!
            if (RaidAttackers != null && RaidAttackers.Length > 1 && RaidAttackers[1] != null)
            {
                float loop = (lt % 5.5f) / 5.5f;
                float rx = loop < 0.4f ? Mathf.Lerp(2.3f, -0.4f, loop / 0.4f) : Mathf.Lerp(-0.4f, 2.3f, (loop - 0.4f) / 0.6f);
                SetXY(RaidAttackers[1].transform, org + new Vector3(rx, -2.65f, 0f));
                RaidAttackers[1].SetSortingOrder(20);
                RaidAttackers[1].SetFacingRight(loop >= 0.4f);
                RaidAttackers[1].PoseCarryBarrel2D(t * 1.4f);
                if (StolenBarrelProp2D != null)
                {
                    SetActiveSafe(StolenBarrelProp2D, true);
                    SetXY(StolenBarrelProp2D, loop >= 0.4f
                        ? RaidAttackers[1].transform.position + new Vector3(0.45f, 0.72f, 0f)
                        : org + new Vector3(-0.4f, -2.65f, 0f));
                }
            }

            // Raider 2: Hauling stolen Gold Sack across front cobble lane (2.2f..-4.5f) cleanly below duelers!
            if (RaidAttackers != null && RaidAttackers.Length > 2 && RaidAttackers[2] != null)
            {
                float rx = Mathf.Lerp(2.2f, -4.5f, (lt % 6.0f) / 6.0f);
                SetXY(RaidAttackers[2].transform, org + new Vector3(rx, -4.05f, 0f));
                RaidAttackers[2].SetSortingOrder(27);
                RaidAttackers[2].SetFacingRight(false);
                RaidAttackers[2].PoseWalkRun2D(t, 14f);
                if (StolenGoldSackProp2D != null)
                {
                    SetActiveSafe(StolenGoldSackProp2D, true);
                    SetXY(StolenGoldSackProp2D, RaidAttackers[2].transform.position + new Vector3(-0.22f, 0.85f, 0f));
                }
            }

            // Villager 1 fleeing across upper-mid plaza + Raider 3 emerging openly along mid-right path!
            if (BorderVillagers != null && BorderVillagers.Length > 1 && BorderVillagers[1] != null)
            {
                float vx = Mathf.Lerp(2.1f, -5.2f, (lt % 5.2f) / 5.2f);
                SetXY(BorderVillagers[1].transform, org + new Vector3(vx, -2.45f, 0f));
                BorderVillagers[1].SetSortingOrder(16);
                BorderVillagers[1].SetFacingRight(false);
                BorderVillagers[1].PoseWalkRun2D(t, 16f, panicArms: true);
            }
            if (RaidAttackers != null && RaidAttackers.Length > 3 && RaidAttackers[3] != null)
            {
                float rx = Mathf.Lerp(2.70f, 1.05f, Mathf.Clamp01(lt / 3.5f));
                SetXY(RaidAttackers[3].transform, org + new Vector3(rx, -3.35f, 0f));
                RaidAttackers[3].SetSortingOrder(23);
                RaidAttackers[3].SetFacingRight(false);
                RaidAttackers[3].PoseSwordClash2D(t * 1.1f, 0.8f, isRaider: true);
            }

            AnimateBorderFlames(t, lt > 2.2f ? Mathf.Clamp01((lt - 2.2f) / 2.6f) : 0.2f);
        }

        // =====================================================================
        // TOMA 7 (01:04 - 01:18): Nenesh manos vacias -> Solo cabeza de Sicse fuera del saco
        // =====================================================================
        void EvalShot7_SearchAndSackStruggle(float t)
        {
            Vector3 org = new Vector3(120f, 0f, 0f);
            AnimateBorderFlames(t, 1.0f);
            SetActiveSafe(SicseForest != null ? SicseForest.gameObject : null, false);
            SetActiveSafe(ChickenForest != null ? ChickenForest.gameObject : null, false);
            SetActiveSafe(ForestRootProp2D, false);
            SetActiveSafe(BrokenBarrelGround2D, true);
            SetActiveSafe(WorldBarrelLid2D, false);
            SetActiveSafe(WorldForestStick2D, false);
            SetBorderCrowdActive(false);

            // 7A (64.0 - 67.4s): Empty-handed Nenesh searches -> spotted '!' (clear sky/hill behind head, no fire over face!)
            if (t < 67.4f)
            {
                bool spotted = t >= 66.1f;
                float punch = spotted ? Ease.OutBack(Mathf.Clamp01((t - 66.1f) / 0.35f)) : 0f;
                SetOrthoCam(org + new Vector3(Mathf.Lerp(-2.0f, -1.65f, punch), -1.75f, -10f), Mathf.Lerp(3.35f, 2.85f, punch));

                if (NeneshBorder != null)
                {
                    SetActiveSafe(NeneshBorder.gameObject, true);
                    NeneshBorder.transform.localScale = Vector3.one;
                    SetXY(NeneshBorder.transform, org + new Vector3(-1.85f, -3.45f, 0f));
                    NeneshBorder.SetSortingOrder(24);
                    if (NeneshBorder.HandPropL != null) NeneshBorder.HandPropL.gameObject.SetActive(false);
                    if (NeneshBorder.HandPropR != null) NeneshBorder.HandPropR.gameObject.SetActive(false);
                    NeneshBorder.PoseSearchDesperate2D(t, spotted, spotted ? ExclaimSprite : null);
                }
                SetActiveSafe(RaiderCaptor != null ? RaiderCaptor.gameObject : null, false);
            }
            // 7B, 7C, 7D (67.4 - 78.0s): ONLY Sicse's head & bandana poke out of the layered burlap sack!
            else
            {
                SetActiveSafe(RaiderCaptor != null ? RaiderCaptor.gameObject : null, true);
                SetActiveSafe(StruggleSackRoot, true);

                // 7B (67.4 - 72.2s): Headbutting & biting Raider!
                if (t < 72.2f)
                {
                    SetActiveSafe(NeneshBorder != null ? NeneshBorder.gameObject : null, false);
                    SetOrthoCam(org + new Vector3(0.35f, -1.85f, -10f), 3.05f);

                    SetXY(RaiderCaptor.transform, org + new Vector3(1.25f, -3.55f, 0f));
                    RaiderCaptor.SetSortingOrder(23);
                    RaiderCaptor.SetFacingRight(false);
                    RaiderCaptor.PoseSackWrestle2D(t, shovingDown: false);

                    SetXY(StruggleSackRoot, org + new Vector3(-0.15f, -3.10f + Mathf.Abs(Mathf.Sin(t * 15f)) * 0.08f, 0f));
                    StruggleSackRoot.localScale = Vector3.one * 0.88f;
                    StruggleSackRoot.rotation = Quaternion.Euler(0f, 0f, -6f + Mathf.Sin(t * 20f) * 9f);
                    SetActiveSafe(RopeKnot2D, false);

                    if (SicseHeadInSackSR != null)
                    {
                        SicseHeadInSackSR.gameObject.SetActive(true);
                        SicseHeadInSackSR.sprite = SicseHeadPanicSprite;
                        SicseHeadInSackSR.flipX = false; // Facing RIGHT at Raider!
                        SetXY(SicseHeadInSackSR.transform, new Vector3(0.04f + Mathf.Sin(t * 16f) * 0.12f, 0.48f, 0f), isLocal: true);
                        SicseHeadInSackSR.transform.localRotation = Quaternion.Euler(0f, 0f, -10f + Mathf.Sin(t * 18f) * 14f);
                    }
                    if (StruggleDust2D != null)
                    {
                        SetActiveSafe(StruggleDust2D, true);
                        float ds = 0.24f + 0.06f * Mathf.Sin(t * 22f);
                        SetXY(StruggleDust2D, org + new Vector3(-0.15f, -3.45f, 0f));
                        StruggleDust2D.localScale = new Vector3(ds * 1.15f, ds * 0.75f, 1f);
                    }
                }
                // 7C (72.2 - 73.9s): Sicse turns left, sees Nenesh in open plaza, smiles & lowers guard!
                else if (t < 73.9f)
                {
                    SetOrthoCam(org + new Vector3(-0.45f, -1.85f, -10f), 3.15f);

                    if (NeneshBorder != null)
                    {
                        SetActiveSafe(NeneshBorder.gameObject, true);
                        NeneshBorder.transform.localScale = Vector3.one;
                        SetXY(NeneshBorder.transform, org + new Vector3(-2.65f, -3.50f, 0f));
                        NeneshBorder.SetSortingOrder(24);
                        if (NeneshBorder.HandPropL != null) NeneshBorder.HandPropL.gameObject.SetActive(false);
                        if (NeneshBorder.HandPropR != null) NeneshBorder.HandPropR.gameObject.SetActive(false);
                        NeneshBorder.PoseShockJump2D(0.26f, 0f, ExclaimSprite);
                        NeneshBorder.SetFacingRight(true);
                    }

                    SetXY(RaiderCaptor.transform, org + new Vector3(1.25f, -3.55f, 0f));
                    RaiderCaptor.SetSortingOrder(23);
                    RaiderCaptor.SetFacingRight(false);
                    RaiderCaptor.PoseIdle2D(t * 0.5f);

                    SetXY(StruggleSackRoot, org + new Vector3(-0.15f, -3.10f, 0f));
                    StruggleSackRoot.localScale = Vector3.one * 0.88f;
                    StruggleSackRoot.rotation = Quaternion.identity;
                    SetActiveSafe(RopeKnot2D, false);

                    if (SicseHeadInSackSR != null)
                    {
                        SicseHeadInSackSR.gameObject.SetActive(true);
                        SicseHeadInSackSR.sprite = SicseHeadHappySprite;
                        SicseHeadInSackSR.flipX = true; // Faces LEFT toward Nenesh!
                        SetXY(SicseHeadInSackSR.transform, new Vector3(-0.04f, 0.48f, 0f), isLocal: true);
                        SicseHeadInSackSR.transform.localRotation = Quaternion.Euler(0f, 0f, 6f);
                    }
                }
                // 7D (73.9 - 78.0s): Raider shoves head behind SackFrontRim, ties rope, sprints into forest behind bushes!
                else
                {
                    SetActiveSafe(NeneshBorder != null ? NeneshBorder.gameObject : null, false);
                    float subT = t - 73.9f;
                    bool running = subT >= 1.45f;
                    SetOrthoCam(
                        org + new Vector3(running ? Mathf.Lerp(0.3f, 2.4f, (subT - 1.45f) / 2.65f) : 0.3f, -1.80f, -10f),
                        3.25f);

                    if (SicseHeadInSackSR != null)
                    {
                        bool headOut = subT < 0.52f;
                        SicseHeadInSackSR.gameObject.SetActive(headOut);
                        if (headOut)
                        {
                            float sink = subT / 0.52f;
                            SicseHeadInSackSR.sprite = SicseHeadPanicSprite;
                            SicseHeadInSackSR.flipX = false;
                            SetXY(SicseHeadInSackSR.transform, new Vector3(0f, Mathf.Lerp(0.48f, 0.08f, sink), 0f), isLocal: true);
                        }
                    }

                    SetActiveSafe(RopeKnot2D, subT >= 0.48f);

                    if (!running)
                    {
                        SetXY(RaiderCaptor.transform, org + new Vector3(1.10f, -3.55f, 0f));
                        RaiderCaptor.SetSortingOrder(23);
                        RaiderCaptor.SetFacingRight(false);
                        RaiderCaptor.PoseSackWrestle2D(t, shovingDown: true, tieProgress: subT / 1.45f);

                        SetXY(StruggleSackRoot, org + new Vector3(-0.10f, -3.10f, 0f));
                        StruggleSackRoot.localScale = Vector3.one * 0.86f;
                        StruggleSackRoot.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 32f) * 6f);
                    }
                    else
                    {
                        float runU = (subT - 1.45f) / 2.65f;
                        // Sort Raider & Sack BEHIND HideBushFront2D (order 26) as he runs into forest!
                        SetXY(RaiderCaptor.transform, org + new Vector3(Mathf.Lerp(1.10f, 8.8f, Ease.InOutSmooth(runU)), -3.50f, 0f));
                        RaiderCaptor.SetSortingOrder(23);
                        RaiderCaptor.SetFacingRight(true);
                        RaiderCaptor.PoseWalkRun2D(t, 16f);

                        SetXY(StruggleSackRoot, RaiderCaptor.transform.position + new Vector3(-0.42f, 0.92f, 0f));
                        StruggleSackRoot.localScale = Vector3.one * 0.72f;
                        StruggleSackRoot.rotation = Quaternion.Euler(0f, 0f, -24f + Mathf.Sin(t * 28f) * 8f);
                    }
                }
            }
        }

        // =====================================================================
        // TOMA 8 (01:18 - 01:27): Tapa barril + palo -> Carrera -> FREEZE FRAME LIMPIO (84..87s)
        // =====================================================================
        void EvalShot8_ImprovisedWeaponsAndFreeze(float t)
        {
            Vector3 org = new Vector3(120f, 0f, 0f);
            AnimateBorderFlames(t, 1.0f);
            SetActiveSafe(RaiderCaptor != null ? RaiderCaptor.gameObject : null, false);
            SetActiveSafe(SicseForest != null ? SicseForest.gameObject : null, false);
            SetActiveSafe(ForestRootProp2D, false);
            SetActiveSafe(BrokenBarrelGround2D, true);

            bool hasLid = t >= 79.2f;
            bool hasStick = t >= 80.1f;
            SetActiveSafe(WorldBarrelLid2D, !hasLid);
            SetActiveSafe(WorldForestStick2D, !hasStick);

            if (NeneshBorder != null)
            {
                SetActiveSafe(NeneshBorder.gameObject, true);
                if (NeneshBorder.HandPropL != null) NeneshBorder.HandPropL.gameObject.SetActive(hasLid);
                if (NeneshBorder.HandPropR != null) NeneshBorder.HandPropR.gameObject.SetActive(hasStick);
            }

            // 8A (78.0 - 81.2s): Furious Nenesh grabs barrel lid shield & forest stick sword on plaza road!
            if (t < 81.2f)
            {
                SetBorderCrowdActive(false);
                SetActiveSafe(ChickenForest != null ? ChickenForest.gameObject : null, false);

                float lt = t - 78.0f;
                SetOrthoCam(org + new Vector3(-2.05f, -1.85f, -10f), Mathf.Lerp(3.25f, 2.85f, Ease.OutCubic(lt / 2.6f)));
                NeneshBorder.transform.localScale = Vector3.one;
                SetXY(NeneshBorder.transform, org + new Vector3(-2.05f, -3.55f, 0f));
                NeneshBorder.SetSortingOrder(28); // Hero in clean foreground!
                NeneshBorder.PoseNeneshGrabWeapons2D(t, lt);
            }
            // 8B & 8C (81.2 - 87.0s, FROZEN CLEAN at t = 84.00s):
            // Clean 2D poster frame: Hero sprinting right toward forest, burning village, running townsfolk & flying chicken behind!
            else
            {
                float runU = Mathf.Clamp01((t - 81.2f) / (FreezeFrameTime - 81.2f));
                SetOrthoCam(org + new Vector3(0.0f, -0.35f, -10f), 4.05f);

                // Foreground Right-Center clearing: Hero Nenesh sprinting into forest road (+X) cleanly unobstructed!
                SetXY(NeneshBorder.transform, org + new Vector3(Mathf.Lerp(-1.8f, 1.25f, Ease.InOutSmooth(runU)), -3.65f, 0f));
                NeneshBorder.transform.localScale = Vector3.one * 1.06f;
                NeneshBorder.SetSortingOrder(28);
                NeneshBorder.PoseNeneshHeroSprint2D(runU * 2.75f + 0.12f);

                // Background Left & Center: Village ablaze, raiders attacking, villagers running along the cobblestone plaza!
                SetBorderCrowdActive(true);
                AnimateBorderFlames(t, 1.0f);

                if (BorderVillagers != null && BorderVillagers.Length > 0 && BorderVillagers[0] != null)
                {
                    if (BorderVillagers[0].HandPropR != null) BorderVillagers[0].HandPropR.gameObject.SetActive(false);
                    SetXY(BorderVillagers[0].transform, org + new Vector3(Mathf.Lerp(-1.5f, -4.55f, runU), -3.55f, 0f));
                    BorderVillagers[0].SetSortingOrder(17);
                    BorderVillagers[0].SetFacingRight(false);
                    BorderVillagers[0].PoseWalkRun2D(t, 16f, panicArms: true);
                }
                if (BorderVillagers != null && BorderVillagers.Length > 1 && BorderVillagers[1] != null)
                {
                    SetXY(BorderVillagers[1].transform, org + new Vector3(Mathf.Lerp(-5.3f, -1.60f, runU), -2.85f, 0f));
                    BorderVillagers[1].SetSortingOrder(14);
                    BorderVillagers[1].SetFacingRight(true);
                    BorderVillagers[1].PoseWalkRun2D(t + 0.4f, 15.5f, panicArms: true);
                }
                if (RaidAttackers != null && RaidAttackers.Length > 0 && RaidAttackers[0] != null)
                {
                    SetXY(RaidAttackers[0].transform, org + new Vector3(-2.95f, -3.20f, 0f));
                    RaidAttackers[0].SetSortingOrder(15);
                    RaidAttackers[0].SetFacingRight(false);
                    RaidAttackers[0].PoseSwordClash2D(t, 0.2f, isRaider: true);
                }
                if (RaidAttackers != null && RaidAttackers.Length > 1 && RaidAttackers[1] != null)
                {
                    SetXY(RaidAttackers[1].transform, org + new Vector3(-5.75f, -3.25f, 0f));
                    RaidAttackers[1].SetSortingOrder(13);
                    RaidAttackers[1].SetFacingRight(true);
                    RaidAttackers[1].PoseSwordClash2D(t, 0.9f, isRaider: true);
                }
                if (RaidAttackers != null && RaidAttackers.Length > 2 && RaidAttackers[2] != null)
                    SetActiveSafe(RaidAttackers[2].gameObject, false);
                if (RaidAttackers != null && RaidAttackers.Length > 3 && RaidAttackers[3] != null)
                    SetActiveSafe(RaidAttackers[3].gameObject, false);

                // Panicked Flying Chicken soaring high across the smoky orange sky!
                if (ChickenForest != null)
                {
                    SetActiveSafe(ChickenForest.gameObject, true);
                    ChickenForest.transform.localScale = Vector3.one * 1.12f;
                    SetXY(ChickenForest.transform, org + new Vector3(Mathf.Lerp(-4.4f, -0.45f, runU), Mathf.Lerp(1.15f, 1.85f, runU), 0f));
                    ChickenForest.SetSortingOrder(22);
                    ChickenForest.PoseChickenPanic2D(t, facingRight: true, speed: 24f);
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
        }

        void AnimateBorderFlames(float t, float amount)
        {
            if (FirePlumesBorder == null) return;
            bool show = amount > 0.02f;
            for (int i = 0; i < FirePlumesBorder.Length; i++)
            {
                if (FirePlumesBorder[i] == null) continue;
                SetActiveSafe(FirePlumesBorder[i], show);
                if (show)
                {
                    float flk = 1f + 0.11f * Mathf.Sin(t * 18f + i * 1.7f);
                    float s = (0.16f + (i % 2) * 0.04f) * amount;
                    FirePlumesBorder[i].localScale = new Vector3(s * (i % 2 == 0 ? 1f : -1f), s * flk, 1f);
                }
            }
        }

        void ApplyOverlays(float rawTime)
        {
            if (BurstOverlay != null)
            {
                float alpha = 0f;
                if (rawTime >= 44.70f && rawTime <= 45.30f)
                    alpha = (1f - (rawTime - 44.70f) / 0.60f) * 0.90f;
                else if (rawTime >= 80.15f && rawTime <= 80.50f)
                    alpha = (1f - (rawTime - 80.15f) / 0.35f) * 0.55f;
                // Strictly ZERO comic burst on freeze-frame (84.00 .. 87.00s = 100% clean!)
                BurstOverlay.alpha = alpha;
                if (BurstRect != null)
                    BurstRect.localScale = Vector3.one;
            }

            if (FadeOverlay != null)
            {
                float fade = rawTime < 0.60f ? 1f - Ease.OutCubic(rawTime / 0.60f) : 0f;
                Color c = Palette.ShadowInk;
                c.a = fade;
                FadeOverlay.color = c;
            }
        }

        void SetOrthoCam(Vector3 pos, float orthoSize)
        {
            if (CameraTransform != null)
            {
                CameraTransform.position = pos;
                CameraTransform.rotation = Quaternion.identity;
            }
            if (MainCamera != null)
            {
                MainCamera.orthographic = true;
                MainCamera.orthographicSize = orthoSize;
                MainCamera.transparencySortMode = TransparencySortMode.Orthographic;
            }
        }

        static void SetXY(Transform tr, Vector3 xy, bool isLocal = false)
        {
            if (tr == null) return;
            if (isLocal)
                tr.localPosition = new Vector3(xy.x, xy.y, tr.localPosition.z);
            else
                tr.position = new Vector3(xy.x, xy.y, tr.position.z);
        }

        static void SetSpriteOrderZ(Transform tr, int sortingOrder, float worldZ)
        {
            if (tr == null) return;
            var sr = tr.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = sortingOrder;
            var p = tr.position;
            tr.position = new Vector3(p.x, p.y, worldZ);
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
