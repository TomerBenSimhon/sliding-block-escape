using System;

namespace SlidingBlock.Core
{
    public readonly struct ReplayResult : IEquatable<ReplayResult>
    {
        public ReplayStatus Status { get; }
        public int MoveCount { get; }
        public int FailedIndex { get; }
        public bool IsSolved => Status == ReplayStatus.Solved;

        private ReplayResult(ReplayStatus status, int moveCount, int failedIndex)
        {
            Status = status;
            MoveCount = moveCount;
            FailedIndex = failedIndex;
        }

        public static ReplayResult Solved(int moveCount)
        {
            return new ReplayResult(ReplayStatus.Solved, moveCount, -1);
        }

        public static ReplayResult NotSolved(int moveCount)
        {
            return new ReplayResult(ReplayStatus.NotSolved, moveCount, -1);
        }

        public static ReplayResult Illegal(int failedIndex)
        {
            return new ReplayResult(ReplayStatus.IllegalMove, failedIndex, failedIndex);
        }

        public static ReplayResult MovesAfterSolved(int failedIndex)
        {
            return new ReplayResult(ReplayStatus.MovesAfterSolved, failedIndex, failedIndex);
        }

        public bool Equals(ReplayResult other)
        {
            return Status == other.Status && MoveCount == other.MoveCount && FailedIndex == other.FailedIndex;
        }

        public override bool Equals(object obj)
        {
            return obj is ReplayResult result && Equals(result);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Status, MoveCount, FailedIndex);
        }

        public static bool operator ==(ReplayResult a, ReplayResult b) => a.Equals(b);
        public static bool operator !=(ReplayResult a, ReplayResult b) => !a.Equals(b);

        public override string ToString()
        {
            return Status switch
            {
                ReplayStatus.None => "No result",
                ReplayStatus.Solved => $"Solved in {MoveCount} moves",
                ReplayStatus.NotSolved => $"Not solved after {MoveCount} moves",
                ReplayStatus.IllegalMove => $"Illegal move at {FailedIndex}",
                ReplayStatus.MovesAfterSolved => $"Moves after solved, from index {FailedIndex}",
                _ => throw new ArgumentOutOfRangeException(nameof(Status), Status, "Unknown replay status")
            };
        }
    }
}
