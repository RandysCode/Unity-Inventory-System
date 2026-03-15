using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/Item")]

public class ItemData : ScriptableObject
{
    public string displayName;
    [TextArea(2, 6)]
    public string description;
    public Sprite icon;


    public bool canStack = true;
    public int maxStackSize = 99;

    private void OnValidate()
    {
        if (maxStackSize < 1)
            maxStackSize = 1;

        if (!canStack)
            maxStackSize = 1;
    }
}