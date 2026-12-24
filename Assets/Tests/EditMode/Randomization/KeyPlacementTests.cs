// Checks the expanded catalogue while preserving independent password generation and explicit solvability limits.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class KeyPlacementTests
    {
        [TestCase(0, RoomIds.Reception)]
        [TestCase(1, RoomIds.Reception)]
        [TestCase(5, RoomIds.OpenOffice)]
        public void KeyPlacementIsDeterministic(int seed, string room)
        {
            var a = RunConfigurationGenerator.Generate(seed, TestData.PuzzleCatalogue());
            var b = RunConfigurationGenerator.Generate(seed, TestData.PuzzleCatalogue());
            Assert.That(a.Placements.Select(p => p.SpawnPointId), Is.EqualTo(b.Placements.Select(p => p.SpawnPointId)));
            Assert.That(a.Placements.Single(p => p.ItemId == ItemIds.DrawerKey).RoomId, Is.EqualTo(room));
            Assert.That(RunConfigurationValidator.Validate(a, TestData.PuzzleCatalogue()).IsValid, Is.True);
        }

        [Test]
        public void AddingKeyDoesNotConsumePasswordOrEarlierCardChoices()
        {
            for (int seed = 0; seed < 256; seed++)
            {
                var before = RunConfigurationGenerator.Generate(seed, TestData.Catalogue());
                var after = RunConfigurationGenerator.Generate(seed, TestData.PuzzleCatalogue());
                Assert.That(after.ManagerKeypadPassword, Is.EqualTo(before.ManagerKeypadPassword));
                Assert.That(after.AccessCardContainerPassword, Is.EqualTo(before.AccessCardContainerPassword));
                Assert.That(after.Placements[0].SpawnPointId, Is.EqualTo(before.Placements[0].SpawnPointId));
            }
        }

        [Test]
        public void FourAccessibleRoomsCanReceiveTheKey()
        {
            var rooms = Enumerable.Range(0, 256).Select(seed => RunConfigurationGenerator.Generate(seed,
                TestData.PuzzleCatalogue()).Placements.Single(p => p.ItemId == ItemIds.DrawerKey).RoomId).Distinct();
            Assert.That(rooms, Is.EquivalentTo(new[] { RoomIds.OpenOffice, RoomIds.MeetingRoom, RoomIds.ServerRoom, RoomIds.Reception }));
        }

        [Test]
        public void RequiredKeyAssignmentCannotBeOmitted()
        {
            var config = RunConfigurationGenerator.Generate(0, TestData.PuzzleCatalogue());
            var invalid = TestData.Copy(config, placements: config.Placements.Where(p => p.ItemId != ItemIds.DrawerKey));
            Assert.That(RunConfigurationValidator.Validate(invalid, TestData.PuzzleCatalogue()).IsValid, Is.False);
        }

        [Test]
        public void FixedNoteIsNotAnIndependentRandomAssignment()
        {
            var config = RunConfigurationGenerator.Generate(0, TestData.PuzzleCatalogue());
            Assert.That(config.Placements.Select(p => p.ItemId), Is.EquivalentTo(new[] { ItemIds.AccessCard, ItemIds.DrawerKey }));
            Assert.That(config.GeneratorVersion, Is.EqualTo(2));
            Assert.That(config.RulesVersion, Is.EqualTo(3));
            Assert.That(config.CatalogueVersion, Is.EqualTo(3));
            Assert.That(config.ScenarioId, Is.EqualTo("DepartmentCrossReferenceDemo"));
        }

        [Test]
        public void ExpandedExportRoundTripsBothAssignments()
        {
            var config = RunConfigurationGenerator.Generate(0, TestData.PuzzleCatalogue());
            var document = RunConfigurationExport.Create(config,
                RunConfigurationValidator.Validate(config, TestData.PuzzleCatalogue()), "DevelopmentCandidate");
            var roundTrip = JsonUtility.FromJson<ConfigurationExportDocument>(JsonUtility.ToJson(document));
            Assert.That(roundTrip.configuration.placements.Length, Is.EqualTo(2));
            Assert.That(roundTrip.configuration.lastTwoDigits, Is.EqualTo(config.LastTwoDigits));
            Assert.That(roundTrip.validation.fullSolvability, Is.EqualTo("NotEvaluated"));
        }
    }
}
