# Dungeons and Monsters - Konstitution

## Grundprinzipien

### I. Modularität
Jede Funktionalität wird als eigenständiges Modul entwickelt. Module müssen unabhängig testbar, klar dokumentiert und eindeutig abgegrenzt sein. Vermeide monolithische Strukturen und fördere Wiederverwendbarkeit.

### II. Benutzeroberfläche & Bedienbarkeit
Alle Kernfunktionen des Dungeons and Monsters müssen über eine intuitive grafische Benutzeroberfläche (GUI) zugänglich sein. Die Bedienung soll einfach, verständlich und für Desktop-Nutzer optimiert sein.

### III. Testgetriebene Entwicklung (TDD) (NICHT VERHANDELBAR)
Vor der Implementierung werden Tests geschrieben und von einem Teammitglied geprüft. Erst wenn die Tests fehlschlagen, wird die Funktionalität implementiert. Der Red-Green-Refactor-Zyklus ist strikt einzuhalten.

### IV. Integrationstests
Integrationstests sind erforderlich bei neuen Modulen, Änderungen an Schnittstellen, Kommunikation zwischen Modulen und bei gemeinsam genutzten Datenstrukturen. Sie stellen sicher, dass das Zusammenspiel der Komponenten fehlerfrei funktioniert.

### V. Beobachtbarkeit & Einfachheit
Das Spiel "Dungeons and Monsters" muss über strukturierte Protokollierung (Logging) verfügen, um Fehler und Abläufe nachvollziehbar zu machen. Die Lösung soll so einfach wie möglich gehalten werden (YAGNI-Prinzip). Versionsnummern folgen dem MAJOR.MINOR.PATCH-Schema. Breaking Changes erfordern eine neue Hauptversion.

## Technische Rahmenbedingungen

Das Spiel "Dungeons and Monsters" wird mit einer modernen Desktop-Technologie (z.B. .NET, Qt, Electron) entwickelt. Alle Abhängigkeiten müssen regelmäßig auf Sicherheitslücken geprüft werden. Sensible Daten sind zu schützen und dürfen nicht unverschlüsselt gespeichert werden.

## Entwicklungsprozess

Jede Änderung am Code erfordert eine Überprüfung durch mindestens ein weiteres Teammitglied. Alle automatisierten Tests müssen vor dem Merge erfolgreich durchlaufen. Der Build-Prozess prüft Codequalität, Tests und Sicherheitsaspekte. Veröffentlichungen erfolgen nur nach Freigabe durch zwei Teammitglieder.

## Governance

Diese Konstitution hat Vorrang vor allen anderen Entwicklungsrichtlinien des Spiels. Änderungen an der Konstitution müssen dokumentiert, vom Team mehrheitlich genehmigt und mit einem klaren Migrationsplan versehen werden. Alle Pull Requests und Reviews müssen die Einhaltung dieser Konstitution sicherstellen. Für laufende Entwicklungsrichtlinien ist die Datei `GUIDANCE.md` zu konsultieren.

**Version**: 1.0.0 | **Verabschiedet**: 2025-09-27 | **Zuletzt geändert**: 2025-09-27