using System;
using System.Collections.Generic;

namespace Game.Monster
{
    public interface IMonsterAI
    {
        void Execute(MonsterBase monster, object dungeon, object player);
    }

    public class SimpleMonsterAI : IMonsterAI
    {
        private static readonly Random _random = new();
        public void Execute(MonsterBase monster, object dungeon, object player)
        {
            // Beispiel: Spielerposition extrahieren (angenommen: player hat Position-Eigenschaft)
            (int px, int py) = (0, 0);
            if (player != null)
            {
                var playerType = player.GetType();
                var posProp = playerType.GetProperty("Position");
                if (posProp != null)
                {
                    var pos = posProp.GetValue(player);
                    if (pos is ValueTuple<int, int> tuple)
                    {
                        px = tuple.Item1;
                        py = tuple.Item2;
                    }
                }
            }

            int dist = Math.Abs(monster.Position.X - px) + Math.Abs(monster.Position.Y - py);
            if (dist == 1)
            {
                // Spieler ist benachbart: angreifen
                monster.AttackTarget(player);
                return;
            }

            // Zufällige Bewegung: auch stehen bleiben möglich
            int direction = _random.Next(5); // 0-3: bewegen, 4: stehen bleiben
            (int dx, int dy) = direction switch
            {
                0 => (0, -1), // hoch
                1 => (0, 1),  // runter
                2 => (-1, 0), // links
                3 => (1, 0),  // rechts
                4 => (0, 0),  // stehen bleiben
                _ => (0, 0)
            };
            monster.Move(dx, dy);
        }
    }
}
