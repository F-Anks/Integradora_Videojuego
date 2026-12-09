using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.World;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Forest Wild Wolf (Lobo salvaje): stalks, crouches in telegraph, then lunges rapidly.
    /// Drops Raw Meat + Leather.
    /// </summary>
    public class WildWolfEnemy2D : EnemyBase2D
    {
        enum State { Patrol, Stalk, Telegraph, Lunge, Recover, Stagger }
        [Tooltip("Level 4 (Montaña): white Snow Wolf sprites, tougher and faster.")]
        public bool SnowVariant;

        State _state = State.Patrol;
        float _timer;
        Hitbox2D _hitbox;

        protected override void Awake()
        {
            base.Awake();
            Health.InitializeHealth(45);
            MoveSpeed = 4.6f;
            DetectRange = 10.5f;
            AttackRange = 5.2f;
            GoldDrop = 8;
            BonusDropType = ResourceType.Leather;
            BonusDropAmount = 1;
            if (SnowVariant)
            {
                Health.InitializeHealth(70);
                MoveSpeed = 5.2f;
                GoldDrop = 16;
            }

            var hbGo = new GameObject("WolfHitbox");
            hbGo.transform.SetParent(transform, false);
            int layer = LayerMask.NameToLayer("EnemyHitbox");
            if (layer >= 0) hbGo.layer = layer;
            var box = hbGo.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1.6f, 1.05f);
            box.isTrigger = true;
            _hitbox = hbGo.AddComponent<Hitbox2D>();
        }

        protected override void RegisterAnimations()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;
            bool snow = SnowVariant && cat.SnowWolfIdle != null && cat.SnowWolfIdle.Length > 0 && cat.SnowWolfIdle[0] != null;
            Anim.RegisterClip("Idle", snow ? cat.SnowWolfIdle : cat.WildWolfIdle, 6f, true);
            Anim.RegisterClip("Run", snow ? cat.SnowWolfRun : cat.WildWolfRun, 13f, true);
            Anim.RegisterClip("Telegraph", snow ? cat.SnowWolfTelegraph : cat.WildWolfTelegraph, 8f, false);
            Anim.RegisterClip("Lunge", snow ? cat.SnowWolfLunge : cat.WildWolfLunge, 10f, false);
            Anim.Play("Idle", true);
        }

        protected override void HandleDied()
        {
            Pickup2D.Spawn(transform.position + new Vector3(-0.4f, 0.7f, 0f), ResourceType.RawMeat, 1);
            base.HandleDied();
        }

        void Update()
        {
            if (Health.IsDead) return;
            if (AttackCooldownTimer > 0f) AttackCooldownTimer -= Time.deltaTime;
            if (_hitbox != null)
                _hitbox.transform.localPosition = new Vector3(Facing * 0.55f, 0.65f, 0f);

            if (StaggerTimer > 0f)
            {
                StaggerTimer -= Time.deltaTime;
                _state = State.Stagger;
                _hitbox.Deactivate();
                if (ExclaimSr != null) ExclaimSr.enabled = false;
                Anim.Play("Idle");
                if (StaggerTimer <= 0f) _state = State.Stalk;
                return;
            }

            float dist = DistanceToPlayer();
            switch (_state)
            {
                case State.Patrol:
                    PatrolHorizontally();
                    Anim.Play("Run");
                    if (dist < DetectRange) _state = State.Stalk;
                    break;

                case State.Stalk:
                    FacePlayer();
                    if (dist > DetectRange * 1.4f) { _state = State.Patrol; break; }
                    if (dist <= AttackRange && AttackCooldownTimer <= 0f)
                    {
                        _state = State.Telegraph;
                        _timer = 0.36f;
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
                        _state = State.Lunge;
                        _timer = 0.34f;
                        int pLayer = LayerMask.NameToLayer("Player");
                        _hitbox.Activate(gameObject, 14, new Vector2(7f, 3.8f), true, pLayer >= 0 ? (1 << pLayer) : ~0);
                        Rb.linearVelocity = new Vector2(Facing * 11.5f, 3.6f);
                        Anim.Play("Lunge", true);
                        GameAudioManager.Instance.PlaySfx(SfxKind.Dash);
                    }
                    break;

                case State.Lunge:
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        _hitbox.Deactivate();
                        _state = State.Recover;
                        _timer = 0.55f;
                        AttackCooldownTimer = 1.1f;
                    }
                    break;

                case State.Recover:
                    _timer -= Time.deltaTime;
                    Rb.linearVelocity = new Vector2(Rb.linearVelocity.x * 0.9f, Rb.linearVelocity.y);
                    Anim.Play("Idle");
                    if (_timer <= 0f) _state = State.Stalk;
                    break;
            }
        }
    }
}
