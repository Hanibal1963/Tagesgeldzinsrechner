' --------------------------------------------------------------------------------------------------------
' Datei: CalculateAccounthistory.vb
' Autor: Andreas Sauer
' Datum: 25.12.2026
' --------------------------------------------------------------------------------------------------------

''' <summary>stellt Berechnungsfunktionen für den Kontoverlauf und den Zinswert bereit</summary>
Public Class CalculationFunctions

    ''' <summary>
    ''' Berechnet den Kontoverlauf für ein Tagesgeldkonto.
    ''' Für jeden Monat der Laufzeit wird der aktuelle Kontostand und die erhaltenen Zinsen berechnet.
    ''' Die Zinsgutschrift erfolgt je nach gewähltem Zinsintervall (monatlich, vierteljährlich, halbjährlich, jährlich).
    ''' </summary>
    ''' <returns>Liste mit KontoInfo-Objekten für jeden Monat</returns>
    Friend Shared Function Calculate_Verlauf() As List(Of KontoInfo)

        Dim result As New List(Of KontoInfo) ' Ergebnisliste für den Verlauf initialisieren
        Dim Zins As Double = 0    ' Variable für die Zinsen des aktuellen Monats
        Dim Kontostand As Double = StartSaldo  ' Startwert für den Kontostand setzen

        For Monat As Double = 1 To Laufzeit  ' Für jeden Monat der Laufzeit:

            Kontostand += Zahlung  ' Monatliche Einzahlung zum Kontostand addieren

            Select Case ZinsTurnus ' Je nach ZinsTurnus wird die Zinsgutschrift unterschiedlich berechnet
                Case ZinsInterval.Monatlich : CalculateMonthly(Zins, Kontostand) ' Zinsen werden jeden Monat berechnet und gutgeschrieben
                Case ZinsInterval.Vierteljaehrlich : CalculateQuarterly(Zins, Kontostand, Monat) ' Zinsen werden nur alle 3 Monate berechnet und gutgeschrieben
                Case ZinsInterval.Halbjaehrlich : CalculateHalfYearly(Zins, Kontostand, Monat) ' Zinsen werden nur alle 6 Monate berechnet und gutgeschrieben
                Case ZinsInterval.Jaehrlich : CalculateYearly(Zins, Kontostand, Monat)  ' Zinsen werden nur alle 12 Monate berechnet und gutgeschrieben
            End Select

            ' Für den aktuellen Monat ein KontoInfo-Objekt mit Monat, Kontostand und Zinsen zur Ergebnisliste hinzufügen
            result.Add(New KontoInfo With {.Monat = Monat, .Kontostand = Kontostand, .Zinsen = Zins})

        Next

        Return result ' Die vollständige Verlaufsliste zurückgeben

    End Function

    ''' <summary>
    ''' Berechnet den Zinswert für den gewählten Zalungsturnus.
    ''' </summary>
    Friend Shared Sub Calculate_Zinswert()

        ' Welcher Turnus für die Zinszahlung wurde gewählt?
        ' 0 = monatlich, 1 = vierteljährlich, 2 = halbjährlich, 3 = jährlich
        Select Case ZinsTurnus
            Case 0 : ZinsFaktor = ZinsPa / DAYSPERYEAR * DAYSPERMONTH / 100 ' ZinsFaktor entspricht dem Zinssatz für 30,42 Tage (ein Monat)
            Case 1 : ZinsFaktor = ZinsPa / DAYSPERYEAR * (DAYSPERMONTH * 3) / 100  ' ZinsFaktor entspricht dem Zinssatz für ein Quartal
            Case 2 : ZinsFaktor = ZinsPa / DAYSPERYEAR * (DAYSPERMONTH * 6) / 100  ' ZinsFaktor entspricht dem Zinssatz für 180 Tage (ein halbes Jahr)
            Case 3 : ZinsFaktor = ZinsPa / 100 ' ZinsFaktor entspricht dem jährlichen Zinssatz in Dezimalform
        End Select

    End Sub

	''' <summary>
	''' Berechnet die Zinsen und aktualisiert den Kontostand für eine jährliche Zinszahlung.
	''' Wenn der Monat ein Vielfaches von 12 ist, werden die Zinsen berechnet und dem Kontostand hinzugefügt. 
	''' </summary>
	''' <param name="Zins"></param>
	''' <param name="Kontostand"></param>
	''' <param name="Monat"></param>
	Private Shared Sub CalculateYearly(ByRef Zins As Double, ByRef Kontostand As Double, Monat As Double)
		Zins = If(Monat Mod 12 = 0, Math.Round(Kontostand * ZinsFaktor, 2), 0)
		Kontostand = Math.Round(Kontostand + Zins, 2) ' Kontostand auf 2 Nachkommastellen runden)
	End Sub

	''' <summary>
	''' Berechnet die Zinsen und aktualisiert den Kontostandfür für eine haljährliche Zinszahlung.
	''' Wenn der Monat ein Vielfaches von 6 ist, werden die Zinsen berechnet und zum Kontostand addiert.
	''' </summary>
	''' <param name="Zins"></param>
	''' <param name="Kontostand"></param>
	''' <param name="Monat"></param>
	Private Shared Sub CalculateHalfYearly(ByRef Zins As Double, ByRef Kontostand As Double, Monat As Double)
		Zins = If(Monat Mod 6 = 0, Math.Round(Kontostand * ZinsFaktor, 2), 0)
		Kontostand = Math.Round(Kontostand + Zins, 2) ' Kontostand auf 2 Nachkommastellen runden)
	End Sub

	''' <summary>
	''' Berechnet die Zinsen und aktualisiert den Kontostand für eine vierteljährliche Zinszahlung.
	''' Wenn der Monat einVielfaches von 3 ist, werden die Zinsen berechnet und zum Kontostand addiert.
	''' </summary>
	''' <param name="Zins"></param>
	''' <param name="Kontostand"></param>
	''' <param name="Monat"></param>
	Private Shared Sub CalculateQuarterly(ByRef Zins As Double, ByRef Kontostand As Double, Monat As Double)
		Zins = If(Monat Mod 3 = 0, Math.Round(Kontostand * ZinsFaktor, 2), 0)
		Kontostand = Math.Round(Kontostand + Zins, 2) ' Kontostand auf 2 Nachkommastellen runden)
	End Sub

	''' <summary>
	''' Berechnet die Zinsen und aktualisiert den Kontostand für eine monatliches Zinszahlung.
	''' Die Zinsen werden für jeden Monat berechnet und zum Kontostand addiert.
	''' </summary>
	''' <param name="Zins"></param>
	''' <param name="Kontostand"></param>
	Private Shared Sub CalculateMonthly(ByRef Zins As Double, ByRef Kontostand As Double)
		Zins = Math.Round(Kontostand * ZinsFaktor, 2)
		Kontostand = Math.Round(Kontostand + Zins, 2) ' Kontostand auf 2 Nachkommastellen runden)
	End Sub

End Class
