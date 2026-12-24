// Checks published PCG outputs and deterministic configuration behaviour without scene mutation.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class GenerationTests
    {
        [Test]
        public void PcgMatchesPublishedReferenceVector()
        {
            // Published pcg-c-basic demo: initstate=42, initseq=54.
            var random = new DeterministicRandom(42, 54);
            uint[] expected = { 0xa15c02b7, 0x7b47f409, 0xba1d3330, 0x83d2f293, 0xbfa4784b, 0xcbed606e };
            foreach (uint value in expected) Assert.That(random.NextUInt(), Is.EqualTo(value));
        }

        [Test]
        public void PcgBoundedSelectionRespectsBounds()
        {
            foreach (uint bound in new uint[] { 1, 3, 9999, 10000, 2147483649, uint.MaxValue })
            {
                var random = new DeterministicRandom(42, 54);
                for (int i = 0; i < 128; i++) Assert.That(random.NextBounded(bound), Is.LessThan(bound));
            }
        }

        [Test]
        public void PcgRejectsZeroBound() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => new DeterministicRandom(0, 54).NextBounded(0));

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(42)]
        [TestCase(int.MaxValue)]
        public void RepeatedGenerationAndBoundarySeedsAreDeterministic(int seed)
        {
            var a = RunConfigurationGenerator.Generate(seed, TestData.Catalogue());
            var b = RunConfigurationGenerator.Generate(seed, TestData.Catalogue());
            Assert.That(a.Seed, Is.EqualTo(seed));
            Assert.That(a.ManagerKeypadPassword, Is.EqualTo(b.ManagerKeypadPassword));
            Assert.That(a.AccessCardContainerPassword, Is.EqualTo(b.AccessCardContainerPassword));
            Assert.That(a.Placements[0].SpawnPointId, Is.EqualTo(b.Placements[0].SpawnPointId));
            Assert.That(RunConfigurationValidator.Validate(a, TestData.Catalogue()).IsValid, Is.True);
        }

        [Test]
        public void GeneratedPasswordsAreAsciiDistinctAndFragmentsMatch()
        {
            for (int seed = 0; seed < 256; seed++)
            {
                var c = RunConfigurationGenerator.Generate(seed, TestData.Catalogue());
                Assert.That(RunConfigurationValidator.IsPassword(c.ManagerKeypadPassword), Is.True);
                Assert.That(RunConfigurationValidator.IsPassword(c.AccessCardContainerPassword), Is.True);
                Assert.That(c.ManagerKeypadPassword, Is.Not.EqualTo(c.AccessCardContainerPassword));
                Assert.That(c.FirstTwoDigits + c.LastTwoDigits, Is.EqualTo(c.ManagerKeypadPassword));
            }
        }

        [Test]
        public void GenerationIncludesLeadingZerosAndRepeatedDigits()
        {
            var configurations = Enumerable.Range(0, 256)
                .Select(seed => RunConfigurationGenerator.Generate(seed, TestData.Catalogue())).ToArray();
            Assert.That(configurations.Any(c => c.ManagerKeypadPassword.StartsWith("0")), Is.True);
            Assert.That(configurations.Any(c => c.ManagerKeypadPassword.Distinct().Count() < 4), Is.True);
        }

        [Test]
        public void PlacementChangesCannotChangePasswords()
        {
            var expanded = new SpawnCatalogue(TestData.Catalogue().Candidates.Concat(new[]
            {
                new SpawnCandidate("access_card.open_office.extra", ItemIds.AccessCard, RoomIds.OpenOffice),
                new SpawnCandidate("drawer_key.reception.a", ItemIds.DrawerKey, RoomIds.Reception),
                new SpawnCandidate("inspection_clue.meeting.a", ItemIds.InspectionClue, RoomIds.MeetingRoom)
            }), new[] { ItemIds.InspectionClue, ItemIds.DrawerKey, ItemIds.AccessCard });
            for (int seed = 0; seed < 32; seed++)
            {
                var a = RunConfigurationGenerator.Generate(seed, TestData.Catalogue());
                var b = RunConfigurationGenerator.Generate(seed, expanded);
                Assert.That(a.ManagerKeypadPassword, Is.EqualTo(b.ManagerKeypadPassword));
                Assert.That(a.AccessCardContainerPassword, Is.EqualTo(b.AccessCardContainerPassword));
                Assert.That(a.FirstTwoDigits, Is.EqualTo(b.FirstTwoDigits));
                Assert.That(a.LastTwoDigits, Is.EqualTo(b.LastTwoDigits));
            }
        }

        [Test]
        public void PasswordAndPlacementStreamsHaveIndependentState()
        {
            var password = DeterministicRandom.ForSeed(42, DeterministicRandom.PasswordStream);
            var expected = DeterministicRandom.ForSeed(42, DeterministicRandom.PasswordStream);
            var placement = DeterministicRandom.ForSeed(42, DeterministicRandom.PlacementStream);
            for (int i = 0; i < 100; i++) placement.NextUInt();
            Assert.That(password.NextUInt(), Is.EqualTo(expected.NextUInt()));
            Assert.That(DeterministicRandom.PasswordStream, Is.Not.EqualTo(DeterministicRandom.PlacementStream));
        }

        [Test]
        public void UnityGlobalRandomCallsCannotAffectGeneration()
        {
            var original = UnityEngine.Random.state;
            try
            {
                var a = RunConfigurationGenerator.Generate(123, TestData.Catalogue());
                UnityEngine.Random.InitState(999);
                for (int i = 0; i < 100; i++) UnityEngine.Random.Range(0, 10000);
                var b = RunConfigurationGenerator.Generate(123, TestData.Catalogue());
                Assert.That(a.ManagerKeypadPassword, Is.EqualTo(b.ManagerKeypadPassword));
                Assert.That(a.AccessCardContainerPassword, Is.EqualTo(b.AccessCardContainerPassword));
                Assert.That(a.Placements[0].SpawnPointId, Is.EqualTo(b.Placements[0].SpawnPointId));
            }
            finally { UnityEngine.Random.state = original; }
        }

        [Test]
        public void CandidateAndRequiredItemOrderDoesNotChangeGeneration()
        {
            var baseCatalogue = new SpawnCatalogue(TestData.Catalogue().Candidates.Concat(new[]
            {
                new SpawnCandidate("drawer_key.reception.a", ItemIds.DrawerKey, RoomIds.Reception)
            }), new[] { ItemIds.AccessCard, ItemIds.DrawerKey });
            var reversed = new SpawnCatalogue(baseCatalogue.Candidates.Reverse(), baseCatalogue.RequiredItemIds.Reverse());
            var a = RunConfigurationGenerator.Generate(42, baseCatalogue);
            var b = RunConfigurationGenerator.Generate(42, reversed);
            CollectionAssert.AreEqual(a.Placements.Select(p => p.SpawnPointId), b.Placements.Select(p => p.SpawnPointId));
        }

        [Test]
        public void NegativeSeedIsRejected() =>
            Assert.Throws<ArgumentOutOfRangeException>(() => RunConfigurationGenerator.Generate(-1, TestData.Catalogue()));

        [Test]
        public void ConfigurationAndCatalogueDefensivelyCopyCollections()
        {
            var list = new List<ItemPlacement>(TestData.Valid().Placements);
            var c = TestData.Copy(TestData.Valid(), placements: list);
            list.Clear();
            Assert.That(c.Placements.Count, Is.EqualTo(1));
            Assert.Throws<NotSupportedException>(() => ((IList<ItemPlacement>)c.Placements).Clear());
            Assert.That(typeof(ItemPlacement).GetProperties().All(p => p.SetMethod == null), Is.True);
            Assert.That(typeof(RunConfiguration).GetProperties().All(p => p.SetMethod == null), Is.True);
            var points = TestData.Catalogue().Candidates.ToList();
            var items = new List<string> { ItemIds.AccessCard };
            var catalogue = new SpawnCatalogue(points, items);
            points.Clear(); items.Clear();
            Assert.That(catalogue.Candidates.Count, Is.EqualTo(3));
            Assert.That(catalogue.RequiredItemIds.Count, Is.EqualTo(1));
        }

        [Test]
        public void VersionsAndScenarioAreExplicit()
        {
            var c = RunConfigurationGenerator.Generate(0, TestData.Catalogue());
            Assert.That(c.GeneratorVersion, Is.EqualTo(2));
            Assert.That(c.RulesVersion, Is.EqualTo(3));
            Assert.That(c.CatalogueVersion, Is.EqualTo(3));
            Assert.That(c.ScenarioId, Is.EqualTo("DepartmentCrossReferenceDemo"));
        }
    }
}
