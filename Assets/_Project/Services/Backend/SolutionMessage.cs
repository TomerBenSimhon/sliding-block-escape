using System.Collections.Generic;

namespace SlidingBlock.Services
{
    public sealed class SolutionMessage
    {
        public List<MoveMessage> Moves { get; set; } = new List<MoveMessage>();
    }
}
