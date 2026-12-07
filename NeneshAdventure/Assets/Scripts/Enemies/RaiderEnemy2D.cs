using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Raider (Bandido): patrols the forest path, alerts with (!), telegraphs, and performs a parryable melee strike.
    /// Drops Gold + Rope or Flint.
    /// </summary>
    public class RaiderEnemy2D : EnemyBase2D
    {
        enum State { Patrol, Chase, Telegraph, Attack, Stagger }
        State _state = State.Patrol;
        float _timer;
        Hitbox2D _hitbox;

        protected override void Awake()
        {
            base.Awake();
            Health.InitializeHealth(60);
            MoveSpeed = 3.2f;
            DetectRange = 9.0f;
            AttackRange = 1.9f;
            GoldDrop = 15;
            BonusDropType = ResourceType.Rope;
            BonusDropAmount = 1;

            var hbGo = new GameObject("RaiderHitbox");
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
            Anim.RegisterClip("Idle", cat.RaiderIdle, 6f, true);
            Anim.RegisterClip("Walk", cat.RaiderWalk, 10f, true);
            Anim.RegisterClip("Telegraph", cat.RaiderTelegraph, 8f, false);
            Anim.RegisterClip("Attack", cat.RaiderAttack, 13f, false);
            Anim.RegisterClip("Stagger", cat.RaiderStagger, 7f, false);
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
                    if (dist > DetectRange * 1.45f) { _state = State.Patrol; break; }
                    if (dist <= AttackRange && AttackCooldownTimer <= 0f)
                    {
                        _state = State.Telegraph;
                        _timer = 0.42f;
                        Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                        if (ExclaimSr != null) ExclaimSr.enabled = true;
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
                        _state = State.Attack;
                        _timer = 0.24f;
                        int pLayer = LayerMask.NameToLayer("Player");
                        _hitbox.Activate(gameObject, 15, new Vector2(6f, 3.5f), true, pLayer >= 0 ? (1 << pLayer) : ~0);
                        Rb.linearVelocity = new Vector2(Facing * 4.5f, Rb.linearVelocity.y);
                        Anim.Play("Attack", true);
                        GameAudioManager.Instance.PlaySfx(SfxKind.AttackSwing);
                    }
                    break;

                case State.Attack:
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        _hitbox.Deactivate();
                        AttackCooldownTimer = 0.95f;
                        _state = State.Chase;
                    }
                    break;
            }
        }
    }
}
