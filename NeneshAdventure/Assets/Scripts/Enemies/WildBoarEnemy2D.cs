using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.World;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Forest Wild Boar (Jabali): sturdy beast that patrols paths, snorts with dust telegraph,
    /// and charges straight through. Drops Raw Meat + Leather.
    /// </summary>
    public class WildBoarEnemy2D : EnemyBase2D
    {
        enum State { Patrol, Telegraph, Charge, Recover, Stagger }
        State _state = State.Patrol;
        float _timer;
        Hitbox2D _hitbox;

        protected override void Awake()
        {
            base.Awake();
            Health.InitializeHealth(65);
            PatrolHalfWidth = 5.5f;
            MoveSpeed = 2.6f;
            DetectRange = 9.5f;
            AttackRange = 7.5f;
            GoldDrop = 10;
            BonusDropType = ResourceType.RawMeat;
            BonusDropAmount = 2;

            var hbGo = new GameObject("BoarHitbox");
            hbGo.transform.SetParent(transform, false);
            int layer = LayerMask.NameToLayer("EnemyHitbox");
            if (layer >= 0) hbGo.layer = layer;
            var box = hbGo.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1.55f, 1.1f);
            box.isTrigger = true;
            _hitbox = hbGo.AddComponent<Hitbox2D>();
        }

        protected override void RegisterAnimations()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;
            Anim.RegisterClip("Idle", cat.BoarIdle, 5f, true);
            Anim.RegisterClip("Walk", cat.BoarWalk, 8f, true);
            Anim.RegisterClip("Telegraph", cat.BoarTelegraph, 8f, false);
            Anim.RegisterClip("Charge", cat.BoarCharge, 12f, true);
            Anim.Play("Idle", true);
        }

        protected override void HandleDied()
        {
            Pickup2D.Spawn(transform.position + new Vector3(-0.35f, 0.7f, 0f), ResourceType.Leather, 1);
            base.HandleDied();
        }

        void Update()
        {
            if (Health.IsDead) return;
            if (AttackCooldownTimer > 0f) AttackCooldownTimer -= Time.deltaTime;
            if (_hitbox != null)
                _hitbox.transform.localPosition = new Vector3(Facing * 0.45f, 0.65f, 0f);

            if (StaggerTimer > 0f)
            {
                StaggerTimer -= Time.deltaTime;
                _state = State.Stagger;
                _hitbox.Deactivate();
                if (ExclaimSr != null) ExclaimSr.enabled = false;
                Anim.Play("Idle");
                if (StaggerTimer <= 0f) _state = State.Patrol;
                return;
            }

            float dist = DistanceToPlayer();
            switch (_state)
            {
                case State.Patrol:
                    PatrolHorizontally();
                    Anim.Play("Walk");
                    if (dist <= AttackRange && AttackCooldownTimer <= 0f)
                    {
                        FacePlayer();
                        _state = State.Telegraph;
                        _timer = 0.55f;
                        Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                        if (ExclaimSr != null) ExclaimSr.enabled = true;
                        Anim.Play("Telegraph", true);
                        GameAudioManager.Instance.PlaySfx(SfxKind.BoarSnort);
                        WorldVfxPool2D.Instance?.SpawnDustPuff(transform.position, 2);
                    }
                    break;

                case State.Telegraph:
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        if (ExclaimSr != null) ExclaimSr.enabled = false;
                        _state = State.Charge;
                        _timer = 0.65f;
                        int pLayer = LayerMask.NameToLayer("Player");
                        _hitbox.Activate(gameObject, 16, new Vector2(8f, 3.5f), true, pLayer >= 0 ? (1 << pLayer) : ~0);
                        Anim.Play("Charge", true);
                    }
                    break;

                case State.Charge:
                    _timer -= Time.deltaTime;
                    Rb.linearVelocity = new Vector2(Facing * 9.8f, Rb.linearVelocity.y);
                    if (_timer <= 0f)
                    {
                        _hitbox.Deactivate();
                        _state = State.Recover;
                        _timer = 0.65f;
                        AttackCooldownTimer = 1.4f;
                    }
                    break;

                case State.Recover:
                    _timer -= Time.deltaTime;
                    Rb.linearVelocity = new Vector2(Rb.linearVelocity.x * 0.85f, Rb.linearVelocity.y);
                    Anim.Play("Idle");
                    if (_timer <= 0f) _state = State.Patrol;
                    break;
            }
        }
    }
}
