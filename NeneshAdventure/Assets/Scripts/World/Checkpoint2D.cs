using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.Player;
using NeneshAdventure.UI;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Interactive Campfire Checkpoint (E): 4-frame animated flame, warm glow halo, saves respawn point,
    /// restores full health, and notifies HUD.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Checkpoint2D : MonoBehaviour, IInteractable2D
    {
        public string CheckpointId = "L1_CP1";

        SpriteRenderer _sr;
        SpriteRenderer _glowSr;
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

            if (cat != null && cat.VfxSoftGlow != null)
            {
                var gGo = new GameObject("CampfireGlow", typeof(SpriteRenderer));
                gGo.transform.SetParent(transform, false);
                gGo.transform.localPosition = new Vector3(0f, 0.65f, 0f);
                gGo.transform.localScale = Vector3.one * 2.4f;
                _glowSr = gGo.GetComponent<SpriteRenderer>();
                _glowSr.sprite = cat.VfxSoftGlow;
                _glowSr.color = new Color(1f, 0.68f, 0.28f, 0f);
                Sorting2DHelper.ApplyOrder(_glowSr, Sorting2DHelper.BandInteractables, -1);
            }

            var col = GetComponent<Collider2D>();
            col.isTrigger = true;
        }

        void Update()
        {
            if (!_lit) return;
            if (_frames != null && _frames.Length > 1)
            {
                _animT += Time.deltaTime * 8f;
                _sr.sprite = _frames[Mathf.FloorToInt(_animT) % _frames.Length];
            }
            if (_glowSr != null)
            {
                float s = 2.4f + Mathf.Sin(Time.time * 5.2f) * 0.25f;
                _glowSr.transform.localScale = new Vector3(s, s, 1f);
                _glowSr.color = new Color(1f, 0.68f, 0.28f, 0.42f + 0.10f * Mathf.Sin(Time.time * 7.5f));
            }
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
            WorldVfxPool2D.Instance?.EmitBurst(transform.position + Vector3.up * 0.7f, Palette.BrassGold, 12, 4.2f, 0.16f);

            var ui = FindAnyObjectByType<GameplayUIManager>();
            ui?.ShowToast(LocalizationTable.Get("hud_checkpoint_saved"));
        }
    }
}
