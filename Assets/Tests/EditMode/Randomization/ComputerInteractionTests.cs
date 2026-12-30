// Method-level computer verification; native input/lifecycle assertions remain separate prepared runtime tests.
using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class ComputerInteractionTests
    {
        private ComputerFixture f;
        [TearDown] public void Cleanup(){f?.Cleanup();f=null;}
        [Test] public void LockedOfficeAndUnreadySessionCannotOpenOrRevealReward()
        {
            f=new ComputerFixture();Assert.That(f.Open(),Is.False);Assert.That(f.Password(),Is.Null);
            f.UnlockDoor();StartupFixture.Set(f.Keypad.Inspection.Startup.Session,"<IsReady>k__BackingField",false);
            Assert.That(f.Open(),Is.False);Assert.That(ComputerFixture.Call(f.Controller,"TryMove",7),Is.False);
        }
        [Test] public void ProgressResetResumeAndCompletedInformationAreRunPersistent()
        {
            f=new ComputerFixture();var exitRect=(RectTransform)f.ExitButton.transform;exitRect.anchoredPosition=new Vector2(150,-315);
            var exitSize=exitRect.sizeDelta;
            f.UnlockDoor();Assert.That(f.Open(),Is.True);Assert.That(exitRect.anchoredPosition,Is.EqualTo(new Vector2(230,-315)));
            Assert.That(((RectTransform)f.ResetButton.transform).anchoredPosition.x,Is.EqualTo(-230));
            Assert.That(exitRect.sizeDelta,Is.EqualTo(exitSize));f.AdvanceGuard();Assert.That(f.Password(),Is.Null);
            int empty=f.State.EmptyIndex;int next=Enumerable.Range(0,9).First(i=>Math.Abs(i/3-empty/3)+Math.Abs(i%3-empty%3)==1);
            ComputerFixture.Call(f.UI,"MoveTile",next);var progress=f.State.Cells.ToArray();f.Close();Assert.That(f.Open(),Is.True);
            CollectionAssert.AreEqual(progress,f.State.Cells);f.AdvanceGuard();ComputerFixture.Call(f.UI,"ResetPuzzle");
            CollectionAssert.AreEqual(f.Configuration.LogoPuzzle.InitialCells,f.State.Cells);
            f.Solve();ComputerFixture.Call(f.UI,"MoveTile",0);Assert.That(f.State.IsCompleted,Is.True);
            f.Close();Assert.That(f.Open(),Is.True);Assert.That(f.RewardPanel.activeSelf,Is.True);Assert.That(f.Board.activeSelf,Is.False);
            Assert.That(exitRect.anchoredPosition,Is.EqualTo(new Vector2(230,-315)));Assert.That(exitRect.sizeDelta,Is.EqualTo(exitSize));
            Assert.That(f.Password(),Is.EqualTo(f.Configuration.AccessCardContainerPassword));
            string text=StartupFixture.Get<string>(f.Reward,"text");Assert.That(text,Does.Contain("5133"));
            foreach(var forbidden in new[]{"meeting_room","Meeting Room","spawn","Seed","table_south","DepartmentCrossReferenceDemo"})Assert.That(text,Does.Not.Contain(forbidden));
            f.Close();Assert.That(StartupFixture.Get<string>(f.Reward,"text"),Is.Empty);
        }
        [Test] public void LeadingZeroRewardUsesTheValidatedConfiguration()
        {
            f=new ComputerFixture();var c=RunConfigurationExport.Create(f.Configuration,new ConfigurationValidationResult(new string[0]),"DevelopmentCandidate").configuration;
            c.accessCardContainerPassword="0005";var copy=RunConfigurationExport.FromDto(c);
            StartupFixture.Set(f.Keypad.Inspection.Startup.Session,"<CurrentConfiguration>k__BackingField",copy);
            string error;Assert.That(f.Prepare(copy,out error),Is.True,error);f.UnlockDoor();Assert.That(f.Password(),Is.Null);f.Solve();
            Assert.That(f.Password(),Is.EqualTo("0005"));Assert.That(f.Open(),Is.True);Assert.That(StartupFixture.Get<string>(f.Reward,"text"),Does.EndWith("0005"));
        }
        [Test] public void ModalRestoresCapturedStatesAndBlocksOtherOwners()
        {
            f=new ComputerFixture();f.UnlockDoor();var input=f.Keypad.Inspection.Startup.Input;input[0].enabled=false;
            Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
            Assert.That(f.Open(),Is.True);Assert.That(input.All(x=>!x.enabled),Is.True);Assert.That(f.Keypad.Inspection.Startup.HotbarInput,Is.False);
            Assert.That(f.Keypad.Inspection.Inspect(),Is.False);Assert.That(f.Keypad.Open(),Is.False);f.Close();
            Assert.That(input[0].enabled,Is.False);Assert.That(input.Skip(1).All(x=>x.enabled),Is.True);Assert.That(f.Keypad.Inspection.Startup.HotbarInput,Is.True);
            Assert.That(Cursor.lockState,Is.EqualTo(CursorLockMode.None));Assert.That(Cursor.visible,Is.True);
        }
        [Test] public void OpeningFrameAndRepeatedListenerRegistrationCannotMoveTwice()
        {
            f=new ComputerFixture();f.UnlockDoor();f.Open();var initial=f.State.Cells.ToArray();ComputerFixture.Call(f.UI,"MoveTile",0);CollectionAssert.AreEqual(initial,f.State.Cells);
            f.Close();f.Open();f.AdvanceGuard();int empty=f.State.EmptyIndex;int next=Enumerable.Range(0,9).First(i=>Math.Abs(i/3-empty/3)+Math.Abs(i%3-empty%3)==1);
            var click=f.Buttons[next].GetType().GetProperty("onClick").GetValue(f.Buttons[next]);click.GetType().GetMethod("Invoke").Invoke(click,null);
            Assert.That(f.State.EmptyIndex,Is.EqualTo(next));
        }
        [TestCase("logo")] [TestCase("reference")] [TestCase("target")] [TestCase("panel")] [TestCase("button")]
        public void MissingBindingsRejectBeforeOwningInput(string defect)
        {
            f=new ComputerFixture();f.UnlockDoor();
            if(defect=="logo")StartupFixture.Set(f.Controller,"logo",null);
            if(defect=="reference")StartupFixture.Set(f.Controller,"receptionReference",null);
            if(defect=="target")StartupFixture.Set(f.Controller,"interactionTarget",null);
            if(defect=="panel")StartupFixture.Set(f.UI,"panel",null);
            if(defect=="button")UnityEngine.Object.DestroyImmediate(f.Buttons[0].gameObject);
            string error;Assert.That(f.Prepare(f.Configuration,out error),Is.False);
            // Startup preflight rejects damaged bindings; explicit UI validation rejects damaged UI too.
            if(defect=="panel"||defect=="button")Assert.That(f.Open(),Is.False);
            Assert.That(f.Keypad.Inspection.Startup.Input.All(x=>x.enabled),Is.True);
        }
        [TestCase(1,0f,2f/3f)] [TestCase(3,2f/3f,2f/3f)] [TestCase(4,0f,1f/3f)] [TestCase(8,1f/3f,0f)]
        public void TileIdentityMapsTopToBottomWithoutRotation(int tile,float x,float y)
        {
            var method=StartupFixture.GameplayType("ComputerPuzzleUIController").GetMethod("RegionForTile");var rect=(Rect)method.Invoke(null,new object[]{tile});
            Assert.That(rect.x,Is.EqualTo(x));Assert.That(rect.y,Is.EqualTo(y));Assert.That(rect.width,Is.EqualTo(1f/3f));Assert.That(rect.height,Is.EqualTo(1f/3f));
        }
        [Test] public void DisableAndDestroyCleanupAreIdempotentInEditorFixture()
        {
            f=new ComputerFixture();f.UnlockDoor();f.Open();
            f.UI.GetType().GetMethod("OnDisable",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(f.UI,null);
            Assert.That(f.Panel.activeSelf,Is.False);Assert.That(f.Keypad.Inspection.Startup.Input.All(x=>x.enabled),Is.True);
            UnityEngine.Object.DestroyImmediate(f.UI);Assert.That(f.Keypad.Inspection.Startup.Input.All(x=>x.enabled),Is.True);
        }
    }
}
