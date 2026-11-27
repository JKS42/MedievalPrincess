using UnityEngine;
using UnityEngine.InputSystem;

// Setup: put on Main Camera. Assign the player as Target (or leave empty to find a PlayerMovement).
// Optional: Player Input / Input Actions on the player, or assign Input Actions here.
// Mouse look uses the Look action, otherwise Mouse.delta. Cursor is locked while playing.
public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] Vector3 targetOffset = new Vector3(0f, 1.6f, 0f);
    [SerializeField] float distance = 4f;
    [SerializeField] float sprintDistance = 5.5f;
    [SerializeField] float distanceLerpSpeed = 8f;
    [SerializeField] float mouseSensitivity = 0.15f;
    [SerializeField] float minPitch = -30f;
    [SerializeField] float maxPitch = 70f;
    [SerializeField] InputActionAsset inputActions;
    [SerializeField] bool lockCursor = true;

    PlayerMovement playerMovement;
    InputAction lookAction;
    float yaw;
    float pitch = 15f;
    float currentDistance;

    void Awake()
    {
        if (target == null)
        {
            PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
            if (player != null)
                target = player.transform;
        }

        playerMovement = target != null ? target.GetComponent<PlayerMovement>() : null;
        currentDistance = distance;
        ResolveLookAction();

        if (target != null)
        {
            Vector3 angles = transform.eulerAngles;
            yaw = angles.y;
            pitch = angles.x;
        }
    }

    void OnEnable()
    {
        lookAction?.Enable();
        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void OnDisable()
    {
        lookAction?.Disable();
        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        Vector2 look = ReadLook();
        yaw += look.x * mouseSensitivity;
        pitch -= look.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        float targetDistance = (playerMovement != null && playerMovement.IsSprinting)
            ? sprintDistance
            : distance;
        currentDistance = Mathf.Lerp(currentDistance, targetDistance, distanceLerpSpeed * Time.deltaTime);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = target.position + targetOffset;
        transform.position = focusPoint - rotation * Vector3.forward * currentDistance;
        transform.rotation = rotation;
    }

    void ResolveLookAction()
    {
        InputActionMap map = null;

        if (target != null)
        {
            PlayerInput playerInput = target.GetComponent<PlayerInput>();
            if (playerInput != null && playerInput.actions != null)
                map = playerInput.actions.FindActionMap("Player");
        }

        if (map == null && inputActions != null)
            map = inputActions.FindActionMap("Player");

        if (map != null)
            lookAction = map.FindAction("Look");
    }

    Vector2 ReadLook()
    {
        if (lookAction != null)
            return lookAction.ReadValue<Vector2>();

        Mouse mouse = Mouse.current;
        return mouse != null ? mouse.delta.ReadValue() : Vector2.zero;
    }
}
