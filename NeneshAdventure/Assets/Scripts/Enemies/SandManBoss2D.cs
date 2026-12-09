using System.Collections;
using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.UI;
using NeneshAdventure.World;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Level 3 Final Boss — Hombre Arena (Señor de las Dunas).
    /// A living sand tornado with a stone-hard torso and a hammer fist.
    /// Cinematic intro: erupts out of the arena floor with a triple sand-roar.
    /// Phase 2 (&lt; 50% HP): faster tells, extra waves and roaming sand tornadoes.
    /// Readable patterns (each one has a clear wind-up):
    /// 1) HammerFistSlam   — glides toward Nenesh, raises the fist (!), slams: twin ground SandWaves.
    /// 2) DuneBreath       — inhales (glowing), then breathes a fan of sand bolts; the GOLD bolt can be parried back.
    /// 3) BurrowAmbush     — sinks into the sand, a dust trail chases Nenesh, then erupts beneath her (jump/dash away!).
    /// 4) Sandstorm (P2)   — summons two tornadoes that sweep the arena from the edges.
    /// </summary>
    public class SandManBoss2D : BossBase2D
    {
        public float ArenaMinX = 170f;
        public float ArenaMaxX = 200f;
        public float ArenaFloorY = 0f;
        public int BossMaxHp = 520;

        Hitbox2D _bodyHitbox;
        Hitbox2D _slamHitbox;
        SpriteRenderer _sr;
        bool _active;
        bool _inPhase2;
        bool _burrowed;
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
            GoldDrop = 280;
            BonusDropType = ResourceType.Potion;
            BonusDropAmount = 2;

            int layer = LayerMask.NameToLayer("EnemyHitbox");

            var hbGo = new GameObject("SandManBodyHitbox");
            hbGo.transform.SetParent(transform, false);
            if (layer >= 0) hbGo.layer = layer;
            var box = hbGo.AddComponent<BoxCollider2D>();
            box.size = new Vector2(2.6f, 4.2f);
            box.offset = new Vector2(0f, 2.3f);
            box.isTrigger = true;
            _bodyHitbox = hbGo.AddComponent<Hitbox2D>();

            var slGo = new GameObject("SandManFistHitbox");
            slGo.transform.SetParent(transform, false);
            if (layer >= 0) slGo.layer = layer;
            var sBox = slGo.AddComponent<BoxCollider2D>();
            sBox.size = new Vector2(3.4f, 2.4f);
            sBox.isTrigger = true;
            _slamHitbox = slGo.AddComponent<Hitbox2D>();

            if (ExclaimSr != null) ExclaimSr.transform.localPosition = new Vector3(0f, 6.3f, 0f);

            Health.OnHealthChanged += RaiseBossHealthChanged;
            Rb.gravityScale = 0f;
            Rb.linearVelocity = Vector2.zero;
            Facing = -1;
            Anim.SetFacingRight(false);
            Sorting2DHelper.ApplyHierarchyOrder(transform, Sorting2DHelper.BandBoss);
            SetVisible(false); // hidden beneath the dunes until the arena intro
        }

        protected override void RegisterAnimations()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;
            Anim.RegisterClip("Idle", cat.SandManIdle, 5f, true);
            Anim.RegisterClip("Telegraph", cat.SandManTelegraph, 8f, true);
            Anim.RegisterClip("Breath", cat.SandManBreath, 10f, true);
            Anim.RegisterClip("Windup", cat.SandManWindup, 6f, false);
            Anim.RegisterClip("Slam", cat.SandManSlam, 11f, false);
            Anim.RegisterClip("Stagger", cat.SandManStagger, 6f, true);
            Anim.RegisterClip("Emerge", cat.SandManEmerge, 9f, false);
            Anim.RegisterClip("Burrow", Reverse(cat.SandManEmerge), 10f, false);
            DeathFrames = cat.SandManDeath;
            DeathFrameRate = 6f;
            DeathLingerSeconds = 1.3f;
            Anim.Play("Idle", true);
        }

        static Sprite[] Reverse(Sprite[] src)
        {
            if (src == null) return null;
            var r = new Sprite[src.Length];
            for (int i = 0; i < src.Length; i++) r[i] = src[src.Length - 1 - i];
            return r;
        }

        float Floor => ArenaFloorY;
        float Z => Sorting2DHelper.OrderToZ(Sorting2DHelper.BandBoss);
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
            Rb.gravityScale = 0f;
            Facing = -1;
            Anim.SetFacingRight(false);

            // Hidden under the dunes: rumbling dust where it will erupt
            transform.position = new Vector3(landingPos.x, Floor, Z);
            SetVisible(false);
            var cam = FindAnyObjectByType<CameraFollow2D>();
            for (int i = 0; i < 4; i++)
            {
                WorldVfxPool2D.Instance?.SpawnDustPuff(new Vector3(landingPos.x + Random.Range(-1.4f, 1.4f), Floor, 0f), 2);
                cam?.TriggerShake(0.12f, 0.16f);
                GameAudioManager.Instance.PlaySfx(SfxKind.MudSplash, 0.15f);
                yield return new WaitForSeconds(0.22f);
            }

            SetVisible(true);
            Anim.Play("Emerge", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.BossSlam);
            WorldVfxPool2D.Instance?.EmitBurst(transform.position + Vector3.up * 0.5f, new Color(0.98f, 0.82f, 0.52f, 1f), 26, 6.2f, 0.22f);
            cam?.TriggerShake(0.40f, 0.32f);
            yield return new WaitForSeconds(0.50f);

            Anim.Play("Telegraph", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.BossRoarLong);
            for (int r = 0; r < 3; r++)
            {
                WorldVfxPool2D.Instance?.SpawnRoarRing(transform.position + Vector3.up * 3.6f, 6.0f);
                cam?.TriggerShake(0.18f, 0.22f);
                yield return new WaitForSeconds(0.32f);
            }
            yield return new WaitForSeconds(0.15f);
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
            _burrowed = false;
            _bodyHitbox?.Deactivate();
            _slamHitbox?.Deactivate();
            base.RespawnAtOrigin();
            SetVisible(false);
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
            if (_burrowed) return;
            base.OnParried(parrier);
            StaggerTimer = 1.45f;
            _bodyHitbox?.Deactivate();
            _slamHitbox?.Deactivate();
            Rb.linearVelocity = Vector2.zero;
            FloatingText2D.Spawn(transform.position + Vector3.up * 5.4f, LocalizationTable.Get("hud_parry_short"), Palette.ComicYellow, 6.4f);
        }

        protected override void HandleDied()
        {
            if (_aiLoop != null) StopCoroutine(_aiLoop);
            _active = false;
            _bodyHitbox?.Deactivate();
            _slamHitbox?.Deactivate();
            SetVisible(true);
            BossProjectile2D.ClearAllActive();

            Vector3 c = transform.position + Vector3.up * 2.4f;
            if (!HasDeathAnimation) SmokeDeathEffect.Spawn(c, 3.6f);
            if (!HasDeathAnimation) SmokeDeathEffect.Spawn(c + new Vector3(-1.5f, -1.0f, 0f), 2.6f);
            if (!HasDeathAnimation) SmokeDeathEffect.Spawn(c + new Vector3(1.5f, -1.0f, 0f), 2.6f);
            WorldVfxPool2D.Instance?.EmitBurst(c, new Color(0.98f, 0.82f, 0.52f, 1f), 40, 7.5f, 0.24f);
            WorldVfxPool2D.Instance?.EmitBurst(c, Palette.BrassGold, 24, 6.0f, 0.2f);

            var cam = FindAnyObjectByType<CameraFollow2D>();
            cam?.TriggerShake(0.5f, 0.45f);

            GameAudioManager.Instance.PlayMusic("desert");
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
                    Anim.Play("Telegraph", true);
                    Anim.TriggerFlash(new Color(1f, 0.78f, 0.35f, 1f), 0.8f);
                    GameAudioManager.Instance.PlaySfx(SfxKind.BossRoarLong);
                    WorldVfxPool2D.Instance?.SpawnRoarRing(transform.position + Vector3.up * 3.6f, 6.4f);
                    FindAnyObjectByType<CameraFollow2D>()?.TriggerShake(0.34f, 0.45f);
                    var ui = FindAnyObjectByType<GameplayUIManager>();
                    ui?.ShowZoneBanner(LocalizationTable.Get("hud_sandstorm"));
                    yield return new WaitForSeconds(0.9f);
                    yield return StartCoroutine(PatternSandstorm());
                }

                if (StaggerTimer > 0f)
                {
                    Anim.Play("Stagger", true);
                    yield return new WaitForSeconds(StaggerTimer);
                    StaggerTimer = 0f;
                }

                int count = _inPhase2 ? 4 : 3;
                int p = _patternIndex % count;
                _patternIndex++;
                if (p == 0) yield return StartCoroutine(PatternHammerFistSlam());
                else if (p == 1) yield return StartCoroutine(PatternDuneBreath());
                else if (p == 2) yield return StartCoroutine(PatternBurrowAmbush());
                else yield return StartCoroutine(PatternSandstorm());

                Anim.Play("Idle");
                Rb.linearVelocity = Vector2.zero;
                yield return new WaitForSeconds(_inPhase2 ? 0.55f : 0.85f);
            }
        }

        IEnumerator GlideTo(float targetX, float speed)
        {
            targetX = Mathf.Clamp(targetX, ArenaMinX + 2.2f, ArenaMaxX - 2.2f);
            while (Mathf.Abs(transform.position.x - targetX) > 0.15f && !Health.IsDead && StaggerTimer <= 0f)
            {
                float dir = Mathf.Sign(targetX - transform.position.x);
                Facing = dir > 0 ? 1 : -1;
                Anim.SetFacingRight(Facing > 0);
                float nx = Mathf.MoveTowards(transform.position.x, targetX, speed * Time.deltaTime);
                transform.position = new Vector3(nx, Floor, transform.position.z);
                if (Random.value < 0.08f)
                    WorldVfxPool2D.Instance?.SpawnDustPuff(new Vector3(nx - dir * 0.8f, Floor, 0f), 1);
                yield return null;
            }
        }

        IEnumerator PatternHammerFistSlam()
        {
            int reps = _inPhase2 ? 2 : 1;
            for (int r = 0; r < reps && !Health.IsDead; r++)
            {
                FacePlayer();
                Anim.Play("Idle", true);
                _bodyHitbox.Activate(gameObject, 14, new Vector2(Facing * 7f, 4f), false, PlayerMask);
                float px = PlayerTransform != null ? PlayerTransform.position.x - Facing * 2.6f : transform.position.x;
                yield return StartCoroutine(GlideTo(px, _inPhase2 ? 7.5f : 6.0f));
                _bodyHitbox.Deactivate();
                if (StaggerTimer > 0f || Health.IsDead) yield break;

                FacePlayer();
                Anim.Play("Windup", true);
                if (ExclaimSr != null) ExclaimSr.enabled = true;
                GameAudioManager.Instance.PlaySfx(SfxKind.AttackSwing);
                yield return new WaitForSeconds(_inPhase2 ? 0.42f : 0.58f);
                if (ExclaimSr != null) ExclaimSr.enabled = false;
                if (StaggerTimer > 0f || Health.IsDead) yield break;

                Anim.Play("Slam", true);
                _slamHitbox.transform.localPosition = new Vector3(Facing * 2.5f, 1.1f, 0f);
                _slamHitbox.Activate(gameObject, 24, new Vector2(Facing * 9.5f, 6f), true, PlayerMask);
                yield return new WaitForSeconds(0.09f);

                Vector3 impact = transform.position + new Vector3(Facing * 2.6f, 0f, 0f);
                GameAudioManager.Instance.PlaySfx(SfxKind.BossSlam);
                WorldVfxPool2D.Instance?.SpawnDustPuff(impact, 5);
                WorldVfxPool2D.Instance?.EmitBurst(impact + Vector3.up * 0.3f, new Color(0.96f, 0.78f, 0.48f, 1f), 18, 6f, 0.2f);
                FindAnyObjectByType<CameraFollow2D>()?.TriggerShake(0.32f, 0.30f);

                var cat = SpriteCatalog.Load();
                if (cat != null && cat.VfxSandWave != null)
                {
                    float waveSpeed = _inPhase2 ? 11.5f : 9.0f;
                    BossProjectile2D.Spawn(impact + new Vector3(-0.6f, 0.55f, 0f), new Vector2(-waveSpeed, 0f), cat.VfxSandWave, false, 18, gameObject, 2.0f);
                    BossProjectile2D.Spawn(impact + new Vector3(0.6f, 0.55f, 0f), new Vector2(waveSpeed, 0f), cat.VfxSandWave, false, 18, gameObject, 2.0f);
                }
                yield return new WaitForSeconds(0.22f);
                _slamHitbox.Deactivate();
                yield return new WaitForSeconds(0.30f);
            }
        }

        IEnumerator PatternDuneBreath()
        {
            FacePlayer();
            Anim.Play("Telegraph", true);
            Anim.TriggerFlash(new Color(1f, 0.92f, 0.6f, 1f), 0.5f);
            GameAudioManager.Instance.PlaySfx(SfxKind.FrogKingRoar, 0.1f);
            yield return new WaitForSeconds(_inPhase2 ? 0.48f : 0.66f);
            if (StaggerTimer > 0f || Health.IsDead) yield break;

            Anim.Play("Breath", true);
            var cat = SpriteCatalog.Load();
            int count = _inPhase2 ? 6 : 4;
            int parryIdx = count / 2;
            for (int i = 0; i < count && !Health.IsDead && StaggerTimer <= 0f; i++)
            {
                FacePlayer();
                bool parryable = i == parryIdx;
                Sprite sp = parryable ? cat?.VfxSandBoltParry : cat?.VfxSandBolt;
                float speed = _inPhase2 ? 11.0f : 9.2f;
                // fan: alternates low (jump over) and high (duck/dash under)
                float yOff = (i % 2 == 0) ? 0.9f : 2.6f;
                float vy = (i % 3 == 2) ? -1.4f : 0f;
                Vector3 mouth = transform.position + new Vector3(Facing * 1.6f, 4.4f, 0f);
                Vector3 spawn = new Vector3(mouth.x, transform.position.y + yOff, 0f);
                BossProjectile2D.Spawn(spawn, new Vector2(Facing * speed, vy), sp, parryable, 16, gameObject, parryable ? 1.9f : 1.7f);
                WorldVfxPool2D.Instance?.EmitBurst(mouth, new Color(0.98f, 0.84f, 0.56f, 1f), 6, 3f, 0.14f);
                GameAudioManager.Instance.PlaySfx(SfxKind.Dash, 0.12f);
                yield return new WaitForSeconds(_inPhase2 ? 0.30f : 0.42f);
            }
        }

        IEnumerator PatternBurrowAmbush()
        {
            Anim.Play("Burrow", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.MudSplash);
            WorldVfxPool2D.Instance?.SpawnDustPuff(transform.position, 4);
            yield return new WaitForSeconds(0.42f);
            if (Health.IsDead) yield break;

            _burrowed = true;
            Health.ExternalInvulnerable = true;
            SetVisible(false);

            // dust trail hunts the player
            float hunt = _inPhase2 ? 1.3f : 1.7f;
            float speed = _inPhase2 ? 10f : 8f;
            for (float t = 0f; t < hunt && !Health.IsDead; t += Time.deltaTime)
            {
                float tx = PlayerTransform != null ? PlayerTransform.position.x : transform.position.x;
                tx = Mathf.Clamp(tx, ArenaMinX + 2f, ArenaMaxX - 2f);
                float nx = Mathf.MoveTowards(transform.position.x, tx, speed * Time.deltaTime);
                transform.position = new Vector3(nx, Floor, transform.position.z);
                if (Random.value < 0.35f)
                    WorldVfxPool2D.Instance?.SpawnDustPuff(new Vector3(nx + Random.Range(-0.5f, 0.5f), Floor, 0f), 1);
                yield return null;
            }

            // tell: rumble at the eruption point
            if (ExclaimSr != null) { ExclaimSr.enabled = true; }
            for (int i = 0; i < 3; i++)
            {
                WorldVfxPool2D.Instance?.SpawnDustPuff(transform.position + Vector3.right * Random.Range(-1f, 1f), 2);
                FindAnyObjectByType<CameraFollow2D>()?.TriggerShake(0.08f, 0.12f);
                yield return new WaitForSeconds(_inPhase2 ? 0.14f : 0.19f);
            }
            if (ExclaimSr != null) ExclaimSr.enabled = false;

            // erupt
            SetVisible(true);
            _burrowed = false;
            Health.ExternalInvulnerable = false;
            FacePlayer();
            Anim.Play("Emerge", true);
            _bodyHitbox.Activate(gameObject, 22, new Vector2(Facing * 5f, 11f), false, PlayerMask);
            GameAudioManager.Instance.PlaySfx(SfxKind.BossSlam);
            WorldVfxPool2D.Instance?.EmitBurst(transform.position + Vector3.up * 0.6f, new Color(0.98f, 0.82f, 0.52f, 1f), 22, 7f, 0.2f);
            FindAnyObjectByType<CameraFollow2D>()?.TriggerShake(0.3f, 0.3f);

            if (_inPhase2)
            {
                var cat = SpriteCatalog.Load();
                for (int i = -1; i <= 1; i += 2)
                    BossProjectile2D.Spawn(transform.position + new Vector3(i * 0.8f, 0.55f, 0f), new Vector2(i * 9.5f, 0f), cat?.VfxSandWave, false, 16, gameObject, 1.8f);
            }
            yield return new WaitForSeconds(0.45f);
            _bodyHitbox.Deactivate();
        }

        IEnumerator PatternSandstorm()
        {
            Anim.Play("Telegraph", true);
            GameAudioManager.Instance.PlaySfx(SfxKind.Dash);
            yield return new WaitForSeconds(0.45f);
            var cat = SpriteCatalog.Load();
            if (cat == null || cat.VfxSandTornado == null || cat.VfxSandTornado.Length == 0) yield break;

            float speed = _inPhase2 ? 6.5f : 5.5f;
            SpawnTornado(new Vector3(ArenaMinX + 0.8f, Floor + 1.6f, 0f), speed, cat);
            yield return new WaitForSeconds(0.9f);
            SpawnTornado(new Vector3(ArenaMaxX - 0.8f, Floor + 1.6f, 0f), -speed, cat);
            yield return new WaitForSeconds(0.6f);
        }

        void SpawnTornado(Vector3 pos, float vx, SpriteCatalog cat)
        {
            var proj = BossProjectile2D.Spawn(pos, new Vector2(vx, 0f), cat.VfxSandTornado[0], false, 14, gameObject, 1.35f);
            if (proj == null) return;
            proj.Lifetime = Mathf.Abs((ArenaMaxX - ArenaMinX) / vx) + 0.3f;
            var col = proj.GetComponent<BoxCollider2D>();
            if (col != null) col.size = new Vector2(1.6f, 2.6f);
            var anim = proj.gameObject.AddComponent<AnimatedProp2D>();
            anim.Frames = cat.VfxSandTornado;
            anim.Fps = 12f;
            WorldVfxPool2D.Instance?.SpawnDustPuff(new Vector3(pos.x, Floor, 0f), 3);
        }
    }
}
