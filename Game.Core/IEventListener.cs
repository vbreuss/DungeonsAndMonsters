namespace Game.Core
{
    public interface IEventListener<TEvent>
    {
        void OnEvent(TEvent evt);
    }
}