using System;

namespace Game.Monster
{
    public abstract class MonsterBase
    {
        public string Name { get; protected set; }
        public int Health { get; protected set; }
        public int Attack { get; protected set; }
        public int Defense { get; protected set; }
        public (int X, int Y) Position { get; set; }

        protected MonsterBase(string name, int health, int attack, int defense)
        {
            Name = name;
            Health = health;
            Attack = attack;
            Defense = defense;
        }

        public abstract void PerformAction(); // For simple AI
        public virtual void Move(int dx, int dy)
        {
            Position = (Position.X + dx, Position.Y + dy);
        }
        public virtual void AttackTarget(object target)
        {
            // Placeholder for attack logic
        }
    }
}
