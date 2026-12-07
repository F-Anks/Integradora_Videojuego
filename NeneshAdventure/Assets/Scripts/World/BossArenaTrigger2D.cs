using UnityEngine;
using NeneshAdventure.Core;
using NeneshAdventure.Enemies;
using NeneshAdventure.UI;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Seals the Great Wolf Boss Arena upon entry, shows Boss HUD & Banner,
    /// and unlocks the exit gate toward Village 1 once the Great Wolf is defeated.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class BossArenaTrigger2D : MonoBehaviour
    {
        public GreatWolfBoss2D Boss;
        public GameObject LeftGate;
        public GameObject RightGate;
        public Vector2 ArenaCameraCenter = new Vector2(176f, 3.8f);
        public float ArenaOrthoSize = 7.4f;

        bool _triggered;

        void Awake()
        {
            var col = GetComponent<Collider2D>();
            col.isTrigger = true;
            if (LeftGate != null) LeftGate.SetActive(false);
            if (RightGate != null) RightGate.SetActive(true);
        }

        void Start()
        {
            if (Boss != null)
            {
                Boss.OnBossDefeated += HandleBossDefeated;
                Boss.OnBossHealthChanged += HandleBossHpChanged;
            }
        }

        void OnDestroy()
        {
            if (Boss != null)
            {
                Boss.OnBossDefeated -= HandleBossDefeated;
                Boss.OnBossHealthChanged -= HandleBossHpChanged;
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (_triggered || other == null || !other.CompareTag("Player")) return;
            if (Boss == null || Boss.CurrentHp <= 0) return;

            _triggered = true;
            if (LeftGate != null) LeftGate.SetActive(true);
            if (RightGate != null) RightGate.SetActive(true);

            var cam = FindAnyObjectByType<CameraFollow2D>();
            cam?.LockToArena(ArenaCameraCenter, ArenaOrthoSize);

            var ui = FindAnyObjectByType<GameplayUIManager>();
            ui?.ShowBossHud(true, Boss.CurrentHp, Boss.MaxHp);
            ui?.ShowZoneBanner(LocalizationTable.Get("banner_boss"));

            Boss.StartEncounter();
        }

        void HandleBossHpChanged(int cur, int max)
        {
            var ui = FindAnyObjectByType<GameplayUIManager>();
            ui?.UpdateBossHud(cur, max);
        }

        void HandleBossDefeated()
        {
            if (LeftGate != null) LeftGate.SetActive(false);
            if (RightGate != null) RightGate.SetActive(false);

            var cam = FindAnyObjectByType<CameraFollow2D>();
            cam?.UnlockArena();

            var ui = FindAnyObjectByType<GameplayUIManager>();
            ui?.ShowBossHud(false, 0, 1);

            GameSessionState.Instance.MarkLevel1Completed();
        }

        public void ResetForRespawn()
        {
            _triggered = false;
            if (LeftGate != null) LeftGate.SetActive(false);
            if (RightGate != null) RightGate.SetActive(true);

            var cam = FindAnyObjectByType<CameraFollow2D>();
            cam?.UnlockArena();

            var ui = FindAnyObjectByType<GameplayUIManager>();
            ui?.ShowBossHud(false, 0, 1);

            if (Boss != null) Boss.RespawnAtOrigin();
        }
    }
}
