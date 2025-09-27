using System;
using Xunit;
using Game.Core;

namespace Game.Core.Tests
{

    public class EventBusTests
    {
        private class TestEvent { public string Message { get; set; } }
        private class TestListener : IEventListener<TestEvent>
        {
            public TestEvent ReceivedEvent { get; private set; }
            public void OnEvent(TestEvent evt) => ReceivedEvent = evt;
        }

        [Fact]
        public void EventBus_PublishesEventToSubscriber()
        {
            var listener = new TestListener();
            EventBus.Instance.Subscribe(listener);
            var evt = new TestEvent { Message = "Hello" };
            EventBus.Instance.Publish(evt);
            Assert.Equal("Hello", listener.ReceivedEvent.Message);
            EventBus.Instance.Unsubscribe(listener);
        }

        [Fact]
        public void EventBus_Unsubscribe_RemovesListener()
        {
            var listener = new TestListener();
            EventBus.Instance.Subscribe(listener);
            EventBus.Instance.Unsubscribe(listener);
            var evt = new TestEvent { Message = "ShouldNotReceive" };
            EventBus.Instance.Publish(evt);
            Assert.Null(listener.ReceivedEvent);
        }
    }
}
