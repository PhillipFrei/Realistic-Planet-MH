# AP09 – Originaltreue Benutzeroberfläche

Nutzeranforderung 12.12.2026: Aufbau und Bedienung möglichst wie Realistic Planets 2, nicht eigenständige MH-Menüs. AP09.1 0.1.1 Einzelbutton unter Fraktionen ist zu ersetzen, bevor AP09.2 abgeschlossen wird. Vorhandene MH-Profilpersistenz und sicherer lesender Altprofilimport bleiben erhalten.

Referenz: [Page_CreateWorldParamsRP.cs](https://github.com/Koth-87/RP2-Public/blob/4c070862e59fb4fef1393c183a2d808ea08f1def/Source/UI/Pages/Page_CreateWorldParamsRP.cs), Zeilen 352–410, 578–653, 1006 ff.; Zugriff bestätigt.

- Linke Spalte: scrollbare Weltparameter, Weltpresets mit drei Buttons Speichern/Laden/Löschen in einer Zeile.
- Rechte Spalte: native Fraktionsliste, oberhalb vier gleich breite Buttons Speichern/Laden/Löschen/Reset-Clear, ggf. Name des geladenen Profils darüber. Reset-Clear-Menü: Reset All, Set as Default, Clear Default. Speichern bietet neues Profil und bestehende Profile zum bestätigten Überschreiben. Laden und Löschen öffnen jeweils ihre eigene Profilauswahl.
- Optionale mittlere Worldbuilder-Vorschau nur bei kompatibler Integration; Originalanordnung der restlichen Bedienelemente, Übersetzungen, Dialoge und Settings-Tabs als Vorlage. Zusätzliche MH-Import-/Umbenennungsfunktionen in passende Untermenüs statt neuer Hauptbuttons. Nicht freigegebene Funktionen nicht als wirksame Regler darstellen.
- Portierung auf echte 1.7-API, keine Übernahme der alten 1.6-DLL, keine Aktivierung des RP2-Generators durch UI-Änderungen. Abnahme per Vergleich mit Originalreferenz und echtem Ingame-Test auf M3.

Status: Anforderung dokumentiert; UI-Code noch nicht geändert. Originalsource erreichbar, kein Live-Zugriff auf aktuellen Workshop-Ordner oder gespeicherte Nutzerprofile.
