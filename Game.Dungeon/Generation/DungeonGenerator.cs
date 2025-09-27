using Game.Dungeon.Models;

namespace Game.Dungeon.Generation;

public interface IDungeonGenerator
{
    DungeonModel Generate(int seed, int roomCount = 10, BiomeType? biome = null);
}

public class DungeonGenerator : IDungeonGenerator
{
    private static readonly Random _random = new();
    // Spielergröße als Konstante (kann ggf. angepasst werden)
    private const int PlayerSize = 10;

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
        int trapCount = (int)Math.Round(roomCount * 0.2);
        int treasureCount = (int)Math.Round(roomCount * 0.1);
        int middleRoomCount = roomCount - 2; // ohne Start und Boss
        trapCount = Math.Min(trapCount, middleRoomCount);
        treasureCount = Math.Min(treasureCount, middleRoomCount - trapCount);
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
            // Zufällige Raumgröße (20-50x Spielergröße)
            int width = rand.Next(20 * PlayerSize, 51 * PlayerSize);
            int height = rand.Next(20 * PlayerSize, 51 * PlayerSize);

            var room = new Room
            {
                Id = i,
                Type = roomTypes[i],
                Biome = selectedBiome,
                Width = width,
                Height = height
            };
            if (room.Type == RoomType.Trap)
            {
                room.Traps.Add(GenerateTrap(selectedBiome, rand));
            }
            if (room.Type == RoomType.Treasure)
            {
                room.Chest = GenerateChest(selectedBiome, rand);
            }
            dungeon.Rooms.Add(room);
        }

        // --- Baumstruktur mit Zyklen und Richtungen generieren ---
        // Wir legen ein Gitter an, in dem jeder Raum eine Position (x, y) bekommt.
        var positions = new Dictionary<int, (int x, int y)>();
        var usedPositions = new HashSet<(int x, int y)>();
        var directions = new[] { Direction.North, Direction.East, Direction.South, Direction.West };
        var dirVectors = new[] { (0, -1), (1, 0), (0, 1), (-1, 0) };

        // Start-Raum in die Mitte
        positions[0] = (0, 0);
        usedPositions.Add((0, 0));
        var queue = new Queue<int>();
        queue.Enqueue(0);
        int nextRoomId = 1;
        // 1. Baumstruktur aufbauen
        while (nextRoomId < roomCount)
        {
            if (queue.Count == 0) break;
            int parentId = queue.Dequeue();
            var (px, py) = positions[parentId];
            // Freie Richtungen finden
            var freeDirs = new List<int>();
            for (int d = 0; d < 4; d++)
            {
                var (dx, dy) = dirVectors[d];
                if (!usedPositions.Contains((px + dx, py + dy)))
                    freeDirs.Add(d);
            }
            int childCount = rand.Next(1, Math.Min(5, freeDirs.Count + 1));
            for (int i = 0; i < childCount && nextRoomId < roomCount && freeDirs.Count > 0; i++)
            {
                int dirIdx = freeDirs[rand.Next(freeDirs.Count)];
                freeDirs.Remove(dirIdx);
                var (dx, dy) = dirVectors[dirIdx];
                var childPos = (px + dx, py + dy);
                positions[nextRoomId] = childPos;
                usedPositions.Add(childPos);
                // Nachbarn zuweisen
                dungeon.Rooms[parentId].ConnectedRoomIds.Add(nextRoomId);
                dungeon.Rooms[nextRoomId].ConnectedRoomIds.Add(parentId);
                dungeon.Rooms[parentId].DirectionalNeighbors[(Direction)dirIdx] = nextRoomId;
                dungeon.Rooms[nextRoomId].DirectionalNeighbors[(Direction)((dirIdx + 2) % 4)] = parentId;
                queue.Enqueue(nextRoomId);
                nextRoomId++;
            }
        }
        // 2. Zusätzliche Verbindungen (Zyklen/Kreise):
        int extraEdges = rand.Next(roomCount / 3, roomCount / 2 + 1);
        for (int i = 0; i < extraEdges; i++)
        {
            int a = rand.Next(roomCount);
            int b = rand.Next(roomCount);
            if (a == b) continue;
            var (ax, ay) = positions[a];
            var (bx, by) = positions[b];
            // Nur orthogonale Nachbarn verbinden
            for (int d = 0; d < 4; d++)
            {
                var (dx, dy) = dirVectors[d];
                if (ax + dx == bx && ay + dy == by)
                {
                    if (!dungeon.Rooms[a].ConnectedRoomIds.Contains(b) &&
                        dungeon.Rooms[a].DirectionalNeighbors.Count < 4 &&
                        dungeon.Rooms[b].DirectionalNeighbors.Count < 4)
                    {
                        dungeon.Rooms[a].ConnectedRoomIds.Add(b);
                        dungeon.Rooms[b].ConnectedRoomIds.Add(a);
                        dungeon.Rooms[a].DirectionalNeighbors[(Direction)d] = b;
                        dungeon.Rooms[b].DirectionalNeighbors[(Direction)((d + 2) % 4)] = a;
                    }
                }
            }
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
