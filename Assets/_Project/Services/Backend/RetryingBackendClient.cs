using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using SlidingBlock.Core;

namespace SlidingBlock.Services
{
    // Wraps another client, and tries again when the server couldn't be reached.
    public sealed class RetryingBackendClient : IBackendClient
    {
        private const int MaxAttempts = 3;

        private readonly IBackendClient _inner;
        private readonly TimeSpan _retryDelay;

        public RetryingBackendClient(IBackendClient inner, TimeSpan retryDelay)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
            _retryDelay = retryDelay;
        }

        public async UniTask<VerificationStatus> SubmitSolutionAsync(
            string levelId, IReadOnlyList<Move> moves, CancellationToken cancellationToken)
        {
            for (int attempt = 1; attempt < MaxAttempts; attempt++)
            {
                VerificationStatus status = await _inner.SubmitSolutionAsync(levelId, moves, cancellationToken);

                if (status != VerificationStatus.Unavailable)
                    return status;

                if (_retryDelay > TimeSpan.Zero)
                    await UniTask.Delay(_retryDelay, ignoreTimeScale: true, cancellationToken: cancellationToken);
            }

            // The last try: whatever it says is the answer.
            return await _inner.SubmitSolutionAsync(levelId, moves, cancellationToken);
        }
    }
}
