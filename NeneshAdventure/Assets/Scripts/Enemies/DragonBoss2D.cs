using System.Collections;
using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.UI;
using NeneshAdventure.World;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Level 5 Final Boss — Dragón de la Caldera.
    /// Intro: flies in over the lava and lands with a roar.
    /// Phase 2 (&lt; 50% HP): faster, adds the Meteor flight and the Vent eruption.
    /// 1) FireBreath  — chest glows (tell), then a stream of fireballs at Nenesh; the GOLD one can be parried.
    /// 2) ClawRush    — lowers its head and rushes along the floor, ending in a claw swipe (parryable).
    /// 3) TailSpin    — turns its back (tell) and sweeps its tail: hits close on both sides + fire waves.
    /// 4) MeteorFlight (P2) — takes off and flies across the arena dropping burning rocks (dust marks each impact).
    /// 5) VentEruption (P2) — roars and the arena's lava vents erupt one after another.
    /// </summary>
    public class DragonBoss2D : BossBase2D
    {
        public float ArenaMinX = 168f;
        public float ArenaMaxX = 200f;
        public float ArenaFloorY = 0f;
        public int BossMaxHp = 760;
        public FireGeyser2D[] ArenaVents;

        Hitbox2D _bodyHitbox;
        Hitbox2D _clawHitbox;
        SpriteRenderer _sr;
        bool _active;
        bool _inPhase2;
        bool _airborne;
        int _patternIndex;
        Coroutine _aiLoop;

        public override int CurrentHp => Health != null ? Health.CurrentHealth : 0;
        public override int MaxHp => Health != null ? Health.MaxHealth : BossMaxHp;
        public override bool IsEncounterActive => _active;
        protected override bool IgnoreKnockback => true;

        protected override void Awake()
        {
            base.Awake();
            _sr = GetComponent<SpriteRenderer>();
            Health.InitializeHealth(BossMaxHp);
            Health.PostHitInvulnSeconds = 0.08f;
            Health.ExternalInvulnerable = true;
            GoldDrop = 400;
            BonusDropType = ResourceType.Potion;
            BonusDropAmount = 3;

            int layer = LayerMask.NameToLayer("EnemyHitbox");
            var hbGo = new GameObject("DragonBodyHitbox");
            hbGo.transform.SetParent(transform, false);
            if (layer >= 0) hbGo.layer = layer;
            var box = hbGo.AddComponent<BoxCollider2D>();
            box.size = new Vector2(3.6f, 3.0f);
            box.offset = new Vector2(0f, 1.8f);
            box.isTrigger = true;
            _bodyHitbox = hbGo.AddComponent<Hitbox2D>();

            var cGo = new GameObject("DragonClawHitbox");
            cGo.transform.SetParent(transform, false);
            if (layer >= 0) cGo.layer = layer;
            var cBox = cGo.AddComponent<BoxCollider2D>();
            cBox.size = new Vector2(3.0f, 2.4f);
            cBox.isTrigger = true;
            _clawHitbox = cGo.AddComponent<Hitbox2D>();

            if (ExclaimSr != null) ExclaimSr.transform.localPosition = new Vector3(0f, 6.4f, 0f);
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
            Anim.RegisterClip("Idle", cat.DragonIdle, 6f, true);
            Anim.RegisterClip("Fly", cat.DragonIdle, 9f, true);
            Anim.RegisterClip("Land", cat.DragonLand, 6f, false);
            Anim.RegisterClip("BreathCharge", cat.DragonBreathCharge, 6f, true);
            Anim.RegisterClip("Breath", cat.DragonBreath, 8f, true);
            Anim.RegisterClip("Claw", cat.DragonClaw, 11f, false);
            Anim.RegisterClip("Tail", cat.DragonTail, 11f, false);
            Anim.RegisterClip("Hurt", cat.DragonHurt, 7f, true);
            DeathFrames = cat.DragonDeath;
            DeathFrameRate = 6f;
            DeathLingerSeconds = 1.4f;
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

        protected override void FixedUpdate()
        {
            if (_active && !_airborne && !Health.IsDead)
            {
                Rb.linearVelocity = Vector2.zero;
                if (Mathf.Abs(transform.position.y - Floor) > 0.01f)
                    transform.position = new Vector3(transform.position.x, Floor, transform.position.z);
            }
        }

        // ---------------- Intro ----------------
        public override IEnumerator PlayIntroJumpToArena(Vector3 landingPos)
        {
            Health.ExternalInvulnerable = true;
            Facing = -1;
            Anim.SetFacingRight(false);
            Vector3 start = new Vector3(ArenaMaxX + 6f, Floor + 8f, Z);
            Vector3 end = new Vector3(landingPos.x, Floor, Z);
            transform.position = start;
            SetVisible(true);
            _airborne = true;
            Anim.Play("Fly", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.Dash);
            for (float t = 0f; t < 1.3f; t += Time.deltaTime)
            {
                float u = Mathf.SmoothStep(0f, 1f, t / 1.3f);
                transform.position = Vector3.Lerp(start, end, u) + Vector3.up * Mathf.Sin(u * Mathf.PI) * 1.5f;
                yield return null;
            }
            transform.position = end;
            _airborne = false;
            Anim.Play("Land", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.BossSlam);
            WorldVfxPool2D.Instance?.SpawnDustPuff(end, 6);
            Cam?.TriggerShake(0.45f, 0.3f);
            yield return new WaitForSeconds(0.35f);

            Anim.Play("BreathCharge", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.BossRoarLong);
            for (int r = 0; r < 3; r++)
            {
                WorldVfxPool2D.Instance?.SpawnRoarRing(transform.position + new Vector3(Facing * 1.8f, 4.2f, 0f), 6.6f);
                WorldVfxPool2D.Instance?.EmitBurst(transform.position + new Vector3(Facing * 2.2f, 4.2f, 0f), new Color(1f, 0.6f, 0.2f, 1f), 10, 5f, 0.15f);
                Cam?.TriggerShake(0.22f, 0.22f);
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
            _clawHitbox?.Deactivate();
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
            _clawHitbox?.Deactivate();
            Rb.linearVelocity = Vector2.zero;
            FloatingText2D.Spawn(transform.position + Vector3.up * 5.6f, LocalizationTable.Get("hud_parry_short"), Palette.ComicYellow, 6.4f);
        }

        protected override void HandleDied()
        {
            if (_aiLoop != null) StopCoroutine(_aiLoop);
            _active = false;
            _airborne = false;
            transform.position = new Vector3(transform.position.x, Floor, transform.position.z);
            _bodyHitbox?.Deactivate();
            _clawHitbox?.Deactivate();
            BossProjectile2D.ClearAllActive();
            Vector3 c = transform.position + Vector3.up * 2.4f;
            if (!HasDeathAnimation) SmokeDeathEffect.Spawn(c, 3.8f);
            WorldVfxPool2D.Instance?.EmitBurst(c, new Color(1f, 0.55f, 0.2f, 1f), 40, 7.5f, 0.24f);
            WorldVfxPool2D.Instance?.EmitBurst(c, Palette.BrassGold, 24, 6f, 0.2f);
            Cam?.TriggerShake(0.55f, 0.5f);
            GameAudioManager.Instance.PlayMusic("caldera");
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
                    Anim.Play("BreathCharge", true);
                    Anim.TriggerFlash(new Color(1f, 0.6f, 0.3f, 1f), 0.8f);
                    GameAudioManager.Instance.PlaySfx(SfxKind.BossRoarLong);
                    WorldVfxPool2D.Instance?.SpawnRoarRing(transform.position + Vector3.up * 4f, 7f);
                    Cam?.TriggerShake(0.34f, 0.5f);
                    FindAnyObjectByType<GameplayUIManager>()?.ShowZoneBanner(LocalizationTable.Get("hud_dragon_rage"));
                    yield return new WaitForSeconds(0.9f);
                    yield return StartCoroutine(PatternVentEruption());
                }

                if (StaggerTimer > 0f)
                {
                    Anim.Play("Hurt", true);
                    yield return new WaitForSeconds(StaggerTimer);
                    StaggerTimer = 0f;
                }

                int count = _inPhase2 ? 5 : 3;
                int p = _patternIndex % count;
                _patternIndex++;
                if (p == 0) yield return StartCoroutine(PatternFireBreath());
                else if (p == 1) yield return StartCoroutine(PatternClawRush());
                else if (p == 2) yield return StartCoroutine(PatternTailSpin());
                else if (p == 3) yield return StartCoroutine(PatternMeteorFlight());
                else yield return StartCoroutine(PatternVentEruption());

                _airborne = false;
                Anim.Play("Idle");
                yield return new WaitForSeconds(_inPhase2 ? 0.55f : 0.85f);
            }
        }

        IEnumerator PatternFireBreath()
        {
            FacePlayer();
            Anim.Play("BreathCharge", true);
            Anim.TriggerFlash(new Color(1f, 0.75f, 0.4f, 1f), 0.5f);
            if (ExclaimSr != null) ExclaimSr.enabled = true;
            GameAudioManager.Instance.PlaySfx(SfxKind.FrogKingRoar, 0.1f);
            yield return new WaitForSeconds(_inPhase2 ? 0.5f : 0.7f);
            if (ExclaimSr != null) ExclaimSr.enabled = false;
            if (StaggerTimer > 0f || Health.IsDead) yield break;

            Anim.Play("Breath", true);
            var cat = SpriteCatalog.Load();
            int n = _inPhase2 ? 6 : 4;
            for (int i = 0; i < n && !Health.IsDead && StaggerTimer <= 0f; i++)
            {
                FacePlayer();
                Vector3 mouth = transform.position + new Vector3(Facing * 2.6f, 4.0f, 0f);
                Vector3 target = PlayerTransform != null ? PlayerTransform.position + Vector3.up * 0.8f : mouth + new Vector3(Facing * 6f, -3f, 0f);
                Vector2 dir = ((Vector2)(target - mouth)).normalized;
                dir = Quaternion.Euler(0f, 0f, (i % 2 == 0 ? -1f : 1f) * 6f) * dir;
                bool gold = i == n - 1;
                Sprite sp = gold ? cat?.VfxFireballParry : cat?.VfxDragonFireball;
                BossProjectile2D.Spawn(mouth, dir * (_inPhase2 ? 12f : 10f), sp, gold, 18, gameObject, gold ? 1.6f : 1.4f);
                WorldVfxPool2D.Instance?.EmitBurst(mouth, new Color(1f, 0.6f, 0.2f, 1f), 6, 3f, 0.14f);
                GameAudioManager.Instance.PlaySfx(SfxKind.Dash, 0.1f);
                yield return new WaitForSeconds(_inPhase2 ? 0.26f : 0.36f);
            }
        }

        IEnumerator PatternClawRush()
        {
            FacePlayer();
            Anim.Play("Idle", true);
            if (ExclaimSr != null) ExclaimSr.enabled = true;
            yield return new WaitForSeconds(0.45f);
            if (ExclaimSr != null) ExclaimSr.enabled = false;
            if (StaggerTimer > 0f || Health.IsDead) yield break;

            float target = PlayerTransform != null ? PlayerTransform.position.x - Facing * 2.4f : transform.position.x + Facing * 6f;
            target = Mathf.Clamp(target, ArenaMinX + 2.6f, ArenaMaxX - 2.6f);
            _bodyHitbox.Activate(gameObject, 18, new Vector2(Facing * 9f, 5f), false, PlayerMask);
            Anim.Play("Fly", true);
            float speed = _inPhase2 ? 13f : 11f;
            while (Mathf.Abs(transform.position.x - target) > 0.2f && !Health.IsDead && StaggerTimer <= 0f)
            {
                float nx = Mathf.MoveTowards(transform.position.x, target, speed * Time.deltaTime);
                transform.position = new Vector3(nx, Floor, transform.position.z);
                if (Random.value < 0.25f) WorldVfxPool2D.Instance?.SpawnDustPuff(new Vector3(nx - Facing, Floor, 0f), 1);
                yield return null;
            }
            _bodyHitbox.Deactivate();
            if (StaggerTimer > 0f || Health.IsDead) yield break;

            FacePlayer();
            Anim.Play("Claw", true);
            yield return new WaitForSeconds(0.18f);
            _clawHitbox.transform.localPosition = new Vector3(Facing * 2.6f, 1.4f, 0f);
            _clawHitbox.Activate(gameObject, 24, new Vector2(Facing * 10f, 6f), true, PlayerMask);
            GameAudioManager.Instance.PlaySfx(SfxKind.AttackSwing);
            yield return new WaitForSeconds(0.3f);
            _clawHitbox.Deactivate();
            yield return new WaitForSeconds(0.25f);
        }

        IEnumerator PatternTailSpin()
        {
            FacePlayer();
            Anim.Play("Tail", true);
            if (ExclaimSr != null) ExclaimSr.enabled = true;
            yield return new WaitForSeconds(0.32f);
            if (ExclaimSr != null) ExclaimSr.enabled = false;
            if (StaggerTimer > 0f || Health.IsDead) yield break;
            _clawHitbox.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            var box = _clawHitbox.GetComponent<BoxCollider2D>();
            Vector2 old = box.size;
            box.size = new Vector2(7.5f, 1.8f);
            _clawHitbox.Activate(gameObject, 20, new Vector2(Facing * 9f, 7f), false, PlayerMask);
            GameAudioManager.Instance.PlaySfx(SfxKind.AttackSwing);
            Cam?.TriggerShake(0.25f, 0.2f);
            var cat = SpriteCatalog.Load();
            if (cat != null && cat.VfxFireWave != null)
            {
                float s = _inPhase2 ? 10f : 8.5f;
                BossProjectile2D.Spawn(transform.position + new Vector3(-3.4f, 0.55f, 0f), new Vector2(-s, 0f), cat.VfxFireWave, false, 16, gameObject, 1.7f);
                BossProjectile2D.Spawn(transform.position + new Vector3(3.4f, 0.55f, 0f), new Vector2(s, 0f), cat.VfxFireWave, false, 16, gameObject, 1.7f);
            }
            yield return new WaitForSeconds(0.35f);
            _clawHitbox.Deactivate();
            box.size = old;
            yield return new WaitForSeconds(0.3f);
        }

        IEnumerator PatternMeteorFlight()
        {
            // take off
            _airborne = true;
            Anim.Play("Fly", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.Dash);
            Vector3 a = transform.position;
            Vector3 b = new Vector3(transform.position.x, Floor + 5.5f, transform.position.z);
            for (float t = 0f; t < 0.6f; t += Time.deltaTime)
            {
                transform.position = Vector3.Lerp(a, b, Mathf.SmoothStep(0f, 1f, t / 0.6f));
                yield return null;
            }
            // cross the arena dropping meteors
            float fromX = transform.position.x;
            float toX = fromX > (ArenaMinX + ArenaMaxX) * 0.5f ? ArenaMinX + 3f : ArenaMaxX - 3f;
            Facing = toX > fromX ? 1 : -1;
            Anim.SetFacingRight(Facing > 0);
            var cat = SpriteCatalog.Load();
            float dur = 2.2f, nextDrop = 0f;
            for (float t = 0f; t < dur && !Health.IsDead; t += Time.deltaTime)
            {
                float x = Mathf.Lerp(fromX, toX, t / dur);
                transform.position = new Vector3(x, Floor + 5.5f + Mathf.Sin(t * 6f) * 0.25f, transform.position.z);
                nextDrop -= Time.deltaTime;
                if (nextDrop <= 0f && cat != null && cat.VfxMeteor != null)
                {
                    nextDrop = _inPhase2 ? 0.28f : 0.38f;
                    float px = PlayerTransform != null && Random.value < 0.5f ? PlayerTransform.position.x : x;
                    StartCoroutine(DropMeteor(cat.VfxMeteor, Mathf.Clamp(px, ArenaMinX + 1f, ArenaMaxX - 1f)));
                }
                yield return null;
            }
            // land
            a = transform.position;
            b = new Vector3(transform.position.x, Floor, transform.position.z);
            for (float t = 0f; t < 0.45f; t += Time.deltaTime)
            {
                transform.position = Vector3.Lerp(a, b, t / 0.45f);
                yield return null;
            }
            transform.position = b;
            _airborne = false;
            Anim.Play("Land", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.BossSlam);
            WorldVfxPool2D.Instance?.SpawnDustPuff(b, 5);
            Cam?.TriggerShake(0.35f, 0.25f);
            yield return new WaitForSeconds(0.5f);
        }

        IEnumerator DropMeteor(Sprite sp, float x)
        {
            for (int k = 0; k < 2; k++)
            {
                WorldVfxPool2D.Instance?.SpawnDustPuff(new Vector3(x, Floor, 0f), 1);
                yield return new WaitForSeconds(0.22f);
            }
            var proj = BossProjectile2D.Spawn(new Vector3(x, Floor + 10f, 0f), new Vector2(0f, -16f), sp, false, 16, gameObject, 1.4f);
            if (proj != null) proj.Lifetime = 0.66f;
            yield return new WaitForSeconds(0.62f);
            WorldVfxPool2D.Instance?.EmitBurst(new Vector3(x, Floor + 0.2f, 0f), new Color(1f, 0.55f, 0.2f, 1f), 10, 4.5f, 0.14f);
        }

        IEnumerator PatternVentEruption()
        {
            Anim.Play("BreathCharge", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.BossRoarLong);
            Cam?.TriggerShake(0.3f, 0.6f);
            if (ArenaVents == null || ArenaVents.Length == 0) { yield return new WaitForSeconds(0.6f); yield break; }
            // erupt vents in a sweep starting from the side Nenesh is on
            bool fromLeft = PlayerTransform == null || PlayerTransform.position.x < (ArenaMinX + ArenaMaxX) * 0.5f;
            for (int i = 0; i < ArenaVents.Length; i++)
            {
                var v = ArenaVents[fromLeft ? i : ArenaVents.Length - 1 - i];
                if (v != null) v.Erupt();
                yield return new WaitForSeconds(_inPhase2 ? 0.32f : 0.45f);
            }
            yield return new WaitForSeconds(1.2f);
        }
    }
}
