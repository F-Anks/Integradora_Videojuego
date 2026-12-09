using UnityEngine;
using NeneshAdventure.Core;
using NeneshAdventure.Player;
using NeneshAdventure.UI;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Level 3 Desert hazard: a stretch of open dunes swept by periodic sandstorm gusts.
    /// During a gust Nenesh is pushed against the wind (horizontal drift) and sand bursts across the screen.
    /// Gusts are announced with a short rumble so the player can brace on stone or wait them out.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class SandstormGust2D : MonoBehaviour
    {
        public float WindDirection = -1f;
        public float PushSpeed = 3.2f;
        public float CalmSeconds = 3.6f;
        public float WarnSeconds = 0.8f;
        public float GustSeconds = 2.2f;

        NeneshController2D _player;
        bool _playerInside;
        float _t;
        int _phase; // 0 calm, 1 warn, 2 gust

        void Awake()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
            _t = CalmSeconds * 0.5f;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var ctrl = other.GetComponentInParent<NeneshController2D>();
            if (ctrl == null || other.gameObject != ctrl.gameObject) return;
            _playerInside = true;
            _player = other.GetComponentInParent<NeneshController2D>();
        }

        void OnTriggerExit2D(Collider2D other)
        {
            var ctrl = other.GetComponentInParent<NeneshController2D>();
            if (ctrl == null || other.gameObject != ctrl.gameObject) return;
            _playerInside = false;
            if (_player != null) _player.ExternalWindVx = 0f;
        }

        void Update()
        {
            if (!_playerInside) { _phase = 0; _t = CalmSeconds * 0.5f; return; }
            _t -= Time.deltaTime;
            if (_t <= 0f)
            {
                _phase = (_phase + 1) % 3;
                _t = _phase == 0 ? CalmSeconds : _phase == 1 ? WarnSeconds : GustSeconds;
                if (_phase == 1)
                {
                    GameAudioManager.Instance.PlaySfx(SfxKind.Dash, 0.2f);
                    FindAnyObjectByType<CameraFollow2D>()?.TriggerShake(0.06f, 0.25f);
                }
                else if (_phase == 2)
                {
                    FindAnyObjectByType<GameplayUIManager>()?.ShowZoneBanner(LocalizationTable.Get("hud_sandstorm"));
                }
            }

            if (_phase == 2)
            {
                var cam = Camera.main;
                if (cam != null && Random.value < 0.45f)
                {
                    Vector3 p = cam.transform.position + new Vector3(-WindDirection * 9f, Random.Range(-3.5f, 4f), 0f);
                    WorldVfxPool2D.Instance?.EmitBurst(p, new Color(0.98f, 0.84f, 0.56f, 0.9f), 3, 6f, 0.12f);
                }
            }
        }

        void FixedUpdate()
        {
            if (_player == null) return;
            _player.ExternalWindVx = (_phase == 2 && _playerInside) ? WindDirection * PushSpeed : 0f;
        }

        void OnDisable()
        {
            if (_player != null) _player.ExternalWindVx = 0f;
        }
    }
}
