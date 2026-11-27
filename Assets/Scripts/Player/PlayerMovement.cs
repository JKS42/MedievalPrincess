using UnityEngine;
using UnityEngine.InputSystem;

// Setup: Capsule (or model) + CharacterController + this script.
// Optional: add Player Input with Actions = InputSystem_Actions, Default Map = Player
// (any Behavior works — this script reads actions directly).
// Or assign Input Actions on this component. Otherwise WASD / Space / Left Shift are used.
// Assign Camera Transform, or leave empty to use Camera.main / world axes.
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float sprintMultiplier = 1.6f;
    [SerializeField] float jumpHeight = 1.2f;
    [SerializeField] float gravity = -20f;
    [SerializeField] float rotationSpeed = 10f;
    [SerializeField] Transform cameraTransform;
    [SerializeField] InputActionAsset inputActions;

    public bool IsSprinting { get; private set; }

    CharacterController controller;
    InputAction moveAction;
    InputAction jumpAction;
    InputAction sprintAction;
    Vector3 velocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        ResolveCamera();
        ResolveActions();
    }

    void OnEnable()
    {
        moveAction?.Enable();
        jumpAction?.Enable();
        sprintAction?.Enable();
    }

    void OnDisable()
    {
        moveAction?.Disable();
        jumpAction?.Disable();
        sprintAction?.Disable();
    }

    void Update()
    {
        if (cameraTransform == null)
            ResolveCamera();

        Vector2 moveInput = ReadMove();
        bool sprintHeld = ReadSprint();
        bool jumpPressed = ReadJumpPressed();
        IsSprinting = sprintHeld && moveInput.sqrMagnitude > 0.001f;

        bool grounded = controller.isGrounded;
        if (grounded && velocity.y < 0f)
            velocity.y = -2f;

        Vector3 move = GetCameraRelativeMove(moveInput);
        float speed = IsSprinting ? moveSpeed * sprintMultiplier : moveSpeed;

        if (move.sqrMagnitude > 0.001f)
        {
            controller.Move(move.normalized * speed * Time.deltaTime);

            Quaternion targetRot = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
        }

        if (jumpPressed && grounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void ResolveCamera()
    {
        if (cameraTransform != null)
            return;

        if (Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void ResolveActions()
    {
        InputActionMap map = null;

        PlayerInput playerInput = GetComponent<PlayerInput>();
        if (playerInput != null && playerInput.actions != null)
            map = playerInput.actions.FindActionMap("Player");
        else if (inputActions != null)
            map = inputActions.FindActionMap("Player");

        if (map == null)
            return;

        moveAction = map.FindAction("Move");
        jumpAction = map.FindAction("Jump");
        sprintAction = map.FindAction("Sprint");
    }

    Vector2 ReadMove()
    {
        if (moveAction != null)
            return moveAction.ReadValue<Vector2>();

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return Vector2.zero;

        float x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);
        float y = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
        return new Vector2(x, y);
    }

    bool ReadSprint()
    {
        if (sprintAction != null)
            return sprintAction.IsPressed();

        Keyboard keyboard = Keyboard.current;
        return keyboard != null && keyboard.leftShiftKey.isPressed;
    }

    bool ReadJumpPressed()
    {
        if (jumpAction != null)
            return jumpAction.WasPressedThisFrame();

        Keyboard keyboard = Keyboard.current;
        return keyboard != null && keyboard.spaceKey.wasPressedThisFrame;
    }

    Vector3 GetCameraRelativeMove(Vector2 moveInput)
    {
        Vector3 forward;
        Vector3 right;

        if (cameraTransform != null)
        {
            forward = cameraTransform.forward;
            right = cameraTransform.right;
        }
        else
        {
            forward = Vector3.forward;
            right = Vector3.right;
        }

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        return right * moveInput.x + forward * moveInput.y;
    }
}
