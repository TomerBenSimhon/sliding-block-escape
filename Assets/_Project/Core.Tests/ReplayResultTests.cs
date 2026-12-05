using NUnit.Framework;

namespace SlidingBlock.Core.Tests
{
    public sealed class ReplayResultTests
    {
        // A result nobody filled in (default, or a fresh array element) must never count as solved:
        // the server will accept a solution only when Replay really said Solved.
        [Test]
        public void Default_IsNotSolved()
        {
            ReplayResult result = default;

            Assert.IsFalse(result.IsSolved);
            Assert.AreEqual(ReplayStatus.None, result.Status);
        }

        [Test]
        public void Default_ToString_DoesNotThrow()
        {
            ReplayResult result = default;

            Assert.AreEqual("No result", result.ToString());
        }

        [Test]
        public void Solved_IsSolved()
        {
            ReplayResult result = ReplayResult.Solved(2);

            Assert.IsTrue(result.IsSolved);
        }
    }
}
