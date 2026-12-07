using UnityEngine;
using UnityEngine.Rendering;

namespace NeneshAdventure.Core
{
    /// <summary>
    /// URP Forward+ safe 2D sorting utility.
    /// Never uses SortingGroup (known Unity 6 URP enable/disable ordering bug).
    /// Applies both global SpriteRenderer.sortingOrder and monotonic world/local Z depth.
    /// </summary>
    public static class Sorting2DHelper
    {
        public const int BandSky = -20;
        public const int BandFarBg = -12;
        public const int BandMidBg = -6;
        public const int BandCaveBg = -3;
        public const int BandGround = 0;
        public const int BandProps = 4;
        public const int BandInteractables = 6;
        public const int BandFauna = 8;
        public const int BandPickups = 10;
        public const int BandEnemies = 12;
        public const int BandBoss = 13;
        public const int BandPlayer = 16;
        public const int BandVfx = 19;
        public const int BandForeground = 22;

        public static float OrderToZ(int order, int sub = 0)
        {
            return -order * 0.04f - sub * 0.002f;
        }

        public static void ApplyOrder(SpriteRenderer sr, int order, int sub = 0)
        {
            if (sr == null) return;
            DisableSortingGroupIfPresent(sr.gameObject);
            sr.sortingOrder = order * 20 + sub;
            var pos = sr.transform.position;
            pos.z = OrderToZ(order, sub);
            sr.transform.position = pos;
        }

        public static void ApplyHierarchyOrder(Transform root, int order)
        {
            if (root == null) return;
            DisableSortingGroupIfPresent(root.gameObject);
            var renderers = root.GetComponentsInChildren<SpriteRenderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                var sr = renderers[i];
                DisableSortingGroupIfPresent(sr.gameObject);
                sr.sortingOrder = order * 20 + i;
                var lp = sr.transform.localPosition;
                if (sr.transform == root)
                {
                    var wp = root.position;
                    wp.z = OrderToZ(order, 0);
                    root.position = wp;
                }
                else
                {
                    lp.z = -i * 0.002f;
                    sr.transform.localPosition = lp;
                }
            }
        }

        public static void DisableSortingGroupIfPresent(GameObject go)
        {
            var sg = go.GetComponent<SortingGroup>();
            if (sg != null && sg.enabled)
                sg.enabled = false;
        }

        public static void ConfigureOrthographicCamera(Camera cam)
        {
            if (cam == null) return;
            cam.orthographic = true;
            cam.transparencySortMode = TransparencySortMode.Orthographic;
        }
    }
}
