namespace SlidingBlock.Core.Tests
{
    // Shared builders for test boards, used by BoardTests, BoardStateCodecTests and later the solver tests.
    internal static class TestBoards
    {
        // Short way to build a block: B(id, x, y, length, axis, isTarget)
        public static Block B(int id, int x, int y, int length, Axis axis, bool isTarget = false)
        {
            return new Block(id, new GridPos(x, y), length, axis, isTarget);
        }

        // The example board from the diagram
        public static Block[] ExampleBlocks()
        {
            return new[]
            {
                B(0, 0, 2, 2, Axis.Horizontal, isTarget: true),
                B(1, 2, 1, 3, Axis.Vertical),
                B(2, 3, 4, 2, Axis.Horizontal),
            };
        }

        public static Board ExampleBoard() => new Board(6, 6, ExampleBlocks());

        // The real Level 01. Block 1 stands in the target's row; moving it down 1 frees the way.
        //
        // y=2  0 0 1 . . .  → exit
        // y=1  . . 1 . . .
        // y=0  . . . . . .
        //      x=0 1 2 3 4 5
        public static Board Level01()
        {
            return new Board(6, 6, new[]
            {
                B(0, 0, 2, 2, Axis.Horizontal, isTarget: true),
                B(1, 2, 1, 2, Axis.Vertical),
            });
        }
    }
}
