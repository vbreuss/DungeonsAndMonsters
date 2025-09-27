using System;
using System.Collections.Generic;

namespace Game.Core
{
    // Einfaches Event-System (Publish/Subscribe)
    public class EventBus
    {
        private static readonly EventBus _instance = new EventBus();
        public static EventBus Instance => _instance;

        private readonly Dictionary<Type, List<object>> _subscribers = new();

        private EventBus() { }

        public void Subscribe<TEvent>(IEventListener<TEvent> listener)
        {
            var type = typeof(TEvent);
            if (!_subscribers.ContainsKey(type))
                _subscribers[type] = new List<object>();
            _subscribers[type].Add(listener);
        }

        public void Unsubscribe<TEvent>(IEventListener<TEvent> listener)
        {
            var type = typeof(TEvent);
            if (_subscribers.ContainsKey(type))
                _subscribers[type].Remove(listener);
        }

        public void Publish<TEvent>(TEvent evt)
        {
            var type = typeof(TEvent);
            if (_subscribers.ContainsKey(type))
            {
                foreach (var obj in _subscribers[type])
                {
                    if (obj is IEventListener<TEvent> listener)
                        listener.OnEvent(evt);
                }
            }
        }
    }
}