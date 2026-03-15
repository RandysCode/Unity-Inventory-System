using UnityEngine;

public class InventoryTester : MonoBehaviour
{
    public Inventory inventory;
    public ItemData potion;
    public ItemData sword;

    private void Start()
    {
        inventory.AddItem(potion, 12);
        inventory.AddItem(sword, 2);

        Debug.Log("Potion total: " + inventory.GetTotalAmount(potion));
        Debug.Log("Sword total: " + inventory.GetTotalAmount(sword));
    }
}