// Coordinates one runtime initialization; live New Game, Restart and state reset are intentionally deferred.
using System;
using System.Globalization;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Unity
{
    [DefaultExecutionOrder(-2000), DisallowMultipleComponent]
    public sealed class GameSessionManager : MonoBehaviour
    {
        [SerializeField] private SeedMode startupMode = SeedMode.DevelopmentCandidate;
        [SerializeField, Min(0)] private int developmentSeed;
        [SerializeField] private string customSeed = "0";
        [SerializeField] private ApprovedSeedPool approvedSeedPool;
        [SerializeField] private ItemSpawner itemSpawner;
        [SerializeField] private Behaviour[] startupInputComponents = new Behaviour[0];
        [SerializeField] private InventoryUI hotbar;
        [SerializeField] private DepartmentDirectoryPresenter departmentDirectory;
        [SerializeField] private ComputerPuzzleController computerPuzzle;

        private static int? previousSeed;
        public RunConfiguration CurrentConfiguration { get; private set; }
        public ConfigurationValidationResult CurrentValidation { get; private set; }
        public string CurrentSeedStatus { get; private set; }
        public string StartupError { get; private set; }
        public bool IsReady { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void BeginProcessSession() => previousSeed = null;

        private void Awake()
        {
            if (!Application.isPlaying) return;
            var components = startupInputComponents ?? new Behaviour[0];
            var prior = new bool[components.Length];
            bool wheel = hotbar != null && hotbar.SelectionInputEnabled;
            for (int i = 0; i < components.Length; i++)
            {
                if (components[i] == null) continue;
                prior[i] = components[i].enabled;
                components[i].enabled = false;
            }
            if (hotbar != null) hotbar.SelectionInputEnabled = false;
            try
            {
                if (components.Length != 4 || Array.Exists(components, c => c == null || c == this) ||
                    hotbar == null)
                    throw new InvalidOperationException("Startup input gate references are incomplete.");
                RunConfiguration configuration;
                ConfigurationValidationResult validation;
                string status, error;
                if (!TryBuildPreview(out configuration, out validation, out status, out error))
                    throw new InvalidOperationException(error);
                // Build and validate every directory mesh before any item Transform is moved.
                if (!departmentDirectory.TryPrepare(configuration, out error))
                    throw new InvalidOperationException(error);
                if (!computerPuzzle.TryPrepare(configuration, out error))
                    throw new InvalidOperationException(error);
                if (!itemSpawner.TryApply(configuration, out error))
                    throw new InvalidOperationException(error);
                CurrentConfiguration = configuration;
                CurrentValidation = validation;
                CurrentSeedStatus = status;
                IsReady = true;
                previousSeed = configuration.Seed;
                // The gate ends here; inspection keeps its existing ongoing input ownership.
                for (int i = 0; i < components.Length; i++) components[i].enabled = prior[i];
                hotbar.SelectionInputEnabled = wheel;
                Debug.Log("Randomization Foundation ready. Seed " + configuration.Seed +
                    ", point " + configuration.Placements[0].SpawnPointId +
                    ", full solvability NotEvaluated.", this);
            }
            catch (Exception exception)
            {
                StartupError = exception.Message;
                if (departmentDirectory != null) departmentDirectory.Clear();
                if (computerPuzzle != null) computerPuzzle.ClearFailedPreparation();
                // Fail closed; do not restore gameplay input after rejected initialization.
                // Also cover a damaged gate list; discovery here never participates in generation.
                foreach (var root in gameObject.scene.GetRootGameObjects())
                    foreach (var component in root.GetComponentsInChildren<Behaviour>(true))
                    {
                        if (component is PlayerMovement || component is PlayerLook ||
                            component is PlayerInteraction || component is ItemInspectionController)
                            component.enabled = false;
                        var inventoryUi = component as InventoryUI;
                        if (inventoryUi != null) inventoryUi.SelectionInputEnabled = false;
                    }
                Debug.LogError("Randomization startup rejected: " + StartupError, this);
            }
        }

        // Preview never applies placements or changes process-local previous-seed tracking.
        public bool TryBuildPreview(out RunConfiguration configuration,
            out ConfigurationValidationResult validation, out string status, out string error)
        {
            configuration = null;
            validation = null;
            status = null;
            error = null;
            try
            {
                if (itemSpawner == null) throw new InvalidOperationException("ItemSpawner is not assigned.");
                int seed;
                switch (startupMode)
                {
                    case SeedMode.DevelopmentCandidate:
                        if (!Application.isEditor && !Debug.isDebugBuild)
                            throw new InvalidOperationException("Candidate mode requires Editor or a development build.");
                        seed = SeedPolicy.ResolveCustomSeed(developmentSeed.ToString(CultureInfo.InvariantCulture),
                            null, true);
                        status = "DevelopmentCandidate";
                        break;
                    case SeedMode.ApprovedCustom:
                        if (approvedSeedPool == null) throw new InvalidOperationException("Approved Seed Pool is missing.");
                        seed = SeedPolicy.ResolveCustomSeed(customSeed, approvedSeedPool.GetCompatibleSeeds(), false);
                        status = "ApprovedSeed";
                        break;
                    case SeedMode.ApprovedRandom:
                        if (approvedSeedPool == null) throw new InvalidOperationException("Approved Seed Pool is missing.");
                        // Pool selection randomness is separate from configuration generation.
                        var selector = new System.Random();
                        seed = SeedPolicy.SelectApprovedSeed(approvedSeedPool.GetCompatibleSeeds(),
                            previousSeed, count => selector.Next(count));
                        status = "ApprovedSeed";
                        break;
                    default:
                        throw new InvalidOperationException("Unknown seed mode.");
                }
                var catalogue = itemSpawner.CaptureCatalogue();
                configuration = RunConfigurationGenerator.Generate(seed, catalogue);
                validation = RunConfigurationValidator.Validate(configuration, catalogue);
                if (!validation.IsValid) throw new InvalidOperationException(string.Join(" ", validation.Errors));
                if (!itemSpawner.TryPreflight(configuration, out error))
                    throw new InvalidOperationException(error);
                if (departmentDirectory == null || !departmentDirectory.CanInitialize(configuration, out error))
                    throw new InvalidOperationException(error ?? "Department Directory reference is missing.");
                if (computerPuzzle == null || !computerPuzzle.CanInitialize(configuration, out error))
                    throw new InvalidOperationException(error ?? "Computer puzzle reference is missing.");
                return true;
            }
            catch (Exception exception)
            {
                error = exception.Message;
                return false;
            }
        }
    }
}
