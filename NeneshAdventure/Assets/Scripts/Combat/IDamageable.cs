using UnityEngine;

namespace NeneshAdventure.Combat
{
    public struct DamageInfo
    {
        public int Amount;
        public Vector2 Knockback;
        public Vector2 Origin;
        public bool IsParryable;
        public GameObject Attacker;
    }

    public enum DamageResult
    {
        Ignored,
        Damaged,
        Blocked,
        Parried
    }

    public interface IDamageable
    {
        DamageResult TakeDamage(DamageInfo info);
    }

    public interface IParryableAttacker
    {
        void OnParried(GameObject parrier);
    }
}
