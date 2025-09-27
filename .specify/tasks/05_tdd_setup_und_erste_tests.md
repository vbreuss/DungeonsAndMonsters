# Task: TDD-Setup und erste Tests

Konfiguriere das Testframework für TDD und schreibe erste Unit-Tests für die Basiskomponenten.

## Detaillierte Beschreibung

1. **Testframework einrichten:**
   - Füge ein Testprojekt zum Solution-Workspace hinzu (xUnit).
   - Stelle sicher, dass das Testprojekt auf .NET 10 ausgerichtet ist und Referenzen zu den zu testenden Modulen (z.B. Game.Core) enthält.
   - Richte das Testframework so ein, dass Tests automatisch im CI/CD-Prozess ausgeführt werden.

2. **TDD-Prinzipien anwenden:**
   - Schreibe Unit-Tests vor oder parallel zur Implementierung neuer Features (Test-First-Ansatz).
   - Die Tests sollen die Anforderungen und das Verhalten der Basiskomponenten (z.B. GameObject, Entity, EventBus) abdecken.

3. **Erste Unit-Tests:**
   - Implementiere Beispiel-Tests für die wichtigsten Basiskomponenten:
     - Instanziierung und Eigenschaften von GameObject und Entity
     - Funktionalität des EventBus (Subscribe, Publish, Unsubscribe)
   - Die Tests sollen sowohl positive als auch negative Fälle abdecken.

**Ziel:**
Ein automatisiertes Test-Setup, das TDD unterstützt und die Basiskomponenten zuverlässig prüft.