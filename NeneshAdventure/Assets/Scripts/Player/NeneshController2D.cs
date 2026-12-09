using UnityEngine;
using NeneshAdventure.Animation;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.UI;
using NeneshAdventure.World;

namespace NeneshAdventure.Player
{
    /// <summary>
    /// Responsive 2D platformer movement controller for Nenesh:
    /// Legacy Rigidbody2D + CapsuleCollider2D, Coyote Time, Jump Buffer, Double Jump (Space),
    /// Dash (Shift) with ghost afterimages, landing squash/dust, footsteps, and Quick Heal [Q].
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CapsuleCollider2D))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(SpriteFrameAnimator2D))]
    public class NeneshController2D : MonoBehaviour
    {
        [Header("Movement")]
        public float MoveSpeed = 7.6f;
        public float GroundAccel = 60f;
        public float AirAccel = 40f;

        [Header("Jump (Space)")]
        public float JumpVelocity = 12.8f;
        public float DoubleJumpVelocity = 11.4f;
        public float CoyoteTime = 0.11f;
        public float JumpBufferTime = 0.12f;
        public float BaseGravityScale = 3.0f;
        public float FallGravityMultiplier = 1.65f;

        [Header("Dash (Shift)")]
        public float DashSpeed = 16.5f;
        public float DashDuration = 0.17f;
        public float DashCooldown = 0.65f;

        [Header("Ground Check")]
        public LayerMask GroundMask = ~0;
        public Vector2 GroundCheckOffset = new Vector2(0f, -0.04f);
        public Vector2 GroundCheckSize = new Vector2(0.85f, 0.22f);

        Rigidbody2D _rb;
        HealthComponent _health;
        SpriteFrameAnimator2D _anim;
        NeneshInputReader _input;
        NeneshCombat2D _combat;

        bool _isGrounded;
        bool _onOneWayPlatform;
        bool _wasGrounded = true;
        bool _hasDoubleJump;
        float _coyoteTimer;
        float _jumpBufferTimer;
        float _dashTimer;
        float _dashCooldownTimer;
        float _dashAfterimageTimer;
        float _footstepTimer;
        float _hurtTimer;
        float _blockRecoilTimer;
        float _landTimer;
        float _healTimer;
        int _facing = 1;

        public float ExternalSpeedMultiplier = 1f;
        /// <summary>Horizontal wind drift applied by environmental hazards (SandstormGust2D). Reset to 0 when the gust ends.</summary>
        public float ExternalWindVx { get; set; }

        /// <summary>Ground grip multiplier (1 = normal). IceFloorZone2D lowers it so Nenesh slides on frozen lakes.</summary>
        public float ExternalTraction { get; set; } = 1f;
        public bool IsGrounded => _isGrounded;
        public bool IsOnOneWayPlatform => _onOneWayPlatform;
        public bool IsDashing => _dashTimer > 0f;
        public int Facing => _facing;
        public float DashCooldownProgress => DashCooldown > 0f ? 1f - Mathf.Clamp01(_dashCooldownTimer / DashCooldown) : 1f;

        int _groundOnlyMask;
        int _oneWayOnlyMask;

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _health = GetComponent<HealthComponent>();
            _anim = GetComponent<SpriteFrameAnimator2D>();
            _input = GetComponent<NeneshInputReader>();
            _combat = GetComponent<NeneshCombat2D>();

            _rb.gravityScale = BaseGravityScale;
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            int groundLayer = LayerMask.NameToLayer("Ground");
            int oneWayLayer = LayerMask.NameToLayer("OneWayPlatform");
            _groundOnlyMask = groundLayer >= 0 ? (1 << groundLayer) : ~0;
            _oneWayOnlyMask = oneWayLayer >= 0 ? (1 << oneWayLayer) : 0;
            int mask = 0;
            if (groundLayer >= 0) mask |= (1 << groundLayer);
            if (oneWayLayer >= 0) mask |= (1 << oneWayLayer);
            if (mask != 0) GroundMask = mask;

            RegisterAnimations();
            Sorting2DHelper.ApplyHierarchyOrder(transform, Sorting2DHelper.BandPlayer);
        }

        void OnEnable()
        {
            if (_health != null)
            {
                _health.OnDamaged += HandleDamaged;
                _health.OnHealthChanged += SyncSessionHealth;
            }
        }

        void OnDisable()
        {
            if (_health != null)
            {
                _health.OnDamaged -= HandleDamaged;
                _health.OnHealthChanged -= SyncSessionHealth;
            }
        }

        void SyncSessionHealth(int cur, int max)
        {
            if (GameSessionState.HasInstance)
            {
                GameSessionState.Instance.MaxHealth = max;
                GameSessionState.Instance.CurrentHealth = cur;
            }
        }

        void RegisterAnimations()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;
            _anim.RegisterClip("Idle", cat.NeneshIdle, 6f, true);
            _anim.RegisterClip("Run", cat.NeneshRun, 14f, true);
            _anim.RegisterClip("Jump", cat.NeneshJump, 10f, false);
            _anim.RegisterClip("DoubleJump", cat.NeneshDoubleJump, 14f, false);
            _anim.RegisterClip("Fall", cat.NeneshFall, 10f, true);
            _anim.RegisterClip("Land", cat.NeneshLand, 14f, false);
            _anim.RegisterClip("Attack", cat.NeneshAttack, 16f, false);
            _anim.RegisterClip("Attack2", cat.NeneshAttack2, 16f, false);
            _anim.RegisterClip("Block", cat.NeneshBlock, 8f, true);
            // Shield-jump: Block held while airborne (Jump + Shield at the same time)
            bool hasShieldJump = cat.NeneshShieldJump != null && cat.NeneshShieldJump.Length > 0 && cat.NeneshShieldJump[0] != null;
            _anim.RegisterClip("ShieldJump", hasShieldJump ? cat.NeneshShieldJump : cat.NeneshBlock, 10f, false);
            _anim.RegisterClip("ShieldFall", hasShieldJump ? cat.NeneshShieldFall : cat.NeneshBlock, 8f, true);
            _anim.RegisterClip("ShieldLand", hasShieldJump ? cat.NeneshShieldLand : cat.NeneshBlock, 12f, false);
            _anim.RegisterClip("Parry", cat.NeneshParry, 12f, false);
            _anim.RegisterClip("Dash", cat.NeneshDash, 12f, false);
            _anim.RegisterClip("Hurt", cat.NeneshHurt, 10f, false);
            _anim.RegisterClip("Heal", cat.NeneshHeal, 10f, false);
            _anim.Play("Idle", true);
        }

        void Update()
        {
            if (_health.IsDead) return;

            _wasGrounded = _isGrounded;
            CheckGround();

            if (!_wasGrounded && _isGrounded && _rb.linearVelocity.y <= 0.1f)
            {
                _landTimer = 0.14f;
                GameAudioManager.Instance.PlaySfx(SfxKind.LandSoft, 0.08f);
                WorldVfxPool2D.Instance?.SpawnDustPuff(transform.position, 2);
            }

            if (_dashCooldownTimer > 0f) _dashCooldownTimer -= Time.deltaTime;
            if (_hurtTimer > 0f) _hurtTimer -= Time.deltaTime;
            if (_blockRecoilTimer > 0f) _blockRecoilTimer -= Time.deltaTime;
            if (_landTimer > 0f) _landTimer -= Time.deltaTime;
            if (_healTimer > 0f) _healTimer -= Time.deltaTime;

            if (_isGrounded)
            {
                _coyoteTimer = CoyoteTime;
                _hasDoubleJump = true;
            }
            else
            {
                _coyoteTimer -= Time.deltaTime;
            }

            if (_input != null && _input.JumpPressed)
                _jumpBufferTimer = JumpBufferTime;
            else
                _jumpBufferTimer -= Time.deltaTime;

            if (!IsDashing && _input != null && Mathf.Abs(_input.MoveX) > 0.05f && (_combat == null || !_combat.IsAttacking))
            {
                _facing = _input.MoveX > 0f ? 1 : -1;
                _anim.SetFacingRight(_facing > 0);
            }

            if (_input != null && _input.QuickHealPressed && _healTimer <= 0f)
                TryQuickHeal();

            if (_input != null && _input.DashPressed && _dashCooldownTimer <= 0f && !IsDashing)
                BeginDash();

            if (_jumpBufferTimer > 0f && !IsDashing)
            {
                if (_coyoteTimer > 0f)
                    PerformJump(JumpVelocity, false);
                else if (_hasDoubleJump)
                {
                    _hasDoubleJump = false;
                    PerformJump(DoubleJumpVelocity, true);
                }
            }

            if (_input != null && _input.JumpReleased && _rb.linearVelocity.y > 0f)
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y * 0.52f);

            // Running footsteps & dust puffs
            if (_isGrounded && !IsDashing && Mathf.Abs(_rb.linearVelocity.x) > 2.2f)
            {
                _footstepTimer -= Time.deltaTime;
                if (_footstepTimer <= 0f)
                {
                    _footstepTimer = 0.26f;
                    GameAudioManager.Instance.PlaySfx(SfxKind.FootstepGrass, 0.12f);
                    WorldVfxPool2D.Instance?.SpawnDustPuff(transform.position + new Vector3(-_facing * 0.2f, 0f, 0f), 1);
                }
            }
            else
            {
                _footstepTimer = 0.06f;
            }

            // Dash ghost afterimages
            if (IsDashing)
            {
                _dashAfterimageTimer -= Time.deltaTime;
                if (_dashAfterimageTimer <= 0f && _anim.Renderer != null)
                {
                    _dashAfterimageTimer = 0.042f;
                    WorldVfxPool2D.Instance?.SpawnDashAfterimage(_anim.Renderer.sprite, transform.position, !_anim.FacingRight, transform.localScale);
                }
            }

            UpdateAnimation();
        }

        void FixedUpdate()
        {
            if (_health.IsDead)
            {
                _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
                return;
            }

            if (IsDashing)
            {
                _dashTimer -= Time.fixedDeltaTime;
                _rb.gravityScale = 0f;
                _rb.linearVelocity = new Vector2(_facing * DashSpeed, 0f);
                if (_dashTimer <= 0f)
                {
                    _rb.gravityScale = BaseGravityScale;
                    _health.ExternalInvulnerable = false;
                }
                return;
            }

            _rb.gravityScale = _rb.linearVelocity.y < -0.2f ? BaseGravityScale * FallGravityMultiplier : BaseGravityScale;
            if (_hurtTimer > 0.08f) return;
            if (_blockRecoilTimer > 0f)
            {
                _rb.linearVelocity = new Vector2(Mathf.MoveTowards(_rb.linearVelocity.x, 0f, 18f * Time.fixedDeltaTime), _rb.linearVelocity.y);
                return;
            }

            float moveX = _input != null ? _input.MoveX : 0f;
            float blockMul = (_combat != null && _combat.IsBlockingVisual) ? 0.35f : 1f;
            float targetVx = moveX * MoveSpeed * blockMul * Mathf.Clamp(ExternalSpeedMultiplier, 0.35f, 1.5f);
            // Desert sandstorm gusts push Nenesh; bracing (block) resists most of the wind
            targetVx += ExternalWindVx * (blockMul < 1f ? 0.25f : 1f);
            float accel = _isGrounded ? GroundAccel * Mathf.Clamp(ExternalTraction, 0.03f, 1f) : AirAccel;
            float vx = Mathf.MoveTowards(_rb.linearVelocity.x, targetVx, accel * Time.fixedDeltaTime);
            _rb.linearVelocity = new Vector2(vx, _rb.linearVelocity.y);
        }

        void CheckGround()
        {
            Vector2 center = (Vector2)transform.position + GroundCheckOffset;
            _isGrounded = Physics2D.OverlapBox(center, GroundCheckSize, 0f, GroundMask) != null;
            _onOneWayPlatform = _isGrounded && _oneWayOnlyMask != 0 && Physics2D.OverlapBox(center, GroundCheckSize, 0f, _oneWayOnlyMask) != null;
        }

        void PerformJump(float verticalVel, bool isDoubleJump)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, verticalVel);
            _coyoteTimer = 0f;
            _jumpBufferTimer = 0f;
            _landTimer = 0f;
            GameAudioManager.Instance.PlaySfx(isDoubleJump ? SfxKind.DoubleJump : SfxKind.Jump);
            if (isDoubleJump)
            {
                _anim.Play("DoubleJump", true);
                WorldVfxPool2D.Instance?.SpawnDustPuff(transform.position + Vector3.up * 0.1f, 2);
                WorldVfxPool2D.Instance?.EmitBurst(transform.position + Vector3.up * 0.15f, Palette.UiCream, 10, 3.2f, 0.15f);
            }
            else
            {
                WorldVfxPool2D.Instance?.SpawnDustPuff(transform.position, 1);
            }
        }

        void BeginDash()
        {
            _dashTimer = DashDuration;
            _dashCooldownTimer = DashCooldown;
            _dashAfterimageTimer = 0f;
            _health.ExternalInvulnerable = true;
            GameAudioManager.Instance.PlaySfx(SfxKind.Dash);
            WorldVfxPool2D.Instance?.SpawnDustPuff(transform.position + Vector3.up * 0.35f, 2);
            _anim.Play("Dash", true);
        }

        public bool TryQuickHeal(ResourceType? preferredType = null)
        {
            if (_health.IsDead || _health.CurrentHealth >= _health.MaxHealth) return false;
            var s = GameSessionState.Instance;
            s.CurrentHealth = _health.CurrentHealth;
            s.MaxHealth = _health.MaxHealth;

            int healed = 0;
            bool ok = false;
            if (preferredType.HasValue)
            {
                ok = s.TryConsumeItem(preferredType.Value, out healed);
            }
            else
            {
                ok = s.TryConsumeItem(ResourceType.CookedMeat, out healed)
                    || s.TryConsumeItem(ResourceType.Potion, out healed)
                    || s.TryConsumeItem(ResourceType.RawMeat, out healed);
            }

            if (!ok) return false;

            _health.Heal(healed);
            _healTimer = 0.35f;
            _anim.Play("Heal", true);
            _anim.TriggerFlash(new Color(0.55f, 1f, 0.65f, 1f), 0.22f);
            GameAudioManager.Instance.PlaySfx(SfxKind.HealChime);
            WorldVfxPool2D.Instance?.EmitBurst(transform.position + Vector3.up * 0.85f, new Color(0.45f, 0.96f, 0.52f, 1f), 14, 3.6f, 0.16f);
            FloatingText2D.Spawn(transform.position + Vector3.up * 1.9f, $"+{healed} PV", new Color(0.45f, 0.96f, 0.52f, 1f), 5.8f);
            return true;
        }

        public void ApplyBlockPushback(float attackerX)
        {
            if (_rb == null) _rb = GetComponent<Rigidbody2D>();
            if (!Mathf.Approximately(attackerX, transform.position.x))
            {
                _facing = attackerX >= transform.position.x ? 1 : -1;
                _anim?.SetFacingRight(_facing > 0);
            }
            _blockRecoilTimer = 0.12f;
            if (_rb != null)
                _rb.linearVelocity = new Vector2(-_facing * 3.6f, Mathf.Min(_rb.linearVelocity.y, 0f));
        }

        void HandleDamaged(DamageInfo info)
        {
            _hurtTimer = 0.22f;
            _rb.linearVelocity = new Vector2(info.Knockback.x, Mathf.Max(info.Knockback.y, 4.5f));
            _anim.TriggerFlash(new Color(1f, 0.45f, 0.45f, 1f), 0.18f);
            GameAudioManager.Instance.PlaySfx(SfxKind.Hurt);
            FloatingText2D.Spawn(transform.position + Vector3.up * 1.85f, $"-{info.Amount}", Palette.AccentComic, 5.5f);
            WorldVfxPool2D.Instance?.EmitBurst(transform.position + Vector3.up * 0.85f, Palette.AccentComic, 8, 3.8f, 0.15f);
        }

        public void TeleportTo(Vector3 worldPos)
        {
            if (_rb == null) _rb = GetComponent<Rigidbody2D>();
            if (_health == null) _health = GetComponent<HealthComponent>();
            transform.position = new Vector3(worldPos.x, worldPos.y, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandPlayer));
            if (_rb != null)
            {
                _rb.linearVelocity = Vector2.zero;
                _rb.gravityScale = BaseGravityScale;
            }
            _dashTimer = 0f;
            _hurtTimer = 0f;
            if (_health != null) _health.ExternalInvulnerable = false;
        }

        public void StopHorizontalForCutscene()
        {
            if (_rb != null) _rb.linearVelocity = new Vector2(0f, _rb.linearVelocity.y);
            _dashTimer = 0f;
            _anim.SetFacingRight(true);
            _facing = 1;
            _anim.Play("Idle");
        }

        void UpdateAnimation()
        {
            if (_hurtTimer > 0f) { _anim.Play("Hurt"); return; }
            if (IsDashing) { _anim.Play("Dash"); return; }
            if (_healTimer > 0f) { _anim.Play("Heal"); return; }
            if (_combat != null)
            {
                if (_combat.IsParryFlashActive) { _anim.Play("Parry"); return; }
                if (_combat.IsAttacking)
                {
                    _anim.Play(_combat.ComboStep == 2 ? "Attack2" : "Attack");
                    return;
                }
                if (_combat.IsBlockingVisual)
                {
                    if (!_isGrounded)
                        _anim.Play(_rb.linearVelocity.y > 0.4f ? "ShieldJump" : "ShieldFall");
                    else if (_landTimer > 0f && (_anim.CurrentClip == "ShieldFall" || _anim.CurrentClip == "ShieldJump" || _anim.CurrentClip == "ShieldLand"))
                        _anim.Play("ShieldLand");
                    else
                        _anim.Play("Block");
                    return;
                }
            }

            if (!_isGrounded)
            {
                if (_rb.linearVelocity.y > 0.4f)
                {
                    if (_anim.CurrentClip != "DoubleJump")
                        _anim.Play("Jump");
                }
                else
                {
                    _anim.Play("Fall");
                }
                return;
            }

            if (_landTimer > 0f && Mathf.Abs(_rb.linearVelocity.x) < 1.2f)
            {
                _anim.Play("Land");
                return;
            }

            if (Mathf.Abs(_rb.linearVelocity.x) > 0.35f)
                _anim.Play("Run");
            else
                _anim.Play("Idle");
        }
    }
}
