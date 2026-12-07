using System;
using UnityEngine;

namespace NeneshAdventure.Combat
{
    /// <summary>
    /// Reusable HP, invulnerability frames (i-frames), and damage/block/parry interception component.
    /// </summary>
    public class HealthComponent : MonoBehaviour, IDamageable
    {
        public int MaxHealth = 100;
        public float PostHitInvulnSeconds = 0.45f;

        public int CurrentHealth { get; private set; }
        public bool IsDead => CurrentHealth <= 0;
        public bool ExternalInvulnerable { get; set; }
        public bool IsInvulnerable => _invulnTimer > 0f || ExternalInvulnerable;

        public Func<DamageInfo, DamageResult?> InterceptDamage;

        public event Action<int, int> OnHealthChanged;
        public event Action<DamageInfo> OnDamaged;
        public event Action OnDied;

        float _invulnTimer;

        void Awake()
        {
            CurrentHealth = Mathf.Max(1, MaxHealth);
        }

        void Update()
        {
            if (_invulnTimer > 0f)
                _invulnTimer -= Time.deltaTime;
        }

        public void InitializeHealth(int maxHp)
        {
            MaxHealth = Mathf.Max(1, maxHp);
            CurrentHealth = MaxHealth;
            _invulnTimer = 0f;
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        }

        public void Heal(int amount)
        {
            if (IsDead || amount <= 0) return;
            CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        }

        public void GrantInvulnerability(float duration)
        {
            _invulnTimer = Mathf.Max(_invulnTimer, duration);
        }

        public DamageResult TakeDamage(DamageInfo info)
        {
            if (IsDead || IsInvulnerable) return DamageResult.Ignored;

            if (InterceptDamage != null)
            {
                var intercepted = InterceptDamage.Invoke(info);
                if (intercepted.HasValue)
                {
                    if (intercepted.Value == DamageResult.Parried)
                    {
                        GrantInvulnerability(0.35f);
                        return DamageResult.Parried;
                    }
                    if (intercepted.Value == DamageResult.Blocked)
                    {
                        int chip = Mathf.Max(1, Mathf.RoundToInt(info.Amount * 0.25f));
                        ApplyDamage(chip, info);
                        return DamageResult.Blocked;
                    }
                    if (intercepted.Value == DamageResult.Ignored)
                    {
                        return DamageResult.Ignored;
                    }
                }
            }

            ApplyDamage(info.Amount, info);
            return DamageResult.Damaged;
        }

        void ApplyDamage(int amount, DamageInfo info)
        {
            CurrentHealth = Mathf.Max(0, CurrentHealth - Mathf.Max(0, amount));
            if (PostHitInvulnSeconds > 0f)
                _invulnTimer = PostHitInvulnSeconds;

            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
            OnDamaged?.Invoke(info);

            if (CurrentHealth <= 0)
                OnDied?.Invoke();
        }
    }
}
