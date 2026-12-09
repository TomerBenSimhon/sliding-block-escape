using System;
using System.Collections.Generic;
using SlidingBlock.Core;

namespace SlidingBlock.Services
{
    // PlayerProgress that saves itself to the file after every change. The game changes progress only through
    // this class, so it can't forget to save (a phone may kill the app at any moment).
    public sealed class SavedProgress
    {
        private readonly FileProgressStore _store;
        private readonly PlayerProgress _progress;

        public string CurrentLevelId => _progress.CurrentLevelId;
        public IReadOnlyDictionary<string, int> BestMoves => _progress.BestMoves;

        public SavedProgress(PlayerProgress progress, FileProgressStore store)
        {
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _store = store ?? throw new ArgumentNullException(nameof(store));
        }

        public bool RecordSolve(string levelId, int moveCount)
        {
            if (!_progress.RecordSolve(levelId, moveCount)) return false;

            _store.Save(_progress);
            return true;
        }

        public void SetCurrentLevel(string levelId)
        {
            _progress.SetCurrentLevel(levelId);
            _store.Save(_progress);
        }
    }
}
