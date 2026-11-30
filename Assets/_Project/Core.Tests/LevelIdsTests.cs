using NUnit.Framework;

namespace SlidingBlock.Core.Tests
{
    public class LevelIdsTests
    {
        [TestCase("level-01")]
        [TestCase("a")]                // the shortest id: 1 character
        [TestCase("7")]                // digits alone are fine
        [TestCase("daily-2026-11-30")] // several single dashes
        public void IsValid_ValidId_ReturnsTrue(string id)
        {
            Assert.IsTrue(LevelIds.IsValid(id));
        }

        [Test]
        public void IsValid_IdOfMaxLength_ReturnsTrue()
        {
            string id = new string('a', LevelIds.MaxLength);

            Assert.IsTrue(LevelIds.IsValid(id));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("Level-01")]  // uppercase
        [TestCase("level_01")]  // '_' isn't allowed
        [TestCase("level 01")]  // a space
        [TestCase("level-0!")]  // a symbol
        [TestCase("lével")]     // 'é' is a lowercase letter, but not a-z
        [TestCase("שלב-1")]     // Hebrew letters
        [TestCase("-level")]    // a dash at the start
        [TestCase("level-")]    // a dash at the end
        [TestCase("-")]         // only a dash
        [TestCase("level--01")] // a double dash
        public void IsValid_InvalidId_ReturnsFalse(string id)
        {
            Assert.IsFalse(LevelIds.IsValid(id));
        }

        [Test]
        public void IsValid_IdLongerThanMaxLength_ReturnsFalse()
        {
            string id = new string('a', LevelIds.MaxLength + 1);

            Assert.IsFalse(LevelIds.IsValid(id));
        }
    }
}
