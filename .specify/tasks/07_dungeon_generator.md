# Task: Dungeon-Generator entwickeln

Erstelle einen prozeduralen Dungeon-Generator mit Unterstützung für verschiedene Biome, Räume, Fallen und Schatztruhen.

## Detaillierte Aufgabenbeschreibung    

1. **Dungeon-Struktur:**
   - Der Generator soll eine Karte aus mehreren, miteinander verbundenen Räumen erzeugen.
   - Räume können verschiedene Größen und Formen haben.
   - Die Räume werden durch Korridore verbunden.

2. **Biome:**
   - Unterstütze verschiedene Biome (z.B. Höhle, Ruine, Lava, Eis, Dschungel).
   - Biome beeinflussen das Aussehen und die möglichen Inhalte der Räume (z.B. Fallenarten, Monster, Schätze).

3. **Raumtypen:**
   - Es gibt verschiedene Raumtypen, z.B. Startraum, Endraum/Bossraum, Schatzraum, Fallenraum, Standardraum.
   - Jeder Raumtyp kann eigene Eigenschaften und Inhalte haben.

4. **Fallen:**
   - Räume können Fallen enthalten (z.B. Fallgruben, Pfeilfallen, Giftgas).
   - Fallen werden zufällig, aber passend zum Biome und Raumtyp platziert.

5. **Schatztruhen:**
   - In manchen Räumen befinden sich Schatztruhen mit zufälligem Loot.
   - Der Inhalt der Truhen kann von Biome und Raumtyp beeinflusst werden.

6. **Prozedurale Generierung:**
   - Die Dungeon-Struktur, Raumverteilung, Fallen und Schätze werden zufällig, aber nachvollziehbar generiert (Seed-basiert).
   - Es soll möglich sein, denselben Dungeon mit demselben Seed erneut zu erzeugen.

7. **Schnittstellen:**
   - Der Generator stellt eine API bereit, um einen Dungeon zu generieren und die Struktur (Räume, Verbindungen, Inhalte) abzufragen.

## Beispiel
- Ein Dungeon mit dem Seed 1234 besteht aus 10 Räumen, davon 1 Start, 1 Boss, 2 Schatz, 2 Fallen und 4 Standardräumen.
- Das Biome ist "Eis", Fallen sind z.B. rutschige Böden, Schätze sind gefrorene Truhen.

## Hinweise
- Die Implementierung soll gut testbar und erweiterbar sein.
- Dokumentiere die wichtigsten Methoden und Klassen