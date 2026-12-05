namespace SlidingBlock.Core
{
    public enum ReplayStatus
    {
        None,   // first, so it's the default (0): an unfilled result must never read as Solved
        Solved,
        IllegalMove,
        NotSolved,
        MovesAfterSolved
    }
}
