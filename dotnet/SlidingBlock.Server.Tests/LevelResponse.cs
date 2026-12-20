namespace SlidingBlock.Server.Tests;

public sealed class LevelResponse
{
    public string Id { get; init; } = "";
    public int Width { get; init; }
    public int Height { get; init; }
    public int Par { get; init; }
    public int BlockCount { get; init; }
    public int SolverMoves { get; init; }
}
