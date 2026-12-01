using UnityEngine;

namespace NeneshAdventure.Cutscenes
{
    /// <summary>
    /// Articulated smooth 3D + 2D facial expression humanoid rig (Cuphead x Hi-Fi Rush style).
    /// Supports Nenesh, the stylized blonde Alert Villager Woman, townsfolk, and Malik's Raiders.
    /// All pose methods are pure deterministic functions of time t for frame-accurate sync.
    /// </summary>
    public class ComicHumanoidRig : MonoBehaviour
    {
        public Transform BodyPivot;
        public Transform Torso;
        public Transform HeadPivot;
        public Renderer FaceRenderer;
        public Transform HairRoot;
        public Transform ArmL;
        public Transform ArmR;
        public Transform HandSlotL;
        public Transform HandSlotR;
        public Transform LegL;
        public Transform LegR;
        public Transform BadgeQuad;
        public Renderer BadgeRenderer;

        public Material FacePrimary;
        public Material FaceAlt;
        public Material FaceShock;
        public Material FaceAngry;

        public void SetFace(Material faceMat)
        {
            if (FaceRenderer != null && faceMat != null && FaceRenderer.sharedMaterial != faceMat)
                FaceRenderer.sharedMaterial = faceMat;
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
            if (Torso != null) Torso.localRotation = Quaternion.identity;
            if (HeadPivot != null) HeadPivot.localRotation = Quaternion.identity;
            if (ArmL != null) ArmL.localRotation = Quaternion.Euler(0f, 0f, 16f);
            if (ArmR != null) ArmR.localRotation = Quaternion.Euler(0f, 0f, -16f);
            if (LegL != null) LegL.localRotation = Quaternion.identity;
            if (LegR != null) LegR.localRotation = Quaternion.identity;
            SetBadge(null, 0f);
        }

        public void PoseIdleLively(float t, float phase = 0f)
        {
            ResetNeutral();
            float beat = Mathf.Abs(Mathf.Sin((t + phase) * 5.2f));
            if (BodyPivot != null)
            {
                BodyPivot.localPosition = new Vector3(0f, beat * 0.045f, 0f);
                BodyPivot.localScale = new Vector3(1f + 0.03f * (1f - beat), 1f - 0.03f * (1f - beat), 1f);
            }
            if (HeadPivot != null)
                HeadPivot.localRotation = Quaternion.Euler(Mathf.Sin((t + phase) * 2.6f) * 5f, Mathf.Sin((t + phase) * 1.9f) * 12f, 0f);
            if (ArmL != null) ArmL.localRotation = Quaternion.Euler(Mathf.Sin((t + phase) * 3.5f) * 14f, 0f, 18f);
            if (ArmR != null) ArmR.localRotation = Quaternion.Euler(-Mathf.Sin((t + phase) * 3.5f) * 14f, 0f, -18f);
            SetFace(FacePrimary);
        }

        public void PoseEatAndChat(float t, float phase = 0f)
        {
            ResetNeutral();
            float chew = Mathf.Abs(Mathf.Sin((t + phase) * 7.5f));
            float lift = Mathf.Max(0f, Mathf.Sin((t + phase) * 2.4f));
            if (BodyPivot != null)
                BodyPivot.localPosition = new Vector3(0f, -0.16f + chew * 0.025f, 0f);
            if (LegL != null) LegL.localRotation = Quaternion.Euler(-72f, 0f, 0f);
            if (LegR != null) LegR.localRotation = Quaternion.Euler(-72f, 0f, 0f);
            if (ArmR != null) ArmR.localRotation = Quaternion.Euler(-55f - lift * 48f, -15f, -12f);
            if (ArmL != null) ArmL.localRotation = Quaternion.Euler(-38f, 10f, 14f);
            if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(lift * 12f - 4f, Mathf.Sin(t * 2f + phase) * 10f, 0f);
            SetFace(FacePrimary);
        }

        public void PoseWorkCarryOrChop(float t, bool carryCrate)
        {
            ResetNeutral();
            if (carryCrate)
            {
                float step = Mathf.Sin(t * 7.5f);
                float bob = Mathf.Abs(step);
                if (BodyPivot != null)
                {
                    BodyPivot.localPosition = new Vector3(0f, bob * 0.06f, 0f);
                    BodyPivot.localRotation = Quaternion.Euler(8f, 0f, step * 3f);
                }
                if (ArmL != null) ArmL.localRotation = Quaternion.Euler(-68f, 14f, 8f);
                if (ArmR != null) ArmR.localRotation = Quaternion.Euler(-68f, -14f, -8f);
                if (LegL != null) LegL.localRotation = Quaternion.Euler(step * 28f, 0f, 0f);
                if (LegR != null) LegR.localRotation = Quaternion.Euler(-step * 28f, 0f, 0f);
            }
            else
            {
                float swing = Mathf.Sin(t * 6.8f);
                if (BodyPivot != null)
                {
                    BodyPivot.localPosition = new Vector3(0f, Mathf.Abs(swing) * 0.04f, 0f);
                    BodyPivot.localRotation = Quaternion.Euler(swing > 0f ? 12f * swing : -4f, 0f, 0f);
                }
                if (ArmR != null) ArmR.localRotation = Quaternion.Euler(-75f + swing * 58f, 0f, -10f);
                if (ArmL != null) ArmL.localRotation = Quaternion.Euler(-28f, 10f, 18f);
                if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(8f + swing * 6f, Mathf.Sin(t * 1.7f) * 8f, 0f);
            }
            SetFace(FaceAlt != null ? FaceAlt : FacePrimary);
        }

        public void PoseShockedJump(float localT, float phase = 0f)
        {
            ResetNeutral();
            float jump = localT < 0.45f ? Mathf.Sin((localT / 0.45f) * Mathf.PI) * 0.36f : 0f;
            float tremble = Mathf.Sin((localT + phase) * 42f) * 3.5f;
            if (BodyPivot != null)
            {
                BodyPivot.localPosition = new Vector3(0f, jump, 0f);
                BodyPivot.localScale = jump > 0.1f ? new Vector3(0.90f, 1.14f, 0.92f) : new Vector3(1.04f, 0.96f, 1.02f);
                BodyPivot.localRotation = Quaternion.Euler(-8f, tremble, 0f);
            }
            if (ArmL != null) ArmL.localRotation = Quaternion.Euler(-135f, 0f, 28f + tremble);
            if (ArmR != null) ArmR.localRotation = Quaternion.Euler(-135f, 0f, -28f - tremble);
            if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(-10f, tremble * 1.2f, 0f);
            SetFace(FaceShock != null ? FaceShock : FacePrimary);
        }

        public void PoseWomanScreamAlert(float t)
        {
            ResetNeutral();
            float vib = Mathf.Sin(t * 36f);
            float pulse = Mathf.Abs(Mathf.Sin(t * 9.5f));
            if (BodyPivot != null)
            {
                BodyPivot.localPosition = new Vector3(0f, pulse * 0.06f, 0f);
                BodyPivot.localScale = new Vector3(1f - pulse * 0.05f, 1f + pulse * 0.08f, 1f);
                BodyPivot.localRotation = Quaternion.Euler(-6f, vib * 2.5f, Mathf.Sin(t * 7f) * 4f);
            }
            // Classic Cuphead / Home-Alone cartoon alarm pose: hands framed near cheeks!
            if (ArmL != null) ArmL.localRotation = Quaternion.Euler(-118f, 28f, 34f + vib * 3f);
            if (ArmR != null) ArmR.localRotation = Quaternion.Euler(-118f, -28f, -34f - vib * 3f);
            if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(-8f + pulse * 6f, vib * 3f, 0f);
            if (HairRoot != null) HairRoot.localRotation = Quaternion.Euler(pulse * 5f, 0f, vib * 2.5f);
            SetFace(FaceShock != null ? FaceShock : FacePrimary);
        }

        public void PoseRun(float t, float speed = 14f, bool panicArms = false, bool armedHero = false)
        {
            ResetNeutral();
            float s = Mathf.Sin(t * speed);
            float bob = Mathf.Abs(s);
            if (BodyPivot != null)
            {
                BodyPivot.localPosition = new Vector3(0f, bob * 0.14f, 0f);
                BodyPivot.localRotation = Quaternion.Euler(armedHero ? 18f : (panicArms ? -6f : 14f), 0f, s * 4f);
                BodyPivot.localScale = bob > 0.6f ? new Vector3(0.94f, 1.07f, 0.96f) : new Vector3(1.06f, 0.94f, 1.04f);
            }
            if (LegL != null) LegL.localRotation = Quaternion.Euler(s * 52f, 0f, 0f);
            if (LegR != null) LegR.localRotation = Quaternion.Euler(-s * 52f, 0f, 0f);

            if (panicArms)
            {
                if (ArmL != null) ArmL.localRotation = Quaternion.Euler(-148f + s * 22f, 0f, 26f);
                if (ArmR != null) ArmR.localRotation = Quaternion.Euler(-148f - s * 22f, 0f, -26f);
                SetFace(FaceShock != null ? FaceShock : FacePrimary);
            }
            else if (armedHero)
            {
                // Left arm holds barrel lid shield forward; Right arm raises stick dynamically!
                if (ArmL != null) ArmL.localRotation = Quaternion.Euler(-68f + s * 10f, 24f, 18f);
                if (ArmR != null) ArmR.localRotation = Quaternion.Euler(-118f - s * 14f, -12f, -24f);
                if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(-10f, 0f, 0f);
                SetFace(FaceAngry != null ? FaceAngry : FacePrimary);
            }
            else
            {
                if (ArmL != null) ArmL.localRotation = Quaternion.Euler(-s * 46f, 0f, 16f);
                if (ArmR != null) ArmR.localRotation = Quaternion.Euler(s * 46f, 0f, -16f);
                SetFace(FaceAlt != null ? FaceAlt : FacePrimary);
            }
        }

        public void PoseFightClashes(float t, float phase = 0f, bool isRaider = false)
        {
            ResetNeutral();
            float swing = Mathf.Sin((t + phase) * 10.5f);
            if (BodyPivot != null)
            {
                BodyPivot.localPosition = new Vector3(0f, Mathf.Abs(swing) * 0.08f, 0f);
                BodyPivot.localRotation = Quaternion.Euler(swing * 12f, swing * 15f, 0f);
            }
            if (ArmR != null) ArmR.localRotation = Quaternion.Euler(-85f + swing * 65f, -10f, -18f);
            if (ArmL != null) ArmL.localRotation = Quaternion.Euler(-45f - swing * 20f, 20f, 22f);
            if (LegL != null) LegL.localRotation = Quaternion.Euler(-20f + swing * 18f, 0f, 0f);
            if (LegR != null) LegR.localRotation = Quaternion.Euler(20f - swing * 18f, 0f, 0f);
            SetFace(isRaider ? FacePrimary : (FaceAngry != null ? FaceAngry : FaceShock));
        }

        public void PoseRaiderSackStruggle(float t, bool shovingDown, float tieProgress = 0f)
        {
            ResetNeutral();
            if (!shovingDown)
            {
                float tug = Mathf.Sin(t * 16f);
                if (BodyPivot != null)
                {
                    BodyPivot.localPosition = new Vector3(0f, Mathf.Abs(tug) * 0.07f, 0f);
                    BodyPivot.localRotation = Quaternion.Euler(-10f + tug * 12f, tug * 8f, tug * 5f);
                }
                if (ArmL != null) ArmL.localRotation = Quaternion.Euler(-78f + tug * 25f, 22f, 14f);
                if (ArmR != null) ArmR.localRotation = Quaternion.Euler(-92f - tug * 30f, -22f, -14f);
                if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(12f - tug * 10f, 0f, 0f);
            }
            else
            {
                float shove = Mathf.Sin(tieProgress * Mathf.PI * 3f);
                if (BodyPivot != null)
                {
                    BodyPivot.localPosition = new Vector3(0f, -0.08f * Mathf.Clamp01(tieProgress * 2f), 0f);
                    BodyPivot.localRotation = Quaternion.Euler(22f, shove * 8f, 0f);
                }
                if (ArmL != null) ArmL.localRotation = Quaternion.Euler(-65f + shove * 24f, 28f, 10f);
                if (ArmR != null) ArmR.localRotation = Quaternion.Euler(-65f - shove * 24f, -28f, -10f);
            }
            SetFace(FacePrimary);
        }

        public void PoseSearchDesperate(float t, bool spottedTarget)
        {
            ResetNeutral();
            if (!spottedTarget)
            {
                float scan = Mathf.Sin(t * 5.2f);
                if (BodyPivot != null)
                {
                    BodyPivot.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(t * 9f)) * 0.05f, 0f);
                    BodyPivot.localRotation = Quaternion.Euler(6f, scan * 36f, 0f);
                }
                if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(-4f, scan * 28f, 0f);
                // Hand shading brow searching + calling out
                if (ArmR != null) ArmR.localRotation = Quaternion.Euler(-112f, -24f, -18f);
                if (ArmL != null) ArmL.localRotation = Quaternion.Euler(-42f, 12f, 22f);
                SetFace(FaceAlt != null ? FaceAlt : FacePrimary);
            }
            else
            {
                PoseShockedJump(0.22f);
            }
        }
    }
}
