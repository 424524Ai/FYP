// Owns one prepared run's mutable verification state; UI lifetime never resets progress or completion.
using System;
using EscapeTheOffice.Randomization;
using EscapeTheOffice.Randomization.Unity;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class ComputerPuzzleController : MonoBehaviour
{
    [SerializeField] private GameSessionManager gameSession;
    [SerializeField] private KeypadDoorController managerDoor;
    [SerializeField] private ComputerPuzzleUIController ui;
    [SerializeField] private ComputerPuzzleInteractable interactionTarget;
    [SerializeField] private Texture2D logo;
    [SerializeField] private RawImage receptionReference;
    private RunConfiguration preparedConfiguration;
    public SlidingPuzzleState State { get; private set; }
    public Texture2D Logo => logo;
    public bool IsAvailable => enabled && gameObject.activeInHierarchy && State != null &&
        logo != null && receptionReference != null && receptionReference.texture == logo && ui != null &&
        interactionTarget != null && interactionTarget.enabled && interactionTarget.IsBoundTo(this) &&
        gameSession != null && gameSession.IsReady && gameSession.CurrentValidation != null && gameSession.CurrentValidation.IsValid &&
        ReferenceEquals(preparedConfiguration, gameSession.CurrentConfiguration) && managerDoor != null && managerDoor.IsUnlocked;

    // Called before session readiness; uses supplied validated data and serialized bindings, never OnEnable state.
    public bool CanInitialize(RunConfiguration configuration, out string error)
    {
        error = "Computer puzzle bindings or configuration are invalid.";
        if (!enabled || !gameObject.activeInHierarchy || configuration == null || LogoPuzzleValidator.Validate(configuration.LogoPuzzle).Count != 0 ||
            !RunConfigurationValidator.IsPassword(configuration.AccessCardContainerPassword) ||
            gameSession == null || gameSession.gameObject.scene != gameObject.scene || managerDoor == null ||
            managerDoor.gameObject.scene != gameObject.scene || ui == null || ui.gameObject.scene != gameObject.scene ||
            !ui.IsBoundTo(this) || !ui.CanInitialize() || interactionTarget == null || !interactionTarget.IsBoundTo(this) ||
            !interactionTarget.enabled || !interactionTarget.gameObject.activeInHierarchy ||
            interactionTarget.gameObject.scene != gameObject.scene || interactionTarget.GetComponent<BoxCollider>() == null ||
            !interactionTarget.GetComponent<BoxCollider>().enabled || interactionTarget.GetComponent<BoxCollider>().isTrigger ||
            logo == null || logo.width != logo.height || logo.width < 3 || logo.width % 3 != 0 ||
            receptionReference == null || receptionReference.gameObject.scene != gameObject.scene ||
            receptionReference.texture != logo || receptionReference.uvRect != new Rect(0,0,1,1)) return false;
        error = null; return true;
    }
    public bool TryPrepare(RunConfiguration configuration, out string error)
    {
        if (!CanInitialize(configuration, out error)) return false;
        if (ReferenceEquals(preparedConfiguration, configuration) && State != null) return true;
        State = new SlidingPuzzleState(configuration.LogoPuzzle); preparedConfiguration = configuration; return true;
    }
    public void ClearFailedPreparation() { State = null; preparedConfiguration = null; }
    public bool TryMove(int index) => IsAvailable && State.TryMove(index);
    public bool TryReset() => IsAvailable && State.Reset();
    public bool TryOpen() => IsAvailable && ui != null && ui.TryOpen();
    public bool TryGetReward(out string password)
    {
        password = null;
        if (!IsAvailable || !State.IsCompleted || !RunConfigurationValidator.IsPassword(preparedConfiguration.AccessCardContainerPassword)) return false;
        password = preparedConfiguration.AccessCardContainerPassword; return true;
    }
}
