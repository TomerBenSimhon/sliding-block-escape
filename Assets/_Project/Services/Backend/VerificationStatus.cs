namespace SlidingBlock.Services
{
    // What the server said about a solution.
    public enum VerificationStatus
    {
        None,         // the server hasn't been asked yet
        Verified,     // the server replayed the moves, and they solve the level
        Rejected,     // the server replayed the moves, and they don't solve the level
        Unavailable   // the server couldn't check (no internet, or an error): not the player's fault
    }
}
