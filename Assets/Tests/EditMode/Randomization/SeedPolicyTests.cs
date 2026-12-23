// Tests seed authorization/selection and data identity only, not scene or gameplay resets.
using System;
using NUnit.Framework;

namespace EscapeTheOffice.Randomization.Tests
{
    public sealed class SeedPolicyTests
    {
        [TestCase("0", 0)]
        [TestCase("2147483647", int.MaxValue)]
        [TestCase("42", 42)]
        public void ValidSeedBoundariesParse(string input, int expected)
        {
            int value;
            Assert.That(SeedPolicy.TryParseSeed(input, out value), Is.True);
            Assert.That(value, Is.EqualTo(expected));
        }

        [TestCase("-1")]
        [TestCase("2147483648")]
        [TestCase("1.5")]
        [TestCase("abc")]
        [TestCase("")]
        [TestCase(null)]
        public void InvalidManualSeedsAreRejected(string input) =>
            Assert.Throws<ArgumentException>(() => SeedPolicy.ResolveCustomSeed(input, new[] { 0 }, false));

        [Test]
        public void EmptyReleasePoolRejectsStartup()
        {
            Assert.Throws<ArgumentException>(() => SeedPolicy.SelectApprovedSeed(new int[0], null, _ => 0));
            Assert.Throws<ArgumentException>(() => SeedPolicy.ResolveCustomSeed("0", new int[0], false));
        }

        [Test]
        public void ApprovedCustomSeedIsAccepted() =>
            Assert.That(SeedPolicy.ResolveCustomSeed("42", new[] { 42 }, false), Is.EqualTo(42));

        [Test]
        public void UnapprovedCustomSeedIsRejected() =>
            Assert.Throws<ArgumentException>(() => SeedPolicy.ResolveCustomSeed("7", new[] { 42 }, false));

        [Test]
        public void DevelopmentCandidateDoesNotNeedPoolMembership() =>
            Assert.That(SeedPolicy.ResolveCustomSeed("7", null, true), Is.EqualTo(7));

        [Test]
        public void NewGameAvoidsPreviousSeedWhenAlternativesExist()
        {
            Assert.That(SeedPolicy.SelectApprovedSeed(new[] { 3, 1, 2 }, 1, _ => 0), Is.EqualTo(2));
            Assert.That(SeedPolicy.SelectApprovedSeed(new[] { 3, 1, 2 }, 1, n => n - 1), Is.EqualTo(3));
        }

        [Test]
        public void SingleSeedPoolPermitsRepetition() =>
            Assert.That(SeedPolicy.SelectApprovedSeed(new[] { 0 }, 0, _ => 0), Is.EqualTo(0));

        [Test]
        public void PreviousSeedOutsidePoolDoesNotRemoveCandidates() =>
            Assert.That(SeedPolicy.SelectApprovedSeed(new[] { 3, 1 }, 99, n => n - 1), Is.EqualTo(3));

        [Test]
        public void InvalidPoolsAndSelectionIndicesAreRejected()
        {
            Assert.Throws<ArgumentException>(() => SeedPolicy.SelectApprovedSeed(new[] { -1 }, null, _ => 0));
            Assert.Throws<ArgumentException>(() => SeedPolicy.SelectApprovedSeed(new[] { 1, 1 }, null, _ => 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => SeedPolicy.SelectApprovedSeed(new[] { 1 }, null, _ => 1));
        }

        [Test]
        public void RestartContractRetainsConfigurationIdentityWithoutResettingGameplay()
        {
            var configuration = TestData.Valid();
            Assert.That(SeedPolicy.ConfigurationForRestart(configuration), Is.SameAs(configuration));
            Assert.Throws<ArgumentNullException>(() => SeedPolicy.ConfigurationForRestart(null));
        }
    }
}
