using UnityEngine;
using UnityEngine.Events;
public enum CallTypes
{
    Event, inventory
}
public class EnemyLoot : MonoBehaviour, IInteractable
{
    [SerializeField] AudioClip consumeAudio;
    [SerializeField] InventoryItemData referenceItem;
    [SerializeField, Range(0,1)] float highStrength;
    [SerializeField] CallTypes callType;
    [SerializeField] UnityEvent pickupCall;
    InventorySystem inventorySystem;

    private void Start()
    {
        inventorySystem = FindAnyObjectByType<InventorySystem>();
    }

    void PickupItem()
    {
        AudioSource.PlayClipAtPoint(consumeAudio, transform.position);

        if(callType == CallTypes.Event)
        {
            pickupCall.Invoke();
        }

        if (callType == CallTypes.inventory)
        {
            inventorySystem.AddToInventory(referenceItem);
        }

        HighManager.instance.AddDrugs(highStrength);

        Destroy(gameObject);
    }

    public void Interact()
    {
        PickupItem();
    }
}