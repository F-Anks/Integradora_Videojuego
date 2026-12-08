using UnityEngine;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Gentle autonomous wind sway and foliage breathing on trees, bushes, and foreground ferns.
    /// </summary>
    public class WindSway2D : MonoBehaviour
    {
        public float AngleAmplitude = 1.6f;
        public float Frequency = 1.15f;
        public float PhaseOffset;
        public float ScalePulse = 0.015f;

        Vector3 _baseScale;
        Quaternion _baseRot;
        bool _init;

        void Awake()
        {
            _baseScale = transform.localScale;
            _baseRot = transform.localRotation;
            _init = true;
        }

        void Update()
        {
            if (!_init) return;
            float s = Mathf.Sin(Time.time * Frequency + PhaseOffset);
            float c = Mathf.Cos(Time.time * (Frequency * 0.72f) + PhaseOffset);
            transform.localRotation = _baseRot * Quaternion.Euler(0f, 0f, s * AngleAmplitude);
            transform.localScale = new Vector3(
                _baseScale.x * (1f + c * ScalePulse * 0.5f),
                _baseScale.y * (1f + s * ScalePulse),
                _baseScale.z
            );
        }
    }
}
