' --------------------------------------------------------------------------------------------------------
' Datei: GlobalVariables.vb
' Author: Andreas Sauer
' Datum: 23.12.2026
' --------------------------------------------------------------------------------------------------------

Module GlobalVariables

    ''' <summary>
    ''' Speichert den Anfangkontostand
    ''' </summary>
    Friend StartSaldo As Double = 0

    ''' <summary>
    ''' Speichert die monatliche Einzahlung
    ''' </summary>
    Friend Zahlung As Double = 0

    ''' <summary>
    ''' Speichert den jährlichen Zinssatz
    ''' </summary>
    Friend ZinsPa As Double = 0

    ''' <summary>
    ''' Speichert die Laufzeit für die die Berechnung ausgeführt werden soll
    ''' </summary>
    Friend Laufzeit As Double = 0

    ''' <summary>
    ''' Speichert den Zinssatz für einen Zinszahlungsturnus
    ''' </summary>
    Friend ZinsFaktor As Double = 0

    ''' <summary>
    ''' Speichert den Zinszahlungsturnus
    ''' </summary>
    Friend ZinsTurnus As Int32 = 0

End Module