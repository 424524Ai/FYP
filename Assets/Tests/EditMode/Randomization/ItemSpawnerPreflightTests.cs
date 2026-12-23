// Verifies adapter eligibility and atomic validation in isolated preview scenes; not a runtime lifecycle test.
using NUnit.Framework;
using UnityEngine;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class ItemSpawnerPreflightTests
    {
        private StartupFixture fixture;

        [SetUp]
        public void SetUp()
        {
            fixture = new StartupFixture(0);
            fixture.Root.SetActive(true);
        }

        [TearDown]
        public void TearDown() => fixture?.Cleanup();

        [TestCase(0, "access_card.meeting_room.table_south")]
        [TestCase(1, "access_card.server_room.maintenance_desk")]
        [TestCase(5, "access_card.open_office.desk_04_south")]
        public void ApprovedDemoBindingsPreflightWithoutMovingCard(int seed, string expected)
        {
            Vector3 original = fixture.Card.position;
            var config = fixture.Generate(seed);
            string error;
            Assert.That(config.Placements[0].SpawnPointId, Is.EqualTo(expected));
            Assert.That(fixture.Preflight(config, out error), Is.True, error);
            Assert.That(fixture.Card.position, Is.EqualTo(original));
        }

        [Test]
        public void DisabledSelectedPointIsRejected()
        {
            fixture.Points[1].enabled = false;
            AssertRejected();
        }

        [Test]
        public void InactiveSelectedPointIsRejected()
        {
            fixture.Points[1].gameObject.SetActive(false);
            AssertRejected();
        }

        [Test]
        public void SameItemIdWithDifferentItemDataIdentityIsRejected()
        {
            fixture.MismatchCardPoint();
            AssertRejected();
        }

        [Test]
        public void LaterInvalidBindingDoesNotMoveEarlierItem()
        {
            var key = fixture.AddLateInvalidKey();
            Vector3 original = key.position;
            AssertRejected();
            Assert.That(key.position, Is.EqualTo(original));
        }

        [Test]
        public void EditModeApplyCannotMoveCard()
        {
            Assert.That(Application.isPlaying, Is.False);
            Vector3 original = fixture.Card.position;
            string error;
            Assert.That(fixture.Apply(fixture.Generate(0), out error), Is.False);
            Assert.That(error, Does.Contain("runtime-only"));
            Assert.That(fixture.Card.position, Is.EqualTo(original));
        }

        private void AssertRejected()
        {
            Vector3 original = fixture.Card.position;
            string error;
            Assert.That(fixture.Preflight(fixture.Generate(0), out error), Is.False);
            Assert.That(error, Is.EqualTo("Spawn Point binding or pose is invalid."));
            Assert.That(fixture.Card.position, Is.EqualTo(original));
        }
    }
}
