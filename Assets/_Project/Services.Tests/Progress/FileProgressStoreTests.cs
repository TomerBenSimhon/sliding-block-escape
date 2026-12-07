using System;
using System.IO;
using Newtonsoft.Json;
using NUnit.Framework;
using SlidingBlock.Core;

namespace SlidingBlock.Services.Tests
{
    public sealed class FileProgressStoreTests
    {
        private string _folder;
        private string _filePath;
        private string _tempFilePath;

        // Every test gets its own empty folder, so no test sees another test's file.
        [SetUp]
        public void CreateFolder()
        {
            _folder = Path.Combine(Path.GetTempPath(), "FileProgressStoreTests-" + Guid.NewGuid());
            Directory.CreateDirectory(_folder);
            _filePath = Path.Combine(_folder, "progress.json");
            _tempFilePath = _filePath + ".tmp";
        }

        // Runs after every test, even a failed one.
        [TearDown]
        public void DeleteFolder()
        {
            Directory.Delete(_folder, true);
        }

        private static PlayerProgress ProgressAt(string levelId)
        {
            PlayerProgress progress = new PlayerProgress();
            progress.SetCurrentLevel(levelId);
            progress.RecordSolve("level-01", 2);
            return progress;
        }

        // --- Constructor ---

        [TestCase(null)]
        [TestCase("")]
        public void Constructor_NullOrEmptyPath_Throws(string filePath)
        {
            ArgumentException exception = Assert.Throws<ArgumentException>(() => new FileProgressStore(filePath));

            Assert.AreEqual("filePath", exception.ParamName);
        }

        // --- TryLoad ---

        [Test]
        public void TryLoad_NoFile_ReturnsFalse()
        {
            FileProgressStore store = new FileProgressStore(_filePath);

            bool loaded = store.TryLoad(out PlayerProgress progress);

            Assert.IsFalse(loaded);
            Assert.IsNull(progress);
        }

        [Test]
        public void TryLoad_BrokenFile_Throws()
        {
            File.WriteAllText(_filePath, "{\"version\":1,\"curr");
            FileProgressStore store = new FileProgressStore(_filePath);

            Assert.Catch<JsonException>(() => store.TryLoad(out _));
        }

        // --- Save ---

        [Test]
        public void Save_Null_Throws()
        {
            FileProgressStore store = new FileProgressStore(_filePath);

            Assert.Throws<ArgumentNullException>(() => store.Save(null));
        }

        [Test]
        public void Save_WritesTheJson()
        {
            FileProgressStore store = new FileProgressStore(_filePath);
            PlayerProgress progress = ProgressAt("level-02");

            store.Save(progress);

            Assert.AreEqual(PlayerProgressJson.ToJson(progress), File.ReadAllText(_filePath));
        }

        [Test]
        public void Save_First_LeavesNoTempFile()
        {
            FileProgressStore store = new FileProgressStore(_filePath);

            store.Save(ProgressAt("level-02"));

            Assert.IsTrue(File.Exists(_filePath));
            Assert.IsFalse(File.Exists(_tempFilePath));
        }

        [Test]
        public void Save_Second_LeavesNoTempFile()
        {
            FileProgressStore store = new FileProgressStore(_filePath);
            store.Save(ProgressAt("level-02"));

            store.Save(ProgressAt("level-03"));

            Assert.IsTrue(File.Exists(_filePath));
            Assert.IsFalse(File.Exists(_tempFilePath));
        }

        // --- Save, then TryLoad ---

        [Test]
        public void SaveThenTryLoad_ReturnsSameProgress()
        {
            FileProgressStore store = new FileProgressStore(_filePath);
            PlayerProgress saved = ProgressAt("level-02");
            store.Save(saved);

            bool loaded = store.TryLoad(out PlayerProgress progress);

            Assert.IsTrue(loaded);
            Assert.AreEqual(saved.Version, progress.Version);
            Assert.AreEqual(saved.CurrentLevelId, progress.CurrentLevelId);
            CollectionAssert.AreEquivalent(saved.BestMoves, progress.BestMoves);
        }

        [Test]
        public void SaveTwiceThenTryLoad_ReturnsTheLatest()
        {
            FileProgressStore store = new FileProgressStore(_filePath);
            store.Save(ProgressAt("level-02"));
            store.Save(ProgressAt("level-03"));

            bool loaded = store.TryLoad(out PlayerProgress progress);

            Assert.IsTrue(loaded);
            Assert.AreEqual("level-03", progress.CurrentLevelId);
        }

        [Test]
        public void SaveThreeTimesThenTryLoad_ReturnsTheLatest()
        {
            FileProgressStore store = new FileProgressStore(_filePath);
            store.Save(ProgressAt("level-02"));
            store.Save(ProgressAt("level-03"));
            store.Save(ProgressAt("level-04"));

            bool loaded = store.TryLoad(out PlayerProgress progress);

            Assert.IsTrue(loaded);
            Assert.AreEqual("level-04", progress.CurrentLevelId);
        }
    }
}
