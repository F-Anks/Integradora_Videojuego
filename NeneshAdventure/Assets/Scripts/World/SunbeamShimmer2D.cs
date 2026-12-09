using UnityEngine;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Autonomous alpha shimmer and gentle drift on canopy sunbeam shafts.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SunbeamShimmer2D : MonoBehaviour
    {
        public float MinAlpha = 0.34f;
        public float MaxAlpha = 0.74f;
        public float Speed = 0.85f;
        public float PhaseOffset;

        SpriteRenderer _sr;
        Vector3 _basePos;

        void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _basePos = transform.localPosition;
        }

        void Update()
        {
            if (_sr == null) return;
            float t = (Mathf.Sin(Time.time * Speed + PhaseOffset) + 1f) * 0.5f;
            var col = _sr.color;
            col.a = Mathf.Lerp(MinAlpha, MaxAlpha, t);
            _sr.color = col;
            transform.localPosition = _basePos + new Vector3(Mathf.Sin(Time.time * 0.45f + PhaseOffset) * 0.35f, 0f, 0f);
        }
    }
}
