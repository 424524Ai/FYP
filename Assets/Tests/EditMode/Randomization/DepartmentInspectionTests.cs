// Exercises actual memo text geometry through the existing controller in disposable Editor fixtures.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEditor;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class DepartmentInspectionTests
    {
        private InspectionFixture fixture;
        [TearDown] public void Cleanup() { fixture?.Cleanup(); }

        [TestCase("administration")]
        [TestCase("finance")]
        [TestCase("human_resources")]
        [TestCase("operations")]
        [TestCase("security")]
        [TestCase("technical_support")]
        public void SixLineMemoFitsEveryDepartmentWithoutNumericDisclosure(string target)
        {
            var config=Enumerable.Range(0,200).Select(s=>RunConfigurationGenerator.Generate(s,TestData.PuzzleCatalogue()))
                .First(c=>c.DepartmentClue.TargetDepartmentId==target);
            fixture=new InspectionFixture();fixture.Configure(config);
            var memo=InspectionFixture.Asset("SecurityMemo");string before=EditorJsonUtility.ToJson(memo);
            fixture.Select(memo,false);BindDepartment(fixture,memo);
            Assert.That(fixture.Inspect(),Is.True);
            var text=fixture.Pivot.GetComponentsInChildren(Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro",true)).Single();
            string content=StartupFixture.Get<string>(text,"text");
            Assert.That(content.Split('\n').Length,Is.EqualTo(6));
            Assert.That(content,Does.Contain(Departments.NameFor(target)));
            Assert.That(content.Any(char.IsDigit),Is.False);
            Assert.That(StartupFixture.Get<bool>(text,"isTextOverflowing"),Is.False);
            Assert.That(text.gameObject.layer,Is.EqualTo(8));
            Assert.That(fixture.Pivot.GetComponentsInChildren<Collider>().Length,Is.Zero);
            fixture.CloseAndRestore();Assert.That(fixture.Pivot.childCount,Is.Zero);
            Assert.That(fixture.Inspect(),Is.True);fixture.CloseAndRestore();
            Assert.That(EditorJsonUtility.ToJson(memo),Is.EqualTo(before));
        }

        public static void BindDepartment(InspectionFixture f, ScriptableObject item)
        {
            var type=StartupFixture.GameplayType("InspectionClueBinding");var binding=Activator.CreateInstance(type);
            StartupFixture.Set(binding,"item",item);StartupFixture.Set(binding,"source",InspectionClueSource.DepartmentHint);
            var array=Array.CreateInstance(type,1);array.SetValue(binding,0);StartupFixture.Set(f.Controller,"clueBindings",array);
        }

        [Test]
        public void LeadingZeroAnswerIsInDirectoryNotMemo()
        {
            var c=RunConfigurationGenerator.Generate(64,TestData.PuzzleCatalogue());
            Assert.That(c.FirstTwoDigits,Is.EqualTo("05"));
            string text;Assert.That(InspectionClueText.TryFormat(c,InspectionClueSource.DepartmentHint,out text),Is.True);
            Assert.That(text,Does.Contain("Security"));Assert.That(text.Any(char.IsDigit),Is.False);
            Assert.That(c.DepartmentClue.Assignments.Single(x=>x.DepartmentId=="security").Code,Is.EqualTo("05"));
        }

        [Test]
        public void ExistingSerializedSourcesRemainStableAndAssetsHaveNoDynamicClues()
        {
            Assert.That((int)InspectionClueSource.FirstTwoDigits,Is.Zero);
            Assert.That((int)InspectionClueSource.LastTwoDigits,Is.EqualTo(1));
            var memo=InspectionFixture.Asset("SecurityMemo");var so=new SerializedObject(memo);
            Assert.That(so.FindProperty("description").stringValue,Is.EqualTo("An internal security memo."));
            var prefab=(GameObject)so.FindProperty("inspectionPrefab").objectReferenceValue;
            Assert.That(prefab.GetComponentsInChildren<Component>(true).All(c=>c is Transform||c is MeshFilter||c is MeshRenderer),Is.True);
            Assert.That(prefab.GetComponentsInChildren<Transform>(true).Count(t=>t.name=="InspectionTextAnchor"),Is.EqualTo(1));
        }

        [Test]
        public void MissingDepartmentDataCannotProduceHint()
        {
            var c=TestData.Valid();var invalid=new RunConfiguration(c.Seed,c.GeneratorVersion,c.RulesVersion,c.CatalogueVersion,c.ScenarioId,
                c.ManagerKeypadPassword,c.AccessCardContainerPassword,c.FirstTwoDigits,c.LastTwoDigits,c.Placements, null, c.LogoPuzzle);
            string text;Assert.That(InspectionClueText.TryFormat(invalid,InspectionClueSource.DepartmentHint,out text),Is.False);
            Assert.That(text,Is.Null);
        }
    }
}
