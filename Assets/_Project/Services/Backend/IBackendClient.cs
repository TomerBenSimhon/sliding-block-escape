using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using SlidingBlock.Core;

namespace SlidingBlock.Services
{
    public interface IBackendClient
    {
        // Asks the server to check a solution. No internet or a server error gives Unavailable, not an exception.
        UniTask<VerificationStatus> SubmitSolutionAsync(
            string levelId, IReadOnlyList<Move> moves, CancellationToken cancellationToken);
    }
}
