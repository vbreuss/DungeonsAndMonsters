using System.Collections.Generic;

namespace Game.Dungeon.Models
{
    public enum Direction
    {
        North = 0,
        East = 1,
        South = 2,
        West = 3
    }

    public class Door
    {
        public Direction Direction { get; set; }
        public int TargetRoomId { get; set; }
        public int X { get; set; } // Position der Tür im Raum
        public int Y { get; set; }
    }

    public class Room
    {
        public int Id { get; set; }
        public RoomType Type { get; set; }
        public BiomeType Biome { get; set; }
        public List<int> ConnectedRoomIds { get; set; } = new List<int>();
        public List<Trap> Traps { get; set; } = new List<Trap>();
        public TreasureChest? Chest { get; set; }
        // Richtungs-Nachbarn
        public Dictionary<Direction, int> DirectionalNeighbors { get; set; } = new Dictionary<Direction, int>();
        public List<object> Monsters { get; set; } = new(); // Platz für Monster
        // --- NEU: Raumgröße ---
        public int Width { get; set; }
        public int Height { get; set; }
        // --- Türen ---
        public List<Door> Doors { get; set; } = new List<Door>();
    }
}
