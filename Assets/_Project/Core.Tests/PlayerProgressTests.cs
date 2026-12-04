using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace SlidingBlock.Core.Tests
{
    public sealed class PlayerProgressTests
    {
        // --- New player ---

        [Test]
        public void New_IsEmpty()
        {
            PlayerProgress progress = new PlayerProgress();

            Assert.AreEqual(PlayerProgress.CurrentVersion, progress.Version);
            Assert.AreEqual("", progress.CurrentLevelId);
            Assert.IsEmpty(progress.BestMoves);
        }

        // --- RecordSolve ---

        [Test]
        public void RecordSolve_FirstSolve_IsNewBest()
        {
            PlayerProgress progress = new PlayerProgress();

            bool isNewBest = progress.RecordSolve("level-01", 5);

            Assert.IsTrue(isNewBest);
            Assert.AreEqual(5, progress.BestMoves["level-01"]);
        }

        [Test]
        public void RecordSolve_Better_IsNewBest()
        {
            PlayerProgress progress = new PlayerProgress();
            progress.RecordSolve("level-01", 5);

            bool isNewBest = progress.RecordSolve("level-01", 3);

            Assert.IsTrue(isNewBest);
            Assert.AreEqual(3, progress.BestMoves["level-01"]);
        }

        [Test]
        public void RecordSolve_Worse_KeepsOldBest()
        {
            PlayerProgress progress = new PlayerProgress();
            progress.RecordSolve("level-01", 5);

            bool isNewBest = progress.RecordSolve("level-01", 7);

            Assert.IsFalse(isNewBest);
            Assert.AreEqual(5, progress.BestMoves["level-01"]);
        }

        [Test]
        public void RecordSolve_Tie_IsNotNewBest()
        {
            PlayerProgress progress = new PlayerProgress();
            progress.RecordSolve("level-01", 5);

            bool isNewBest = progress.RecordSolve("level-01", 5);

            Assert.IsFalse(isNewBest);
            Assert.AreEqual(5, progress.BestMoves["level-01"]);
        }

        [Test]
        public void RecordSolve_OtherLevel_DoesNotChangeTheFirst()
        {
            PlayerProgress progress = new PlayerProgress();
            progress.RecordSolve("level-01", 5);

            progress.RecordSolve("level-02", 3);

            Assert.AreEqual(5, progress.BestMoves["level-01"]);
            Assert.AreEqual(2, progress.BestMoves.Count);
        }

        [Test]
        public void RecordSolve_InvalidId_Throws()
        {
            PlayerProgress progress = new PlayerProgress();

            Assert.Throws<ArgumentException>(() => progress.RecordSolve("Bad Id", 5));
        }

        [Test]
        public void RecordSolve_ZeroMoves_Throws()
        {
            PlayerProgress progress = new PlayerProgress();

            Assert.Throws<ArgumentOutOfRangeException>(() => progress.RecordSolve("level-01", 0));
        }

        // --- SetCurrentLevel ---

        [Test]
        public void SetCurrentLevel_ValidId_IsStored()
        {
            PlayerProgress progress = new PlayerProgress();

            progress.SetCurrentLevel("level-03");

            Assert.AreEqual("level-03", progress.CurrentLevelId);
        }

        [Test]
        public void SetCurrentLevel_InvalidId_Throws()
        {
            PlayerProgress progress = new PlayerProgress();

            Assert.Throws<ArgumentException>(() => progress.SetCurrentLevel("Nope!"));
        }

        // "" is allowed only when loading (a new player), never as a level the game sets.
        [Test]
        public void SetCurrentLevel_Empty_Throws()
        {
            PlayerProgress progress = new PlayerProgress();

            Assert.Throws<ArgumentException>(() => progress.SetCurrentLevel(""));
        }

        // --- Loading a saved progress ---

        [Test]
        public void Load_KeepsTheValues()
        {
            Dictionary<string, int> saved = new Dictionary<string, int> { ["level-01"] = 4, ["level-02"] = 6 };

            PlayerProgress progress = new PlayerProgress(1, "level-03", saved);

            Assert.AreEqual(1, progress.Version);
            Assert.AreEqual("level-03", progress.CurrentLevelId);
            CollectionAssert.AreEquivalent(saved, progress.BestMoves);
        }

        [Test]
        public void Load_EmptyCurrentLevel_IsAllowed()
        {
            Dictionary<string, int> saved = new Dictionary<string, int> { ["level-01"] = 4 };

            PlayerProgress progress = new PlayerProgress(1, "", saved);

            Assert.AreEqual("", progress.CurrentLevelId);
        }

        // The caller's dictionary changes after loading; the progress must not change with it.
        [Test]
        public void Load_CopiesTheDictionary()
        {
            Dictionary<string, int> saved = new Dictionary<string, int> { ["level-01"] = 4 };
            PlayerProgress progress = new PlayerProgress(1, "", saved);

            saved.Add("level-09", 2);

            Assert.IsFalse(progress.BestMoves.ContainsKey("level-09"));
        }

        [Test]
        public void Load_VersionZero_Throws()
        {
            Dictionary<string, int> saved = new Dictionary<string, int>();

            Assert.Throws<ArgumentOutOfRangeException>(() => new PlayerProgress(0, "", saved));
        }

        [Test]
        public void Load_InvalidCurrentLevel_Throws()
        {
            Dictionary<string, int> saved = new Dictionary<string, int>();

            Assert.Throws<ArgumentException>(() => new PlayerProgress(1, "Nope!", saved));
        }

        [Test]
        public void Load_InvalidKey_Throws()
        {
            Dictionary<string, int> saved = new Dictionary<string, int> { ["Nope!"] = 4 };

            Assert.Throws<ArgumentException>(() => new PlayerProgress(1, "", saved));
        }

        [Test]
        public void Load_ZeroBestMoves_Throws()
        {
            Dictionary<string, int> saved = new Dictionary<string, int> { ["level-01"] = 0 };

            Assert.Throws<ArgumentOutOfRangeException>(() => new PlayerProgress(1, "", saved));
        }

        [Test]
        public void Load_NullDictionary_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new PlayerProgress(1, "", null));
        }
    }
}
