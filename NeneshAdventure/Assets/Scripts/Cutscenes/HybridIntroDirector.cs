using TMPro;
using UnityEngine;
using UnityEngine.UI;
using NeneshAdventure.Core;

namespace NeneshAdventure.Cutscenes
{
    /// <summary>
    /// Drives the 10-second hybrid 2D/3D Cuphead x Hi-Fi Rush intro cutscene prototype.
    /// Transitions smoothly from a 2D morning tableau into a 3D cel-shaded diorama storm & hero pose.
    /// </summary>
    public class HybridIntroDirector : MonoBehaviour
    {
        [Header("Duration")]
        public float Duration = 10f;
        public float Elapsed { get; private set; }
        public bool IsFinished => Elapsed >= Duration;

        [Header("Scene Rig")]
        public Transform CameraRig;
        public Light MainLight;
        public Material SkyMaterial;
        public Material[] CutoutMaterials;

        [Header("Actors")]
        public Transform NeneshRoot;
        public Transform SicseRoot;
        public Transform RaiderRoot;
        public Transform SackRoot;
        public Transform BarrelLidWorld;
        public Transform StickWorld;
        public Transform EquippedLid;
        public Transform EquippedStick;
        public Transform[] ArrowDrops;

        [Header("2D Comic Overlays")]
        public CanvasGroup BurstOverlay;
        public RectTransform BurstRect;
        public CanvasGroup BubbleGroup;
        public CanvasGroup TitleGroup;
        public RectTransform TitleRect;
        public TextMeshProUGUI SubtitleText;
        public Image IrisOverlay;

        AudioSource _sfxSource;
        bool _playedMorning;
        bool _playedBleat1;
        bool _playedStorm;
        bool _playedBleat2;
        bool _playedHeroSting;

        void Awake()
        {
            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
            _sfxSource.spatialBlend = 0f;
        }

        public void RestartCutscene()
        {
            Elapsed = 0f;
            _playedMorning = _playedBleat1 = _playedStorm = _playedBleat2 = _playedHeroSting = false;
            ApplyAtTime(0f);
        }

        void Update()
        {
            Elapsed = Mathf.Min(Elapsed + Time.deltaTime, Duration);
            ApplyAtTime(Elapsed);
        }

        public void ApplyAtTime(float t)
        {
            float storm = Ease.InOutSmooth((t - 3.2f) / 0.6f);

            // Audio triggers
            if (!_playedMorning && t >= 0.05f) { _playedMorning = true; _sfxSource.PlayOneShot(SynthesizedSfx.CreateMorningJingle(), 0.7f); }
            if (!_playedBleat1 && t >= 1.45f) { _playedBleat1 = true; _sfxSource.PlayOneShot(SynthesizedSfx.CreateGoatBleat(340f, 0.35f), 0.75f); }
            if (!_playedStorm && t >= 3.25f) { _playedStorm = true; _sfxSource.PlayOneShot(SynthesizedSfx.CreateThunderBoom(), 0.85f); }
            if (!_playedBleat2 && t >= 5.20f) { _playedBleat2 = true; _sfxSource.PlayOneShot(SynthesizedSfx.CreateGoatBleat(440f, 0.55f), 0.85f); }
            if (!_playedHeroSting && t >= 8.75f) { _playedHeroSting = true; _sfxSource.PlayOneShot(SynthesizedSfx.CreateMilestoneSting(), 0.8f); }

            // Atmosphere: Day -> Storm
            if (MainLight != null)
            {
                MainLight.color = Color.Lerp(Palette.SunWarmKey, Palette.StormKey, storm);
                MainLight.intensity = Mathf.Lerp(1.25f, 0.88f, storm);
            }
            if (SkyMaterial != null)
            {
                SkyMaterial.SetColor("_TopColor", Color.Lerp(Palette.SkyDayTop, Palette.SkyStormTop, storm));
                SkyMaterial.SetColor("_HorizonColor", Color.Lerp(Palette.SkyDayHorizon, Palette.SkyStormHorizon, storm));
                SkyMaterial.SetColor("_BottomColor", Color.Lerp(Palette.SkyDayBottom, Palette.SkyStormBottom, storm));
            }
            if (CutoutMaterials != null)
            {
                foreach (var mat in CutoutMaterials)
                {
                    if (mat != null)
                        mat.SetFloat("_StormAmount", storm);
                }
            }

            // Camera 2D->3D Choreography
            if (CameraRig != null)
            {
                Vector3 pos;
                Vector3 euler;
                if (t < 1.8f)
                {
                    float u = Ease.InOutSmooth(t / 1.8f);
                    pos = new Vector3(0f, 1.45f, -8.2f + u * 0.8f);
                    euler = new Vector3(3f, 0f, 0f);
                }
                else if (t < 3.4f)
                {
                    float u = Ease.InOutSmooth((t - 1.8f) / 1.6f);
                    pos = new Vector3(-2.2f * u, 1.45f + 0.65f * u, -7.4f + 0.6f * u);
                    euler = new Vector3(3f + 8f * u, 17f * u, 0f);
                }
                else if (t < 6.8f)
                {
                    float u = Ease.InOutSmooth((t - 3.4f) / 3.4f);
                    pos = new Vector3(-2.2f + 4.0f * u, 2.1f - 0.15f * u, -6.8f + 0.4f * Mathf.Sin(u * Mathf.PI));
                    euler = new Vector3(11f - 3f * u, 17f - 31f * u, 0f);
                }
                else
                {
                    float u = Ease.OutCubic((t - 6.8f) / 1.8f);
                    pos = new Vector3(1.8f - 2.3f * u, 1.95f - 0.45f * u, -6.4f + 1.5f * u);
                    euler = new Vector3(8f - 4f * u, -14f + 19f * u, 0f);
                }

                float shake = 0f;
                if (t >= 3.25f && t <= 3.7f) shake = 0.22f * Mathf.Exp(-(t - 3.25f) * 7f);
                else if (t >= 7.45f && t <= 7.95f) shake = 0.20f * Mathf.Exp(-(t - 7.45f) * 8f);
                if (shake > 0.001f)
                    pos += new Vector3(Mathf.Sin(t * 75f) * shake, Mathf.Cos(t * 92f) * shake * 0.7f, 0f);

                CameraRig.position = pos;
                CameraRig.rotation = Quaternion.Euler(euler);
            }

            // Nenesh choreography + Squash & Stretch
            if (NeneshRoot != null)
            {
                bool armed = t >= 7.1f;
                if (BarrelLidWorld != null) BarrelLidWorld.gameObject.SetActive(!armed);
                if (StickWorld != null) StickWorld.gameObject.SetActive(!armed);
                if (EquippedLid != null) EquippedLid.gameObject.SetActive(armed);
                if (EquippedStick != null) EquippedStick.gameObject.SetActive(armed);

                if (t < 3.4f)
                {
                    float bob = Mathf.Abs(Mathf.Sin(t * 7.5f));
                    NeneshRoot.position = new Vector3(-1.35f, 0.0f + bob * 0.08f, 0.25f);
                    NeneshRoot.localScale = new Vector3(1f + 0.06f * (1f - bob), 1f - 0.06f * (1f - bob), 1f);
                    NeneshRoot.rotation = Quaternion.Euler(0f, 15f, Mathf.Sin(t * 3.75f) * 4f);
                }
                else if (t < 5.0f)
                {
                    float u = Ease.OutCubic((t - 3.4f) / 0.9f);
                    NeneshRoot.position = new Vector3(-1.35f + u * 1.4f, Mathf.Abs(Mathf.Sin(t * 14f)) * 0.16f, 0.1f);
                    NeneshRoot.localScale = new Vector3(1.05f, 0.95f, 1f);
                    NeneshRoot.rotation = Quaternion.Euler(0f, 8f, -8f);
                }
                else if (t < 6.6f)
                {
                    float u = Ease.OutCubic((t - 5.0f) / 0.7f);
                    NeneshRoot.position = new Vector3(0.05f - u * 1.95f, Mathf.Sin(u * Mathf.PI) * 0.65f, 0.05f);
                    NeneshRoot.localScale = u > 0.75f ? new Vector3(1.14f, 0.86f, 1f) : new Vector3(0.92f, 1.08f, 1f);
                    NeneshRoot.rotation = Quaternion.Euler(0f, -10f, Mathf.Lerp(22f, -10f, u));
                }
                else
                {
                    float u = Ease.OutBack((t - 6.6f) / 0.65f);
                    NeneshRoot.position = new Vector3(-1.9f + u * 1.35f, 0.04f + Mathf.Sin((t - 6.6f) * 5f) * 0.04f, -0.15f);
                    NeneshRoot.localScale = new Vector3(0.94f + 0.06f * Mathf.Min(u, 1f), 1.06f - 0.04f * Mathf.Min(u, 1f), 1f);
                    NeneshRoot.rotation = Quaternion.Euler(0f, 18f, -5f * Mathf.Min(u, 1f));
                }
            }

            // Sicse choreography
            if (SicseRoot != null)
            {
                bool visible = t < 4.7f;
                SicseRoot.gameObject.SetActive(visible);
                if (visible)
                {
                    float sbob = Mathf.Abs(Mathf.Sin(t * 9f));
                    float sx = 1.35f + (t < 3.4f ? 0f : Mathf.Sin(t * 18f) * 0.12f);
                    float sy = sbob * (t < 3.4f ? 0.08f : 0.22f);
                    SicseRoot.position = new Vector3(sx, sy, 0.25f);
                    SicseRoot.localScale = sbob < 0.3f ? new Vector3(1.06f, 0.94f, 1f) : new Vector3(0.95f, 1.08f, 1f);
                }
            }

            // Raider + Sack choreography
            bool raiderActive = t >= 3.7f && t <= 6.8f;
            if (RaiderRoot != null)
            {
                RaiderRoot.gameObject.SetActive(raiderActive);
                if (raiderActive)
                {
                    if (t < 4.7f)
                    {
                        float ru = Ease.OutCubic((t - 3.7f) / 0.9f);
                        RaiderRoot.position = new Vector3(4.8f - ru * 3.1f, Mathf.Sin(ru * Mathf.PI) * 1.1f, 0.22f);
                        RaiderRoot.rotation = Quaternion.Euler(0f, -15f, Mathf.Sin(t * 10f) * 8f);
                    }
                    else
                    {
                        float ru = Ease.InOutSmooth((t - 4.7f) / 2.0f);
                        RaiderRoot.position = new Vector3(1.7f + ru * 5.2f, Mathf.Abs(Mathf.Sin(t * 15f)) * 0.25f, 0.22f);
                        RaiderRoot.rotation = Quaternion.Euler(0f, 20f, -10f);
                    }
                }
            }
            if (SackRoot != null)
            {
                bool carrying = t >= 4.7f && t <= 6.8f;
                SackRoot.gameObject.SetActive(carrying);
                if (carrying && RaiderRoot != null)
                {
                    SackRoot.position = RaiderRoot.position + new Vector3(-0.55f, 0.75f, -0.05f);
                    SackRoot.rotation = Quaternion.Euler(10f, 0f, 20f + Mathf.Sin(t * 22f) * 10f);
                }
            }

            // Arrow rain
            if (ArrowDrops != null)
            {
                float[] startTimes = { 3.55f, 3.85f, 4.10f, 4.45f };
                Vector3[] targets = {
                    new Vector3(-1.6f, 0.35f, 0.3f),
                    new Vector3(0.4f, 0.35f, -0.4f),
                    new Vector3(1.8f, 0.35f, 0.5f),
                    new Vector3(-0.7f, 0.35f, 0.9f)
                };
                for (int i = 0; i < ArrowDrops.Length && i < startTimes.Length; i++)
                {
                    if (ArrowDrops[i] == null) continue;
                    bool on = t >= startTimes[i];
                    ArrowDrops[i].gameObject.SetActive(on);
                    if (on)
                    {
                        float fu = Mathf.Clamp01((t - startTimes[i]) / 0.25f);
                        float y = Mathf.Lerp(5.8f, targets[i].y, Ease.OutCubic(fu));
                        ArrowDrops[i].position = new Vector3(targets[i].x, y, targets[i].z);
                    }
                }
            }

            // 2D Comic Burst, Speech Bubble, Iris, Subtitles & Title Slam
            if (BurstOverlay != null)
            {
                float alpha = 0f;
                if (t >= 3.25f && t <= 3.9f) alpha = Mathf.Max(0f, 1f - (t - 3.25f) / 0.65f);
                else if (t >= 7.35f) alpha = 0.8f;
                BurstOverlay.alpha = alpha;
                if (BurstRect != null)
                {
                    float s = 1f + 0.05f * Mathf.Sin(t * 24f);
                    BurstRect.localScale = new Vector3(s, s, 1f);
                }
            }

            if (BubbleGroup != null)
                BubbleGroup.alpha = (t >= 4.75f && t <= 6.35f) ? 1f : 0f;

            if (IrisOverlay != null)
            {
                float irisAlpha = t < 0.5f ? 1f - Ease.OutCubic(t / 0.5f) : 0f;
                Color c = Palette.ShadowInk;
                c.a = irisAlpha;
                IrisOverlay.color = c;
            }

            if (SubtitleText != null)
            {
                if (t >= 0.4f && t < 3.1f) SubtitleText.text = "Tupu, una mañana tranquila...";
                else if (t >= 3.3f && t < 6.5f) SubtitleText.text = "¡Saqueadores de Malik atacan la aldea y roban a Sicse!";
                else if (t >= 6.7f && t < 8.7f) SubtitleText.text = "Nenesh toma un palo y una tapa de barril...";
                else SubtitleText.text = "";
            }

            if (TitleGroup != null)
            {
                float tu = t >= 8.75f ? Ease.OutBack((t - 8.75f) / 0.35f) : 0f;
                TitleGroup.alpha = Mathf.Clamp01(tu);
                if (TitleRect != null)
                    TitleRect.localScale = Vector3.one * Mathf.Max(0.01f, tu);
            }
        }
    }
}
