// Shares physical door state only; subclasses must authenticate before invoking the protected unlock operation.
using UnityEngine;

[DisallowMultipleComponent]
public abstract class LockableDoor : MonoBehaviour
{
    [SerializeField] private Renderer doorRenderer;
    [SerializeField] private Collider blockingCollider;
    public bool IsUnlocked { get; private set; }

    protected virtual void Awake()
    {
        if (!ResetForRun()) Debug.LogWarning("Lockable door bindings are missing or invalid.", this);
    }

    private bool BelongsToDoor(Component component) => component != null &&
        (component.transform == transform || component.transform.IsChildOf(transform));

    protected bool HasValidDoorBindings() => BelongsToDoor(doorRenderer) &&
        BelongsToDoor(blockingCollider) && !blockingCollider.isTrigger;

    protected bool TryUnlockDoor()
    {
        if (IsUnlocked || !HasValidDoorBindings()) return false;
        doorRenderer.enabled = false;
        blockingCollider.enabled = false;
        IsUnlocked = true;
        return true;
    }

    // Future run-reset coordination must abort startup if required bindings cannot be restored.
    public bool ResetForRun()
    {
        IsUnlocked = false;
        if (BelongsToDoor(doorRenderer)) doorRenderer.enabled = true;
        if (BelongsToDoor(blockingCollider) && !blockingCollider.isTrigger) blockingCollider.enabled = true;
        return HasValidDoorBindings();
    }
}
