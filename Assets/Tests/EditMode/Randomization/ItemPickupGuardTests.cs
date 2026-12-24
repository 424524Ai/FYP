// Verifies shared pickup once-only behaviour and full-inventory retries without touching authored scene objects.
using System;
using System.Collections;
using System.Reflection;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class ItemPickupGuardTests
    {
        private StartupFixture fixture;
        private Component inventory;

        [SetUp]
        public void SetUp()
        {
            fixture = new StartupFixture(0);
            inventory = fixture.Root.AddComponent(StartupFixture.GameplayType("Inventory"));
            fixture.Root.SetActive(true);
        }

        [TearDown]
        public void TearDown() => fixture?.Cleanup();

        [TestCase("AccessCard")]
        [TestCase("DrawerKey")]
        [TestCase("DrawerNote")]
        public void SameFrameRepeatedPickupAddsCanonicalItemOnce(string name)
        {
            var data = InspectionFixture.Asset(name);
            var pickup = Pickup(data);
            Interact(pickup); Interact(pickup);
            Assert.That(Items().Count, Is.EqualTo(1));
            Assert.That(Items()[0], Is.SameAs(data));
        }

        [Test]
        public void FullInventoryLeavesItemAvailableAndResetsGuard()
        {
            var data = InspectionFixture.Asset("DrawerNote");
            for (int i = 0; i < 6; i++) inventory.GetType().GetMethod("TryAddItem").Invoke(inventory, new object[] { data });
            var pickup = Pickup(data); var go = pickup.gameObject;
            Interact(pickup);
            Assert.That(go.activeInHierarchy, Is.True);
            Assert.That(Items().Count, Is.EqualTo(6));
            // Fixture-only capacity change; no new runtime discard/removal API is introduced.
            Items().RemoveAt(0);
            Interact(pickup);
            Assert.That(Items().Count, Is.EqualTo(6));
            Assert.That(go == null, Is.True);
        }

        [Test]
        public void InventoryChangedCallbackCannotReenterPickup()
        {
            var pickup = Pickup(InspectionFixture.Asset("DrawerNote"));
            Action callback = () => Interact(pickup);
            inventory.GetType().GetEvent("Changed").AddEventHandler(inventory, callback);
            try { Interact(pickup); }
            finally { inventory.GetType().GetEvent("Changed").RemoveEventHandler(inventory, callback); }
            Assert.That(Items().Count, Is.EqualTo(1));
        }

        private Component Pickup(ScriptableObject data)
        {
            var go = new GameObject("Test pickup"); go.transform.SetParent(fixture.Root.transform, false);
            go.AddComponent<BoxCollider>();
            var pickup = go.AddComponent(StartupFixture.GameplayType("ItemPickup"));
            StartupFixture.Set(pickup, "itemData", data);
            StartupFixture.Set(pickup, "playerInventory", inventory);
            return pickup;
        }

        private IList Items() => (IList)inventory.GetType().GetField("items", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(inventory);
        private static void Interact(Component pickup) => pickup.GetType().GetMethod("Interact").Invoke(pickup, null);
    }
}
