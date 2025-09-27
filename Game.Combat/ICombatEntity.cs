namespace Game.Combat;

public interface ICombatEntity
{
    float Health { get; set; }
    float Speed { get; set; }
    void ApplyStatusEffect(IStatusEffect effect);
    void RemoveStatusEffect(string effectName);
}
