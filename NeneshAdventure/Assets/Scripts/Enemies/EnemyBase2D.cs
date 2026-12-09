using UnityEngine;
using NeneshAdventure.Animation;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.World;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Shared 2D enemy base: patrol bounds, player detection, Parry stagger,
    /// small overhead HP bar when damaged, no-blood smoke death, loot drops, and checkpoint respawn.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(SpriteFrameAnimator2D))]
    public abstract class EnemyBase2D : MonoBehaviour, IParryableAttacker
    {
        [Header("AI Tuning")]
        public float PatrolHalfWidth = 5f;
        public float MoveSpeed = 3.0f;
        public float DetectRange = 9.0f;
        public float AttackRange = 1.9f;

        [Header("Ledge Safety (no more enemies stuck in ravines)")]
        [Tooltip("Stops the enemy at the edge of a ledge/ravine instead of walking off into a pit.")]
        public bool AvoidLedges = true;
        [Tooltip("If knocked into a pit below its spawn, the enemy climbs back to its spawn point after this many seconds.")]
        public float PitRecoverySeconds = 2.0f;

        [Header("Defeat Animation (optional)")]
        public float DeathFrameRate = 6.5f;
        public float DeathLingerSeconds = 1.1f;
        /// <summary>Set by subclasses (in RegisterAnimations) to play a defeat animation before the enemy disappears.</summary>
        protected Sprite[] DeathFrames;
        protected bool HasDeathAnimation => DeathFrames != null && DeathFrames.Length > 0 && DeathFrames[0] != null;

        [Header("Loot")]
        public int GoldDrop = 10;
        public ResourceType BonusDropType = ResourceType.Rope;
        public int BonusDropAmount = 1;

        protected Rigidbody2D Rb;
        protected HealthComponent Health;
        protected SpriteFrameAnimator2D Anim;
        protected Transform PlayerTransform;
        protected SpriteRenderer ExclaimSr;
        protected Vector3 OriginPosition;
        protected int Facing = -1;
        protected float StaggerTimer;
        protected float AttackCooldownTimer;

        Transform _hpBarRoot;
        Transform _hpBarFill;
        bool _alive = true;
        Collider2D _bodyCol;
        float _belowOriginTimer;
        static int _groundMask = -1;

        protected virtual void Awake()
        {
            Rb = GetComponent<Rigidbody2D>();
            Health = GetComponent<HealthComponent>();
            Anim = GetComponent<SpriteFrameAnimator2D>();

            Rb.freezeRotation = true;
            Rb.gravityScale = 3f;
            Rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _bodyCol = GetComponent<Collider2D>();

            OriginPosition = transform.position;
            Health.OnDamaged += HandleDamaged;
            Health.OnHealthChanged += HandleHpChanged;
            Health.OnDied += HandleDied;

            BuildExclaimBadge();
            BuildMiniHealthBar();
            RegisterAnimations();
            Sorting2DHelper.ApplyHierarchyOrder(transform, Sorting2DHelper.BandEnemies);
        }

        void BuildExclaimBadge()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null || cat.VfxExclaim == null) return;
            var go = new GameObject("ExclaimBadge");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 2.35f, 0f);
            ExclaimSr = go.AddComponent<SpriteRenderer>();
            ExclaimSr.sprite = cat.VfxExclaim;
            ExclaimSr.enabled = false;
            Sorting2DHelper.ApplyOrder(ExclaimSr, Sorting2DHelper.BandVfx, 3);
        }

        void BuildMiniHealthBar()
        {
            var tex = new Texture2D(2, 2);
            tex.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
            tex.Apply();
            var whiteSp = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 2f);

            var root = new GameObject("MiniHpBar");
            root.transform.SetParent(transform, false);
            root.transform.localPosition = new Vector3(0f, 2.05f, 0f);
            _hpBarRoot = root.transform;

            var bg = new GameObject("Bg");
            bg.transform.SetParent(root.transform, false);
            bg.transform.localScale = new Vector3(1.25f, 0.16f, 1f);
            var bgSr = bg.AddComponent<SpriteRenderer>();
            bgSr.sprite = whiteSp;
            bgSr.color = new Color(0.08f, 0.08f, 0.12f, 0.85f);
            bgSr.sortingOrder = Sorting2DHelper.BandVfx * 20;

            var fill = new GameObject("Fill");
            fill.transform.SetParent(root.transform, false);
            fill.transform.localScale = new Vector3(1.18f, 0.11f, 1f);
            fill.transform.localPosition = new Vector3(0f, 0f, -0.002f);
            var fSr = fill.AddComponent<SpriteRenderer>();
            fSr.sprite = whiteSp;
            fSr.color = Palette.AccentComic;
            fSr.sortingOrder = Sorting2DHelper.BandVfx * 20 + 1;
            _hpBarFill = fill.transform;

            root.SetActive(false);
        }

        void HandleHpChanged(int cur, int max)
        {
            if (_hpBarRoot == null || _hpBarFill == null) return;
            bool show = cur > 0 && cur < max && !(this is BossBase2D);
            _hpBarRoot.gameObject.SetActive(show);
            if (show)
            {
                float ratio = Mathf.Clamp01(cur / (float)Mathf.Max(1, max));
                _hpBarFill.localScale = new Vector3(1.18f * ratio, 0.11f, 1f);
                _hpBarFill.localPosition = new Vector3(-0.59f * (1f - ratio), 0f, -0.002f);
            }
        }

        protected abstract void RegisterAnimations();

        protected virtual void Start()
        {
            var p = GameObject.FindWithTag("Player");
            if (p != null) PlayerTransform = p.transform;
        }

        protected virtual void HandleDamaged(DamageInfo info)
        {
            Anim.TriggerFlash(new Color(1f, 0.50f, 0.50f, 1f), 0.14f);
            Rb.linearVelocity = new Vector2(info.Knockback.x, Mathf.Max(Rb.linearVelocity.y, info.Knockback.y));
        }

        public virtual void OnParried(GameObject parrier)
        {
            StaggerTimer = 1.15f;
            Anim.TriggerFlash(Palette.ComicYellow, 0.35f);
            Rb.linearVelocity = new Vector2(-Facing * 5f, 2.5f);
        }

        protected virtual void HandleDied()
        {
            if (!_alive) return;
            _alive = false;
            if (!HasDeathAnimation)
                SmokeDeathEffect.Spawn(transform.position + Vector3.up * 0.85f, 1.75f);
            GameAudioManager.Instance.PlaySfx(SfxKind.EnemySmokeDeath);
            GameSessionState.Instance.EnemiesDefeatedInLevel++;

            if (GoldDrop > 0)
                Pickup2D.Spawn(transform.position + Vector3.up * 0.6f, ResourceType.Gold, GoldDrop);
            if (BonusDropAmount > 0)
                Pickup2D.Spawn(transform.position + new Vector3(0.45f, 0.75f, 0f), BonusDropType, BonusDropAmount);

            if (HasDeathAnimation && gameObject.activeInHierarchy)
                StartCoroutine(PlayDeathThenHide());
            else
                gameObject.SetActive(false);
        }

        System.Collections.IEnumerator PlayDeathThenHide()
        {
            foreach (var hb in GetComponentsInChildren<Hitbox2D>(true)) hb.Deactivate();
            if (ExclaimSr != null) ExclaimSr.enabled = false;
            if (_hpBarRoot != null) _hpBarRoot.gameObject.SetActive(false);
            Rb.linearVelocity = Vector2.zero;
            Anim.RegisterClip("Death", DeathFrames, DeathFrameRate, false);
            Anim.Play("Death", true);
            yield return new WaitForSeconds(DeathFrames.Length / Mathf.Max(1f, DeathFrameRate) + DeathLingerSeconds);

            var sr = GetComponent<SpriteRenderer>();
            Color baseCol = sr != null ? sr.color : Color.white;
            for (float t = 0f; t < 0.7f && sr != null; t += Time.deltaTime)
            {
                sr.color = new Color(baseCol.r, baseCol.g, baseCol.b, 1f - t / 0.7f);
                yield return null;
            }
            SmokeDeathEffect.Spawn(transform.position + Vector3.up * 0.4f, 1.6f);
            if (sr != null) sr.color = baseCol;
            gameObject.SetActive(false);
        }

        public virtual void RespawnAtOrigin()
        {
            _alive = true;
            gameObject.SetActive(true);
            transform.position = OriginPosition;
            Rb.linearVelocity = Vector2.zero;
            var bodySr = GetComponent<SpriteRenderer>();
            if (bodySr != null) { var c = bodySr.color; c.a = 1f; bodySr.color = c; }
            StaggerTimer = 0f;
            AttackCooldownTimer = 0f;
            Health.InitializeHealth(Health.MaxHealth);
            if (ExclaimSr != null) ExclaimSr.enabled = false;
            if (_hpBarRoot != null) _hpBarRoot.gameObject.SetActive(false);
        }

        static int GroundMask
        {
            get
            {
                if (_groundMask == -1)
                {
                    int m = LayerMask.GetMask("Ground", "OneWayPlatform");
                    _groundMask = m != 0 ? m : Physics2D.DefaultRaycastLayers;
                }
                return _groundMask;
            }
        }

        protected bool IsGroundedEnemy()
        {
            if (_bodyCol == null) return true;
            var b = _bodyCol.bounds;
            return Physics2D.Raycast(new Vector2(b.center.x, b.min.y + 0.05f), Vector2.down, 0.22f, GroundMask).collider != null;
        }

        /// <summary>True when there is floor (within a small step-down) just in front of the enemy.</summary>
        protected bool HasGroundAhead(int dir)
        {
            if (_bodyCol == null) return true;
            var b = _bodyCol.bounds;
            var origin = new Vector2(dir > 0 ? b.max.x + 0.18f : b.min.x - 0.18f, b.min.y + 0.25f);
            return Physics2D.Raycast(origin, Vector2.down, 1.05f, GroundMask).collider != null;
        }

        /// <summary>
        /// Runs after the subclass AI set its velocity this frame: cancels horizontal movement at ledge edges
        /// (fixes Raiders/Wolves walking into the bramble ravines and getting stuck), and recovers enemies
        /// that still end up trapped in a pit.
        /// </summary>
        protected virtual void FixedUpdate()
        {
            if (!_alive || Rb == null || this is BossBase2D || Rb.gravityScale <= 0f) return;

            if (AvoidLedges && Mathf.Abs(Rb.linearVelocity.x) > 0.05f && IsGroundedEnemy())
            {
                int dir = Rb.linearVelocity.x > 0f ? 1 : -1;
                if (!HasGroundAhead(dir))
                    Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
            }

            if (PitRecoverySeconds > 0f && transform.position.y < OriginPosition.y - 1.3f)
            {
                _belowOriginTimer += Time.fixedDeltaTime;
                if (_belowOriginTimer >= PitRecoverySeconds)
                {
                    _belowOriginTimer = 0f;
                    SmokeDeathEffect.Spawn(transform.position + Vector3.up * 0.6f, 1.1f);
                    transform.position = OriginPosition;
                    Rb.linearVelocity = Vector2.zero;
                    SmokeDeathEffect.Spawn(transform.position + Vector3.up * 0.6f, 1.1f);
                }
            }
            else _belowOriginTimer = 0f;
        }

        protected float DistanceToPlayer()
        {
            if (PlayerTransform == null)
            {
                var p = GameObject.FindWithTag("Player");
                if (p != null) PlayerTransform = p.transform;
            }
            return PlayerTransform != null ? Vector2.Distance(transform.position, PlayerTransform.position) : 999f;
        }

        protected void FacePlayer()
        {
            if (PlayerTransform == null) return;
            Facing = PlayerTransform.position.x >= transform.position.x ? 1 : -1;
            Anim.SetFacingRight(Facing > 0);
        }

        protected void PatrolHorizontally()
        {
            float minX = OriginPosition.x - PatrolHalfWidth;
            float maxX = OriginPosition.x + PatrolHalfWidth;
            if (transform.position.x <= minX) Facing = 1;
            else if (transform.position.x >= maxX) Facing = -1;
            Anim.SetFacingRight(Facing > 0);
            Rb.linearVelocity = new Vector2(Facing * MoveSpeed * 0.65f, Rb.linearVelocity.y);
        }
    }
}
