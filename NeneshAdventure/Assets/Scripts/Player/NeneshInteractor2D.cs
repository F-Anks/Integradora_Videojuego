using System;
using UnityEngine;

namespace NeneshAdventure.Player
{
    public interface IInteractable2D
    {
        string PromptKey { get; }
        bool CanInteract { get; }
        Transform Transform { get; }
        void Interact(GameObject player);
    }

    /// <summary>
    /// Finds the closest IInteractable2D within range and triggers it when pressing E.
    /// </summary>
    public class NeneshInteractor2D : MonoBehaviour
    {
        public float Radius = 2.0f;
        public event Action<IInteractable2D> OnFocusedChanged;

        NeneshInputReader _input;
        IInteractable2D _current;
        readonly Collider2D[] _hits = new Collider2D[16];

        public IInteractable2D CurrentFocused => _current;

        void Awake()
        {
            _input = GetComponent<NeneshInputReader>();
        }

        void Update()
        {
            UpdateFocus();
            if (_input != null && _input.InteractPressed && _current != null && _current.CanInteract)
            {
                _current.Interact(gameObject);
                UpdateFocus();
            }
        }

        void UpdateFocus()
        {
            int layer = LayerMask.NameToLayer("Interactable");
            int mask = layer >= 0 ? (1 << layer) : ~0;
            var filter = new ContactFilter2D { useTriggers = true, useLayerMask = true, layerMask = mask };
            int count = Physics2D.OverlapCircle((Vector2)transform.position + Vector2.up * 0.6f, Radius, filter, _hits);

            IInteractable2D best = null;
            float bestDist = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                var c = _hits[i];
                if (c == null) continue;
                var interactable = c.GetComponentInParent<IInteractable2D>();
                if (interactable == null || !interactable.CanInteract) continue;
                float d = ((Vector2)interactable.Transform.position - (Vector2)transform.position).sqrMagnitude;
                if (d < bestDist)
                {
                    bestDist = d;
                    best = interactable;
                }
            }

            if (!ReferenceEquals(best, _current))
            {
                _current = best;
                OnFocusedChanged?.Invoke(_current);
            }
        }
    }
}
