using UnityEngine;
using NeneshAdventure.Animation;
using NeneshAdventure.Core;

namespace NeneshAdventure.World
{
    public enum FaunaKind { Deer, Bird }

    /// <summary>
    /// Ambient 8-bit Forest Fauna (Deer & Birds). Deer startle gently when Nenesh approaches.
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
                _anim.RegisterClip("Main", Kind == FaunaKind.Deer ? cat.DeerIdle : cat.BirdFly, Kind == FaunaKind.Deer ? 3.5f : 7f, true);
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

            float speedMul = 1f;
            float hopY = 0f;
            if (Kind == FaunaKind.Deer && _player != null && Vector2.Distance(transform.position, _player.position) < 4.5f)
            {
                speedMul = 2.4f;
                hopY = Mathf.Abs(Mathf.Sin(Time.time * 9f)) * 0.35f;
            }

            _phase += Time.deltaTime * Speed * speedMul;
            float prevX = transform.position.x;

            if (Kind == FaunaKind.Bird)
            {
                float dx = Mathf.Sin(_phase * 0.6f) * PatrolDistance;
                float dy = Mathf.Sin(_phase * 2.2f) * 0.45f;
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
