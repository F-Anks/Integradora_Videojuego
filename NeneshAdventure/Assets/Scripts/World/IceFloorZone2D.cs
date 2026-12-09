using UnityEngine;
using NeneshAdventure.Player;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Level 4: frozen-lake / ice-sheet stretch. While Nenesh is inside, ground acceleration drops
    /// a lot, so she slides and needs to plan her stops (jumping and dashing still work normally).
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class IceFloorZone2D : MonoBehaviour
    {
        [Range(0.03f, 1f)] public float Traction = 0.12f;
        NeneshController2D _player;

        void Awake() { GetComponent<BoxCollider2D>().isTrigger = true; }

        void OnTriggerEnter2D(Collider2D other)
        {
            var ctrl = other.GetComponentInParent<NeneshController2D>();
            if (ctrl == null || other.gameObject != ctrl.gameObject) return;
            _player = ctrl;
            ctrl.ExternalTraction = Traction;
        }

        void OnTriggerExit2D(Collider2D other)
        {
            var ctrl = other.GetComponentInParent<NeneshController2D>();
            if (ctrl == null || other.gameObject != ctrl.gameObject) return;
            ctrl.ExternalTraction = 1f;
            _player = null;
        }

        void OnDisable()
        {
            if (_player != null) _player.ExternalTraction = 1f;
        }
    }
}
