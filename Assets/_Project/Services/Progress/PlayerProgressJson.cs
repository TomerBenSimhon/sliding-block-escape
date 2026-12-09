using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SlidingBlock.Core;

namespace SlidingBlock.Services
{
    public static class PlayerProgressJson
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver { NamingStrategy = new CamelCaseNamingStrategy() },
            Formatting = Formatting.None
        };

        public static string ToJson(PlayerProgress progress)
        {
            if (progress == null) throw new ArgumentNullException(nameof(progress));

            ProgressFile file = new ProgressFile
            {
                Version = progress.Version,
                CurrentLevelId = progress.CurrentLevelId,
                BestMoves = new Dictionary<string, int>(progress.BestMoves)
            };

            return JsonConvert.SerializeObject(file, Settings);
        }

        public static PlayerProgress FromJson(string json)
        {
            if (json == null) throw new ArgumentNullException(nameof(json));

            ProgressFile file = JsonConvert.DeserializeObject<ProgressFile>(json, Settings);

            if (file == null) throw new JsonException("Progress JSON is empty");
            if (file.Version > PlayerProgress.CurrentVersion)
                throw new NotSupportedException(
                    $"The file's version ({file.Version}) is not supported," +
                    $" the current newest supported version is ({PlayerProgress.CurrentVersion})");

            try
            {
                return new PlayerProgress(file.Version, file.CurrentLevelId, file.BestMoves);
            }
            catch (ArgumentException exception)
            {
                throw new JsonException("Progress JSON has invalid data.", exception);
            }
        }
    }
}
