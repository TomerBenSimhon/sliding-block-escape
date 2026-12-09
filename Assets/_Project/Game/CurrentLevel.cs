using System;
using System.Collections.Generic;

namespace SlidingBlock.Game
{
    // Which level of the pack is being played. Registered in the scope so presenters can ask
    // "which level is this, which one is next, is it the last?" without knowing about the pack or the save data.
    public sealed class CurrentLevel
    {
        private readonly IReadOnlyList<string> _levelIds;

        public int Index { get; }
        public int LevelCount => _levelIds.Count;
        public string Id => _levelIds[Index];
        public bool IsLast => Index == LevelCount - 1;

        public string NextId
        {
            get
            {
                if (IsLast)
                    throw new InvalidOperationException($"Level \"{Id}\" is the last level, so there is no next level.");

                return _levelIds[Index + 1];
            }
        }

        public CurrentLevel(IReadOnlyList<string> levelIds, int index)
        {
            if (levelIds == null)
                throw new ArgumentNullException(nameof(levelIds));
            if (levelIds.Count == 0)
                throw new ArgumentException("Level ids must not be empty.", nameof(levelIds));
            if (index < 0 || index >= levelIds.Count)
                throw new ArgumentOutOfRangeException(nameof(index), index, $"Index must be between 0 and {levelIds.Count - 1}.");

            _levelIds = levelIds;
            Index = index;
        }
    }
}
