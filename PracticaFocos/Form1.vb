Imports System.IO.Ports
Imports System.IO
Imports System.Net

Public Class Form1
    'DECLARACION DE VARIABLES GLOBALES DE CLASE
    Dim band11 As Boolean = False 'apagado
    Dim band12 As Boolean = False 'apagado
    Dim band13 As Boolean = False 'apagado

    Dim recibearduino As String 'Linea con los datos del sensor'

    'declaramos el objeto para el puerto serial
    Dim SerialPort1 As New IO.Ports.SerialPort("COM6", 9600, IO.Ports.Parity.None, 8, IO.Ports.StopBits.One)

    Private Sub frmPanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cargarCombos()
        Timer1.Interval = 16000 ' 16 segundos para cumplir con el límite de ThingSpeak
    End Sub

    Private Sub cargarCombos()
        Dim puertos() As String = {"COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9"}
        Dim velocidad() As String = {"9600", "19200", "57600"}

        For Each item As String In puertos
            cmbPuerto.Items.Add(item)
        Next
        cmbPuerto.SelectedIndex = 3 ' COM4 por defecto

        For Each item As String In velocidad
            cmbVelocidad.Items.Add(item)
        Next
        cmbVelocidad.SelectedIndex = 0
    End Sub

    Private Sub cmdConectar_Click(sender As Object, e As EventArgs) Handles cmdConectar.Click
        SerialPort1.PortName = cmbPuerto.Text
        SerialPort1.BaudRate = cmbVelocidad.Text
        SerialPort1.DataBits = 8
        SerialPort1.Parity = Parity.None
        SerialPort1.StopBits = StopBits.One
        SerialPort1.Handshake = Handshake.None
        SerialPort1.Encoding = System.Text.Encoding.Default
        SerialPort1.Open()
        Timer1.Start()
        MsgBox("Conexión establecida")
    End Sub

    Private Sub cmdDesconectar_Click(sender As Object, e As EventArgs) Handles cmdDesconectar.Click
        If SerialPort1.IsOpen = True Then
            SerialPort1.Close()
            Timer1.Stop()
            MsgBox("Conexión finalizada")
        End If
    End Sub

    Private Sub cmdFoco1_Click(sender As Object, e As EventArgs) Handles cmdFoco1.Click
        If SerialPort1.IsOpen Then
            If band11 = False Then
                SerialPort1.Write("1")
                band11 = True
                cmdFoco1.BackColor = Color.Red
            Else
                SerialPort1.Write("1")
                band11 = False
                cmdFoco1.BackColor = Color.Yellow
            End If
        Else
            MsgBox("No se ha conectado el Arduino")
        End If
    End Sub

    Private Sub cmdFoco2_Click(sender As Object, e As EventArgs) Handles cmdFoco2.Click
        If SerialPort1.IsOpen Then
            If band12 = False Then
                SerialPort1.Write("2")
                band12 = True
                cmdFoco2.BackColor = Color.Green
            Else
                SerialPort1.Write("2")
                band12 = False
                cmdFoco2.BackColor = Color.Gray
            End If
        Else
            MsgBox("No se ha conectado el Arduino")
        End If
    End Sub

    Private Sub cmdFoco3_Click(sender As Object, e As EventArgs) Handles cmdFoco3.Click
        If SerialPort1.IsOpen Then
            If band13 = False Then
                SerialPort1.Write("3")
                band13 = True
                cmdFoco3.BackColor = Color.Green
            Else
                SerialPort1.Write("3")
                band13 = False
                cmdFoco3.BackColor = Color.Gray
            End If
        Else
            MsgBox("No se ha conectado el Arduino")
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Try
            recibearduino = SerialPort1.ReadLine()
            humedad.Text = Trim(Mid(recibearduino, 5, 5))
            temperaturac.Text = Trim(Mid(recibearduino, 16, 5))
            temperaturaf.Text = Trim(Mid(recibearduino, 25, 5))
            c.Text = Trim(Mid(recibearduino, 53, 5))
            f.Text = Trim(Mid(recibearduino, 62, 5))

            If Val(temperaturac.Text) > 0 Then
                ProgressBar1.Value = Val(temperaturac.Text)
            End If

            If Val(temperaturac.Text) > 25 Then
                If band11 = False Then
                    cmdFoco1.PerformClick()
                    band11 = True
                End If
            Else
                If band11 = True Then
                    cmdFoco1.PerformClick()
                    band11 = False
                End If
            End If

            monitoreo.AppendText(recibearduino + vbCrLf)

            ' Envío a ThingSpeak
            EnviarThingSpeak(humedad.Text, temperaturac.Text, temperaturaf.Text, c.Text, f.Text)

        Catch ex As Exception
            MsgBox("Error al leer el serial: " & ex.Message)
        End Try
    End Sub

    Private Sub EnviarThingSpeak(humedad As String, tempC As String, tempF As String, sensC As String, sensF As String)
        Try
            Dim url As String = "https://api.thingspeak.com/update?api_key=MOZB8JRM3EWURKAI" &
                                "&field1=" & humedad &
                                "&field2=" & tempC &
                                "&field3=" & tempF &
                                "&field4=" & sensC &
                                "&field5=" & sensF

            Dim cliente As New WebClient()
            Dim respuesta As String = cliente.DownloadString(url)
            monitoreo.AppendText("ThingSpeak: " & respuesta & vbCrLf)
        Catch ex As Exception
            MsgBox("Error al enviar a ThingSpeak: " & ex.Message)
        End Try
    End Sub
End Class
