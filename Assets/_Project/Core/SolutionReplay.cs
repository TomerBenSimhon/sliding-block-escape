using System;
using System.Collections.Generic;

namespace SlidingBlock.Core
{
    public static class SolutionReplay
    {
        // Replays the moves on a copy of the board (the caller's board is never changed) and reports how it went.
        // Bad moves are normal input from a client, so they give a result instead of an exception.
        public static ReplayResult Replay(Board board, IReadOnlyList<Move> moves)
        {
            if (board == null) throw new ArgumentNullException(nameof(board));
            if (moves == null) throw new ArgumentNullException(nameof(moves));

            // Block is a struct, so assigning it copies it: changing the copy can't change the original.
            Block[] blocksCopy = new Block[board.Blocks.Count];
            for (int i = 0; i < blocksCopy.Length; i++)
            {
                blocksCopy[i] = board.Blocks[i];
            }

            Board boardCopy = new Board(board.Width, board.Height, blocksCopy);

            for (int i = 0; i < moves.Count; i++)
            {
                Move move = moves[i];

                // "Already solved?" comes first: after the exit, any move is refused because the level is over,
                // even one that would also be illegal. The id check comes before CanMove, which throws for unknown ids.
                if (boardCopy.IsSolved)
                    return ReplayResult.MovesAfterSolved(i);

                if (move.BlockId < 0 || move.BlockId >= boardCopy.Blocks.Count)
                    return ReplayResult.Illegal(i);

                if (!boardCopy.CanMove(move))
                    return ReplayResult.Illegal(i);

                boardCopy.ApplyMove(move);
            }

            return boardCopy.IsSolved ? ReplayResult.Solved(moves.Count) : ReplayResult.NotSolved(moves.Count);
        }
    }
}
