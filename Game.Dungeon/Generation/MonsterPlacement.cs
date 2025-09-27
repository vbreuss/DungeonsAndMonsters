using System;
using System.Collections.Generic;
using Game.Dungeon.Models;
using Game.Monster;

namespace Game.Dungeon.Generation
{
    public static class MonsterPlacement
    {
        private static readonly Random _random = new();

        public static void PlaceMonsters(DungeonModel dungeon, int monstersPerRoom = 1)
        {
            foreach (var room in dungeon.Rooms)
            {
                if (room.Type == RoomType.Start) continue; // Keine Monster im Start-Raum
                for (int i = 0; i < monstersPerRoom; i++)
                {
                    var monster = CreateRandomMonster();
                    room.Monsters.Add(monster);
                }
            }
        }

        private static MonsterBase CreateRandomMonster()
        {
            int type = _random.Next(3);
            (int x, int y) = (_random.Next(0, 10), _random.Next(0, 10)); // Beispiel-Position
            return type switch
            {
                0 => new Goblin((x, y)),
                1 => new Skeleton((x, y)),
                2 => new Orc((x, y)),
                _ => new Goblin((x, y))
            };
        }
    }
}
