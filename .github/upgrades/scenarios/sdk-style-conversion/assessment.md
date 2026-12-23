# Assessment: SDK-style- und .NET-10-Konvertierung

## Projects to Convert
| Project | Path | packages.config | Custom Imports | Special Type | Risk |
|---------|------|-----------------|----------------|--------------|------|
| Tagesgeldrechner | `Tagesgeldrechner/Tagesgeldrechner.vbproj` | Nicht gefunden | `Microsoft.VisualBasic.targets` | VB Windows Forms | Mittel |
| Kontoverlauf | `Kontoverlauf/Kontoverlauf.vbproj` | Nicht gefunden | `Microsoft.VisualBasic.targets` | VB Console | Niedrig |

## Already SDK-style (no action needed)
- Keine.

## Baseline
- Beide Projekte sind Legacy-MSBuild-Projekte mit Target Framework `.NET Framework 4.7.2`.
- Die Lösung enthält zusätzlich ein nicht betroffenes Visual-Studio-Setup-Projekt.
- Ein Build der Legacy-Projekte wurde vor der Konvertierung nicht ausgeführt, da die angeforderte Umstellung direkt mit der Projektdateikonvertierung gekoppelt ist.

## Key Findings
- Beide Projekte enthalten explizite `Compile`, `Reference`, `EmbeddedResource` und `None`-Einträge; diese werden durch SDK-Style-Globbing ersetzt.
- `Tagesgeldrechner` verwendet Windows Forms und muss `net10.0-windows` mit `<UseWindowsForms>true</UseWindowsForms>` verwenden.
- `Kontoverlauf` ist eine Konsolenanwendung und kann `net10.0` verwenden.
- Beide Projekte enthalten vorhandene `My Project/AssemblyInfo.vb`-Dateien; deshalb wird `GenerateAssemblyInfo` deaktiviert, um doppelte Assemblyattribute zu vermeiden.
- Die vorhandenen `App.config`-Dateien enthalten ausschließlich .NET-Framework-Startup-Einträge und werden entfernt.
