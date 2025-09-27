namespace Game.Combat;

public interface IControllable
{
    void Move(float deltaX, float deltaY);
    void Attack();
    void Dodge();
    void Block();
}
