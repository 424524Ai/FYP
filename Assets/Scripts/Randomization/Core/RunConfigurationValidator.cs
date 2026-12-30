// Checks the foundation's data contract; complete puzzle solvability is not evaluated.
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace EscapeTheOffice.Randomization
{
    public sealed class ConfigurationValidationResult
    {
        public IReadOnlyList<string> Errors { get; }
        public bool IsValid => Errors.Count == 0;
        public string FullSolvability => ConfigurationVersions.FullSolvability;

        public ConfigurationValidationResult(IEnumerable<string> errors)
        {
            Errors = new ReadOnlyCollection<string>(new List<string>(errors));
        }
    }

    public static class RunConfigurationValidator
    {
        public static bool IsStableIdentifier(string value)
        {
            return !string.IsNullOrEmpty(value) && value.All(c =>
                (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') ||
                c == '.' || c == '_' || c == '-');
        }

        public static bool IsPassword(string value)
        {
            return value != null && value.Length == 4 &&
                value.All(c => c >= '0' && c <= '9');
        }

        public static bool IsDepartmentCode(string value) => value != null && value.Length == 2 &&
            value.All(c => c >= '0' && c <= '9');

        public static bool IsDepartmentClueValid(DepartmentClueConfiguration clue, string correctCode)
        {
            if (clue == null || !IsDepartmentCode(correctCode) || Departments.NameFor(clue.TargetDepartmentId) == null ||
                clue.Assignments == null || clue.Assignments.Count != Departments.All.Count) return false;
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var codes = new HashSet<string>(StringComparer.Ordinal);
            foreach (var row in clue.Assignments)
                if (row == null || Departments.NameFor(row.DepartmentId) == null || !ids.Add(row.DepartmentId) ||
                    !IsDepartmentCode(row.Code) || !codes.Add(row.Code)) return false;
            return clue.Assignments.Single(a => a.DepartmentId == clue.TargetDepartmentId).Code == correctCode;
        }

        public static bool IsAllowedRoom(string itemId, string roomId)
        {
            bool common = roomId == RoomIds.OpenOffice || roomId == RoomIds.MeetingRoom ||
                roomId == RoomIds.ServerRoom;
            if (itemId == ItemIds.AccessCard) return common;
            return (itemId == ItemIds.DrawerKey || itemId == ItemIds.InspectionClue) &&
                (common || roomId == RoomIds.Reception);
        }

        public static ConfigurationValidationResult ValidateCatalogue(SpawnCatalogue catalogue)
        {
            var errors = new List<string>();
            if (catalogue == null) return new ConfigurationValidationResult(new[] { "Catalogue is required." });
            if (catalogue.Version != ConfigurationVersions.Catalogue)
                errors.Add("Unsupported catalogue version.");
            if (catalogue.RequiredItemIds == null || catalogue.RequiredItemIds.Count == 0)
                errors.Add("At least one required item is needed.");
            else
            {
                var items = new HashSet<string>(StringComparer.Ordinal);
                foreach (string item in catalogue.RequiredItemIds)
                {
                    if (item != ItemIds.AccessCard && item != ItemIds.DrawerKey && item != ItemIds.InspectionClue)
                        errors.Add("Unknown required item: " + item);
                    if (item == null || !items.Add(item)) errors.Add("Duplicate or null required item.");
                }
            }

            if (catalogue.Candidates == null || catalogue.Candidates.Count == 0)
                errors.Add("Dedicated spawn candidates are required.");
            else
            {
                var ids = new HashSet<string>(StringComparer.Ordinal);
                foreach (var point in catalogue.Candidates)
                {
                    if (point == null) { errors.Add("Null spawn candidate."); continue; }
                    if (!IsStableIdentifier(point.SpawnPointId)) errors.Add("Invalid spawn point ID.");
                    if (point.SpawnPointId == null || !ids.Add(point.SpawnPointId))
                        errors.Add("Duplicate or null spawn point ID.");
                    if (!IsAllowedRoom(point.ItemId, point.RoomId))
                        errors.Add("Invalid dedicated item/room assignment: " + point.SpawnPointId);
                }
            }
            if (catalogue.RequiredItemIds != null && catalogue.Candidates != null)
                foreach (string item in catalogue.RequiredItemIds)
                    if (!catalogue.Candidates.Any(p => p != null && p.ItemId == item))
                        errors.Add("No candidates for required item: " + item);
            return new ConfigurationValidationResult(errors);
        }

        public static ConfigurationValidationResult Validate(RunConfiguration config, SpawnCatalogue catalogue)
        {
            var errors = new List<string>(ValidateCatalogue(catalogue).Errors);
            if (config == null)
            {
                errors.Add("Run Configuration is required.");
                return new ConfigurationValidationResult(errors);
            }
            if (config.Seed < 0) errors.Add("Seed must be a non-negative int.");
            if (config.GeneratorVersion != ConfigurationVersions.Generator ||
                config.RulesVersion != ConfigurationVersions.Rules ||
                config.CatalogueVersion != ConfigurationVersions.Catalogue ||
                (catalogue != null && config.CatalogueVersion != catalogue.Version))
                errors.Add("Unsupported configuration versions.");
            if (config.ScenarioId != ConfigurationVersions.CurrentScenario)
                errors.Add("Unsupported foundation scenario.");
            bool managerValid = IsPassword(config.ManagerKeypadPassword);
            if (!managerValid || !IsPassword(config.AccessCardContainerPassword))
                errors.Add("Passwords must contain exactly four ASCII digits.");
            if (config.ManagerKeypadPassword == config.AccessCardContainerPassword)
                errors.Add("Passwords must differ.");
            if (!managerValid || config.FirstTwoDigits != config.ManagerKeypadPassword.Substring(0, 2) ||
                config.LastTwoDigits != config.ManagerKeypadPassword.Substring(2, 2))
                errors.Add("Keypad clue fragments do not match.");
            if (!IsDepartmentClueValid(config.DepartmentClue, config.FirstTwoDigits))
                errors.Add("Department clue data is missing or invalid.");
            errors.AddRange(LogoPuzzleValidator.Validate(config.LogoPuzzle));

            if (config.Placements == null) errors.Add("Item assignments are required.");
            else
            {
                var assigned = new HashSet<string>(StringComparer.Ordinal);
                foreach (var placement in config.Placements)
                {
                    if (placement == null) { errors.Add("Null item assignment."); continue; }
                    if (placement.ItemId == null || !assigned.Add(placement.ItemId))
                        errors.Add("Duplicate or null item assignment.");
                    if (catalogue == null || catalogue.RequiredItemIds == null ||
                        !catalogue.RequiredItemIds.Contains(placement.ItemId))
                        errors.Add("Unexpected item assignment.");
                    var point = catalogue?.Candidates?.FirstOrDefault(p =>
                        p != null && p.SpawnPointId == placement.SpawnPointId);
                    if (point == null || point.ItemId != placement.ItemId || point.RoomId != placement.RoomId)
                        errors.Add("Assignment does not match its dedicated spawn candidate.");
                }
                if (catalogue?.RequiredItemIds != null)
                    foreach (string item in catalogue.RequiredItemIds)
                        if (!assigned.Contains(item)) errors.Add("Missing item assignment: " + item);
            }
            return new ConfigurationValidationResult(errors);
        }
    }
}
