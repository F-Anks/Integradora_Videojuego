using UnityEngine;
using NeneshAdventure.Core;
using NeneshAdventure.Player;
using NeneshAdventure.UI;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Interactive Forest Cave Entrance/Exit (E): moves Nenesh between the Forest clearing
    /// and the subterranean Cave pocket (Skeletons + Coal/Gold veins), updating camera bounds & zone banner.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CavePortal2D : MonoBehaviour, IInteractable2D
    {
        public Vector3 DestinationPosition;
        public bool EntersCave = true;
        public Vector4 DestinationCamBounds = new Vector4(238f, 278f, 1.5f, 9f);

        public string PromptKey => EntersCave ? "prompt_cave_enter" : "prompt_cave_exit";
        public bool CanInteract => true;
        public Transform Transform => transform;

        void Awake()
        {
            var col = GetComponent<Collider2D>();
            col.isTrigger = true;
            Sorting2DHelper.ApplyHierarchyOrder(transform, Sorting2DHelper.BandProps);
        }

        public void Interact(GameObject player)
        {
            var ctrl = player.GetComponent<NeneshController2D>();
            if (ctrl != null) ctrl.TeleportTo(DestinationPosition);

            var cam = FindAnyObjectByType<CameraFollow2D>();
            if (cam != null)
            {
                cam.UnlockArena();
                cam.SetBounds(DestinationCamBounds.x, DestinationCamBounds.y, DestinationCamBounds.z, DestinationCamBounds.w);
            }

            var ui = FindAnyObjectByType<GameplayUIManager>();
            ui?.ShowZoneBanner(LocalizationTable.Get(EntersCave ? "banner_cave" : "banner_level1"));

            GameAudioManager.Instance.PlaySfx(SfxKind.UiClick);
        }
    }
}
