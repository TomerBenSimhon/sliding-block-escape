namespace SlidingBlock.Core
{
    public static class LevelIds
    {
        public const int MaxLength = 32;

        public static bool IsValid(string levelId)
        {
            if (string.IsNullOrEmpty(levelId)) return false;
            if (levelId.Length > MaxLength) return false;
            if (levelId.Contains("--")) return false;
            if (levelId.StartsWith('-') || levelId.EndsWith('-')) return false;

            foreach (char c in levelId)
            {
                bool allowed = (c >= '0' && c <= '9') || (c >= 'a' && c <= 'z') || (c == '-');
                if (!allowed) return false;
            }

            return true;
        }
    }
}
