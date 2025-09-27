using System;
using Game.Character;
using Game.Data;
using Game.Inventory;
using Xunit;

namespace Game.Core.Tests
{
    public class PlayerSaveServiceTests
    {
        [Fact]
        public void SaveAndLoadPlayer_WorksWithSimpleKrieger()
        {
            var krieger = new Krieger(50) { Name = "Testheld" };
            krieger.FuegeErfahrungHinzu(150); // Level-Up
            krieger.Inventar.Hinzufuegen(new Waffe("Schwert", 10, 2));
            krieger.Ausruestung.WaffeAnlegen(new Waffe("Axt", 15, 3));
            PlayerSaveService.SavePlayer(krieger);

            var loaded = PlayerSaveService.LoadPlayer();
            Assert.NotNull(loaded);
            Assert.Equal("Testheld", loaded.Name);
            Assert.True(loaded.Level >= 2);
            Assert.NotNull(loaded.Inventar);
            Assert.NotEmpty(loaded.Inventar.Items);
            Assert.NotNull(loaded.Ausruestung.AusgeruesteteWaffe);
            Assert.Equal("Axt", loaded.Ausruestung.AusgeruesteteWaffe.Name);
        }
    }
}
