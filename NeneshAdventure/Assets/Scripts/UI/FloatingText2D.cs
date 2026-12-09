using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;
using NeneshAdventure.Core;

namespace NeneshAdventure.UI
{
    /// <summary>
    /// Pooled world-space floating text popups for damage numbers, +Gold, +HP heals, and ¡PARRY! callouts.
    /// </summary>
    public class FloatingText2D : MonoBehaviour
    {
        static FloatingText2D _mgr;

        class Entry
        {
            public GameObject Go;
            public TextMeshPro Tmp;
            public float Age;
            public float Duration;
            public Color BaseColor;
            public Vector3 Vel;
        }

        ObjectPool<Entry> _pool;
        readonly List<Entry> _active = new List<Entry>();

        static FloatingText2D EnsureManager()
        {
            if (_mgr == null)
            {
                _mgr = FindAnyObjectByType<FloatingText2D>();
                if (_mgr == null)
                {
                    var go = new GameObject("FloatingText2DManager");
                    _mgr = go.AddComponent<FloatingText2D>();
                }
            }
            return _mgr;
        }

        void Awake()
        {
            if (_mgr != null && _mgr != this)
            {
                Destroy(gameObject);
                return;
            }
            _mgr = this;
            _pool = new ObjectPool<Entry>(
                createFunc: () =>
                {
                    var go = new GameObject("FloatTxt", typeof(TextMeshPro));
                    go.transform.SetParent(transform, false);
                    var tmp = go.GetComponent<TextMeshPro>();
                    tmp.alignment = TextAlignmentOptions.Center;
                    tmp.fontStyle = FontStyles.Bold;
                    tmp.sortingOrder = Sorting2DHelper.BandForeground * 20 + 10;
                    go.SetActive(false);
                    return new Entry { Go = go, Tmp = tmp };
                },
                actionOnGet: e => e.Go.SetActive(true),
                actionOnRelease: e => e.Go.SetActive(false),
                defaultCapacity: 16,
                maxSize: 48
            );
        }

        public static void Spawn(Vector3 worldPos, string text, Color color, float fontSize = 5.5f)
        {
            if (!Application.isPlaying) return;
            var mgr = EnsureManager();
            var e = mgr._pool.Get();
            e.Tmp.text = text;
            e.Tmp.fontSize = fontSize;
            e.BaseColor = color;
            e.Tmp.color = color;
            e.Go.transform.position = new Vector3(worldPos.x, worldPos.y, Sorting2DHelper.OrderToZ(Sorting2DHelper.BandForeground, 8));
            e.Go.transform.localScale = Vector3.one * 0.7f;
            e.Age = 0f;
            e.Duration = 0.78f;
            e.Vel = new Vector3(Random.Range(-0.4f, 0.4f), 1.45f, 0f);
            mgr._active.Add(e);
        }

        void Update()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                var e = _active[i];
                e.Age += Time.deltaTime;
                if (e.Age >= e.Duration)
                {
                    _pool.Release(e);
                    _active.RemoveAt(i);
                    continue;
                }
                float u = Mathf.Clamp01(e.Age / e.Duration);
                e.Go.transform.position += e.Vel * Time.deltaTime;
                e.Vel.y = Mathf.Lerp(1.45f, 0.25f, u);
                float pop = u < 0.18f ? Mathf.Lerp(0.7f, 1.15f, u / 0.18f) : Mathf.Lerp(1.15f, 0.95f, (u - 0.18f) / 0.82f);
                e.Go.transform.localScale = Vector3.one * pop;
                var c = e.BaseColor;
                c.a = u < 0.65f ? 1f : 1f - (u - 0.65f) / 0.35f;
                e.Tmp.color = c;
            }
        }
    }
}
