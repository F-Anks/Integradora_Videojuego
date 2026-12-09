using UnityEngine;
using NeneshAdventure.Core;
using NeneshAdventure.Player;
using NeneshAdventure.UI;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Interactive Forest Cave Entrance/Exit (E): moves Nenesh between the Forest clearing
    /// and the subterranean Cave pocket (Skeletons + Coal/Gold veins), snaps camera cleanly,
    /// switches ambient music/particles, and displays the zone banner.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CavePortal2D : MonoBehaviour, IInteractable2D
    {
        public Vector3 DestinationPosition;
        public bool EntersCave = true;
        public Vector4 DestinationCamBounds = new Vector4(242f, 276f, 3.55f, 8.2f);
        public string ReturnMusicTag = "forest";
        public string CaveBannerKey = "banner_cave";
        public string ReturnBannerKey = "banner_level1";
        public bool ReturnToSwampAtmosphere;
        public bool ReturnToDesertAtmosphere;
        public bool ReturnToSnowAtmosphere;
        public bool ReturnToVolcanoAtmosphere;
        public string ExitPromptKey = "";

        public string PromptKey => EntersCave ? "prompt_cave_enter" : !string.IsNullOrEmpty(ExitPromptKey) ? ExitPromptKey : (ReturnToSwampAtmosphere ? "prompt_swamp_cave_exit" : "prompt_cave_exit");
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
            player.GetComponent<SwampSinkStatus2D>()?.ResetSinkState();

            var cam = FindAnyObjectByType<CameraFollow2D>();
            if (cam != null)
            {
                cam.UnlockArena();
                cam.SetBounds(DestinationCamBounds.x, DestinationCamBounds.y, DestinationCamBounds.z, DestinationCamBounds.w);
                cam.SnapToTarget();
            }

            if (EntersCave)
                WorldVfxPool2D.Instance?.SetBiomeAtmosphere(BiomeVfxMode.Cave);
            else
                WorldVfxPool2D.Instance?.SetBiomeAtmosphere(ReturnToVolcanoAtmosphere ? BiomeVfxMode.Volcano : ReturnToSnowAtmosphere ? BiomeVfxMode.Snow : ReturnToDesertAtmosphere ? BiomeVfxMode.Desert : ReturnToSwampAtmosphere ? BiomeVfxMode.Swamp : BiomeVfxMode.Forest);

            GameAudioManager.Instance.PlayMusic(EntersCave ? "cave" : ReturnMusicTag);

            var ui = FindAnyObjectByType<GameplayUIManager>();
            ui?.ShowZoneBanner(LocalizationTable.Get(EntersCave ? CaveBannerKey : ReturnBannerKey));

            GameAudioManager.Instance.PlaySfx(SfxKind.UiClick);
        }
    }
}
