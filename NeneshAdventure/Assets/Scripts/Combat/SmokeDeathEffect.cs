using System.Collections;
using UnityEngine;
using NeneshAdventure.Core;

namespace NeneshAdventure.Combat
{
    /// <summary>
    /// No-blood rule: defeated characters vanish in an 8-bit stylized smoke puff.
    /// </summary>
    public class SmokeDeathEffect : MonoBehaviour
    {
        public static void Spawn(Vector3 worldPos, float scale = 1.5f)
        {
            var go = new GameObject("SmokePuffVfx");
            go.transform.position = new Vector3(worldPos.x, worldPos.y, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandVfx, 2));
            go.transform.localScale = Vector3.one * scale;
            var fx = go.AddComponent<SmokeDeathEffect>();
            fx.StartCoroutine(fx.AnimateRoutine());
        }

        IEnumerator AnimateRoutine()
        {
            var sr = gameObject.AddComponent<SpriteRenderer>();
            Sorting2DHelper.ApplyOrder(sr, Sorting2DHelper.BandVfx, 2);

            var cat = SpriteCatalog.Load();
            Sprite[] frames = cat != null ? cat.VfxSmoke : null;

            if (frames != null && frames.Length > 0)
            {
                for (int i = 0; i < frames.Length; i++)
                {
                    sr.sprite = frames[i];
                    sr.color = new Color(1f, 1f, 1f, 1f - i * 0.22f);
                    transform.localScale *= 1.12f;
                    yield return new WaitForSeconds(0.09f);
                }
            }
            else
            {
                yield return new WaitForSeconds(0.22f);
            }

            Destroy(gameObject);
        }
    }
}
