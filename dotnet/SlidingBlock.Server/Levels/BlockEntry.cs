using SlidingBlock.Core;

namespace SlidingBlock.Server.Levels;

public sealed class BlockEntry
{
    public int X { get; init; }
    public int Y { get; init; }
    public int Length { get; init; }
    public Axis Axis { get; init; }
    public bool IsTarget { get; init; }
}
