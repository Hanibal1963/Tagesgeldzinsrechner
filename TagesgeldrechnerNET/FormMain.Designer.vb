<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormMain
    Inherits System.Windows.Forms.Form

    'Das Formular überschreibt den Löschvorgang, um die Komponentenliste zu bereinigen.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Wird vom Windows Form-Designer benötigt.
    Private components As System.ComponentModel.IContainer

	'Hinweis: Die folgende Prozedur ist für den Windows Form-Designer erforderlich.
	'Das Bearbeiten ist mit dem Windows Form-Designer möglich.  
	'Das Bearbeiten mit dem Code-Editor ist nicht möglich.
	<System.Diagnostics.DebuggerStepThrough()>
	Private Sub InitializeComponent()
		Me.components = New ComponentModel.Container()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FormMain))
		Me.Label_Startsaldo = New Label()
		Me.TextBox_Anfangssaldo = New TextBox()
		Me.Label_Einzahlung = New Label()
		Me.TextBox_Einzahlung = New TextBox()
		Me.Label_Zinssatz = New Label()
		Me.Label_Laufzeit = New Label()
		Me.TextBox_Zinssatz = New TextBox()
		Me.TextBox_Laufzeit = New TextBox()
		Me.Label_Zinszahlung = New Label()
		Me.ComboBox_Zinszahlung = New ComboBox()
		Me.ContextMenuStrip_Kontoverlauf = New ContextMenuStrip(Me.components)
		Me.ToolStripMenuItem_Kopieren = New ToolStripMenuItem()
		Me.Label_Info = New Label()
		Me.HelpProvider = New HelpProvider()
		Me.TableLayoutPanel = New TableLayoutPanel()
		Me.ListView_Kontoverlauf = New ListView()
		Me.ColumnHeader_Monat = New ColumnHeader()
		Me.ColumnHeader_Kontostand = New ColumnHeader()
		Me.ColumnHeader_Zinsen = New ColumnHeader()
		Me.ContextMenuStrip_Kontoverlauf.SuspendLayout()
		Me.TableLayoutPanel.SuspendLayout()
		Me.SuspendLayout()
		' 
		' Label_Startsaldo
		' 
		Me.Label_Startsaldo.Dock = DockStyle.Fill
		Me.Label_Startsaldo.Location = New System.Drawing.Point(4, 135)
		Me.Label_Startsaldo.Margin = New Padding(4, 3, 4, 3)
		Me.Label_Startsaldo.Name = "Label_Startsaldo"
		Me.Label_Startsaldo.Padding = New Padding(0, 6, 0, 0)
		Me.Label_Startsaldo.Size = New System.Drawing.Size(177, 27)
		Me.Label_Startsaldo.TabIndex = 6
		Me.Label_Startsaldo.Text = "StartSaldo:" & vbCrLf
		Me.Label_Startsaldo.TextAlign = Drawing.ContentAlignment.MiddleLeft
		' 
		' TextBox_Anfangssaldo
		' 
		Me.TextBox_Anfangssaldo.Dock = DockStyle.Top
		Me.HelpProvider.SetHelpString(Me.TextBox_Anfangssaldo, "anfänglicher Kontostand (ohne Währungszeichen)")
		Me.TextBox_Anfangssaldo.Location = New System.Drawing.Point(189, 135)
		Me.TextBox_Anfangssaldo.Margin = New Padding(4, 3, 4, 3)
		Me.TextBox_Anfangssaldo.Name = "TextBox_Anfangssaldo"
		Me.TextBox_Anfangssaldo.ScrollBars = ScrollBars.Both
		Me.HelpProvider.SetShowHelp(Me.TextBox_Anfangssaldo, True)
		Me.TextBox_Anfangssaldo.Size = New System.Drawing.Size(177, 23)
		Me.TextBox_Anfangssaldo.TabIndex = 0
		Me.TextBox_Anfangssaldo.Text = "0"
		Me.TextBox_Anfangssaldo.TextAlign = HorizontalAlignment.Right
		Me.TextBox_Anfangssaldo.WordWrap = False
		' 
		' Label_Einzahlung
		' 
		Me.Label_Einzahlung.Dock = DockStyle.Fill
		Me.Label_Einzahlung.Location = New System.Drawing.Point(374, 135)
		Me.Label_Einzahlung.Margin = New Padding(4, 3, 4, 3)
		Me.Label_Einzahlung.Name = "Label_Einzahlung"
		Me.Label_Einzahlung.Size = New System.Drawing.Size(177, 27)
		Me.Label_Einzahlung.TabIndex = 7
		Me.Label_Einzahlung.Text = "monatliche Zahlung:"
		Me.Label_Einzahlung.TextAlign = Drawing.ContentAlignment.MiddleLeft
		' 
		' TextBox_Einzahlung
		' 
		Me.TextBox_Einzahlung.Dock = DockStyle.Top
		Me.HelpProvider.SetHelpString(Me.TextBox_Einzahlung, "Höhe der monatlichen Einzahlungen (ohne Währungszeichen)")
		Me.TextBox_Einzahlung.Location = New System.Drawing.Point(559, 135)
		Me.TextBox_Einzahlung.Margin = New Padding(4, 3, 4, 3)
		Me.TextBox_Einzahlung.Name = "TextBox_Einzahlung"
		Me.TextBox_Einzahlung.ScrollBars = ScrollBars.Both
		Me.HelpProvider.SetShowHelp(Me.TextBox_Einzahlung, True)
		Me.TextBox_Einzahlung.Size = New System.Drawing.Size(177, 23)
		Me.TextBox_Einzahlung.TabIndex = 1
		Me.TextBox_Einzahlung.Text = "0"
		Me.TextBox_Einzahlung.TextAlign = HorizontalAlignment.Right
		Me.TextBox_Einzahlung.WordWrap = False
		' 
		' Label_Zinssatz
		' 
		Me.Label_Zinssatz.Dock = DockStyle.Fill
		Me.Label_Zinssatz.Location = New System.Drawing.Point(4, 168)
		Me.Label_Zinssatz.Margin = New Padding(4, 3, 4, 3)
		Me.Label_Zinssatz.Name = "Label_Zinssatz"
		Me.Label_Zinssatz.Size = New System.Drawing.Size(177, 27)
		Me.Label_Zinssatz.TabIndex = 8
		Me.Label_Zinssatz.Text = "jährlicher Zinssatz:"
		Me.Label_Zinssatz.TextAlign = Drawing.ContentAlignment.MiddleLeft
		' 
		' Label_Laufzeit
		' 
		Me.Label_Laufzeit.Dock = DockStyle.Fill
		Me.Label_Laufzeit.Location = New System.Drawing.Point(374, 168)
		Me.Label_Laufzeit.Margin = New Padding(4, 3, 4, 3)
		Me.Label_Laufzeit.Name = "Label_Laufzeit"
		Me.Label_Laufzeit.Size = New System.Drawing.Size(177, 27)
		Me.Label_Laufzeit.TabIndex = 9
		Me.Label_Laufzeit.Text = "Laufzeit (Monate):"
		Me.Label_Laufzeit.TextAlign = Drawing.ContentAlignment.MiddleLeft
		' 
		' TextBox_Zinssatz
		' 
		Me.TextBox_Zinssatz.Dock = DockStyle.Top
		Me.HelpProvider.SetHelpString(Me.TextBox_Zinssatz, "Der jährliche Zinssatz (ohne %-Zeichen)")
		Me.TextBox_Zinssatz.Location = New System.Drawing.Point(189, 168)
		Me.TextBox_Zinssatz.Margin = New Padding(4, 3, 4, 3)
		Me.TextBox_Zinssatz.Name = "TextBox_Zinssatz"
		Me.TextBox_Zinssatz.ScrollBars = ScrollBars.Both
		Me.HelpProvider.SetShowHelp(Me.TextBox_Zinssatz, True)
		Me.TextBox_Zinssatz.Size = New System.Drawing.Size(177, 23)
		Me.TextBox_Zinssatz.TabIndex = 2
		Me.TextBox_Zinssatz.Text = "0"
		Me.TextBox_Zinssatz.TextAlign = HorizontalAlignment.Right
		Me.TextBox_Zinssatz.WordWrap = False
		' 
		' TextBox_Laufzeit
		' 
		Me.TextBox_Laufzeit.Dock = DockStyle.Top
		Me.HelpProvider.SetHelpString(Me.TextBox_Laufzeit, "die Laufzeit des zu berechnenden Kontoverlaufs  (in Monaten)")
		Me.TextBox_Laufzeit.Location = New System.Drawing.Point(559, 168)
		Me.TextBox_Laufzeit.Margin = New Padding(4, 3, 4, 3)
		Me.TextBox_Laufzeit.Name = "TextBox_Laufzeit"
		Me.TextBox_Laufzeit.ScrollBars = ScrollBars.Both
		Me.HelpProvider.SetShowHelp(Me.TextBox_Laufzeit, True)
		Me.TextBox_Laufzeit.Size = New System.Drawing.Size(177, 23)
		Me.TextBox_Laufzeit.TabIndex = 3
		Me.TextBox_Laufzeit.Text = "0"
		Me.TextBox_Laufzeit.TextAlign = HorizontalAlignment.Right
		Me.TextBox_Laufzeit.WordWrap = False
		' 
		' Label_Zinszahlung
		' 
		Me.Label_Zinszahlung.Dock = DockStyle.Fill
		Me.Label_Zinszahlung.Location = New System.Drawing.Point(4, 201)
		Me.Label_Zinszahlung.Margin = New Padding(4, 3, 4, 3)
		Me.Label_Zinszahlung.Name = "Label_Zinszahlung"
		Me.Label_Zinszahlung.Size = New System.Drawing.Size(177, 28)
		Me.Label_Zinszahlung.TabIndex = 10
		Me.Label_Zinszahlung.Text = "Zinszahlung:"
		Me.Label_Zinszahlung.TextAlign = Drawing.ContentAlignment.MiddleLeft
		' 
		' ComboBox_Zinszahlung
		' 
		Me.ComboBox_Zinszahlung.Dock = DockStyle.Top
		Me.ComboBox_Zinszahlung.FormattingEnabled = True
		Me.HelpProvider.SetHelpString(Me.ComboBox_Zinszahlung, "Turnus der Zinszahlungen")
		Me.ComboBox_Zinszahlung.Location = New System.Drawing.Point(189, 201)
		Me.ComboBox_Zinszahlung.Margin = New Padding(4, 3, 4, 3)
		Me.ComboBox_Zinszahlung.Name = "ComboBox_Zinszahlung"
		Me.HelpProvider.SetShowHelp(Me.ComboBox_Zinszahlung, True)
		Me.ComboBox_Zinszahlung.Size = New System.Drawing.Size(177, 23)
		Me.ComboBox_Zinszahlung.TabIndex = 4
		' 
		' ContextMenuStrip_Kontoverlauf
		' 
		Me.ContextMenuStrip_Kontoverlauf.Items.AddRange(New ToolStripItem() {Me.ToolStripMenuItem_Kopieren})
		Me.ContextMenuStrip_Kontoverlauf.Name = "ContextMenuStripKontoverlauf"
		Me.ContextMenuStrip_Kontoverlauf.Size = New System.Drawing.Size(121, 26)
		' 
		' ToolStripMenuItem_Kopieren
		' 
		Me.ToolStripMenuItem_Kopieren.Name = "ToolStripMenuItem_Kopieren"
		Me.ToolStripMenuItem_Kopieren.Size = New System.Drawing.Size(120, 22)
		Me.ToolStripMenuItem_Kopieren.Text = "kopieren"
		' 
		' Label_Info
		' 
		Me.Label_Info.BorderStyle = BorderStyle.Fixed3D
		Me.TableLayoutPanel.SetColumnSpan(Me.Label_Info, 4)
		Me.Label_Info.Dock = DockStyle.Top
		Me.Label_Info.FlatStyle = FlatStyle.Flat
		Me.Label_Info.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25F, Drawing.FontStyle.Bold, Drawing.GraphicsUnit.Point, CByte(0))
		Me.Label_Info.Image = CType(resources.GetObject("Label_Info.Image"), Drawing.Image)
		Me.Label_Info.ImageAlign = Drawing.ContentAlignment.MiddleLeft
		Me.Label_Info.Location = New System.Drawing.Point(4, 0)
		Me.Label_Info.Margin = New Padding(4, 0, 4, 0)
		Me.Label_Info.Name = "Label_Info"
		Me.Label_Info.Size = New System.Drawing.Size(732, 132)
		Me.Label_Info.TabIndex = 5
		Me.Label_Info.Text = resources.GetString("Label_Info.Text")
		Me.Label_Info.TextAlign = Drawing.ContentAlignment.MiddleCenter
		' 
		' TableLayoutPanel
		' 
		Me.TableLayoutPanel.ColumnCount = 4
		Me.TableLayoutPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
		Me.TableLayoutPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
		Me.TableLayoutPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
		Me.TableLayoutPanel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25F))
		Me.TableLayoutPanel.Controls.Add(Me.ListView_Kontoverlauf, 0, 4)
		Me.TableLayoutPanel.Controls.Add(Me.Label_Info, 0, 0)
		Me.TableLayoutPanel.Controls.Add(Me.Label_Startsaldo, 0, 1)
		Me.TableLayoutPanel.Controls.Add(Me.TextBox_Anfangssaldo, 1, 1)
		Me.TableLayoutPanel.Controls.Add(Me.ComboBox_Zinszahlung, 1, 3)
		Me.TableLayoutPanel.Controls.Add(Me.Label_Einzahlung, 2, 1)
		Me.TableLayoutPanel.Controls.Add(Me.Label_Zinszahlung, 0, 3)
		Me.TableLayoutPanel.Controls.Add(Me.TextBox_Einzahlung, 3, 1)
		Me.TableLayoutPanel.Controls.Add(Me.TextBox_Laufzeit, 3, 2)
		Me.TableLayoutPanel.Controls.Add(Me.Label_Zinssatz, 0, 2)
		Me.TableLayoutPanel.Controls.Add(Me.TextBox_Zinssatz, 1, 2)
		Me.TableLayoutPanel.Controls.Add(Me.Label_Laufzeit, 2, 2)
		Me.TableLayoutPanel.Dock = DockStyle.Fill
		Me.TableLayoutPanel.Location = New System.Drawing.Point(0, 0)
		Me.TableLayoutPanel.Margin = New Padding(4, 3, 4, 3)
		Me.TableLayoutPanel.MinimumSize = New System.Drawing.Size(700, 519)
		Me.TableLayoutPanel.Name = "TableLayoutPanel"
		Me.TableLayoutPanel.RowCount = 5
		Me.TableLayoutPanel.RowStyles.Add(New RowStyle())
		Me.TableLayoutPanel.RowStyles.Add(New RowStyle())
		Me.TableLayoutPanel.RowStyles.Add(New RowStyle())
		Me.TableLayoutPanel.RowStyles.Add(New RowStyle())
		Me.TableLayoutPanel.RowStyles.Add(New RowStyle())
		Me.TableLayoutPanel.RowStyles.Add(New RowStyle(SizeType.Absolute, 23F))
		Me.TableLayoutPanel.Size = New System.Drawing.Size(740, 590)
		Me.TableLayoutPanel.TabIndex = 12
		' 
		' ListView_Kontoverlauf
		' 
		Me.ListView_Kontoverlauf.Columns.AddRange(New ColumnHeader() {Me.ColumnHeader_Monat, Me.ColumnHeader_Kontostand, Me.ColumnHeader_Zinsen})
		Me.TableLayoutPanel.SetColumnSpan(Me.ListView_Kontoverlauf, 4)
		Me.ListView_Kontoverlauf.ContextMenuStrip = Me.ContextMenuStrip_Kontoverlauf
		Me.ListView_Kontoverlauf.Dock = DockStyle.Fill
		Me.ListView_Kontoverlauf.FullRowSelect = True
		Me.ListView_Kontoverlauf.GridLines = True
		Me.ListView_Kontoverlauf.HeaderStyle = ColumnHeaderStyle.Nonclickable
		Me.ListView_Kontoverlauf.LabelWrap = False
		Me.ListView_Kontoverlauf.Location = New System.Drawing.Point(6, 238)
		Me.ListView_Kontoverlauf.Margin = New Padding(6)
		Me.ListView_Kontoverlauf.MultiSelect = False
		Me.ListView_Kontoverlauf.Name = "ListView_Kontoverlauf"
		Me.ListView_Kontoverlauf.ShowGroups = False
		Me.ListView_Kontoverlauf.Size = New System.Drawing.Size(728, 346)
		Me.ListView_Kontoverlauf.TabIndex = 11
		Me.ListView_Kontoverlauf.TabStop = False
		Me.ListView_Kontoverlauf.UseCompatibleStateImageBehavior = False
		Me.ListView_Kontoverlauf.View = View.Details
		' 
		' ColumnHeader_Monat
		' 
		Me.ColumnHeader_Monat.Text = "Monat"
		Me.ColumnHeader_Monat.Width = 100
		' 
		' ColumnHeader_Kontostand
		' 
		Me.ColumnHeader_Kontostand.Text = "Kontostand"
		Me.ColumnHeader_Kontostand.TextAlign = HorizontalAlignment.Center
		Me.ColumnHeader_Kontostand.Width = 150
		' 
		' ColumnHeader_Zinsen
		' 
		Me.ColumnHeader_Zinsen.Text = "Zinsen"
		Me.ColumnHeader_Zinsen.TextAlign = HorizontalAlignment.Center
		Me.ColumnHeader_Zinsen.Width = 100
		' 
		' FormMain
		' 
		Me.AutoScaleDimensions = New System.Drawing.SizeF(7F, 15F)
		Me.AutoScaleMode = AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(740, 590)
		Me.Controls.Add(Me.TableLayoutPanel)
		Me.HelpButton = True
		Me.Icon = CType(resources.GetObject("$this.Icon"), Drawing.Icon)
		Me.Margin = New Padding(4, 3, 4, 3)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.MinimumSize = New System.Drawing.Size(756, 629)
		Me.Name = "FormMain"
		Me.StartPosition = FormStartPosition.CenterScreen
		Me.Text = "Form1"
		Me.ContextMenuStrip_Kontoverlauf.ResumeLayout(False)
		Me.TableLayoutPanel.ResumeLayout(False)
		Me.TableLayoutPanel.PerformLayout()
		Me.ResumeLayout(False)

	End Sub
	Private WithEvents Label_Startsaldo As Label
    Private WithEvents TextBox_Anfangssaldo As TextBox
    Private WithEvents Label_Einzahlung As Label
    Private WithEvents TextBox_Einzahlung As TextBox
    Private WithEvents Label_Info As Label
    Private WithEvents Label_Zinssatz As Label
    Private WithEvents Label_Laufzeit As Label
    Private WithEvents TextBox_Zinssatz As TextBox
    Private WithEvents TextBox_Laufzeit As TextBox
    Private WithEvents Label_Zinszahlung As Label
    Private WithEvents ComboBox_Zinszahlung As ComboBox
    Private WithEvents HelpProvider As HelpProvider
    Private WithEvents ContextMenuStrip_Kontoverlauf As ContextMenuStrip
    Private WithEvents ToolStripMenuItem_Kopieren As ToolStripMenuItem
    Private WithEvents TableLayoutPanel As TableLayoutPanel
    Private WithEvents ListView_Kontoverlauf As ListView
    Private WithEvents ColumnHeader_Monat As ColumnHeader
    Private WithEvents ColumnHeader_Kontostand As ColumnHeader
    Private WithEvents ColumnHeader_Zinsen As ColumnHeader
End Class
