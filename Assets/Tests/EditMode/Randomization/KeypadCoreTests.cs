// Verifies integer-only buffering and the unchanged Access Card authentication through the shared door base.
using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEditor;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class KeypadCoreTests
    {
        private DoorFixture fixture;
        [TearDown] public void Cleanup(){fixture?.Cleanup();fixture=null;}
        [TestCase(-1)] [TestCase(10)] [TestCase(int.MinValue)] [TestCase(int.MaxValue)]
        public void IntegerBufferRejectsOutOfRangeValues(int digit)
        {
            var type=StartupFixture.GameplayType("KeypadInputBuffer");var buffer=Activator.CreateInstance(type);
            Assert.That((bool)type.GetMethod("TryAppendDigit").Invoke(buffer,new object[]{digit}),Is.False);
            Assert.That(StartupFixture.Get<string>(buffer,"Input"),Is.Empty);
        }
        [Test]
        public void BufferPreservesLeadingZeroAndFourDigitLimitAndClear()
        {
            var type=StartupFixture.GameplayType("KeypadInputBuffer");var b=Activator.CreateInstance(type);
            foreach(int d in new[]{0,5,7,8})Assert.That((bool)type.GetMethod("TryAppendDigit").Invoke(b,new object[]{d}),Is.True);
            Assert.That(StartupFixture.Get<string>(b,"Input"),Is.EqualTo("0578"));Assert.That(StartupFixture.Get<bool>(b,"IsComplete"),Is.True);
            Assert.That((bool)type.GetMethod("TryAppendDigit").Invoke(b,new object[]{9}),Is.False);
            type.GetMethod("Clear").Invoke(b,null);Assert.That(StartupFixture.Get<string>(b,"Input"),Is.Empty);
            Assert.That(StartupFixture.Get<bool>(b,"IsComplete"),Is.False);
        }
        [TestCase("empty")] [TestCase("wrong")] [TestCase("unselected")] [TestCase("same-id-other-asset")]
        public void CardAuthenticationStillRejectsInvalidSelection(string mode)
        {
            fixture=new DoorFixture();ScriptableObject other=null;
            try
            {
                if(mode=="wrong")fixture.Add(InspectionFixture.Asset("DrawerKey"));
                if(mode=="unselected") {fixture.Add(InspectionFixture.Asset("DrawerKey"));fixture.Add(fixture.Startup.Canonical);}
                if(mode=="same-id-other-asset") {other=UnityEngine.Object.Instantiate(fixture.Startup.Canonical);fixture.Add(other);}
                fixture.Interact();Assert.That(fixture.Unlocked,Is.False);Assert.That(fixture.Collider.enabled,Is.True);
                Assert.That(fixture.Renderer.enabled,Is.True);Assert.That(fixture.Message,Is.EqualTo("Requires an access card"));
            }
            finally {if(other!=null)UnityEngine.Object.DestroyImmediate(other);}
        }
        [Test]
        public void CardUnlockRetainsInventoryAndRepeatedInteractionIsSilent()
        {
            fixture=new DoorFixture();fixture.Add(fixture.Startup.Canonical);
            int before=StartupFixture.Get<int>(fixture.Inventory,"SelectedIndex");
            fixture.Interact();Assert.That(fixture.Unlocked,Is.True);Assert.That(fixture.Collider.enabled,Is.False);Assert.That(fixture.Renderer.enabled,Is.False);
            Assert.That(fixture.Message,Is.EqualTo("Door unlocked"));
            StartupFixture.Set(fixture.Label,"m_text","sentinel");fixture.Interact();Assert.That(fixture.Message,Is.EqualTo("sentinel"));
            Assert.That(StartupFixture.Get<int>(fixture.Inventory,"SelectedIndex"),Is.EqualTo(before));
            var items=(IList)fixture.Inventory.GetType().GetField("items",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(fixture.Inventory);
            Assert.That(items.Count,Is.EqualTo(1));Assert.That(items[0],Is.SameAs(fixture.Startup.Canonical));
        }
        [TestCase("renderer")] [TestCase("collider")] [TestCase("trigger")] [TestCase("foreign")]
        public void InvalidDoorBindingsRejectUnlockAndUnsuccessfulReset(string defect)
        {
            fixture=new DoorFixture();fixture.Add(fixture.Startup.Canonical);
            if(defect=="renderer")StartupFixture.Set(fixture.Door,"doorRenderer",null);
            if(defect=="collider")StartupFixture.Set(fixture.Door,"blockingCollider",null);
            if(defect=="trigger")fixture.Collider.isTrigger=true;
            if(defect=="foreign")StartupFixture.Set(fixture.Door,"blockingCollider",fixture.Child("Foreign collider").AddComponent<BoxCollider>());
            LogAssert.Expect(LogType.Warning,"Locked door references are missing.");fixture.Interact();
            Assert.That(fixture.Unlocked,Is.False);Assert.That(fixture.Collider.enabled,Is.True);Assert.That(fixture.Reset(),Is.False);
        }
        [Test]
        public void ResetRelocksButReenableDoesNot()
        {
            fixture=new DoorFixture();fixture.Add(fixture.Startup.Canonical);fixture.Interact();
            fixture.DoorObject.SetActive(false);fixture.DoorObject.SetActive(true);Assert.That(fixture.Unlocked,Is.True);
            Assert.That(fixture.Reset(),Is.True);Assert.That(fixture.Unlocked,Is.False);
            Assert.That(fixture.Renderer.enabled&&fixture.Collider.enabled,Is.True);
        }
        [Test]
        public void BaseHasNoPublicUnauthenticatedUnlockAndReflectionFindsInheritedFields()
        {
            var type=StartupFixture.GameplayType("LockableDoor");Assert.That(type.IsAbstract,Is.True);
            Assert.That(type.GetMethod("TryUnlockDoor",BindingFlags.Public|BindingFlags.Instance),Is.Null);
            Assert.That(type.GetProperty("IsUnlocked").GetSetMethod(),Is.Null);
            fixture=new DoorFixture();var so=new SerializedObject(fixture.Door);
            Assert.That(so.FindProperty("doorRenderer").objectReferenceValue,Is.SameAs(fixture.Renderer));
            Assert.Throws<MissingFieldException>(()=>StartupFixture.Set(fixture.Door,"missingField",null));
        }
    }
}
