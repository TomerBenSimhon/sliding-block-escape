using SlidingBlock.Core;
using SlidingBlock.Server;
using SlidingBlock.Server.Levels;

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

app.Run();
