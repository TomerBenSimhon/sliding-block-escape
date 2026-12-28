using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using SlidingBlock.Core;
using UnityEngine.Networking;

namespace SlidingBlock.Services
{
    public sealed class HttpBackendClient : IBackendClient
    {
        private const int TimeoutSeconds = 10;

        private readonly string _baseUrl;

        public HttpBackendClient(string baseUrl)
        {
            _baseUrl = baseUrl ?? throw new ArgumentNullException(nameof(baseUrl));
        }

        public async UniTask<VerificationStatus> SubmitSolutionAsync(
            string levelId, IReadOnlyList<Move> moves, CancellationToken cancellationToken)
        {
            if (levelId == null) throw new ArgumentNullException(nameof(levelId));
            if (moves == null) throw new ArgumentNullException(nameof(moves));

            string url = $"{_baseUrl}/v1/levels/{levelId}/solutions";
            string json = SolutionProtocol.ToJson(moves);

            using UnityWebRequest request = UnityWebRequest.Post(url, json, "application/json");
            request.timeout = TimeoutSeconds;

            try
            {
                await request.SendWebRequest().ToUniTask(cancellationToken: cancellationToken);
            }
            catch (UnityWebRequestException)
            {
                // UniTask throws for error codes (like 422) and for no answer. ReadStatus handles both.
            }

            return SolutionProtocol.ReadStatus(request.responseCode);
        }
    }
}
