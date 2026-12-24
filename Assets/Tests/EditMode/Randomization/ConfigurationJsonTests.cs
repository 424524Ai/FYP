// Checks the actual export DTO through Unity JSON without writing files or creating scene objects.
using NUnit.Framework;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class ConfigurationJsonTests
    {
        [Test]
        public void JsonRoundTripPreservesLeadingZerosVersionsAndAssignments()
        {
            var config = TestData.Valid();
            var validation = RunConfigurationValidator.Validate(config, TestData.Catalogue());
            var dto = RunConfigurationExport.Create(config, validation, "DevelopmentCandidate");
            string json = JsonUtility.ToJson(dto);
            StringAssert.Contains("\"managerKeypadPassword\":\"0011\"", json);
            StringAssert.Contains("\"fullSolvability\":\"NotEvaluated\"", json);
            var restored = JsonUtility.FromJson<ConfigurationExportDocument>(json);
            var result = RunConfigurationExport.FromDto(restored.configuration);
            Assert.That(result.Seed, Is.EqualTo(0));
            Assert.That(result.GeneratorVersion, Is.EqualTo(1));
            Assert.That(result.RulesVersion, Is.EqualTo(2));
            Assert.That(result.CatalogueVersion, Is.EqualTo(2));
            Assert.That(result.ManagerKeypadPassword, Is.EqualTo("0011"));
            Assert.That(result.FirstTwoDigits, Is.EqualTo("00"));
            Assert.That(result.Placements[0].SpawnPointId, Is.EqualTo(config.Placements[0].SpawnPointId));
            Assert.That(restored.seedStatus, Is.EqualTo("DevelopmentCandidate"));
            Assert.That(restored.validation.basicConfiguration, Is.EqualTo("Valid"));
            Assert.That(restored.validation.fullSolvability, Is.EqualTo("NotEvaluated"));
            Assert.That(RunConfigurationValidator.Validate(result, TestData.Catalogue()).IsValid, Is.True);
            restored.configuration.placements[0].spawnPointId = "changed";
            Assert.That(result.Placements[0].SpawnPointId, Is.EqualTo(config.Placements[0].SpawnPointId));
        }

        [Test]
        public void InvalidDataExportsErrorsWithoutClaimingSolvability()
        {
            var invalid = TestData.Copy(TestData.Valid(), first: "99");
            var document = RunConfigurationExport.Create(invalid,
                RunConfigurationValidator.Validate(invalid, TestData.Catalogue()), "DevelopmentCandidate");
            Assert.That(document.validation.basicConfiguration, Is.EqualTo("Invalid"));
            Assert.That(document.validation.errors.Length, Is.GreaterThan(0));
            Assert.That(document.validation.fullSolvability, Is.EqualTo("NotEvaluated"));
        }

        [Test]
        public void CandidateAndApprovedStatusesAreExplicit()
        {
            var c = TestData.Valid();
            var v = RunConfigurationValidator.Validate(c, TestData.Catalogue());
            Assert.That(RunConfigurationExport.Create(c, v, "ApprovedSeed").seedStatus, Is.EqualTo("ApprovedSeed"));
            Assert.Throws<System.ArgumentException>(() => RunConfigurationExport.Create(c, v, "Unknown"));
        }
    }
}
