using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.World;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Gólem de Arena (Level 3 Desert): slow, heavy sand brute. Rises from the dunes when Nenesh approaches,
    /// telegraphs (red glow + !) and throws a wide, parryable sand haymaker that also kicks up a short ground wave.
    /// Drops Gold + Stone.
    /// </summary>
    public class SandGolemEnemy2D : EnemyBase2D
    {
        [Tooltip("Level 5 (Caldera): Gólem de Magma — magma sprites, fire wave, tougher.")]
        public bool MagmaVariant;

        enum State { Dormant, Chase, Telegraph, Attack, Recover }
        State _state = State.Dormant;
        float _timer;
        Hitbox2D _hitbox;

        protected override void Awake()
        {
            base.Awake();
            Health.InitializeHealth(110);
            MoveSpeed = 2.1f;
            DetectRange = 8.0f;
            AttackRange = 2.4f;
            GoldDrop = 24;
            BonusDropType = ResourceType.Stone;
            BonusDropAmount = 2;
            if (MagmaVariant)
            {
                Health.InitializeHealth(150);
                GoldDrop = 32;
                BonusDropType = ResourceType.Coal;
            }

            var hbGo = new GameObject("SandGolemHitbox");
            hbGo.transform.SetParent(transform, false);
            int layer = LayerMask.NameToLayer("EnemyHitbox");
            if (layer >= 0) hbGo.layer = layer;
            var box = hbGo.AddComponent<BoxCollider2D>();
            box.size = new Vector2(2.1f, 1.7f);
            box.isTrigger = true;
            _hitbox = hbGo.AddComponent<Hitbox2D>();
            if (ExclaimSr != null) ExclaimSr.transform.localPosition = new Vector3(0f, 3.2f, 0f);
        }

        protected override void RegisterAnimations()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;
            bool magma = MagmaVariant && cat.MagmaGolemIdle != null && cat.MagmaGolemIdle.Length > 0 && cat.MagmaGolemIdle[0] != null;
            Anim.RegisterClip("Idle", magma ? cat.MagmaGolemIdle : cat.SandGolemIdle, 5f, true);
            Anim.RegisterClip("Walk", magma ? cat.MagmaGolemWalk : cat.SandGolemWalk, 7f, true);
            Anim.RegisterClip("Telegraph", magma ? cat.MagmaGolemTelegraph : cat.SandGolemTelegraph, 8f, true);
            Anim.RegisterClip("Attack", magma ? cat.MagmaGolemAttack : cat.SandGolemAttack, 10f, false);
            Anim.RegisterClip("Stagger", magma ? cat.MagmaGolemStagger : cat.SandGolemStagger, 6f, false);
            Anim.Play("Idle", true);
        }

        public override void RespawnAtOrigin()
        {
            base.RespawnAtOrigin();
            _state = State.Dormant;
            _hitbox?.Deactivate();
            Anim.Play("Idle", true);
        }

        void Update()
        {
            if (Health.IsDead) return;
            if (AttackCooldownTimer > 0f) AttackCooldownTimer -= Time.deltaTime;
            if (_hitbox != null)
                _hitbox.transform.localPosition = new Vector3(Facing * 1.35f, 1.0f, 0f);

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
                case State.Dormant:
                    Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                    Anim.Play("Idle");
                    if (dist < DetectRange)
                    {
                        _state = State.Chase;
                        WorldVfxPool2D.Instance?.SpawnDustPuff(transform.position, 2);
                    }
                    break;

                case State.Chase:
                    FacePlayer();
                    if (dist > DetectRange * 1.6f) { _state = State.Dormant; break; }
                    if (dist <= AttackRange && AttackCooldownTimer <= 0f)
                    {
                        _state = State.Telegraph;
                        _timer = 0.55f;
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
                        _timer = 0.32f;
                        int pLayer = LayerMask.NameToLayer("Player");
                        LayerMask mask = pLayer >= 0 ? (1 << pLayer) : ~0;
                        _hitbox.Activate(gameObject, 18, new Vector2(Facing * 8f, 4.5f), true, mask);
                        Anim.Play("Attack", true);
                        GameAudioManager.Instance.PlaySfx(SfxKind.BossSlam, 0.1f);
                        WorldVfxPool2D.Instance?.SpawnDustPuff(transform.position + new Vector3(Facing * 1.6f, 0f, 0f), 3);
                        var cat = SpriteCatalog.Load();
                        Sprite waveSp = cat != null ? (MagmaVariant && cat.VfxFireWave != null ? cat.VfxFireWave : cat.VfxSandWave) : null;
                        if (waveSp != null)
                            BossProjectile2D.Spawn(transform.position + new Vector3(Facing * 1.7f, 0.45f, 0f), new Vector2(Facing * 7.5f, 0f), waveSp, false, MagmaVariant ? 15 : 12, gameObject, 1.3f).Lifetime = 0.9f;
                    }
                    break;

                case State.Attack:
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        _hitbox.Deactivate();
                        AttackCooldownTimer = 1.4f;
                        _state = State.Recover;
                        _timer = 0.45f;
                        Anim.Play("Idle", true);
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
