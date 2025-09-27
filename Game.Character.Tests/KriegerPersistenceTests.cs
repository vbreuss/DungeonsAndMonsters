using System.Text.Json;
using Game.Character;
using Xunit;

namespace Game.Character.Tests
{
    public class KriegerPersistenceTests
    {
        [Fact]
        public void Krieger_Serialize_And_Deserialize_Works()
        {
            var original = new Krieger(100)
            {
                Name = "Testheld",
                Erfahrung = 42,
                Level = 3,
                Lebenspunkte = 123,
                Angriff = 17,
                Verteidigung = 8
            };
            var json = JsonSerializer.Serialize(original);
            var copy = JsonSerializer.Deserialize<Krieger>(json);
            Assert.NotNull(copy);
            Assert.Equal(original.Name, copy.Name);
            Assert.Equal(original.Erfahrung, copy.Erfahrung);
            Assert.Equal(original.Level, copy.Level);
            Assert.Equal(original.Lebenspunkte, copy.Lebenspunkte);
            Assert.Equal(original.Angriff, copy.Angriff);
            Assert.Equal(original.Verteidigung, copy.Verteidigung);
        }
    }
}
