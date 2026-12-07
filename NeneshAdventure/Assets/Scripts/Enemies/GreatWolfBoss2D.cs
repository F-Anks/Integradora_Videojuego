using System;
using System.Collections;
using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.World;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Level 1 Final Boss — Great Wolf (Gran Lobo).
    /// Cuphead-inspired 3-pattern encounter with Phase 2 (< 50% HP):
    /// 1) Embestida Feroz (LungeCharge) — dodge with Space/Shift or Parry (C)
    /// 2) Salto Depredador (LeapSlam) — leap + twin ground shockwaves
    /// 3) Aullido de Manada (HowlBarrage) — 3 wind claws (middle one is golden parryable & reflectable!)
    /// </summary>
    public class GreatWolfBoss2D : EnemyBase2D
    {
        public float ArenaMinX = 160f;
        public float ArenaMaxX = 192f;

        public event Action<int, int> OnBossHealthChanged;
        public event Action OnBossDefeated;

        Hitbox2D _bodyHitbox;
        bool _active;
        bool _inPhase2;
        int _patternIndex;
        Coroutine _aiLoop;

        public int CurrentHp => Health != null ? Health.CurrentHealth : 0;
        public int MaxHp => Health != null ? Health.MaxHealth : 360;
        public bool IsEncounterActive => _active;

        protected override void Awake()
        {
            base.Awake();
            Health.InitializeHealth(360);
            Health.PostHitInvulnSeconds = 0.08f;
            GoldDrop = 120;
            BonusDropType = ResourceType.Leather;
            BonusDropAmount = 5;

            var hbGo = new GameObject("BossBodyHitbox");
            hbGo.transform.SetParent(transform, false);
            int layer = LayerMask.NameToLayer("EnemyHitbox");
            if (layer >= 0) hbGo.layer = layer;
            var box = hbGo.AddComponent<BoxCollider2D>();
            box.size = new Vector2(2.8f, 1.95f);
            box.offset = new Vector2(0f, 1.05f);
            box.isTrigger = true;
            _bodyHitbox = hbGo.AddComponent<Hitbox2D>();

            Health.OnHealthChanged += (cur, max) => OnBossHealthChanged?.Invoke(cur, max);
            Sorting2DHelper.ApplyHierarchyOrder(transform, Sorting2DHelper.BandBoss);
        }

        protected override void RegisterAnimations()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;
            Anim.RegisterClip("Idle", cat.GreatWolfIdle, 5f, true);
            Anim.RegisterClip("Telegraph", cat.GreatWolfTelegraph, 6f, false);
            Anim.RegisterClip("Charge", cat.GreatWolfCharge, 12f, true);
            Anim.RegisterClip("Leap", cat.GreatWolfLeap, 8f, false);
            Anim.RegisterClip("Slam", cat.GreatWolfSlam, 8f, false);
            Anim.RegisterClip("Howl", cat.GreatWolfHowl, 6f, true);
            Anim.Play("Idle", true);
        }

        public void StartEncounter()
        {
            if (_active || Health.IsDead) return;
            _active = true;
            _inPhase2 = false;
            _patternIndex = 0;
            OnBossHealthChanged?.Invoke(Health.CurrentHealth, Health.MaxHealth);
            GameAudioManager.Instance.PlayMusic("boss");
            if (_aiLoop != null) StopCoroutine(_aiLoop);
            _aiLoop = StartCoroutine(BossLoop());
        }

        public override void RespawnAtOrigin()
        {
            if (_aiLoop != null) StopCoroutine(_aiLoop);
            _aiLoop = null;
            _active = false;
            _inPhase2 = false;
            _bodyHitbox.Deactivate();
            base.RespawnAtOrigin();
            Anim.Play("Idle", true);
            OnBossHealthChanged?.Invoke(Health.CurrentHealth, Health.MaxHealth);
        }

        public override void OnParried(GameObject parrier)
        {
            base.OnParried(parrier);
            StaggerTimer = 0.9f;
            _bodyHitbox.Deactivate();
            Rb.linearVelocity = new Vector2(-Facing * 4f, 1.5f);
        }

        protected override void HandleDied()
        {
            if (_aiLoop != null) StopCoroutine(_aiLoop);
            _active = false;
            _bodyHitbox.Deactivate();

            SmokeDeathEffect.Spawn(transform.position + Vector3.up * 1.1f, 3.1f);
            SmokeDeathEffect.Spawn(transform.position + new Vector3(-1.2f, 0.8f, 0f), 2.3f);
            SmokeDeathEffect.Spawn(transform.position + new Vector3(1.2f, 0.8f, 0f), 2.3f);

            var cam = FindAnyObjectByType<CameraFollow2D>();
            cam?.TriggerShake(0.35f, 0.35f);

            GameAudioManager.Instance.PlayMusic("forest");
            OnBossDefeated?.Invoke();
            base.HandleDied();
        }

        IEnumerator BossLoop()
        {
            FacePlayer();
            Anim.Play("Howl", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.WolfHowl);
            yield return new WaitForSeconds(0.85f);

            while (!Health.IsDead && _active)
            {
                if (!_inPhase2 && Health.CurrentHealth <= Health.MaxHealth / 2)
                {
                    _inPhase2 = true;
                    Anim.Play("Howl", true);
                    Anim.TriggerFlash(new Color(1f, 0.50f, 0.30f, 1f), 0.55f);
                    GameAudioManager.Instance.PlaySfx(SfxKind.WolfHowl);
                    var cam = FindAnyObjectByType<CameraFollow2D>();
                    cam?.TriggerShake(0.28f, 0.35f);
                    yield return new WaitForSeconds(0.75f);
                }

                if (StaggerTimer > 0f)
                {
                    Anim.Play("Idle");
                    yield return new WaitForSeconds(StaggerTimer);
                    StaggerTimer = 0f;
                }

                int p = _patternIndex % 3;
                _patternIndex++;
                if (p == 0) yield return StartCoroutine(PatternLungeCharge());
                else if (p == 1) yield return StartCoroutine(PatternLeapSlam());
                else yield return StartCoroutine(PatternHowlBarrage());

                Anim.Play("Idle");
                Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                yield return new WaitForSeconds(_inPhase2 ? 0.52f : 0.85f);
            }
        }

        IEnumerator PatternLungeCharge()
        {
            int dashes = _inPhase2 ? 2 : 1;
            int pLayer = LayerMask.NameToLayer("Player");
            LayerMask pMask = pLayer >= 0 ? (1 << pLayer) : ~0;

            for (int d = 0; d < dashes; d++)
            {
                FacePlayer();
                Anim.Play("Telegraph", true);
                if (ExclaimSr != null) ExclaimSr.enabled = true;
                Rb.linearVelocity = Vector2.zero;
                yield return new WaitForSeconds(_inPhase2 ? 0.42f : 0.55f);
                if (ExclaimSr != null) ExclaimSr.enabled = false;

                Anim.Play("Charge", true);
                GameAudioManager.Instance.PlaySfx(SfxKind.Dash);
                _bodyHitbox.Activate(gameObject, 20, new Vector2(8.5f, 4.5f), true, pMask);

                float speed = _inPhase2 ? 15.5f : 13.0f;
                float t = 0f;
                while (t < 0.72f && StaggerTimer <= 0f && !Health.IsDead)
                {
                    t += Time.deltaTime;
                    Rb.linearVelocity = new Vector2(Facing * speed, Rb.linearVelocity.y);
                    float cx = Mathf.Clamp(transform.position.x, ArenaMinX, ArenaMaxX);
                    if (!Mathf.Approximately(cx, transform.position.x))
                    {
                        transform.position = new Vector3(cx, transform.position.y, transform.position.z);
                        break;
                    }
                    yield return null;
                }

                _bodyHitbox.Deactivate();
                Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                if (d < dashes - 1) yield return new WaitForSeconds(0.26f);
            }
        }

        IEnumerator PatternLeapSlam()
        {
            FacePlayer();
            Anim.Play("Telegraph", true);
            if (ExclaimSr != null) ExclaimSr.enabled = true;
            yield return new WaitForSeconds(0.45f);
            if (ExclaimSr != null) ExclaimSr.enabled = false;

            float targetX = PlayerTransform != null
                ? Mathf.Clamp(PlayerTransform.position.x, ArenaMinX + 1.5f, ArenaMaxX - 1.5f)
                : (ArenaMinX + ArenaMaxX) * 0.5f;

            Anim.Play("Leap", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.Jump);

            Vector3 start = transform.position;
            float dur = 0.65f;
            float elapsed = 0f;
            Rb.gravityScale = 0f;

            while (elapsed < dur && !Health.IsDead)
            {
                elapsed += Time.deltaTime;
                float u = Mathf.Clamp01(elapsed / dur);
                float x = Mathf.Lerp(start.x, targetX, u);
                float y = start.y + Mathf.Sin(u * Mathf.PI) * 5.2f;
                transform.position = new Vector3(x, y, transform.position.z);
                yield return null;
            }

            Rb.gravityScale = 3f;
            transform.position = new Vector3(targetX, start.y, transform.position.z);
            Anim.Play("Slam", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.BossSlam);

            var cam = FindAnyObjectByType<CameraFollow2D>();
            cam?.TriggerShake(0.32f, 0.24f);

            var cat = SpriteCatalog.Load();
            if (cat != null && cat.VfxShockwave != null)
            {
                float waveSpeed = _inPhase2 ? 11.5f : 9.2f;
                BossProjectile2D.Spawn(transform.position + new Vector3(-0.9f, 0.55f, 0f), new Vector2(-waveSpeed, 0f), cat.VfxShockwave, false, 16, gameObject, 1.8f);
                BossProjectile2D.Spawn(transform.position + new Vector3(0.9f, 0.55f, 0f), new Vector2(waveSpeed, 0f), cat.VfxShockwave, false, 16, gameObject, 1.8f);
            }

            yield return new WaitForSeconds(0.42f);
        }

        IEnumerator PatternHowlBarrage()
        {
            FacePlayer();
            Anim.Play("Howl", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.WolfHowl);
            yield return new WaitForSeconds(0.50f);

            var cat = SpriteCatalog.Load();
            int count = _inPhase2 ? 4 : 3;
            for (int i = 0; i < count && !Health.IsDead; i++)
            {
                FacePlayer();
                bool parryable = (i == 1);
                Sprite sp = parryable ? cat?.VfxWindClawParry : cat?.VfxWindClaw;
                float speed = _inPhase2 ? 12.0f : 9.8f;
                float yOff = (i % 2 == 0) ? 0.9f : 1.75f;
                BossProjectile2D.Spawn(transform.position + new Vector3(Facing * 1.4f, yOff, 0f), new Vector2(Facing * speed, 0f), sp, parryable, 15, gameObject, 1.7f);
                GameAudioManager.Instance.PlaySfx(SfxKind.AttackSwing);
                yield return new WaitForSeconds(_inPhase2 ? 0.36f : 0.48f);
            }
        }
    }
}
