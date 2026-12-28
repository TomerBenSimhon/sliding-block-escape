using System;
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using SlidingBlock.Core;

namespace SlidingBlock.Services.Tests
{
    public sealed class RetryingBackendClientTests
    {
        [TestCase(VerificationStatus.Verified)]
        [TestCase(VerificationStatus.Rejected)]
        public void SubmitSolution_FinalAnswer_AsksOnce(VerificationStatus answer)
        {
            FakeBackendClient fake = new FakeBackendClient(answer);

            VerificationStatus status = Submit(fake);

            Assert.AreEqual(answer, status);
            Assert.AreEqual(1, fake.CallCount);
        }

        [Test]
        public void SubmitSolution_WorksOnSecondTry_ReturnsThatAnswer()
        {
            FakeBackendClient fake = new FakeBackendClient(
                VerificationStatus.Unavailable, VerificationStatus.Verified);

            VerificationStatus status = Submit(fake);

            Assert.AreEqual(VerificationStatus.Verified, status);
            Assert.AreEqual(2, fake.CallCount);
        }

        [Test]
        public void SubmitSolution_WorksOnLastTry_ReturnsThatAnswer()
        {
            FakeBackendClient fake = new FakeBackendClient(
                VerificationStatus.Unavailable, VerificationStatus.Unavailable, VerificationStatus.Verified);

            VerificationStatus status = Submit(fake);

            Assert.AreEqual(VerificationStatus.Verified, status);
            Assert.AreEqual(3, fake.CallCount);
        }

        // The fake has a 4th answer ready, so a 4th call would change the result.
        [Test]
        public void SubmitSolution_NeverWorks_GivesUpAfterThreeTries()
        {
            FakeBackendClient fake = new FakeBackendClient(
                VerificationStatus.Unavailable, VerificationStatus.Unavailable,
                VerificationStatus.Unavailable, VerificationStatus.Verified);

            VerificationStatus status = Submit(fake);

            Assert.AreEqual(VerificationStatus.Unavailable, status);
            Assert.AreEqual(3, fake.CallCount);
        }

        [Test]
        public void Constructor_NullInner_Throws()
        {
            ArgumentNullException exception =
                Assert.Throws<ArgumentNullException>(() => new RetryingBackendClient(null, TimeSpan.Zero));

            Assert.AreEqual("inner", exception.ParamName);
        }

        // No delay and a fake that answers immediately, so the result is ready without waiting.
        private static VerificationStatus Submit(FakeBackendClient fake)
        {
            RetryingBackendClient client = new RetryingBackendClient(fake, TimeSpan.Zero);

            return client.SubmitSolutionAsync("level-01", new List<Move>(), CancellationToken.None)
                .GetAwaiter()
                .GetResult();
        }
    }
}
