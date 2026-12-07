using System;
using System.Collections;
using UnityEngine;
using NeneshAdventure.Animation;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.World;

namespace NeneshAdventure.Player
{
    /// <summary>
    /// Handles Nenesh's Stick melee attack (X), Barrel-Lid Block (hold C),
    /// and Timed Parry (tap C right before impact -> 0 damage, golden spark, stuns attacker).
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(NeneshController2D))]
    public class NeneshCombat2D : MonoBehaviour
    {
        public int AttackDamage = 25;
        public float AttackDuration = 0.22f;
        public float AttackCooldown = 0.30f;
        public Vector2 AttackOffset = new Vector2(1.15f, 0.9f);
        public Vector2 AttackBoxSize = new Vector2(1.55f, 1.25f);

        public float ParryWindowSeconds = 0.22f;
        public float ParryCooldownSeconds = 0.42f;

        public event Action OnPerfectParry;

        NeneshInputReader _input;
        NeneshController2D _ctrl;
        HealthComponent _health;
        SpriteFrameAnimator2D _anim;
        Hitbox2D _meleeHitbox;
        SpriteRenderer _slashSr;

        float _attackTimer;
        float _attackCooldownTimer;
        float _parryWindowTimer;
        float _parryCooldownTimer;
        float _parryFlashTimer;
        bool _isBlocking;

        public bool IsAttacking => _attackTimer > 0f;
        public bool IsBlocking => _isBlocking;
        public bool IsParryFlashActive => _parryFlashTimer > 0f;

        void Awake()
        {
            _input = GetComponent<NeneshInputReader>();
            _ctrl = GetComponent<NeneshController2D>();
            _health = GetComponent<HealthComponent>();
            _anim = GetComponent<SpriteFrameAnimator2D>();

            BuildMeleeHitbox();
            _health.InterceptDamage = InterceptIncomingDamage;
        }

        void BuildMeleeHitbox()
        {
            var go = new GameObject("PlayerMeleeHitbox");
            go.transform.SetParent(transform, false);
            int layer = LayerMask.NameToLayer("PlayerHitbox");
            if (layer >= 0) go.layer = layer;

            var col = go.AddComponent<BoxCollider2D>();
            col.size = AttackBoxSize;
            col.isTrigger = true;
            _meleeHitbox = go.AddComponent<Hitbox2D>();
            _meleeHitbox.OnHit += HandleHit;

            var vfx = new GameObject("SlashVfx");
            vfx.transform.SetParent(go.transform, false);
            _slashSr = vfx.AddComponent<SpriteRenderer>();
            _slashSr.enabled = false;
            Sorting2DHelper.ApplyOrder(_slashSr, Sorting2DHelper.BandVfx, 1);
        }

        void Update()
        {
            if (_health.IsDead) return;

            if (_attackCooldownTimer > 0f) _attackCooldownTimer -= Time.deltaTime;
            if (_parryWindowTimer > 0f) _parryWindowTimer -= Time.deltaTime;
            if (_parryCooldownTimer > 0f) _parryCooldownTimer -= Time.deltaTime;
            if (_parryFlashTimer > 0f) _parryFlashTimer -= Time.deltaTime;

            if (_attackTimer > 0f)
            {
                _attackTimer -= Time.deltaTime;
                if (_attackTimer <= 0f)
                {
                    _meleeHitbox.Deactivate();
                    if (_slashSr != null) _slashSr.enabled = false;
                }
            }

            if (_meleeHitbox != null)
            {
                _meleeHitbox.transform.localPosition = new Vector3(AttackOffset.x * _ctrl.Facing, AttackOffset.y, 0f);
                if (_slashSr != null) _slashSr.flipX = _ctrl.Facing < 0;
            }

            if (_input == null) return;

            if (_input.BlockPressed && _parryCooldownTimer <= 0f && !IsAttacking && !_ctrl.IsDashing)
            {
                _parryWindowTimer = ParryWindowSeconds;
                _parryCooldownTimer = ParryCooldownSeconds;
            }
            _isBlocking = _input.BlockHeld && !IsAttacking && !_ctrl.IsDashing;

            if (_input.AttackPressed && _attackCooldownTimer <= 0f && !_ctrl.IsDashing && !_isBlocking)
            {
                TriggerAttack();
            }
        }

        void TriggerAttack()
        {
            _attackTimer = AttackDuration;
            _attackCooldownTimer = AttackCooldown;

            int enemyLayer = LayerMask.NameToLayer("Enemy");
            LayerMask mask = enemyLayer >= 0 ? (1 << enemyLayer) : ~0;
            _meleeHitbox.Activate(gameObject, AttackDamage, new Vector2(5.5f, 2.8f), false, mask);

            var cat = SpriteCatalog.Load();
            if (_slashSr != null && cat != null && cat.VfxSlash != null && cat.VfxSlash.Length > 0)
            {
                _slashSr.sprite = cat.VfxSlash[0];
                _slashSr.enabled = true;
            }

            _anim.Play("Attack", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.AttackSwing);
        }

        void HandleHit(DamageResult res, Collider2D other)
        {
            if (res == DamageResult.Damaged)
            {
                GameAudioManager.Instance.PlaySfx(SfxKind.HitEnemy);
                var cam = FindAnyObjectByType<CameraFollow2D>();
                cam?.TriggerShake(0.12f, 0.08f);
                StartCoroutine(HitstopRoutine(0.035f));
            }
        }

        DamageResult? InterceptIncomingDamage(DamageInfo info)
        {
            if (_ctrl.IsDashing) return DamageResult.Ignored;

            if (info.IsParryable && _parryWindowTimer > 0f)
            {
                _parryWindowTimer = 0f;
                _parryFlashTimer = 0.28f;
                _anim.TriggerFlash(Palette.ComicYellow, 0.24f);
                SpawnParrySpark();
                GameAudioManager.Instance.PlaySfx(SfxKind.Parry);
                var cam = FindAnyObjectByType<CameraFollow2D>();
                cam?.TriggerShake(0.22f, 0.14f);
                StartCoroutine(HitstopRoutine(0.06f));
                OnPerfectParry?.Invoke();
                return DamageResult.Parried;
            }

            if (_isBlocking)
            {
                GameAudioManager.Instance.PlaySfx(SfxKind.Block);
                _anim.TriggerFlash(Palette.UiCream, 0.12f);
                return DamageResult.Blocked;
            }

            return null;
        }

        void SpawnParrySpark()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null || cat.VfxParrySpark == null) return;
            var go = new GameObject("ParrySparkVfx");
            go.transform.position = transform.position + new Vector3(_ctrl.Facing * 0.75f, 0.95f, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandVfx, 4));
            go.transform.localScale = Vector3.one * 1.6f;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = cat.VfxParrySpark;
            Sorting2DHelper.ApplyOrder(sr, Sorting2DHelper.BandVfx, 4);
            Destroy(go, 0.24f);
        }

        static IEnumerator HitstopRoutine(float seconds)
        {
            if (Time.timeScale <= 0.01f) yield break;
            Time.timeScale = 0.05f;
            yield return new WaitForSecondsRealtime(seconds);
            if (Time.timeScale > 0f) Time.timeScale = 1f;
        }
    }
}
