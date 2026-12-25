// Covers password authentication and modal method behavior; physical E/F/mouse input remains runtime/manual QA.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class KeypadInteractionTests
    {
        private KeypadFixture fixture;
        [TearDown] public void Cleanup(){fixture?.Cleanup();fixture=null;}
        private bool SubmitDoor(string value)=>(bool)fixture.Door.GetType().GetMethod("TrySubmitPassword").Invoke(fixture.Door,new object[]{value});

        [TestCase(0,"2051")] [TestCase(1,"7577")] [TestCase(5,"8073")] [TestCase(9,"4915")] [TestCase(64,"0578")]
        public void CorrectSessionPasswordUnlocksExactlyOnce(int seed,string password)
        {
            fixture=new KeypadFixture(seed);Assert.That(SubmitDoor(password),Is.True);
            Assert.That(StartupFixture.Get<bool>(fixture.Door,"IsUnlocked"),Is.True);
            Assert.That(fixture.DoorRenderer.enabled||fixture.DoorCollider.enabled,Is.False);
            Assert.That(SubmitDoor(password),Is.False);
            Assert.That((bool)fixture.Door.GetType().GetMethod("ResetForRun").Invoke(fixture.Door,null),Is.True);
            Assert.That(fixture.DoorCollider.enabled&&fixture.DoorRenderer.enabled,Is.True);
        }
        [TestCase(null)] [TestCase("")] [TestCase("205")] [TestCase("20511")] [TestCase("２０５１")] [TestCase("20a1")] [TestCase(" 2051")] [TestCase("0000")]
        public void MalformedIncompleteOrWrongDirectSubmissionsRemainLocked(string input)
        {
            fixture=new KeypadFixture();Assert.That(SubmitDoor(input),Is.False);
            Assert.That(fixture.DoorCollider.enabled&&fixture.DoorRenderer.enabled,Is.True);
        }
        [TestCase("missing session")] [TestCase("not ready")] [TestCase("invalid validation")] [TestCase("missing configuration")] [TestCase("bad password")] [TestCase("unsupported version")]
        public void InvalidSessionCannotOpenOrUnlock(string defect)
        {
            fixture=new KeypadFixture();var session=fixture.Inspection.Startup.Session;var c=fixture.Inspection.Startup.Generate(0);
            if(defect=="missing session")StartupFixture.Set(fixture.Door,"gameSession",null);
            if(defect=="not ready")StartupFixture.Set(session,"<IsReady>k__BackingField",false);
            if(defect=="invalid validation")StartupFixture.Set(session,"<CurrentValidation>k__BackingField",new ConfigurationValidationResult(new[]{"invalid"}));
            if(defect=="missing configuration")StartupFixture.Set(session,"<CurrentConfiguration>k__BackingField",null);
            if(defect=="bad password")StartupFixture.Set(session,"<CurrentConfiguration>k__BackingField",TestData.Copy(c,manager:"bad"));
            if(defect=="unsupported version")StartupFixture.Set(session,"<CurrentConfiguration>k__BackingField",TestData.Copy(c,generator:1));
            var states=fixture.Inspection.Startup.Input.Select(x=>x.enabled).ToArray();
            Assert.That(fixture.Open(),Is.False);Assert.That(SubmitDoor("2051"),Is.False);
            CollectionAssert.AreEqual(states,fixture.Inspection.Startup.Input.Select(x=>x.enabled));
            Assert.That(fixture.Panel.activeSelf,Is.False);Assert.That(fixture.DoorCollider.enabled,Is.True);
        }
        [Test]
        public void ModalCapturesAndRestoresPriorStatesAfterLateUpdate()
        {
            fixture=new KeypadFixture();fixture.Inspection.Startup.Input[0].enabled=false;
            fixture.Inspection.Startup.Hotbar.GetType().GetProperty("SelectionInputEnabled").SetValue(fixture.Inspection.Startup.Hotbar,false);
            Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
            var states=fixture.Inspection.Startup.Input.Select(x=>x.enabled).ToArray();Assert.That(fixture.Open(),Is.True);
            Assert.That(fixture.Inspection.Startup.Input.All(x=>!x.enabled),Is.True);Assert.That(fixture.Inspection.InteractionCanvas.activeSelf,Is.False);
            Assert.That(fixture.Inspection.Inspect(),Is.False);
            fixture.Digit(1);Assert.That(fixture.Input,Is.Empty);fixture.AdvanceGuard();fixture.Digit(0);
            Assert.That(fixture.Input,Is.EqualTo("0"));fixture.Close();Assert.That(fixture.Inspection.Startup.Input.All(x=>!x.enabled),Is.True);
            fixture.Late();CollectionAssert.AreEqual(states,fixture.Inspection.Startup.Input.Select(x=>x.enabled));
            Assert.That(fixture.Inspection.Startup.HotbarInput,Is.False);Assert.That(Cursor.lockState,Is.EqualTo(CursorLockMode.None));Assert.That(Cursor.visible,Is.True);
            Assert.That(fixture.Input,Is.Empty);
        }
        [Test]
        public void ClearIncompleteRetryAndSuccessfulFeedbackFollowApprovedFlow()
        {
            fixture=new KeypadFixture();Assert.That(fixture.Open(),Is.True);fixture.AdvanceGuard();fixture.Enter("20");fixture.Submit();
            Assert.That(fixture.Message,Is.EqualTo("Enter 4 digits"));Assert.That(fixture.Input,Is.EqualTo("20"));
            fixture.Enter("00");fixture.Submit();Assert.That(fixture.Message,Is.EqualTo("Access Denied"));Assert.That(fixture.Input,Is.Empty);
            fixture.Enter("123");fixture.UI.GetType().GetMethod("ClearInput").Invoke(fixture.UI,null);Assert.That(fixture.Input,Is.Empty);
            fixture.Enter("2051");fixture.Submit();Assert.That(fixture.Message,Is.EqualTo("Access Granted"));
            Assert.That(fixture.Digits.All(x=>!StartupFixture.Get<bool>(x,"interactable")),Is.True);
            fixture.Digit(0);Assert.That(fixture.Input,Is.EqualTo("2051"));
            StartupFixture.Set(fixture.UI,"successDeadline",Time.unscaledTime-1);fixture.Tick();Assert.That(fixture.IsOpen,Is.False);fixture.Late();
            Assert.That(StartupFixture.Get<bool>(fixture.Door,"IsUnlocked"),Is.True);Assert.That(fixture.Open(),Is.False);
        }
        [Test]
        public void ClosingAndDisableCleanupNeverUnlockOrDuplicateListeners()
        {
            fixture=new KeypadFixture();Assert.That(fixture.Open(),Is.True);fixture.AdvanceGuard();fixture.Digit(1);fixture.Close();fixture.Late();
            Assert.That(fixture.DoorCollider.enabled,Is.True);Assert.That(fixture.Open(),Is.True);fixture.AdvanceGuard();
            var click=fixture.Digits[2].GetType().GetProperty("onClick").GetValue(fixture.Digits[2]);click.GetType().GetMethod("Invoke").Invoke(click,null);
            Assert.That(fixture.Input,Is.EqualTo("2"));
            ((Behaviour)fixture.UI).enabled=false;
            // Editor method tests invoke lifecycle cleanup explicitly; native callbacks are covered separately.
            fixture.UI.GetType().GetMethod("OnDisable",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(fixture.UI,null);
            Assert.That(fixture.Inspection.Startup.Input.All(x=>x.enabled),Is.True);Assert.That(fixture.Input,Is.Empty);
        }
        [Test]
        public void InspectionOwnershipAndStartupInputGatePreventKeypadOpening()
        {
            fixture=new KeypadFixture();fixture.Inspection.Select(InspectionFixture.Asset("AccessCard"),false);Assert.That(fixture.Inspection.Inspect(),Is.True);
            Assert.That(fixture.Open(),Is.False);fixture.Inspection.CloseAndRestore();
            fixture.Inspection.Startup.Input[2].enabled=false;Assert.That(fixture.Open(),Is.False);
        }
        [Test]
        public void FollowingInspectionKeepsItsCursorOwnership()
        {
            fixture=new KeypadFixture();Assert.That(fixture.Open(),Is.True);fixture.Close();fixture.Late();
            fixture.Inspection.Select(InspectionFixture.Asset("AccessCard"),false);Assert.That(fixture.Inspection.Inspect(),Is.True);
            fixture.Late();Assert.That(Cursor.lockState,Is.EqualTo(CursorLockMode.None));Assert.That(Cursor.visible,Is.True);
        }
        [TestCase("display")] [TestCase("button")]
        public void LostUiDependencyDoesNotAcquireInput(string field)
        {
            fixture=new KeypadFixture();Assert.That(fixture.Open(),Is.True);fixture.Close();fixture.Late();
            if(field=="display")StartupFixture.Set(fixture.UI,"inputDisplay",null);
            else UnityEngine.Object.DestroyImmediate(fixture.Digits[0].gameObject);
            Assert.That(fixture.Open(),Is.False);Assert.That(fixture.Inspection.Startup.Input.All(x=>x.enabled),Is.True);
            Assert.That(fixture.Panel.activeSelf,Is.False);
        }
    }
}
