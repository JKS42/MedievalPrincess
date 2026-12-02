using System;
using UnityEngine;

public class Equipment : MonoBehaviour
{
    [SerializeField] Transform weaponAttach;
    [SerializeField] Transform shieldAttach;

    GameObject weaponInstance;
    GameObject shieldInstance;

    public ItemDefinition EquippedWeapon { get; private set; }
    public ItemDefinition EquippedShield { get; private set; }

    public bool HasWeapon => EquippedWeapon != null;
    public bool HasShield => EquippedShield != null;

    public event Action OnChanged;

    public void EquipWeapon(ItemDefinition weapon)
    {
        if (weapon == null || weapon.type != ItemType.Weapon)
            return;

        ClearWeaponVisual();
        EquippedWeapon = weapon;
        weaponInstance = SpawnEquipVisual(weapon, weaponAttach);
        OnChanged?.Invoke();
    }

    public void EquipShield(ItemDefinition shield)
    {
        if (shield == null || shield.type != ItemType.Shield)
            return;

        ClearShieldVisual();
        EquippedShield = shield;
        shieldInstance = SpawnEquipVisual(shield, shieldAttach);
        OnChanged?.Invoke();
    }

    public void UnequipWeapon()
    {
        if (EquippedWeapon == null)
            return;

        ClearWeaponVisual();
        EquippedWeapon = null;
        OnChanged?.Invoke();
    }

    public void UnequipShield()
    {
        if (EquippedShield == null)
            return;

        ClearShieldVisual();
        EquippedShield = null;
        OnChanged?.Invoke();
    }

    GameObject SpawnEquipVisual(ItemDefinition item, Transform attach)
    {
        if (item.equipPrefab == null || attach == null)
            return null;

        GameObject instance = Instantiate(item.equipPrefab, attach);
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localRotation = Quaternion.identity;
        return instance;
    }

    void ClearWeaponVisual()
    {
        if (weaponInstance != null)
            Destroy(weaponInstance);
        weaponInstance = null;
    }

    void ClearShieldVisual()
    {
        if (shieldInstance != null)
            Destroy(shieldInstance);
        shieldInstance = null;
    }
}
