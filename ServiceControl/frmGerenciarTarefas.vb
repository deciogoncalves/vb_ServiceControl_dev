'The Report.NET library contains classes that generate precise PDF documents. It's written in C# for the .NET platform. ASP.NET can be used to create dynamic PDF-response pages.
Imports System
Imports System.IO
Imports System.IO.File 'Fornece métodos estáticos para criar , copiar , mover e abrir arquivos. 
Imports System.IO.Directory 'Expõe métodos estáticos para criar , mover , enumerar diretórios e subdiretórios.
Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports ServiceControl.ClsProperties

Public Class frmGerenciarTarefas

    Private Sub frmGerenciarTarefas_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        DataGridView_OS.Rows.Clear()
        DataGridView_Tecnicos.Rows.Clear()
        DataGridView_Lista_Tarefas.Rows.Clear()

        Call InicializaDBGrid()
        Call PreecheDBGrid(False)
        Call PreencheDBGridUsuario()
    End Sub

    Private Sub InicializaDBGrid()

        'DBGrid OS abertas
        DataGridView_OS.Rows.Clear()

        DataGridView_OS.DefaultCellStyle.Font = New Font("Tahoma", 12)

        '---inclui colunas no controle DataGridView---
        DataGridView_OS.Columns.Add("001", "OS")
        DataGridView_OS.Columns.Add("002", "Equipamento")
        DataGridView_OS.Columns.Add("003", "Modelo")
        DataGridView_OS.Columns.Add("004", "Fabricante")
        DataGridView_OS.Columns.Add("005", "Técnico Responsável")


        'DataGrid com o nome dos técnicos disponíveis

        DataGridView_Tecnicos.Rows.Clear()

        DataGridView_Tecnicos.DefaultCellStyle.Font = New Font("Tahoma", 12)
        DataGridView_Tecnicos.Columns.Add("001", "CodInt")
        DataGridView_Tecnicos.Columns.Add("002", "Nome")
        'dtTecnicos.Columns.Add("003", "Celular")
        'dtTecnicos.Columns.Add("004", "email")

        'DBGrid com as atrefas atuais dos técnicos
        DataGridView_Lista_Tarefas.Rows.Clear()

        DataGridView_Lista_Tarefas.DefaultCellStyle.Font = New Font("Tahoma", 12)

        '---inclui colunas no controle DataGridView---
        'DataGridView_Lista_Tarefas.Columns.Add("001", "CodInt")
        DataGridView_Lista_Tarefas.Columns.Add("002", "Nome")
        DataGridView_Lista_Tarefas.Columns.Add("003", "OS")
        DataGridView_Lista_Tarefas.Columns.Add("004", "Equipamento")
        DataGridView_Lista_Tarefas.Columns.Add("005", "Modelo")
        DataGridView_Lista_Tarefas.Columns.Add("006", "Fabricante")
        DataGridView_Lista_Tarefas.Columns.Add("007", "Status")

    End Sub


    Private Function PreecheDBGrid(ByVal bMostraTodasOS As Boolean) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor

        Dim dr As SqlDataReader 'Colocar no construtor
        Try
            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

        Catch ex As Exception
            Call GeraLog("[frmMain](PreencheListView) Exception ->  " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try


        Dim strQueryAux As String = String.Empty

        Dim strQueryPrincipal = "SELECT * From tbEquipamentosOS " _
                     & "INNER JOIN EquipamentoMarca ON (tbEquipamentosOS.Equip_Fabricante = EquipamentoMarca.tbl_ID) " _
                     & "INNER JOIN tbCliente ON (tbEquipamentosOS.ClienteID = tbCliente.ClienteCodigoInterno ) " _
                     & "INNER JOIN EquipamentoModelo ON (tbEquipamentosOS.Equip_Modelo =  EquipamentoModelo.tbl_ID) " _
                     & "INNER JOIN EquipamentoTipo ON (tbEquipamentosOS.Equip_Tipo = EquipamentoTipo.tbl_ID) " _
                     & "INNER JOIN EquipamentoStatusDescricao on (tbEquipamentosOS.EquipamentoStatus = EquipamentoStatusDescricao.EquipamentoStatusCod) "

        If bMostraTodasOS = False Then
            strQueryAux = "Where EquipamentoStatus = (" + CStr(StatusOS.EQUIPAMENTO_AGUARDANDO_ORCAMENTO) + ") And (OsFinalizadaPor IS NULL or OsFinalizadaPor = '')"
        Else
            strQueryAux = "Where EquipamentoStatus = 1 Or EquipamentoStatus = 2 Or EquipamentoStatus = 3 Or EquipamentoStatus = 4 Or EquipamentoStatus = 5 Or EquipamentoStatus = 6"

        End If

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()


                DataGridView_OS.Rows.Add( _
                                      dr("EquipamentoOS").ToString, _
                                      dr("TipoEquipamento").ToString, _
                                      dr("ModeloEquipamento").ToString, _
                                      dr("MarcaEquipamento").ToString, _
                                      dr("OSFinalizadaPor").ToString _
                                      )

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[frmGerenciarTarefas] (PreencheListView) (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Private Function PreencheDBGridUsuario() As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim pUser As String
        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String

            str = "Select * From tblUsuarios WHERE UserTecnico = 1"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                pUser = dr("usuarioNome").ToString 'Achou o usuário

                DataGridView_Tecnicos.Rows.Add( _
                                     dr("usuarioID").ToString, _
                                     dr("usuarioNome").ToString _
                                     )

            End While
            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[SelectUser] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.UsuarioNaoEncontrado
    End Function

    Private Sub DataGridView1_CellContentClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView_OS.CellContentClick
        Try
            txtOS.Text = DataGridView_OS.Rows(e.RowIndex).Cells(0).Value
        Catch ex As Exception
            Call GeraLog(" [frmGerenciarTarefas] (DataGridView1) (Exception) -> " + ex.ToString)
        End Try

    End Sub

    Private Sub dtTecnicos_CellContentClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView_Tecnicos.CellContentClick

        Try
            txtUser.Text = DataGridView_Tecnicos.Rows(e.RowIndex).Cells(1).Value
            DataGridView_Lista_Tarefas.Rows.Clear()
            Call PreencheDBGrigTarefasTec()
        Catch ex As Exception
            Call GeraLog(" [frmGerenciarTarefas] (dtTecnicos) (Exception) -> " + ex.ToString)
        End Try

    End Sub

    Private Function PreencheDBGrigTarefasTec() As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor

        If txtUser.Text = "" Then Return 0

        Dim dr As SqlDataReader 'Colocar no construtor
        Dim strConnTemp As String = ""
        Try
            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

        Catch ex As Exception
            Call GeraLog("[frmMain](PreencheListView) Exception ->  " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try


        Dim strQueryAux As String = String.Empty

        Dim strQueryPrincipal = "SELECT * From tbEquipamentosOS " _
                     & "INNER JOIN EquipamentoMarca ON (tbEquipamentosOS.Equip_Fabricante = EquipamentoMarca.tbl_ID) " _
                     & "INNER JOIN tbCliente ON (tbEquipamentosOS.ClienteID = tbCliente.ClienteCodigoInterno ) " _
                     & "INNER JOIN EquipamentoModelo ON (tbEquipamentosOS.Equip_Modelo =  EquipamentoModelo.tbl_ID) " _
                     & "INNER JOIN EquipamentoTipo ON (tbEquipamentosOS.Equip_Tipo = EquipamentoTipo.tbl_ID) " _
                     & "INNER JOIN EquipamentoStatusDescricao on (tbEquipamentosOS.EquipamentoStatus = EquipamentoStatusDescricao.EquipamentoStatusCod)"

        strQueryAux = " Where (EquipamentoStatus = 1 Or EquipamentoStatus = 2 Or EquipamentoStatus = 3 Or EquipamentoStatus = 4 Or EquipamentoStatus = 5 Or EquipamentoStatus = 6) and OsFinalizadaPor = '" + txtUser.Text + "'  Order By EquipamentoOS ASC"

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)

            strConnTemp = cmd.CommandText

            dr = cmd.ExecuteReader


            While dr.Read()


                DataGridView_Lista_Tarefas.Rows.Add( _
                                      dr("OSFinalizadaPor").ToString, _
                                      dr("EquipamentoOS").ToString, _
                                      dr("TipoEquipamento").ToString, _
                                      dr("ModeloEquipamento").ToString, _
                                      dr("MarcaEquipamento").ToString, _
                                      dr("EquipamentoStatusDescricao").ToString _
                                                   )
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[frmGerenciarTarefas] (PreencheDBGrigTarefasTec) (Exception) -> " + ex.ToString)
            Call GeraLog("Query -> " + strConnTemp)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Private Sub DataGridView_Lista_Tarefas_CellContentClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView_Lista_Tarefas.CellContentClick

        Try
            txtOS.Text = DataGridView_Lista_Tarefas.Rows(e.RowIndex).Cells(1).Value
        Catch ex As Exception
            Call GeraLog(" [frmGerenciarTarefas] (DataGridView_Lista_Tarefas) (Exception) -> " + ex.ToString)
        End Try

    End Sub

    Private Sub rbOSSingle_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbOSSingle.CheckedChanged
        DataGridView_OS.Rows.Clear()
        Call PreecheDBGrid(False) 'Mostra somente as OS que não tem um técnico atribuido
    End Sub

    Private Sub rbOSAll_CheckedChanged_1(sender As System.Object, e As System.EventArgs) Handles rbOSAll.CheckedChanged
        DataGridView_OS.Rows.Clear()
        Call PreecheDBGrid(True) 'Mostra todas as OS mesmo que já tenha um técnico atribuido
    End Sub

    Private Sub btExcluir_Click(sender As System.Object, e As System.EventArgs) Handles btExcluir.Click

        Dim iRet As Integer


        If txtOS.Text = "" Then MsgBox("Selecione uma Ordem de Serviço primeiro", MsgBoxStyle.Critical) : Exit Sub

        If so.UserAdmin = False Then
            MsgBox("Somente o administrador do sistema pode executar esta ação.", MsgBoxStyle.Critical) : Exit Sub
        End If

        If MsgBox("Tem Certeza que deseja excluir a Ordem de Serviço " + txtOS.Text + " ? Ação não podera ser desfeita.", MsgBoxStyle.YesNo, "Excluir OS") = MsgBoxResult.Yes Then
            'Altera o Status da OS par '0' -> Excluida mas não apaga do sistema
            If iRet = CodigoRetorno.Sucesso Then UpdateStatusOS(txtOS.Text, 0)
        Else
            Exit Sub
        End If

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical) : Exit Sub
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        End If

    End Sub

    Private Sub pSave_Click(sender As System.Object, e As System.EventArgs) Handles pSave.Click

    End Sub

    Private Sub pSave_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseUp
        Dim iRet As Integer

        If txtOS.Text = "" Then MsgBox("Selecione uma Ordem de Serviço", MsgBoxStyle.Critical) : Exit Sub
        If txtUser.Text = "" Then MsgBox("Selecione um usuário para executar o serviço", MsgBoxStyle.Critical) : Exit Sub

        iRet = UpdateUserOS(txtOS.Text.Trim, txtUser.Text.Trim)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        End If

        DataGridView_OS.Rows.Clear()
        DataGridView_Tecnicos.Rows.Clear()
        DataGridView_Lista_Tarefas.Rows.Clear()

        'Call InicializaDBGrid()
        If rbOSSingle.Checked = True Then
            Call PreecheDBGrid(False)
        Else
            Call PreecheDBGrid(True)
        End If

        Call PreencheDBGridUsuario()
    End Sub

    'Botao Printer
    Private Sub pPrinter_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseDown
        Call PosXY(pPrinter.Location.X + 5, pPrinter.Location.Y + 5, pPrinter)
    End Sub

    Private Sub pPrinter_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseUp
        Call PosXY(pPrinter.Location.X - 5, pPrinter.Location.Y - 5, pPrinter)

        If txtOS.Text = "" Then MsgBox("Selecione uma Ordem Serviço antes de imprimir.", MsgBoxStyle.Critical) : Exit Sub

        Try
            Dim frm As New frmPrint
            frm.txtD01.Text = "Orçamento"
            frm.lblOS.Text = txtOS.Text
            frm.txtTotal.Text = "0,00"
            frm.ShowDialog()
            frm = Nothing
        Catch ex As Exception

        End Try
    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub


    Private Sub pSave_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseDown
        Call PosXY(pSave.Location.X + 5, pSave.Location.Y + 5, pSave)
    End Sub

    Private Sub pPrinter_Click(sender As System.Object, e As System.EventArgs) Handles pPrinter.Click

    End Sub
End Class