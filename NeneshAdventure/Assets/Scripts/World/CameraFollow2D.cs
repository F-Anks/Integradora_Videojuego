using UnityEngine;
using NeneshAdventure.Core;
using NeneshAdventure.Player;

namespace NeneshAdventure.World
{
    /// <summary>
    /// URP Forward+ safe 2D orthographic camera controller with directional look-ahead,
    /// vertical platformer dead-zone, tight ground bounds (no black void below ground),
    /// instant SnapToTarget() for cave portals, camera shake, and Boss intro/arena framing.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFollow2D : MonoBehaviour
    {
        public Transform Target;
        public float LookAheadDistance = 2.0f;
        public float VerticalOffset = 2.2f;
        public float VerticalDeadZone = 1.0f;
        public float SmoothTimeX = 0.14f;
        public float SmoothTimeY = 0.18f;
        public float DefaultOrthoSize = 5.2f;

        [Header("Pixel-Art Crispness")]
        [Tooltip("Snaps the rendered camera position to the 8-bit pixel grid so sprites don't shimmer/blur while scrolling.")]
        public bool PixelSnap = true;
        public float SnapPixelsPerUnit = 32f;

        [Header("Clamp Bounds")]
        public float MinX = 7.5f;
        public float MaxX = 202f;
        public float MinY = 3.55f;
        public float MaxY = 11.5f;

        Camera _cam;
        NeneshController2D _playerCtrl;
        Vector3 _vel;
        float _lookAheadX;
        float _anchorY;
        float _shakeTimer;
        float _shakeIntensity;
        bool _lockedToArena;
        bool _lockedToArenaBounds;
        bool _cinematicFocus;
        Vector2 _focusCenter;
        float _arenaLeftX;
        float _arenaRightX;
        float _arenaFloorY;
        float _targetOrthoSize;
        Vector3 _smoothPos;
        Vector3 _lastWritten;
        bool _hasSmooth;

        void Awake()
        {
            _cam = GetComponent<Camera>();
            Sorting2DHelper.ConfigureOrthographicCamera(_cam);
            _targetOrthoSize = DefaultOrthoSize;
            _cam.orthographicSize = DefaultOrthoSize;
            if (Target != null) _anchorY = Target.position.y;
        }

        public void SetBounds(float minX, float maxX, float minY, float maxY)
        {
            MinX = minX;
            MaxX = maxX;
            MinY = minY;
            MaxY = maxY;
        }

        public void LockToArena(Vector2 center, float orthoSize = 6.2f)
        {
            _cinematicFocus = false;
            _lockedToArenaBounds = false;
            _lockedToArena = true;
            _focusCenter = center;
            _targetOrthoSize = orthoSize;
        }

        public void LockToArenaBounds(float leftGateX, float rightGateX, float floorY = 0f, float orthoSize = 6.3f)
        {
            _cinematicFocus = false;
            _lockedToArena = false;
            _lockedToArenaBounds = true;
            _arenaLeftX = leftGateX;
            _arenaRightX = rightGateX;
            _arenaFloorY = floorY;
            _targetOrthoSize = orthoSize;
        }

        public void FocusCinematicPoint(Vector2 center, float orthoSize = 5.4f)
        {
            _cinematicFocus = true;
            _lockedToArena = false;
            _lockedToArenaBounds = false;
            _focusCenter = center;
            _targetOrthoSize = orthoSize;
        }

        public void ReleaseCinematicFocus()
        {
            _cinematicFocus = false;
            if (!_lockedToArena && !_lockedToArenaBounds)
                _targetOrthoSize = DefaultOrthoSize;
        }

        public void UnlockArena()
        {
            _lockedToArena = false;
            _lockedToArenaBounds = false;
            _cinematicFocus = false;
            _targetOrthoSize = DefaultOrthoSize;
        }

        public void TriggerShake(float intensity, float duration)
        {
            _shakeIntensity = Mathf.Max(_shakeIntensity, intensity);
            _shakeTimer = Mathf.Max(_shakeTimer, duration);
        }

        public void SnapToTarget()
        {
            if (_cam == null) _cam = GetComponent<Camera>();
            _vel = Vector3.zero;
            if (_lockedToArenaBounds)
            {
                _cam.orthographicSize = _targetOrthoSize;
                Vector3 g = ComputeArenaBoundsGoal();
                transform.position = g;
            }
            else if (!_lockedToArena && !_cinematicFocus && Target != null)
            {
                _anchorY = Target.position.y;
                int facing = ResolveFacing();
                _lookAheadX = facing * LookAheadDistance;
                float x = Mathf.Clamp(Target.position.x + _lookAheadX, MinX, MaxX);
                float y = Mathf.Clamp(_anchorY + VerticalOffset, MinY, MaxY);
                transform.position = new Vector3(x, y, -10f);
                _cam.orthographicSize = DefaultOrthoSize;
                _targetOrthoSize = DefaultOrthoSize;
            }
            else if (_lockedToArena || _cinematicFocus)
            {
                transform.position = new Vector3(_focusCenter.x, _focusCenter.y, -10f);
            }
        }

        int ResolveFacing()
        {
            if (Target == null) return 1;
            if (_playerCtrl == null) _playerCtrl = Target.GetComponent<NeneshController2D>();
            if (_playerCtrl != null) return _playerCtrl.Facing >= 0 ? 1 : -1;
            var sr = Target.GetComponent<SpriteRenderer>();
            if (sr != null) return sr.flipX ? -1 : 1;
            return 1;
        }

        Vector3 ComputeArenaBoundsGoal()
        {
            float halfW = _cam.orthographicSize * Mathf.Max(1.2f, _cam.aspect);
            float minCamX = _arenaLeftX - 0.9f + halfW;
            float maxCamX = _arenaRightX + 0.9f - halfW;
            float midX = (_arenaLeftX + _arenaRightX) * 0.5f;
            float targetX = Target != null ? Target.position.x + _lookAheadX * 0.25f : midX;
            float gx = (minCamX <= maxCamX) ? Mathf.Clamp(targetX, minCamX, maxCamX) : midX;
            float targetY = Target != null ? Mathf.Max(_arenaFloorY + 3.85f, Target.position.y + 1.25f) : _arenaFloorY + 4.1f;
            float gy = Mathf.Clamp(targetY, _arenaFloorY + 3.75f, _arenaFloorY + 5.8f);
            return new Vector3(gx, gy, -10f);
        }

        void LateUpdate()
        {
            if (_cam == null) return;
            _cam.orthographicSize = Mathf.Lerp(_cam.orthographicSize, _targetOrthoSize, Time.deltaTime * 4.5f);

            Vector3 goal;
            if (_lockedToArenaBounds)
            {
                if (Target != null)
                {
                    int facing = ResolveFacing();
                    _lookAheadX = Mathf.Lerp(_lookAheadX, facing * LookAheadDistance, Time.deltaTime * 3.8f);
                }
                goal = ComputeArenaBoundsGoal();
            }
            else if (_lockedToArena || _cinematicFocus)
            {
                goal = new Vector3(_focusCenter.x, _focusCenter.y, -10f);
            }
            else if (Target != null)
            {
                int facing = ResolveFacing();
                _lookAheadX = Mathf.Lerp(_lookAheadX, facing * LookAheadDistance, Time.deltaTime * 3.8f);

                float ty = Target.position.y;
                if (Mathf.Abs(ty - _anchorY) > VerticalDeadZone)
                {
                    _anchorY = ty - Mathf.Sign(ty - _anchorY) * VerticalDeadZone;
                }
                else if (_playerCtrl != null && _playerCtrl.IsGrounded)
                {
                    _anchorY = Mathf.Lerp(_anchorY, ty, Time.deltaTime * 6f);
                }

                float x = Mathf.Clamp(Target.position.x + _lookAheadX, MinX, MaxX);
                float y = Mathf.Clamp(_anchorY + VerticalOffset, MinY, MaxY);
                goal = new Vector3(x, y, -10f);
            }
            else
            {
                return;
            }

            // Use the unsnapped smooth position as the integration source (unless something else moved the camera)
            Vector3 cur = (_hasSmooth && (transform.position - _lastWritten).sqrMagnitude < 1e-6f) ? _smoothPos : transform.position;
            float nx = Mathf.SmoothDamp(cur.x, goal.x, ref _vel.x, SmoothTimeX);
            float ny = Mathf.SmoothDamp(cur.y, goal.y, ref _vel.y, SmoothTimeY);
            Vector3 pos = new Vector3(nx, ny, -10f);
            _smoothPos = pos;
            _hasSmooth = true;

            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.deltaTime;
                pos.x += Random.Range(-_shakeIntensity, _shakeIntensity);
                pos.y += Random.Range(-_shakeIntensity, _shakeIntensity);
                if (_shakeTimer <= 0f) _shakeIntensity = 0f;
            }
            pos.z = -10f;
            if (PixelSnap && SnapPixelsPerUnit > 0f)
            {
                float unit = 1f / SnapPixelsPerUnit;
                pos.x = Mathf.Round(pos.x / unit) * unit;
                pos.y = Mathf.Round(pos.y / unit) * unit;
            }
            transform.position = pos;
            _lastWritten = pos;
        }
    }
}
