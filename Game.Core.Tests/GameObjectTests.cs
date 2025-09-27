namespace Game.Core.Tests
{
    public class GameObjectTests
    {
        [Fact]
        public void GameObject_HasUniqueId()
        {
            var obj1 = new DummyGameObject();
            var obj2 = new DummyGameObject();
            Assert.NotEqual(obj1.Id, obj2.Id);
        }

        [Fact]
        public void GameObject_Name_CanBeSet()
        {
            var obj = new DummyGameObject { Name = "TestObject" };
            Assert.Equal("TestObject", obj.Name);
        }

        private class DummyGameObject : GameObject { }
    }
}
