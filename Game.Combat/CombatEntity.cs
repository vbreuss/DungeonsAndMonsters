using System.Collections.Generic;
using System.Linq;

namespace Game.Combat;

public class CombatEntity : ICombatEntity, IControllable
{
    public float Health { get; set; }
    public float Speed { get; set; }
    private readonly List<IStatusEffect> _activeEffects = new();

    public void Move(float deltaX, float deltaY)
    {
        // Bewegungslogik
    }

    public void Attack()
    {
        // Angriffslogik
    }

    public void Dodge()
    {
        // Ausweichlogik
    }

    public void Block()
    {
        // Blocklogik
    }

    public void ApplyStatusEffect(IStatusEffect effect)
    {
        _activeEffects.Add(effect);
        effect.Apply(this);
    }

    public void RemoveStatusEffect(string effectName)
    {
        var effect = _activeEffects.FirstOrDefault(e => e.Name == effectName);
        if (effect != null)
        {
            effect.Remove(this);
            _activeEffects.Remove(effect);
        }
    }
}
