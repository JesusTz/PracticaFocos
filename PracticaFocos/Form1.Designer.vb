<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        cmdConectar = New Button()
        cmdDesconectar = New Button()
        cmdFoco1 = New Button()
        cmdFoco2 = New Button()
        cmdFoco3 = New Button()
        Label1 = New Label()
        Label2 = New Label()
        cmbPuerto = New ComboBox()
        cmbVelocidad = New ComboBox()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        humedad = New TextBox()
        temperaturac = New TextBox()
        temperaturaf = New TextBox()
        f = New TextBox()
        c = New TextBox()
        Label7 = New Label()
        Label8 = New Label()
        ProgressBar1 = New ProgressBar()
        monitoreo = New TextBox()
        Timer1 = New Timer(components)
        SuspendLayout()
        ' 
        ' cmdConectar
        ' 
        cmdConectar.Location = New Point(375, 32)
        cmdConectar.Name = "cmdConectar"
        cmdConectar.Size = New Size(183, 74)
        cmdConectar.TabIndex = 0
        cmdConectar.Text = "Conectar"
        cmdConectar.UseVisualStyleBackColor = True
        ' 
        ' cmdDesconectar
        ' 
        cmdDesconectar.Location = New Point(607, 32)
        cmdDesconectar.Name = "cmdDesconectar"
        cmdDesconectar.Size = New Size(184, 74)
        cmdDesconectar.TabIndex = 1
        cmdDesconectar.Text = "Desconectar"
        cmdDesconectar.UseVisualStyleBackColor = True
        ' 
        ' cmdFoco1
        ' 
        cmdFoco1.Location = New Point(77, 146)
        cmdFoco1.Name = "cmdFoco1"
        cmdFoco1.Size = New Size(185, 84)
        cmdFoco1.TabIndex = 2
        cmdFoco1.Text = "Foco 1"
        cmdFoco1.UseVisualStyleBackColor = True
        ' 
        ' cmdFoco2
        ' 
        cmdFoco2.Location = New Point(77, 259)
        cmdFoco2.Name = "cmdFoco2"
        cmdFoco2.Size = New Size(185, 81)
        cmdFoco2.TabIndex = 3
        cmdFoco2.Text = "Foco 2"
        cmdFoco2.UseVisualStyleBackColor = True
        ' 
        ' cmdFoco3
        ' 
        cmdFoco3.Location = New Point(77, 360)
        cmdFoco3.Name = "cmdFoco3"
        cmdFoco3.Size = New Size(188, 78)
        cmdFoco3.TabIndex = 4
        cmdFoco3.Text = "Foco 3"
        cmdFoco3.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(56, 38)
        Label1.Name = "Label1"
        Label1.Size = New Size(73, 25)
        Label1.TabIndex = 5
        Label1.Text = "Puerto: "
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(56, 81)
        Label2.Name = "Label2"
        Label2.Size = New Size(93, 25)
        Label2.TabIndex = 6
        Label2.Text = "Velocidad:"
        ' 
        ' cmbPuerto
        ' 
        cmbPuerto.FormattingEnabled = True
        cmbPuerto.Location = New Point(167, 38)
        cmbPuerto.Name = "cmbPuerto"
        cmbPuerto.Size = New Size(95, 33)
        cmbPuerto.TabIndex = 8
        ' 
        ' cmbVelocidad
        ' 
        cmbVelocidad.FormattingEnabled = True
        cmbVelocidad.Location = New Point(167, 81)
        cmbVelocidad.Name = "cmbVelocidad"
        cmbVelocidad.Size = New Size(95, 33)
        cmbVelocidad.TabIndex = 9
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(320, 134)
        Label3.Name = "Label3"
        Label3.Size = New Size(91, 25)
        Label3.TabIndex = 10
        Label3.Text = "Humedad"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(320, 199)
        Label4.Name = "Label4"
        Label4.Size = New Size(155, 25)
        Label4.TabIndex = 11
        Label4.Text = "Sensacion Termica"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(568, 132)
        Label5.Name = "Label5"
        Label5.Size = New Size(133, 25)
        Label5.TabIndex = 12
        Label5.Text = "Temperatura °C"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(568, 199)
        Label6.Name = "Label6"
        Label6.Size = New Size(131, 25)
        Label6.TabIndex = 13
        Label6.Text = "Temperatura °F"
        ' 
        ' humedad
        ' 
        humedad.Location = New Point(417, 132)
        humedad.Name = "humedad"
        humedad.Size = New Size(104, 31)
        humedad.TabIndex = 14
        ' 
        ' temperaturac
        ' 
        temperaturac.Location = New Point(708, 134)
        temperaturac.Name = "temperaturac"
        temperaturac.Size = New Size(111, 31)
        temperaturac.TabIndex = 15
        ' 
        ' temperaturaf
        ' 
        temperaturaf.Location = New Point(708, 199)
        temperaturaf.Name = "temperaturaf"
        temperaturaf.Size = New Size(111, 31)
        temperaturaf.TabIndex = 16
        ' 
        ' f
        ' 
        f.Location = New Point(361, 293)
        f.Name = "f"
        f.Size = New Size(80, 31)
        f.TabIndex = 18
        ' 
        ' c
        ' 
        c.Location = New Point(361, 243)
        c.Name = "c"
        c.Size = New Size(80, 31)
        c.TabIndex = 17
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(325, 245)
        Label7.Name = "Label7"
        Label7.Size = New Size(30, 25)
        Label7.TabIndex = 19
        Label7.Text = "°C"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(327, 296)
        Label8.Name = "Label8"
        Label8.Size = New Size(28, 25)
        Label8.TabIndex = 20
        Label8.Text = "°F"
        ' 
        ' ProgressBar1
        ' 
        ProgressBar1.Location = New Point(537, 259)
        ProgressBar1.Name = "ProgressBar1"
        ProgressBar1.Size = New Size(282, 65)
        ProgressBar1.TabIndex = 21
        ' 
        ' monitoreo
        ' 
        monitoreo.Location = New Point(336, 360)
        monitoreo.Multiline = True
        monitoreo.Name = "monitoreo"
        monitoreo.ScrollBars = ScrollBars.Both
        monitoreo.Size = New Size(481, 200)
        monitoreo.TabIndex = 22
        ' 
        ' Timer1
        ' 
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(871, 585)
        Controls.Add(monitoreo)
        Controls.Add(ProgressBar1)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(f)
        Controls.Add(c)
        Controls.Add(temperaturaf)
        Controls.Add(temperaturac)
        Controls.Add(humedad)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(cmbVelocidad)
        Controls.Add(cmbPuerto)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(cmdFoco3)
        Controls.Add(cmdFoco2)
        Controls.Add(cmdFoco1)
        Controls.Add(cmdDesconectar)
        Controls.Add(cmdConectar)
        Name = "Form1"
        Text = "Focos"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents cmdConectar As Button
    Friend WithEvents cmdDesconectar As Button
    Friend WithEvents cmdFoco1 As Button
    Friend WithEvents cmdFoco2 As Button
    Friend WithEvents cmdFoco3 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents cmbPuerto As ComboBox
    Friend WithEvents cmbVelocidad As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents humedad As TextBox
    Friend WithEvents temperaturac As TextBox
    Friend WithEvents temperaturaf As TextBox
    Friend WithEvents f As TextBox
    Friend WithEvents c As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents monitoreo As TextBox
    Friend WithEvents Timer1 As Timer

End Class
