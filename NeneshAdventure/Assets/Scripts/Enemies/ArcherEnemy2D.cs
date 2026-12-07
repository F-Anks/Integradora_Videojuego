using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Forest Archer (Arquero): holds high ground or clearings, aims with (!),
    /// and fires parryable arrows (reflectable back at him with C!).
    /// Drops Gold + Flint.
    /// </summary>
    public class ArcherEnemy2D : EnemyBase2D
    {
        enum State { Patrol, Aim, Shoot, Cooldown, Stagger }
        State _state = State.Patrol;
        float _timer;

        protected override void Awake()
        {
            base.Awake();
            Health.InitializeHealth(50);
            PatrolHalfWidth = 1.8f;
            MoveSpeed = 2.4f;
            DetectRange = 13.5f;
            AttackRange = 12.0f;
            GoldDrop = 14;
            BonusDropType = ResourceType.Flint;
            BonusDropAmount = 2;
        }

        protected override void RegisterAnimations()
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return;
            Anim.RegisterClip("Idle", cat.ArcherIdle, 5f, true);
            Anim.RegisterClip("Walk", cat.ArcherWalk, 7f, true);
            Anim.RegisterClip("Aim", cat.ArcherAim, 6f, false);
            Anim.RegisterClip("Shoot", cat.ArcherShoot, 10f, false);
            Anim.RegisterClip("Stagger", cat.ArcherStagger, 6f, false);
            Anim.Play("Idle", true);
        }

        void Update()
        {
            if (Health.IsDead) return;
            if (AttackCooldownTimer > 0f) AttackCooldownTimer -= Time.deltaTime;

            if (StaggerTimer > 0f)
            {
                StaggerTimer -= Time.deltaTime;
                _state = State.Stagger;
                if (ExclaimSr != null) ExclaimSr.enabled = false;
                Anim.Play("Stagger");
                Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                if (StaggerTimer <= 0f) _state = State.Cooldown;
                return;
            }

            float dist = DistanceToPlayer();
            switch (_state)
            {
                case State.Patrol:
                    PatrolHorizontally();
                    Anim.Play("Walk");
                    if (dist <= DetectRange && AttackCooldownTimer <= 0f)
                    {
                        FacePlayer();
                        _state = State.Aim;
                        _timer = 0.62f;
                        Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                        if (ExclaimSr != null) ExclaimSr.enabled = true;
                        Anim.Play("Aim", true);
                    }
                    break;

                case State.Aim:
                    FacePlayer();
                    Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        if (ExclaimSr != null) ExclaimSr.enabled = false;
                        FireArrow();
                        _state = State.Shoot;
                        _timer = 0.24f;
                        Anim.Play("Shoot", true);
                    }
                    break;

                case State.Shoot:
                    Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        AttackCooldownTimer = 1.65f;
                        _state = State.Cooldown;
                        _timer = 0.45f;
                    }
                    break;

                case State.Cooldown:
                    FacePlayer();
                    Rb.linearVelocity = new Vector2(0f, Rb.linearVelocity.y);
                    Anim.Play("Idle");
                    _timer -= Time.deltaTime;
                    if (_timer <= 0f)
                    {
                        if (dist > DetectRange * 1.2f) _state = State.Patrol;
                        else if (AttackCooldownTimer <= 0f)
                        {
                            _state = State.Aim;
                            _timer = 0.62f;
                            if (ExclaimSr != null) ExclaimSr.enabled = true;
                            Anim.Play("Aim", true);
                        }
                    }
                    break;
            }
        }

        void FireArrow()
        {
            var cat = SpriteCatalog.Load();
            Sprite arrowSp = cat != null ? cat.ProjArrow : null;
            Vector3 spawnPos = transform.position + new Vector3(Facing * 0.9f, 1.05f, 0f);
            Vector2 dir = new Vector2(Facing, 0f);
            if (PlayerTransform != null)
            {
                Vector2 toPlayer = (Vector2)(PlayerTransform.position + Vector3.up * 0.95f - spawnPos);
                float absX = Mathf.Max(0.5f, Mathf.Abs(toPlayer.x));
                float slope = Mathf.Clamp(toPlayer.y / absX, -0.55f, 0.35f);
                dir = new Vector2(Facing, slope).normalized;
            }
            var proj = BossProjectile2D.Spawn(spawnPos, dir * 11.5f, arrowSp, true, 12, gameObject, 1.25f);
            if (proj != null)
            {
                float angle = Mathf.Atan2(dir.y, Mathf.Abs(dir.x)) * Mathf.Rad2Deg;
                proj.transform.rotation = Quaternion.Euler(0f, 0f, dir.x >= 0f ? angle : -angle);
            }
            GameAudioManager.Instance.PlaySfx(SfxKind.ArrowShoot);
        }
    }
}
