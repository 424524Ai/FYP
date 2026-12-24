// Checks the real authored drawer in an isolated preview scene; these are method/geometry tests, not runtime QA.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class DrawerInteractionTests
    {
        private DrawerFixture fixture;
        private CursorLockMode priorLock;
        private bool priorVisible;

        [SetUp]
        public void SetUp()
        {
            priorLock = Cursor.lockState; priorVisible = Cursor.visible;
            fixture = new DrawerFixture();
        }

        [TearDown]
        public void TearDown()
        {
            fixture?.Cleanup();
            Cursor.lockState = priorLock; Cursor.visible = priorVisible;
        }

        [Test]
        public void LockedInactiveNoteCannotBePickedUp()
        {
            fixture.CollectNote();
            Assert.That(fixture.Unlocked, Is.False);
            Assert.That(fixture.Note.activeInHierarchy, Is.False);
            Assert.That(fixture.Items.Count, Is.Zero);
        }

        [TestCase("empty")]
        [TestCase("wrong")]
        [TestCase("key not selected")]
        public void IncorrectSelectionLeavesDrawerLocked(string kind)
        {
            if (kind != "empty") fixture.Add(InspectionFixture.Asset("AccessCard"));
            if (kind == "key not selected") fixture.Add(fixture.Key);
            fixture.Interact();
            Assert.That(fixture.Unlocked, Is.False);
            Assert.That(fixture.Note.activeSelf, Is.False);
            Assert.That(fixture.Feedback, Is.EqualTo("Requires Drawer Key"));
        }

        [Test]
        public void SameIdDifferentKeyAssetCannotUnlock()
        {
            var other = UnityEngine.Object.Instantiate(fixture.Key);
            try
            {
                fixture.Add(other); fixture.Interact();
                Assert.That(fixture.Unlocked, Is.False);
            }
            finally { UnityEngine.Object.DestroyImmediate(other); }
        }

        [Test]
        public void CorrectSelectedKeyOpensOnceAndIsRetained()
        {
            Vector3 closed = fixture.Moving.localPosition;
            fixture.Add(fixture.Key); fixture.Interact();
            Assert.That(fixture.Unlocked, Is.True);
            Assert.That(fixture.Moving.localPosition, Is.EqualTo(closed + new Vector3(0, 0, -.22f)));
            Assert.That(fixture.Note.activeInHierarchy, Is.True);
            Assert.That(fixture.Items.Count, Is.EqualTo(1));
            Assert.That(fixture.Items[0], Is.SameAs(fixture.Key));
            Assert.That(fixture.Feedback, Is.EqualTo("Drawer unlocked"));
        }

        [Test]
        public void RepeatedInteractionAfterCollectionDoesNotRespawnOrMove()
        {
            fixture.Add(fixture.Key); fixture.Interact();
            Vector3 opened = fixture.Moving.localPosition;
            fixture.CollectNote(); fixture.Interact(); fixture.Interact();
            Assert.That(fixture.Note == null, Is.True);
            Assert.That(fixture.Items.Count, Is.EqualTo(2));
            Assert.That(fixture.Moving.localPosition, Is.EqualTo(opened));
            Assert.That(fixture.Feedback, Is.EqualTo("Drawer already open"));
        }

        [Test]
        public void FullInventoryLeavesNoteInsideOpenDrawer()
        {
            for (int i = 0; i < 6; i++) fixture.Add(fixture.Key);
            fixture.Interact(); fixture.CollectNote(); fixture.Interact();
            Assert.That(fixture.Unlocked, Is.True);
            Assert.That(fixture.Note.activeInHierarchy, Is.True);
            Assert.That(fixture.Items.Count, Is.EqualTo(6));
        }

        [Test]
        public void ActualOpenedNoteHasSupportAndUnobstructedPickupRay()
        {
            fixture.Add(fixture.Key); fixture.Interact(); Physics.SyncTransforms();
            var collider = fixture.Note.GetComponent<BoxCollider>();
            var floor = fixture.Moving.GetComponentsInChildren<BoxCollider>().Single(c => c.name == "TrayFloor");
            Assert.That(collider.bounds.min.y, Is.EqualTo(floor.bounds.max.y).Within(.0002f));
            var eye = new Vector3(-3.85f, 1.4f, -3.6f) + DrawerFixture.Offset;
            var direction = collider.bounds.center - eye;
            var ray = new Ray(eye, direction.normalized);
            var hits = fixture.Drawer.GetComponentsInChildren<Collider>().Select(c =>
            {
                RaycastHit hit;
                return new { collider = c, hit = c.Raycast(ray, out hit, direction.magnitude + .01f), distance = hit.distance };
            }).Where(x => x.hit).OrderBy(x => x.distance).ToArray();
            Assert.That(hits.Length, Is.GreaterThan(0));
            Assert.That(hits[0].collider, Is.SameAs(collider));
            Assert.That(direction.magnitude, Is.LessThan(3f));
        }

        [Test]
        public void CollectedNoteShowsDynamicClueOnlyOnInspectionInstance()
        {
            var noteData = InspectionFixture.Asset("DrawerNote");
            Assert.That(fixture.Note.GetComponentsInChildren(Type.GetType("TMPro.TMP_Text, Unity.TextMeshPro", true), true).Length, Is.Zero);
            fixture.Add(fixture.Key); fixture.Interact(); fixture.CollectNote();
            fixture.Inspection.Inventory.GetType().GetMethod("CycleSelection").Invoke(fixture.Inspection.Inventory, new object[] { 1 });
            fixture.Inspection.Bind(noteData, true);
            fixture.Inspection.Configure(TestData.Copy(fixture.Inspection.Startup.Generate(0), manager: "1205", container: "9999", first: "12", last: "05"));
            Assert.That(fixture.Inspection.Inspect(), Is.True);
            var text = fixture.Inspection.Pivot.GetComponentsInChildren(Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro", true)).Single();
            Assert.That(StartupFixture.Get<string>(text, "text"), Does.EndWith("Last two digits: 05"));
            Assert.That(fixture.Feedback, Does.Not.Contain("05"));
            Assert.That((string)noteData.GetType().GetField("description").GetValue(noteData), Does.Not.Contain("05"));
        }

        [Test]
        public void MissingDrawerBindingCannotOpenOrRevealNote()
        {
            StartupFixture.Set(fixture.Controller, "feedbackUI", null);
            fixture.Add(fixture.Key);
            LogAssert.Expect(LogType.Warning, "Locked drawer references are missing or invalid.");
            fixture.Interact();
            Assert.That(fixture.Unlocked, Is.False);
            Assert.That(fixture.Note.activeSelf, Is.False);
        }
    }
}
