using System;
using System.Collections;
using UnityEngine;

namespace NeneshAdventure.Core
{
    public static class Ease
    {
        public static float OutCubic(float x)
        {
            x = Mathf.Clamp01(x);
            float inv = 1f - x;
            return 1f - inv * inv * inv;
        }

        public static float OutBack(float x)
        {
            x = Mathf.Clamp01(x);
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float t = x - 1f;
            return 1f + c3 * t * t * t + c1 * t * t;
        }

        public static float InOutSmooth(float x)
        {
            x = Mathf.Clamp01(x);
            return x * x * (3f - 2f * x);
        }

        public static float OutBounceSimple(float x)
        {
            x = Mathf.Clamp01(x);
            if (x < 0.72f)
                return (x / 0.72f) * (x / 0.72f);
            float b = (x - 0.86f) / 0.14f;
            return 0.88f + 0.12f * b * b;
        }

        public static IEnumerator Tween(float duration, Action<float> apply, Func<float, float> ease, bool unscaled = true)
        {
            if (duration <= 0f)
            {
                apply(1f);
                yield break;
            }
            for (float t = 0f; t < 1f; t += (unscaled ? Time.unscaledDeltaTime : Time.deltaTime) / duration)
            {
                apply(ease(t));
                yield return null;
            }
            apply(1f);
        }
    }
}
