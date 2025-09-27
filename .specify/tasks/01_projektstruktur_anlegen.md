# Task: Projektstruktur anlegen

Lege die Projektstruktur für alle Module an. Erstelle eine .NET Solution mit separaten Projekten für Core, Data, Logging, Character, Dungeon, Monster, Combat, Inventory, UI und UI.Controls.

---

## Umsetzungsschritte

1. **Neue Solution anlegen:**  
   Erstelle eine neue .NET Solution, z.B. `DungeonsAndMonsters.sln`.

2. **Projekte hinzufügen:**  
   Lege für jedes Hauptmodul ein eigenes .NET-Projekt (Class Library) an:
   - `Game.Core`
   - `Game.Data`
   - `Game.Logging`
   - `Game.Character`
   - `Game.Dungeon`
   - `Game.Monster`
   - `Game.Combat`
   - `Game.Inventory`
   - `Game.UI` (WPF Application)
   - `Game.UI.Controls` (Class Library für UI-Komponenten)

3. **Projektabhängigkeiten einrichten:**  
   - `Game.UI` referenziert die benötigten Logikmodule (z.B. Core, Character, Dungeon, etc.).
   - `Game.UI.Controls` wird von `Game.UI` verwendet.
   - Gemeinsame Abhängigkeiten (z.B. Core, Logging) in allen relevanten Modulen referenzieren.

4. **Ordnerstruktur im Repository anlegen:**  
   - Lege für jedes Projekt einen eigenen Ordner im Repository an.
   - Optional: Einen `tests`-Ordner für spätere Unit- und Integrationstests.

5. **Initiales Commit:**  
   - Füge alle Projekte zur Solution hinzu.
   - Erstelle ein initiales Commit mit der Grundstruktur.

---

**Ergebnis:**  
Eine saubere, modulare Projektstruktur, die die spätere Entwicklung und Testbarkeit optimal unterstützt.