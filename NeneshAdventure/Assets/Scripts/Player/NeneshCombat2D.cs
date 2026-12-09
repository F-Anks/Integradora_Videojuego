using System;
using System.Collections;
using UnityEngine;
using NeneshAdventure.Animation;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.UI;
using NeneshAdventure.World;

namespace NeneshAdventure.Player
{
    /// <summary>
    /// Handles Nenesh's 2-hit Stick combo attack, full-negation Barrel-Lid Shield Block
    /// with Guard Stamina + cyan shield spark + ¡BLOQUEO! popup, and Timed Parry (0 stamina cost + reflect/stun).
    /// </summary>
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(NeneshController2D))]
    public class NeneshCombat2D : MonoBehaviour
    {
        public int AttackDamage = 25;
        public int ComboSecondDamage = 32;
        public float AttackDuration = 0.26f;
        public float AttackCooldown = 0.26f;
        public Vector2 AttackOffset = new Vector2(1.15f, 0.9f);
        public Vector2 AttackBoxSize = new Vector2(1.6f, 1.3f);

        public float ParryWindowSeconds = 0.28f;
        public float ParryCooldownSeconds = 0.35f;

        [Header("Shield Guard")]
        public float MaxGuardStamina = 100f;
        public float GuardStamina { get; private set; } = 100f;
        public float GuardRatio => MaxGuardStamina > 0f ? Mathf.Clamp01(GuardStamina / MaxGuardStamina) : 1f;
        public bool IsGuardBroken => _guardBreakTimer > 0f;

        public event Action OnPerfectParry;
        public event Action OnShieldBlocked;

        NeneshInputReader _input;
        NeneshController2D _ctrl;
        HealthComponent _health;
        SpriteFrameAnimator2D _anim;
        Hitbox2D _meleeHitbox;
        SpriteRenderer _slashSr;

        float _attackTimer;
        float _attackCooldownTimer;
        float _comboWindowTimer;
        float _parryWindowTimer;
        float _parryCooldownTimer;
        float _parryFlashTimer;
        float _guardBreakTimer;
        float _blockVisualTimer;
        bool _isBlocking;
        int _comboStep = 1;
        int _activeDamage = 25;

        public bool IsAttacking => _attackTimer > 0f;
        public bool IsBlocking => _isBlocking;
        public bool IsBlockingVisual => _isBlocking || _blockVisualTimer > 0f;
        public bool IsParryFlashActive => _parryFlashTimer > 0f;
        public int ComboStep => _comboStep;

        void Awake()
        {
            _input = GetComponent<NeneshInputReader>();
            _ctrl = GetComponent<NeneshController2D>();
            _health = GetComponent<HealthComponent>();
            _anim = GetComponent<SpriteFrameAnimator2D>();
            GuardStamina = MaxGuardStamina;

            BuildMeleeHitbox();
            _health.InterceptDamage = InterceptIncomingDamage;
        }

        void Start()
        {
            ApplySessionEquipmentStats();
            if (GameSessionState.HasInstance)
                GameSessionState.Instance.OnEquipmentChanged += ApplySessionEquipmentStats;
        }

        void OnDestroy()
        {
            if (GameSessionState.HasInstance)
            {
                var s = GameSessionState.Instance;
                if (s != null) s.OnEquipmentChanged -= ApplySessionEquipmentStats;
            }
        }

        public void ApplySessionEquipmentStats()
        {
            if (!GameSessionState.HasInstance) return;
            var s = GameSessionState.Instance;
            AttackDamage = s.GetBaseAttackDamage();
            ComboSecondDamage = s.GetComboAttackDamage();

            float prevMaxGuard = MaxGuardStamina;
            MaxGuardStamina = s.GetEffectiveMaxGuardStamina();
            if (MaxGuardStamina > prevMaxGuard)
                GuardStamina = Mathf.Min(MaxGuardStamina, GuardStamina + (MaxGuardStamina - prevMaxGuard));
            else
                GuardStamina = Mathf.Min(MaxGuardStamina, GuardStamina);

            int targetMaxHp = s.GetEffectiveMaxHealth();
            if (_health != null && _health.MaxHealth != targetMaxHp)
            {
                int bonus = Mathf.Max(0, targetMaxHp - _health.MaxHealth);
                _health.SetMaxAndCurrentHealth(targetMaxHp, Mathf.Min(targetMaxHp, _health.CurrentHealth + bonus));
            }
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
            if (_comboWindowTimer > 0f) _comboWindowTimer -= Time.deltaTime;
            if (_parryWindowTimer > 0f) _parryWindowTimer -= Time.deltaTime;
            if (_parryCooldownTimer > 0f) _parryCooldownTimer -= Time.deltaTime;
            if (_parryFlashTimer > 0f) _parryFlashTimer -= Time.deltaTime;
            if (_blockVisualTimer > 0f) _blockVisualTimer -= Time.deltaTime;

            if (_guardBreakTimer > 0f)
            {
                _guardBreakTimer -= Time.deltaTime;
                if (_guardBreakTimer <= 0f) GuardStamina = 48f;
            }

            if (_attackTimer > 0f)
            {
                _attackTimer -= Time.deltaTime;
                if (_slashSr != null && _slashSr.enabled)
                {
                    var cat = SpriteCatalog.Load();
                    var frames = _comboStep == 2 ? cat?.VfxSlashGold : cat?.VfxSlash;
                    if (frames != null && frames.Length > 0)
                    {
                        float p = 1f - Mathf.Clamp01(_attackTimer / AttackDuration);
                        int idx = Mathf.Min(frames.Length - 1, Mathf.FloorToInt(p * frames.Length));
                        _slashSr.sprite = frames[idx];
                    }
                }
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

            if (_input.BlockPressed && _parryCooldownTimer <= 0f && !IsAttacking && !_ctrl.IsDashing && _guardBreakTimer <= 0f)
            {
                _parryWindowTimer = ParryWindowSeconds;
                _parryCooldownTimer = ParryCooldownSeconds;
            }
            _isBlocking = _input.BlockHeld && !IsAttacking && !_ctrl.IsDashing && _guardBreakTimer <= 0f;

            if (!_isBlocking && _guardBreakTimer <= 0f)
                GuardStamina = Mathf.Min(MaxGuardStamina, GuardStamina + 38f * Time.deltaTime);

            if (_input.AttackPressed && _attackCooldownTimer <= 0f && !_ctrl.IsDashing && !_isBlocking)
            {
                TriggerAttack();
            }
        }

        void TriggerAttack()
        {
            _comboStep = (_comboWindowTimer > 0f && _comboStep == 1) ? 2 : 1;
            _activeDamage = _comboStep == 2 ? ComboSecondDamage : AttackDamage;
            _attackTimer = AttackDuration;
            _attackCooldownTimer = AttackCooldown;
            _comboWindowTimer = AttackDuration + 0.32f;

            int enemyLayer = LayerMask.NameToLayer("Enemy");
            LayerMask mask = enemyLayer >= 0 ? (1 << enemyLayer) : ~0;
            _meleeHitbox.Activate(gameObject, _activeDamage, new Vector2(_comboStep == 2 ? 7.2f : 5.5f, 3.0f), false, mask);

            var cat = SpriteCatalog.Load();
            var slashFrames = _comboStep == 2 ? cat?.VfxSlashGold : cat?.VfxSlash;
            if (_slashSr != null && slashFrames != null && slashFrames.Length > 0)
            {
                _slashSr.sprite = slashFrames[0];
                _slashSr.enabled = true;
            }

            _anim.Play(_comboStep == 2 ? "Attack2" : "Attack", true);
            GameAudioManager.Instance.PlaySfx(_comboStep == 2 ? SfxKind.ComboHit : SfxKind.AttackSwing);
        }

        void HandleHit(DamageResult res, Collider2D other)
        {
            if (res == DamageResult.Damaged)
            {
                GameAudioManager.Instance.PlaySfx(SfxKind.HitEnemy);
                var cam = FindAnyObjectByType<CameraFollow2D>();
                cam?.TriggerShake(_comboStep == 2 ? 0.16f : 0.11f, 0.09f);
                if (other != null)
                {
                    Vector3 hitPos = other.bounds.center + Vector3.up * 0.55f;
                    Color popCol = _comboStep == 2 ? Palette.BrassGold : Palette.UiCream;
                    string label = _comboStep == 2 ? $"-{_activeDamage}!" : $"-{_activeDamage}";
                    FloatingText2D.Spawn(hitPos, label, popCol, _comboStep == 2 ? 6.0f : 5.2f);
                    WorldVfxPool2D.Instance?.EmitBurst(other.bounds.center, popCol, 9, 4.2f, 0.15f);
                }
                StartCoroutine(HitstopRoutine(_comboStep == 2 ? 0.045f : 0.03f));
            }
        }

        DamageResult? InterceptIncomingDamage(DamageInfo info)
        {
            if (_ctrl.IsDashing) return DamageResult.Ignored;

            if (info.IsParryable && _parryWindowTimer > 0f && _guardBreakTimer <= 0f)
            {
                _parryWindowTimer = 0f;
                _parryFlashTimer = 0.28f;
                GuardStamina = Mathf.Min(MaxGuardStamina, GuardStamina + 30f);
                _ctrl.ApplyBlockPushback(info.Origin.x);
                _anim.TriggerFlash(Palette.ComicYellow, 0.24f);
                SpawnShieldImpactSpark(Palette.ComicYellow, 1.65f);
                GameAudioManager.Instance.PlaySfx(SfxKind.Parry);
                FloatingText2D.Spawn(transform.position + Vector3.up * 2.1f, LocalizationTable.Get("hud_parry_short"), Palette.ComicYellow, 6.2f);
                WorldVfxPool2D.Instance?.EmitBurst(transform.position + new Vector3(_ctrl.Facing * 0.7f, 1.0f, 0f), Palette.ComicYellow, 16, 5.5f, 0.17f);
                var cam = FindAnyObjectByType<CameraFollow2D>();
                cam?.TriggerShake(0.24f, 0.15f);
                StartCoroutine(HitstopRoutine(0.06f));
                OnPerfectParry?.Invoke();
                return DamageResult.Parried;
            }

            if ((_isBlocking || _parryWindowTimer > 0f) && _guardBreakTimer <= 0f)
            {
                _blockVisualTimer = 0.28f;
                _ctrl.ApplyBlockPushback(info.Origin.x);
                float cost = _parryWindowTimer > 0f ? 8f : 24f;
                GuardStamina = Mathf.Max(0f, GuardStamina - cost);

                Color guardCyan = new Color(0.56f, 0.92f, 1f, 1f);
                GameAudioManager.Instance.PlaySfx(SfxKind.Block);
                _anim.TriggerFlash(guardCyan, 0.15f);
                SpawnShieldImpactSpark(guardCyan, 1.25f);
                WorldVfxPool2D.Instance?.EmitBurst(transform.position + new Vector3(_ctrl.Facing * 0.65f, 0.95f, 0f), guardCyan, 10, 3.8f, 0.14f);
                var cam = FindAnyObjectByType<CameraFollow2D>();
                cam?.TriggerShake(0.09f, 0.08f);

                if (GuardStamina <= 0.5f)
                {
                    _guardBreakTimer = 0.85f;
                    _isBlocking = false;
                    FloatingText2D.Spawn(transform.position + Vector3.up * 2.0f, LocalizationTable.Get("hud_guard_break"), Palette.AccentComic, 5.6f);
                }
                else
                {
                    FloatingText2D.Spawn(transform.position + Vector3.up * 2.0f, LocalizationTable.Get("hud_block_short"), guardCyan, 5.6f);
                }

                OnShieldBlocked?.Invoke();
                return DamageResult.Blocked;
            }

            return null;
        }

        void SpawnShieldImpactSpark(Color tint, float scale)
        {
            var cat = SpriteCatalog.Load();
            if (cat == null || cat.VfxParrySpark == null) return;
            var go = new GameObject("ShieldImpactSparkVfx");
            go.transform.position = transform.position + new Vector3(_ctrl.Facing * 0.75f, 0.95f, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandVfx, 4));
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = cat.VfxParrySpark;
            sr.color = tint;
            Sorting2DHelper.ApplyOrder(sr, Sorting2DHelper.BandVfx, 4);
            Destroy(go, 0.22f);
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
