using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using SlidingBlock.Core;

namespace SlidingBlock.Services.Tests
{
    // A client with no internet: it gives the prepared answers, one per call, and counts the calls.
    public sealed class FakeBackendClient : IBackendClient
    {
        private readonly Queue<VerificationStatus> _answers;

        public int CallCount { get; private set; }

        public FakeBackendClient(params VerificationStatus[] answers)
        {
            _answers = new Queue<VerificationStatus>(answers);
        }

        public UniTask<VerificationStatus> SubmitSolutionAsync(
            string levelId, IReadOnlyList<Move> moves, CancellationToken cancellationToken)
        {
            CallCount++;
            return UniTask.FromResult(_answers.Dequeue());
        }
    }
}
