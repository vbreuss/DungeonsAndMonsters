namespace Game.Combat;

public interface ICollisionDetector
{
    bool CheckCollision(ICombatEntity entityA, ICombatEntity entityB);
}
