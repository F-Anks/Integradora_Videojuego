using UnityEngine;

namespace NeneshAdventure.World
{
    /// <summary>Ambient desert tumbleweed: rolls and bounces with the wind, wraps around a range.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class TumbleweedRoll2D : MonoBehaviour
    {
        public float Speed = 2.4f;
        public float MinX = 0f;
        public float MaxX = 200f;
        public float GroundY = 0f;
        float _phase;

        void Start() { _phase = transform.position.x * 0.37f; }

        void Update()
        {
            _phase += Time.deltaTime * Speed * 1.6f;
            float x = transform.position.x - Speed * Time.deltaTime;
            if (x < MinX) x = MaxX;
            float y = GroundY + 0.38f + Mathf.Abs(Mathf.Sin(_phase)) * 0.55f;
            transform.position = new Vector3(x, y, transform.position.z);
            transform.Rotate(0f, 0f, Speed * 160f * Time.deltaTime);
        }
    }
}
