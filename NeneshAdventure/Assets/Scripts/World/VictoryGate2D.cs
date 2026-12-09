using UnityEngine;
using NeneshAdventure.Core;
using NeneshAdventure.Player;

namespace NeneshAdventure.World
{
    /// <summary>
    /// End-of-level Victory signpost / gate leading to Safe Village 1.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class VictoryGate2D : MonoBehaviour, IInteractable2D
    {
        public string CustomPromptKey = "prompt_victory";
        public string PromptKey => string.IsNullOrEmpty(CustomPromptKey) ? "prompt_victory" : CustomPromptKey;
        public bool CanInteract => true;
        public Transform Transform => transform;

        void Awake()
        {
            var col = GetComponent<Collider2D>();
            col.isTrigger = true;
            Sorting2DHelper.ApplyHierarchyOrder(transform, Sorting2DHelper.BandInteractables);
        }

        public void Interact(GameObject player)
        {
            var mgr = FindAnyObjectByType<L1LevelManager>();
            mgr?.TriggerVictory();
        }
    }
}
