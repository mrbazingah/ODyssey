using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventorySystem : MonoBehaviour
{
    [SerializeField] InventoryItemData fists;

    Dictionary<InventoryItemData, InventoryItem> itemDictionary;
    public List<InventoryItem> inventory { get; private set; }

    int chosenWeaponIndex = 1;

    private void Awake()
    {
        inventory = new List<InventoryItem>();
        itemDictionary = new Dictionary<InventoryItemData, InventoryItem>();
    }

    private void Start()
    {
        AddToInventory(fists);
    }

    #region Handle Inventory
    public InventoryItem Get(InventoryItemData referenceData)
    {
        if (itemDictionary.TryGetValue(referenceData, out InventoryItem value))
        {
            return value;
        }
        return null;
    }

    public void AddToInventory(InventoryItemData referenceData)
    {
        if (itemDictionary.TryGetValue(referenceData, out InventoryItem value))
        {
            value.AddToStack();
        }
        else
        {
            InventoryItem newItem = new InventoryItem(referenceData);
            inventory.Add(newItem);
            itemDictionary.Add(referenceData, newItem);
        }
    }

    public void Remove(InventoryItemData refenceData)
    {
        if (itemDictionary.TryGetValue(refenceData, out InventoryItem value))
        {
            value.RemoveFromStack();

            if (value.stackSize <= 0)
            {
                inventory.Remove(value);
                itemDictionary.Remove(refenceData);
            }
        }
    }
    #endregion

    public void OnScroll(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if(Mathf.Sign(context.ReadValue<Vector2>().y) < 0)
            {
                NextWeapon();
            }
            else if(Mathf.Sign(context.ReadValue<Vector2>().y) > 0)
            {
                PreviousWeapon();
            }
        }
    }

    void NextWeapon()
    {
        if (chosenWeaponIndex < inventory.Count)
        {
            chosenWeaponIndex++;
        }
        else if (chosenWeaponIndex == inventory.Count)
        {
            chosenWeaponIndex = 1;
        }
    }

    void PreviousWeapon()
    {
        if (chosenWeaponIndex > inventory.Count)
        {
            chosenWeaponIndex--;
        }
        else if (chosenWeaponIndex == 1)
        {
            chosenWeaponIndex = inventory.Count;
        }
    }
}