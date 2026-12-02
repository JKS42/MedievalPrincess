using System;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    public ItemDefinition item;
    public int count;

    public bool IsEmpty => item == null || count <= 0;

    public void Clear()
    {
        item = null;
        count = 0;
    }
}

public class Inventory : MonoBehaviour
{
    [Header("Sizes")]
    [SerializeField] int inventorySize = 20;
    [SerializeField] int currency;

    [SerializeField] InventorySlot[] slots;

    public event Action OnChanged;

    public int InventorySize => inventorySize;
    public int Currency => currency;
    public InventorySlot[] Slots => slots;

    void Awake()
    {
        EnsureSlots();
    }

    void OnValidate()
    {
        if (inventorySize < 1)
            inventorySize = 1;

        EnsureSlots();
    }

    public bool IsFull()
    {
        EnsureSlots();
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].IsEmpty)
                return false;
        }
        return true;
    }

    public bool Has(ItemDefinition item)
    {
        return CountOf(item) > 0;
    }

    public int CountOf(ItemDefinition item)
    {
        if (item == null)
            return 0;

        EnsureSlots();
        int total = 0;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].item == item)
                total += slots[i].count;
        }
        return total;
    }

    public bool TryAdd(ItemDefinition item, int amount = 1)
    {
        if (item == null || amount <= 0)
            return false;

        EnsureSlots();

        int remaining = amount;

        // Fill existing stacks first.
        if (item.maxStack > 1)
        {
            for (int i = 0; i < slots.Length && remaining > 0; i++)
            {
                InventorySlot slot = slots[i];
                if (slot.item != item)
                    continue;

                int space = item.maxStack - slot.count;
                if (space <= 0)
                    continue;

                int add = Mathf.Min(space, remaining);
                slot.count += add;
                remaining -= add;
            }
        }

        // Then use empty slots.
        for (int i = 0; i < slots.Length && remaining > 0; i++)
        {
            InventorySlot slot = slots[i];
            if (!slot.IsEmpty)
                continue;

            int add = Mathf.Min(item.maxStack, remaining);
            slot.item = item;
            slot.count = add;
            remaining -= add;
        }

        if (remaining == amount)
            return false;

        // Partial add still counts as success for pickups that should disappear
        // only when everything fit. Require full amount.
        if (remaining > 0)
        {
            TryRemove(item, amount - remaining);
            return false;
        }

        OnChanged?.Invoke();
        return true;
    }

    public bool TryRemove(ItemDefinition item, int amount = 1)
    {
        if (item == null || amount <= 0)
            return false;

        if (CountOf(item) < amount)
            return false;

        EnsureSlots();
        int remaining = amount;

        for (int i = slots.Length - 1; i >= 0 && remaining > 0; i--)
        {
            InventorySlot slot = slots[i];
            if (slot.item != item)
                continue;

            int remove = Mathf.Min(slot.count, remaining);
            slot.count -= remove;
            remaining -= remove;

            if (slot.count <= 0)
                slot.Clear();
        }

        OnChanged?.Invoke();
        return true;
    }

    public void AddCurrency(int amount)
    {
        if (amount == 0)
            return;

        currency = Mathf.Max(0, currency + amount);
        OnChanged?.Invoke();
    }

    void EnsureSlots()
    {
        if (slots != null && slots.Length == inventorySize)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] == null)
                    slots[i] = new InventorySlot();
            }
            return;
        }

        InventorySlot[] next = new InventorySlot[inventorySize];
        for (int i = 0; i < next.Length; i++)
        {
            if (slots != null && i < slots.Length && slots[i] != null)
                next[i] = slots[i];
            else
                next[i] = new InventorySlot();
        }
        slots = next;
    }
}
