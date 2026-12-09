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
    /// The Yeti stays glued to the arena floor except during real jumps (proper arcs that always land).
    /// Phase 2 (&lt; 50% HP): faster and adds the aerial moves.
    /// 1) FrostPound      — walks in, raises both fists (!), pounds: ice-spike waves both ways + icicles fall near Nenesh.
    /// 2) BoulderThrow    — scoops up a chunk of ice and hurls it; the GOLD boulder can be parried back.
    /// 3) LeapSlam        — crouches, jumps over to Nenesh and dives fist-first: shockwaves on landing.
    /// 4) AirIcicles (P2) — jumps straight up and throws a fan of icicles down at Nenesh before landing.
    /// 5) SpinSwipe (P2)  — somersaults forward with a spinning claw (jump over it or dash through).
    /// 6) AirDash (P2)    — low, long leap across the arena (duck under the wave or jump it).
    /// 7) Avalanche (P2)  — roars at the sky: snowballs rain down; dust marks every impact point first.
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
        protected override bool IgnoreKnockback => true;
        bool _airborne;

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
            Anim.RegisterClip("JumpCrouch", cat.YetiJumpCrouch, 8f, false);
            Anim.RegisterClip("JumpRise", cat.YetiJumpRise, 8f, false);
            Anim.RegisterClip("JumpFall", cat.YetiJumpFall, 8f, true);
            Anim.RegisterClip("JumpLand", cat.YetiJumpLand, 8f, false);
            Anim.RegisterClip("SlamDive", cat.YetiAirSlamDive, 10f, false);
            Anim.RegisterClip("SlamImpact", cat.YetiAirSlamImpact, 9f, false);
            Anim.RegisterClip("AirIcicle", cat.YetiAirIcicle, 9f, false);
            Anim.RegisterClip("AirIcicleLand", cat.YetiAirIcicleLand, 8f, false);
            Anim.RegisterClip("Spin", cat.YetiSpin, 14f, true);
            Anim.RegisterClip("SpinLand", cat.YetiSpinLand, 8f, false);
            Anim.RegisterClip("AirDash", cat.YetiAirDash, 10f, false);
            Anim.RegisterClip("AirDashLand", cat.YetiAirDashLand, 8f, false);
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
            _airborne = true;
            Anim.Play("JumpFall", true);
            for (float t = 0f; t < 0.55f; t += Time.deltaTime)
            {
                float u = Mathf.Clamp01(t / 0.55f);
                transform.position = Vector3.Lerp(start, end, u * u);
                yield return null;
            }
            transform.position = end;
            _airborne = false;
            Anim.Play("JumpLand", true);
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
            _airborne = false;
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

                int count = _inPhase2 ? 7 : 3;
                int p = _patternIndex % count;
                _patternIndex++;
                if (p == 0) yield return StartCoroutine(PatternFrostPound());
                else if (p == 1) yield return StartCoroutine(PatternBoulderThrow());
                else if (p == 2) yield return StartCoroutine(PatternLeapSlam());
                else if (p == 3) yield return StartCoroutine(PatternAirIcicles());
                else if (p == 4) yield return StartCoroutine(PatternSpinSwipe());
                else if (p == 5) yield return StartCoroutine(PatternAirDash());
                else yield return StartCoroutine(PatternAvalanche());
                SnapToFloor();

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

        // ---------------- Jumps (real arcs that always land on the floor) ----------------
        void SnapToFloor()
        {
            _airborne = false;
            Rb.linearVelocity = Vector2.zero;
            transform.position = new Vector3(transform.position.x, Floor, transform.position.z);
        }

        protected override void FixedUpdate()
        {
            // never drift: outside of a scripted jump the Yeti is always on the arena floor
            if (_active && !_airborne && !Health.IsDead)
            {
                Rb.linearVelocity = Vector2.zero;
                if (Mathf.Abs(transform.position.y - Floor) > 0.01f)
                    transform.position = new Vector3(transform.position.x, Floor, transform.position.z);
            }
        }

        IEnumerator Crouch(float seconds)
        {
            Anim.Play("JumpCrouch", true);
            if (ExclaimSr != null) ExclaimSr.enabled = true;
            WorldVfxPool2D.Instance?.SpawnDustPuff(transform.position, 2);
            yield return new WaitForSeconds(seconds);
            if (ExclaimSr != null) ExclaimSr.enabled = false;
        }

        /// <summary>Parabolic jump from the current position to targetX; optional callback each frame with progress u.</summary>
        IEnumerator JumpArc(float targetX, float height, float duration, string riseClip, string fallClip, System.Action<float> onStep = null)
        {
            targetX = Mathf.Clamp(targetX, ArenaMinX + 2.2f, ArenaMaxX - 2.2f);
            float startX = transform.position.x;
            Facing = targetX >= startX ? 1 : -1;
            Anim.SetFacingRight(Facing > 0);
            _airborne = true;
            GameAudioManager.Instance.PlaySfx(SfxKind.Jump, 0.1f);
            if (riseClip != null) Anim.Play(riseClip, true);
            bool falling = false;
            for (float t = 0f; t < duration && !Health.IsDead; t += Time.deltaTime)
            {
                float u = t / duration;
                float x = Mathf.Lerp(startX, targetX, u);
                float y = Floor + 4f * height * u * (1f - u);
                transform.position = new Vector3(x, y, transform.position.z);
                if (!falling && u >= 0.5f && fallClip != null) { falling = true; Anim.Play(fallClip, true); }
                onStep?.Invoke(u);
                yield return null;
            }
            transform.position = new Vector3(targetX, Floor, transform.position.z);
            _airborne = false;
            GameAudioManager.Instance.PlaySfx(SfxKind.BossSlam, 0.15f);
            WorldVfxPool2D.Instance?.SpawnDustPuff(transform.position, 4);
            Cam?.TriggerShake(0.25f, 0.2f);
        }

        void SpawnShockwaves(Vector3 at, float speed)
        {
            var cat = SpriteCatalog.Load();
            if (cat == null || cat.VfxIceShockwave == null) return;
            BossProjectile2D.Spawn(at + new Vector3(-0.8f, 0.55f, 0f), new Vector2(-speed, 0f), cat.VfxIceShockwave, false, 18, gameObject, 1.8f);
            BossProjectile2D.Spawn(at + new Vector3(0.8f, 0.55f, 0f), new Vector2(speed, 0f), cat.VfxIceShockwave, false, 18, gameObject, 1.8f);
        }

        IEnumerator PatternLeapSlam()
        {
            FacePlayer();
            yield return StartCoroutine(Crouch(_inPhase2 ? 0.4f : 0.55f));
            if (StaggerTimer > 0f || Health.IsDead) yield break;
            float tx = PlayerTransform != null ? PlayerTransform.position.x : transform.position.x;
            _bodyHitbox.Activate(gameObject, 22, new Vector2(Facing * 8f, 7f), false, PlayerMask);
            yield return StartCoroutine(JumpArc(tx, 5.5f, _inPhase2 ? 0.85f : 1.0f, "JumpRise", "SlamDive"));
            _bodyHitbox.Deactivate();
            if (Health.IsDead) yield break;
            Anim.Play("SlamImpact", true);
            _poundHitbox.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            _poundHitbox.Activate(gameObject, 22, new Vector2(Facing * 8f, 8f), false, PlayerMask);
            WorldVfxPool2D.Instance?.EmitBurst(transform.position + Vector3.up * 0.3f, new Color(0.8f, 0.94f, 1f, 1f), 22, 7f, 0.22f);
            Cam?.TriggerShake(0.4f, 0.3f);
            SpawnShockwaves(transform.position, _inPhase2 ? 11f : 9f);
            yield return new WaitForSeconds(0.2f);
            _poundHitbox.Deactivate();
            yield return new WaitForSeconds(0.45f);
        }

        IEnumerator PatternAirIcicles()
        {
            FacePlayer();
            yield return StartCoroutine(Crouch(0.45f));
            if (StaggerTimer > 0f || Health.IsDead) yield break;
            var cat = SpriteCatalog.Load();
            bool thrown = false;
            float tx = transform.position.x - Facing * 1.5f;
            yield return StartCoroutine(JumpArc(tx, 6.5f, 1.35f, "JumpRise", "AirIcicle", u =>
            {
                if (!thrown && u >= 0.5f && cat != null && cat.PropIcicle != null && PlayerTransform != null)
                {
                    thrown = true;
                    Vector3 hand = transform.position + new Vector3(Facing * 1.4f, 3.2f, 0f);
                    Vector2 baseDir = ((Vector2)(PlayerTransform.position + Vector3.up * 0.6f - hand)).normalized;
                    int n = 3;
                    for (int k = 0; k < n; k++)
                    {
                        float ang = (k - (n - 1) * 0.5f) * 14f;
                        Vector2 d = Quaternion.Euler(0f, 0f, ang) * baseDir;
                        var proj = BossProjectile2D.Spawn(hand, d * 12f, cat.PropIcicle, false, 14, gameObject, 1.1f);
                        if (proj != null)
                            proj.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg + 90f);
                    }
                    GameAudioManager.Instance.PlaySfx(SfxKind.Dash, 0.1f);
                }
            }));
            Anim.Play("AirIcicleLand", true);
            yield return new WaitForSeconds(0.45f);
        }

        IEnumerator PatternSpinSwipe()
        {
            FacePlayer();
            yield return StartCoroutine(Crouch(0.45f));
            if (StaggerTimer > 0f || Health.IsDead) yield break;
            float tx = transform.position.x + Facing * 7.5f;
            _poundHitbox.transform.localPosition = new Vector3(0f, 2.0f, 0f);
            _poundHitbox.Activate(gameObject, 20, new Vector2(Facing * 9f, 6f), false, PlayerMask);
            yield return StartCoroutine(JumpArc(tx, 3.2f, 0.75f, "Spin", null));
            _poundHitbox.Deactivate();
            Anim.Play("SpinLand", true);
            yield return new WaitForSeconds(0.5f);
        }

        IEnumerator PatternAirDash()
        {
            FacePlayer();
            yield return StartCoroutine(Crouch(0.4f));
            if (StaggerTimer > 0f || Health.IsDead) yield break;
            float tx = Facing > 0 ? ArenaMaxX - 2.3f : ArenaMinX + 2.3f;
            _bodyHitbox.Activate(gameObject, 22, new Vector2(Facing * 10f, 6f), false, PlayerMask);
            yield return StartCoroutine(JumpArc(tx, 1.6f, 0.8f, "AirDash", null));
            _bodyHitbox.Deactivate();
            Anim.Play("AirDashLand", true);
            SpawnShockwaves(transform.position, 8.5f);
            yield return new WaitForSeconds(0.55f);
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
