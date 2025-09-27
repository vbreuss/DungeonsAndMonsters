# Task: Echtzeit-Kampfsystem entwickeln

Entwickle ein Echtzeit-Kampfsystem mit folgenden Anforderungen:

## Direkte Steuerung
- Spieler und Gegner können sich in Echtzeit bewegen und Aktionen ausführen.
- Angriffe, Ausweichen und Blocken werden unmittelbar durch Eingaben ausgelöst.
- Die Steuerung soll präzise und reaktionsschnell sein.

## Kollisionsabfrage
- Prüfe, ob Angriffe oder Bewegungen auf Hindernisse, Gegner oder den Spieler treffen.
- Berücksichtige verschiedene Kollisionsformen (z.B. Nahkampf, Fernkampf, Flächenangriffe).
- Implementiere ein System zur Erkennung und Behandlung von Treffern und Ausweichmanövern.

## Status-Effekte
- Angriffe und Fähigkeiten können Status-Effekte wie Vergiftung, Betäubung, Verlangsamung oder Verstärkung verursachen.
- Status-Effekte beeinflussen Attribute (z.B. Lebenspunkte, Geschwindigkeit, Angriffskraft) temporär.
- Effekte können stapelbar oder exklusiv sein und haben eine definierte Dauer.

## Bossmechaniken
- Bosse verfügen über besondere Angriffs- und Verhaltensmuster (z.B. Phasenwechsel, Flächenangriffe, Beschwörungen).
- Implementiere Mechaniken wie Unverwundbarkeitsphasen, Schwachstellen oder spezielle Interaktionen.
- Berücksichtige visuelle und akustische Hinweise für Bossfähigkeiten.

## Technische Hinweise
- Das System soll modular und erweiterbar gestaltet werden.
- Berücksichtige Performance und Synchronisation bei mehreren Einheiten.
- Schreibe Unit-Tests für zentrale Komponenten (z.B. Kollisionsabfrage, Status-Effekte).