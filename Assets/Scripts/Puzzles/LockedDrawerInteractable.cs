// Opens one authored drawer once with the selected canonical key; the fixed note never exposes its clue here.
using UnityEngine;

[DisallowMultipleComponent, RequireComponent(typeof(BoxCollider))]
public sealed class LockedDrawerInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] private Inventory playerInventory;
    [SerializeField] private ItemData requiredKey;
    [SerializeField] private Transform movingDrawer;
    [SerializeField] private GameObject drawerNote;
    [SerializeField] private InteractionFeedbackUI feedbackUI;
    [SerializeField] private Vector3 openOffset = new Vector3(0, 0, -0.22f);
    public bool IsUnlocked { get; private set; }
    private bool initialized;
    private Vector3 closedPosition;

    private void Awake()
    {
        if (Application.isPlaying) EnsureReady();
    }

    private bool EnsureReady()
    {
        if (playerInventory == null || requiredKey == null || movingDrawer == null || drawerNote == null ||
            feedbackUI == null || !transform.IsChildOf(movingDrawer) ||
            !drawerNote.transform.IsChildOf(movingDrawer)) return false;
        if (!initialized)
        {
            closedPosition = movingDrawer.localPosition;
            drawerNote.SetActive(false);
            initialized = true;
        }
        return true;
    }

    public void Interact()
    {
        // Do not touch the note after opening: pickup may already have destroyed it.
        if (IsUnlocked)
        {
            if (feedbackUI != null) feedbackUI.ShowMessage("Drawer already open");
            return;
        }
        if (!EnsureReady())
        {
            Debug.LogWarning("Locked drawer references are missing or invalid.", this);
            return;
        }
        if (playerInventory.SelectedItem != requiredKey)
        {
            feedbackUI.ShowMessage("Requires Drawer Key");
            return;
        }
        IsUnlocked = true;
        movingDrawer.localPosition = closedPosition + openOffset;
        drawerNote.SetActive(true);
        feedbackUI.ShowMessage("Drawer unlocked");
    }
}
