using System;
using NUnit.Framework;
using static SlidingBlock.Core.Tests.TestBoards;

namespace SlidingBlock.Core.Tests
{
    public sealed class SolutionReplayTests
    {
        // The real Level 01. Block 1 stands in the target's row; moving it down 1 frees the way.
        //
        // y=2  0 0 1 . . .  → exit
        // y=1  . . 1 . . .
        // y=0  . . . . . .
        //      x=0 1 2 3 4 5
        private static Board Level01()
        {
            return new Board(6, 6, new[]
            {
                B(0, 0, 2, 2, Axis.Horizontal, isTarget: true),
                B(1, 2, 1, 2, Axis.Vertical),
            });
        }

        // --- Solved ---

        [Test]
        public void Replay_Solution_IsSolved()
        {
            Move[] moves = { new Move(1, -1), new Move(0, 4) };

            ReplayResult result = SolutionReplay.Replay(Level01(), moves);

            Assert.AreEqual(ReplayResult.Solved(2), result);
        }

        // Two independent parts of Core must agree: the solver's answer has to replay as solved.
        [Test]
        public void Replay_SolverSolution_IsSolved()
        {
            SolveResult solution = BoardSolver.Solve(Level01());

            ReplayResult result = SolutionReplay.Replay(Level01(), solution.Moves);

            Assert.AreEqual(ReplayResult.Solved(solution.MoveCount), result);
        }

        // --- Illegal moves ---

        [Test]
        public void Replay_BlockedMove_IsIllegalAtItsIndex()
        {
            Move[] moves = { new Move(0, 4) };   // block 1 is in the way

            ReplayResult result = SolutionReplay.Replay(Level01(), moves);

            Assert.AreEqual(ReplayResult.Illegal(0), result);
        }

        [Test]
        public void Replay_IllegalMoveAfterLegalOnes_ReportsItsIndex()
        {
            Move[] moves = { new Move(1, -1), new Move(1, -1) };   // the 2nd one would leave the board

            ReplayResult result = SolutionReplay.Replay(Level01(), moves);

            Assert.AreEqual(ReplayResult.Illegal(1), result);
        }

        // Board.CanMove throws for an unknown block id; Replay must answer instead.
        [Test]
        public void Replay_UnknownBlock_IsIllegal()
        {
            Move[] moves = { new Move(7, 1) };

            ReplayResult result = SolutionReplay.Replay(Level01(), moves);

            Assert.AreEqual(ReplayResult.Illegal(0), result);
        }

        // --- Not solved ---

        [Test]
        public void Replay_StopsBeforeTheExit_IsNotSolved()
        {
            Move[] moves = { new Move(1, -1) };

            ReplayResult result = SolutionReplay.Replay(Level01(), moves);

            Assert.AreEqual(ReplayResult.NotSolved(1), result);
        }

        [Test]
        public void Replay_NoMoves_IsNotSolved()
        {
            ReplayResult result = SolutionReplay.Replay(Level01(), Array.Empty<Move>());

            Assert.AreEqual(ReplayResult.NotSolved(0), result);
        }

        // --- Moves after solved ---

        // The extra move (block 1 back up) is legal on the board: without the "already solved?" check
        // it would be applied, and the target is still at the exit, so the replay would say "Solved in 3".
        [Test]
        public void Replay_LegalMoveAfterSolved_IsMovesAfterSolved()
        {
            Move[] moves = { new Move(1, -1), new Move(0, 4), new Move(1, 1) };

            ReplayResult result = SolutionReplay.Replay(Level01(), moves);

            Assert.AreEqual(ReplayResult.MovesAfterSolved(2), result);
        }

        // The extra move (the target 1 further) would leave the board. The real reason it's refused is
        // that the level is over, so "already solved?" must be checked before "is it legal?".
        [Test]
        public void Replay_ImpossibleMoveAfterSolved_IsStillMovesAfterSolved()
        {
            Move[] moves = { new Move(1, -1), new Move(0, 4), new Move(0, 1) };

            ReplayResult result = SolutionReplay.Replay(Level01(), moves);

            Assert.AreEqual(ReplayResult.MovesAfterSolved(2), result);
        }

        // --- The caller's board ---

        [Test]
        public void Replay_DoesNotChangeTheCallersBoard()
        {
            Board board = Level01();
            Move[] moves = { new Move(1, -1), new Move(0, 4) };

            SolutionReplay.Replay(board, moves);

            Assert.AreEqual(new GridPos(0, 2), board.Target.Position);
            Assert.AreEqual(new GridPos(2, 1), board.GetBlock(1).Position);
            Assert.IsFalse(board.IsSolved);
        }

        // --- Guards ---

        [Test]
        public void Replay_NullBoard_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => SolutionReplay.Replay(null, Array.Empty<Move>()));
        }

        [Test]
        public void Replay_NullMoves_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => SolutionReplay.Replay(Level01(), null));
        }
    }
}
