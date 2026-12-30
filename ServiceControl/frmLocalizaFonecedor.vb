Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb

Public Class frmLocalizaFonecedor
    Dim PrimeiroClique As Boolean
    Dim ImagemCliente As Image

    Private Sub frmLocalizaCliente_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        DataGridView1.Rows.Clear()

        DataGridView1.DefaultCellStyle.Font = New Font("Tahoma", 12)

        '---inclui colunas no controle DataGridView---
        DataGridView1.Columns.Add("001", "Código Interno")
        DataGridView1.Columns.Add("002", "Empresa")
        DataGridView1.Columns.Add("003", "Endereço")
        DataGridView1.Columns.Add("004", "Bairro")
        DataGridView1.Columns.Add("005", "Tel 1")
        DataGridView1.Columns.Add("006", "Tel 2")
        DataGridView1.Columns.Add("007", "Email")

        dtViewContato.Columns.Add("001", "Contato")
        dtViewContato.Columns.Add("002", "Ramal")
        dtViewContato.Columns.Add("003", "Celular")
        dtViewContato.Columns.Add("004", "email")

        lblCodInt.Text = ""
        lblNome.Text = ""
        lblEndereço.Text = ""
        lblTelefone1.Text = ""

        'so.Cliente.CodigoInterno = ""
        'so.Cliente.Nome = ""
        'so.Cliente.Endereco = ""
        'so.Cliente.Telefone1 = ""
        'so.Cliente.Telefone2 = ""
        'so.Cliente.Email = ""
        'so.Cliente.Contato = ""

        Me.Text = so.NomeEmpresa

    End Sub

    Private Function SelectFornecedor(ByVal strSearch As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        Dim str As String

        str = "SELECT * From tblFornecedor WHERE FornecedorID LIKE '%" + strSearch + "%' or FornecedorCNPJ LIKE '%" + strSearch + "%' or FornecedorNomeFantasia LIKE '%" + strSearch + "%'"

        Try

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                DataGridView1.Rows.Add( _
                                       dr("FornecedorID").ToString, _
                                       dr("FornecedorNomeFantasia").ToString, _
                                       dr("FornecedorNomeRua").ToString + ", nº " + dr("FornecedorNumeroRua").ToString, _
                                       dr("FornecedorBairro").ToString, _
                                       dr("FornecedorTelefone1").ToString, _
                                       dr("FornecedorTelefone2").ToString, _
                                       dr("FornecedorEmail").ToString _
                                       )


            End While
            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog(str)
            Call GeraLog("[SelectFornecedor] (exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Private Function SelectContatoFornecedor(ByVal strSearch As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        Dim str As String

        str = "SELECT * From tblFornecdorContato WHERE FornecedorID = " + strSearch

        Try

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                dtViewContato.Rows.Add( _
                                       dr("FornecedorNomeContato").ToString, _
                                       dr("FornecedorRamal").ToString, _
                                       dr("FornecedorCelular").ToString, _
                                       dr("FornecedorEmail").ToString _
                                       )


            End While
            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog(str)
            Call GeraLog("[SelectContatoFornecedor] (exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    Private Sub txtCliNome_Click(sender As Object, e As System.EventArgs) Handles txtLocalizaFornecedor.Click
        If PrimeiroClique = False Then txtLocalizaFornecedor.Text = ""
        PrimeiroClique = True
    End Sub

    Sub ZebrarGrid(ByVal DataGrid As DataGridView)
        ' ZebrarGrid(DataGridView1)
        For Each Linha As DataGridViewRow In DataGrid.Rows
            If (Linha.Index Mod 2) = 0 Then
                For colunas As Integer = 0 To (DataGrid.ColumnCount - 1)
                    Linha.Cells(colunas).Style.BackColor = Color.LightGray 'Cyan 'defina a cor desejada.
                Next
            End If
        Next
    End Sub

    Private Sub btOk_Click(sender As System.Object, e As System.EventArgs) Handles btOk.Click
        Me.Close()
    End Sub

    Private Sub txtCliNome_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtLocalizaFornecedor.KeyPress
        txtLocalizaFornecedor.ForeColor = Color.Black
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

        Dim StrClienteID As String = String.Empty
        Dim iRet As Integer

        Try
            StrClienteID = DataGridView1.Rows(e.RowIndex).Cells(0).Value

            lblCodInt.Text = so.FormataOS(DataGridView1.Rows(e.RowIndex).Cells(0).Value)
            lblNome.Text = "Nome      : " + DataGridView1.Rows(e.RowIndex).Cells(1).Value
            lblEndereço.Text = "Endereço  : " + DataGridView1.Rows(e.RowIndex).Cells(2).Value
            lblTelefone1.Text = "Telefone 1: " + DataGridView1.Rows(e.RowIndex).Cells(4).Value + " - Telefone 2: " + DataGridView1.Rows(e.RowIndex).Cells(5).Value

            dtViewContato.Rows.Clear()

            iRet = SelectContatoFornecedor(DataGridView1.Rows(e.RowIndex).Cells(0).Value)

        Catch ex As Exception

        End Try

    End Sub

    Private Sub btLocaliza_Click(sender As System.Object, e As System.EventArgs) Handles btLocaliza.Click
        Dim iRet As Integer

        DataGridView1.Rows.Clear()
        dtViewContato.Rows.Clear()

        txtLocalizaFornecedor.ForeColor = Color.Black

        iRet = SelectFornecedor(txtLocalizaFornecedor.Text)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet))
            Exit Sub
        End If

        ZebrarGrid(DataGridView1)
    End Sub

    Private Sub txtLocalizaFornecedor_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtLocalizaFornecedor.TextChanged

    End Sub
End Class