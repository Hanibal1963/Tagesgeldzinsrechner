' --------------------------------------------------------------------------------------------------------
' Datei: FormMain.vb
' Autor: Andreas Sauer
' Datum: 23.12.2026
' --------------------------------------------------------------------------------------------------------

Imports System.Runtime.Versioning

<SupportedOSPlatform("windows")>
Public Class FormMain

    Private ReadOnly ComboBox_Zinszahlung_Strings As String() = {"monatlich", "vierteljährlich", "halbjährlich", "jährlich"}

    ''' <summary>
    ''' Speichert den Kontoverlauf
    ''' </summary>
    Private KontoVerlauf As New List(Of KontoInfo)

    ''' <summary>
    ''' Wird ausgelöst, wenn sich eine der Eigenschaften ändert.
    ''' </summary>
    Private Event PropertyChanged()

    Public Sub New()

        ' Dieser Aufruf ist für den Designer erforderlich
        Me.InitializeComponent()

        ' Titelzeile des Startfensters anpassen
        Dim title As String = My.Application.Info.Title
        Dim copyright As String = My.Application.Info.Copyright
        Dim version As String = My.Application.Info.Version.ToString
        Me.Text = $"{title } Version {version } {copyright }"

		' Anfangsinitialisierung der Combobox und sicherstellen das auch Werte vorhanden sind
		Me.ComboBox_Zinszahlung.Items.AddRange(Me.ComboBox_Zinszahlung_Strings)
        Me.ComboBox_Zinszahlung.SelectedIndex = 0

    End Sub

    ''' <summary>
    ''' Setzt globale Variablen abhängig davon, welche TextBox geändert wurde.
    ''' </summary>
    ''' <param name="sender">Die TextBox, deren Wert geändert wurde.</param>
    ''' <param name="value">Der neue Wert, der gesetzt werden soll.</param>
    Private Sub SetVariables(sender As TextBox, value As Double)

        ' Überprüft, welche TextBox den Wert geändert hat und weist den Wert der entsprechenden Variable zu.
        Select Case True
            Case sender Is Me.TextBox_Anfangssaldo : StartSaldo = value   ' Der Anfangssaldo wurde geändert -> Setzt den Startsaldo
            Case sender Is Me.TextBox_Einzahlung : Zahlung = value  ' Die monatliche Einzahlung wurde geändert -> Setzt die monatliche Einzahlung
            Case sender Is Me.TextBox_Laufzeit : Laufzeit = value   ' Die Laufzeit wurde geändert -> Setzt die Laufzeit
            Case sender Is Me.TextBox_Zinssatz : ZinsPa = value  ' Der Zinssatz wurde geändert -> Setzt den Zinssatz pro Jahr
        End Select

    End Sub

    ''' <summary>
    ''' Wird ausgelöst, wenn sich eine der Eigenschaften ändert.
    ''' </summary>
    Private Sub FormMain_PropertyChanged() Handles _
        Me.PropertyChanged

        CalculationFunctions.Calculate_Zinswert() 'Zinswert für Zinszahlung anpassen
        Me.KontoVerlauf = CalculationFunctions.Calculate_Verlauf() 'Kontoverlauf berechnen und speichern
        Me.ShowVerlauf() 'Kontoverlauf anzeigen

    End Sub

    ''' <summary>
    ''' Zeigt den berechneten Kontoverlauf in der ListView an.
    ''' </summary>
    Private Sub ShowVerlauf()

        Me.ListView_Kontoverlauf.Items.Clear()  ' alte Liste löschen
        For Each KontoInfo As KontoInfo In Me.KontoVerlauf  'neue Liste erzeugen
            ' Eintrag für Monat erzeugen
            Dim item = New ListViewItem(New String() {$"{KontoInfo.Monat}", $"{KontoInfo.Kontostand}", $"{KontoInfo.Zinsen}"})
            Dim unused = Me.ListView_Kontoverlauf.Items.Add(item) ' erzeugten Eintrag hinzufügen
        Next

    End Sub

    ''' <summary>
    ''' Wird ausgelöst, wenn sich der Text in einer der TextBoxen ändert. Die Eingabe wird überprüft und die
    ''' entsprechenden Variablen werden aktualisiert.
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub TextBox_Text_Changed(sender As Object, e As EventArgs) Handles _
        TextBox_Anfangssaldo.TextChanged,
        TextBox_Zinssatz.TextChanged,
        TextBox_Laufzeit.TextChanged,
        TextBox_Einzahlung.TextChanged

        Dim tb As TextBox = CType(sender, TextBox) ' Welche Textbox wurde geändert
        If String.IsNullOrEmpty(tb.Text) Then Exit Sub  ' Prüfen ob überhaupt etwas eingegeben wurde
        Dim value As Double  ' Eingabe nach Double konvertieren und bei fehlerhaftem Wert abbrechen
        If Not Double.TryParse(tb.Text, value) Then Exit Sub
        Me.SetVariables(tb, value) ' Variablen mit den Werten füllen
        RaiseEvent PropertyChanged() ' Ereignis auslösen

    End Sub

    ''' <summary>
    ''' Überprüft die Eingabe in den TextBoxen und erlaubt nur Zahlen, Steuerzeichen und ein Komma.
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub TextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles _
        TextBox_Zinssatz.KeyPress,
        TextBox_Laufzeit.KeyPress,
        TextBox_Einzahlung.KeyPress,
        TextBox_Anfangssaldo.KeyPress

        ' Überprüfen, ob die gedrückte Taste eine Zahl, ein Steuerzeichen oder ein Komma ist
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ","c Then e.Handled = True
        ' Überprüfen, ob bereits ein Komma in der TextBox vorhanden ist
        If e.KeyChar = ","c AndAlso DirectCast(sender, TextBox).Text.Contains(","c) Then e.Handled = True

    End Sub

    ''' <summary>
    ''' Wird ausgelöst, wenn der ausgewählte Index in der ComboBox für die Zinszahlung geändert wird. Der gewählte Index
    ''' wird in der Variablen ZinsTurnus gespeichert und das PropertyChanged-Ereignis wird ausgelöst.
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ComboBox_Zinszahlung_SelectedIndexChanged(sender As Object, e As EventArgs) Handles _
        ComboBox_Zinszahlung.SelectedIndexChanged

        ZinsTurnus = CType(sender, ComboBox).SelectedIndex 'Index des gewählten Eintrags abfragen und speichern
        RaiseEvent PropertyChanged() 'Ereignis auslösen

    End Sub

    ''' <summary>
    ''' Kopiert den Kontostand in die Zwischenablage
    ''' </summary>
    ''' <remarks></remarks>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub ToolStripMenuItem_Kopieren_Click(sender As Object, e As EventArgs) Handles _
        ToolStripMenuItem_Kopieren.Click

        If Me.ListView_Kontoverlauf.FocusedItem Is Nothing Then Exit Sub ' sicherstellen das auch wirklich ein Eintrag ausgewählt ist
        Dim copyvalue As String = Me.ListView_Kontoverlauf.FocusedItem.SubItems.Item(1).Text
        Clipboard.SetText(copyvalue)
        Dim unused = MessageBox.Show($"Der Kontostand {copyvalue} wurde in die Zwischenablage kopiert.", "Kopieren", MessageBoxButtons.OK, MessageBoxIcon.Information)

    End Sub

End Class
