# Spezifikation: Dungeons and Monsters – Ein RPG im Pixel-Stil

## 1. Überblick

**Dungeons and Monsters** ist ein Einzelspieler-Rollenspiel (RPG) im klassischen Pixel-Art-Stil für Desktop-Plattformen. Die Spieler*innen erkunden prozedural generierte Dungeons, bekämpfen Monster in einem Echtzeit-Kampfsystem, sammeln Schätze und verbessern ihre Charaktere. Das Spiel legt Wert auf Modularität, Testbarkeit und eine intuitive grafische Benutzeroberfläche.

---

## 2. Kernfunktionen

### 2.1. Charaktere
- Aktuell nur eine Klasse von Charakteren (Krieger)
- Charakterwerte: Lebenspunkte, Angriff, Verteidigung
- Erfahrungssystem mit Levelaufstieg und Attributssteigerung

### 2.2. Dungeons
- Prozedural generierte Karten mit unterschiedlichen Biomen und Schwierigkeitsgraden
- Räume, Korridore, Fallen, Schatztruhen und geheime Bereiche
- Ziel: Erreiche das Ende des Dungeons und besiege den Endgegner

### 2.3. Monster
- Verschiedene Gegnertypen mit individuellen Verhaltensmustern und Schwächen
- Bossmonster mit besonderen Fähigkeiten
- Zufällige Platzierung und Skalierung je nach Dungeon-Level

### 2.4. Kampfsystem
- Echtzeit-Kampfsystem mit direkter Steuerung des Charakters
- Aktionen: Angreifen, Ausweichen
- Status-Effekte (z.B. Vergiftung, Betäubung) bei Endgegnern
- Gegner und Spieler agieren gleichzeitig, Reaktionszeit und Positionierung sind entscheidend

### 2.5. Inventar & Beute
- Verwaltung von Ausrüstung, Tränken und Schlüsseln
- Seltene Gegenstände und Waffen mit besonderen Effekten
- Kein Automatisches Loot-System nach Kämpfen

### 2.6. Benutzeroberfläche (GUI)
- Übersichtliche Darstellung von Charakter, Inventar und Dungeon-Karte
- Drag-and-Drop für Ausrüstungswechsel

---

## 3. Technische Anforderungen

- Entwicklung mit .NET (WPF)
- Strikte Einhaltung von Modularität und Testbarkeit (siehe Konstitution)
- Unterstützung für verschiedene Bildschirmauflösungen
- Logging und Fehlerprotokollierung

---

## 4. Entwicklungsprozess

- Testgetriebene Entwicklung (TDD) für alle Module
- Automatisierte und manuelle Integrationstests
- Code-Reviews und Einhaltung der Konstitution
- Dokumentation aller Module und Schnittstellen

---

## 5. Erweiterbarkeit

- Modulares System für neue Klassen, Monster, Items und Dungeons
- Möglichkeit zur Integration von Community-Inhalten (z.B. eigene Dungeon-Layouts)

---

**Version:** 1.0.0 | **Geändert:** 2025-09-27