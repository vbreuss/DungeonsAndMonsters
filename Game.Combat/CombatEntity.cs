using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Combat;

public class CombatEntity : ICombatEntity, IControllable
{
    public float Health { get; set; }
    public float Speed { get; set; }
    private readonly List<IStatusEffect> _activeEffects = new();

    // Position als Beispiel (kann später durch ein Vector2/3 ersetzt werden)
    public float PositionX { get; private set; }
    public float PositionY { get; private set; }

    // Kollisionsabfrage (Platzhalter, in echter Engine durch externes System ersetzt)
    private bool IsCollision(float newX, float newY)
    {
        // Beispiel: Spielfeldbegrenzung (0 <= x <= 100, 0 <= y <= 100)
        return newX < 0 || newX > 100 || newY < 0 || newY > 100;
    }

    public void Move(float deltaX, float deltaY)
    {
        float newX = PositionX + deltaX * Speed;
        float newY = PositionY + deltaY * Speed;
        if (!IsCollision(newX, newY))
        {
            PositionX = newX;
            PositionY = newY;
            Console.WriteLine($"{GetType().Name} bewegt sich zu ({PositionX}, {PositionY})");
        }
        else
        {
            Console.WriteLine($"{GetType().Name} kann sich nicht bewegen: Kollision erkannt.");
        }
    }

    public void Attack()
    {
        // Beispielhafte Angriffslogik: Schaden zufügen an Ziel in Reichweite
        float attackRange = 2.0f;
        float attackDamage = 10.0f;
        // In echter Engine: Gegner in Reichweite suchen
        Console.WriteLine($"{GetType().Name} greift an und verursacht {attackDamage} Schaden (Reichweite: {attackRange}).");
    }

    public void Dodge()
    {
        // Beispielhafte Ausweichlogik: Kurzzeitige Unverwundbarkeit
        Console.WriteLine($"{GetType().Name} weicht aus und ist für 0.5s unverwundbar.");
        // In echter Engine: Unverwundbarkeits-Status setzen
    }

    public void Block()
    {
        // Beispielhafte Blocklogik: Eingehenden Schaden reduzieren
        Console.WriteLine($"{GetType().Name} blockt und reduziert den nächsten Schaden um 50%.");
        // In echter Engine: Block-Status setzen
    }

    public void ApplyStatusEffect(IStatusEffect effect)
    {
        _activeEffects.Add(effect);
        effect.Apply(this);
        Console.WriteLine($"Status-Effekt '{effect.Name}' angewendet.");
    }

    public void RemoveStatusEffect(string effectName)
    {
        var effect = _activeEffects.FirstOrDefault(e => e.Name == effectName);
        if (effect != null)
        {
            effect.Remove(this);
            _activeEffects.Remove(effect);
            Console.WriteLine($"Status-Effekt '{effect.Name}' entfernt.");
        }
    }
}
