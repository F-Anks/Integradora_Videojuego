using UnityEngine;

namespace NeneshAdventure.Cutscenes
{
    /// <summary>
    /// Articulated smooth 3D + 2D facial expression quadruped rig for Sicse the Goat and valley deer.
    /// Deterministic pose functions support chasing, comedic tripping, confused searching, and sack wrestling.
    /// </summary>
    public class ComicQuadrupedRig : MonoBehaviour
    {
        public Transform BodyPivot;
        public Transform NeckHeadPivot;
        public Renderer FaceRenderer;
        public Transform EarL;
        public Transform EarR;
        public Transform Tail;
        public Transform LegFL;
        public Transform LegFR;
        public Transform LegBL;
        public Transform LegBR;
        public Transform BadgeQuad;
        public Renderer BadgeRenderer;

        public Material FaceHappy;
        public Material FacePanic;

        public void SetFace(Material mat)
        {
            if (FaceRenderer != null && mat != null && FaceRenderer.sharedMaterial != mat)
                FaceRenderer.sharedMaterial = mat;
        }

        public void SetBadge(Material badgeMat, float scale = 0f)
        {
            if (BadgeQuad == null) return;
            bool show = badgeMat != null && scale > 0.01f;
            if (BadgeQuad.gameObject.activeSelf != show)
                BadgeQuad.gameObject.SetActive(show);
            if (show)
            {
                if (BadgeRenderer != null && BadgeRenderer.sharedMaterial != badgeMat)
                    BadgeRenderer.sharedMaterial = badgeMat;
                BadgeQuad.localScale = new Vector3(scale, scale, 1f);
            }
        }

        public void ResetNeutral()
        {
            if (BodyPivot != null)
            {
                BodyPivot.localPosition = Vector3.zero;
                BodyPivot.localRotation = Quaternion.identity;
                BodyPivot.localScale = Vector3.one;
            }
            if (NeckHeadPivot != null) NeckHeadPivot.localRotation = Quaternion.identity;
            if (EarL != null) EarL.localRotation = Quaternion.Euler(0f, 0f, 28f);
            if (EarR != null) EarR.localRotation = Quaternion.Euler(0f, 0f, -28f);
            if (Tail != null) Tail.localRotation = Quaternion.Euler(-25f, 0f, 0f);
            if (LegFL != null) LegFL.localRotation = Quaternion.identity;
            if (LegFR != null) LegFR.localRotation = Quaternion.identity;
            if (LegBL != null) LegBL.localRotation = Quaternion.identity;
            if (LegBR != null) LegBR.localRotation = Quaternion.identity;
            SetBadge(null, 0f);
        }

        public void PoseGrazeIdle(float t, float phase = 0f)
        {
            ResetNeutral();
            float nod = Mathf.Sin((t + phase) * 2.8f);
            if (NeckHeadPivot != null)
                NeckHeadPivot.localRotation = Quaternion.Euler(18f + nod * 16f, Mathf.Sin(t * 1.4f + phase) * 14f, 0f);
            if (Tail != null)
                Tail.localRotation = Quaternion.Euler(-25f, Mathf.Sin(t * 8f + phase) * 20f, 0f);
            SetFace(FaceHappy);
        }

        public void PoseGallopChase(float t, float speed = 15f)
        {
            ResetNeutral();
            float s = Mathf.Sin(t * speed);
            float c = Mathf.Cos(t * speed);
            float bounce = Mathf.Abs(s);
            if (BodyPivot != null)
            {
                BodyPivot.localPosition = new Vector3(0f, bounce * 0.22f, 0f);
                BodyPivot.localRotation = Quaternion.Euler(-c * 14f, 0f, 0f);
                BodyPivot.localScale = bounce > 0.55f ? new Vector3(0.94f, 1.08f, 1.04f) : new Vector3(1.06f, 0.93f, 0.96f);
            }
            if (LegFL != null) LegFL.localRotation = Quaternion.Euler(s * 48f, 0f, 0f);
            if (LegFR != null) LegFR.localRotation = Quaternion.Euler(Mathf.Sin(t * speed + 0.45f) * 48f, 0f, 0f);
            if (LegBL != null) LegBL.localRotation = Quaternion.Euler(-s * 48f, 0f, 0f);
            if (LegBR != null) LegBR.localRotation = Quaternion.Euler(-Mathf.Sin(t * speed + 0.45f) * 48f, 0f, 0f);
            if (EarL != null) EarL.localRotation = Quaternion.Euler(0f, 0f, 38f + bounce * 24f);
            if (EarR != null) EarR.localRotation = Quaternion.Euler(0f, 0f, -38f - bounce * 24f);
            if (Tail != null) Tail.localRotation = Quaternion.Euler(-35f + bounce * 25f, 0f, 0f);
            if (NeckHeadPivot != null) NeckHeadPivot.localRotation = Quaternion.Euler(-8f + c * 8f, 0f, 0f);
            SetFace(FaceHappy);
        }

        public void PoseComedicTrip(float u)
        {
            // u in [0..1]: 0..0.35 launch flip, 0.35..0.70 faceplant skid, 0.70..1.0 dizzy sit-up
            ResetNeutral();
            if (u < 0.38f)
            {
                float k = u / 0.38f;
                if (BodyPivot != null)
                {
                    BodyPivot.localPosition = new Vector3(0f, Mathf.Sin(k * Mathf.PI) * 0.65f, 0f);
                    BodyPivot.localRotation = Quaternion.Euler(k * 115f, 0f, k * 25f);
                }
                if (LegFL != null) LegFL.localRotation = Quaternion.Euler(-70f, 0f, 20f);
                if (LegFR != null) LegFR.localRotation = Quaternion.Euler(65f, 0f, -20f);
                if (LegBL != null) LegBL.localRotation = Quaternion.Euler(-85f, 0f, 0f);
                if (LegBR != null) LegBR.localRotation = Quaternion.Euler(-85f, 0f, 0f);
            }
            else if (u < 0.74f)
            {
                float k = (u - 0.38f) / 0.36f;
                float wob = Mathf.Sin(k * 24f) * (1f - k) * 14f;
                if (BodyPivot != null)
                {
                    BodyPivot.localPosition = new Vector3(0f, -0.22f, 0f);
                    BodyPivot.localRotation = Quaternion.Euler(78f + wob, 0f, 18f);
                    BodyPivot.localScale = new Vector3(1.16f, 0.82f, 1.05f);
                }
                if (LegBL != null) LegBL.localRotation = Quaternion.Euler(-60f + wob * 2f, 0f, 15f);
                if (LegBR != null) LegBR.localRotation = Quaternion.Euler(-45f - wob * 2f, 0f, -15f);
            }
            else
            {
                float k = (u - 0.74f) / 0.26f;
                if (BodyPivot != null)
                {
                    BodyPivot.localPosition = new Vector3(0f, Mathf.Lerp(-0.22f, 0f, k), 0f);
                    BodyPivot.localRotation = Quaternion.Euler(Mathf.Lerp(78f, 0f, k), Mathf.Sin(k * 12f) * 10f, 0f);
                }
            }
            SetFace(FacePanic != null ? FacePanic : FaceHappy);
        }

        public void PoseSearchConfused(float t, bool scaredByShadows)
        {
            ResetNeutral();
            if (!scaredByShadows)
            {
                float look = Mathf.Sin(t * 4.2f);
                if (NeckHeadPivot != null)
                    NeckHeadPivot.localRotation = Quaternion.Euler(10f + Mathf.Cos(t * 3f) * 8f, look * 44f, look * 8f);
                if (EarL != null) EarL.localRotation = Quaternion.Euler(0f, 0f, 34f + look * 12f);
                if (EarR != null) EarR.localRotation = Quaternion.Euler(0f, 0f, -34f + look * 12f);
                SetFace(FaceHappy);
            }
            else
            {
                float shiver = Mathf.Sin(t * 48f);
                if (BodyPivot != null)
                {
                    BodyPivot.localPosition = new Vector3(shiver * 0.03f, -0.08f, 0f);
                    BodyPivot.localScale = new Vector3(0.95f, 1.06f, 0.95f);
                }
                if (NeckHeadPivot != null)
                    NeckHeadPivot.localRotation = Quaternion.Euler(-14f, shiver * 6f, 0f);
                if (EarL != null) EarL.localRotation = Quaternion.Euler(0f, 0f, 65f);
                if (EarR != null) EarR.localRotation = Quaternion.Euler(0f, 0f, -65f);
                SetFace(FacePanic != null ? FacePanic : FaceHappy);
            }
        }
    }
}
