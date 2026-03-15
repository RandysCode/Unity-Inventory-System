using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public int maxSlots = 20;
    public List<InventorySlot> items = new List<InventorySlot>();

    public event Action OnInventoryChanged;

    private void Awake()
    {
        InitializeSlots();
    }

    private void InitializeSlots()
    {
        items.Clear();

        for (int i = 0; i < maxSlots; i++)
        {
            items.Add(new InventorySlot());
        }
    }

    public int AddItem(ItemData item, int amount = 1)
    {
        if (item == null || amount <= 0)
            return amount;

        int remainingAmount = amount;

        if (!item.canStack)
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].IsEmpty && remainingAmount > 0)
                {
                    items[i].Set(item, 1);
                    remainingAmount--;
                }
            }

            NotifyInventoryChanged();
            return remainingAmount;
        }

        for (int i = 0; i < items.Count; i++)
        {
            InventorySlot slot = items[i];

            if (!slot.IsEmpty && slot.item == item && slot.quantity < item.maxStackSize)
            {
                int spaceLeft = item.maxStackSize - slot.quantity;
                int amountToAdd = Mathf.Min(spaceLeft, remainingAmount);

                slot.quantity += amountToAdd;
                remainingAmount -= amountToAdd;

                if (remainingAmount <= 0)
                {
                    NotifyInventoryChanged();
                    return 0;
                }
            }
        }

        for (int i = 0; i < items.Count; i++)
        {
            InventorySlot slot = items[i];

            if (slot.IsEmpty && remainingAmount > 0)
            {
                int amountToAdd = Mathf.Min(item.maxStackSize, remainingAmount);
                slot.Set(item, amountToAdd);
                remainingAmount -= amountToAdd;
            }
        }

        NotifyInventoryChanged();
        return remainingAmount;
    }

    public bool RemoveItem(ItemData item, int amount = 1)
    {
        if (item == null || amount <= 0)
            return false;

        if (!HasItem(item, amount))
            return false;

        int remainingToRemove = amount;

        for (int i = items.Count - 1; i >= 0; i--)
        {
            InventorySlot slot = items[i];

            if (!slot.IsEmpty && slot.item == item)
            {
                if (slot.quantity <= remainingToRemove)
                {
                    remainingToRemove -= slot.quantity;
                    slot.Clear();
                }
                else
                {
                    slot.quantity -= remainingToRemove;
                    remainingToRemove = 0;
                }

                if (remainingToRemove <= 0)
                {
                    NotifyInventoryChanged();
                    return true;
                }
            }
        }

        NotifyInventoryChanged();
        return true;
    }

    public bool HasItem(ItemData item, int amount = 1)
    {
        return GetTotalAmount(item) >= amount;
    }

    public int GetTotalAmount(ItemData item)
    {
        if (item == null)
            return 0;

        int total = 0;

        for (int i = 0; i < items.Count; i++)
        {
            if (!items[i].IsEmpty && items[i].item == item)
            {
                total += items[i].quantity;
            }
        }

        return total;
    }

    public void SwapSlots(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || fromIndex >= items.Count || toIndex < 0 || toIndex >= items.Count)
            return;

        InventorySlot fromSlot = items[fromIndex];
        InventorySlot toSlot = items[toIndex];

        ItemData tempItem = fromSlot.item;
        int tempQuantity = fromSlot.quantity;

        fromSlot.Set(toSlot.item, toSlot.quantity);
        toSlot.Set(tempItem, tempQuantity);

        NotifyInventoryChanged();
    }

    private void NotifyInventoryChanged()
    {
        OnInventoryChanged?.Invoke();
    }
}