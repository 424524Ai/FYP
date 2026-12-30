// Supplies serializable export DTOs while keeping the runtime configuration immutable.
using System;
using System.Linq;

namespace EscapeTheOffice.Randomization
{
    [Serializable]
    public sealed class PlacementDto
    {
        public string itemId;
        public string spawnPointId;
        public string roomId;
    }

    [Serializable]
    public sealed class DepartmentAssignmentDto
    {
        public string departmentId;
        public string code;
    }

    [Serializable]
    public sealed class DepartmentClueDto
    {
        public string targetDepartmentId;
        public DepartmentAssignmentDto[] assignments;
    }

    [Serializable]
    public sealed class LogoPuzzleDto
    {
        public int[] initialCells;
        public int[] witness;
        public int attempts;
        public int fallbackIndex;
    }

    [Serializable]
    public sealed class RunConfigurationDto
    {
        public int seed;
        public int generatorVersion;
        public int rulesVersion;
        public int catalogueVersion;
        public string scenarioId;
        public string managerKeypadPassword;
        public string accessCardContainerPassword;
        public string firstTwoDigits;
        public string lastTwoDigits;
        public PlacementDto[] placements;
        public DepartmentClueDto departmentClue;
        public LogoPuzzleDto logoPuzzle;
    }

    [Serializable]
    public sealed class ValidationDto
    {
        public string basicConfiguration;
        public string[] errors;
        public string fullSolvability;
    }

    [Serializable]
    public sealed class ConfigurationExportDocument
    {
        public string seedStatus;
        public RunConfigurationDto configuration;
        public ValidationDto validation;
    }

    public static class RunConfigurationExport
    {
        public static ConfigurationExportDocument Create(RunConfiguration config,
            ConfigurationValidationResult validation, string seedStatus)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));
            if (validation == null) throw new ArgumentNullException(nameof(validation));
            if (seedStatus != "DevelopmentCandidate" && seedStatus != "ApprovedSeed")
                throw new ArgumentException("Explicit seed status is required.");
            return new ConfigurationExportDocument
            {
                seedStatus = seedStatus,
                configuration = new RunConfigurationDto
                {
                    seed = config.Seed,
                    generatorVersion = config.GeneratorVersion,
                    rulesVersion = config.RulesVersion,
                    catalogueVersion = config.CatalogueVersion,
                    scenarioId = config.ScenarioId,
                    managerKeypadPassword = config.ManagerKeypadPassword,
                    accessCardContainerPassword = config.AccessCardContainerPassword,
                    firstTwoDigits = config.FirstTwoDigits,
                    lastTwoDigits = config.LastTwoDigits,
                    logoPuzzle = config.LogoPuzzle == null ? null : new LogoPuzzleDto
                    {
                        initialCells = config.LogoPuzzle.InitialCells?.ToArray(), witness = config.LogoPuzzle.Witness?.ToArray(),
                        attempts = config.LogoPuzzle.Attempts, fallbackIndex = config.LogoPuzzle.FallbackIndex
                    },
                    departmentClue = config.DepartmentClue == null ? null : new DepartmentClueDto
                    {
                        targetDepartmentId = config.DepartmentClue.TargetDepartmentId,
                        assignments = config.DepartmentClue.Assignments?.Select(a => a == null ? null :
                            new DepartmentAssignmentDto { departmentId = a.DepartmentId, code = a.Code }).ToArray()
                    },
                    placements = config.Placements?.Select(p => p == null ? null : new PlacementDto
                    { itemId = p.ItemId, spawnPointId = p.SpawnPointId, roomId = p.RoomId }).ToArray()
                },
                validation = new ValidationDto
                {
                    basicConfiguration = validation.IsValid ? "Valid" : "Invalid",
                    errors = validation.Errors.ToArray(),
                    fullSolvability = ConfigurationVersions.FullSolvability
                }
            };
        }

        public static RunConfiguration FromDto(RunConfigurationDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            return new RunConfiguration(dto.seed, dto.generatorVersion, dto.rulesVersion,
                dto.catalogueVersion, dto.scenarioId, dto.managerKeypadPassword,
                dto.accessCardContainerPassword, dto.firstTwoDigits, dto.lastTwoDigits,
                dto.placements?.Select(p => p == null ? null :
                    new ItemPlacement(p.itemId, p.spawnPointId, p.roomId)),
                dto.departmentClue == null ? null : new DepartmentClueConfiguration(dto.departmentClue.targetDepartmentId,
                    dto.departmentClue.assignments?.Select(a => a == null ? null :
                        new DepartmentCodeAssignment(a.departmentId, a.code))),
                dto.logoPuzzle == null ? null : new LogoPuzzleConfiguration(dto.logoPuzzle.initialCells,
                    dto.logoPuzzle.witness, dto.logoPuzzle.attempts, dto.logoPuzzle.fallbackIndex));
        }
    }
}
