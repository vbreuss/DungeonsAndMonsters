using Game.Dungeon.Models;
using Game.Dungeon.Generation;

namespace Game.Dungeon.API;

public static class DungeonApi
{
    private static readonly IDungeonGenerator _generator = new DungeonGenerator();

    public static DungeonModel GenerateDungeon(int seed, int roomCount = 10, BiomeType? biome = null)
        => _generator.Generate(seed, roomCount, biome);
}