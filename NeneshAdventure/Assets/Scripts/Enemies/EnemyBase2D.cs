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

        protected virtual void Awake()
        {
            Rb = GetComponent<Rigidbody2D>();
            Health = GetComponent<HealthComponent>();
            Anim = GetComponent<SpriteFrameAnimator2D>();

            Rb.freezeRotation = true;
            Rb.gravityScale = 3f;
            Rb.interpolation = RigidbodyInterpolation2D.Interpolate;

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
            bool show = cur > 0 && cur < max && !(this is GreatWolfBoss2D);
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
            SmokeDeathEffect.Spawn(transform.position + Vector3.up * 0.85f, 1.75f);
            GameAudioManager.Instance.PlaySfx(SfxKind.EnemySmokeDeath);
            GameSessionState.Instance.EnemiesDefeatedInLevel++;

            if (GoldDrop > 0)
                Pickup2D.Spawn(transform.position + Vector3.up * 0.6f, ResourceType.Gold, GoldDrop);
            if (BonusDropAmount > 0)
                Pickup2D.Spawn(transform.position + new Vector3(0.45f, 0.75f, 0f), BonusDropType, BonusDropAmount);

            gameObject.SetActive(false);
        }

        public virtual void RespawnAtOrigin()
        {
            _alive = true;
            gameObject.SetActive(true);
            transform.position = OriginPosition;
            Rb.linearVelocity = Vector2.zero;
            StaggerTimer = 0f;
            AttackCooldownTimer = 0f;
            Health.InitializeHealth(Health.MaxHealth);
            if (ExclaimSr != null) ExclaimSr.enabled = false;
            if (_hpBarRoot != null) _hpBarRoot.gameObject.SetActive(false);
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
