using System;
using System.Collections.Generic;

namespace SlidingBlock.Core
{
    public sealed class PlayerProgress
    {
        public const int CurrentVersion = 1;

        private readonly Dictionary<string, int> _bestMoves;

        public int Version { get; }
        public string CurrentLevelId { get; private set; }
        public IReadOnlyDictionary<string, int> BestMoves => _bestMoves;

        // A new player: CurrentVersion, no current level, no best moves.
        public PlayerProgress()
        {
            Version = CurrentVersion;
            CurrentLevelId = "";
            _bestMoves = new Dictionary<string, int>();
        }

        // Rebuilds a saved progress (5.2 calls this when loading).
        public PlayerProgress(int version, string currentLevelId, IReadOnlyDictionary<string, int> bestMoves)
        {
            if (version < 1)
                throw new ArgumentOutOfRangeException(nameof(version), version, "Version must be at least 1.");
            if (currentLevelId != "" && !LevelIds.IsValid(currentLevelId))
                throw new ArgumentException($"Current level id \"{currentLevelId}\" must be \"\" or a valid level id.", nameof(currentLevelId));
            if (bestMoves == null)
                throw new ArgumentNullException(nameof(bestMoves));

            foreach (KeyValuePair<string, int> bestMove in bestMoves)
            {
                if (!LevelIds.IsValid(bestMove.Key))
                    throw new ArgumentException($"Level id \"{bestMove.Key}\" is not valid.", nameof(bestMoves));
                if (bestMove.Value < 1)
                    throw new ArgumentOutOfRangeException(nameof(bestMoves), bestMove.Value, $"Best moves for \"{bestMove.Key}\" must be at least 1.");
            }

            Version = version;
            CurrentLevelId = currentLevelId;
            _bestMoves = new Dictionary<string, int>(bestMoves);
        }

        // Stores the result if it beats the old best (or there was none). Returns true if it's a new best.
        public bool RecordSolve(string levelId, int moveCount)
        {
            if (!LevelIds.IsValid(levelId))
                throw new ArgumentException($"Level id \"{levelId}\" is not valid.", nameof(levelId));
            if (moveCount < 1)
                throw new ArgumentOutOfRangeException(nameof(moveCount), moveCount, "Move count must be at least 1.");

            if (_bestMoves.TryGetValue(levelId, out int oldBest) && moveCount >= oldBest)
                return false;

            _bestMoves[levelId] = moveCount;
            return true;
        }

        public void SetCurrentLevel(string levelId)
        {
            if (!LevelIds.IsValid(levelId))
                throw new ArgumentException($"Level id \"{levelId}\" is not valid.", nameof(levelId));

            CurrentLevelId = levelId;
        }
    }
}
