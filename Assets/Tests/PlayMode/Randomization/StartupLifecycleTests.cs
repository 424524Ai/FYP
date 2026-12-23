// Runs only in Play Mode: actual hierarchy activation drives Awake/OnEnable, never reflection-invoked callbacks.
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class StartupLifecycleTests
    {
        private StartupFixture fixture;
        private bool beforeSeen, afterSeen, beforePointsNotEnabled, afterPointsNotEnabled, afterReady;
        private readonly List<bool> readyAtPointEnable = new List<bool>();

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (fixture == null) yield break;
            var cleanup = fixture.Cleanup();
            fixture = null;
            if (cleanup != null) yield return cleanup;
        }

        [TestCase(0, "access_card.meeting_room.table_south")]
        [TestCase(1, "access_card.server_room.maintenance_desk")]
        [TestCase(5, "access_card.open_office.desk_04_south")]
        public void EarlyAwakePlacesOriginalCardBeforeDefaultOrderEnable(int seed, string expectedId)
        {
            CreateFixture(seed);
            var original = fixture.Card;
            Vector3 scale = original.localScale;
            Quaternion rotation = original.rotation;
            var expectedPoint = fixture.Points.Single(p => StartupFixture.Get<string>(p, "SpawnPointId") == expectedId);
            fixture.Root.SetActive(true);

            AssertEarlyLifecycleWasObserved();
            Assert.That(afterReady, Is.True, fixture.Error);
            Assert.That(fixture.Ready, Is.True, fixture.Error);
            Assert.That(readyAtPointEnable.Count, Is.EqualTo(3));
            Assert.That(readyAtPointEnable.All(value => value), Is.True);
            var configuration = StartupFixture.Get<RunConfiguration>(fixture.Session, "CurrentConfiguration");
            Assert.That(configuration.Seed, Is.EqualTo(seed));
            Assert.That(configuration.Placements[0].SpawnPointId, Is.EqualTo(expectedId));
            var pickups = fixture.Root.GetComponentsInChildren(StartupFixture.GameplayType("ItemPickup"), true);
            Assert.That(pickups.Length, Is.EqualTo(1));
            Assert.That(pickups[0].transform, Is.SameAs(original));
            Assert.That(original.position, Is.EqualTo(expectedPoint.transform.position));
            Assert.That(original.rotation, Is.EqualTo(rotation));
            Assert.That(original.localScale, Is.EqualTo(scale));
            Assert.That(fixture.Input.All(input => input.enabled), Is.True);
            Assert.That(fixture.HotbarInput, Is.True);
        }

        [TestCase("disabled")]
        [TestCase("inactive")]
        [TestCase("mismatched ItemData")]
        public void InvalidStartupLeavesCardUnmovedAndInputBlocked(string defect)
        {
            CreateFixture(0);
            if (defect == "disabled") fixture.Points[1].enabled = false;
            else if (defect == "inactive") fixture.Points[1].gameObject.SetActive(false);
            else fixture.MismatchCardPoint();
            Vector3 original = fixture.Card.position;
            ExpectRejection();
            fixture.Root.SetActive(true);
            AssertEarlyLifecycleWasObserved();
            AssertRejectedAndBlocked(original);
        }

        [Test]
        public void LaterInvalidBindingCannotPartiallyApplyEarlierCardPlacement()
        {
            CreateFixture(0);
            var key = fixture.AddLateInvalidKey();
            Vector3 originalKey = key.position;
            Vector3 originalCard = fixture.Card.position;
            var config = fixture.Generate(0);
            Assert.That(config.Placements[0].ItemId, Is.EqualTo(ItemIds.AccessCard));
            Assert.That(config.Placements[1].ItemId, Is.EqualTo(ItemIds.DrawerKey));
            ExpectRejection();
            fixture.Root.SetActive(true);
            AssertEarlyLifecycleWasObserved();
            AssertRejectedAndBlocked(originalCard);
            Assert.That(key.position, Is.EqualTo(originalKey));
        }

        private void CreateFixture(int seed)
        {
            Assert.That(Application.isPlaying, Is.True, "This integration suite requires approved Play Mode execution.");
            fixture = new StartupFixture(seed);
            beforeSeen = afterSeen = beforePointsNotEnabled = afterPointsNotEnabled = afterReady = false;
            readyAtPointEnable.Clear();
            fixture.Session.gameObject.AddComponent<BeforeSessionProbe>().Capture = () =>
            {
                beforeSeen = true;
                beforePointsNotEnabled = fixture.Points.All(p => !p.isActiveAndEnabled);
            };
            fixture.Session.gameObject.AddComponent<AfterSessionProbe>().Capture = () =>
            {
                afterSeen = true;
                afterPointsNotEnabled = fixture.Points.All(p => !p.isActiveAndEnabled);
                afterReady = fixture.Ready;
            };
            foreach (var point in fixture.Points)
                point.gameObject.AddComponent<SpawnEnableProbe>().Capture = () => readyAtPointEnable.Add(fixture.Ready);
        }

        private void AssertEarlyLifecycleWasObserved()
        {
            Assert.That(beforeSeen && afterSeen, Is.True, "Native Awake probes must run.");
            Assert.That(beforePointsNotEnabled, Is.True, "Fixture must begin before native point enable state.");
            Assert.That(afterPointsNotEnabled, Is.True, "Session must complete before native point enable state.");
        }

        private static void ExpectRejection() => LogAssert.Expect(LogType.Error,
            "Randomization startup rejected: Spawn Point binding or pose is invalid.");

        private void AssertRejectedAndBlocked(Vector3 originalCard)
        {
            Assert.That(afterReady, Is.False);
            Assert.That(fixture.Ready, Is.False);
            Assert.That(fixture.Error, Is.EqualTo("Spawn Point binding or pose is invalid."));
            Assert.That(StartupFixture.Get<RunConfiguration>(fixture.Session, "CurrentConfiguration"), Is.Null);
            Assert.That(fixture.Card.position, Is.EqualTo(originalCard));
            Assert.That(fixture.Input.All(input => !input.enabled), Is.True);
            Assert.That(fixture.HotbarInput, Is.False);
        }
    }
}
