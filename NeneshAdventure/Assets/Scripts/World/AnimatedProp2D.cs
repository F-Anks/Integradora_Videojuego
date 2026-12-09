using UnityEngine;
using NeneshAdventure.Core;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Lightweight cyclic sprite animator + optional glowing halo pulse for torches, campfires, and lanterns.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class AnimatedProp2D : MonoBehaviour
    {
        public Sprite[] Frames;
        public float Fps = 7f;
        public SpriteRenderer GlowRenderer;
        public Color GlowBaseColor = new Color(1f, 0.78f, 0.35f, 0.42f);
        public float GlowPulseSpeed = 4.5f;

        SpriteRenderer _sr;
        float _timer;
        int _idx;

        void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (Frames != null && Frames.Length > 0 && _sr != null)
                _sr.sprite = Frames[0];
        }

        void Update()
        {
            if (Frames != null && Frames.Length > 1 && _sr != null)
            {
                _timer += Time.deltaTime * Fps;
                if (_timer >= 1f)
                {
                    int adv = Mathf.FloorToInt(_timer);
                    _timer -= adv;
                    _idx = (_idx + adv) % Frames.Length;
                    _sr.sprite = Frames[_idx];
                }
            }

            if (GlowRenderer != null)
            {
                float s = 1f + Mathf.Sin(Time.time * GlowPulseSpeed + transform.position.x) * 0.08f;
                GlowRenderer.transform.localScale = new Vector3(s, s, 1f);
                var c = GlowBaseColor;
                c.a = GlowBaseColor.a * (0.85f + 0.15f * Mathf.Sin(Time.time * GlowPulseSpeed * 1.4f));
                GlowRenderer.color = c;
            }
        }
    }
}
