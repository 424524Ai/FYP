// Generates all declared values before Unity placement, using separate password and placement streams.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EscapeTheOffice.Randomization
{
    public static class RunConfigurationGenerator
    {
        public static RunConfiguration Generate(int seed, SpawnCatalogue catalogue)
        {
            if (seed < 0) throw new ArgumentOutOfRangeException(nameof(seed));
            var check = RunConfigurationValidator.ValidateCatalogue(catalogue);
            if (!check.IsValid) throw new ArgumentException(string.Join(" ", check.Errors));

            var passwords = DeterministicRandom.ForSeed(seed, DeterministicRandom.PasswordStream);
            var locations = DeterministicRandom.ForSeed(seed, DeterministicRandom.PlacementStream);
            uint manager = passwords.NextBounded(10000);
            // Select from the remaining 9,999 values without a password-retry loop.
            uint container = passwords.NextBounded(9999);
            if (container >= manager) container++;
            string managerText = manager.ToString("D4", CultureInfo.InvariantCulture);
            string containerText = container.ToString("D4", CultureInfo.InvariantCulture);
            var placements = new List<ItemPlacement>();
            foreach (string item in catalogue.RequiredItemIds.OrderBy(x => x, StringComparer.Ordinal))
            {
                var candidates = catalogue.Candidates.Where(p => p.ItemId == item)
                    .OrderBy(p => p.SpawnPointId, StringComparer.Ordinal).ToArray();
                var selected = candidates[(int)locations.NextBounded((uint)candidates.Length)];
                placements.Add(new ItemPlacement(item, selected.SpawnPointId, selected.RoomId));
            }
            return new RunConfiguration(seed, ConfigurationVersions.Generator, ConfigurationVersions.Rules,
                catalogue.Version, ConfigurationVersions.CurrentScenario, managerText, containerText,
                managerText.Substring(0, 2), managerText.Substring(2, 2), placements,
                GenerateDepartmentClue(seed, managerText.Substring(0, 2)), LogoPuzzleGenerator.Generate(seed));
        }

        public static DepartmentClueConfiguration GenerateDepartmentClue(int seed, string correctCode)
        {
            if (!RunConfigurationValidator.IsDepartmentCode(correctCode))
                throw new ArgumentException("Department code must contain two ASCII digits.", nameof(correctCode));
            var random = DeterministicRandom.ForSeed(seed, DeterministicRandom.DepartmentStream);
            string target = Departments.All[(int)random.NextBounded((uint)Departments.All.Count)].Id;
            var remaining = Enumerable.Range(0, 100)
                .Select(v => v.ToString("D2", CultureInfo.InvariantCulture)).Where(v => v != correctCode).ToList();
            var assignments = new List<DepartmentCodeAssignment>();
            foreach (var department in Departments.All)
            {
                if (department.Id == target)
                    assignments.Add(new DepartmentCodeAssignment(department.Id, correctCode));
                else
                {
                    // Draw without replacement, in the fixed catalogue order.
                    int index = (int)random.NextBounded((uint)remaining.Count);
                    assignments.Add(new DepartmentCodeAssignment(department.Id, remaining[index]));
                    remaining.RemoveAt(index);
                }
            }
            return new DepartmentClueConfiguration(target, assignments);
        }
    }
}
