using System;
using Game.Inventory;
using System.Text.Json.Serialization;

namespace Game.Character
{
    /// <summary>
    /// Repräsentiert einen Krieger-Charakter mit Statuswerten, Levelsystem und Attributssteigerung.
    /// </summary>
    public partial class Krieger
    {
        private const double BasisLebenspunkte = 100;
        private const int BasisAngriff = 10;
        private const int BasisVerteidigung = 5;
        private const double ErfahrungProLevel = 100;
        private const double LebenspunkteProLevel = 10;
        private const int AngriffProLevel = 2;
        private const int VerteidigungProLevel = 2;

        [JsonConstructor]
        public Krieger() // Für Deserialisierung und Tests
        {
            Level = 1;
            Lebenspunkte = BasisLebenspunkte;
            Angriff = BasisAngriff;
            Verteidigung = BasisVerteidigung;
            Erfahrung = 0;
            Inventar = new Inventar(50);
            Ausruestung = new Ausruestung();
        }

        /// <summary>
        /// Aktuelle Lebenspunkte des Kriegers.
        /// </summary>
        public double Lebenspunkte { get; set; }

        /// <summary>
        /// Angriffswert des Kriegers.
        /// </summary>
        public int Angriff { get; set; }

        /// <summary>
        /// Verteidigungswert des Kriegers.
        /// </summary>
        public int Verteidigung { get; set; }

        /// <summary>
        /// Aktuelles Level des Kriegers.
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// Aktuelle Erfahrungspunkte des Kriegers.
        /// </summary>
        public double Erfahrung { get; set; }

        public Inventar Inventar { get; set; }
        public Ausruestung Ausruestung { get; set; }

        /// <summary>
        /// Erstellt einen neuen Krieger mit Startwerten.
        /// </summary>
        public Krieger(double inventarMaxGewicht = 50)
        {
            Level = 1;
            Lebenspunkte = BasisLebenspunkte;
            Angriff = BasisAngriff;
            Verteidigung = BasisVerteidigung;
            Erfahrung = 0;
            Inventar = new Inventar(inventarMaxGewicht);
            Ausruestung = new Ausruestung();
        }

        /// <summary>
        /// Fügt dem Krieger Erfahrungspunkte hinzu und prüft auf Levelaufstieg.
        /// </summary>
        /// <param name="punkte">Die hinzuzufügenden Erfahrungspunkte.</param>
        public void FuegeErfahrungHinzu(double punkte)
        {
            if (punkte < 0) throw new ArgumentException("Erfahrungspunkte müssen positiv sein.");
            Erfahrung += punkte;
            while (Erfahrung >= ErfahrungProLevel)
            {
                Erfahrung -= ErfahrungProLevel;
                SteigeLevelAuf();
            }
        }

        /// <summary>
        /// Führt einen Levelaufstieg durch und steigert die Attribute.
        /// </summary>
        private void SteigeLevelAuf()
        {
            Level++;
            Lebenspunkte += LebenspunkteProLevel;
            Angriff += AngriffProLevel;
            Verteidigung += VerteidigungProLevel;
        }

        /// <summary>
        /// Gibt eine Zeichenkette mit den aktuellen Statuswerten zurück.
        /// </summary>
        public string StatusAnzeigen()
        {
            return $"Level: {Level}, Lebenspunkte: {Lebenspunkte}, Angriff: {Angriff}, Verteidigung: {Verteidigung}, Erfahrung: {Erfahrung}";
        }

        public bool ItemAufnehmen(Item item) => Inventar.Hinzufuegen(item);
        public bool ItemAblegen(Item item) => Inventar.Entfernen(item);
        public void ItemBenutzen(Item item) => item.Benutzen(this);
        public void WaffeAnlegen(Waffe waffe) => Ausruestung.WaffeAnlegen(waffe);
        public void RuestungAnlegen(Ruestung ruestung) => Ausruestung.RuestungAnlegen(ruestung);
        public void WaffeAblegen() => Ausruestung.WaffeAblegen();
        public void RuestungAblegen() => Ausruestung.RuestungAblegen();
    }

    public partial class Krieger
    {
        public string Name { get; set; } // Name-Property für UI
    }
}
