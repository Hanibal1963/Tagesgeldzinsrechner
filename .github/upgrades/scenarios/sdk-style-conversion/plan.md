# SDK-Style- und .NET-10-Konvertierung Plan

## Overview

**Target**: Konvertierung der Projekte `Tagesgeldrechner` und `Kontoverlauf` von .NET Framework 4.7.2 auf SDK-Style und .NET 10.
**Scope**: Zwei Visual-Basic-Projekte; das bestehende Setup-Projekt bleibt unverändert.

## Tasks

### 01-tagesgeldrechner-projekt: Tagesgeldrechner auf SDK-Style und .NET 10 konvertieren

Die Windows-Forms-Projektdatei wird auf das .NET SDK umgestellt und erhält das Windows-spezifische TFM `net10.0-windows` sowie die WinForms-Aktivierung. Legacy-Referenzen und explizite Dateilisten werden entfernt, ohne die vorhandene Benutzeränderung in `GlobalVariables.vb` anzutasten.

**Done when**: Das Projekt verwendet SDK-Style, targetiert `net10.0-windows`, aktiviert Windows Forms und enthält keine alten Framework-Imports oder expliziten Legacy-Dateilisten.

---

### 02-kontoverlauf-projekt: Kontoverlauf auf SDK-Style und .NET 10 konvertieren

Die Konsolen-Projektdatei wird auf das .NET SDK umgestellt und erhält das TFM `net10.0`. Legacy-Referenzen und explizite Dateilisten werden durch SDK-Defaults ersetzt.

**Done when**: Das Projekt verwendet SDK-Style, targetiert `net10.0` und enthält keine alten Framework-Imports oder expliziten Legacy-Dateilisten.

---

### 03-konfiguration-entfernen: Veraltete .NET-Framework-Konfiguration entfernen

Die beiden `App.config`-Dateien mit .NET-Framework-Startupangaben werden entfernt.

**Done when**: Keine der beiden konvertierten Anwendungen enthält mehr einen `.NETFramework,Version=v4.7.2`-Startup-Eintrag.

---

### 04-build-validierung: Lösung bauen und Konvertierung validieren

Die beiden konvertierten Projekte und anschließend die Lösung werden gebaut. Fehler und Warnungen werden behoben, soweit sie durch die Konvertierung verursacht werden.

**Done when**: Die konvertierten Projekte bauen erfolgreich ohne Warnungen; die Benutzeränderung bleibt erhalten und die Lösung zeigt keine durch die Konvertierung verursachten Fehler.
