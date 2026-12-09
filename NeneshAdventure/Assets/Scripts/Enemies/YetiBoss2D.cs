using System.Collections;
using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.UI;
using NeneshAdventure.World;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Level 4 Final Boss — Yeti Gigante (Montaña).
    /// Cinematic intro: drops from the cliffs onto the frozen arena and roars.
    /// Phase 2 (&lt; 50% HP): faster, adds the Charge and the Avalanche.
    /// Every attack has a readable tell:
    /// 1) FrostPound    — walks in, raises both fists (!), pounds: ice-spike waves both ways + icicles fall near Nenesh.
    /// 2) BoulderThrow  — scoops up a chunk of ice and hurls it; the GOLD boulder can be parried back.
    /// 3) Charge (P2)   — roars, lowers its head and charges across the arena; hitting the wall shakes snowballs loose.
    /// 4) Avalanche (P2)— roars at the sky: snowballs rain down; dust marks every impact point first.
    /// </summary>
    public class YetiBoss2D : BossBase2D
    {
        public float ArenaMinX = 168f;
        public float ArenaMaxX = 200f;
        public float ArenaFloorY = 0f;
        public int BossMaxHp = 620;

        Hitbox2D _bodyHitbox;
        Hitbox2D _poundHitbox;
        SpriteRenderer _sr;
        bool _active;
        bool _inPhase2;
        int _patternIndex;
        Coroutine _aiLoop;

        public override int CurrentHp => Health != null ? Health.CurrentHealth : 0;
        public override int MaxHp => Health != null ? Health.MaxHealth : BossMaxHp;
        public override bool IsEncounterActive => _active;

        protected override void Awake()
        {
            base.Awake();
            _sr = GetComponent<SpriteRenderer>();
            Health.InitializeHealth(BossMaxHp);
            Health.PostHitInvulnSeconds = 0.08f;
            Health.ExternalInvulnerable = true;
            GoldDrop = 320;
            BonusDropType = ResourceType.Potion;
            BonusDropAmount = 2;

            int layer = LayerMask.NameToLayer("EnemyHitbox");
            var hbGo = new GameObject("YetiBodyHitbox");
            hbGo.transform.SetParent(transform, false);
            if (layer >= 0) hbGo.layer = layer;
            var box = hbGo.AddComponent<BoxCollider2D>();
            box.size = new Vector2(3.0f, 3.8f);
            box.offset = new Vector2(0f, 2.0f);
            box.isTrigger = true;
            _bodyHitbox = hbGo.AddComponent<Hitbox2D>();

            var pGo = new GameObject("YetiPoundHitbox");
            pGo.transform.SetParent(transform, false);
            if (layer >= 0) pGo.layer = layer;
            var pBox = pGo.AddComponent<BoxCollider2D>();
            pBox.size = new Vector2(3.6f, 2.0f);
            pBox.isTrigger = true;
            _poundHitbox = pGo.AddComponent<Hitbox2D>();

            if (ExclaimSr != null) ExclaimSr.transform.localPosition = new Vector3(0f, 5.6f, 0f);
            Health.OnHealthChanged += RaiseBossHealthChanged;
            Rb.gravityScale = 0f;
            Rb.linearVelocity = Vector2.zero;
            Facing = -1;
            Anim.SetFacingRight(false);
            Sorting2DHelper.ApplyHierarchyOrder(transform, Sorting2DHelper.BandBoss);
            SetVisible(false);
        }

        protected override void RegisterAnimations()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;
            Anim.RegisterClip("Idle", cat.YetiIdle, 5f, true);
            Anim.RegisterClip("Walk", cat.YetiWalk, 8f, true);
            Anim.RegisterClip("Charge", cat.YetiWalk, 15f, true);
            Anim.RegisterClip("Roar", cat.YetiRoar, 6f, true);
            Anim.RegisterClip("Pound", cat.YetiPound, 12f, false);
            Anim.RegisterClip("PoundRecover", cat.YetiPoundRecover, 4f, false);
            Anim.RegisterClip("ThrowWindup", cat.YetiThrowWindup, 7f, false);
            Anim.RegisterClip("Throw", cat.YetiThrow, 12f, false);
            Anim.RegisterClip("Stagger", cat.YetiStagger, 6f, true);
            Anim.Play("Idle", true);
        }

        float Floor => ArenaFloorY;
        float Z => Sorting2DHelper.OrderToZ(Sorting2DHelper.BandBoss);
        CameraFollow2D Cam => FindAnyObjectByType<CameraFollow2D>();
        LayerMask PlayerMask
        {
            get
            {
                int pLayer = LayerMask.NameToLayer("Player");
                return pLayer >= 0 ? (LayerMask)(1 << pLayer) : (LayerMask)~0;
            }
        }

        void SetVisible(bool v)
        {
            if (_sr != null) _sr.enabled = v;
            var rootCol = GetComponent<Collider2D>();
            if (rootCol != null) rootCol.enabled = v;
        }

        // ---------------- Intro ----------------
        public override IEnumerator PlayIntroJumpToArena(Vector3 landingPos)
        {
            Health.ExternalInvulnerable = true;
            Rb.linearVelocity = Vector2.zero;
            Facing = -1;
            Anim.SetFacingRight(false);

            Vector3 start = new Vector3(landingPos.x + 2f, Floor + 11f, Z);
            Vector3 end = new Vector3(landingPos.x, Floor, Z);
            transform.position = start;
            SetVisible(true);
            Anim.Play("Pound", true);
            for (float t = 0f; t < 0.55f; t += Time.deltaTime)
            {
                float u = Mathf.Clamp01(t / 0.55f);
                transform.position = Vector3.Lerp(start, end, u * u);
                yield return null;
            }
            transform.position = end;
            GameAudioManager.Instance.PlaySfx(SfxKind.BossSlam);
            WorldVfxPool2D.Instance?.SpawnDustPuff(end, 6);
            WorldVfxPool2D.Instance?.EmitBurst(end + Vector3.up * 0.4f, new Color(0.85f, 0.95f, 1f, 1f), 30, 7f, 0.22f);
            Cam?.TriggerShake(0.5f, 0.35f);
            yield return new WaitForSeconds(0.35f);

            Anim.Play("Roar", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.BossRoarLong);
            for (int r = 0; r < 3; r++)
            {
                WorldVfxPool2D.Instance?.SpawnRoarRing(transform.position + Vector3.up * 3.8f, 6.4f);
                Cam?.TriggerShake(0.2f, 0.22f);
                yield return new WaitForSeconds(0.32f);
            }
            Anim.Play("Idle", true);
        }

        public override void StartEncounter()
        {
            if (_active || Health.IsDead) return;
            _active = true;
            _inPhase2 = false;
            _patternIndex = 0;
            Health.ExternalInvulnerable = false;
            SetVisible(true);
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
            _poundHitbox?.Deactivate();
            base.RespawnAtOrigin();
            Rb.gravityScale = 0f;
            Rb.linearVelocity = Vector2.zero;
            Health.ExternalInvulnerable = true;
            Facing = -1;
            Anim.SetFacingRight(false);
            Anim.Play("Idle", true);
            SetVisible(false);
            RaiseBossHealthChanged(Health.CurrentHealth, Health.MaxHealth);
        }

        public override void OnParried(GameObject parrier)
        {
            base.OnParried(parrier);
            StaggerTimer = 1.5f;
            _bodyHitbox?.Deactivate();
            _poundHitbox?.Deactivate();
            Rb.linearVelocity = Vector2.zero;
            FloatingText2D.Spawn(transform.position + Vector3.up * 5.2f, LocalizationTable.Get("hud_parry_short"), Palette.ComicYellow, 6.4f);
        }

        protected override void HandleDied()
        {
            if (_aiLoop != null) StopCoroutine(_aiLoop);
            _active = false;
            _bodyHitbox?.Deactivate();
            _poundHitbox?.Deactivate();
            BossProjectile2D.ClearAllActive();

            Vector3 c = transform.position + Vector3.up * 2.4f;
            SmokeDeathEffect.Spawn(c, 3.6f);
            SmokeDeathEffect.Spawn(c + new Vector3(-1.4f, -1f, 0f), 2.6f);
            SmokeDeathEffect.Spawn(c + new Vector3(1.4f, -1f, 0f), 2.6f);
            WorldVfxPool2D.Instance?.EmitBurst(c, new Color(0.85f, 0.95f, 1f, 1f), 40, 7.5f, 0.24f);
            WorldVfxPool2D.Instance?.EmitBurst(c, Palette.BrassGold, 24, 6f, 0.2f);
            Cam?.TriggerShake(0.5f, 0.45f);
            GameAudioManager.Instance.PlayMusic("snow");
            RaiseBossDefeated();
            base.HandleDied();
        }

        // ---------------- AI ----------------
        IEnumerator BossLoop()
        {
            while (!Health.IsDead && _active)
            {
                if (!_inPhase2 && Health.CurrentHealth <= Health.MaxHealth / 2)
                {
                    _inPhase2 = true;
                    Anim.Play("Roar", true);
                    Anim.TriggerFlash(new Color(0.7f, 0.9f, 1f, 1f), 0.8f);
                    GameAudioManager.Instance.PlaySfx(SfxKind.BossRoarLong);
                    WorldVfxPool2D.Instance?.SpawnRoarRing(transform.position + Vector3.up * 3.8f, 6.8f);
                    Cam?.TriggerShake(0.34f, 0.45f);
                    FindAnyObjectByType<GameplayUIManager>()?.ShowZoneBanner(LocalizationTable.Get("hud_avalanche"));
                    yield return new WaitForSeconds(0.9f);
                    yield return StartCoroutine(PatternAvalanche());
                }

                if (StaggerTimer > 0f)
                {
                    Anim.Play("Stagger", true);
                    yield return new WaitForSeconds(StaggerTimer);
                    StaggerTimer = 0f;
                }

                int count = _inPhase2 ? 4 : 2;
                int p = _patternIndex % count;
                _patternIndex++;
                if (p == 0) yield return StartCoroutine(PatternFrostPound());
                else if (p == 1) yield return StartCoroutine(PatternBoulderThrow());
                else if (p == 2) yield return StartCoroutine(PatternCharge());
                else yield return StartCoroutine(PatternAvalanche());

                Anim.Play("Idle");
                yield return new WaitForSeconds(_inPhase2 ? 0.55f : 0.85f);
            }
        }

        IEnumerator WalkTo(float targetX, float speed, string clip)
        {
            targetX = Mathf.Clamp(targetX, ArenaMinX + 2.2f, ArenaMaxX - 2.2f);
            Anim.Play(clip, true);
            while (Mathf.Abs(transform.position.x - targetX) > 0.15f && !Health.IsDead && StaggerTimer <= 0f)
            {
                float dir = Mathf.Sign(targetX - transform.position.x);
                Facing = dir > 0 ? 1 : -1;
                Anim.SetFacingRight(Facing > 0);
                float nx = Mathf.MoveTowards(transform.position.x, targetX, speed * Time.deltaTime);
                transform.position = new Vector3(nx, Floor, transform.position.z);
                yield return null;
            }
        }

        IEnumerator PatternFrostPound()
        {
            FacePlayer();
            _bodyHitbox.Activate(gameObject, 14, new Vector2(Facing * 7f, 4f), false, PlayerMask);
            float px = PlayerTransform != null ? PlayerTransform.position.x - Facing * 2.6f : transform.position.x;
            yield return StartCoroutine(WalkTo(px, _inPhase2 ? 4.6f : 3.6f, "Walk"));
            _bodyHitbox.Deactivate();
            if (StaggerTimer > 0f || Health.IsDead) yield break;

            FacePlayer();
            Anim.Play("Roar", true);
            if (ExclaimSr != null) ExclaimSr.enabled = true;
            GameAudioManager.Instance.PlaySfx(SfxKind.FrogKingRoar, 0.1f);
            yield return new WaitForSeconds(_inPhase2 ? 0.45f : 0.62f);
            if (ExclaimSr != null) ExclaimSr.enabled = false;
            if (StaggerTimer > 0f || Health.IsDead) yield break;

            Anim.Play("Pound", true);
            _poundHitbox.transform.localPosition = new Vector3(Facing * 2.2f, 0.9f, 0f);
            _poundHitbox.Activate(gameObject, 24, new Vector2(Facing * 9f, 7f), true, PlayerMask);
            yield return new WaitForSeconds(0.12f);

            Vector3 impact = transform.position + new Vector3(Facing * 2.3f, 0f, 0f);
            GameAudioManager.Instance.PlaySfx(SfxKind.BossSlam);
            WorldVfxPool2D.Instance?.SpawnDustPuff(impact, 5);
            WorldVfxPool2D.Instance?.EmitBurst(impact + Vector3.up * 0.3f, new Color(0.8f, 0.94f, 1f, 1f), 18, 6f, 0.2f);
            Cam?.TriggerShake(0.34f, 0.3f);

            var cat = SpriteCatalog.Load();
            if (cat != null && cat.VfxIceShockwave != null)
            {
                float s = _inPhase2 ? 11.5f : 9f;
                BossProjectile2D.Spawn(impact + new Vector3(-0.6f, 0.55f, 0f), new Vector2(-s, 0f), cat.VfxIceShockwave, false, 18, gameObject, 1.8f);
                BossProjectile2D.Spawn(impact + new Vector3(0.6f, 0.55f, 0f), new Vector2(s, 0f), cat.VfxIceShockwave, false, 18, gameObject, 1.8f);
            }
            yield return new WaitForSeconds(0.2f);
            _poundHitbox.Deactivate();
            Anim.Play("PoundRecover", true);

            // icicles shaken loose from the cliffs near Nenesh (dust marks first)
            int n = _inPhase2 ? 4 : 2;
            yield return StartCoroutine(RainFromSky(cat != null ? cat.PropIcicle : null, n, 2.6f, 0.38f, 16, 1.25f));
        }

        IEnumerator PatternBoulderThrow()
        {
            int throws = _inPhase2 ? 3 : 2;
            var cat = SpriteCatalog.Load();
            for (int i = 0; i < throws && !Health.IsDead && StaggerTimer <= 0f; i++)
            {
                FacePlayer();
                Anim.Play("ThrowWindup", true);
                GameAudioManager.Instance.PlaySfx(SfxKind.AttackSwing, 0.1f);
                yield return new WaitForSeconds(_inPhase2 ? 0.42f : 0.58f);
                if (StaggerTimer > 0f || Health.IsDead) yield break;

                Anim.Play("Throw", true);
                bool parryable = i == throws - 1;
                Sprite sp = parryable ? cat?.VfxIceBoulderParry : cat?.VfxIceBoulder;
                Vector3 hand = transform.position + new Vector3(Facing * 1.9f, 3.2f, 0f);
                Vector3 target = PlayerTransform != null ? PlayerTransform.position + Vector3.up * 0.8f : hand + new Vector3(Facing * 6f, -2f, 0f);
                Vector2 dir = ((Vector2)(target - hand)).normalized;
                float speed = _inPhase2 ? 12.5f : 10.5f;
                BossProjectile2D.Spawn(hand, dir * speed, sp, parryable, 20, gameObject, 1.6f);
                GameAudioManager.Instance.PlaySfx(SfxKind.Dash, 0.1f);
                yield return new WaitForSeconds(0.45f);
            }
        }

        IEnumerator PatternCharge()
        {
            FacePlayer();
            Anim.Play("Roar", true);
            if (ExclaimSr != null) ExclaimSr.enabled = true;
            GameAudioManager.Instance.PlaySfx(SfxKind.BossRoarLong, 0.1f);
            yield return new WaitForSeconds(0.6f);
            if (ExclaimSr != null) ExclaimSr.enabled = false;
            if (StaggerTimer > 0f || Health.IsDead) yield break;

            float targetX = Facing > 0 ? ArenaMaxX - 2.3f : ArenaMinX + 2.3f;
            _bodyHitbox.Activate(gameObject, 22, new Vector2(Facing * 10f, 6f), false, PlayerMask);
            float speed = 13f;
            Anim.Play("Charge", true);
            while (Mathf.Abs(transform.position.x - targetX) > 0.2f && !Health.IsDead && StaggerTimer <= 0f)
            {
                float nx = Mathf.MoveTowards(transform.position.x, targetX, speed * Time.deltaTime);
                transform.position = new Vector3(nx, Floor, transform.position.z);
                if (Random.value < 0.25f) WorldVfxPool2D.Instance?.SpawnDustPuff(new Vector3(nx - Facing * 1f, Floor, 0f), 1);
                yield return null;
            }
            _bodyHitbox.Deactivate();
            if (Health.IsDead) yield break;

            // slams into the arena wall
            Anim.Play("Pound", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.BossSlam);
            Cam?.TriggerShake(0.45f, 0.4f);
            var cat = SpriteCatalog.Load();
            yield return StartCoroutine(RainFromSky(cat != null ? cat.VfxSnowball : null, 5, 9f, 0.22f, 12, 1.4f));
            Anim.Play("PoundRecover", true);
            yield return new WaitForSeconds(0.4f);
        }

        IEnumerator PatternAvalanche()
        {
            Anim.Play("Roar", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.BossRoarLong);
            WorldVfxPool2D.Instance?.SpawnRoarRing(transform.position + Vector3.up * 3.8f, 6f);
            Cam?.TriggerShake(0.3f, 0.6f);
            var cat = SpriteCatalog.Load();
            yield return StartCoroutine(RainFromSky(cat != null ? cat.VfxSnowball : null, _inPhase2 ? 10 : 7, 14f, 0.16f, 12, 1.6f, true));
        }

        /// <summary>Drops objects from above the arena. Each impact point is marked with dust ~0.5s before.</summary>
        IEnumerator RainFromSky(Sprite sp, int count, float spread, float interval, int damage, float scale, bool wholeArena = false)
        {
            if (sp == null) yield break;
            for (int i = 0; i < count && !Health.IsDead; i++)
            {
                float cx = PlayerTransform != null ? PlayerTransform.position.x : transform.position.x;
                float x = wholeArena ? Random.Range(ArenaMinX + 1.2f, ArenaMaxX - 1.2f) : cx + Random.Range(-spread, spread);
                if (i == 0 && PlayerTransform != null) x = cx; // first one always aims at Nenesh
                x = Mathf.Clamp(x, ArenaMinX + 1f, ArenaMaxX - 1f);
                StartCoroutine(DropOne(sp, x, damage, scale));
                yield return new WaitForSeconds(interval);
            }
            yield return new WaitForSeconds(0.6f);
        }

        IEnumerator DropOne(Sprite sp, float x, int damage, float scale)
        {
            for (int k = 0; k < 2; k++)
            {
                WorldVfxPool2D.Instance?.SpawnDustPuff(new Vector3(x, Floor, 0f), 1);
                yield return new WaitForSeconds(0.22f);
            }
            var proj = BossProjectile2D.Spawn(new Vector3(x, Floor + 10f, 0f), new Vector2(0f, -15f), sp, false, damage, gameObject, scale);
            if (proj != null) proj.Lifetime = 0.72f;
            yield return new WaitForSeconds(0.66f);
            WorldVfxPool2D.Instance?.EmitBurst(new Vector3(x, Floor + 0.2f, 0f), new Color(0.88f, 0.96f, 1f, 1f), 8, 4f, 0.12f);
        }
    }
}
