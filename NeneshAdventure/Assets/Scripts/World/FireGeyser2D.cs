using System.Collections;
using UnityEngine;
using NeneshAdventure.Combat;
using NeneshAdventure.Core;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Level 5 hazard: a volcanic vent. It smokes and rumbles (tell), then shoots a pillar of fire.
    /// With AutoCycle it erupts on a timer; otherwise the Dragon calls Erupt() during its fight.
    /// </summary>
    public class FireGeyser2D : MonoBehaviour
    {
        public bool AutoCycle = true;
        public float CalmSeconds = 2.6f;
        public float WarnSeconds = 0.75f;
        public float FireSeconds = 1.2f;
        public float StartDelay = 0f;
        public int Damage = 16;
        public float PillarHeight = 3.6f;
        public SpriteRenderer PillarRenderer;
        public Sprite[] PillarFrames;

        Transform _player;
        bool _busy;
        float _timer;

        void Start()
        {
            _timer = StartDelay;
            if (PillarRenderer != null) PillarRenderer.enabled = false;
        }

        void Update()
        {
            if (!AutoCycle || _busy) return;
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                _timer = CalmSeconds;
                StartCoroutine(EruptRoutine());
            }
        }

        public void Erupt()
        {
            if (!_busy && isActiveAndEnabled) StartCoroutine(EruptRoutine());
        }

        IEnumerator EruptRoutine()
        {
            _busy = true;
            for (float t = 0f; t < WarnSeconds; t += 0.18f)
            {
                WorldVfxPool2D.Instance?.SpawnDustPuff(transform.position + Vector3.up * 0.2f, 1);
                WorldVfxPool2D.Instance?.EmitBurst(transform.position + Vector3.up * 0.3f, new Color(1f, 0.55f, 0.2f, 0.9f), 2, 2f, 0.1f);
                yield return new WaitForSeconds(0.18f);
            }
            GameAudioManager.Instance.PlaySfx(SfxKind.Dash, 0.2f);
            if (PillarRenderer != null) PillarRenderer.enabled = true;
            bool hit = false;
            float frameT = 0f;
            int fi = 0;
            for (float t = 0f; t < FireSeconds; t += Time.deltaTime)
            {
                frameT += Time.deltaTime;
                if (PillarRenderer != null && PillarFrames != null && PillarFrames.Length > 0 && frameT > 0.08f)
                {
                    frameT = 0f;
                    fi = (fi + 1) % PillarFrames.Length;
                    PillarRenderer.sprite = PillarFrames[fi];
                }
                if (!hit)
                {
                    if (_player == null)
                    {
                        var p = GameObject.FindWithTag("Player");
                        if (p != null) _player = p.transform;
                    }
                    if (_player != null && Mathf.Abs(_player.position.x - transform.position.x) < 0.7f
                        && _player.position.y >= transform.position.y - 0.5f && _player.position.y <= transform.position.y + PillarHeight)
                    {
                        var hp = _player.GetComponent<HealthComponent>();
                        if (hp != null && !hp.IsDead && !hp.IsInvulnerable)
                        {
                            hp.TakeEnvironmentalDamage(Damage, new Vector2(0f, 7f));
                            hit = true;
                        }
                    }
                }
                yield return null;
            }
            if (PillarRenderer != null) PillarRenderer.enabled = false;
            _busy = false;
        }
    }
}
