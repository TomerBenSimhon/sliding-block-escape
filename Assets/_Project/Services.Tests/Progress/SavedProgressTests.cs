using System;
using System.IO;
using NUnit.Framework;
using SlidingBlock.Core;

namespace SlidingBlock.Services.Tests
{
    public sealed class SavedProgressTests
    {
        private string _folder;
        private string _filePath;

        // Every test gets its own empty folder, so no test sees another test's file.
        [SetUp]
        public void CreateFolder()
        {
            _folder = Path.Combine(Path.GetTempPath(), "SavedProgressTests-" + Guid.NewGuid());
            Directory.CreateDirectory(_folder);
            _filePath = Path.Combine(_folder, "progress.json");
        }

        // Runs after every test, even a failed one.
        [TearDown]
        public void DeleteFolder()
        {
            Directory.Delete(_folder, true);
        }

        private SavedProgress NewSavedProgress()
        {
            return new SavedProgress(new PlayerProgress(), new FileProgressStore(_filePath));
        }

        // Reads the real file with a second store, so the test sees what is on disk, not the object in memory.
        private PlayerProgress LoadFromDisk()
        {
            FileProgressStore store = new FileProgressStore(_filePath);
            Assert.IsTrue(store.TryLoad(out PlayerProgress progress), "Expected a saved file, but there is none.");
            return progress;
        }

        // --- Constructor ---

        [Test]
        public void Constructor_NullProgress_Throws()
        {
            FileProgressStore store = new FileProgressStore(_filePath);

            Assert.Throws<ArgumentNullException>(() => new SavedProgress(null, store));
        }

        [Test]
        public void Constructor_NullStore_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new SavedProgress(new PlayerProgress(), null));
        }

        [Test]
        public void Constructor_DoesNotWrite()
        {
            NewSavedProgress();

            Assert.IsFalse(File.Exists(_filePath));
        }

        // --- RecordSolve ---

        [Test]
        public void RecordSolve_FirstSolve_IsSaved()
        {
            SavedProgress savedProgress = NewSavedProgress();

            bool isNewBest = savedProgress.RecordSolve("level-01", 5);

            Assert.IsTrue(isNewBest);
            Assert.AreEqual(5, LoadFromDisk().BestMoves["level-01"]);
        }

        [Test]
        public void RecordSolve_NotBetter_KeepsTheSavedBest()
        {
            SavedProgress savedProgress = NewSavedProgress();
            savedProgress.RecordSolve("level-01", 5);

            bool isNewBest = savedProgress.RecordSolve("level-01", 7);

            Assert.IsFalse(isNewBest);
            Assert.AreEqual(5, LoadFromDisk().BestMoves["level-01"]);
        }

        // Deleting the file after the first save makes "nothing was written" visible.
        [Test]
        public void RecordSolve_NotBetter_DoesNotWrite()
        {
            SavedProgress savedProgress = NewSavedProgress();
            savedProgress.RecordSolve("level-01", 5);
            File.Delete(_filePath);

            savedProgress.RecordSolve("level-01", 7);

            Assert.IsFalse(File.Exists(_filePath));
        }

        [Test]
        public void RecordSolve_UpdatesBestMoves()
        {
            SavedProgress savedProgress = NewSavedProgress();

            savedProgress.RecordSolve("level-01", 5);

            Assert.AreEqual(5, savedProgress.BestMoves["level-01"]);
        }

        [Test]
        public void RecordSolve_InvalidId_ThrowsAndDoesNotWrite()
        {
            SavedProgress savedProgress = NewSavedProgress();

            Assert.Throws<ArgumentException>(() => savedProgress.RecordSolve("Nope!", 5));
            Assert.IsFalse(File.Exists(_filePath));
        }

        // --- SetCurrentLevel ---

        [Test]
        public void SetCurrentLevel_IsSaved()
        {
            SavedProgress savedProgress = NewSavedProgress();

            savedProgress.SetCurrentLevel("level-03");

            Assert.AreEqual("level-03", savedProgress.CurrentLevelId);
            Assert.AreEqual("level-03", LoadFromDisk().CurrentLevelId);
        }

        // PlayerProgress throws before Save runs. If the two lines were swapped, a file would be written.
        [Test]
        public void SetCurrentLevel_InvalidId_ThrowsAndDoesNotWrite()
        {
            SavedProgress savedProgress = NewSavedProgress();

            Assert.Throws<ArgumentException>(() => savedProgress.SetCurrentLevel("Nope!"));
            Assert.IsFalse(File.Exists(_filePath));
        }

        [Test]
        public void SetCurrentLevel_ThenRecordSolve_KeepsBoth()
        {
            SavedProgress savedProgress = NewSavedProgress();

            savedProgress.SetCurrentLevel("level-02");
            savedProgress.RecordSolve("level-01", 4);

            PlayerProgress onDisk = LoadFromDisk();
            Assert.AreEqual("level-02", onDisk.CurrentLevelId);
            Assert.AreEqual(4, onDisk.BestMoves["level-01"]);
        }
    }
}
