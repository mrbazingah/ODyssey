using System;

[Serializable]
public class InventoryItem
{
    public InventoryItemData itemData { get; private set; }
    public int stackSize { get; private set; }

    public InventoryItem(InventoryItemData source)
    {
        itemData = source;
        AddToStack();
    }

    public void AddToStack()
    {
        stackSize++;
    }

    public void RemoveFromStack() 
    { 
        stackSize--;
    }
}