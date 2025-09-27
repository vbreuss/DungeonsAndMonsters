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

public class DungeonModel
{
    public int Seed { get; set; }
    public BiomeType Biome { get; set; }
    public List<Room> Rooms { get; set; } = new();
}