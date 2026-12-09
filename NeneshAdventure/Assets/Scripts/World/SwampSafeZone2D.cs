using UnityEngine;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Trigger volume marking dry stone, safe village ground, or cavern rock inside Level 2 (El Pantano)
    /// where Nenesh never sinks into the mud.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class SwampSafeZone2D : MonoBehaviour
    {
        void Awake()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other != null && other.CompareTag("Player"))
                other.GetComponent<SwampSinkStatus2D>()?.NotifySafeZoneEnter();
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (other != null && other.CompareTag("Player"))
                other.GetComponent<SwampSinkStatus2D>()?.NotifySafeZoneExit();
        }
    }
}
