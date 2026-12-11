using System.Text.Json;
using System.Text.Json.Serialization;

namespace SlidingBlock.Server.Levels;

// All the levels from levels.json, loaded once at startup. A bad file throws, so the server refuses to start.
public sealed class LevelCatalog
{
    public const int SupportedFormatVersion = 1;

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly Dictionary<string, Level> _levels;

    public int Count => _levels.Count;

    private LevelCatalog(Dictionary<string, Level> levels)
    {
        _levels = levels ?? throw new ArgumentNullException(nameof(levels));
    }

    public Level? Find(string levelId)
    {
        return _levels.TryGetValue(levelId, out Level? level) ? level : null;
    }

    public static LevelCatalog Load(string path)
    {
        string json = File.ReadAllText(path);
        LevelsFile? file = JsonSerializer.Deserialize<LevelsFile>(json, Options);
        if (file == null)
            throw new InvalidDataException($"The levels file at {path} is empty.");
        if (file.FormatVersion != SupportedFormatVersion)
            throw new InvalidDataException(
                $"{path} has format version {file.FormatVersion}, but this server reads version {SupportedFormatVersion}.");
        if (file.Levels.Count == 0)
            throw new InvalidDataException($"{path} has no levels.");

        Dictionary<string, Level> levels = new Dictionary<string, Level>();
        foreach (LevelEntry entry in file.Levels)
        {
            if (levels.ContainsKey(entry.Id))
                throw new InvalidDataException($"Duplicate level id \"{entry.Id}\" in {path}.");

            try
            {
                levels.Add(entry.Id, new Level(entry));
            }
            catch (ArgumentException e)
            {
                throw new InvalidDataException($"Level \"{entry.Id}\" in {path} is not a valid board: {e.Message}", e);
            }
        }

        return new LevelCatalog(levels);
    }
}
