using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.Player;
using NeneshAdventure.UI;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Interactive Campfire Checkpoint (E): saves respawn point, restores full health, and notifies HUD.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Checkpoint2D : MonoBehaviour, IInteractable2D
    {
        public string CheckpointId = "L1_CP1";

        SpriteRenderer _sr;
        Sprite[] _frames;
        bool _lit;
        float _animT;

        public string PromptKey => "prompt_checkpoint";
        public bool CanInteract => true;
        public Transform Transform => transform;

        void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (_sr == null) _sr = gameObject.AddComponent<SpriteRenderer>();
            var cat = SpriteCatalog.Load();
            if (cat != null) _frames = cat.PropCampfire;
            if (_frames != null && _frames.Length > 0) _sr.sprite = _frames[0];
            _sr.color = new Color(0.62f, 0.64f, 0.72f, 1f);
            Sorting2DHelper.ApplyOrder(_sr, Sorting2DHelper.BandInteractables);

            var col = GetComponent<Collider2D>();
            col.isTrigger = true;
        }

        void Update()
        {
            if (!_lit || _frames == null || _frames.Length <= 1) return;
            _animT += Time.deltaTime * 7f;
            _sr.sprite = _frames[Mathf.FloorToInt(_animT) % _frames.Length];
        }

        public void Interact(GameObject player)
        {
            _lit = true;
            if (_sr != null) _sr.color = Color.white;
            GameSessionState.Instance.SetCheckpoint(CheckpointId, transform.position + Vector3.up * 0.25f);
            var hp = player.GetComponent<HealthComponent>();
            if (hp != null) hp.InitializeHealth(hp.MaxHealth);
            GameAudioManager.Instance.PlaySfx(SfxKind.Checkpoint);
            SmokeDeathEffect.Spawn(transform.position + Vector3.up * 0.75f, 0.9f);

            var ui = FindAnyObjectByType<GameplayUIManager>();
            ui?.ShowToast(LocalizationTable.Get("hud_checkpoint_saved"));
        }
    }
}
