namespace SlidingBlock.Server.Solutions;

public static class SolutionValidator
{
    public const int MaxMoves = 1000;

    // Returns why the request is invalid, or null when it is fine to replay.
    public static string? Validate(SolutionRequest request)
    {
        if (request.Moves == null)
            return "moves is required.";
        if (request.Moves.Count > MaxMoves)
            return $"Too many moves: {request.Moves.Count}. The limit is {MaxMoves}.";

        for (int i = 0; i < request.Moves.Count; i++)
        {
            MoveDto moveDto = request.Moves[i];
            if (moveDto == null)
                return $"Move at index {i} is null.";
            if (moveDto.Distance == 0)
                return $"Move at index {i} has distance 0, which is not allowed.";
        }

        return null;
    }
}
