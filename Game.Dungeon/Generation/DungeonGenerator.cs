using Game.Dungeon.Models;

namespace Game.Dungeon.Generation;

public interface IDungeonGenerator
{
    DungeonModel Generate(int seed, int roomCount = 10, BiomeType? biome = null);
}

public class DungeonGenerator : IDungeonGenerator
{
    private static readonly Random _random = new();

    public DungeonModel Generate(int seed, int roomCount = 10, BiomeType? biome = null)
    {
        var rand = new Random(seed);
        var selectedBiome = biome ?? (BiomeType)rand.Next(Enum.GetValues<BiomeType>().Length);
        var dungeon = new DungeonModel
        {
            Seed = seed,
            Biome = selectedBiome
        };

        // Raumtypen festlegen
        var roomTypes = new List<RoomType> { RoomType.Start, RoomType.Boss };
        roomTypes.AddRange(Enumerable.Repeat(RoomType.Treasure, 2));
        roomTypes.AddRange(Enumerable.Repeat(RoomType.Trap, 2));
        roomTypes.AddRange(Enumerable.Repeat(RoomType.Standard, roomCount - roomTypes.Count));
        roomTypes = roomTypes.OrderBy(_ => rand.Next()).ToList();

        // Räume erzeugen
        for (int i = 0; i < roomCount; i++)
        {
            var room = new Room
            {
                Id = i,
                Type = roomTypes[i],
                Biome = selectedBiome
            };
            // Fallen
            if (room.Type == RoomType.Trap || rand.NextDouble() < 0.2)
            {
                room.Traps.Add(GenerateTrap(selectedBiome, rand));
            }
            // Schatztruhen
            if (room.Type == RoomType.Treasure || (room.Type != RoomType.Start && rand.NextDouble() < 0.15))
            {
                room.Chest = GenerateChest(selectedBiome, rand);
            }
            dungeon.Rooms.Add(room);
        }

        // Räume verbinden (einfacher linearer Graph, kann erweitert werden)
        for (int i = 0; i < roomCount - 1; i++)
        {
            dungeon.Rooms[i].ConnectedRoomIds.Add(i + 1);
            dungeon.Rooms[i + 1].ConnectedRoomIds.Add(i);
        }

        return dungeon;
    }

    private Trap GenerateTrap(BiomeType biome, Random rand)
    {
        TrapType type = biome switch
        {
            BiomeType.Ice => TrapType.SlipperyFloor,
            BiomeType.Lava => TrapType.Fire,
            _ => (TrapType)rand.Next(Enum.GetValues<TrapType>().Length)
        };
        return new Trap
        {
            Type = type,
            Description = $"{type} Falle im {biome}-Biome"
        };
    }

    private TreasureChest GenerateChest(BiomeType biome, Random rand)
    {
        string loot = biome switch
        {
            BiomeType.Ice => "Gefrorene Truhe mit Eisschwert",
            BiomeType.Lava => "Glühende Truhe mit Feuerring",
            _ => "Gold und Items"
        };
        return new TreasureChest { Loot = loot };
    }
}
