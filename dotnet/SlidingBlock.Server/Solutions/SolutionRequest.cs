namespace SlidingBlock.Server.Solutions;

public sealed class SolutionRequest
{
    public List<MoveDto> Moves { get; init; } = new();
}
