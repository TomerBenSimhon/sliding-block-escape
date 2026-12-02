using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using SlidingBlock.Data;
using UnityEditor;
using UnityEngine;

namespace SlidingBlock.Editor.Export
{
    public static class LevelExporter
    {
        private const string OutputPath = "content/levels.json";

        // The file's full path on this machine, e.g. ".../Sliding Block Escape/content/levels.json".
        public static string FullOutputPath => Path.Combine(Path.GetDirectoryName(Application.dataPath), OutputPath);

        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            Converters = { new StringEnumConverter(new CamelCaseNamingStrategy()) },
        };

        [MenuItem("Sliding Block/Export Levels to JSON")]
        private static void Export()
        {
            AssetDatabase.SaveAssets();

            LevelPack[] packs = FindPacks();
            if (packs.Length != 1)
            {
                EditorUtility.DisplayDialog(
                    "Export Levels to JSON",
                    $"Expected exactly 1 LevelPack in the project, but found {packs.Length}.",
                    "OK");
                return;
            }

            LevelPack pack = packs[0];

            List<string> problems = FindProblems(pack);
            if (problems.Count > 0)
            {
                EditorUtility.DisplayDialog(
                    "Export Levels to JSON",
                    $"Found {problems.Count} problem(s) in the LevelPack:\n\n" + string.Join("\n", problems),
                    "OK");
                return;
            }

            string json = ToJson(pack);

            Directory.CreateDirectory(Path.GetDirectoryName(FullOutputPath));
            File.WriteAllText(FullOutputPath, json);

            Debug.Log($"Exported {pack.Count} levels to {FullOutputPath}");
        }

        // Every LevelPack in the project. The export and the tests expect exactly 1.
        public static LevelPack[] FindPacks()
        {
            string[] guids = AssetDatabase.FindAssets("t:LevelPack");
            LevelPack[] packs = new LevelPack[guids.Length];

            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                packs[i] = AssetDatabase.LoadAssetAtPath<LevelPack>(path);
            }

            return packs;
        }

        // Every problem in the pack, so the user can fix them all in one round. Empty = OK to export.
        public static List<string> FindProblems(LevelPack pack)
        {
            Dictionary<string, LevelData> seenLevels = new Dictionary<string, LevelData>();
            List<string> problems = new List<string>();

            for (int i = 0; i < pack.LevelDatas.Count; i++)
            {
                LevelData levelData = pack.LevelDatas[i];

                if (levelData == null)
                {
                    problems.Add($"Slot {i} in the pack is empty");
                    continue;           // skip the other checks for this slot
                }

                if (!levelData.HasValidId)
                    problems.Add($"{levelData.name}: id \"{levelData.Id}\" is not valid");
                else if (seenLevels.TryGetValue(levelData.Id, out LevelData firstLevel))
                    problems.Add($"{levelData.name}: id \"{levelData.Id}\" is also used by {firstLevel.name}");
                else
                    seenLevels.Add(levelData.Id, levelData);

                if (!levelData.HasParMoves)
                    problems.Add($"{levelData.name}: not validated yet (no par). Press Validate in the Level Editor");

                try
                {
                    levelData.CreateBoard();
                }
                catch (ArgumentException e)
                {
                    problems.Add($"{levelData.name}: invalid board: {e.Message}");
                }
            }

            return problems;
        }

        // The complete file text. Pure (no disk), so tests can call it.
        // Call FindProblems first: this assumes every level is valid.
        public static string ToJson(LevelPack pack)
        {
            LevelsFile file = LevelsFile.From(pack);

            string json = JsonConvert.SerializeObject(file, Settings);

            return json.Replace("\r\n", "\n") + "\n";
        }
    }
}
