// Unlocks a door with the selected inventory item without consuming that item.
using UnityEngine;

[DisallowMultipleComponent]
public sealed class LockedDoorInteractable : LockableDoor, IInteractable
{
    [SerializeField] private Inventory playerInventory;
    [SerializeField] private ItemData requiredItem;
    [SerializeField] private InteractionFeedbackUI feedbackUI;

    public void Interact()
    {
        if (IsUnlocked) return;
        if (playerInventory == null || requiredItem == null || !HasValidDoorBindings() || feedbackUI == null)
        {
            Debug.LogWarning("Locked door references are missing.", this);
            return;
        }

        if (playerInventory.SelectedItem != requiredItem)
        {
            feedbackUI.ShowMessage("Requires an access card");
            return;
        }

        if (TryUnlockDoor()) feedbackUI.ShowMessage("Door unlocked");
    }
}
