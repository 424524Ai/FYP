// Stores immutable generated data; inventory, doors and puzzle progress remain separate.
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace EscapeTheOffice.Randomization
{
    public static class ConfigurationVersions
    {
        public const int Generator = 3;
        public const int Rules = 4;
        public const int Catalogue = 3;
        public const string CurrentScenario = "ManagersComputerLogoDemo";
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
        public DepartmentClueConfiguration DepartmentClue { get; }
        public LogoPuzzleConfiguration LogoPuzzle { get; }

        public RunConfiguration(int seed, int generatorVersion, int rulesVersion,
            int catalogueVersion, string scenarioId, string managerKeypadPassword,
            string accessCardContainerPassword, string firstTwoDigits, string lastTwoDigits,
            IEnumerable<ItemPlacement> placements, DepartmentClueConfiguration departmentClue = null,
            LogoPuzzleConfiguration logoPuzzle = null)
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
            DepartmentClue = departmentClue;
            LogoPuzzle = logoPuzzle;
            // Copy at the boundary; callers cannot mutate the published collection.
            Placements = placements == null ? null :
                new ReadOnlyCollection<ItemPlacement>(new List<ItemPlacement>(placements));
        }
    }
}
