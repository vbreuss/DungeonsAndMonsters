using System;

namespace Game.Core
{
    // Basisklasse für alle Spielobjekte
    public abstract class GameObject
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Name { get; set; }
    }
}