namespace Game.Core
{
    public class PlayerPosition
    {
        public int RoomId { get; set; }
        public int X { get; set; }
        public int Y { get; set; }

        public PlayerPosition(int roomId, int x, int y)
        {
            RoomId = roomId;
            X = x;
            Y = y;
        }
    }
}
