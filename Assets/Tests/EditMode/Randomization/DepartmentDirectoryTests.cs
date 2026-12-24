// Tests disposable directory meshes and read-only startup preview failure; no Play Mode is entered.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEditor;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class DepartmentDirectoryTests
    {
        private StartupFixture fixture;
        [TearDown] public void Cleanup() { fixture?.Cleanup(); fixture=null; }
        private bool Prepare(RunConfiguration config,out string error)
        {
            var args=new object[]{config,null};
            bool result=(bool)fixture.Directory.GetType().GetMethod("TryPrepare").Invoke(fixture.Directory,args);
            error=(string)args[1];return result;
        }

        [TestCase(0)]
        [TestCase(64)]
        public void DirectoryUsesAllUniformFixedOrderRowsAndCleansUp(int seed)
        {
            fixture=new StartupFixture(seed);fixture.Root.SetActive(true);var c=fixture.Generate(seed);string error;
            Assert.That(Prepare(c,out error),Is.True,error);
            var type=Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro",true);
            var texts=fixture.Directory.GetComponentsInChildren(type);
            Assert.That(texts.Length,Is.EqualTo(3));
            var names=texts.Single(t=>t.name=="Departments");var codes=texts.Single(t=>t.name=="Codes");
            Assert.That(StartupFixture.Get<string>(names,"text").Split('\n'),Is.EqualTo(Departments.All.Select(d=>d.Name)));
            var expected=Departments.All.Select(d=>c.DepartmentClue.Assignments.Single(a=>a.DepartmentId==d.Id).Code);
            Assert.That(StartupFixture.Get<string>(codes,"text").Split('\n'),Is.EqualTo(expected));
            Assert.That(StartupFixture.Get<float>(names,"fontSize"),Is.EqualTo(StartupFixture.Get<float>(codes,"fontSize")));
            foreach(var text in texts)
            {
                Assert.That(StartupFixture.Get<bool>(text,"isTextOverflowing"),Is.False);
                Assert.That(StartupFixture.Get<bool>(text,"richText"),Is.False);
                Assert.That(text.gameObject.hideFlags.HasFlag(HideFlags.DontSave),Is.True);
            }
            Assert.That(Prepare(c,out error),Is.True,error);
            Assert.That(fixture.Directory.GetComponentsInChildren(type).Length,Is.EqualTo(3));
            fixture.Directory.GetType().GetMethod("Clear").Invoke(fixture.Directory,null);
            Assert.That(fixture.Directory.GetComponentsInChildren(type).Length,Is.Zero);
        }

        [TestCase("anchor")]
        [TestCase("disabled")]
        [TestCase("configuration")]
        [TestCase("inactive anchor")]
        [TestCase("hidden backplate")]
        public void InvalidDirectoryCannotPreparePartialContent(string defect)
        {
            fixture=new StartupFixture(0);fixture.Root.SetActive(true);var c=fixture.Generate(0);string error;
            Assert.That(Prepare(c,out error),Is.True,error);
            if(defect=="anchor")StartupFixture.Set(fixture.Directory,"textAnchor",null);
            if(defect=="disabled")((Behaviour)fixture.Directory).enabled=false;
            if(defect=="configuration")c=null;
            if(defect=="inactive anchor")((Transform)new SerializedObject(fixture.Directory).FindProperty("textAnchor").objectReferenceValue).gameObject.SetActive(false);
            if(defect=="hidden backplate")((MeshRenderer)new SerializedObject(fixture.Directory).FindProperty("backplate").objectReferenceValue).enabled=false;
            Assert.That(Prepare(c,out error),Is.False);
            Assert.That(fixture.Directory.GetComponentsInChildren(Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro",true)).Length,Is.Zero);
        }

        [Test]
        public void PreviewRejectsMissingDirectoryWithoutApplyingAnyPlacement()
        {
            fixture=new StartupFixture(0);fixture.Root.SetActive(true);var before=fixture.Card.position;
            StartupFixture.Set(fixture.Session,"departmentDirectory",null);
            var args=new object[]{null,null,null,null};
            Assert.That((bool)fixture.Session.GetType().GetMethod("TryBuildPreview").Invoke(fixture.Session,args),Is.False);
            Assert.That((string)args[3],Does.Contain("Directory"));Assert.That(fixture.Card.position,Is.EqualTo(before));
        }

        [TestCase(0,RoomIds.MeetingRoom)]
        [TestCase(1,RoomIds.OpenOffice)]
        [TestCase(5,RoomIds.ServerRoom)]
        [TestCase(9,RoomIds.Reception)]
        public void AllMemoLocationsHaveDeterministicAssignments(int seed,string room)
        {
            var c=RunConfigurationGenerator.Generate(seed,TestData.CrossReferenceCatalogue());
            Assert.That(c.Placements.Single(p=>p.ItemId==ItemIds.InspectionClue).RoomId,Is.EqualTo(room));
            Assert.That(RunConfigurationValidator.Validate(c,TestData.CrossReferenceCatalogue()).IsValid,Is.True);
            var old=RunConfigurationGenerator.Generate(seed,TestData.PuzzleCatalogue());
            foreach(var p in old.Placements)Assert.That(c.Placements.Single(x=>x.ItemId==p.ItemId).SpawnPointId,Is.EqualTo(p.SpawnPointId));
        }

        [Test]
        public void SavedDirectoryIsBlankAndRequiredBindingsAreCanonical()
        {
            var scene=UnityEditor.SceneManagement.EditorSceneManager.OpenPreviewScene("Assets/Scenes/OfficeScene.unity");
            try
            {
                var all=scene.GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<Transform>(true)).ToArray();
                var directory=all.Single(t=>t.name=="DepartmentDirectory");
                Assert.That(directory.position,Is.EqualTo(new Vector3(14.38f,1.9f,-2.8f)));
                Assert.That(directory.GetComponentsInChildren(Type.GetType("TMPro.TMP_Text, Unity.TextMeshPro",true),true).Length,Is.Zero);
                var session=all.Select(t=>t.GetComponent(StartupFixture.GameplayType("EscapeTheOffice.Randomization.Unity.GameSessionManager"))).Single(x=>x!=null);
                Assert.That(new SerializedObject(session).FindProperty("departmentDirectory").objectReferenceValue,Is.SameAs(directory.GetComponent(StartupFixture.GameplayType("DepartmentDirectoryPresenter"))));
                var memo=all.Single(t=>t.name=="SecurityMemoObject");
                var pickup=memo.GetComponent(StartupFixture.GameplayType("ItemPickup"));
                Assert.That(new SerializedObject(pickup).FindProperty("itemData").objectReferenceValue,Is.SameAs(InspectionFixture.Asset("SecurityMemo")));
                Assert.That(memo.GetComponentsInChildren(Type.GetType("TMPro.TMP_Text, Unity.TextMeshPro",true),true).Length,Is.Zero);
            }
            finally { UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(scene); }
        }
    }
}
