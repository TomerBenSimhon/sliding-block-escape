using SlidingBlock.Core;
using SlidingBlock.Data;

namespace SlidingBlock.Editor.Export
{
    public sealed class BlockEntry
    {
        public int X { get; }
        public int Y { get; }
        public int Length { get; }
        public Axis Axis { get; }
        public bool IsTarget { get; }

        public BlockEntry(int x, int y, int length, Axis axis, bool isTarget)
        {
            X = x;
            Y = y;
            Length = length;
            Axis = axis;
            IsTarget = isTarget;
        }

        public static BlockEntry From(BlockData blockData)
        {
            return new BlockEntry(
                blockData.Position.x,
                blockData.Position.y,
                blockData.Length,
                blockData.Axis,
                blockData.IsTarget);
        }
    }
}
