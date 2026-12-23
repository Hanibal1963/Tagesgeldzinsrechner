# 02-kontoverlauf-projekt: Kontoverlauf auf SDK-Style und .NET 10 konvertieren

Die Konsolen-Projektdatei wird auf das .NET SDK umgestellt und erhält das TFM `net10.0`. Legacy-Referenzen und explizite Dateilisten werden durch SDK-Defaults ersetzt.

**Done when**: Das Projekt verwendet SDK-Style, targetiert `net10.0` und enthält keine alten Framework-Imports oder expliziten Legacy-Dateilisten.
