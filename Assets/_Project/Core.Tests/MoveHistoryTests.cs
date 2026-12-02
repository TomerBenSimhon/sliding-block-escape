using NUnit.Framework;
using static SlidingBlock.Core.Tests.TestBoards;

namespace SlidingBlock.Core.Tests
{
    public sealed class MoveHistoryTests
    {
        [Test]
        public void New_IsEmpty()
        {
            MoveHistory history = new MoveHistory();

            Assert.AreEqual(0, history.Count);
            Assert.IsEmpty(history.Moves);
        }

        [Test]
        public void Add_KeepsMovesInOrder()
        {
            MoveHistory history = new MoveHistory();

            history.Add(new Move(1, -1));
            history.Add(new Move(0, 4));

            Move[] expected = { new Move(1, -1), new Move(0, 4) };
            CollectionAssert.AreEqual(expected, history.Moves);
            Assert.AreEqual(2, history.Count);
        }

        // The contract between the game and the server: what the game records must replay as solved.
        [Test]
        public void Add_ThenReplay_IsSolved()
        {
            MoveHistory history = new MoveHistory();
            history.Add(new Move(1, -1));
            history.Add(new Move(0, 4));

            ReplayResult result = SolutionReplay.Replay(Level01(), history.Moves);

            Assert.AreEqual(ReplayResult.Solved(2), result);
        }
    }
}
