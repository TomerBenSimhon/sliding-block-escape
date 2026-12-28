using System;
using System.Collections.Generic;
using NUnit.Framework;
using SlidingBlock.Core;

namespace SlidingBlock.Services.Tests
{
    public sealed class SolutionProtocolTests
    {
        // --- ToJson ---

        [Test]
        public void ToJson_TwoMoves_WritesServerFormat()
        {
            List<Move> moves = new List<Move> { new Move(1, -1), new Move(0, 4) };

            string json = SolutionProtocol.ToJson(moves);

            Assert.AreEqual("{\"moves\":[{\"blockId\":1,\"distance\":-1},{\"blockId\":0,\"distance\":4}]}", json);
        }

        [Test]
        public void ToJson_NoMoves_WritesEmptyList()
        {
            string json = SolutionProtocol.ToJson(new List<Move>());

            Assert.AreEqual("{\"moves\":[]}", json);
        }

        [Test]
        public void ToJson_Null_Throws()
        {
            ArgumentNullException exception =
                Assert.Throws<ArgumentNullException>(() => SolutionProtocol.ToJson(null));

            Assert.AreEqual("moves", exception.ParamName);
        }

        // --- ReadStatus ---

        // 0 means that no answer came back, for example because there is no internet.
        [TestCase(200, VerificationStatus.Verified)]
        [TestCase(422, VerificationStatus.Rejected)]
        [TestCase(0, VerificationStatus.Unavailable)]
        [TestCase(400, VerificationStatus.Unavailable)]
        [TestCase(404, VerificationStatus.Unavailable)]
        [TestCase(429, VerificationStatus.Unavailable)]
        [TestCase(500, VerificationStatus.Unavailable)]
        [TestCase(503, VerificationStatus.Unavailable)]
        public void ReadStatus_ReturnsStatus(long httpCode, VerificationStatus expected)
        {
            VerificationStatus status = SolutionProtocol.ReadStatus(httpCode);

            Assert.AreEqual(expected, status);
        }
    }
}
