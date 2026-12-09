using UnityEngine;
using NeneshAdventure.Animation;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.World;

namespace NeneshAdventure.UI
{
    /// <summary>
    /// Drives live autonomous 2D gameplay across the open center-right showcase of MainMenu:
    /// Nenesh leaps, double-jumps, dashes with ghost afterimages, blocks/parries, and defeats
    /// Wolf & Raider actors while Sicse hops by the campfire and clouds/foliage animate continuously.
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
                _neneshAnim.RegisterClip("DoubleJump", cat.NeneshDoubleJump, 14f, false);
                _neneshAnim.RegisterClip("Dash", cat.NeneshDash, 12f, false);
                _neneshAnim.RegisterClip("Attack", cat.NeneshAttack, 16f, false);
                _neneshAnim.RegisterClip("Attack2", cat.NeneshAttack2, 16f, false);
                _neneshAnim.RegisterClip("Block", cat.NeneshBlock, 8f, true);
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

            // Choreograph Nenesh strictly on the unobstructed center-right zone (X = -2.2 .. +9.2)
            if (DemoNenesh != null && _neneshAnim != null)
            {
                float nx;
                float ny = -2.4f;
                if (t < 3.0f)
                {
                    float u = t / 3.0f;
                    nx = Mathf.Lerp(-2.0f, 2.8f, u);
                    if (u > 0.35f && u < 0.78f)
                    {
                        float ju = (u - 0.35f) / 0.43f;
                        ny = -2.4f + Mathf.Sin(ju * Mathf.PI) * 2.25f;
                        _neneshAnim.Play(ju > 0.45f && ju < 0.80f ? "DoubleJump" : "Jump");
                    }
                    else
                    {
                        _neneshAnim.Play("Run");
                    }
                    _neneshAnim.SetFacingRight(true);
                }
                else if (t < 4.1f)
                {
                    float u = (t - 3.0f) / 1.1f;
                    nx = Mathf.Lerp(2.8f, 4.4f, u);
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
                    nx = 4.4f;
                    _neneshAnim.SetFacingRight(true);
                    _neneshAnim.Play(t < 4.85f ? "Attack" : "Attack2");
                    if (!_wolfSmoked && t >= 5.15f && DemoWolf != null)
                    {
                        _wolfSmoked = true;
                        SmokeDeathEffect.Spawn(DemoWolf.position + Vector3.up * 0.6f, 1.5f);
                        WorldVfxPool2D.Instance?.EmitBurst(DemoWolf.position + Vector3.up * 0.5f, Palette.BrassGold, 10, 4f, 0.14f);
                        DemoWolf.gameObject.SetActive(false);
                    }
                }
                else if (t < 7.2f)
                {
                    float u = (t - 5.6f) / 1.6f;
                    nx = Mathf.Lerp(4.4f, 7.2f, u);
                    _neneshAnim.SetFacingRight(true);
                    _neneshAnim.Play("Run");
                }
                else if (t < 9.2f)
                {
                    nx = 7.2f;
                    _neneshAnim.SetFacingRight(true);
                    if (t < 7.75f)
                    {
                        _neneshAnim.Play("Block");
                    }
                    else if (t < 8.25f)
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
                    float u = (t - 9.2f) / (CycleDuration - 9.2f);
                    nx = Mathf.Lerp(7.2f, -2.0f, u);
                    _neneshAnim.SetFacingRight(false);
                    _neneshAnim.Play("Run");
                }

                DemoNenesh.position = new Vector3(nx, ny, nZ);

                if (CameraTransform != null)
                {
                    float camTargetX = Mathf.Clamp(nx * 0.35f + 0.6f, -0.5f, 3.8f);
                    float cx = Mathf.Lerp(CameraTransform.position.x, camTargetX, Time.deltaTime * 2.4f);
                    CameraTransform.position = new Vector3(cx, 1.15f, -10f);
                }
            }

            if (DemoWolf != null && DemoWolf.gameObject.activeSelf)
            {
                float wx = t < 4.1f ? Mathf.Lerp(7.8f, 5.8f, Mathf.Clamp01(t / 4.1f)) : 5.8f;
                DemoWolf.position = new Vector3(wx, -2.4f, eZ);
                _wolfAnim?.Play(t > 3.6f ? "Lunge" : "Run");
            }

            if (DemoRaider != null && DemoRaider.gameObject.activeSelf)
            {
                float rx = t < 7.2f ? Mathf.Lerp(10.8f, 8.8f, Mathf.Clamp01(t / 7.2f)) : 8.8f;
                DemoRaider.position = new Vector3(rx, -2.4f, eZ);
                _raiderAnim?.Play(t > 7.1f ? "Attack" : "Walk");
            }

            if (DemoSicse != null)
            {
                float hop = Mathf.Max(0f, Mathf.Sin(Time.time * 4.2f)) * 0.22f;
                DemoSicse.position = new Vector3(1.1f, -2.4f + hop, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandFauna));
            }
        }
    }
}
