using UnityEngine;
using UnityEngine.Rendering;

namespace NeneshAdventure.Cutscenes
{
    /// <summary>
    /// 100% 2D articulated animal puppet (Sicse the Goat, Panicked Chicken, Valley Deer, Birds).
    /// Supports bounding gallop, slapstick comedic trip, confused searching, and dual-wing bird flight.
    /// </summary>
    public class Puppet2DAnimal : MonoBehaviour
    {
        public Transform BodyRoot;
        public SpriteRenderer BodySR;
        public Transform HeadPivot;
        public SpriteRenderer HeadSR;
        public Transform LegFLPivot;
        public Transform LegFRPivot;
        public Transform LegBLPivot;
        public Transform LegBRPivot;
        public Transform WingLPivot;
        public Transform WingRPivot;
        public SpriteRenderer BadgeSR;

        public Sprite HeadHappy;
        public Sprite HeadPanic;
        public Sprite WingUpSprite;
        public Sprite WingDownSprite;

        public void SetFacingRight(bool right)
        {
            if (BodyRoot != null)
            {
                Vector3 s = BodyRoot.localScale;
                s.x = Mathf.Abs(s.x) * (right ? 1f : -1f);
                BodyRoot.localScale = s;
            }
        }

        public void SetSortingOrder(int order)
        {
            int b = order * 20;
            var sg = GetComponent<SortingGroup>();
            if (sg != null && sg.enabled) sg.enabled = false;

            var tp = transform.position;
            transform.position = new Vector3(tp.x, tp.y, -order * 0.04f);

            SetSR(WingRPivot, b + 2, 0.004f);
            SetSR(LegBLPivot, b + 2, 0.004f);
            SetSR(LegBRPivot, b + 3, 0.002f);
            SetSR(LegFRPivot, b + 3, 0.002f);
            if (BodySR != null) { BodySR.sortingOrder = b + 4; SetLocalZ(BodySR.transform, -0.008f); }
            SetSR(LegFLPivot, b + 5, -0.006f);
            if (HeadSR != null) { HeadSR.sortingOrder = b + 6; SetLocalZ(HeadSR.transform, -0.010f); }
            SetSR(WingLPivot, b + 7, -0.014f);
            if (BadgeSR != null) { BadgeSR.sortingOrder = b + 12; SetLocalZ(BadgeSR.transform, -0.012f); }
        }

        static void SetSR(Transform tr, int order, float localZ)
        {
            if (tr == null) return;
            var sr = tr.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = order;
            SetLocalZ(tr, localZ);
        }

        static void SetLocalZ(Transform tr, float z)
        {
            var lp = tr.localPosition;
            if (!Mathf.Approximately(lp.z, z))
                tr.localPosition = new Vector3(lp.x, lp.y, z);
        }

        public void SetBadge(Sprite sprite, float scale = 0f)
        {
            if (BadgeSR == null) return;
            bool show = sprite != null && scale > 0.01f;
            if (BadgeSR.gameObject.activeSelf != show)
                BadgeSR.gameObject.SetActive(show);
            if (show)
            {
                BadgeSR.sprite = sprite;
                BadgeSR.transform.localScale = Vector3.one * scale;
            }
        }

        public void ResetNeutral()
        {
            if (BodyRoot != null)
            {
                BodyRoot.localPosition = Vector3.zero;
                BodyRoot.localRotation = Quaternion.identity;
                float dir = BodyRoot.localScale.x < 0f ? -1f : 1f;
                BodyRoot.localScale = new Vector3(dir, 1f, 1f);
            }
            if (HeadPivot != null) HeadPivot.localRotation = Quaternion.identity;
            if (LegFLPivot != null) LegFLPivot.localRotation = Quaternion.identity;
            if (LegFRPivot != null) LegFRPivot.localRotation = Quaternion.identity;
            if (LegBLPivot != null) LegBLPivot.localRotation = Quaternion.identity;
            if (LegBRPivot != null) LegBRPivot.localRotation = Quaternion.identity;
            if (WingLPivot != null) WingLPivot.localRotation = Quaternion.identity;
            if (WingRPivot != null) WingRPivot.localRotation = Quaternion.identity;
            SetBadge(null, 0f);
        }

        public void PoseDeerGraze2D(float t, float phase = 0f)
        {
            ResetNeutral();
            float nod = Mathf.Sin((t + phase) * 2.4f);
            if (HeadPivot != null)
                HeadPivot.localRotation = Quaternion.Euler(0f, 0f, -18f + nod * 14f);
        }

        public void PoseBirdFlap2D(float t, float phase = 0f)
        {
            ResetNeutral();
            bool up = Mathf.Sin((t + phase) * 14f) >= 0f;
            if (BodySR != null && WingUpSprite != null && WingDownSprite != null)
                BodySR.sprite = up ? WingUpSprite : WingDownSprite;
        }

        public void PoseGoatGallop2D(float t, float speed = 15.5f)
        {
            ResetNeutral();
            SetFacingRight(true);
            float s = Mathf.Sin(t * speed);
            float c = Mathf.Cos(t * speed);
            float b = Mathf.Abs(s);
            if (BodyRoot != null)
            {
                BodyRoot.localPosition = new Vector3(0f, b * 0.24f, 0f);
                BodyRoot.localRotation = Quaternion.Euler(0f, 0f, c * 10f);
            }
            ApplySquash(b > 0.55f ? 0.94f : 1.06f, b > 0.55f ? 1.07f : 0.93f);
            if (LegFLPivot != null) LegFLPivot.localRotation = Quaternion.Euler(0f, 0f, s * 42f);
            if (LegFRPivot != null) LegFRPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * speed + 0.5f) * 42f);
            if (LegBLPivot != null) LegBLPivot.localRotation = Quaternion.Euler(0f, 0f, -s * 42f);
            if (LegBRPivot != null) LegBRPivot.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Sin(t * speed + 0.5f) * 42f);
            if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(0f, 0f, -c * 6f);
            if (HeadSR != null && HeadHappy != null) HeadSR.sprite = HeadHappy;
        }

        public void PoseGoatTrip2D(float u)
        {
            // Full clear slapstick trip (u in [0..1] over 2.6 seconds):
            // 0.00..0.38: snags root, launches upward with comedic tumble spin
            // 0.38..0.72: lands belly-flat / faceplant skid on the dirt trail
            // 0.72..1.00: dizzy wobble & hops back up to feet!
            ResetNeutral();
            SetFacingRight(true);
            if (HeadSR != null && HeadPanic != null) HeadSR.sprite = HeadPanic;

            if (u < 0.38f)
            {
                float k = u / 0.38f;
                if (BodyRoot != null)
                {
                    BodyRoot.localPosition = new Vector3(0f, Mathf.Sin(k * Mathf.PI) * 0.85f, 0f);
                    BodyRoot.localRotation = Quaternion.Euler(0f, 0f, -k * 165f);
                }
                if (LegFLPivot != null) LegFLPivot.localRotation = Quaternion.Euler(0f, 0f, 60f);
                if (LegFRPivot != null) LegFRPivot.localRotation = Quaternion.Euler(0f, 0f, -55f);
                if (LegBLPivot != null) LegBLPivot.localRotation = Quaternion.Euler(0f, 0f, 70f);
                if (LegBRPivot != null) LegBRPivot.localRotation = Quaternion.Euler(0f, 0f, -65f);
            }
            else if (u < 0.72f)
            {
                float k = (u - 0.38f) / 0.34f;
                float wob = Mathf.Sin(k * 22f) * (1f - k) * 10f;
                if (BodyRoot != null)
                {
                    BodyRoot.localPosition = new Vector3(0f, -0.26f, 0f);
                    BodyRoot.localRotation = Quaternion.Euler(0f, 0f, -72f + wob);
                }
                ApplySquash(1.16f, 0.84f);
                if (LegBLPivot != null) LegBLPivot.localRotation = Quaternion.Euler(0f, 0f, 55f);
                if (LegBRPivot != null) LegBRPivot.localRotation = Quaternion.Euler(0f, 0f, 38f);
            }
            else
            {
                float k = (u - 0.72f) / 0.28f;
                if (BodyRoot != null)
                {
                    BodyRoot.localPosition = new Vector3(0f, Mathf.Lerp(-0.26f, 0f, k), 0f);
                    BodyRoot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-72f, 0f, k) + Mathf.Sin(k * 12f) * 6f);
                }
            }
        }

        public void PoseGoatSearch2D(float t, bool scared, Sprite badgeSprite = null)
        {
            ResetNeutral();
            if (!scared)
            {
                float look = Mathf.Sin(t * 4.2f);
                SetFacingRight(look >= -0.2f);
                if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(0f, 0f, look * 18f);
                if (HeadSR != null && HeadHappy != null) HeadSR.sprite = HeadHappy;
                if (badgeSprite != null) SetBadge(badgeSprite, 0.65f);
            }
            else
            {
                SetFacingRight(true);
                float shiver = Mathf.Sin(t * 48f);
                if (BodyRoot != null) BodyRoot.localPosition = new Vector3(shiver * 0.03f, -0.05f, 0f);
                ApplySquash(0.95f, 1.05f);
                if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(0f, 0f, shiver * 6f);
                if (HeadSR != null && HeadPanic != null) HeadSR.sprite = HeadPanic;
                if (badgeSprite != null) SetBadge(badgeSprite, 0.72f);
            }
        }

        public void PoseChickenPanic2D(float t, bool facingRight = true, float speed = 22f)
        {
            ResetNeutral();
            // Cutout_Chicken2D faces LEFT by default; invert scale when flying/running RIGHT!
            SetFacingRight(!facingRight);
            float f = Mathf.Sin(t * speed);
            float b = Mathf.Abs(f);
            if (BodyRoot != null)
            {
                BodyRoot.localPosition = new Vector3(0f, b * 0.18f, 0f);
                BodyRoot.localRotation = Quaternion.Euler(0f, 0f, f * 6f);
            }
            if (WingLPivot != null) WingLPivot.localRotation = Quaternion.Euler(0f, 0f, 28f * f);
            if (WingRPivot != null) WingRPivot.localRotation = Quaternion.Euler(0f, 0f, -28f * f);
            if (LegFLPivot != null) LegFLPivot.localRotation = Quaternion.Euler(0f, 0f, f * 48f);
            if (LegFRPivot != null) LegFRPivot.localRotation = Quaternion.Euler(0f, 0f, -f * 48f);
        }

        void ApplySquash(float sx, float sy)
        {
            if (BodyRoot == null) return;
            float dir = BodyRoot.localScale.x < 0f ? -1f : 1f;
            BodyRoot.localScale = new Vector3(dir * sx, sy, 1f);
        }
    }
}
