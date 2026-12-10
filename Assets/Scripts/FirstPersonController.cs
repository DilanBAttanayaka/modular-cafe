using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("References")]
    public Transform cameraPivot;

    [Header("Movement")]
    public float walkSpeed = 3.5f;
    public float sprintSpeed = 6f;
    public float jumpHeight = 1.0f;
    public float gravity = -20f;
    public float acceleration = 12f;

    [Header("Look")]
    public float mouseSensitivity = 0.1f;
    public float gamepadSensitivity = 120f;
    public float maxPitch = 85f;

    CharacterController cc;
    InputAction move, look, jump, sprint;
    Vector3 planarVel;
    float vertVel, pitch;

    void Awake()
    {
        cc = GetComponent<CharacterController>();

        move = new InputAction("Move", InputActionType.Value);
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        move.AddBinding("<Gamepad>/leftStick");

        look = new InputAction("Look", InputActionType.Value);
        look.AddBinding("<Mouse>/delta");
        look.AddBinding("<Gamepad>/rightStick");

        jump = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        jump.AddBinding("<Gamepad>/buttonSouth");
        sprint = new InputAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
        sprint.AddBinding("<Gamepad>/leftStickPress");
    }

    void OnEnable()
    {
        move.Enable(); look.Enable(); jump.Enable(); sprint.Enable();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        move.Disable(); look.Disable(); jump.Disable(); sprint.Disable();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (Cursor.lockState == CursorLockMode.Locked) Look();
        Move();
    }

    void Look()
    {
        Vector2 d = look.ReadValue<Vector2>();
        bool usingPad = Gamepad.current != null && Mathf.Abs(Gamepad.current.rightStick.ReadValue().sqrMagnitude) > 0.01f;
        d *= usingPad ? gamepadSensitivity * Time.deltaTime : mouseSensitivity;
        transform.Rotate(0f, d.x, 0f);
        pitch = Mathf.Clamp(pitch - d.y, -maxPitch, maxPitch);
        if (cameraPivot) cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void Move()
    {
        Vector2 input = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
        float speed = sprint.IsPressed() ? sprintSpeed : walkSpeed;
        Vector3 target = (transform.right * input.x + transform.forward * input.y) * speed;
        planarVel = Vector3.Lerp(planarVel, target, 1f - Mathf.Exp(-acceleration * Time.deltaTime));

        if (cc.isGrounded && vertVel < 0f) vertVel = -2f;
        if (cc.isGrounded && jump.WasPressedThisFrame())
            vertVel = Mathf.Sqrt(jumpHeight * -2f * gravity);
        vertVel += gravity * Time.deltaTime;

        cc.Move((planarVel + Vector3.up * vertVel) * Time.deltaTime);
    }
}
