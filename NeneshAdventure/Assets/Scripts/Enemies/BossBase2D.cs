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
    }
}
