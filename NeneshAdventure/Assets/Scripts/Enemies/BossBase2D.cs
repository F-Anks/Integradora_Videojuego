using System;
using System.Collections;
using UnityEngine;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Shared encounter contract for all Level Bosses (GreatWolfBoss2D, FrogKingBoss2D, future bosses)
    /// so BossArenaTrigger2D, GameplayUIManager, and LevelManager handle any level boss cleanly.
    /// </summary>
    public abstract class BossBase2D : EnemyBase2D
    {
        public event Action<int, int> OnBossHealthChanged;
        public event Action OnBossDefeated;

        public abstract int CurrentHp { get; }
        public abstract int MaxHp { get; }
        public abstract bool IsEncounterActive { get; }

        protected void RaiseBossHealthChanged(int cur, int max) => OnBossHealthChanged?.Invoke(cur, max);
        protected void RaiseBossDefeated() => OnBossDefeated?.Invoke();

        public abstract IEnumerator PlayIntroJumpToArena(Vector3 landingPos);
        public abstract void StartEncounter();

        /// <summary>
        /// Bosses that move themselves along the arena floor (gravity 0) must not be launched by Nenesh's
        /// sword knockback, otherwise they float up into the sky and keep attacking from mid-air.
        /// </summary>
        protected virtual bool IgnoreKnockback => false;

        protected override void HandleDamaged(NeneshAdventure.Combat.DamageInfo info)
        {
            if (!IgnoreKnockback) { base.HandleDamaged(info); return; }
            Anim.TriggerFlash(new Color(1f, 0.50f, 0.50f, 1f), 0.14f);
            Rb.linearVelocity = Vector2.zero;
        }
    }
}
