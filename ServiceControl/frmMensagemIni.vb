Imports System
Imports System.IO
Imports System.IO.File 'Fornece métodos estáticos para criar , copiar , mover e abrir arquivos. 
Imports System.IO.Directory 'Expõe métodos estáticos para criar , mover , enumerar diretórios e subdiretórios.
Imports System.Management

Public Class frmMensagemIni

    Private Sub btOk_Click(sender As System.Object, e As System.EventArgs) Handles btOk.Click
        frmConfig.ShowDialog()
        Me.Close()
    End Sub

    Private Sub frmMensagemIni_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        txtContato.Text = "decio.goncalves@outlook.com" & vbCrLf
        txtContato.Text += "WhatsApp: 95628-3377 (somente mensagem)" & vbCrLf

        Try
            'Pega número de série do HD
            Dim DriveInfo As ClsDriveInfo.enCdRomInfo
            Dim driveApp As String = Application.StartupPath
            driveApp = Path.GetPathRoot(driveApp)

            DriveInfo = ClsDriveInfo.GetDriveInfo(driveApp)

            txtSerialHD.Text = DriveInfo.strSn
        Catch ex As Exception

        End Try
    End Sub

    Private Sub RectangleShape1_Click(sender As System.Object, e As System.EventArgs) Handles RectangleShape1.Click

    End Sub
End Class