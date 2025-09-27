namespace Game.Combat;

public interface IStatusEffect
{
    string Name { get; }
    float Duration { get; }
    void Apply(ICombatEntity target);
    void Remove(ICombatEntity target);
}
