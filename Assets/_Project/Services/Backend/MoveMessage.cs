namespace SlidingBlock.Services
{
    public sealed class MoveMessage
    {
        public int BlockId { get; set; }
        public int Distance { get; set; }
    }
}
