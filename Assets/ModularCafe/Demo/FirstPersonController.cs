using UnityEngine;
using UnityEngine.InputSystem;

namespace ModularCafe.Demo
{
    /// <summary>
    /// Self-contained first person controller for the demo scene (no character, no animation).
    /// Add to an empty GameObject at the spawn point. It adds a CharacterController and
    /// creates its own eye camera if none is assigned. Requires the Input System package.
    /// Controls: WASD/left stick move, mouse/right stick look, Shift sprint, Ctrl crouch-speed,
    /// Space jump, Esc frees the cursor, left click recaptures it.
    /// Tunables follow the same structure as a typical ground locomotion + camera rig setup.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        [Header("Speed")]
        public float maxSpeed = 3.5f;
        public float sprintMultiplier = 1.7f;
        [Range(0f, 1f)] public float backwardSpeedMultiplier = 0.8f;
        [Range(0f, 1f)] public float strafeSpeedMultiplier = 0.9f;
        [Range(0f, 1f)] public float crouchSpeedMultiplier = 0.5f;

        [Header("Control")]
        public float acceleration = 40f;
        public float deceleration = 30f;
        [Range(0f, 1f)] public float airControl = 0.3f;
        [Range(0f, 1f)] public float airDeceleration = 0.05f;

        [Header("Gravity / Jump")]
        public float gravity = -9.81f;
        public float fallGravityMultiplier = 1.8f;
        public float maxFallSpeed = 55f;
        public float jumpHeight = 1.0f;

        [Header("Look")]
        public Camera cam;
        public float eyeHeight = 1.6f;
        public float sensitivity = 0.1f;
        public float stickSensitivity = 180f;
        [Range(-89f, 0f)] public float minPitch = -89f;
        [Range(0f, 89f)] public float maxPitch = 89f;
        public bool lockCursor = true;

        CharacterController cc;
        InputAction move, look, sprint, crouch, jump;
        float yaw, pitch, vertVel;
        Vector3 planarVel;

        void Awake()
        {
            cc = GetComponent<CharacterController>();
            cc.height = 1.8f; cc.radius = 0.3f; cc.center = new Vector3(0f, 0.9f - cc.skinWidth, 0f); // so feet rest at y = 0, not skinWidth above the floor
            cc.stepOffset = 0.3f;

            if (!cam)
            {
                var go = new GameObject("FirstPersonCamera");
                go.transform.SetParent(transform, false);
                cam = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
                go.tag = "MainCamera";
                foreach (var c in FindObjectsByType<Camera>(FindObjectsSortMode.None))
                    if (c != cam && c.CompareTag("MainCamera")) c.gameObject.SetActive(false);
            }
            else if (!cam.transform.IsChildOf(transform)) cam.transform.SetParent(transform, true);
            cam.transform.localPosition = new Vector3(0f, eyeHeight, 0f);
            if (!cam.CompareTag("MainCamera")) cam.tag = "MainCamera";
            foreach (var c in FindObjectsByType<Camera>(FindObjectsSortMode.None))
                if (c != cam && c.enabled && c.targetTexture == null) c.gameObject.SetActive(false);
            foreach (var al in FindObjectsByType<AudioListener>(FindObjectsSortMode.None))
                if (al.gameObject != cam.gameObject) al.enabled = false;
            if (!cam.TryGetComponent<AudioListener>(out _)) cam.gameObject.AddComponent<AudioListener>();
            yaw = transform.eulerAngles.y;
            float p0 = cam.transform.localEulerAngles.x;
            pitch = p0 > 180f ? p0 - 360f : p0;

            move = new InputAction("Move", InputActionType.Value);
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            move.AddBinding("<Gamepad>/leftStick");
            look = new InputAction("Look", InputActionType.Value);
            look.AddBinding("<Mouse>/delta");
            look.AddBinding("<Gamepad>/rightStick");
            sprint = new InputAction("Sprint", InputActionType.Button);
            sprint.AddBinding("<Keyboard>/leftShift"); sprint.AddBinding("<Gamepad>/leftStickPress");
            crouch = new InputAction("Crouch", InputActionType.Button);
            crouch.AddBinding("<Keyboard>/leftCtrl"); crouch.AddBinding("<Gamepad>/buttonEast");
            jump = new InputAction("Jump", InputActionType.Button);
            jump.AddBinding("<Keyboard>/space"); jump.AddBinding("<Gamepad>/buttonSouth");
        }

        void OnEnable()
        {
            move.Enable(); look.Enable(); sprint.Enable(); crouch.Enable(); jump.Enable();
            SetCursor(lockCursor);
        }

        void OnDisable()
        {
            move.Disable(); look.Disable(); sprint.Disable(); crouch.Disable(); jump.Disable();
            SetCursor(false);
        }

        static void SetCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) SetCursor(false);
            else if (lockCursor && Cursor.lockState != CursorLockMode.Locked &&
                     Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) SetCursor(true);

            // Look
            Vector2 l = look.ReadValue<Vector2>();
            bool mouse = Mouse.current != null && l == Mouse.current.delta.ReadValue();
            if (!mouse || Cursor.lockState == CursorLockMode.Locked)
            {
                float k = mouse ? sensitivity : stickSensitivity * Time.deltaTime;
                yaw += l.x * k;
                pitch = Mathf.Clamp(pitch - l.y * k, minPitch, maxPitch);
            }
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            // Ground movement
            Vector2 m = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
            bool grounded = cc.isGrounded;
            float fwd = m.y >= 0f ? 1f : backwardSpeedMultiplier;
            float mult = Mathf.Lerp(fwd, strafeSpeedMultiplier, Mathf.Abs(m.x));
            if (sprint.IsPressed()) mult *= sprintMultiplier;
            if (crouch.IsPressed()) mult *= crouchSpeedMultiplier;

            Vector3 wish = transform.TransformDirection(new Vector3(m.x, 0f, m.y)) * (maxSpeed * mult);
            bool hasInput = m.sqrMagnitude > 0.0001f;
            float rate = hasInput ? acceleration : deceleration;
            rate *= grounded ? 1f : (hasInput ? airControl : airDeceleration);
            planarVel = Vector3.MoveTowards(planarVel, wish, rate * Time.deltaTime);

            // Gravity / jump
            if (grounded && vertVel < 0f) vertVel = -2f;
            if (grounded && jump.WasPressedThisFrame()) vertVel = Mathf.Sqrt(jumpHeight * -2f * gravity);
            float g = gravity * (vertVel < 0f ? fallGravityMultiplier : 1f);
            vertVel += g * Time.deltaTime;
            if (maxFallSpeed > 0f) vertVel = Mathf.Max(vertVel, -maxFallSpeed);

            cc.Move((planarVel + Vector3.up * vertVel) * Time.deltaTime);
        }

        void LateUpdate()
        {
            // Applied last so nothing else (animators, other scripts) can reset the view.
            cam.transform.localPosition = new Vector3(0f, eyeHeight, 0f);
            cam.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }
}
