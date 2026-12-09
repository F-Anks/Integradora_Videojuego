using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;
using NeneshAdventure.Player;
using NeneshAdventure.UI;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Level 2 Biome Status Effect (Hundimiento en el lodo):
    /// Standing still on swampy bog mud gradually sinks Nenesh, slows footing, and drains HP until
    /// Nenesh keeps moving, jumps onto dry lily pads / boardwalks, or stands on stone Safe Zones.
    /// </summary>
    [RequireComponent(typeof(NeneshController2D))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class SwampSinkStatus2D : MonoBehaviour
    {
        public float SinkBuildSeconds = 2.6f;
        public float RecoverSpeedPerSec = 2.4f;
        public float DrainIntervalSeconds = 0.95f;
        public int SinkDamagePerTick = 6;
        [Header("Biome Look (Swamp mud by default; Desert quicksand overrides)")]
        public Color SplashColor = new Color(0.45f, 0.52f, 0.28f, 0.90f);
        public Color SinkTint = new Color(0.76f, 0.86f, 0.64f, 1f);
        public Color PopTextColor = new Color(0.68f, 0.95f, 0.42f, 1f);

        public float SinkRatio { get; private set; }
        public bool IsInSafeZone => IsPositionInSafeZone(transform.position + Vector3.up * 0.4f);
        public bool IsStandingInMud => _standingInMud;

        NeneshController2D _ctrl;
        HealthComponent _health;
        Rigidbody2D _rb;
        SpriteRenderer _sr;
        BoxCollider2D[] _safeZones;

        bool _standingInMud;
        float _damageTimer;
        float _splashTimer;
        Color _baseColor = Color.white;

        void Awake()
        {
            _ctrl = GetComponent<NeneshController2D>();
            _health = GetComponent<HealthComponent>();
            _rb = GetComponent<Rigidbody2D>();
            _sr = GetComponent<SpriteRenderer>();
        }

        void Start()
        {
            CacheSafeZones();
        }

        void CacheSafeZones()
        {
            var zones = FindObjectsByType<SwampSafeZone2D>(FindObjectsInactive.Exclude);
            _safeZones = new BoxCollider2D[zones.Length];
            for (int i = 0; i < zones.Length; i++)
                _safeZones[i] = zones[i] != null ? zones[i].GetComponent<BoxCollider2D>() : null;
        }

        bool IsPositionInSafeZone(Vector3 worldPos)
        {
            if (_safeZones == null || _safeZones.Length == 0)
                CacheSafeZones();
            for (int i = 0; i < _safeZones.Length; i++)
            {
                var box = _safeZones[i];
                if (box != null && box.enabled && box.gameObject.activeInHierarchy)
                {
                    var b = box.bounds;
                    if (worldPos.x >= b.min.x && worldPos.x <= b.max.x &&
                        worldPos.y >= b.min.y && worldPos.y <= b.max.y)
                        return true;
                }
            }
            return false;
        }

        public void NotifySafeZoneEnter() { }
        public void NotifySafeZoneExit() { }

        public void ResetSinkState()
        {
            SinkRatio = 0f;
            _standingInMud = false;
            _damageTimer = 0f;
            _splashTimer = 0f;
            if (_ctrl != null) _ctrl.ExternalSpeedMultiplier = 1f;
            if (_sr != null) _sr.color = Color.white;
        }

        void Update()
        {
            if (_health == null || _health.IsDead || _ctrl == null || _rb == null)
            {
                SinkRatio = 0f;
                if (_ctrl != null) _ctrl.ExternalSpeedMultiplier = 1f;
                return;
            }

            bool inSafe = IsInSafeZone;
            bool onUnsafeMud = _ctrl.IsGrounded && !_ctrl.IsOnOneWayPlatform && !_ctrl.IsDashing && !inSafe;
            bool stationary = Mathf.Abs(_rb.linearVelocity.x) < 0.75f;
            _standingInMud = onUnsafeMud;

            if (onUnsafeMud && stationary)
            {
                float rate = 1f / Mathf.Max(0.5f, SinkBuildSeconds);
                SinkRatio = Mathf.Min(1f, SinkRatio + rate * Time.deltaTime);

                _splashTimer -= Time.deltaTime;
                if (_splashTimer <= 0f)
                {
                    _splashTimer = 0.42f;
                    WorldVfxPool2D.Instance?.EmitBurst(transform.position + Vector3.up * 0.08f, SplashColor, 4, 2.2f, 0.14f);
                    if (SinkRatio > 0.28f)
                        GameAudioManager.Instance.PlaySfx(SfxKind.MudSplash, 0.10f);
                }

                if (SinkRatio >= 0.70f)
                {
                    _damageTimer -= Time.deltaTime;
                    if (_damageTimer <= 0f)
                    {
                        _damageTimer = DrainIntervalSeconds;
                        _health.TakeEnvironmentalDamage(SinkDamagePerTick, new Vector2(0f, 1.8f));
                        FloatingText2D.Spawn(transform.position + Vector3.up * 2.1f, LocalizationTable.Get("hud_sinking_pop"), PopTextColor, 5.6f);
                    }
                }
            }
            else
            {
                float drainMul = !onUnsafeMud ? 1.5f : 1.0f;
                SinkRatio = Mathf.Max(0f, SinkRatio - RecoverSpeedPerSec * drainMul * Time.deltaTime);
                if (SinkRatio < 0.55f)
                    _damageTimer = 0.2f;
            }

            _ctrl.ExternalSpeedMultiplier = onUnsafeMud ? Mathf.Lerp(1f, 0.76f, SinkRatio) : 1f;

            if (_sr != null)
            {
                Color muddy = SinkTint;
                _sr.color = SinkRatio > 0.05f ? Color.Lerp(_baseColor, muddy, SinkRatio * 0.65f) : Color.white;
            }
        }
    }
}
