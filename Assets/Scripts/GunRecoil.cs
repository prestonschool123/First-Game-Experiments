
using UnityEngine;

public class GunRecoil : MonoBehaviour
{
    [Header("Recoil Position")]
    public float recoilDistance = 0.04f;

    [Header("Recoil Rotation")]
    public float recoilAngle = 5f;

    [Header("Recoil Speed")]
    public float recoverySpeed = 12f;

    public float recoilSnappiness = 25f;

    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private Vector3 currentPosition;
    private Vector3 currentRotation;

    private Vector3 positionVelocity;
    private Vector3 rotationVelocity;

    void Start()
    {
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
    }

    void LateUpdate()
    {
        // Smoothly recover from recoil.
        currentPosition = Vector3.SmoothDamp(
            currentPosition,
            Vector3.zero,
            ref positionVelocity,
            1f / recoverySpeed,
            Mathf.Infinity,
            Time.deltaTime
        );

        currentRotation = Vector3.SmoothDamp(
            currentRotation,
            Vector3.zero,
            ref rotationVelocity,
            1f / recoverySpeed,
            Mathf.Infinity,
            Time.deltaTime
        );

        // Apply recoil relative to the original position.
        transform.localPosition =
            originalPosition + currentPosition;

        transform.localRotation =
            originalRotation * Quaternion.Euler(currentRotation);
    }

    public void ApplyRecoil()
    {
        // Kick the pistol backward.
        currentPosition += new Vector3(
            0f,
            0f,
            -recoilDistance
        );

        // Kick the barrel upward.
        currentRotation += new Vector3(
            -recoilAngle,
            0f,
            0f
        );
    }
}
