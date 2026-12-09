using System.Collections.Generic;
using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;

namespace NeneshAdventure.Enemies
{
    /// <summary>
    /// Projectile for Great Wolf Boss (Wind Claws & Ground Shockwaves) and Archer Arrows.
    /// Golden Parryable projectiles reflect back at enemies when parried!
    /// Maintains an active registry so Victory or Respawn clears lingering projectiles cleanly.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(BoxCollider2D))]
    public class BossProjectile2D : MonoBehaviour
    {
        static readonly List<BossProjectile2D> ActiveList = new List<BossProjectile2D>();

        public Vector2 Velocity;
        public int Damage = 16;
        public bool IsParryable;
        public float Lifetime = 4.0f;

        GameObject _owner;
        SpriteRenderer _sr;
        bool _reflected;

        void OnEnable()
        {
            if (!ActiveList.Contains(this)) ActiveList.Add(this);
        }

        void OnDisable()
        {
            ActiveList.Remove(this);
        }

        public static void ClearAllActive()
        {
            for (int i = ActiveList.Count - 1; i >= 0; i--)
            {
                var p = ActiveList[i];
                if (p != null && p.gameObject != null)
                    Destroy(p.gameObject);
            }
            ActiveList.Clear();
        }

        public static BossProjectile2D Spawn(Vector3 pos, Vector2 vel, Sprite sprite, bool parryable, int damage, GameObject owner, float scale = 1.65f)
        {
            var go = new GameObject(parryable ? "BossWindClaw_Parry" : "BossProjectile");
            go.transform.position = new Vector3(pos.x, pos.y, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandVfx, 2));
            go.transform.localScale = Vector3.one * scale;
            int layer = LayerMask.NameToLayer("EnemyHitbox");
            if (layer >= 0) go.layer = layer;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.flipX = vel.x < 0f;
            Sorting2DHelper.ApplyOrder(sr, Sorting2DHelper.BandVfx, 2);

            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.bodyType = RigidbodyType2D.Kinematic;

            var col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(0.85f, 0.75f);

            var proj = go.AddComponent<BossProjectile2D>();
            proj.Velocity = vel;
            proj.Damage = damage;
            proj.IsParryable = parryable;
            proj._owner = owner;
            proj._sr = sr;
            return proj;
        }

        void Update()
        {
            Lifetime -= Time.deltaTime;
            if (Lifetime <= 0f)
            {
                Destroy(gameObject);
                return;
            }
            transform.position += (Vector3)(Velocity * Time.deltaTime);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other == null) return;

            if (!_reflected)
            {
                int pLayer = LayerMask.NameToLayer("Player");
                if (pLayer >= 0 && other.gameObject.layer != pLayer) return;

                var dmg = other.GetComponentInParent<IDamageable>();
                if (dmg == null) return;

                var res = dmg.TakeDamage(new DamageInfo
                {
                    Amount = Damage,
                    Knockback = new Vector2(Mathf.Sign(Velocity.x) * 6f, 3.5f),
                    Origin = transform.position,
                    IsParryable = IsParryable,
                    Attacker = _owner
                });

                if (res == DamageResult.Parried)
                {
                    _reflected = true;
                    Velocity = -Velocity * 1.45f;
                    if (_sr != null)
                    {
                        _sr.flipX = Velocity.x < 0f;
                        _sr.color = Palette.ComicYellow;
                    }
                    int pHit = LayerMask.NameToLayer("PlayerHitbox");
                    if (pHit >= 0) gameObject.layer = pHit;
                    Lifetime = 3.0f;
                    return;
                }

                if (res != DamageResult.Ignored)
                {
                    SmokeDeathEffect.Spawn(transform.position, 0.7f);
                    Destroy(gameObject);
                }
            }
            else
            {
                int eLayer = LayerMask.NameToLayer("Enemy");
                if (eLayer >= 0 && other.gameObject.layer != eLayer) return;

                var dmg = other.GetComponentInParent<IDamageable>();
                if (dmg == null) return;

                dmg.TakeDamage(new DamageInfo
                {
                    Amount = 38,
                    Knockback = new Vector2(Mathf.Sign(Velocity.x) * 4f, 2f),
                    Origin = transform.position,
                    IsParryable = false,
                    Attacker = gameObject
                });
                SmokeDeathEffect.Spawn(transform.position, 1.1f);
                Destroy(gameObject);
            }
        }
    }
}
