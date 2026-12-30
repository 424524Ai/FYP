// Exercises malformed configuration/catalogue rejection; full solvability stays NotEvaluated.
using System;
using System.Linq;
using NUnit.Framework;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class ValidationTests
    {
        [Test]
        public void ValidFoundationDataDoesNotClaimFullSolvability()
        {
            var result = RunConfigurationValidator.Validate(TestData.Valid(), TestData.Catalogue());
            Assert.That(result.IsValid, Is.True);
            Assert.That(result.FullSolvability, Is.EqualTo("NotEvaluated"));
        }

        [TestCase("")]
        [TestCase("123")]
        [TestCase("12345")]
        [TestCase("12a4")]
        [TestCase("１２３４")]
        [TestCase(null)]
        public void InvalidPasswordsAreRejected(string text)
        {
            var c = new RunConfiguration(0, 3, 4, 3, ConfigurationVersions.CurrentScenario,
                text, "1111", "00", "11", TestData.Valid().Placements, TestData.Valid().DepartmentClue, TestData.Valid().LogoPuzzle);
            Assert.That(RunConfigurationValidator.Validate(c, TestData.Catalogue()).IsValid, Is.False);
        }

        [Test]
        public void RepeatedDigitsAndLeadingZerosAreValid() =>
            Assert.That(RunConfigurationValidator.Validate(TestData.Valid(), TestData.Catalogue()).IsValid, Is.True);

        [Test]
        public void IdenticalPasswordsAreRejected() => AssertInvalid(TestData.Copy(TestData.Valid(), container: "0011"));

        [TestCase("99", "11")]
        [TestCase("00", "99")]
        [TestCase("", "11")]
        public void MismatchedFragmentsAreRejected(string first, string last) =>
            AssertInvalid(TestData.Copy(TestData.Valid(), first: first, last: last));

        [TestCase(2, 4, 3)]
        [TestCase(3, 3, 3)]
        [TestCase(3, 4, 2)]
        [TestCase(0, 4, 3)]
        public void UnsupportedVersionsAreRejected(int generator, int rules, int catalogue) =>
            AssertInvalid(TestData.Copy(TestData.Valid(), generator: generator, rules: rules, catalogue: catalogue));

        [Test]
        public void NegativeConfiguredSeedIsRejected() => AssertInvalid(TestData.Copy(TestData.Valid(), seed: -1));

        [Test]
        public void WrongScenarioIsRejected() => AssertInvalid(TestData.Copy(TestData.Valid(), scenario: "FullGame"));

        [Test]
        public void NullConfigurationIsRejected() =>
            Assert.That(RunConfigurationValidator.Validate(null, TestData.Catalogue()).IsValid, Is.False);

        [Test]
        public void MissingAssignmentsAreRejected()
        {
            AssertInvalid(TestData.Copy(TestData.Valid(), placements: new ItemPlacement[0]));
            AssertInvalid(new RunConfiguration(0, 3, 4, 3, ConfigurationVersions.CurrentScenario,
                "0011", "1111", "00", "11", null, TestData.Valid().DepartmentClue, TestData.Valid().LogoPuzzle));
        }

        [Test]
        public void DuplicateAssignmentsAreRejected() =>
            AssertInvalid(TestData.Copy(TestData.Valid(),
                placements: TestData.Valid().Placements.Concat(TestData.Valid().Placements)));

        [TestCase("access_card", "unknown", "open_office")]
        [TestCase("drawer_key", "access_card.open_office.desk_04_south", "open_office")]
        [TestCase("access_card", "access_card.open_office.desk_04_south", "reception")]
        public void WrongDedicatedAssignmentsAreRejected(string item, string point, string room) =>
            AssertInvalid(TestData.Copy(TestData.Valid(), placements: new[] { new ItemPlacement(item, point, room) }));

        [Test]
        public void NullPlacementIsRejected() =>
            AssertInvalid(TestData.Copy(TestData.Valid(), placements: new ItemPlacement[] { null }));

        [Test]
        public void NullAndEmptyCataloguesAreRejected()
        {
            Assert.That(RunConfigurationValidator.ValidateCatalogue(null).IsValid, Is.False);
            Assert.That(RunConfigurationValidator.ValidateCatalogue(new SpawnCatalogue(null, null)).IsValid, Is.False);
            Assert.Throws<ArgumentException>(() => RunConfigurationGenerator.Generate(0,
                new SpawnCatalogue(new SpawnCandidate[0], new[] { ItemIds.AccessCard })));
        }

        [Test]
        public void DuplicateCandidateIdsAreRejected()
        {
            var a = TestData.Catalogue();
            AssertCatalogueInvalid(new SpawnCatalogue(a.Candidates.Concat(new[] { a.Candidates[0] }), a.RequiredItemIds));
        }

        [TestCase("")]
        [TestCase("bad point")]
        [TestCase(null)]
        public void InvalidCandidateIdsAreRejected(string id) =>
            AssertCatalogueInvalid(new SpawnCatalogue(new[]
            {
                new SpawnCandidate(id, ItemIds.AccessCard, RoomIds.OpenOffice)
            }, new[] { ItemIds.AccessCard }));

        [Test]
        public void NullCandidatesAreRejected() =>
            AssertCatalogueInvalid(new SpawnCatalogue(new SpawnCandidate[] { null }, new[] { ItemIds.AccessCard }));

        [TestCase("access_card", "reception")]
        [TestCase("drawer_key", "managers_office")]
        [TestCase("unknown_item", "open_office")]
        public void DisallowedItemRoomPairsAreRejected(string item, string room) =>
            AssertCatalogueInvalid(new SpawnCatalogue(new[] { new SpawnCandidate("point.a", item, room) },
                new[] { item }));

        [Test]
        public void MissingRequiredItemCandidatesAreRejected() =>
            AssertCatalogueInvalid(new SpawnCatalogue(TestData.Catalogue().Candidates,
                new[] { ItemIds.AccessCard, ItemIds.DrawerKey }));

        [Test]
        public void DuplicateRequiredItemsAndUnsupportedCatalogueVersionAreRejected()
        {
            AssertCatalogueInvalid(new SpawnCatalogue(TestData.Catalogue().Candidates,
                new[] { ItemIds.AccessCard, ItemIds.AccessCard }));
            AssertCatalogueInvalid(new SpawnCatalogue(TestData.Catalogue().Candidates,
                new[] { ItemIds.AccessCard }, 1));
        }

        private static void AssertInvalid(RunConfiguration c) =>
            Assert.That(RunConfigurationValidator.Validate(c, TestData.Catalogue()).IsValid, Is.False);

        private static void AssertCatalogueInvalid(SpawnCatalogue c)
        {
            Assert.That(RunConfigurationValidator.ValidateCatalogue(c).IsValid, Is.False);
            Assert.Throws<ArgumentException>(() => RunConfigurationGenerator.Generate(0, c));
        }
    }
}
