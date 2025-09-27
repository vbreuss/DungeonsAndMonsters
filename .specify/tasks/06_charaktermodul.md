# Task: Charaktermodul (Krieger) implementieren

Entwickle das Charaktermodul mit Statuswerten (Lebenspunkte, Angriff, Verteidigung) und Levelsystem. Implementiere die Attributssteigerung.

## Detaillierte Beschreibung

1. **Charakterklasse "Krieger"**
   - Erstelle eine Klasse für den Krieger-Charakter.
   - Die Klasse soll folgende Statuswerte als Eigenschaften besitzen:
     - Lebenspunkte (`double`)
     - Angriff (`int`)
     - Verteidigung (`int`)
     - Level (`int`)

2. **Initialisierung**
   - Setze Startwerte für alle Statuswerte beim Erstellen eines neuen Kriegers.

3. **Levelsystem**
   - Implementiere ein Levelsystem, das es dem Krieger ermöglicht, durch Erfahrungspunkte (`Erfahrung`) im Level aufzusteigen.
   - Beim Levelaufstieg sollen die Statuswerte erhöht werden.

4. **Attributssteigerung**
   - Definiere, wie sich die Statuswerte bei jedem Levelaufstieg erhöhen (z. B. Lebenspunkte +10, Angriff +2, Verteidigung +2).
   - Stelle sicher, dass die Attributssteigerung nachvollziehbar und konsistent ist.

5. **Methoden**
   - Implementiere Methoden zum:
     - Hinzufügen von Erfahrungspunkten
     - Überprüfen und Ausführen eines Levelaufstiegs
     - Anzeigen der aktuellen Statuswerte

6. **Dokumentation**
   - Dokumentiere die Klasse und ihre Methoden mit XML-Kommentaren.

7. **Tests**
   - Schreibe Unit-Tests, um die Funktionalität des Charaktermoduls zu überprüfen (z. B. Levelaufstieg, Attributssteigerung).

**Hinweis:** Die Implementierung soll erweiterbar sein, damit später weitere Charakterklassen ergänzt werden können.