using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Transform leftArm;
    [SerializeField] private Transform rightArm;
    [SerializeField] private Transform leftLeg;
    [SerializeField] private Transform rightLeg;
    [SerializeField] private GameObject shieldVisual;
    [SerializeField] private float swingSpeed = 12f;
    [SerializeField] private float maxSwingAngle = 45f;

    private float runCycle;

    public void UpdateAnimation(bool isPlaying, bool isGrounded, bool isSliding, float speedRatio, bool hasShield)
    {
        if (shieldVisual != null && shieldVisual.activeSelf != hasShield)
            shieldVisual.SetActive(hasShield);

        if (!isPlaying)
        {
            ResetLimbs();
            return;
        }

        if (!isGrounded)
        {
            SetLimbAngles(35f, -35f, -25f, 25f);
            return;
        }

        if (isSliding)
        {
            SetLimbAngles(-50f, -50f, 30f, 30f);
            return;
        }

        runCycle += Time.deltaTime * swingSpeed * Mathf.Lerp(0.85f, 1.5f, speedRatio);
        float angle = Mathf.Sin(runCycle) * maxSwingAngle;
        SetLimbAngles(angle, -angle, -angle, angle);
    }

    private void ResetLimbs()
    {
        SetLimbAngles(0f, 0f, 0f, 0f);
    }

    private void SetLimbAngles(float lArm, float rArm, float lLeg, float rLeg)
    {
        if (leftArm != null) leftArm.localRotation = Quaternion.Euler(lArm, 0f, 0f);
        if (rightArm != null) rightArm.localRotation = Quaternion.Euler(rArm, 0f, 0f);
        if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(lLeg, 0f, 0f);
        if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(rLeg, 0f, 0f);
    }
}
