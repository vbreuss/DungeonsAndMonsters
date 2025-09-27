using System;

namespace Game.Monster
{
    public class Goblin : MonsterBase
    {
        public Goblin((int X, int Y) position) : base("Goblin", 20, 7, 2)
        {
            Position = position;
        }
        public override void PerformAction()
        {
            // Simple random movement or attack logic
        }
    }

    public class Skeleton : MonsterBase
    {
        public Skeleton((int X, int Y) position) : base("Skelett", 15, 8, 1)
        {
            Position = position;
        }
        public override void PerformAction()
        {
            // Simple random movement or attack logic
        }
    }

    public class Orc : MonsterBase
    {
        public Orc((int X, int Y) position) : base("Ork", 30, 10, 4)
        {
            Position = position;
        }
        public override void PerformAction()
        {
            // Simple random movement or attack logic
        }
    }
}
