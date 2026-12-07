using UnityEngine;
using NeneshAdventure.Animation;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;

namespace NeneshAdventure.Player
{
    /// <summary>
    /// Responsive 2D platformer movement controller for Nenesh:
    /// Legacy Rigidbody2D + CapsuleCollider2D, Coyote Time, Jump Buffer, Double Jump (Space),
    /// and Dash (Shift) with invulnerability frames.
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
        bool _hasDoubleJump;
        float _coyoteTimer;
        float _jumpBufferTimer;
        float _dashTimer;
        float _dashCooldownTimer;
        float _hurtTimer;
        int _facing = 1;

        public bool IsGrounded => _isGrounded;
        public bool IsDashing => _dashTimer > 0f;
        public int Facing => _facing;
        public float DashCooldownProgress => DashCooldown > 0f ? 1f - Mathf.Clamp01(_dashCooldownTimer / DashCooldown) : 1f;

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
            int mask = 0;
            if (groundLayer >= 0) mask |= (1 << groundLayer);
            if (oneWayLayer >= 0) mask |= (1 << oneWayLayer);
            if (mask != 0) GroundMask = mask;

            RegisterAnimations();
            Sorting2DHelper.ApplyHierarchyOrder(transform, Sorting2DHelper.BandPlayer);
        }

        void OnEnable()
        {
            if (_health != null) _health.OnDamaged += HandleDamaged;
        }

        void OnDisable()
        {
            if (_health != null) _health.OnDamaged -= HandleDamaged;
        }

        void RegisterAnimations()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;
            _anim.RegisterClip("Idle", cat.NeneshIdle, 4f, true);
            _anim.RegisterClip("Run", cat.NeneshRun, 11f, true);
            _anim.RegisterClip("Jump", cat.NeneshJump, 8f, false);
            _anim.RegisterClip("DoubleJump", cat.NeneshDoubleJump, 10f, false);
            _anim.RegisterClip("Fall", cat.NeneshFall, 8f, false);
            _anim.RegisterClip("Attack", cat.NeneshAttack, 16f, false);
            _anim.RegisterClip("Block", cat.NeneshBlock, 8f, true);
            _anim.RegisterClip("Parry", cat.NeneshParry, 12f, false);
            _anim.RegisterClip("Dash", cat.NeneshDash, 10f, false);
            _anim.RegisterClip("Hurt", cat.NeneshHurt, 8f, false);
            _anim.Play("Idle", true);
        }

        void Update()
        {
            if (_health.IsDead) return;

            CheckGround();
            if (_dashCooldownTimer > 0f) _dashCooldownTimer -= Time.deltaTime;
            if (_hurtTimer > 0f) _hurtTimer -= Time.deltaTime;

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

            if (_input != null && _input.DashPressed && _dashCooldownTimer <= 0f && !IsDashing)
            {
                BeginDash();
            }

            if (_jumpBufferTimer > 0f && !IsDashing)
            {
                if (_coyoteTimer > 0f)
                {
                    PerformJump(JumpVelocity, false);
                }
                else if (_hasDoubleJump)
                {
                    _hasDoubleJump = false;
                    PerformJump(DoubleJumpVelocity, true);
                }
            }

            if (_input != null && _input.JumpReleased && _rb.linearVelocity.y > 0f)
            {
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y * 0.52f);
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

            float moveX = _input != null ? _input.MoveX : 0f;
            float blockMul = (_combat != null && _combat.IsBlocking) ? 0.35f : 1f;
            float targetVx = moveX * MoveSpeed * blockMul;
            float accel = _isGrounded ? GroundAccel : AirAccel;
            float vx = Mathf.MoveTowards(_rb.linearVelocity.x, targetVx, accel * Time.fixedDeltaTime);
            _rb.linearVelocity = new Vector2(vx, _rb.linearVelocity.y);
        }

        void CheckGround()
        {
            Vector2 center = (Vector2)transform.position + GroundCheckOffset;
            _isGrounded = Physics2D.OverlapBox(center, GroundCheckSize, 0f, GroundMask) != null;
        }

        void PerformJump(float verticalVel, bool isDoubleJump)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, verticalVel);
            _coyoteTimer = 0f;
            _jumpBufferTimer = 0f;
            GameAudioManager.Instance.PlaySfx(isDoubleJump ? SfxKind.DoubleJump : SfxKind.Jump);
            if (isDoubleJump)
            {
                _anim.Play("DoubleJump", true);
                SmokeDeathEffect.Spawn(transform.position + Vector3.up * 0.1f, 0.7f);
            }
        }

        void BeginDash()
        {
            _dashTimer = DashDuration;
            _dashCooldownTimer = DashCooldown;
            _health.ExternalInvulnerable = true;
            GameAudioManager.Instance.PlaySfx(SfxKind.Dash);
            SmokeDeathEffect.Spawn(transform.position + Vector3.up * 0.45f, 0.75f);
            _anim.Play("Dash", true);
        }

        void HandleDamaged(DamageInfo info)
        {
            _hurtTimer = 0.22f;
            _rb.linearVelocity = new Vector2(info.Knockback.x, Mathf.Max(info.Knockback.y, 4.5f));
            _anim.TriggerFlash(new Color(1f, 0.45f, 0.45f, 1f), 0.18f);
            GameAudioManager.Instance.PlaySfx(SfxKind.Hurt);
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

        void UpdateAnimation()
        {
            if (_hurtTimer > 0f) { _anim.Play("Hurt"); return; }
            if (IsDashing) { _anim.Play("Dash"); return; }
            if (_combat != null)
            {
                if (_combat.IsParryFlashActive) { _anim.Play("Parry"); return; }
                if (_combat.IsAttacking) { _anim.Play("Attack"); return; }
                if (_combat.IsBlocking) { _anim.Play("Block"); return; }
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

            if (Mathf.Abs(_rb.linearVelocity.x) > 0.35f)
                _anim.Play("Run");
            else
                _anim.Play("Idle");
        }
    }
}
