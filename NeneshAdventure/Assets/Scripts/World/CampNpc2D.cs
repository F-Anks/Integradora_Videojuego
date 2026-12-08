using UnityEngine;
using NeneshAdventure.Animation;
using NeneshAdventure.Core;
using NeneshAdventure.Player;
using NeneshAdventure.UI;

namespace NeneshAdventure.World
{
    public enum NpcKind { Blacksmith, Chef }

    /// <summary>
    /// Friendly Camp NPCs (Herrero & Cocinero) placed near safe campfires:
    /// Blacksmith gives combat/parry advice; Chef cooks 1 RawMeat + 1 Coal -> 1 CookedMeat on [E] or gives recipe tip.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(SpriteFrameAnimator2D))]
    public class CampNpc2D : MonoBehaviour, IInteractable2D
    {
        public NpcKind Kind = NpcKind.Blacksmith;

        SpriteFrameAnimator2D _anim;
        Transform _player;
        int _tipIdx;

        public string PromptKey => Kind == NpcKind.Chef ? "prompt_npc_chef" : "prompt_npc_smith";
        public bool CanInteract => true;
        public Transform Transform => transform;

        void Awake()
        {
            _anim = GetComponent<SpriteFrameAnimator2D>();
            var col = GetComponent<Collider2D>();
            col.isTrigger = true;

            var cat = SpriteCatalog.Load();
            if (cat != null)
            {
                var frames = Kind == NpcKind.Chef ? cat.NpcChef : cat.NpcBlacksmith;
                _anim.RegisterClip("Idle", frames, 5f, true);
                _anim.Play("Idle", true);
            }
            Sorting2DHelper.ApplyHierarchyOrder(transform, Sorting2DHelper.BandFauna);
        }

        void Update()
        {
            if (_player == null)
            {
                var pGo = GameObject.FindWithTag("Player");
                if (pGo != null) _player = pGo.transform;
            }
            if (_player != null && _anim != null)
                _anim.SetFacingRight(_player.position.x >= transform.position.x);
        }

        public void Interact(GameObject player)
        {
            var ui = FindAnyObjectByType<GameplayUIManager>();
            if (Kind == NpcKind.Chef)
            {
                if (GameSessionState.Instance.TryCookMeat())
                {
                    GameAudioManager.Instance.PlaySfx(SfxKind.CookSizzle);
                    WorldVfxPool2D.Instance?.EmitBurst(transform.position + Vector3.up * 1.1f, Palette.BrassGold, 10, 3.0f, 0.14f);
                    FloatingText2D.Spawn(transform.position + Vector3.up * 2.1f, LocalizationTable.Get("cook_done_short"), Palette.BrassGold, 5.4f);
                    ui?.ShowNpcDialogue(Kind, "npc_chef_cooked", transform);
                }
                else
                {
                    GameAudioManager.Instance.PlaySfx(SfxKind.UiClick);
                    ui?.ShowNpcDialogue(Kind, "npc_chef_tip", transform);
                }
            }
            else
            {
                GameAudioManager.Instance.PlaySfx(SfxKind.UiClick);
                string key = (_tipIdx % 2 == 0) ? "npc_smith_tip1" : "npc_smith_tip2";
                _tipIdx++;
                ui?.ShowNpcDialogue(Kind, key, transform);
            }
        }
    }
}
