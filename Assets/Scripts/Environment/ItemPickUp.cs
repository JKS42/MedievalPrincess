using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ItemPickUp : MonoBehaviour
{
    [SerializeField] ItemDefinition item;
    [SerializeField] int amount = 1;
    [SerializeField] bool autoEquipIfEmpty = true;

    void Reset()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
            col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (item == null || amount <= 0)
            return;

        if (!other.CompareTag("Player"))
            return;

        Inventory inventory = other.GetComponent<Inventory>();
        if (inventory == null)
            inventory = other.GetComponentInParent<Inventory>();

        if (inventory == null || !inventory.TryAdd(item, amount))
            return;

        if (autoEquipIfEmpty)
            TryAutoEquip(other.transform);

        Destroy(gameObject);
    }

    void TryAutoEquip(Transform playerRoot)
    {
        Equipment equipment = playerRoot.GetComponent<Equipment>();
        if (equipment == null)
            equipment = playerRoot.GetComponentInParent<Equipment>();

        if (equipment == null)
            return;

        if (item.type == ItemType.Weapon && !equipment.HasWeapon)
            equipment.EquipWeapon(item);
        else if (item.type == ItemType.Shield && !equipment.HasShield)
            equipment.EquipShield(item);
    }
}
