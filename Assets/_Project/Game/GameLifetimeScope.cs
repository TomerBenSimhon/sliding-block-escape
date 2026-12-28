using System;
using System.Collections.Generic;
using System.IO;
using SlidingBlock.Core;
using SlidingBlock.Data;
using SlidingBlock.Services;
using VContainer;
using VContainer.Unity;
using UnityEngine;

namespace SlidingBlock.Game
{
    public sealed class GameLifetimeScope : LifetimeScope
    {
        private const string ProgressFileName = "progress.json";
        private const string ServerUrl = "https://sliding-block-server-312413230778.me-west1.run.app";

        [SerializeField] private BoardView _boardView;
        [SerializeField] private Camera _camera;
        [SerializeField, Min(0.1f)] private float _cellSize = 0.65f;
        [SerializeField] private WinScreenView _winScreenView;
        [SerializeField] private LevelPack _levelPack;

        protected override void Configure(IContainerBuilder builder)
        {
            if (_levelPack == null)
                throw new InvalidOperationException($"{nameof(GameLifetimeScope)} has no " +
                                                    $"{nameof(LevelPack)} assigned. Assign a Level Pack in the Inspector.");
            if (_levelPack.Count == 0)
                throw new InvalidOperationException($"{nameof(GameLifetimeScope)} has a " +
                                                    $"{nameof(LevelPack)} with no levels. Assign levels in the Inspector.");

            List<string> levelIds = ReadLevelIds();

            string path = Path.Combine(Application.persistentDataPath, ProgressFileName);
            FileProgressStore store = new FileProgressStore(path);
            PlayerProgress progress = store.LoadOrStartNew(out ProgressLoadStatus status);
            LogLoadStatus(status, path);

            int levelIndex = FindLevelIndex(levelIds, progress.CurrentLevelId);
            CurrentLevel currentLevel = new CurrentLevel(levelIds, levelIndex);

            Board board = _levelPack.GetLevelData(levelIndex).CreateBoard();
            BoardLayout boardLayout = new BoardLayout(board.Width, board.Height, _cellSize);

            builder.RegisterInstance(board);
            builder.RegisterInstance(boardLayout);
            builder.RegisterInstance(new SavedProgress(progress, store));
            builder.RegisterInstance(currentLevel);
            builder.RegisterInstance<IBackendClient>(
                new RetryingBackendClient(new HttpBackendClient(ServerUrl), TimeSpan.FromSeconds(1)));
            builder.Register<MoveHistory>(Lifetime.Scoped);
            builder.RegisterComponent(_boardView);
            builder.RegisterComponent(_camera);
            builder.RegisterComponent(_winScreenView);
            builder.RegisterEntryPoint<BoardPresenter>().AsSelf();
            builder.RegisterEntryPoint<BoardInput>();
            builder.RegisterEntryPoint<WinScreenPresenter>();
        }

        // The ids in pack order, so index i in this list is level i in the pack.
        private List<string> ReadLevelIds()
        {
            List<string> levelIds = new List<string>(_levelPack.Count);
            for (int i = 0; i < _levelPack.Count; i++)
            {
                levelIds.Add(_levelPack.GetLevelData(i).Id);
            }

            return levelIds;
        }

        // A warning means something went wrong, but the game still works (it starts a new player).
        private static void LogLoadStatus(ProgressLoadStatus status, string path)
        {
            switch (status)
            {
                case ProgressLoadStatus.Loaded:
                    Debug.Log($"Loaded progress from {path}");
                    break;
                case ProgressLoadStatus.NoFile:
                    Debug.Log($"No progress file at {path}: starting a new player.");
                    break;
                case ProgressLoadStatus.BrokenFile:
                    Debug.LogWarning($"The progress file at {path} was broken. It was moved to .broken: starting a new player.");
                    break;
                case ProgressLoadStatus.NewerVersion:
                    Debug.LogWarning($"The progress file at {path} is from a newer version. It was moved to .broken: starting a new player.");
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown progress load status.");
            }
        }

        // "" (a new player) starts at the first level. An id that isn't in the pack also does, with a warning,
        // because it means a level was removed or renamed.
        private static int FindLevelIndex(List<string> levelIds, string currentLevelId)
        {
            int index = levelIds.IndexOf(currentLevelId);
            if (index >= 0)
                return index;

            if (currentLevelId != "")
                Debug.LogWarning($"Saved level \"{currentLevelId}\" is not in the level pack: starting at the first level.");

            return 0;
        }
    }
}
