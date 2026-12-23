# 01-tagesgeldrechner-projekt: Tagesgeldrechner auf SDK-Style und .NET 10 konvertieren

Die Windows-Forms-Projektdatei wird auf das .NET SDK umgestellt und erhält das Windows-spezifische TFM `net10.0-windows` sowie die WinForms-Aktivierung. Legacy-Referenzen und explizite Dateilisten werden entfernt, ohne die vorhandene Benutzeränderung in `GlobalVariables.vb` anzutasten.

## Research
- Geprüfte Datei: `Tagesgeldrechner/Tagesgeldrechner.vbproj`.
- Ist-Zustand: Legacy-MSBuild mit `ToolsVersion="15.0"`, `TargetFrameworkVersion` `v4.7.2`, expliziten Compile-/Reference-/Resource-/None-Items und `Microsoft.VisualBasic.targets`-Import.
- Projekttyp: VB Windows Forms mit `MyType=WindowsForms`, `OutputType=WinExe`, `FormMain.vb`/`FormMain.resx` und `My Project/Application.myapp`.
- Vorhandene `My Project/AssemblyInfo.vb` bleibt erhalten; `GenerateAssemblyInfo=false` verhindert doppelte Assemblyattribute.
- `Tagesgeldrechner/GlobalVariables.vb` enthält eine bereits gesicherte Benutzeränderung und wird nicht editiert.
- Es wurde keine `packages.config` gefunden.

**Done when**: Das Projekt verwendet SDK-Style, targetiert `net10.0-windows`, aktiviert Windows Forms und enthält keine alten Framework-Imports oder expliziten Legacy-Dateilisten.
