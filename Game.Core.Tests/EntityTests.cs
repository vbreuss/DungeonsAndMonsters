namespace Game.Core.Tests
{
    public class EntityTests
    {
        [Fact]
        public void Entity_Health_CanBeSet()
        {
            var entity = new DummyEntity { Health = 42 };
            Assert.Equal(42, entity.Health);
        }

        private class DummyEntity : Entity { }
    }
}
