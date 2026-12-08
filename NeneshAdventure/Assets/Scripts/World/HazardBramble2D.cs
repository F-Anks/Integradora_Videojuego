using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Player;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Thorny bramble / stalagmite pit hazard. Deals environmental damage (cannot be shield-blocked)
    /// and returns Nenesh to a safe ledge before the gap so pits never softlock the player.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class HazardBramble2D : MonoBehaviour
    {
        public int Damage = 15;
        public Vector3 SafeRespawnPoint;

        void Awake()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
        }

        void OnTriggerEnter2D(Collider2D other) => TryHurt(other);
        void OnTriggerStay2D(Collider2D other) => TryHurt(other);

        void TryHurt(Collider2D other)
        {
            if (other == null || !other.CompareTag("Player")) return;
            var hp = other.GetComponent<HealthComponent>();
            if (hp == null || hp.IsDead || hp.IsInvulnerable) return;

            hp.TakeEnvironmentalDamage(Damage, new Vector2(0f, 3.5f));
            WorldVfxPool2D.Instance?.SpawnDustPuff(other.transform.position, 3);

            if (!hp.IsDead)
            {
                var ctrl = other.GetComponent<NeneshController2D>();
                if (ctrl != null) ctrl.TeleportTo(SafeRespawnPoint);
                var cam = FindAnyObjectByType<CameraFollow2D>();
                cam?.TriggerShake(0.14f, 0.12f);
            }
        }
    }
}
