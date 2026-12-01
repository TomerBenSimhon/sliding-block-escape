using System;
using System.Collections.Generic;
using SlidingBlock.Data;

namespace SlidingBlock.Editor.Export
{
    public sealed class LevelEntry
    {
        public string Id { get; }
        public int Width { get; }
        public int Height { get; }
        public int Par { get; }
        public IReadOnlyList<BlockEntry> Blocks { get; }

        public LevelEntry(string id, int width, int height, int par, IReadOnlyList<BlockEntry> blocks)
        {
            Blocks = blocks ?? throw new ArgumentNullException(nameof(blocks));
            Id = id;
            Width = width;
            Height = height;
            Par = par;
        }

        public static LevelEntry From(LevelData levelData)
        {
            List<BlockEntry> blockEntries = new List<BlockEntry>(levelData.BlockDatas.Count);
            foreach (BlockData blockData in levelData.BlockDatas)
            {
                blockEntries.Add(BlockEntry.From(blockData));
            }

            return new LevelEntry(
                levelData.Id,
                levelData.Width,
                levelData.Height,
                levelData.ParMoves,
                blockEntries);
        }
    }
}
