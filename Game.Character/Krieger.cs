using System;
using System.Text.Json.Serialization;
using Game.Inventory;

namespace Game.Character
{
    /// <summary>
    /// Repräsentiert einen Krieger-Charakter mit Statuswerten, Levelsystem und Attributssteigerung.
    /// </summary>
    public partial class Krieger
    {
        /// <summary>
        /// Aktuelle Lebenspunkte des Kriegers.
        /// </summary>
        [JsonInclude]
        public double Lebenspunkte { get; private set; }

        /// <summary>
        /// Angriffswert des Kriegers.
        /// </summary>
        [JsonInclude]
        public int Angriff { get; private set; }

        /// <summary>
        /// Verteidigungswert des Kriegers.
        /// </summary>
        [JsonInclude]
        public int Verteidigung { get; private set; }

        /// <summary>
        /// Aktuelles Level des Kriegers.
        /// </summary>
        [JsonInclude]
        public int Level { get; private set; }

        /// <summary>
        /// Aktuelle Erfahrungspunkte des Kriegers.
        /// </summary>
        [JsonInclude]
        public double Erfahrung { get; private set; }

        [JsonInclude]
        public Inventar Inventar { get; private set; }
        [JsonInclude]
        public Ausruestung Ausruestung { get; private set; }
        [JsonInclude]
        public string Name { get; set; }

        private const double BasisLebenspunkte = 100;
        private const int BasisAngriff = 10;
        private const int BasisVerteidigung = 5;
        private const double ErfahrungProLevel = 100;
        private const double LebenspunkteProLevel = 10;
        private const int AngriffProLevel = 2;
        private const int VerteidigungProLevel = 2;

        /// <summary>
        /// Erstellt einen neuen Krieger mit Startwerten.
        /// </summary>
        [JsonConstructor]
        public Krieger(double lebenspunkte, int angriff, int verteidigung, int level, double erfahrung, Inventar inventar, Ausruestung ausruestung, string name)
        {
            Lebenspunkte = lebenspunkte;
            Angriff = angriff;
            Verteidigung = verteidigung;
            Level = level;
            Erfahrung = erfahrung;
            Inventar = inventar;
            Ausruestung = ausruestung;
            Name = name;
        }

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
}
