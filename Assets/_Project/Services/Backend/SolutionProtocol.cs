using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SlidingBlock.Core;

namespace SlidingBlock.Services
{
    public static class SolutionProtocol
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver { NamingStrategy = new CamelCaseNamingStrategy() },
            Formatting = Formatting.None
        };

        public static string ToJson(IReadOnlyList<Move> moves)
        {
            if (moves == null) throw new ArgumentNullException(nameof(moves));

            SolutionMessage solutionMessage = new SolutionMessage();
            foreach (Move move in moves)
            {
                MoveMessage moveMessage = new MoveMessage
                {
                    BlockId = move.BlockId,
                    Distance = move.Distance
                };
                solutionMessage.Moves.Add(moveMessage);
            }

            return JsonConvert.SerializeObject(solutionMessage, Settings);
        }

        public static VerificationStatus ReadStatus(long httpCode)
        {
            return httpCode switch
            {
                200 => VerificationStatus.Verified,
                422 => VerificationStatus.Rejected,
                _ => VerificationStatus.Unavailable
            };
        }
    }
}
