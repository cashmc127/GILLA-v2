using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Keyboard and mouse locomotion for the desktop build.
/// Attach to a desktop player root with a CharacterController and assign its camera.
/// Keep this component disabled on the XR player prefab.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public sealed class GillaDesktopController : MonoBehaviour
{
    [Header("View")]
    [SerializeField] private Transform view;
    [SerializeField] private float mouseSensitivity = 0.10f;
    [SerializeField] private float maxLookAngle = 85f;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -22f;

    private CharacterController controller;
    private float pitch;
    private float verticalSpeed;
    private bool cursorLocked;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (view == null && Camera.main != null)
            view = Camera.main.transform;
    }

    private void OnEnable() => SetCursorLocked(true);
    private void OnDisable() => SetCursorLocked(false);

    private void Update()
    {
        if (Keyboard.current == null || Mouse.current == null) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            SetCursorLocked(false);
        if (Mouse.current.leftButton.wasPressedThisFrame && !cursorLocked)
            SetCursorLocked(true);
        if (!cursorLocked || view == null) return;

        Look();
        Move();
    }

    private void Look()
    {
        Vector2 delta = Mouse.current.delta.ReadValue() * mouseSensitivity;
        transform.Rotate(Vector3.up, delta.x, Space.World);
        pitch = Mathf.Clamp(pitch - delta.y, -maxLookAngle, maxLookAngle);
        view.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void Move()
    {
        Vector2 input = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) input.y += 1f;
        if (Keyboard.current.sKey.isPressed) input.y -= 1f;
        if (Keyboard.current.dKey.isPressed) input.x += 1f;
        if (Keyboard.current.aKey.isPressed) input.x -= 1f;
        input = Vector2.ClampMagnitude(input, 1f);

        bool grounded = controller.isGrounded;
        if (grounded && verticalSpeed < 0f) verticalSpeed = -2f;
        if (grounded && Keyboard.current.spaceKey.wasPressedThisFrame)
            verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalSpeed += gravity * Time.deltaTime;
        float speed = Keyboard.current.leftShiftKey.isPressed ? sprintSpeed : walkSpeed;
        Vector3 horizontal = (transform.right * input.x + transform.forward * input.y) * speed;
        controller.Move((horizontal + Vector3.up * verticalSpeed) * Time.deltaTime);
    }

    private void SetCursorLocked(bool locked)
    {
        cursorLocked = locked;
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}