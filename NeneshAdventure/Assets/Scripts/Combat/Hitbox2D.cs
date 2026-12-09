using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeneshAdventure.Combat
{
    /// <summary>
    /// Trigger-based 2D attack hitbox ensuring each target is only damaged once per swing.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Hitbox2D : MonoBehaviour
    {
        public LayerMask TargetLayers = ~0;
        public int Damage = 20;
        public Vector2 Knockback = new Vector2(6f, 3f);
        public bool IsParryable = true;

        Collider2D _col;
        GameObject _owner;
        bool _active;
        readonly HashSet<IDamageable> _hitSet = new HashSet<IDamageable>();

        public event Action<DamageResult, Collider2D> OnHit;

        void Awake()
        {
            _col = GetComponent<Collider2D>();
            _col.isTrigger = true;
            _col.enabled = false;
        }

        public void Activate(GameObject owner, int damage, Vector2 knockback, bool parryable, LayerMask targetLayers)
        {
            _owner = owner;
            Damage = damage;
            Knockback = knockback;
            IsParryable = parryable;
            TargetLayers = targetLayers;
            _hitSet.Clear();
            _active = true;
            if (_col != null) _col.enabled = true;
        }

        public void Deactivate()
        {
            _active = false;
            _hitSet.Clear();
            if (_col != null) _col.enabled = false;
        }

        void OnTriggerEnter2D(Collider2D other) => EvaluateHit(other);
        void OnTriggerStay2D(Collider2D other) => EvaluateHit(other);

        void EvaluateHit(Collider2D other)
        {
            if (!_active || other == null) return;
            if (((1 << other.gameObject.layer) & TargetLayers.value) == 0) return;
            if (_owner != null && (other.gameObject == _owner || other.transform.IsChildOf(_owner.transform))) return;

            var dmg = other.GetComponentInParent<IDamageable>();
            if (dmg == null || _hitSet.Contains(dmg)) return;

            _hitSet.Add(dmg);
            float dir = Mathf.Sign(other.transform.position.x - transform.position.x);
            if (Mathf.Approximately(dir, 0f)) dir = 1f;

            var info = new DamageInfo
            {
                Amount = Damage,
                Knockback = new Vector2(Mathf.Abs(Knockback.x) * dir, Knockback.y),
                Origin = transform.position,
                IsParryable = IsParryable,
                Attacker = _owner
            };

            var res = dmg.TakeDamage(info);
            if (res == DamageResult.Parried && _owner != null)
            {
                var responder = _owner.GetComponent<IParryableAttacker>();
                responder?.OnParried(other.gameObject);
            }
            OnHit?.Invoke(res, other);
        }
    }
}
