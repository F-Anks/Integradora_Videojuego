using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.World;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Salamandra Ígnea (Level 5 Caldera): low fire lizard. Crawls along the rock, and when Nenesh is in
    /// front of it, opens its jaws (tell) and spits a short burst of 3 fireballs — the last one is gold
    /// (parryable). Its low body also burns on contact.
    /// </summary>
    public class SalamanderEnemy2D : EnemyBase2D
    {
        enum State { Patrol, Chase, Telegraph, Breath, Recover }
        State _state = State.Patrol;
        float _timer;
        int _shots;
        float _bodyRefresh;
        Hitbox2D _body;
        public float BreathRange = 6.5f;

        protected override void Awake()
        {
            base.Awake();
            Health.InitializeHealth(65);
            MoveSpeed = 2.6f;
            DetectRange = 9f;
            GoldDrop = 18;
            BonusDropType = ResourceType.Leather;
            BonusDropAmount = 1;
            PatrolHalfWidth = 3.5f;

            var hbGo = new GameObject("SalamanderBody");
            hbGo.transform.SetParent(transform, false);
            int layer = LayerMask.NameToLayer("EnemyHitbox");
            if (layer >= 0) hbGo.layer = layer;
            var box = hbGo.AddComponent<BoxCollider2D>();
            box.size = new Vector2(1.6f, 0.6f);
            box.offset = new Vector2(0f, 0.35f);
            box.isTrigger = true;
            _body = hbGo.AddComponent<Hitbox2D>();
            if (ExclaimSr != null) ExclaimSr.transform.localPosition = new Vector3(0f, 1.5f, 0f);
        }

        protected override void Start()
        {
            base.Start();
            _body.Activate(gameObject, 8, new Vector2(Facing * 5f, 4f), false, PlayerMask);
        }

        LayerMask PlayerMask
        {
            get
            {
                int pLayer = LayerMask.NameToLayer("Player");
                return pLayer >= 0 ? (LayerMask)(1 << pLayer) : (LayerMask)~0;
            }
        }

        protected override void RegisterAnimations()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;
            Anim.RegisterClip("Idle", cat.SalamanderIdle, 5f, true);
            Anim.RegisterClip("Walk", cat.SalamanderWalk, 9f, true);
            Anim.RegisterClip("Telegraph", cat.SalamanderTelegraph, 7f, false);
            Anim.RegisterClip("Breath", cat.SalamanderBreath, 9f, false);
            Anim.RegisterClip("Stagger", cat.SalamanderStagger, 6f, false);
            Anim.Play("Idle", true);
        }

        public override void RespawnAtOrigin()
        {
            base.RespawnAtOrigin();
            _state = State.Patrol;
            _body?.Activate(gameObject, 8, new Vector2(Facing * 5f, 4f), false, PlayerMask);
        }

        void Update()
        {
            if (Health.IsDead) return;
            if (AttackCooldownTimer > 0f) AttackCooldownTimer -= Time.deltaTime;
            // burning body: contact damage re-arms every 1.2 s
            _bodyRefresh -= Time.deltaTime;
            if (_bodyRefresh <= 0f)
            {
                _bodyRefresh = 1.2f;
                _body.Activate(gameObject, 8, new Vector2(Facing * 5f, 4f), false, PlayerMask);
            }
            if (StaggerTimer > 0f)
            {
                StaggerTimer -= Time.deltaTime;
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
                    if (dist <= BreathRange && AttackCooldownTimer <= 0f)
                    {
                        _state = State.Telegraph;
                        _timer = 0.6f;
                        Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                        if (ExclaimSr != null) ExclaimSr.enabled = true;
                        Anim.Play("Telegraph", true);
                    }
                    else if (dist > 2.2f)
                    {
                        Rb.linearVelocity = new Vector2(Facing * MoveSpeed, Rb.linearVelocity.y);
                        Anim.Play("Walk");
                    }
                    else
                    {
                        Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                        Anim.Play("Idle");
                    }
                    break;

                case State.Telegraph:
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        if (ExclaimSr != null) ExclaimSr.enabled = false;
                        _state = State.Breath;
                        _shots = 0;
                        _timer = 0f;
                        Anim.Play("Breath", true);
                    }
                    break;

                case State.Breath:
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        var cat = SpriteCatalog.Load();
                        bool gold = _shots == 2;
                        Sprite sp = gold ? cat?.VfxFireballParry : cat?.VfxFireball;
                        if (sp != null)
                            BossProjectile2D.Spawn(transform.position + new Vector3(Facing * 1.1f, 0.5f, 0f), new Vector2(Facing * 8.5f, 0f), sp, gold, 12, gameObject, 1.15f).Lifetime = 1.1f;
                        GameAudioManager.Instance.PlaySfx(SfxKind.Dash, 0.15f);
                        _shots++;
                        _timer = 0.28f;
                        if (_shots >= 3)
                        {
                            AttackCooldownTimer = 2.2f;
                            _state = State.Recover;
                            _timer = 0.5f;
                            Anim.Play("Idle", true);
                        }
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
