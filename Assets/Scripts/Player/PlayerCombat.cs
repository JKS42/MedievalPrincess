using UnityEngine;
using UnityEngine.InputSystem;

// Gates attack / block on equipped sword and shield (sequence-diagram listeners).
[RequireComponent(typeof(Equipment))]
public class PlayerCombat : MonoBehaviour
{
    [SerializeField] InputActionAsset inputActions;
    [SerializeField] float attackCooldown = 0.4f;

    Equipment equipment;
    InputAction attackAction;
    float nextAttackTime;

    public bool IsBlocking { get; private set; }

    void Awake()
    {
        equipment = GetComponent<Equipment>();
        ResolveActions();
    }

    void OnEnable()
    {
        attackAction?.Enable();
    }

    void OnDisable()
    {
        attackAction?.Disable();
        IsBlocking = false;
    }

    void Update()
    {
        IsBlocking = equipment.HasShield && ReadBlockHeld();

        if (!equipment.HasWeapon)
            return;

        if (!ReadAttackPressed())
            return;

        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;
        Attack();
    }

    void Attack()
    {
        // Hook animations / hitboxes here later.
        Debug.Log($"Attack with {equipment.EquippedWeapon.displayName}");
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

        attackAction = map.FindAction("Attack");
    }

    bool ReadAttackPressed()
    {
        if (attackAction != null)
            return attackAction.WasPressedThisFrame();

        Mouse mouse = Mouse.current;
        return mouse != null && mouse.leftButton.wasPressedThisFrame;
    }

    bool ReadBlockHeld()
    {
        Mouse mouse = Mouse.current;
        return mouse != null && mouse.rightButton.isPressed;
    }
}
