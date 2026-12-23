# SDK-Style- und .NET-10-Konvertierung

## Strategy
Legacy-VB-Projekte werden auf SDK-Style umgestellt und anschließend auf die vom Benutzer gewünschten .NET-10-TFMs gesetzt.

## Preferences
- **Flow Mode**: Automatic
- **Commit Strategy**: After Each Task
- **Pace**: Standard
- **Target Framework**: `Tagesgeldrechner` → `net10.0-windows`; `Kontoverlauf` → `net10.0`

## Source Control
- **Source Branch**: main
- **Working Branch**: upgrade-dotnet-10
- **Commit Strategy**: After Each Task
- **Branch Sync**: Disabled

## Decisions
- Die vorhandene Änderung an `Tagesgeldrechner/GlobalVariables.vb` wurde vor Beginn mit Commit `4740512` auf `main` gesichert.
- Die vom SDK-Style-Szenario vorgegebene Einschränkung, das TargetFramework nicht zu ändern, wird aufgrund der expliziten Benutzeranfforderung für .NET 10 überschrieben.

## Custom Instructions
<!-- Task-specific overrides: "For {taskId}: {instruction}" -->
