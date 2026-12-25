// Bridges the existing world interaction ray to the keypad modal; it never authenticates or unlocks directly.
using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(BoxCollider))]
public sealed class KeypadInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private KeypadUIController controller;
    [SerializeField] private KeypadDoorController door;
    [SerializeField] private InteractionFeedbackUI feedbackUI;

    public void Interact()
    {
        if (!enabled || !gameObject.activeInHierarchy) return;
        if (door != null && door.IsUnlocked)
        {
            if (feedbackUI != null) feedbackUI.ShowMessage("Door already unlocked");
            return;
        }
        if (controller == null || !controller.TryOpen())
            if (feedbackUI != null) feedbackUI.ShowMessage("Keypad unavailable");
    }
}
