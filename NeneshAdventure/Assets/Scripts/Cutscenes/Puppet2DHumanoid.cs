using UnityEngine;
using UnityEngine.Rendering;

namespace NeneshAdventure.Cutscenes
{
    /// <summary>
    /// 100% 2D articulated cutout puppet rig (Cuphead x Hi-Fi Rush style) using SpriteRenderers.
    /// Every pose is a pure deterministic function of time for frame-accurate narrator/voice synchronization.
    /// </summary>
    public class Puppet2DHumanoid : MonoBehaviour
    {
        public Transform BodyRoot;
        public SpriteRenderer TorsoSR;
        public Transform HeadPivot;
        public SpriteRenderer HeadSR;
        public Transform HairBackPivot;
        public Transform ArmLPivot;
        public Transform ArmRPivot;
        public SpriteRenderer HandPropL;
        public SpriteRenderer HandPropR;
        public Transform LegLPivot;
        public Transform LegRPivot;
        public SpriteRenderer BadgeSR;

        [Header("2D Head Expression Variants")]
        public Sprite HeadCalm;
        public Sprite HeadAltA;
        public Sprite HeadAltB;
        public Sprite HeadShock;
        public Sprite HeadAngry;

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

            // Enforce strict view-space Z depth alongside global sortingOrder so URP 3D always sorts parts faithfully!
            var tp = transform.position;
            transform.position = new Vector3(tp.x, tp.y, -order * 0.04f);

            SetSR(ArmRPivot, b + 1, 0.006f);      // Behind Torso (child of Torso)
            SetSR(LegLPivot, b + 2, -0.004f);
            SetSR(LegRPivot, b + 3, -0.006f);
            SetSR(HairBackPivot, b + 3, 0.003f);  // Behind Torso & Head (child of Torso)
            if (TorsoSR != null) { TorsoSR.sortingOrder = b + 4; SetLocalZ(TorsoSR.transform, -0.008f); }
            if (HeadSR != null) { HeadSR.sortingOrder = b + 6; SetLocalZ(HeadSR.transform, -0.012f); }
            SetSR(ArmLPivot, b + 7, -0.014f);
            if (HandPropR != null) { HandPropR.sortingOrder = b + 8; SetLocalZ(HandPropR.transform, -0.022f); }
            if (HandPropL != null) { HandPropL.sortingOrder = b + 9; SetLocalZ(HandPropL.transform, -0.004f); }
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

        public void SetHead(Sprite sprite)
        {
            if (HeadSR != null && sprite != null && HeadSR.sprite != sprite)
                HeadSR.sprite = sprite;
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

        public void SetTint(Color c)
        {
            if (TorsoSR != null) TorsoSR.color = c;
            if (HeadSR != null) HeadSR.color = c;
            if (ArmLPivot != null)
            {
                var sr = ArmLPivot.GetComponent<SpriteRenderer>();
                if (sr != null) sr.color = c;
            }
            if (ArmRPivot != null)
            {
                var sr = ArmRPivot.GetComponent<SpriteRenderer>();
                if (sr != null) sr.color = c;
            }
            if (LegLPivot != null)
            {
                var sr = LegLPivot.GetComponent<SpriteRenderer>();
                if (sr != null) sr.color = c;
            }
            if (LegRPivot != null)
            {
                var sr = LegRPivot.GetComponent<SpriteRenderer>();
                if (sr != null) sr.color = c;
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
            if (HairBackPivot != null) HairBackPivot.localRotation = Quaternion.identity;
            if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, -10f);
            if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 10f);
            if (LegLPivot != null) LegLPivot.localRotation = Quaternion.identity;
            if (LegRPivot != null) LegRPivot.localRotation = Quaternion.identity;
            SetBadge(null, 0f);
        }

        public void PoseIdle2D(float t, float phase = 0f)
        {
            ResetNeutral();
            float beat = Mathf.Abs(Mathf.Sin((t + phase) * 5.0f));
            ApplySquash(1f + 0.03f * (1f - beat), 1f - 0.03f * (1f - beat));
            if (BodyRoot != null) BodyRoot.localPosition = new Vector3(0f, beat * 0.04f, 0f);
            if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin((t + phase) * 2.4f) * 5f);
            if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, -12f + Mathf.Sin((t + phase) * 3.2f) * 8f);
            if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 12f - Mathf.Sin((t + phase) * 3.2f) * 8f);
            SetHead(HeadCalm);
        }

        public void PoseEatAtBench2D(float t, float phase = 0f)
        {
            ResetNeutral();
            float chew = Mathf.Abs(Mathf.Sin((t + phase) * 7.2f));
            float lift = Mathf.Max(0f, Mathf.Sin((t + phase) * 2.5f));
            if (BodyRoot != null) BodyRoot.localPosition = new Vector3(0f, chew * 0.025f, 0f);
            // Legs tucked gently under bench
            if (LegLPivot != null) LegLPivot.localRotation = Quaternion.Euler(0f, 0f, 18f);
            if (LegRPivot != null) LegRPivot.localRotation = Quaternion.Euler(0f, 0f, 22f);
            if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 45f + lift * 48f);
            if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, -24f);
            if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(0f, 0f, -lift * 8f);
            SetHead(HeadCalm);
        }

        public void PoseSmithHammer2D(float t)
        {
            ResetNeutral();
            float swing = Mathf.Sin(t * 7.2f);
            if (BodyRoot != null) BodyRoot.localRotation = Quaternion.Euler(0f, 0f, -swing * 6f);
            if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 95f - swing * 68f);
            if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, -28f);
            if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(0f, 0f, -6f + swing * 5f);
            SetHead(HeadAltA != null ? HeadAltA : HeadCalm);
        }

        public void PoseCarryBarrel2D(float t, float speed = 7.5f)
        {
            ResetNeutral();
            float s = Mathf.Sin(t * speed);
            float b = Mathf.Abs(s);
            if (BodyRoot != null)
            {
                BodyRoot.localPosition = new Vector3(0f, b * 0.06f, 0f);
                BodyRoot.localRotation = Quaternion.Euler(0f, 0f, -4f + s * 3f);
            }
            if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, 38f);
            if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 48f);
            if (LegLPivot != null) LegLPivot.localRotation = Quaternion.Euler(0f, 0f, s * 26f);
            if (LegRPivot != null) LegRPivot.localRotation = Quaternion.Euler(0f, 0f, -s * 26f);
            SetHead(HeadAltA != null ? HeadAltA : HeadCalm);
        }

        public void PoseWalkRun2D(float t, float speed = 13f, bool panicArms = false)
        {
            ResetNeutral();
            float s = Mathf.Sin(t * speed);
            float b = Mathf.Abs(s);
            if (BodyRoot != null)
            {
                BodyRoot.localPosition = new Vector3(0f, b * 0.08f, 0f);
                BodyRoot.localRotation = Quaternion.Euler(0f, 0f, (panicArms ? 6f : -10f) + s * 4f);
            }
            ApplySquash(1f - b * 0.04f, 1f + b * 0.05f);
            if (LegLPivot != null) LegLPivot.localRotation = Quaternion.Euler(0f, 0f, s * 28f);
            if (LegRPivot != null) LegRPivot.localRotation = Quaternion.Euler(0f, 0f, -s * 28f);

            if (panicArms)
            {
                if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, -138f + s * 22f);
                if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 138f - s * 22f);
                SetHead(HeadShock != null ? HeadShock : HeadCalm);
            }
            else
            {
                if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, -s * 42f);
                if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, s * 42f);
                SetHead(HeadAltA != null ? HeadAltA : HeadCalm);
            }
        }

        public void PoseShockJump2D(float localT, float phase = 0f, Sprite badgeSprite = null)
        {
            ResetNeutral();
            float jump = localT < 0.48f ? Mathf.Sin((localT / 0.48f) * Mathf.PI) * 0.42f : 0f;
            float vib = Mathf.Sin((localT + phase) * 44f) * 3.0f;
            if (BodyRoot != null)
            {
                BodyRoot.localPosition = new Vector3(0f, jump, 0f);
                BodyRoot.localRotation = Quaternion.Euler(0f, 0f, vib);
            }
            ApplySquash(jump > 0.1f ? 0.91f : 1.05f, jump > 0.1f ? 1.12f : 0.95f);
            if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, -142f + vib);
            if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 142f - vib);
            SetHead(HeadShock != null ? HeadShock : HeadCalm);
            if (badgeSprite != null) SetBadge(badgeSprite, 0.72f);
        }

        public void PoseWomanScreamAnimated2D(float t, Sprite badgeSprite = null)
        {
            ResetNeutral();
            float pulse = Mathf.Abs(Mathf.Sin(t * 9.5f));
            float vib = Mathf.Sin(t * 36f);
            if (BodyRoot != null)
            {
                BodyRoot.localPosition = new Vector3(0f, pulse * 0.08f, 0f);
                BodyRoot.localRotation = Quaternion.Euler(0f, 0f, vib * 2.5f);
            }
            ApplySquash(1f - pulse * 0.05f, 1f + pulse * 0.07f);
            // Hands raised comfortably out & beside cheeks in classic cartoon alarm scream without hiding face/arms!
            if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, -122f + vib * 6f);
            if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 122f - vib * 6f);
            if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(0f, 0f, vib * 3.5f);
            if (HairBackPivot != null) HairBackPivot.localRotation = Quaternion.Euler(0f, 0f, -vib * 4f);

            // Alternate between ScreamA and ScreamB mouth openings!
            bool openWide = Mathf.Sin(t * 18f) > 0f;
            SetHead(openWide && HeadAltB != null ? HeadAltB : (HeadShock != null ? HeadShock : HeadCalm));
            if (badgeSprite != null) SetBadge(badgeSprite, 0.78f);
        }

        public void PoseSearchDesperate2D(float t, bool spotted, Sprite badgeSprite = null)
        {
            ResetNeutral();
            if (!spotted)
            {
                float scan = Mathf.Sin(t * 5.0f);
                SetFacingRight(scan >= 0f);
                if (BodyRoot != null) BodyRoot.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(t * 8f)) * 0.05f, 0f);
                if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 128f); // hand shading brow!
                if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, -26f);
                if (HeadPivot != null) HeadPivot.localRotation = Quaternion.Euler(0f, 0f, scan * 8f);
                SetHead(HeadAltA != null ? HeadAltA : HeadCalm);
            }
            else
            {
                SetFacingRight(true);
                PoseShockJump2D(0.24f, 0f, badgeSprite);
            }
        }

        public void PoseSwordClash2D(float t, float phase = 0f, bool isRaider = false)
        {
            ResetNeutral();
            float swing = Mathf.Sin((t + phase) * 11f);
            if (BodyRoot != null)
            {
                BodyRoot.localPosition = new Vector3(0f, Mathf.Abs(swing) * 0.08f, 0f);
                BodyRoot.localRotation = Quaternion.Euler(0f, 0f, -swing * 10f);
            }
            if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 92f - swing * 64f);
            if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, -35f + swing * 18f);
            if (LegLPivot != null) LegLPivot.localRotation = Quaternion.Euler(0f, 0f, 22f);
            if (LegRPivot != null) LegRPivot.localRotation = Quaternion.Euler(0f, 0f, -22f);
            SetHead(isRaider ? HeadCalm : (HeadAngry != null ? HeadAngry : HeadShock));
        }

        public void PoseSackWrestle2D(float t, bool shovingDown, float tieProgress = 0f)
        {
            ResetNeutral();
            if (!shovingDown)
            {
                float tug = Mathf.Sin(t * 16f);
                if (BodyRoot != null)
                {
                    BodyRoot.localPosition = new Vector3(0f, Mathf.Abs(tug) * 0.06f, 0f);
                    BodyRoot.localRotation = Quaternion.Euler(0f, 0f, tug * 8f);
                }
                if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, 68f + tug * 24f);
                if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 88f - tug * 28f);
            }
            else
            {
                float shove = Mathf.Sin(tieProgress * Mathf.PI * 3f);
                if (BodyRoot != null)
                {
                    BodyRoot.localPosition = new Vector3(0f, -0.06f * Mathf.Clamp01(tieProgress * 2f), 0f);
                    BodyRoot.localRotation = Quaternion.Euler(0f, 0f, 14f + shove * 5f);
                }
                if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, 44f + shove * 22f);
                if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 52f - shove * 22f);
            }
            SetHead(HeadCalm);
        }

        public void PoseNeneshGrabWeapons2D(float t, float localT)
        {
            ResetNeutral();
            SetFacingRight(true);
            SetHead(HeadAngry != null ? HeadAngry : HeadCalm);

            if (localT < 1.25f)
            {
                // Reach left down toward barrel lid
                float bend = Mathf.Sin((localT / 1.25f) * Mathf.PI);
                if (BodyRoot != null) BodyRoot.localRotation = Quaternion.Euler(0f, 0f, -bend * 18f);
                if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, 25f + bend * 42f);
                if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 14f);
            }
            else if (localT < 2.25f)
            {
                // Hold barrel lid in left hand & reach right for sturdy stick!
                float bend = Mathf.Sin(((localT - 1.25f) / 1.0f) * Mathf.PI);
                if (BodyRoot != null) BodyRoot.localRotation = Quaternion.Euler(0f, 0f, -bend * 16f);
                if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, 74f);
                if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 30f + bend * 38f);
            }
            else
            {
                // Heroic battle-ready pop with lid forward & forest stick angled forward-up!
                float pop = Mathf.Clamp01((localT - 2.25f) / 0.35f);
                ApplySquash(1f + 0.05f * pop, 1f + 0.05f * pop);
                if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, 76f);
                if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 92f * pop);
            }
        }

        public void PoseNeneshHeroSprint2D(float stridePhase)
        {
            ResetNeutral();
            SetFacingRight(true);
            float s = Mathf.Sin(stridePhase * 13.5f);
            float b = Mathf.Abs(s);
            if (BodyRoot != null)
            {
                BodyRoot.localPosition = new Vector3(0f, b * 0.16f, 0f);
                BodyRoot.localRotation = Quaternion.Euler(0f, 0f, -14f);
            }
            ApplySquash(1f - b * 0.04f, 1f + b * 0.06f);
            if (LegLPivot != null) LegLPivot.localRotation = Quaternion.Euler(0f, 0f, s * 34f);
            if (LegRPivot != null) LegRPivot.localRotation = Quaternion.Euler(0f, 0f, -s * 34f);
            // Barrel lid shield clearly visible in front, stick pointed forward-up clear of head!
            if (ArmLPivot != null) ArmLPivot.localRotation = Quaternion.Euler(0f, 0f, 70f + s * 8f);
            if (ArmRPivot != null) ArmRPivot.localRotation = Quaternion.Euler(0f, 0f, 74f - s * 8f);
            SetHead(HeadAngry != null ? HeadAngry : HeadCalm);
        }

        void ApplySquash(float sx, float sy)
        {
            if (BodyRoot == null) return;
            float dir = BodyRoot.localScale.x < 0f ? -1f : 1f;
            BodyRoot.localScale = new Vector3(dir * sx, sy, 1f);
        }
    }
}
