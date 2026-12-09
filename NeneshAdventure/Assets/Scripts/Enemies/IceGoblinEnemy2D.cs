using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.World;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Duende de Hielo (Level 4 Montaña): small, quick spear-wielder in a parka.
    /// Up close: telegraphed spear thrust (parryable). Mid range: throws an ice spear (parryable)
    /// and keeps its distance, so Nenesh has to close in or parry the spear back.
    /// </summary>
    public class IceGoblinEnemy2D : EnemyBase2D
    {
        enum State { Patrol, Chase, Telegraph, Thrust, Throw, Recover }
        State _state = State.Patrol;
        float _timer;
        float _throwCooldown;
        Hitbox2D _hitbox;
        public float ThrowMinRange = 3.4f;
        public float ThrowMaxRange = 8.5f;
        [Tooltip("Level 5 (Caldera): Duende de Lava — fire sprites, throws fireballs, a bit tougher.")]
        public bool FireVariant;

        protected override void Awake()
        {
            base.Awake();
            Health.InitializeHealth(55);
            MoveSpeed = 3.6f;
            DetectRange = 10f;
            AttackRange = 1.8f;
            GoldDrop = 14;
            BonusDropType = ResourceType.Leather;
            BonusDropAmount = 1;
            PatrolHalfWidth = 3.5f;
            if (FireVariant)
            {
                Health.InitializeHealth(75);
                MoveSpeed = 3.9f;
                GoldDrop = 20;
                BonusDropType = ResourceType.Coal;
            }

            var hbGo = new GameObject("GoblinSpearHitbox");
            hbGo.transform.SetParent(transform, false);
            int layer = LayerMask.NameToLayer("EnemyHitbox");
            if (layer >= 0) hbGo.layer = layer;
            var box = hbGo.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1.8f, 0.7f);
            box.isTrigger = true;
            _hitbox = hbGo.AddComponent<Hitbox2D>();
        }

        protected override void RegisterAnimations()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;
            bool fire = FireVariant && cat.LavaGoblinIdle != null && cat.LavaGoblinIdle.Length > 0 && cat.LavaGoblinIdle[0] != null;
            Anim.RegisterClip("Idle", fire ? cat.LavaGoblinIdle : cat.IceGoblinIdle, 6f, true);
            Anim.RegisterClip("Walk", fire ? cat.LavaGoblinWalk : cat.IceGoblinWalk, 10f, true);
            Anim.RegisterClip("Telegraph", fire ? cat.LavaGoblinTelegraph : cat.IceGoblinTelegraph, 7f, false);
            Anim.RegisterClip("Thrust", fire ? cat.LavaGoblinAttack : cat.IceGoblinAttack, 12f, false);
            Anim.RegisterClip("Throw", fire ? cat.LavaGoblinThrow : cat.IceGoblinThrow, 10f, false);
            Anim.RegisterClip("Stagger", fire ? cat.LavaGoblinStagger : cat.IceGoblinStagger, 6f, false);
            Anim.Play("Idle", true);
        }

        public override void RespawnAtOrigin()
        {
            base.RespawnAtOrigin();
            _state = State.Patrol;
            _hitbox?.Deactivate();
        }

        LayerMask PlayerMask
        {
            get
            {
                int pLayer = LayerMask.NameToLayer("Player");
                return pLayer >= 0 ? (LayerMask)(1 << pLayer) : (LayerMask)~0;
            }
        }

        void Update()
        {
            if (Health.IsDead) return;
            if (AttackCooldownTimer > 0f) AttackCooldownTimer -= Time.deltaTime;
            if (_throwCooldown > 0f) _throwCooldown -= Time.deltaTime;
            if (_hitbox != null) _hitbox.transform.localPosition = new Vector3(Facing * 1.05f, 0.85f, 0f);

            if (StaggerTimer > 0f)
            {
                StaggerTimer -= Time.deltaTime;
                _hitbox.Deactivate();
                if (ExclaimSr != null) ExclaimSr.enabled = false;
                Anim.Play("Stagger");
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
                    else if (dist >= ThrowMinRange && dist <= ThrowMaxRange && _throwCooldown <= 0f)
                    {
                        _state = State.Throw;
                        _timer = 0.55f;
                        Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                        Anim.Play("Telegraph", true);
                    }
                    else
                    {
                        Rb.linearVelocity = new Vector2(Facing * MoveSpeed, Rb.linearVelocity.y);
                        Anim.Play("Walk");
                    }
                    break;

                case State.Telegraph:
                    _timer -= Time.deltaTime;
                    Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                    if (_timer <= 0f)
                    {
                        if (ExclaimSr != null) ExclaimSr.enabled = false;
                        _state = State.Thrust;
                        _timer = 0.28f;
                        _hitbox.Activate(gameObject, 14, new Vector2(Facing * 6.5f, 3f), true, PlayerMask);
                        Rb.linearVelocity = new Vector2(Facing * 3.5f, Rb.linearVelocity.y);
                        Anim.Play("Thrust", true);
                        GameAudioManager.Instance.PlaySfx(SfxKind.AttackSwing, 0.1f);
                    }
                    break;

                case State.Thrust:
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        _hitbox.Deactivate();
                        AttackCooldownTimer = 1.1f;
                        _state = State.Recover;
                        _timer = 0.4f;
                        Anim.Play("Idle", true);
                    }
                    break;

                case State.Throw:
                    _timer -= Time.deltaTime;
                    FacePlayer();
                    if (_timer <= 0f)
                    {
                        Anim.Play("Throw", true);
                        var cat = SpriteCatalog.Load();
                        Sprite projSp = cat != null ? (FireVariant && cat.VfxFireball != null ? cat.VfxFireball : cat.VfxIceSpear) : null;
                        if (projSp != null && PlayerTransform != null)
                        {
                            Vector3 spawn = transform.position + new Vector3(Facing * 0.9f, 1.05f, 0f);
                            Vector2 dir = ((Vector2)(PlayerTransform.position + Vector3.up * 0.9f - spawn)).normalized;
                            dir.y = Mathf.Clamp(dir.y, -0.35f, 0.35f);
                            BossProjectile2D.Spawn(spawn, dir.normalized * 10.5f, projSp, true, FireVariant ? 14 : 12, gameObject, 1.2f);
                        }
                        GameAudioManager.Instance.PlaySfx(SfxKind.Dash, 0.1f);
                        _throwCooldown = 2.6f;
                        _state = State.Recover;
                        _timer = 0.6f;
                    }
                    break;

                case State.Recover:
                    _timer -= Time.deltaTime;
                    Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                    if (_timer <= 0f) _state = State.Chase;
                    break;
            }
        }
    }
}
