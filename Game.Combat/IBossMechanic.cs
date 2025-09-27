namespace Game.Combat;

public interface IBossMechanic
{
    void Execute(ICombatEntity boss, float time);
}
