using UnityEngine;
using NeneshAdventure.Animation;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.World;

namespace NeneshAdventure.UI
{
    /// <summary>
    /// Drives live autonomous 2D gameplay behind the Main Menu Title Screen:
    /// Nenesh runs along the sunlit forest road, leaps onto a mossy platform, dashes with ghost trails,
    /// parries & strikes patrolling Wild Wolf & Raider actors (looping infinitely with smoke deaths),
    /// while the camera smoothly pans and fireflies/leaves drift across the clearing.
    /// </summary>
    public class MenuLiveBackdropDirector : MonoBehaviour
    {
        public Transform CameraTransform;
        public Transform DemoNenesh;
        public Transform DemoSicse;
        public Transform DemoWolf;
        public Transform DemoRaider;

        SpriteFrameAnimator2D _neneshAnim;
        SpriteFrameAnimator2D _wolfAnim;
        SpriteFrameAnimator2D _raiderAnim;

        float _cycleTime;
        const float CycleDuration = 12.0f;
        float _afterimageTimer;
        bool _wolfSmoked;
        bool _raiderSmoked;
        bool _parryFired;

        void Start()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;

            if (DemoNenesh != null)
            {
                _neneshAnim = DemoNenesh.GetComponent<SpriteFrameAnimator2D>();
                _neneshAnim.RegisterClip("Idle", cat.NeneshIdle, 6f, true);
                _neneshAnim.RegisterClip("Run", cat.NeneshRun, 14f, true);
                _neneshAnim.RegisterClip("Jump", cat.NeneshJump, 10f, false);
                _neneshAnim.RegisterClip("Dash", cat.NeneshDash, 12f, false);
                _neneshAnim.RegisterClip("Attack", cat.NeneshAttack, 16f, false);
                _neneshAnim.RegisterClip("Attack2", cat.NeneshAttack2, 16f, false);
                _neneshAnim.RegisterClip("Parry", cat.NeneshParry, 12f, false);
                _neneshAnim.Play("Run", true);
            }

            if (DemoWolf != null)
            {
                _wolfAnim = DemoWolf.GetComponent<SpriteFrameAnimator2D>();
                _wolfAnim.RegisterClip("Idle", cat.WildWolfIdle, 6f, true);
                _wolfAnim.RegisterClip("Run", cat.WildWolfRun, 12f, true);
                _wolfAnim.RegisterClip("Lunge", cat.WildWolfLunge, 10f, false);
                _wolfAnim.SetFacingRight(false);
                _wolfAnim.Play("Run", true);
            }

            if (DemoRaider != null)
            {
                _raiderAnim = DemoRaider.GetComponent<SpriteFrameAnimator2D>();
                _raiderAnim.RegisterClip("Idle", cat.RaiderIdle, 6f, true);
                _raiderAnim.RegisterClip("Walk", cat.RaiderWalk, 9f, true);
                _raiderAnim.RegisterClip("Attack", cat.RaiderAttack, 12f, false);
                _raiderAnim.SetFacingRight(false);
                _raiderAnim.Play("Walk", true);
            }
        }

        void Update()
        {
            _cycleTime += Time.deltaTime;
            if (_cycleTime >= CycleDuration)
            {
                _cycleTime -= CycleDuration;
                _wolfSmoked = false;
                _raiderSmoked = false;
                _parryFired = false;
                if (DemoWolf != null) DemoWolf.gameObject.SetActive(true);
                if (DemoRaider != null) DemoRaider.gameObject.SetActive(true);
            }

            float t = _cycleTime;
            float nZ = Sorting2DHelper.OrderToZ(Sorting2DHelper.BandPlayer);
            float eZ = Sorting2DHelper.OrderToZ(Sorting2DHelper.BandEnemies);

            // Choreograph Nenesh across X = -10 .. +10
            if (DemoNenesh != null && _neneshAnim != null)
            {
                float nx;
                float ny = -2.4f;
                if (t < 3.0f)
                {
                    float u = t / 3.0f;
                    nx = Mathf.Lerp(-9.5f, -3.5f, u);
                    // Small joyful platform hop at u in [0.4..0.75]
                    if (u > 0.38f && u < 0.78f)
                    {
                        float ju = (u - 0.38f) / 0.40f;
                        ny = -2.4f + Mathf.Sin(ju * Mathf.PI) * 2.1f;
                        _neneshAnim.Play("Jump");
                    }
                    else
                    {
                        _neneshAnim.Play("Run");
                    }
                    _neneshAnim.SetFacingRight(true);
                }
                else if (t < 4.2f)
                {
                    // Dash forward with blue afterimage trail!
                    float u = (t - 3.0f) / 1.2f;
                    nx = Mathf.Lerp(-3.5f, 0.4f, u);
                    _neneshAnim.SetFacingRight(true);
                    _neneshAnim.Play("Dash");
                    _afterimageTimer -= Time.deltaTime;
                    if (_afterimageTimer <= 0f && _neneshAnim.Renderer != null)
                    {
                        _afterimageTimer = 0.08f;
                        WorldVfxPool2D.Instance?.SpawnDashAfterimage(_neneshAnim.Renderer.sprite, DemoNenesh.position, false, DemoNenesh.localScale);
                    }
                }
                else if (t < 5.6f)
                {
                    // Strike the Wolf!
                    nx = 0.6f;
                    _neneshAnim.SetFacingRight(true);
                    _neneshAnim.Play(t < 4.9f ? "Attack" : "Attack2");
                    if (!_wolfSmoked && t >= 5.2f)
                    {
                        _wolfSmoked = true;
                        if (DemoWolf != null)
                        {
                            SmokeDeathEffect.Spawn(DemoWolf.position + Vector3.up * 0.6f, 1.5f);
                            WorldVfxPool2D.Instance?.EmitBurst(DemoWolf.position + Vector3.up * 0.5f, Palette.BrassGold, 10, 4f, 0.14f);
                            DemoWolf.gameObject.SetActive(false);
                        }
                    }
                }
                else if (t < 7.6f)
                {
                    // Run to encounter Raider
                    float u = (t - 5.6f) / 2.0f;
                    nx = Mathf.Lerp(0.6f, 5.8f, u);
                    _neneshAnim.SetFacingRight(true);
                    _neneshAnim.Play("Run");
                }
                else if (t < 9.2f)
                {
                    // Timed Parry flash + Counter Strike against Raider!
                    nx = 5.8f;
                    _neneshAnim.SetFacingRight(true);
                    if (t < 8.2f)
                    {
                        _neneshAnim.Play("Parry");
                        if (!_parryFired && t >= 7.85f)
                        {
                            _parryFired = true;
                            WorldVfxPool2D.Instance?.EmitBurst(DemoNenesh.position + new Vector3(0.8f, 0.9f, 0f), Palette.ComicYellow, 14, 5f, 0.16f);
                        }
                    }
                    else
                    {
                        _neneshAnim.Play("Attack2");
                        if (!_raiderSmoked && t >= 8.75f && DemoRaider != null)
                        {
                            _raiderSmoked = true;
                            SmokeDeathEffect.Spawn(DemoRaider.position + Vector3.up * 0.8f, 1.5f);
                            DemoRaider.gameObject.SetActive(false);
                        }
                    }
                }
                else
                {
                    // Victory sprint & loop reset
                    float u = (t - 9.2f) / (CycleDuration - 9.2f);
                    nx = Mathf.Lerp(5.8f, -9.5f, u);
                    _neneshAnim.SetFacingRight(false);
                    _neneshAnim.Play("Run");
                }

                DemoNenesh.position = new Vector3(nx, ny, nZ);

                if (CameraTransform != null)
                {
                    float camTargetX = Mathf.Clamp(nx * 0.42f, -4.5f, 4.5f);
                    float cx = Mathf.Lerp(CameraTransform.position.x, camTargetX, Time.deltaTime * 2.5f);
                    CameraTransform.position = new Vector3(cx, 1.15f, -10f);
                }
            }

            if (DemoWolf != null && DemoWolf.gameObject.activeSelf)
            {
                float wx = t < 4.2f ? Mathf.Lerp(4.2f, 2.1f, Mathf.Clamp01(t / 4.2f)) : 2.1f;
                DemoWolf.position = new Vector3(wx, -2.4f, eZ);
                _wolfAnim?.Play(t > 3.6f ? "Lunge" : "Run");
            }

            if (DemoRaider != null && DemoRaider.gameObject.activeSelf)
            {
                float rx = t < 7.6f ? Mathf.Lerp(9.2f, 7.3f, Mathf.Clamp01(t / 7.6f)) : 7.3f;
                DemoRaider.position = new Vector3(rx, -2.4f, eZ);
                _raiderAnim?.Play(t > 7.3f ? "Attack" : "Walk");
            }

            if (DemoSicse != null)
            {
                float hop = Mathf.Max(0f, Mathf.Sin(Time.time * 4.2f)) * 0.22f;
                DemoSicse.position = new Vector3(-7.6f, -2.4f + hop, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandFauna));
            }
        }
    }
}
