using System.Collections.Generic;

namespace SlidingBlock.Core
{
    public sealed class MoveHistory
    {
        private readonly List<Move> _moves = new();

        public IReadOnlyList<Move> Moves => _moves;
        public int Count => _moves.Count;

        public void Add(Move move)
        {
            _moves.Add(move);
        }
    }
}
