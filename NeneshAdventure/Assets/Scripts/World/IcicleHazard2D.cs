using System.Collections;
using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Level 4 hazard: an icicle hanging from a ledge/ceiling. When Nenesh walks underneath it shakes
    /// (clear tell) and then falls; it shatters on the ground and regrows after a few seconds.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class IcicleHazard2D : MonoBehaviour
    {
        public float TriggerHalfWidth = 1.1f;
        public float TriggerDepth = 9f;
        public float ShakeSeconds = 0.55f;
        public float FallSpeed = 16f;
        public float GroundY = 0f;
        public int Damage = 14;
        public float RegrowSeconds = 3.5f;

        SpriteRenderer _sr;
        Vector3 _home;
        Vector3 _baseScale;
        Transform _player;
        bool _busy;

        void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _home = transform.position;
            _baseScale = transform.localScale;
        }

        void Update()
        {
            if (_busy) return;
            if (_player == null)
            {
                var p = GameObject.FindWithTag("Player");
                if (p != null) _player = p.transform;
                if (_player == null) return;
            }
            Vector3 d = _player.position - _home;
            if (Mathf.Abs(d.x) <= TriggerHalfWidth && d.y < 0f && d.y > -TriggerDepth)
                StartCoroutine(FallRoutine());
        }

        IEnumerator FallRoutine()
        {
            _busy = true;
            for (float t = 0f; t < ShakeSeconds; t += Time.deltaTime)
            {
                transform.position = _home + new Vector3(Mathf.Sin(t * 70f) * 0.06f, 0f, 0f);
                yield return null;
            }
            transform.position = _home;
            GameAudioManager.Instance.PlaySfx(SfxKind.Dash, 0.15f);

            float y = _home.y;
            bool hit = false;
            while (y > GroundY)
            {
                y -= FallSpeed * Time.deltaTime;
                transform.position = new Vector3(_home.x, Mathf.Max(y, GroundY), _home.z);
                if (!hit && _player != null && Mathf.Abs(_player.position.x - _home.x) < 0.55f
                    && _player.position.y < transform.position.y + 0.2f && _player.position.y > transform.position.y - 1.9f)
                {
                    var hp = _player.GetComponent<HealthComponent>();
                    if (hp != null && !hp.IsDead && !hp.IsInvulnerable)
                    {
                        hp.TakeEnvironmentalDamage(Damage, new Vector2(0f, 3f));
                        FindAnyObjectByType<CameraFollow2D>()?.TriggerShake(0.14f, 0.12f);
                        hit = true;
                    }
                }
                yield return null;
            }

            WorldVfxPool2D.Instance?.EmitBurst(new Vector3(_home.x, GroundY + 0.2f, 0f), new Color(0.75f, 0.92f, 1f, 1f), 10, 4f, 0.12f);
            GameAudioManager.Instance.PlaySfx(SfxKind.Parry, 0.25f);
            _sr.enabled = false;
            yield return new WaitForSeconds(RegrowSeconds);
            transform.position = _home;
            transform.localScale = new Vector3(_baseScale.x, 0.01f, 1f);
            _sr.enabled = true;
            float sy = _baseScale.y;
            for (float t = 0f; t < 0.6f; t += Time.deltaTime)
            {
                transform.localScale = new Vector3(transform.localScale.x, Mathf.Lerp(0.01f, sy, t / 0.6f), 1f);
                yield return null;
            }
            transform.localScale = new Vector3(transform.localScale.x, sy, 1f);
            _busy = false;
        }
    }
}
