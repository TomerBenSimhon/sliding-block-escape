using System;
using Newtonsoft.Json;
using NUnit.Framework;
using SlidingBlock.Core;

namespace SlidingBlock.Services.Tests
{
    public sealed class PlayerProgressJsonTests
    {
        private const string NewPlayerJson = "{\"version\":1,\"currentLevelId\":\"\",\"bestMoves\":{}}";
        private const string SomeProgressJson =
            "{\"version\":1,\"currentLevelId\":\"level-03\",\"bestMoves\":{\"level-01\":2,\"level-02\":3}}";

        // The progress that SomeProgressJson describes.
        private static PlayerProgress SomeProgress()
        {
            PlayerProgress progress = new PlayerProgress();
            progress.SetCurrentLevel("level-03");
            progress.RecordSolve("level-01", 2);
            progress.RecordSolve("level-02", 3);
            return progress;
        }

        // --- ToJson ---

        [Test]
        public void ToJson_NewPlayer_WritesExactString()
        {
            PlayerProgress progress = new PlayerProgress();

            string json = PlayerProgressJson.ToJson(progress);

            Assert.AreEqual(NewPlayerJson, json);
        }

        [Test]
        public void ToJson_SomeProgress_WritesExactString()
        {
            PlayerProgress progress = SomeProgress();

            string json = PlayerProgressJson.ToJson(progress);

            Assert.AreEqual(SomeProgressJson, json);
        }

        [Test]
        public void ToJson_Null_Throws()
        {
            ArgumentNullException exception =
                Assert.Throws<ArgumentNullException>(() => PlayerProgressJson.ToJson(null));

            Assert.AreEqual("progress", exception.ParamName);
        }

        // --- FromJson ---

        [Test]
        public void FromJson_SomeProgress_ReadsEveryField()
        {
            PlayerProgress progress = PlayerProgressJson.FromJson(SomeProgressJson);

            Assert.AreEqual(1, progress.Version);
            Assert.AreEqual("level-03", progress.CurrentLevelId);
            Assert.AreEqual(2, progress.BestMoves.Count);
            Assert.AreEqual(2, progress.BestMoves["level-01"]);
            Assert.AreEqual(3, progress.BestMoves["level-02"]);
        }

        [Test]
        public void FromJson_Null_Throws()
        {
            ArgumentNullException exception =
                Assert.Throws<ArgumentNullException>(() => PlayerProgressJson.FromJson(null));

            // Newtonsoft also throws ArgumentNullException for null (its parameter is "value"),
            // so the name is what proves our own guard ran.
            Assert.AreEqual("json", exception.ParamName);
        }

        [TestCase("")]
        [TestCase("null")]
        public void FromJson_Empty_ThrowsJsonException(string json)
        {
            Assert.Throws<JsonException>(() => PlayerProgressJson.FromJson(json));
        }

        [TestCase("{\"version\":1,\"curr")]
        [TestCase("{\"version\":\"one\",\"currentLevelId\":\"\",\"bestMoves\":{}}")]
        public void FromJson_BrokenJson_ThrowsJsonException(string json)
        {
            Assert.Catch<JsonException>(() => PlayerProgressJson.FromJson(json));
        }

        [Test]
        public void FromJson_NewerVersion_ThrowsNotSupported()
        {
            string json = "{\"version\":2,\"currentLevelId\":\"\",\"bestMoves\":{}}";

            Assert.Throws<NotSupportedException>(() => PlayerProgressJson.FromJson(json));
        }

        [Test]
        public void FromJson_InvalidLevelId_ThrowsJsonException()
        {
            string json = "{\"version\":1,\"currentLevelId\":\"\",\"bestMoves\":{\"Level 1\":2}}";

            JsonException exception = Assert.Throws<JsonException>(() => PlayerProgressJson.FromJson(json));

            // The PlayerProgress constructor's reason is kept inside.
            Assert.IsInstanceOf<ArgumentException>(exception.InnerException);
        }

        [Test]
        public void FromJson_MissingBestMoves_ThrowsJsonException()
        {
            string json = "{\"version\":1,\"currentLevelId\":\"\"}";

            JsonException exception = Assert.Throws<JsonException>(() => PlayerProgressJson.FromJson(json));

            Assert.IsInstanceOf<ArgumentNullException>(exception.InnerException);
        }

        // --- Round trip ---

        [Test]
        public void RoundTrip_NewPlayer_KeepsEverything()
        {
            PlayerProgress original = new PlayerProgress();

            PlayerProgress loaded = PlayerProgressJson.FromJson(PlayerProgressJson.ToJson(original));

            Assert.AreEqual(original.Version, loaded.Version);
            Assert.AreEqual(original.CurrentLevelId, loaded.CurrentLevelId);
            Assert.IsEmpty(loaded.BestMoves);
        }

        [Test]
        public void RoundTrip_SomeProgress_KeepsEverything()
        {
            PlayerProgress original = SomeProgress();

            PlayerProgress loaded = PlayerProgressJson.FromJson(PlayerProgressJson.ToJson(original));

            Assert.AreEqual(original.Version, loaded.Version);
            Assert.AreEqual(original.CurrentLevelId, loaded.CurrentLevelId);
            CollectionAssert.AreEquivalent(original.BestMoves, loaded.BestMoves);
        }
    }
}
