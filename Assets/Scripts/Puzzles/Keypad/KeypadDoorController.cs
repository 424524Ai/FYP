// Authenticates against the session's immutable password; shared physical state remains in LockableDoor.
using System;
using EscapeTheOffice.Randomization;
using EscapeTheOffice.Randomization.Unity;
using UnityEngine;

public sealed class KeypadDoorController : LockableDoor
{
    [SerializeField] private GameSessionManager gameSession;

    public bool IsAvailable => enabled && gameObject.activeInHierarchy && HasValidDoorBindings() &&
        gameSession != null && gameSession.IsReady && gameSession.CurrentValidation != null &&
        gameSession.CurrentValidation.IsValid && gameSession.CurrentConfiguration != null &&
        gameSession.CurrentConfiguration.Seed >= 0 &&
        gameSession.CurrentConfiguration.GeneratorVersion == ConfigurationVersions.Generator &&
        gameSession.CurrentConfiguration.RulesVersion == ConfigurationVersions.Rules &&
        gameSession.CurrentConfiguration.CatalogueVersion == ConfigurationVersions.Catalogue &&
        gameSession.CurrentConfiguration.ScenarioId == ConfigurationVersions.CurrentScenario &&
        RunConfigurationValidator.IsPassword(gameSession.CurrentConfiguration.ManagerKeypadPassword);

    public bool TrySubmitPassword(string submitted)
    {
        if (IsUnlocked || !IsAvailable || !RunConfigurationValidator.IsPassword(submitted)) return false;
        return string.Equals(submitted, gameSession.CurrentConfiguration.ManagerKeypadPassword,
            StringComparison.Ordinal) && TryUnlockDoor();
    }
}
