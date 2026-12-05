using System.Collections.Generic;

namespace SlidingBlock.Services
{
    public sealed class ProgressFile
    {
        public int Version { get; set; }
        public string CurrentLevelId { get; set; }
        public Dictionary<string, int> BestMoves { get; set; }
    }
}
