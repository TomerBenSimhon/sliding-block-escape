namespace SlidingBlock.Services
{
    // What LoadOrStartNew found on disk.
    public enum ProgressLoadStatus
    {
        Loaded,        // a good file was read
        NoFile,        // first launch: a new player
        BrokenFile,    // a bad file was moved to .broken: a new player
        NewerVersion   // a file from a newer version was moved to .broken: a new player
    }
}
