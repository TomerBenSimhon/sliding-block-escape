using SlidingBlock.Core;
using SlidingBlock.Server;
using SlidingBlock.Server.Levels;
using SlidingBlock.Server.Solutions;

var builder = WebApplication.CreateBuilder(args);

string levelsPath = Path.Combine(AppContext.BaseDirectory, "content", "levels.json");
builder.Services.AddSingleton(LevelCatalog.Load(levelsPath));

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/v1/levels/{levelId}", (string levelId, LevelCatalog catalog) =>
{
    Level? level = catalog.Find(levelId);
    if (level == null)
        return Results.NotFound(new ApiError
        {
            Code = ErrorCodes.LevelNotFound,
            Message = $"Level \"{levelId}\" not found.",
        });

    Board board = level.CreateBoard();
    SolveResult solution = BoardSolver.Solve(board);

    return Results.Ok(new
    {
        id = level.Id,
        width = board.Width,
        height = board.Height,
        par = level.Par,
        blockCount = board.Blocks.Count,
        solverMoves = solution.MoveCount,
    });
});

app.MapPost("/v1/levels/{levelId}/solutions", (string levelId, SolutionRequest request, LevelCatalog catalog) =>
{
    Level? level = catalog.Find(levelId);
    if (level == null)
        return Results.NotFound(new ApiError
        {
            Code = ErrorCodes.LevelNotFound,
            Message = $"Level \"{levelId}\" not found.",
        });

    string? error = SolutionValidator.Validate(request);
    if (error != null)
        return Results.BadRequest(new ApiError { Code = ErrorCodes.InvalidRequest, Message = error });

    List<Move> moves = new List<Move>(request.Moves.Count);
    foreach (MoveDto moveDto in request.Moves)
    {
        moves.Add(new Move(moveDto.BlockId, moveDto.Distance));
    }

    ReplayResult result = SolutionReplay.Replay(level.CreateBoard(), moves);
    return result.IsSolved
        ? Results.Ok(new { valid = true, moveCount = result.MoveCount, par = level.Par })
        : Results.UnprocessableEntity(ToApiError(result));
});

static ApiError ToApiError(ReplayResult result)
{
    return result.Status switch
    {
        ReplayStatus.IllegalMove => new ApiError
        {
            Code = ErrorCodes.IllegalMove,
            Message = $"Move {result.FailedIndex} is not legal on this board.",
            MoveIndex = result.FailedIndex,
        },
        ReplayStatus.NotSolved => new ApiError
        {
            Code = ErrorCodes.NotSolved,
            Message = "The moves do not reach the exit.",
        },
        ReplayStatus.MovesAfterSolved => new ApiError
        {
            Code = ErrorCodes.MovesAfterSolved,
            Message = $"Move {result.FailedIndex} comes after the level was already solved.",
            MoveIndex = result.FailedIndex,
        },
        _ => throw new InvalidOperationException($"No error for replay status {result.Status}."),
    };
}

app.Run();
