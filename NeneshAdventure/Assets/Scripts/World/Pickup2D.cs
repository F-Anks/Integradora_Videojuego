using UnityEngine;
using NeneshAdventure.Core;
using NeneshAdventure.UI;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Collectible Gold or Resource drop that bobs, emits a sparkle burst, shows +N text, and pulls magnetically toward Nenesh.
    /// </summary>
    public class Pickup2D : MonoBehaviour
    {
        public ResourceType Type = ResourceType.Gold;
        public int Amount = 5;

        [SerializeField] Vector3 _basePos;
        float _age;
        Transform _player;

        void Awake()
        {
            // Pre-placed scene pickups: never teleport to (0,0) when Play Mode deserializes.
            if (_basePos.sqrMagnitude < 0.0001f) _basePos = transform.position;
        }

        public static Pickup2D Spawn(Vector3 worldPos, ResourceType type, int amount)
        {
            var go = new GameObject($"Pickup_{type}");
            go.transform.position = new Vector3(worldPos.x, worldPos.y, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandPickups));
            go.transform.localScale = Vector3.one * 0.95f;

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ResolveSprite(type);
            Sorting2DHelper.ApplyOrder(sr, Sorting2DHelper.BandPickups);

            var p = go.AddComponent<Pickup2D>();
            p.Type = type;
            p.Amount = amount;
            p._basePos = go.transform.position;
            return p;
        }

        public static Sprite ResolveSprite(ResourceType t)
        {
            var cat = SpriteCatalog.Load();
            if (cat == null) return null;
            return t switch
            {
                ResourceType.Gold => cat.IconGold,
                ResourceType.Wood => cat.IconWood,
                ResourceType.Coal => cat.IconCoal,
                ResourceType.Stone => cat.IconStone,
                ResourceType.Rope => cat.IconRope,
                ResourceType.Flint => cat.IconFlint,
                ResourceType.Leather => cat.IconLeather,
                ResourceType.RawMeat => cat.IconRawMeat,
                ResourceType.CookedMeat => cat.IconCookedMeat,
                ResourceType.Potion => cat.IconPotion,
                _ => cat.IconGold
            };
        }

        void Update()
        {
            _age += Time.deltaTime;
            float bob = Mathf.Sin(_age * 5f) * 0.12f;
            transform.position = new Vector3(_basePos.x, _basePos.y + bob, _basePos.z);

            if (_player == null)
            {
                var pGo = GameObject.FindWithTag("Player");
                if (pGo != null) _player = pGo.transform;
            }
            if (_player == null || _age < 0.22f) return;

            Vector3 target = _player.position + Vector3.up * 0.65f;
            float dist = Vector2.Distance(transform.position, target);
            if (dist < 2.6f)
                _basePos = Vector3.MoveTowards(_basePos, target, Time.deltaTime * 11.5f);
            if (dist < 0.78f)
            {
                GameSessionState.Instance.AddResource(Type, Amount);
                GameAudioManager.Instance.PlaySfx(SfxKind.Pickup);
                Color col = Type == ResourceType.Gold ? Palette.BrassGold : Palette.UiCream;
                WorldVfxPool2D.Instance?.EmitBurst(transform.position, col, 8, 3.2f, 0.13f);
                string resName = Type switch
                {
                    ResourceType.Gold => LocalizationTable.Get("res_gold"),
                    ResourceType.Wood => LocalizationTable.Get("res_wood"),
                    ResourceType.Coal => LocalizationTable.Get("res_coal"),
                    ResourceType.Stone => LocalizationTable.Get("res_stone"),
                    ResourceType.Rope => LocalizationTable.Get("res_rope"),
                    ResourceType.Flint => LocalizationTable.Get("res_flint"),
                    ResourceType.Leather => LocalizationTable.Get("res_leather"),
                    ResourceType.RawMeat => LocalizationTable.Get("res_rawmeat"),
                    ResourceType.CookedMeat => LocalizationTable.Get("res_cookedmeat"),
                    ResourceType.Potion => LocalizationTable.Get("res_potion"),
                    _ => ""
                };
                FloatingText2D.Spawn(transform.position + Vector3.up * 0.55f, $"+{Amount} {resName}", col, 4.6f);
                Destroy(gameObject);
            }
        }
    }
}
