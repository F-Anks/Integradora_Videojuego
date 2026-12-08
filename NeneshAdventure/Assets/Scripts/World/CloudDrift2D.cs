using UnityEngine;

namespace NeneshAdventure.World
{
    /// <summary>
    /// Continuously drifts background clouds across the sky even when the camera is stationary.
    /// </summary>
    public class CloudDrift2D : MonoBehaviour
    {
        public float Speed = 0.55f;
        public float MinX = -32f;
        public float MaxX = 248f;

        void Update()
        {
            var p = transform.localPosition;
            p.x += Speed * Time.deltaTime;
            if (Speed > 0f && p.x > MaxX) p.x = MinX;
            else if (Speed < 0f && p.x < MinX) p.x = MaxX;
            transform.localPosition = p;
        }
    }
}
