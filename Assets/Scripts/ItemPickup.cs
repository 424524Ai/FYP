using UnityEngine;

// Represents a collectible item placed in the game world.
public class ItemPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData itemData;
    [SerializeField] private Inventory playerInventory;
    private bool pickupStarted;

    public void Interact()
    {
        if (pickupStarted || !gameObject.activeInHierarchy) return;
        if(itemData == null || playerInventory == null)
        {
            Debug.LogWarning("Item data or player inventory is missing");
            return;
        }

        // Guard before inventory events as well as deferred destruction; a rejected pickup stays available.
        pickupStarted = true;
        if (!playerInventory.TryAddItem(itemData))
        {
            pickupStarted = false;
            return;
        }

        Debug.Log("Picked up: " + itemData.itemName);

        gameObject.SetActive(false);
        if (Application.isPlaying) Destroy(gameObject);
        else DestroyImmediate(gameObject);
    }
}

