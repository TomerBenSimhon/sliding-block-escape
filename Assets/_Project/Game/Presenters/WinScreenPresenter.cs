using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using SlidingBlock.Core;
using SlidingBlock.Services;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer.Unity;

namespace SlidingBlock.Game
{
    public sealed class WinScreenPresenter : IStartable, IDisposable
    {
        private readonly WinScreenView _winScreenView;
        private readonly BoardPresenter _boardPresenter;
        private readonly CurrentLevel _currentLevel;
        private readonly SavedProgress _savedProgress;
        private readonly MoveHistory _moveHistory;
        private readonly IBackendClient _backendClient;
        private readonly CancellationTokenSource _cancellation = new CancellationTokenSource();

        public WinScreenPresenter(
            WinScreenView winScreenView,
            BoardPresenter boardPresenter,
            CurrentLevel currentLevel,
            SavedProgress savedProgress,
            MoveHistory moveHistory,
            IBackendClient backendClient)
        {
            _winScreenView = winScreenView ?? throw new ArgumentNullException(nameof(winScreenView));
            _boardPresenter = boardPresenter ?? throw new ArgumentNullException(nameof(boardPresenter));
            _currentLevel = currentLevel ?? throw new ArgumentNullException(nameof(currentLevel));
            _savedProgress = savedProgress ?? throw new ArgumentNullException(nameof(savedProgress));
            _moveHistory = moveHistory ?? throw new ArgumentNullException(nameof(moveHistory));
            _backendClient = backendClient ?? throw new ArgumentNullException(nameof(backendClient));
        }

        public void Start()
        {
            _winScreenView.Hide();
            _winScreenView.RestartClicked += OnRestartClicked;
            _winScreenView.NextClicked += OnNextClicked;
            _boardPresenter.Solved += OnBoardSolved;
        }

        public void Dispose()
        {
            _winScreenView.RestartClicked -= OnRestartClicked;
            _winScreenView.NextClicked -= OnNextClicked;
            _boardPresenter.Solved -= OnBoardSolved;

            _cancellation.Cancel();
            _cancellation.Dispose();
        }

        private void OnBoardSolved()
        {
            _winScreenView.Show(showNextButton: !_currentLevel.IsLast);

            bool isNewBest = _savedProgress.RecordSolve(_currentLevel.Id, _moveHistory.Count);
            Debug.Log($"Solved {_currentLevel.Id} in {_moveHistory.Count} moves (new best: {isNewBest}): " +
                      $"{string.Join(", ", _moveHistory.Moves)}");

            VerifySolutionAsync().Forget();
        }

        private async UniTaskVoid VerifySolutionAsync()
        {
            VerificationStatus status = await _backendClient.SubmitSolutionAsync(
                _currentLevel.Id, _moveHistory.Moves, _cancellation.Token);

            Debug.Log($"Server check for {_currentLevel.Id}: {status}");
        }

        private void OnRestartClicked()
        {
            ReloadScene();
        }

        private void OnNextClicked()
        {
            _savedProgress.SetCurrentLevel(_currentLevel.NextId);
            ReloadScene();
        }

        private void ReloadScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
