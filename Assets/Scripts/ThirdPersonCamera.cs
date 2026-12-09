using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5.0f; // Distance behind the sphere
    public float height = 2.0f; // Height above the sphere
    public float mouseSensitivity = 2.0f;
    public float rotationSmoothTime = 0.12f;

    private float rotX;
    private float rotY;
    private Vector3 currentRotation;
    private Vector3 rotationVelocity;

    void LateUpdate()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        if (!target) return;

        // Get mouse input
        rotX += Input.GetAxis("Mouse X") * mouseSensitivity;
        rotY -= Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Clamp vertical angle
        rotY = Mathf.Clamp(rotY, -35f, 60f);

        // Smooth camera rotation
        Vector3 nextRotation = new Vector3(rotY, rotX);
        currentRotation = Vector3.SmoothDamp(currentRotation, nextRotation, ref rotationVelocity, rotationSmoothTime);

        transform.eulerAngles = currentRotation;

        // Position camera behind the target
        transform.position = target.position - (transform.forward * distance) + (Vector3.up * height);
    }
}