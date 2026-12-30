'Imports System.Drawing.Printing
'The Report.NET library contains classes that generate precise PDF documents. It's written in C# for the .NET platform. ASP.NET can be used to create dynamic PDF-response pages.
Imports System
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports Microsoft.VisualBasic.PowerPacks.Printing.PrintForm 'Para PrintForm

Imports System.IO
Imports System.IO.File 'Fornece métodos estáticos para criar , copiar , mover e abrir arquivos. 
Imports System.IO.Directory 'Expõe métodos estáticos para criar , mover , enumerar diretórios e subdiretórios.

Imports System.Windows.Forms.ListBox

Public Class frmBackupDataBase

    Private Sub frmBackupTblCliente_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btStart_Click(sender As System.Object, e As System.EventArgs) Handles btStart.Click
        Dim iRet As Integer
        Dim strNomeBackup As String
        Dim strCamninhoBackup As String = String.Empty

        Try
            MkDir("BackupDB")
        Catch ex As Exception

        End Try

        Try

            btStart.Enabled = False

            lblWarning.Text = "Aguarde..."
            lblWarning.Update()


            lbmsg.Items.Add("Iniciando o backup....")
            lbmsg.Update()

            strNomeBackup = so.GeraNomeArquivoBackup("dbEdTecnica")
            lbmsg.Update()

            lbmsg.Items.Add("Nome do arquivo de backup -> " + strNomeBackup)
            lbmsg.Update()

            iRet = BackupDatabase(strNomeBackup)

            lbmsg.Items.Add("Resultado do processamento -> " + TrataRetorno(iRet))

            If iRet = CodigoRetorno.Sucesso Then
                iRet = LeCaminhoBackupDatabase(strNomeBackup, strCamninhoBackup)
                If iRet = CodigoRetorno.Sucesso Then
                    lbmsg.Items.Add("Arquivo " + strNomeBackup + " gerado com sucesso em:")

                    lbmsg.Items.Add(strCamninhoBackup)
                    lblWarning.Text = "Finalizado com Sucesso!!"
                    txtNomeArquivo.Text = strNomeBackup
                    txtCamArqui.Text = strCamninhoBackup

                    Call GeraLog("[Info] Backup finalizado com sucesso!!")
                    Call GeraLog("[Info] Nome do arquivo de backup: " + strNomeBackup)
                    Call GeraLog("[Info] Caminho do arquivo de backup: " + strCamninhoBackup)

                Else
                    lblWarning.Text = "Finalizado com Erro!!"
                    MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
                End If

            Else
                lblWarning.Text = "Finalizado com Erro!!"
                lbmsg.Items.Add("Erro ao gerar o backup")
            End If
        Catch ex As Exception
            Call GeraLog("[Erro] (exception) frmBackupDataBase.btStart_Click() -> " + ex.ToString)
        End Try


    End Sub

    Private Sub btOpen_Click(sender As System.Object, e As System.EventArgs) Handles btOpen.Click

        Try
            Shell("explorer " + Path.GetDirectoryName(txtCamArqui.Text))
        Catch ex As Exception

        End Try

    End Sub
End Class