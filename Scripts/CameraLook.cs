using UnityEngine;
using UnityEngine.InputSystem;

public class CameraLook : MonoBehaviour
{
    public float sensitivity = 0.2f;   // Adjusted because we removed deltaTime
    public Transform playerBody;

    private float xRotation = 0f;
    private Vector2 lookInput;
    private bool isAiming = false;

    void Update()
    {
        HandleLook();
    }

    public void OnLook(InputAction.CallbackContext ctx)
    {
        lookInput = ctx.ReadValue<Vector2>();
    }

    public void OnAim(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) isAiming = true;
        if (ctx.canceled) isAiming = false;
    }

    void HandleLook()
    {
        if (!isAiming)
            return;

        // DEADZONE FIX — prevents slow drifting
        if (lookInput.sqrMagnitude < 0.00001f)
            return;

        // REMOVE deltaTime — this fixes drifting
        float mouseX = lookInput.x * sensitivity;
        float mouseY = lookInput.y * sensitivity;

        // Horizontal rotation on the PLAYER
        playerBody.Rotate(Vector3.up * mouseX);

        // Vertical rotation on the CAMERA
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}
