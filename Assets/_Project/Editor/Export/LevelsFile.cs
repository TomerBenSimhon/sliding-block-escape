using System;
using System.Collections.Generic;
using SlidingBlock.Data;

namespace SlidingBlock.Editor.Export
{
    public sealed class LevelsFile
    {
        public const int CurrentFormatVersion = 1;

        public int FormatVersion { get; }
        public IReadOnlyList<LevelEntry> Levels { get; }

        public LevelsFile(int formatVersion, IReadOnlyList<LevelEntry> levels)
        {
            Levels = levels ?? throw new ArgumentNullException(nameof(levels));
            FormatVersion = formatVersion;
        }

        public static LevelsFile From(LevelPack pack)
        {
            List<LevelEntry> levelEntries = new List<LevelEntry>(pack.Count);
            foreach (LevelData levelData in pack.LevelDatas)
            {
                levelEntries.Add(LevelEntry.From(levelData));
            }

            return new LevelsFile(CurrentFormatVersion, levelEntries);
        }
    }
}
