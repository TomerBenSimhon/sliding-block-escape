using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using SlidingBlock.Data;
using SlidingBlock.Editor.Export;

namespace SlidingBlock.Editor.Tests
{
    public sealed class LevelsJsonTests
    {
        [Test]
        public void Project_HasExactlyOneLevelPack()
        {
            LevelPack[] packs = LevelExporter.FindPacks();

            Assert.AreEqual(1, packs.Length,
                $"Expected 1 LevelPack in the project, found {packs.Length}");
        }

        [Test]
        public void LevelPack_HasNoProblems()
        {
            LevelPack pack = LoadThePack();

            List<string> problems = LevelExporter.FindProblems(pack);
            string message = string.Join("\n", problems);

            Assert.IsEmpty(problems, message);
        }

        [Test]
        public void LevelsJson_MatchesTheLevelAssets()
        {
            LevelPack pack = LoadThePack();
            string path = LevelExporter.FullOutputPath;

            Assert.IsTrue(File.Exists(path), "levels.json is missing. Run Sliding Block → Export Levels to JSON.");

            string expected = LevelExporter.ToJson(pack);
            string actual = File.ReadAllText(path);

            Assert.AreEqual(expected, actual, "levels.json is out of date. Run Sliding Block → Export Levels to JSON, then commit the file.");
        }

        private static LevelPack LoadThePack()
        {
            return LevelExporter.FindPacks()[0];
        }
    }
}
