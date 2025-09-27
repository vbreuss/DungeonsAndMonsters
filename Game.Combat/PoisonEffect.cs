namespace Game.Combat;

public class PoisonEffect : IStatusEffect
{
    public string Name => "Poison";
    public float Duration { get; private set; }
    public PoisonEffect(float duration) => Duration = duration;
    public void Apply(ICombatEntity target)
    {
        // Vergiftung anwenden
    }
    public void Remove(ICombatEntity target)
    {
        // Vergiftung entfernen
    }
}
