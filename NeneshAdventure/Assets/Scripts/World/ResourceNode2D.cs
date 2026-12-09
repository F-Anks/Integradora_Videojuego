using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.Player;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Harvestable Coal/Gold Ore Vein (Basic Pickaxe) or Wood Log. Press E to gather with particle chips.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ResourceNode2D : MonoBehaviour, IInteractable2D
    {
        public ResourceType YieldType = ResourceType.Coal;
        public int YieldAmount = 2;
        public int HitsRequired = 2;
        public bool IsWood;

        int _hitsLeft;
        SpriteRenderer _sr;

        public string PromptKey => IsWood ? "prompt_chop" : "prompt_mine";
        public bool CanInteract => _hitsLeft > 0;
        public Transform Transform => transform;

        void Awake()
        {
            _hitsLeft = Mathf.Max(1, HitsRequired);
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null) Sorting2DHelper.ApplyOrder(_sr, Sorting2DHelper.BandInteractables, 1);
            var col = GetComponent<Collider2D>();
            col.isTrigger = true;
        }

        public void Interact(GameObject player)
        {
            if (_hitsLeft <= 0) return;
            _hitsLeft--;
            GameAudioManager.Instance.PlaySfx(SfxKind.MineHit);
            Color chipColor = IsWood ? new Color(0.65f, 0.42f, 0.22f, 1f) : (YieldType == ResourceType.Gold ? Palette.BrassGold : new Color(0.55f, 0.62f, 0.72f, 1f));
            WorldVfxPool2D.Instance?.EmitBurst(transform.position + Vector3.up * 0.5f, chipColor, 10, 4.0f, 0.14f);
            SmokeDeathEffect.Spawn(transform.position + Vector3.up * 0.45f, 0.6f);

            if (_hitsLeft <= 0)
            {
                Pickup2D.Spawn(transform.position + Vector3.up * 0.75f, YieldType, YieldAmount);
                if (_sr != null) _sr.color = new Color(0.42f, 0.42f, 0.46f, 0.35f);
            }
            else if (_sr != null)
            {
                _sr.color = new Color(0.88f, 0.88f, 0.75f, 1f);
            }
        }
    }
}
