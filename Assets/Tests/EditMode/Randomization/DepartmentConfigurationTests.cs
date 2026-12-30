// Checks the new immutable department contract without scene or runtime mutations.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class DepartmentConfigurationTests
    {
        [TestCase(0, "operations", "20")]
        [TestCase(1, "technical_support", "75")]
        [TestCase(5, "finance", "80")]
        [TestCase(64, "security", "05")]
        [TestCase(int.MaxValue, null, null)]
        public void DepartmentGenerationIsDeterministic(int seed, string expectedTarget, string expectedCode)
        {
            var a = RunConfigurationGenerator.Generate(seed, TestData.PuzzleCatalogue());
            var b = RunConfigurationGenerator.Generate(seed, TestData.PuzzleCatalogue());
            Assert.That(a.DepartmentClue.TargetDepartmentId, Is.EqualTo(b.DepartmentClue.TargetDepartmentId));
            CollectionAssert.AreEqual(a.DepartmentClue.Assignments.Select(x => x.Code), b.DepartmentClue.Assignments.Select(x => x.Code));
            Assert.That(RunConfigurationValidator.Validate(a, TestData.PuzzleCatalogue()).IsValid, Is.True);
            if (expectedTarget != null)
            {
                Assert.That(a.DepartmentClue.TargetDepartmentId, Is.EqualTo(expectedTarget));
                Assert.That(a.FirstTwoDigits, Is.EqualTo(expectedCode));
            }
        }

        [TestCase("00")]
        [TestCase("05")]
        [TestCase("11")]
        [TestCase("99")]
        public void CodesAreUniqueAsciiAndCorrectCodeIsPreserved(string correct)
        {
            for (int seed = 0; seed < 100; seed++)
            {
                var c = RunConfigurationGenerator.GenerateDepartmentClue(seed, correct);
                Assert.That(RunConfigurationValidator.IsDepartmentClueValid(c, correct), Is.True);
                Assert.That(c.Assignments.Select(x => x.Code).Distinct().Count(), Is.EqualTo(6));
                Assert.That(c.Assignments.Single(x => x.DepartmentId == c.TargetDepartmentId).Code, Is.EqualTo(correct));
            }
        }

        [TestCase("missing")]
        [TestCase("duplicate department")]
        [TestCase("duplicate code")]
        [TestCase("wrong target")]
        [TestCase("unknown")]
        [TestCase("unicode")]
        [TestCase("null row")]
        public void InvalidDepartmentDataIsRejected(string defect)
        {
            var c = TestData.Valid(); var rows = c.DepartmentClue.Assignments.ToList();
            string target = c.DepartmentClue.TargetDepartmentId;
            if (defect == "missing") rows.RemoveAt(0);
            if (defect == "duplicate department") rows[1] = new DepartmentCodeAssignment(rows[0].DepartmentId, rows[1].Code);
            if (defect == "duplicate code") rows[1] = new DepartmentCodeAssignment(rows[1].DepartmentId, rows[0].Code);
            if (defect == "wrong target") target = rows.First(x => x.DepartmentId != target).DepartmentId;
            if (defect == "unknown") rows[0] = new DepartmentCodeAssignment("unknown", rows[0].Code);
            if (defect == "unicode") rows[0] = new DepartmentCodeAssignment(rows[0].DepartmentId, "０５");
            if (defect == "null row") rows[0] = null;
            var invalid = new RunConfiguration(c.Seed,c.GeneratorVersion,c.RulesVersion,c.CatalogueVersion,c.ScenarioId,
                c.ManagerKeypadPassword,c.AccessCardContainerPassword,c.FirstTwoDigits,c.LastTwoDigits,c.Placements,
                new DepartmentClueConfiguration(target,rows), c.LogoPuzzle);
            Assert.That(RunConfigurationValidator.Validate(invalid, TestData.Catalogue()).IsValid, Is.False);
        }

        [Test]
        public void MissingDepartmentDataRejectsOtherwiseValidConfiguration()
        {
            var c=TestData.Valid();
            var invalid=new RunConfiguration(c.Seed,c.GeneratorVersion,c.RulesVersion,c.CatalogueVersion,c.ScenarioId,
                c.ManagerKeypadPassword,c.AccessCardContainerPassword,c.FirstTwoDigits,c.LastTwoDigits,c.Placements, null, c.LogoPuzzle);
            Assert.That(RunConfigurationValidator.Validate(invalid,TestData.Catalogue()).IsValid,Is.False);
        }

        [Test]
        public void DepartmentCollectionsCannotBeMutated()
        {
            var rows=TestData.Valid().DepartmentClue.Assignments.ToList();
            var c=new DepartmentClueConfiguration("security",rows); rows.Clear();
            Assert.That(c.Assignments.Count,Is.EqualTo(6));
            Assert.Throws<NotSupportedException>(()=>((IList<DepartmentCodeAssignment>)c.Assignments).Clear());
            Assert.Throws<NotSupportedException>(()=>((IList<DepartmentDefinition>)Departments.All).Clear());
        }

        [Test]
        public void JsonPreservesDepartmentCodesAndRejectsLegacyMetadata()
        {
            var c=RunConfigurationGenerator.Generate(64,TestData.PuzzleCatalogue());
            var json=JsonUtility.ToJson(RunConfigurationExport.Create(c,RunConfigurationValidator.Validate(c,TestData.PuzzleCatalogue()),"DevelopmentCandidate"));
            StringAssert.Contains("\"code\":\"05\"",json);
            var copy=RunConfigurationExport.FromDto(JsonUtility.FromJson<ConfigurationExportDocument>(json).configuration);
            Assert.That(RunConfigurationValidator.Validate(copy,TestData.PuzzleCatalogue()).IsValid,Is.True);
            Assert.That(copy.DepartmentClue.TargetDepartmentId,Is.EqualTo("security"));
            Assert.That(RunConfigurationValidator.Validate(TestData.Copy(c,generator:1,rules:2,catalogue:2),TestData.PuzzleCatalogue()).IsValid,Is.False);
        }

        [Test]
        public void NewStreamPreservesPublishedPasswordAndEarlierPlacementOutputs()
        {
            foreach(var pair in new[]{new[]{0,2051},new[]{1,7577},new[]{5,8073},new[]{64,578}})
                Assert.That(RunConfigurationGenerator.Generate(pair[0],TestData.PuzzleCatalogue()).ManagerKeypadPassword,Is.EqualTo(pair[1].ToString("D4")));
            for(int seed=0;seed<128;seed++)
            {
                var before=RunConfigurationGenerator.Generate(seed,TestData.PuzzleCatalogue());
                var password=DeterministicRandom.ForSeed(seed,54);
                Assert.That(before.ManagerKeypadPassword,Is.EqualTo(password.NextBounded(10000).ToString("D4")));
                var placement=DeterministicRandom.ForSeed(seed,55);
                foreach(var item in TestData.PuzzleCatalogue().RequiredItemIds.OrderBy(x=>x,StringComparer.Ordinal))
                {
                    var candidates=TestData.PuzzleCatalogue().Candidates.Where(x=>x.ItemId==item).OrderBy(x=>x.SpawnPointId,StringComparer.Ordinal).ToArray();
                    Assert.That(before.Placements.Single(x=>x.ItemId==item).SpawnPointId,Is.EqualTo(candidates[(int)placement.NextBounded((uint)candidates.Length)].SpawnPointId));
                }
            }
        }
    }
}
