using System.Collections;
using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.UI;
using NeneshAdventure.World;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Level 2 Swamp Enemy — Giant Marsh Frog (Rana Gigante del Pantano).
    /// Hops along marsh flats and lashes a parryable pink tongue (`VFX_FrogTongue`):
    /// on a clean hit, knocks Nenesh backward AND steals up to 10 Gold (visibly held & dropped back upon defeat!).
    /// </summary>
    public class SwampFrogEnemy2D : EnemyBase2D
    {
        Hitbox2D _tongueHitbox;
        SpriteRenderer _tongueSr;
        Coroutine _attackCo;
        float _hopTimer;
        int _stolenGold;

        protected override void Awake()
        {
            base.Awake();
            Health.InitializeHealth(75);
            MoveSpeed = 3.2f;
            PatrolHalfWidth = 5.5f;
            DetectRange = 9.5f;
            AttackRange = 4.0f;
            GoldDrop = 16;
            BonusDropType = ResourceType.RawMeat;
            BonusDropAmount = 1;

            BuildTongueHitbox();
        }

        void BuildTongueHitbox()
        {
            var go = new GameObject("TongueHitbox");
            go.transform.SetParent(transform, false);
            int layer = LayerMask.NameToLayer("EnemyHitbox");
            if (layer >= 0) go.layer = layer;
            go.transform.localPosition = new Vector3(1.8f, 0.92f, 0f);

            var box = go.AddComponent<BoxCollider2D>();
            box.size = new Vector2(3.4f, 0.95f);
            box.isTrigger = true;

            _tongueHitbox = go.AddComponent<Hitbox2D>();
            _tongueHitbox.OnHit += HandleTongueHit;

            var vfxGo = new GameObject("TongueBeam", typeof(SpriteRenderer));
            vfxGo.transform.SetParent(go.transform, false);
            vfxGo.transform.localPosition = Vector3.zero;
            vfxGo.transform.localScale = new Vector3(1.85f, 1.15f, 1f);
            _tongueSr = vfxGo.GetComponent<SpriteRenderer>();
            var cat = SpriteCatalog.Load();
            if (cat != null && cat.VfxFrogTongue != null)
                _tongueSr.sprite = cat.VfxFrogTongue;
            _tongueSr.enabled = false;
            Sorting2DHelper.ApplyOrder(_tongueSr, Sorting2DHelper.BandVfx, 2);
        }

        void HandleTongueHit(DamageResult res, Collider2D other)
        {
            if (res == DamageResult.Damaged && other != null && other.CompareTag("Player"))
            {
                int stolen = GameSessionState.HasInstance ? GameSessionState.Instance.TryStealGold(10) : 0;
                if (stolen > 0)
                {
                    _stolenGold += stolen;
                    string msg = string.Format(LocalizationTable.Get("hud_frog_stole"), stolen);
                    FloatingText2D.Spawn(other.transform.position + Vector3.up * 2.4f, msg, Palette.BrassGold, 5.4f);
                }
            }
        }

        protected override void RegisterAnimations()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;
            Anim.RegisterClip("Idle", cat.SwampFrogIdle, 5f, true);
            Anim.RegisterClip("Hop", cat.SwampFrogHop, 10f, true);
            Anim.RegisterClip("Telegraph", cat.SwampFrogTelegraph, 8f, false);
            Anim.RegisterClip("Tongue", cat.SwampFrogTongue, 14f, false);
            Anim.RegisterClip("Stagger", cat.SwampFrogStagger, 6f, false);
            Anim.Play("Idle", true);
        }

        public override void RespawnAtOrigin()
        {
            if (_attackCo != null) StopCoroutine(_attackCo);
            _attackCo = null;
            _tongueHitbox?.Deactivate();
            if (_tongueSr != null) _tongueSr.enabled = false;
            _stolenGold = 0;
            base.RespawnAtOrigin();
        }

        public override void OnParried(GameObject parrier)
        {
            base.OnParried(parrier);
            _tongueHitbox?.Deactivate();
            if (_tongueSr != null) _tongueSr.enabled = false;
            if (_attackCo != null) { StopCoroutine(_attackCo); _attackCo = null; }
        }

        protected override void HandleDied()
        {
            if (_attackCo != null) StopCoroutine(_attackCo);
            _tongueHitbox?.Deactivate();
            if (_tongueSr != null) _tongueSr.enabled = false;

            if (_stolenGold > 0)
            {
                Pickup2D.Spawn(transform.position + new Vector3(-0.35f, 0.85f, 0f), ResourceType.Gold, _stolenGold);
                _stolenGold = 0;
            }
            base.HandleDied();
        }

        void Update()
        {
            if (Health.IsDead) return;
            if (AttackCooldownTimer > 0f) AttackCooldownTimer -= Time.deltaTime;
            if (_hopTimer > 0f) _hopTimer -= Time.deltaTime;

            if (StaggerTimer > 0f)
            {
                StaggerTimer -= Time.deltaTime;
                Anim.Play("Stagger");
                Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                return;
            }

            if (_attackCo != null) return;

            float dist = DistanceToPlayer();
            if (dist <= AttackRange && AttackCooldownTimer <= 0f)
            {
                _attackCo = StartCoroutine(TongueStrikeRoutine());
                return;
            }

            if (dist <= DetectRange && PlayerTransform != null)
            {
                FacePlayer();
                if (dist > 2.3f)
                {
                    if (_hopTimer <= 0f && Mathf.Abs(Rb.linearVelocity.y) < 0.25f)
                    {
                        _hopTimer = 0.72f;
                        Rb.linearVelocity = new Vector2(Facing * MoveSpeed * 1.18f, 6.2f);
                        GameAudioManager.Instance.PlaySfx(SfxKind.FrogCroak, 0.10f);
                        Anim.Play("Hop", true);
                    }
                    else if (Mathf.Abs(Rb.linearVelocity.y) < 0.25f)
                    {
                        Anim.Play("Idle");
                    }
                }
                else
                {
                    Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                    Anim.Play("Idle");
                }
            }
            else
            {
                if (_hopTimer <= 0f && Mathf.Abs(Rb.linearVelocity.y) < 0.25f)
                {
                    float minX = OriginPosition.x - PatrolHalfWidth;
                    float maxX = OriginPosition.x + PatrolHalfWidth;
                    if (transform.position.x <= minX) Facing = 1;
                    else if (transform.position.x >= maxX) Facing = -1;
                    Anim.SetFacingRight(Facing > 0);
                    _hopTimer = 1.05f;
                    Rb.linearVelocity = new Vector2(Facing * MoveSpeed * 0.75f, 4.8f);
                    Anim.Play("Hop", true);
                }
                else if (Mathf.Abs(Rb.linearVelocity.y) < 0.25f)
                {
                    Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                    Anim.Play("Idle");
                }
            }
        }

        IEnumerator TongueStrikeRoutine()
        {
            FacePlayer();
            Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
            Anim.Play("Telegraph", true);
            if (ExclaimSr != null) ExclaimSr.enabled = true;
            GameAudioManager.Instance.PlaySfx(SfxKind.FrogCroak, 0.08f);
            yield return new WaitForSeconds(0.55f);
            if (ExclaimSr != null) ExclaimSr.enabled = false;

            if (Health.IsDead || StaggerTimer > 0f)
            {
                _attackCo = null;
                yield break;
            }

            Anim.Play("Tongue", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.TongueWhip);

            if (_tongueHitbox != null)
            {
                _tongueHitbox.transform.localPosition = new Vector3(Facing * 1.95f, 0.92f, 0f);
                if (_tongueSr != null)
                {
                    _tongueSr.flipX = Facing < 0;
                    _tongueSr.enabled = true;
                }
                int pLayer = LayerMask.NameToLayer("Player");
                LayerMask pMask = pLayer >= 0 ? (1 << pLayer) : ~0;
                _tongueHitbox.Activate(gameObject, 12, new Vector2(Facing * 7.8f, 3.8f), true, pMask);
            }

            yield return new WaitForSeconds(0.26f);

            _tongueHitbox?.Deactivate();
            if (_tongueSr != null) _tongueSr.enabled = false;
            AttackCooldownTimer = 1.45f;
            _attackCo = null;
        }
    }
}
