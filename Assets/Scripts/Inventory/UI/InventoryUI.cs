using System.Collections.Generic;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventory;
    public Transform slotContainer;
    public InventorySlotUI slotPrefab;

    private List<InventorySlotUI> spawnedSlots = new List<InventorySlotUI>();

    private void OnEnable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged += RefreshUI;
        }

        CreateSlots();
        RefreshUI();
    }

    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged -= RefreshUI;
        }
    }

    private void CreateSlots()
    {
        if (inventory == null || slotContainer == null || slotPrefab == null)
            return;

        if (spawnedSlots.Count > 0)
            return;

        for (int i = 0; i < inventory.maxSlots; i++)
        {
            InventorySlotUI newSlot = Instantiate(slotPrefab, slotContainer);
            newSlot.slotIndex = i;
            newSlot.inventoryUI = this;
            spawnedSlots.Add(newSlot);
        }
    }

    public void RefreshUI()
    {
        if (inventory == null)
            return;

        for (int i = 0; i < spawnedSlots.Count; i++)
        {
            if (i < inventory.items.Count)
            {
                spawnedSlots[i].SetSlot(inventory.items[i]);
            }
            else
            {
                spawnedSlots[i].ClearSlot();
            }
        }
    }

    public void SwapSlots(int fromIndex, int toIndex)
    {
        inventory.SwapSlots(fromIndex, toIndex);
    }
}