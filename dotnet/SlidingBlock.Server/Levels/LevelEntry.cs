namespace SlidingBlock.Server.Levels;

public sealed class LevelEntry
{
    public string Id { get; init; } = "";
    public int Width { get; init; }
    public int Height { get; init; }
    public int Par { get; init; }
    public List<BlockEntry> Blocks { get; init; } = new();
}
