using UnityEngine;
using NeneshAdventure.Core;

namespace NeneshAdventure.World
{
    /// <summary>
    /// URP Forward+ safe 2D orthographic camera controller with look-ahead, zone clamps,
    /// camera shake, and Boss Arena lock/zoom.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFollow2D : MonoBehaviour
    {
        public Transform Target;
        public Vector2 Offset = new Vector2(1.5f, 1.8f);
        public float SmoothTime = 0.14f;
        public float DefaultOrthoSize = 6.2f;

        [Header("Clamp Bounds")]
        public float MinX = 6f;
        public float MaxX = 200f;
        public float MinY = 1.5f;
        public float MaxY = 12f;

        Camera _cam;
        Vector3 _vel;
        float _shakeTimer;
        float _shakeIntensity;
        bool _lockedToArena;
        Vector2 _arenaCenter;
        float _targetOrthoSize;

        void Awake()
        {
            _cam = GetComponent<Camera>();
            Sorting2DHelper.ConfigureOrthographicCamera(_cam);
            _targetOrthoSize = DefaultOrthoSize;
            _cam.orthographicSize = DefaultOrthoSize;
        }

        public void SetBounds(float minX, float maxX, float minY, float maxY)
        {
            MinX = minX;
            MaxX = maxX;
            MinY = minY;
            MaxY = maxY;
        }

        public void LockToArena(Vector2 center, float orthoSize = 7.4f)
        {
            _lockedToArena = true;
            _arenaCenter = center;
            _targetOrthoSize = orthoSize;
        }

        public void UnlockArena()
        {
            _lockedToArena = false;
            _targetOrthoSize = DefaultOrthoSize;
        }

        public void TriggerShake(float intensity, float duration)
        {
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
        }

        void LateUpdate()
        {
            if (_cam == null) return;
            _cam.orthographicSize = Mathf.Lerp(_cam.orthographicSize, _targetOrthoSize, Time.deltaTime * 4.5f);

            Vector3 goal;
            if (_lockedToArena)
            {
                goal = new Vector3(_arenaCenter.x, _arenaCenter.y, -10f);
            }
            else if (Target != null)
            {
                float x = Mathf.Clamp(Target.position.x + Offset.x, MinX, MaxX);
                float y = Mathf.Clamp(Target.position.y + Offset.y, MinY, MaxY);
                goal = new Vector3(x, y, -10f);
            }
            else
            {
                return;
            }

            Vector3 pos = Vector3.SmoothDamp(transform.position, goal, ref _vel, SmoothTime);
            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.deltaTime;
                pos.x += Random.Range(-_shakeIntensity, _shakeIntensity);
                pos.y += Random.Range(-_shakeIntensity, _shakeIntensity);
                if (_shakeTimer <= 0f) _shakeIntensity = 0f;
            }
            pos.z = -10f;
            transform.position = pos;
        }
    }
}
