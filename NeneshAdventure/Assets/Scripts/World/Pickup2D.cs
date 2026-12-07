using UnityEngine;
using NeneshAdventure.Core;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Collectible Gold or Resource drop that bobs and magnetically pulls toward Nenesh.
    /// </summary>
    public class Pickup2D : MonoBehaviour
    {
        public ResourceType Type = ResourceType.Gold;
        public int Amount = 5;

        Vector3 _basePos;
        float _age;
        Transform _player;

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

        static Sprite ResolveSprite(ResourceType t)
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
            if (dist < 2.4f)
                _basePos = Vector3.MoveTowards(_basePos, target, Time.deltaTime * 11f);
            if (dist < 0.78f)
            {
                GameSessionState.Instance.AddResource(Type, Amount);
                GameAudioManager.Instance.PlaySfx(SfxKind.Pickup);
                Destroy(gameObject);
            }
        }
    }
}
