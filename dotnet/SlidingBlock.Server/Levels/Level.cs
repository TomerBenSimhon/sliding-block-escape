using SlidingBlock.Core;

namespace SlidingBlock.Server.Levels;

public sealed class Level
{
    private readonly LevelEntry _entry;

    public string Id => _entry.Id;
    public int Par => _entry.Par;

    public Level(LevelEntry entry)
    {
        _entry = entry ?? throw new ArgumentNullException(nameof(entry));
        CreateBoard();
    }

    public Board CreateBoard()
    {
        Block[] blocks = new Block[_entry.Blocks.Count];
        for (int i = 0; i < blocks.Length; i++)
        {
            BlockEntry block = _entry.Blocks[i];
            GridPos pos = new GridPos(block.X, block.Y);
            blocks[i] = new Block(i, pos, block.Length, block.Axis, block.IsTarget);
        }

        return new Board(_entry.Width, _entry.Height, blocks);
    }
}
