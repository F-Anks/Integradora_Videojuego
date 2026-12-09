using System.Collections;
using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.UI;
using NeneshAdventure.World;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Level 2 Final Boss — Rey Rana (Señor del Pantano).
    /// Includes cinematic mossy temple cliff-drop entrance with triple croak shockwave,
    /// Phase 2 (< 50% HP), and 3 Cuphead-style readable patterns:
    /// 1) RoyalTongueLash (wide parryable pink tongue strike)
    /// 2) RoyalBellySlam (parabolic jump + twin MudWave shockwaves)
    /// 3) VenomBubbleBarrage (acid orb spread with reflectable golden parry orb).
    /// </summary>
    public class FrogKingBoss2D : BossBase2D
    {
        public float ArenaMinX = 169f;
        public float ArenaMaxX = 197.5f;

        Hitbox2D _bodyHitbox;
        Hitbox2D _tongueHitbox;
        SpriteRenderer _tongueSr;
        bool _active;
        bool _inPhase2;
        int _patternIndex;
        Coroutine _aiLoop;

        public override int CurrentHp => Health != null ? Health.CurrentHealth : 0;
        public override int MaxHp => Health != null ? Health.MaxHealth : 440;
        public override bool IsEncounterActive => _active;

        protected override void Awake()
        {
            base.Awake();
            Health.InitializeHealth(440);
            Health.PostHitInvulnSeconds = 0.08f;
            Health.ExternalInvulnerable = true;
            GoldDrop = 220;
            BonusDropType = ResourceType.Potion;
            BonusDropAmount = 2;

            var hbGo = new GameObject("FrogBossBodyHitbox");
            hbGo.transform.SetParent(transform, false);
            int layer = LayerMask.NameToLayer("EnemyHitbox");
            if (layer >= 0) hbGo.layer = layer;
            var box = hbGo.AddComponent<BoxCollider2D>();
            box.size = new Vector2(3.1f, 2.3f);
            box.offset = new Vector2(0f, 1.25f);
            box.isTrigger = true;
            _bodyHitbox = hbGo.AddComponent<Hitbox2D>();

            var tGo = new GameObject("FrogKingTongueHitbox");
            tGo.transform.SetParent(transform, false);
            if (layer >= 0) tGo.layer = layer;
            tGo.transform.localPosition = new Vector3(-3.35f, 1.92f, 0f);
            var tBox = tGo.AddComponent<BoxCollider2D>();
            tBox.size = new Vector2(5.8f, 1.1f);
            tBox.isTrigger = true;
            _tongueHitbox = tGo.AddComponent<Hitbox2D>();

            var tVfx = new GameObject("RoyalTongueBeam", typeof(SpriteRenderer));
            tVfx.transform.SetParent(tGo.transform, false);
            tVfx.transform.localScale = new Vector3(2.85f, 1.55f, 1f);
            _tongueSr = tVfx.GetComponent<SpriteRenderer>();
            var cat = SpriteCatalog.Load();
            if (cat != null && cat.VfxFrogTongue != null)
                _tongueSr.sprite = cat.VfxFrogTongue;
            _tongueSr.enabled = false;
            Sorting2DHelper.ApplyOrder(_tongueSr, Sorting2DHelper.BandVfx, 3);

            Health.OnHealthChanged += RaiseBossHealthChanged;
            Rb.gravityScale = 0f;
            Rb.linearVelocity = Vector2.zero;
            Facing = -1;
            Anim.SetFacingRight(false);
            Sorting2DHelper.ApplyHierarchyOrder(transform, Sorting2DHelper.BandBoss);
        }

        protected override void RegisterAnimations()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;
            Anim.RegisterClip("Idle", cat.FrogKingIdle, 6f, true);
            Anim.RegisterClip("Telegraph", cat.FrogKingTelegraph, 8f, false);
            Anim.RegisterClip("Tongue", cat.FrogKingTongue, 10f, false);
            Anim.RegisterClip("Leap", cat.FrogKingLeap, 9f, false);
            Anim.RegisterClip("Slam", cat.FrogKingSlam, 9f, false);
            Anim.RegisterClip("Spit", cat.FrogKingSpit, 9f, false);
            Anim.RegisterClip("Stagger", cat.FrogKingStagger, 7f, false);
            DeathFrames = cat.FrogKingDeath;
            DeathFrameRate = 6f;
            DeathLingerSeconds = 1.3f;
            Anim.Play("Idle", true);
        }

        public override IEnumerator PlayIntroJumpToArena(Vector3 landingPos)
        {
            Facing = -1;
            Anim.SetFacingRight(false);
            Health.ExternalInvulnerable = true;

            Anim.Play("Telegraph", true);
            if (ExclaimSr != null) ExclaimSr.enabled = true;
            Rb.linearVelocity = Vector2.zero;
            Rb.gravityScale = 0f;
            yield return new WaitForSeconds(0.36f);
            if (ExclaimSr != null) ExclaimSr.enabled = false;

            Anim.Play("Leap", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.Jump);
            Vector3 start = transform.position;
            float zPos = Sorting2DHelper.OrderToZ(Sorting2DHelper.BandBoss);
            float dur = 0.60f;
            for (float el = 0f; el < dur; el += Time.deltaTime)
            {
                float u = Mathf.Clamp01(el / dur);
                float x = Mathf.Lerp(start.x, landingPos.x, u);
                float y = Mathf.Lerp(start.y, landingPos.y, u) + Mathf.Sin(u * Mathf.PI) * 4.4f;
                transform.position = new Vector3(x, y, zPos);
                yield return null;
            }

            Rb.gravityScale = 3f;
            transform.position = new Vector3(landingPos.x, landingPos.y, zPos);
            Anim.Play("Slam", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.BossSlam);
            GameAudioManager.Instance.PlaySfx(SfxKind.MudSplash);
            WorldVfxPool2D.Instance?.SpawnDustPuff(landingPos, 4);
            WorldVfxPool2D.Instance?.EmitBurst(landingPos + Vector3.up * 0.35f, new Color(0.54f, 0.92f, 0.44f, 1f), 18, 5.5f, 0.20f);
            var cam = FindAnyObjectByType<CameraFollow2D>();
            cam?.TriggerShake(0.40f, 0.30f);
            yield return new WaitForSeconds(0.28f);

            Anim.Play("Telegraph", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.FrogKingRoar);
            for (int r = 0; r < 3; r++)
            {
                WorldVfxPool2D.Instance?.SpawnRoarRing(transform.position + Vector3.up * 1.4f, 5.4f);
                cam?.TriggerShake(0.18f, 0.22f);
                yield return new WaitForSeconds(0.34f);
            }
            yield return new WaitForSeconds(0.18f);
            Anim.Play("Idle", true);
        }

        public override void StartEncounter()
        {
            if (_active || Health.IsDead) return;
            _active = true;
            _inPhase2 = false;
            _patternIndex = 0;
            Health.ExternalInvulnerable = false;
            RaiseBossHealthChanged(Health.CurrentHealth, Health.MaxHealth);
            if (_aiLoop != null) StopCoroutine(_aiLoop);
            _aiLoop = StartCoroutine(BossLoop());
        }

        public override void RespawnAtOrigin()
        {
            if (_aiLoop != null) StopCoroutine(_aiLoop);
            _aiLoop = null;
            _active = false;
            _inPhase2 = false;
            _bodyHitbox?.Deactivate();
            _tongueHitbox?.Deactivate();
            if (_tongueSr != null) _tongueSr.enabled = false;
            base.RespawnAtOrigin();
            Rb.gravityScale = 0f;
            Rb.linearVelocity = Vector2.zero;
            Health.ExternalInvulnerable = true;
            Facing = -1;
            Anim.SetFacingRight(false);
            Anim.Play("Idle", true);
            RaiseBossHealthChanged(Health.CurrentHealth, Health.MaxHealth);
        }

        public override void OnParried(GameObject parrier)
        {
            base.OnParried(parrier);
            StaggerTimer = 1.35f;
            _bodyHitbox?.Deactivate();
            _tongueHitbox?.Deactivate();
            if (_tongueSr != null) _tongueSr.enabled = false;
            Rb.linearVelocity = new Vector2(-Facing * 3.5f, 1.5f);
            FloatingText2D.Spawn(transform.position + Vector3.up * 2.7f, LocalizationTable.Get("hud_parry_short"), Palette.ComicYellow, 6.4f);
        }

        protected override void HandleDied()
        {
            if (_aiLoop != null) StopCoroutine(_aiLoop);
            _active = false;
            _bodyHitbox?.Deactivate();
            _tongueHitbox?.Deactivate();
            if (_tongueSr != null) _tongueSr.enabled = false;

            if (!HasDeathAnimation) SmokeDeathEffect.Spawn(transform.position + Vector3.up * 1.2f, 3.2f);
            if (!HasDeathAnimation) SmokeDeathEffect.Spawn(transform.position + new Vector3(-1.4f, 0.9f, 0f), 2.5f);
            if (!HasDeathAnimation) SmokeDeathEffect.Spawn(transform.position + new Vector3(1.4f, 0.9f, 0f), 2.5f);
            WorldVfxPool2D.Instance?.EmitBurst(transform.position + Vector3.up * 1.2f, Palette.BrassGold, 28, 6.8f, 0.22f);

            var cam = FindAnyObjectByType<CameraFollow2D>();
            cam?.TriggerShake(0.44f, 0.40f);

            GameAudioManager.Instance.PlayMusic("swamp");
            RaiseBossDefeated();
            base.HandleDied();
        }

        IEnumerator BossLoop()
        {
            while (!Health.IsDead && _active)
            {
                if (!_inPhase2 && Health.CurrentHealth <= Health.MaxHealth / 2)
                {
                    _inPhase2 = true;
                    Anim.Play("Telegraph", true);
                    Anim.TriggerFlash(new Color(0.55f, 1f, 0.35f, 1f), 0.72f);
                    GameAudioManager.Instance.PlaySfx(SfxKind.FrogKingRoar);
                    WorldVfxPool2D.Instance?.SpawnRoarRing(transform.position + Vector3.up * 1.4f, 5.6f);
                    var cam = FindAnyObjectByType<CameraFollow2D>();
                    cam?.TriggerShake(0.32f, 0.40f);
                    yield return new WaitForSeconds(0.84f);
                }

                if (StaggerTimer > 0f)
                {
                    Anim.Play("Stagger", true);
                    yield return new WaitForSeconds(StaggerTimer);
                    StaggerTimer = 0f;
                }

                int p = _patternIndex % 3;
                _patternIndex++;
                if (p == 0) yield return StartCoroutine(PatternRoyalTongueLash());
                else if (p == 1) yield return StartCoroutine(PatternRoyalBellySlam());
                else yield return StartCoroutine(PatternVenomBubbleBarrage());

                Anim.Play("Idle");
                Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                yield return new WaitForSeconds(_inPhase2 ? 0.50f : 0.80f);
            }
        }

        IEnumerator PatternRoyalTongueLash()
        {
            FacePlayer();
            Anim.Play("Telegraph", true);
            if (ExclaimSr != null) ExclaimSr.enabled = true;
            Rb.linearVelocity = Vector2.zero;
            GameAudioManager.Instance.PlaySfx(SfxKind.FrogCroak);
            yield return new WaitForSeconds(_inPhase2 ? 0.46f : 0.60f);
            if (ExclaimSr != null) ExclaimSr.enabled = false;

            if (StaggerTimer > 0f || Health.IsDead) yield break;

            Anim.Play("Tongue", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.TongueWhip);
            int pLayer = LayerMask.NameToLayer("Player");
            LayerMask pMask = pLayer >= 0 ? (1 << pLayer) : ~0;

            _tongueHitbox.transform.localPosition = new Vector3(Facing * 3.35f, 1.92f, 0f);
            if (_tongueSr != null)
            {
                _tongueSr.flipX = Facing < 0;
                _tongueSr.enabled = true;
            }
            _tongueHitbox.Activate(gameObject, 20, new Vector2(Facing * 9.5f, 4.5f), true, pMask);

            yield return new WaitForSeconds(0.34f);

            _tongueHitbox.Deactivate();
            if (_tongueSr != null) _tongueSr.enabled = false;
        }

        IEnumerator PatternRoyalBellySlam()
        {
            int hops = _inPhase2 ? 2 : 1;
            int pLayer = LayerMask.NameToLayer("Player");
            LayerMask pMask = pLayer >= 0 ? (1 << pLayer) : ~0;

            for (int h = 0; h < hops && !Health.IsDead; h++)
            {
                FacePlayer();
                Anim.Play("Telegraph", true);
                if (ExclaimSr != null) ExclaimSr.enabled = true;
                yield return new WaitForSeconds(0.42f);
                if (ExclaimSr != null) ExclaimSr.enabled = false;

                float targetX = PlayerTransform != null
                    ? Mathf.Clamp(PlayerTransform.position.x, ArenaMinX + 2.0f, ArenaMaxX - 2.0f)
                    : (ArenaMinX + ArenaMaxX) * 0.5f;

                Anim.Play("Leap", true);
                GameAudioManager.Instance.PlaySfx(SfxKind.Jump);
                _bodyHitbox.Activate(gameObject, 22, new Vector2(Facing * 8.5f, 4.5f), false, pMask);

                Vector3 start = transform.position;
                float dur = 0.66f;
                float elapsed = 0f;
                Rb.gravityScale = 0f;
                while (elapsed < dur && !Health.IsDead)
                {
                    elapsed += Time.deltaTime;
                    float u = Mathf.Clamp01(elapsed / dur);
                    float x = Mathf.Lerp(start.x, targetX, u);
                    float y = Mathf.Lerp(start.y, 0f, u) + Mathf.Sin(u * Mathf.PI) * 5.8f;
                    transform.position = new Vector3(x, y, transform.position.z);
                    yield return null;
                }

                Rb.gravityScale = 3f;
                transform.position = new Vector3(targetX, 0f, transform.position.z);
                _bodyHitbox.Deactivate();
                Anim.Play("Slam", true);
                GameAudioManager.Instance.PlaySfx(SfxKind.BossSlam);
                GameAudioManager.Instance.PlaySfx(SfxKind.MudSplash);
                WorldVfxPool2D.Instance?.SpawnDustPuff(transform.position, 4);

                var cam = FindAnyObjectByType<CameraFollow2D>();
                cam?.TriggerShake(0.34f, 0.26f);

                var cat = SpriteCatalog.Load();
                if (cat != null && cat.VfxMudWave != null)
                {
                    float waveSpeed = _inPhase2 ? 11.2f : 8.8f;
                    BossProjectile2D.Spawn(transform.position + new Vector3(-1.1f, 0.6f, 0f), new Vector2(-waveSpeed, 0f), cat.VfxMudWave, false, 18, gameObject, 1.9f);
                    BossProjectile2D.Spawn(transform.position + new Vector3(1.1f, 0.6f, 0f), new Vector2(waveSpeed, 0f), cat.VfxMudWave, false, 18, gameObject, 1.9f);
                }

                yield return new WaitForSeconds(0.40f);
            }
        }

        IEnumerator PatternVenomBubbleBarrage()
        {
            FacePlayer();
            Anim.Play("Spit", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.FrogCroak);
            yield return new WaitForSeconds(0.42f);

            var cat = SpriteCatalog.Load();
            int count = _inPhase2 ? 4 : 3;
            for (int i = 0; i < count && !Health.IsDead; i++)
            {
                FacePlayer();
                bool parryable = (i == 1);
                Sprite sp = parryable ? cat?.VfxAcidOrbParry : cat?.VfxAcidOrb;
                float speed = _inPhase2 ? 11.4f : 9.4f;
                float yOff = (i % 2 == 0) ? 0.95f : 1.85f;
                BossProjectile2D.Spawn(transform.position + new Vector3(Facing * 1.5f, yOff, 0f), new Vector2(Facing * speed, 0f), sp, parryable, 16, gameObject, 1.85f);
                GameAudioManager.Instance.PlaySfx(SfxKind.MudSplash);
                yield return new WaitForSeconds(_inPhase2 ? 0.34f : 0.46f);
            }
        }
    }
}
