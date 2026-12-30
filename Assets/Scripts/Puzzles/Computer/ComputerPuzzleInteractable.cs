// Receives the existing collider-local E interaction; authentication/progress remain in the controller.
using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(BoxCollider))]
public sealed class ComputerPuzzleInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private ComputerPuzzleController controller;
    [SerializeField] private InteractionFeedbackUI feedbackUI;
    public bool IsBoundTo(ComputerPuzzleController value) => controller == value && feedbackUI != null;
    public void Interact()
    {
        if (!enabled || !gameObject.activeInHierarchy) return;
        if (controller == null || !controller.TryOpen())
            if (feedbackUI != null) feedbackUI.ShowMessage("Computer unavailable");
    }
}
