# 02-kontoverlauf-projekt: Kontoverlauf auf SDK-Style und .NET 10 konvertieren

Die Konsolen-Projektdatei wird auf das .NET SDK umgestellt und erhält das TFM `net10.0`. Legacy-Referenzen und explizite Dateilisten werden durch SDK-Defaults ersetzt.

## Research
- `convert_project_to_sdk_style` wurde für `Kontoverlauf/Kontoverlauf.vbproj` ausgeführt.
- Die resultierende Datei enthält doppelte bzw. verschachtelte `PropertyGroup`-Blöcke und weiterhin Legacy-Konfiguration; sie wird durch eine konsistente SDK-Datei ersetzt.
- `Programm.vb` besitzt bereits eine eigene `Sub Main()` und verwendet nur `My.Resources`; `My.Application` wird auf Assemblymetadaten umgestellt.
- Die alten `My.Application`-/Settings-Designerdateien benötigen .NET-Framework-APIs (`ConsoleApplicationBase`, `Computer`, `ApplicationSettingsBase`) und werden aus dem net10.0-Build ausgeschlossen, da die Settings im Anwendungscode nicht verwendet werden.
- Das Projekt enthält keine `packages.config` und keine Projektabhängigkeiten.

**Done when**: Das Projekt verwendet SDK-Style, targetiert `net10.0` und enthält keine alten Framework-Imports oder expliziten Legacy-Dateilisten.
