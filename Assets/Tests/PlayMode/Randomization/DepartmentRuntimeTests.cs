// Prepared native startup and method-level runtime integration; requires separate Play Mode authorization.
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class DepartmentRuntimeTests
    {
        private StartupFixture startup;
        private InspectionFixture inspection;
        [UnityTearDown] public IEnumerator Cleanup()
        {
            if(inspection!=null){var op=inspection.Cleanup();inspection=null;if(op!=null)yield return op;}
            if(startup!=null){var op=startup.Cleanup();startup=null;if(op!=null)yield return op;}
        }

        [TestCase(0,RoomIds.MeetingRoom)]
        [TestCase(1,RoomIds.OpenOffice)]
        [TestCase(5,RoomIds.ServerRoom)]
        [TestCase(9,RoomIds.Reception)]
        public void NativeStartupPlacesThreeItemsAndBuildsMatchingDirectory(int seed,string memoRoom)
        {
            Assert.That(Application.isPlaying,Is.True);
            startup=new StartupFixture(seed);startup.AddDrawerKeyCandidates();var memo=startup.AddSecurityMemoCandidates();
            var before=startup.Generate(seed);startup.Root.SetActive(true);Assert.That(startup.Ready,Is.True,startup.Error);
            var c=StartupFixture.Get<RunConfiguration>(startup.Session,"CurrentConfiguration");
            var p=c.Placements.Single(x=>x.ItemId==ItemIds.InspectionClue);Assert.That(p.RoomId,Is.EqualTo(memoRoom));
            var point=startup.Root.GetComponentsInChildren(StartupFixture.GameplayType("EscapeTheOffice.Randomization.Unity.ItemSpawnPoint"))
                .Single(x=>StartupFixture.Get<string>(x,"SpawnPointId")==p.SpawnPointId);
            Assert.That(memo.position,Is.EqualTo(point.transform.position));
            CollectionAssert.AreEqual(before.Placements.Select(x=>x.SpawnPointId),c.Placements.Select(x=>x.SpawnPointId));
            var texts=startup.Directory.GetComponentsInChildren(Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro",true));
            Assert.That(texts.Length,Is.EqualTo(3));
            var codes=StartupFixture.Get<string>(texts.Single(x=>x.name=="Codes"),"text").Split('\n');
            CollectionAssert.AreEqual(codes,Departments.All.Select(d=>c.DepartmentClue.Assignments.Single(x=>x.DepartmentId==d.Id).Code));
            Assert.That(startup.Input.All(x=>x.enabled),Is.True);Assert.That(startup.HotbarInput,Is.True);
        }

        [TestCase("missing")]
        [TestCase("anchor")]
        [TestCase("disabled")]
        public void DirectoryFailureBlocksInputAndPreservesAllItemPoses(string defect)
        {
            startup=new StartupFixture(0);var key=startup.AddDrawerKeyCandidates();var memo=startup.AddSecurityMemoCandidates();
            var cardBefore=startup.Card.position;var keyBefore=key.position;var memoBefore=memo.position;
            if(defect=="missing")StartupFixture.Set(startup.Session,"departmentDirectory",null);
            if(defect=="anchor")StartupFixture.Set(startup.Directory,"textAnchor",null);
            if(defect=="disabled")((Behaviour)startup.Directory).enabled=false;
            LogAssert.Expect(LogType.Error,"Randomization startup rejected: "+(defect=="missing"?
                "Department Directory reference is missing.":"Department Directory binding or configuration is invalid."));
            startup.Root.SetActive(true);Assert.That(startup.Ready,Is.False);
            Assert.That(startup.Card.position,Is.EqualTo(cardBefore));Assert.That(key.position,Is.EqualTo(keyBefore));Assert.That(memo.position,Is.EqualTo(memoBefore));
            Assert.That(startup.Input.All(x=>!x.enabled),Is.True);Assert.That(startup.HotbarInput,Is.False);
            Assert.That(startup.Directory.GetComponentsInChildren(Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro",true)).Length,Is.Zero);
        }

        [Test]
        public void LeadingZeroDirectoryAndRepeatedMemoInspectionUseOneConfiguration()
        {
            inspection=new InspectionFixture(64);var c=StartupFixture.Get<RunConfiguration>(inspection.Startup.Session,"CurrentConfiguration");
            Assert.That(c.FirstTwoDigits,Is.EqualTo("05"));
            var memo=InspectionFixture.Asset("SecurityMemo");inspection.Select(memo,false);inspection.Bind(memo,true,InspectionClueSource.DepartmentHint);
            for(int i=0;i<2;i++)
            {
                Assert.That(inspection.Inspect(),Is.True);
                var text=inspection.Pivot.GetComponentsInChildren(Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro",true)).Single();
                string content=StartupFixture.Get<string>(text,"text");Assert.That(content,Does.Contain("Security"));Assert.That(content.Any(char.IsDigit),Is.False);
                inspection.CloseAndRestore();Assert.That(inspection.Pivot.GetComponentsInChildren(Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro",true)).Length,Is.Zero);
            }
            var codes=inspection.Startup.Directory.GetComponentsInChildren(Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro",true)).Single(x=>x.name=="Codes");
            Assert.That(StartupFixture.Get<string>(codes,"text").Split('\n')[4],Is.EqualTo("05"));
        }
    }
}
