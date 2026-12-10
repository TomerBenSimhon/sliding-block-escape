namespace SlidingBlock.Server.Levels;

public sealed class LevelsFile
{
    public int FormatVersion { get; init; }
    public List<LevelEntry> Levels { get; init; } = new();
}
