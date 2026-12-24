// Exercises instance text, validation, cleanup and old inspection paths in preview scenes, not runtime input.
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class InspectionClueTests
    {
        private InspectionFixture fixture;
        private CursorLockMode priorLock;
        private bool priorVisible;

        [SetUp]
        public void SetUp()
        {
            priorLock = Cursor.lockState; priorVisible = Cursor.visible;
            fixture = new InspectionFixture();
        }

        [TearDown]
        public void TearDown()
        {
            fixture?.Cleanup();
            Cursor.lockState = priorLock; Cursor.visible = priorVisible;
        }

        [TestCase("1200", "00")]
        [TestCase("1205", "05")]
        public void DynamicTextUsesFragmentAndDoesNotMutateAsset(string manager, string fragment)
        {
            var note = InspectionFixture.Asset("DrawerNote");
            string before = UnityEditor.EditorJsonUtility.ToJson(note);
            var config = TestData.Copy(fixture.Startup.Generate(0), manager: manager, container: "9999", first: "12", last: fragment);
            fixture.Configure(config); fixture.Select(note, true);
            Assert.That(fixture.Inspect(), Is.True);
            var text = Texts().Single();
            Assert.That(StartupFixture.Get<string>(text, "text"), Is.EqualTo("Manager's Office\nDoor access code\nLast two digits: " + fragment));
            Assert.That(text.transform.IsChildOf(fixture.Pivot), Is.True);
            Assert.That(text.gameObject.layer, Is.EqualTo(8));
            Assert.That(fixture.Pivot.GetComponentsInChildren<Collider>().Length, Is.Zero);
            Assert.That(UnityEditor.EditorJsonUtility.ToJson(note), Is.EqualTo(before));
        }

        [Test]
        public void RepeatedInspectionRecreatesSameTextAndCleansUp()
        {
            fixture.Select(InspectionFixture.Asset("DrawerNote"), true);
            Assert.That(fixture.Inspect(), Is.True);
            var old = Texts().Single(); string content = StartupFixture.Get<string>(old, "text");
            fixture.CloseAndRestore();
            Assert.That(fixture.Pivot.childCount, Is.Zero);
            Assert.That(fixture.Inspect(), Is.True);
            Assert.That(StartupFixture.Get<string>(Texts().Single(), "text"), Is.EqualTo(content));
            fixture.CloseAndRestore();
            Assert.That(fixture.Pivot.childCount, Is.Zero);
            Assert.That(fixture.Startup.Input.Take(3).All(c => c.enabled), Is.True);
            Assert.That(fixture.Startup.HotbarInput, Is.True);
        }

        [TestCase("AccessCard")]
        [TestCase("DrawerKey")]
        public void UnboundItemsKeepVisualOnlyInspection(string name)
        {
            fixture.Select(InspectionFixture.Asset(name), false);
            fixture.Configure(null, false);
            Assert.That(fixture.Inspect(), Is.True);
            Assert.That(Texts().Length, Is.Zero);
        }

        [Test]
        public void InvalidConfigurationDoesNotAcquireInputOrCreatePreview()
        {
            fixture.Select(InspectionFixture.Asset("DrawerNote"), true);
            fixture.Configure(TestData.Copy(fixture.Startup.Generate(0), last: "bad"));
            LogAssert.Expect(LogType.Warning, "Inspection clue configuration is unavailable or invalid.");
            Assert.That(fixture.Inspect(), Is.False);
            AssertNoPreviewOrInputChange();
        }

        [Test]
        public void MissingAnchorDestroysIncompletePreview()
        {
            var note = fixture.ModifiedNote(model => UnityEngine.Object.DestroyImmediate(model.transform.Find("InspectionTextAnchor").gameObject));
            fixture.Select(note, true);
            LogAssert.Expect(LogType.Warning, "Inspection model initialization failed.");
            Assert.That(fixture.Inspect(), Is.False);
            AssertNoPreviewOrInputChange();
        }

        [TestCase("collider")]
        [TestCase("gameplay")]
        public void StrictPrefabValidationRejectsForbiddenComponents(string kind)
        {
            var note = fixture.ModifiedNote(model =>
            {
                if (kind == "collider") model.AddComponent<BoxCollider>();
                else model.AddComponent(StartupFixture.GameplayType("ItemPickup"));
            });
            fixture.Select(note, true);
            LogAssert.Expect(LogType.Warning, "Inspection needs valid scene references and a visual-only mesh prefab.");
            Assert.That(fixture.Inspect(), Is.False);
            AssertNoPreviewOrInputChange();
        }

        [Test]
        public void FirstFragmentSourceReusesFormatterWithoutAnotherPuzzle()
        {
            string text;
            Assert.That(InspectionClueText.TryFormat(TestData.Copy(fixture.Startup.Generate(0),
                manager: "0512", container: "9999", first: "05", last: "12"), InspectionClueSource.FirstTwoDigits, out text), Is.True);
            Assert.That(text, Does.EndWith("First two digits: 05"));
        }

        private Component[] Texts() => fixture.Pivot.GetComponentsInChildren(
            System.Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro", true), true);

        private void AssertNoPreviewOrInputChange()
        {
            Assert.That(fixture.Pivot.childCount, Is.Zero);
            Assert.That(fixture.Panel.activeSelf, Is.False);
            Assert.That(fixture.Camera.enabled, Is.False);
            Assert.That(fixture.InteractionCanvas.activeSelf, Is.True);
            Assert.That(fixture.Startup.Input.All(c => c.enabled), Is.True);
            Assert.That(fixture.Startup.HotbarInput, Is.True);
            Assert.That(Cursor.lockState, Is.EqualTo(priorLock));
            Assert.That(Cursor.visible, Is.EqualTo(priorVisible));
        }
    }
}
