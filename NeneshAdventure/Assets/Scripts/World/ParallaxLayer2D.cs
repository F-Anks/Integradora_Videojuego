using UnityEngine;

namespace NeneshAdventure.World
{
    /// <summary>
    /// 2D horizontal/vertical parallax layer preserving fixed URP-safe Z depth.
    /// Supports both distant background (FactorX > 0) and foreground silhouettes (FactorX < 0).
    /// </summary>
    public class ParallaxLayer2D : MonoBehaviour
    {
        [Range(-0.35f, 1f)] public float FactorX = 0.4f;
        [Range(0f, 0.4f)] public float FactorY = 0.05f;

        Transform _cam;
        Vector3 _origin;
        Vector3 _camOrigin;

        void Start()
        {
            _origin = transform.position;
            if (Camera.main != null)
            {
                _cam = Camera.main.transform;
                _camOrigin = _cam.position;
            }
        }

        void LateUpdate()
        {
            if (_cam == null)
            {
                if (Camera.main == null) return;
                _cam = Camera.main.transform;
                _camOrigin = _cam.position;
            }

            Vector3 delta = _cam.position - _camOrigin;
            transform.position = new Vector3(
                _origin.x + delta.x * FactorX,
                _origin.y + delta.y * FactorY,
                _origin.z
            );
        }
    }
}
