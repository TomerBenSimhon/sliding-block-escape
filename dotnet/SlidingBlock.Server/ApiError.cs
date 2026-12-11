using System.Text.Json.Serialization;

namespace SlidingBlock.Server;

public sealed class ApiError
{
    public string Code { get; init; } = "";
    public string Message { get; init; } = "";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MoveIndex { get; init; }
}
