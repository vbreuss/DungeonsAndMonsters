using Game.Character;
using Xunit;

namespace Game.Character.Tests
{
    public class KriegerTests
    {
        [Fact]
        public void NeuerKrieger_HatStartwerte()
        {
            var krieger = new Krieger();
            Assert.Equal(1, krieger.Level);
            Assert.Equal(100, krieger.Lebenspunkte);
            Assert.Equal(10, krieger.Angriff);
            Assert.Equal(5, krieger.Verteidigung);
            Assert.Equal(0, krieger.Erfahrung);
        }

        [Fact]
        public void FuegeErfahrungHinzu_LevelUp_SteigertAttribute()
        {
            var krieger = new Krieger();
            krieger.FuegeErfahrungHinzu(100); // Level up
            Assert.Equal(2, krieger.Level);
            Assert.Equal(110, krieger.Lebenspunkte);
            Assert.Equal(12, krieger.Angriff);
            Assert.Equal(7, krieger.Verteidigung);
            Assert.Equal(0, krieger.Erfahrung);
        }

        [Fact]
        public void FuegeErfahrungHinzu_MehrfachesLevelUp()
        {
            var krieger = new Krieger();
            krieger.FuegeErfahrungHinzu(250); // 2 Level-Ups, 50 Rest
            Assert.Equal(3, krieger.Level);
            Assert.Equal(120, krieger.Lebenspunkte);
            Assert.Equal(14, krieger.Angriff);
            Assert.Equal(9, krieger.Verteidigung);
            Assert.Equal(50, krieger.Erfahrung);
        }

        [Fact]
        public void FuegeErfahrungHinzu_Negativ_WirftException()
        {
            var krieger = new Krieger();
            Assert.Throws<System.ArgumentException>(() => krieger.FuegeErfahrungHinzu(-10));
        }

        [Fact]
        public void StatusAnzeigen_GibtKorrekteWerteZurueck()
        {
            var krieger = new Krieger();
            var status = krieger.StatusAnzeigen();
            Assert.Contains("Level: 1", status);
            Assert.Contains("Lebenspunkte: 100", status);
            Assert.Contains("Angriff: 10", status);
            Assert.Contains("Verteidigung: 5", status);
            Assert.Contains("Erfahrung: 0", status);
        }
    }
}
