using UnityEngine;
using NeneshAdventure.Animation;
using NeneshAdventure.Core;
using NeneshAdventure.Player;
using NeneshAdventure.UI;

namespace NeneshAdventure.World
{
    public enum NpcKind { Blacksmith, Chef, Merchant }

    /// <summary>
    /// Friendly Camp & Safe Village NPCs (Herrero, Cocinero, Mercader):
    /// Blacksmith gives combat tips OR forges upgrades when EnableVillageForge is true;
    /// Chef roasts 1 RawMeat + 1 Coal -> 1 CookedMeat; Merchant sells Potions for 20 Gold.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(SpriteFrameAnimator2D))]
    public class CampNpc2D : MonoBehaviour, IInteractable2D
    {
        public NpcKind Kind = NpcKind.Blacksmith;
        public bool EnableVillageForge;

        SpriteFrameAnimator2D _anim;
        Transform _player;
        int _tipIdx;

        public string PromptKey => Kind switch
        {
            NpcKind.Chef => "prompt_npc_chef",
            NpcKind.Merchant => "prompt_npc_merchant",
            _ => EnableVillageForge ? "prompt_npc_smith_forge" : "prompt_npc_smith"
        };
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
                Sprite[] frames = Kind switch
                {
                    NpcKind.Chef => cat.NpcChef,
                    NpcKind.Merchant => cat.NpcMerchant,
                    _ => cat.NpcBlacksmith
                };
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
            // The Blacksmith is drawn working at his forge (forge + anvil are part of the sprite), so he never flips.
            if (_player != null && _anim != null && Kind != NpcKind.Blacksmith)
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
            else if (Kind == NpcKind.Merchant)
            {
                if (GameSessionState.Instance.TryBuyPotion())
                {
                    GameAudioManager.Instance.PlaySfx(SfxKind.CoinBuy);
                    WorldVfxPool2D.Instance?.EmitBurst(transform.position + Vector3.up * 1.1f, Palette.BrassGold, 12, 3.2f, 0.14f);
                    FloatingText2D.Spawn(transform.position + Vector3.up * 2.1f, LocalizationTable.Get("buy_done_short"), Palette.BrassGold, 5.4f);
                    ui?.ShowNpcDialogue(Kind, "npc_merchant_bought", transform);
                }
                else
                {
                    GameAudioManager.Instance.PlaySfx(SfxKind.UiClick);
                    ui?.ShowNpcDialogue(Kind, "npc_merchant_tip", transform);
                }
            }
            else if (EnableVillageForge)
            {
                if (GameSessionState.Instance.TryForgeNextUpgrade(out string dlgKey, out string shortKey))
                {
                    GameAudioManager.Instance.PlaySfx(SfxKind.ForgeUpgrade);
                    WorldVfxPool2D.Instance?.EmitBurst(transform.position + Vector3.up * 1.15f, Palette.ComicYellow, 16, 4.4f, 0.16f);
                    FloatingText2D.Spawn(transform.position + Vector3.up * 2.2f, LocalizationTable.Get(shortKey), Palette.ComicYellow, 5.8f);
                    ui?.ShowNpcDialogue(Kind, dlgKey, transform);
                }
                else
                {
                    GameAudioManager.Instance.PlaySfx(SfxKind.UiClick);
                    ui?.ShowNpcDialogue(Kind, dlgKey, transform);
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
