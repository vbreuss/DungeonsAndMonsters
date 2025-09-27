using System;

namespace Game.Character
{
    /// <summary>
    /// Repräsentiert einen Krieger-Charakter mit Statuswerten, Levelsystem und Attributssteigerung.
    /// </summary>
    public class Krieger
    {
        /// <summary>
        /// Aktuelle Lebenspunkte des Kriegers.
        /// </summary>
        public double Lebenspunkte { get; private set; }

        /// <summary>
        /// Angriffswert des Kriegers.
        /// </summary>
        public int Angriff { get; private set; }

        /// <summary>
        /// Verteidigungswert des Kriegers.
        /// </summary>
        public int Verteidigung { get; private set; }

        /// <summary>
        /// Aktuelles Level des Kriegers.
        /// </summary>
        public int Level { get; private set; }

        /// <summary>
        /// Aktuelle Erfahrungspunkte des Kriegers.
        /// </summary>
        public double Erfahrung { get; private set; }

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
        public Krieger()
        {
            Level = 1;
            Lebenspunkte = BasisLebenspunkte;
            Angriff = BasisAngriff;
            Verteidigung = BasisVerteidigung;
            Erfahrung = 0;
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
    }
}
