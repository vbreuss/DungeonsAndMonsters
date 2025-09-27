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
        // Start- und Bossraum fest an Anfang und Ende
        int trapCount = (int)Math.Round(roomCount * 0.2);
        int treasureCount = (int)Math.Round(roomCount * 0.1);
        int middleRoomCount = roomCount - 2; // ohne Start und Boss
        trapCount = Math.Min(trapCount, middleRoomCount); // nicht mehr Fallen als mittlere Räume
        treasureCount = Math.Min(treasureCount, middleRoomCount - trapCount); // nicht mehr Schätze als Rest
        int standardCount = middleRoomCount - trapCount - treasureCount;

        var middleRoomTypes = new List<RoomType>();
        middleRoomTypes.AddRange(Enumerable.Repeat(RoomType.Trap, trapCount));
        middleRoomTypes.AddRange(Enumerable.Repeat(RoomType.Treasure, treasureCount));
        middleRoomTypes.AddRange(Enumerable.Repeat(RoomType.Standard, standardCount));
        middleRoomTypes = middleRoomTypes.OrderBy(_ => rand.Next()).ToList();

        var roomTypes = new List<RoomType> { RoomType.Start };
        roomTypes.AddRange(middleRoomTypes);
        roomTypes.Add(RoomType.Boss);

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
            if (room.Type == RoomType.Trap)
            {
                room.Traps.Add(GenerateTrap(selectedBiome, rand));
            }
            // Schatztruhen
            if (room.Type == RoomType.Treasure)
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
