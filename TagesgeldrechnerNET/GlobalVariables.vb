' --------------------------------------------------------------------------------------------------------
' Datei: GlobalVariables.vb
' Autor: Andreas Sauer
' Datum: 23.12.2026
' --------------------------------------------------------------------------------------------------------

Module GlobalVariables

    ''' <summary>
    ''' Speichert den Anfangskontostand
    ''' </summary>
    Friend StartSaldo As Double

    ''' <summary>
    ''' Speichert die monatliche Einzahlung
    ''' </summary>
    Friend Zahlung As Double

    ''' <summary>
    ''' Speichert den jährlichen Zinssatz
    ''' </summary>
    Friend ZinsPa As Double

    ''' <summary>
    ''' Speichert die Laufzeit für die die Berechnung ausgeführt werden soll
    ''' </summary>
    Friend Laufzeit As Double

    ''' <summary>
    ''' Speichert den Zinssatz für einen Zinszahlungsturnus
    ''' </summary>
    Friend ZinsFaktor As Double

    ''' <summary>
    ''' Speichert den Zinszahlungsturnus
    ''' </summary>
    Friend ZinsTurnus As Int32

End Module