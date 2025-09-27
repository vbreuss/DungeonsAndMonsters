# Task: Basisklassen, Schnittstellen und Event-System

Implementiere im Core-Modul die grundlegenden Basisklassen, Schnittstellen und ein Event-System für die Kommunikation zwischen den Modulen.

## Detaillierte Beschreibung

1. **Basisklassen:**
   - Entwickle abstrakte oder konkrete Klassen, von denen andere Module erben können.
   - Beispiele: `GameObject`, `Entity` oder andere zentrale Klassen, die gemeinsame Funktionalitäten bereitstellen.

2. **Schnittstellen:**
   - Definiere Interfaces, die das Verhalten von Modulen oder Komponenten festlegen.
   - Beispiele: `IUpdatable`, `IDrawable`, `IEventListener`, um einheitliche Strukturen und Verträge zwischen den Modulen zu schaffen.

3. **Event-System:**
   - Implementiere ein zentrales Event-System, das die Kommunikation zwischen Modulen ermöglicht, ohne dass diese direkt voneinander abhängig sind.
   - Das Event-System sollte das Registrieren, Deregistrieren und Auslösen (Publish/Subscribe) von Events unterstützen.
   - Ziel ist es, lose Kopplung und Erweiterbarkeit zu gewährleisten.

**Ziel:**
Schaffe eine gemeinsame Grundlage und ein flexibles Kommunikationssystem für alle anderen Module im Projekt.