using System.Collections;
using UnityEngine;
using NeneshAdventure.Core;
using NeneshAdventure.Enemies;
using NeneshAdventure.Player;
using NeneshAdventure.UI;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Seals the Great Wolf Boss Arena with a full cinematic entrance sequence:
    /// gate slam, camera pan to the cliff perch, Great Wolf leap-slam onto the arena floor,
    /// multi-wave roar + Splash Title Card + Boss HP bar fill, and animated gate lift on victory.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class BossArenaTrigger2D : MonoBehaviour
    {
        public BossBase2D Boss;
        public GameObject LeftGate;
        public GameObject RightGate;
        public Vector3 ArenaLandingPos = new Vector3(184f, 0f, 0f);
        public Vector2 ArenaCameraCenter = new Vector2(176f, 4.65f);
        public float ArenaOrthoSize = 7.0f;
        public float ArenaFloorY = 0f;
        public string BossMusicTag = "boss";
        public string PostBossMusicTag = "forest";
        public int LevelNumber = 1;

        bool _triggered;
        Coroutine _introCo;
        Vector3 _leftGateClosedPos;
        Vector3 _rightGateClosedPos;

        void Awake()
        {
            var col = GetComponent<Collider2D>();
            col.isTrigger = true;
            if (LeftGate != null)
            {
                _leftGateClosedPos = LeftGate.transform.position;
                LeftGate.SetActive(false);
            }
            if (RightGate != null)
            {
                _rightGateClosedPos = RightGate.transform.position;
                RightGate.SetActive(true);
            }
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
            _introCo = StartCoroutine(ArenaIntroSequence(other.GetComponent<NeneshController2D>(), other.GetComponent<NeneshInputReader>()));
        }

        IEnumerator ArenaIntroSequence(NeneshController2D player, NeneshInputReader input)
        {
            if (input != null) input.GameplayBlocked = true;
            player?.StopHorizontalForCutscene();

            var cam = FindAnyObjectByType<CameraFollow2D>();
            var ui = FindAnyObjectByType<GameplayUIManager>();

            // 1. Slam Left Gate down into place
            if (LeftGate != null)
            {
                LeftGate.SetActive(true);
                Vector3 topPos = _leftGateClosedPos + Vector3.up * 5.2f;
                LeftGate.transform.position = topPos;
                for (float t = 0f; t < 0.28f; t += Time.deltaTime)
                {
                    float u = Mathf.Clamp01(t / 0.28f);
                    LeftGate.transform.position = Vector3.Lerp(topPos, _leftGateClosedPos, u * u);
                    yield return null;
                }
                LeftGate.transform.position = _leftGateClosedPos;
                GameAudioManager.Instance.PlaySfx(SfxKind.GateSlam);
                WorldVfxPool2D.Instance?.SpawnDustPuff(_leftGateClosedPos, 3);
                cam?.TriggerShake(0.22f, 0.20f);
            }
            if (RightGate != null)
            {
                RightGate.transform.position = _rightGateClosedPos;
                RightGate.SetActive(true);
            }

            // 2. Pan camera toward Great Wolf's cliff perch
            float cliffX = Boss != null ? Boss.transform.position.x - 2.5f : 188f;
            cam?.FocusCinematicPoint(new Vector2(cliffX, 4.6f), 5.3f);
            yield return new WaitForSeconds(0.55f);

            // 3. Boss leaps from perch, slams onto arena, and plays Splash Title Card
            ui?.ShowBossIntroSplash(true);
            GameAudioManager.Instance.PlayMusic(BossMusicTag);
            yield return StartCoroutine(Boss.PlayIntroJumpToArena(ArenaLandingPos));

            // 4. Show & animate Boss HP bar filling
            ui?.ShowBossHud(true, Boss.CurrentHp, Boss.MaxHp);
            ui?.ShowBossIntroSplash(false);

            // 5. Clamped Arena Camera bounds (player NEVER disappears off-screen at left/right gates!)
            float lx = LeftGate != null ? LeftGate.transform.position.x : 162f;
            float rx = RightGate != null ? RightGate.transform.position.x : 196f;
            cam?.LockToArenaBounds(lx, rx, ArenaFloorY, Mathf.Min(ArenaOrthoSize, 6.3f));
            if (input != null) input.GameplayBlocked = false;
            Boss.StartEncounter();
            _introCo = null;
        }

        void HandleBossHpChanged(int cur, int max)
        {
            var ui = FindAnyObjectByType<GameplayUIManager>();
            ui?.UpdateBossHud(cur, max);
        }

        void HandleBossDefeated()
        {
            BossProjectile2D.ClearAllActive();
            StartCoroutine(VictoryGateSequence());
        }

        IEnumerator VictoryGateSequence()
        {
            if (LeftGate != null) LeftGate.SetActive(false);

            var cam = FindAnyObjectByType<CameraFollow2D>();
            var ui = FindAnyObjectByType<GameplayUIManager>();
            ui?.ShowBossHud(false, 0, 1);
            ui?.ShowBossIntroSplash(false);

            if (RightGate != null && RightGate.activeSelf)
            {
                Vector3 start = RightGate.transform.position;
                Vector3 end = start + Vector3.up * 5.2f;
                GameAudioManager.Instance.PlaySfx(SfxKind.GateSlam);
                for (float t = 0f; t < 0.65f; t += Time.deltaTime)
                {
                    RightGate.transform.position = Vector3.Lerp(start, end, Mathf.Clamp01(t / 0.65f));
                    yield return null;
                }
                RightGate.SetActive(false);
            }

            cam?.UnlockArena();
            GameAudioManager.Instance.PlayMusic(PostBossMusicTag);
            if (GameSessionState.HasInstance)
                GameSessionState.Instance.MarkLevelCompleted(LevelNumber);
        }

        public void ResetForRespawn()
        {
            if (_introCo != null)
            {
                StopCoroutine(_introCo);
                _introCo = null;
            }
            _triggered = false;
            BossProjectile2D.ClearAllActive();
            if (LeftGate != null)
            {
                LeftGate.transform.position = _leftGateClosedPos;
                LeftGate.SetActive(false);
            }
            if (RightGate != null)
            {
                RightGate.transform.position = _rightGateClosedPos;
                RightGate.SetActive(true);
            }

            var cam = FindAnyObjectByType<CameraFollow2D>();
            cam?.UnlockArena();

            var ui = FindAnyObjectByType<GameplayUIManager>();
            ui?.ShowBossHud(false, 0, 1);
            ui?.ShowBossIntroSplash(false);

            if (Boss != null) Boss.RespawnAtOrigin();
        }
    }
}
