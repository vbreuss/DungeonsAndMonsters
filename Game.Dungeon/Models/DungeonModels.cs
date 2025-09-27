namespace Game.Dungeon.Models;

public enum BiomeType
{
    Cave,
    Ruins,
    Lava,
    Ice,
    Jungle
}

public enum RoomType
{
    Start,
    Boss,
    Treasure,
    Trap,
    Standard
}

public enum TrapType
{
    Pitfall,
    Arrow,
    PoisonGas,
    SlipperyFloor,
    Fire
}

public class Trap
{
    public TrapType Type { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class TreasureChest
{
    public string Loot { get; set; } = string.Empty;
}

public class Room
{
    public int Id { get; set; }
    public RoomType Type { get; set; }
    public BiomeType Biome { get; set; }
    public List<Trap> Traps { get; set; } = new();
    public TreasureChest? Chest { get; set; }
    public List<int> ConnectedRoomIds { get; set; } = new();
    public List<object> Monsters { get; set; } = new(); // Platz für Monster
}

public class DungeonModel
{
    public int Seed { get; set; }
    public BiomeType Biome { get; set; }
    public List<Room> Rooms { get; set; } = new();
}