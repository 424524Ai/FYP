// Stores immutable generated data; inventory, doors and puzzle progress remain separate.
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace EscapeTheOffice.Randomization
{
    public static class ConfigurationVersions
    {
        public const int Generator = 1;
        public const int Rules = 1;
        public const int Catalogue = 1;
        public const string FoundationScenario = "FoundationAccessCardDemo";
        public const string FullSolvability = "NotEvaluated";
    }

    public sealed class ItemPlacement
    {
        public string ItemId { get; }
        public string SpawnPointId { get; }
        public string RoomId { get; }

        public ItemPlacement(string itemId, string spawnPointId, string roomId)
        {
            ItemId = itemId;
            SpawnPointId = spawnPointId;
            RoomId = roomId;
        }
    }

    public sealed class RunConfiguration
    {
        public int Seed { get; }
        public int GeneratorVersion { get; }
        public int RulesVersion { get; }
        public int CatalogueVersion { get; }
        public string ScenarioId { get; }
        public string ManagerKeypadPassword { get; }
        public string AccessCardContainerPassword { get; }
        public string FirstTwoDigits { get; }
        public string LastTwoDigits { get; }
        public IReadOnlyList<ItemPlacement> Placements { get; }

        public RunConfiguration(int seed, int generatorVersion, int rulesVersion,
            int catalogueVersion, string scenarioId, string managerKeypadPassword,
            string accessCardContainerPassword, string firstTwoDigits, string lastTwoDigits,
            IEnumerable<ItemPlacement> placements)
        {
            Seed = seed;
            GeneratorVersion = generatorVersion;
            RulesVersion = rulesVersion;
            CatalogueVersion = catalogueVersion;
            ScenarioId = scenarioId;
            ManagerKeypadPassword = managerKeypadPassword;
            AccessCardContainerPassword = accessCardContainerPassword;
            FirstTwoDigits = firstTwoDigits;
            LastTwoDigits = lastTwoDigits;
            // Copy at the boundary; callers cannot mutate the published collection.
            Placements = placements == null ? null :
                new ReadOnlyCollection<ItemPlacement>(new List<ItemPlacement>(placements));
        }
    }
}
