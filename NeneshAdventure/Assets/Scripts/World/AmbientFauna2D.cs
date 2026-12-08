using UnityEngine;
using NeneshAdventure.Animation;
using NeneshAdventure.Core;

namespace NeneshAdventure.World
{
    public enum FaunaKind { Deer, Rabbit, Bird, Fish }

    /// <summary>
    /// Ambient 8-bit Forest Fauna (Deer, Rabbit, Birds). Deer trot and Rabbits hop excitedly when Nenesh approaches.
    /// </summary>
    [RequireComponent(typeof(SpriteFrameAnimator2D))]
    public class AmbientFauna2D : MonoBehaviour
    {
        public FaunaKind Kind = FaunaKind.Deer;
        public float PatrolDistance = 4.5f;
        public float Speed = 1.6f;

        SpriteFrameAnimator2D _anim;
        Vector3 _origin;
        float _phase;
        Transform _player;

        void Awake()
        {
            _anim = GetComponent<SpriteFrameAnimator2D>();
            _origin = transform.position;
            var cat = SpriteCatalog.Load();
            if (cat != null)
            {
                if (Kind == FaunaKind.Deer)
                {
                    _anim.RegisterClip("Idle", cat.DeerIdle, 4.5f, true);
                    _anim.RegisterClip("Move", cat.DeerRun, 10f, true);
                }
                else if (Kind == FaunaKind.Rabbit)
                {
                    _anim.RegisterClip("Idle", cat.RabbitIdle, 4.5f, true);
                    _anim.RegisterClip("Move", cat.RabbitHop, 9f, true);
                }
                else if (Kind == FaunaKind.Fish)
                {
                    _anim.RegisterClip("Idle", cat.FishSwim, 7f, true);
                    _anim.RegisterClip("Move", cat.FishSwim, 9f, true);
                }
                else
                {
                    _anim.RegisterClip("Idle", cat.BirdFly, 8f, true);
                    _anim.RegisterClip("Move", cat.BirdFly, 9f, true);
                }
                _anim.Play("Idle", true);
            }
            Sorting2DHelper.ApplyHierarchyOrder(transform, Sorting2DHelper.BandFauna);
        }

        void Update()
        {
            if (_player == null)
            {
                var pGo = GameObject.FindWithTag("Player");
                if (pGo != null) _player = pGo.transform;
            }

            bool startled = Kind != FaunaKind.Bird && Kind != FaunaKind.Fish && _player != null && Vector2.Distance(transform.position, _player.position) < 4.8f;
            float speedMul = startled ? 2.4f : 1.0f;
            float hopY = 0f;

            if (startled)
            {
                _anim.Play("Move");
                hopY = Kind == FaunaKind.Rabbit
                    ? Mathf.Abs(Mathf.Sin(Time.time * 11f)) * 0.45f
                    : Mathf.Abs(Mathf.Sin(Time.time * 9f)) * 0.25f;
            }
            else
            {
                _anim.Play("Idle");
            }

            _phase += Time.deltaTime * Speed * speedMul;
            float prevX = transform.position.x;

            if (Kind == FaunaKind.Bird || Kind == FaunaKind.Fish)
            {
                float dx = Mathf.Sin(_phase * 0.6f) * PatrolDistance;
                float dy = Mathf.Sin(_phase * 2.2f) * (Kind == FaunaKind.Fish ? 0.16f : 0.45f);
                transform.position = new Vector3(_origin.x + dx, _origin.y + dy, _origin.z);
            }
            else
            {
                float dx = Mathf.Sin(_phase * 0.4f) * (PatrolDistance * 0.5f);
                transform.position = new Vector3(_origin.x + dx, _origin.y + hopY, _origin.z);
            }

            _anim.SetFacingRight(transform.position.x >= prevX);
        }
    }
}
