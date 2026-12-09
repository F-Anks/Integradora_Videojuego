using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Cave Skeleton (Esqueleto): exclusive to the Forest Cave sub-zone, guarding Coal & Gold veins.
    /// Higher HP, steady march, parryable sword attack.
    /// </summary>
    public class SkeletonEnemy2D : EnemyBase2D
    {
        enum State { Patrol, Chase, Telegraph, Attack, Stagger }
        State _state = State.Patrol;
        float _timer;
        Hitbox2D _hitbox;

        protected override void Awake()
        {
            base.Awake();
            Health.InitializeHealth(75);
            MoveSpeed = 2.6f;
            DetectRange = 8.5f;
            AttackRange = 1.95f;
            GoldDrop = 20;
            BonusDropType = ResourceType.Coal;
            BonusDropAmount = 2;

            var hbGo = new GameObject("SkeletonHitbox");
            hbGo.transform.SetParent(transform, false);
            int layer = LayerMask.NameToLayer("EnemyHitbox");
            if (layer >= 0) hbGo.layer = layer;
            var box = hbGo.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1.45f, 1.3f);
            box.isTrigger = true;
            _hitbox = hbGo.AddComponent<Hitbox2D>();
        }

        protected override void RegisterAnimations()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;
            Anim.RegisterClip("Idle", cat.SkeletonIdle, 6f, true);
            // The skeleton's "walk" drawing barely moves its legs, so patrol uses the run cycle slowly
            // and the chase uses it fast — it now visibly strides instead of sliding left/right.
            var stride = (cat.SkeletonRun != null && cat.SkeletonRun.Length > 0 && cat.SkeletonRun[0] != null) ? cat.SkeletonRun : cat.SkeletonWalk;
            Anim.RegisterClip("Walk", stride, 7f, true);
            Anim.RegisterClip("Run", stride, 12f, true);
            Anim.RegisterClip("Telegraph", cat.SkeletonTelegraph, 8f, false);
            Anim.RegisterClip("Attack", cat.SkeletonAttack, 12f, false);
            Anim.Play("Idle", true);
        }

        void Update()
        {
            if (Health.IsDead) return;
            if (AttackCooldownTimer > 0f) AttackCooldownTimer -= Time.deltaTime;
            if (_hitbox != null)
                _hitbox.transform.localPosition = new Vector3(Facing * 1.05f, 0.9f, 0f);

            if (StaggerTimer > 0f)
            {
                StaggerTimer -= Time.deltaTime;
                _state = State.Stagger;
                _hitbox.Deactivate();
                if (ExclaimSr != null) ExclaimSr.enabled = false;
                Anim.Play("Idle");
                if (StaggerTimer <= 0f) _state = State.Chase;
                return;
            }

            float dist = DistanceToPlayer();
            switch (_state)
            {
                case State.Patrol:
                    PatrolHorizontally();
                    Anim.Play("Walk");
                    if (dist < DetectRange) _state = State.Chase;
                    break;

                case State.Chase:
                    FacePlayer();
                    if (dist > DetectRange * 1.5f) { _state = State.Patrol; break; }
                    if (dist <= AttackRange && AttackCooldownTimer <= 0f)
                    {
                        _state = State.Telegraph;
                        _timer = 0.45f;
                        Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                        if (ExclaimSr != null) ExclaimSr.enabled = true;
                        Anim.Play("Telegraph", true);
                    }
                    else
                    {
                        Rb.linearVelocity = new Vector2(Facing * MoveSpeed, Rb.linearVelocity.y);
                        Anim.Play("Run");
                    }
                    break;

                case State.Telegraph:
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        if (ExclaimSr != null) ExclaimSr.enabled = false;
                        _state = State.Attack;
                        _timer = 0.25f;
                        int pLayer = LayerMask.NameToLayer("Player");
                        _hitbox.Activate(gameObject, 18, new Vector2(6f, 3.5f), true, pLayer >= 0 ? (1 << pLayer) : ~0);
                        Anim.Play("Attack", true);
                        GameAudioManager.Instance.PlaySfx(SfxKind.AttackSwing);
                    }
                    break;

                case State.Attack:
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        _hitbox.Deactivate();
                        AttackCooldownTimer = 1.05f;
                        _state = State.Chase;
                    }
                    break;
            }
        }
    }
}
