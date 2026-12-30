Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports ServiceControl.ClsProperties

Public Class frmToolStripDemo

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        Call CallStoreProcInsertItem("", "")
    End Sub

    Private Function CallStoreProcInsertItem(ByVal strCodEAN As String, ByVal StrDesc As String) As Integer

        Dim strConnTemp As String = ""

        Try
            Using con As New SqlConnection(so.StringConnection)

                'Using com As New SqlCommand("InserirItemEstoque", con)
                Using com As New SqlCommand("EXECUTE InserirItemEstoque '7890000012','Teste Create Procedure'", con)

                    strConnTemp = com.CommandText

                    'com.CommandType = CommandType.StoredProcedure
                    'com.Parameters.Add(New SqlParameter(@CodEan))
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
            'End Using
        Catch ex As Exception
            Call GeraLog(strConnTemp)
            Call GeraLog("[CallStoreProcInsertItem] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Private Sub frmToolStripDemo_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Call FormataListView(lvProduct)

        DataGridView1.Rows.Clear()

        DataGridView1.DefaultCellStyle.Font = New Font("Tahoma", 12)

        '---inclui colunas no controle DataGridView---
        DataGridView1.Columns.Add("001", "ID")
        DataGridView1.Columns.Add("002", "Codigo Item")
        DataGridView1.Columns.Add("003", "Descrição")
        DataGridView1.Columns.Add("004", "Preço de Custo")
        DataGridView1.Columns.Add("005", "Quantidade")
        DataGridView1.Columns.Add("006", "Qtde Mínima")
        DataGridView1.Columns.Add("007", "Gaveta")
        DataGridView1.Columns.Add("008", "Fornecedor")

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

    Public Sub FormataListView(ByVal lv As ListView, Optional ByVal bRedimenciona As Boolean = False)

        lv.Clear()

        'define o modo de exibição do listview
        lv.View = View.Details

        ' permite o usuario editar o item
        'ListView1.LabelEdit = True

        ' permite o usuario rearranjar as colunas
        lv.AllowColumnReorder = False

        ' exibe as caixas de marcacao (check boxes.)
        'ListView1.CheckBoxes = True

        ' seleciona um item e subitem quando a seleção é feita
        lv.FullRowSelect = True

        ' exibe as linhas
        lv.GridLines = True

        ' ordena os itens na list na ordem ascendente
        'lv.Sorting = SortOrder.Descending '.Ascending

        '--------------------------------------------------------------------
        'Cria os campos com o nome das colunas.
        ' Cria coluna para os itens e subitens
        'Else

        lvProduct.Columns.Add("S", 27, HorizontalAlignment.Center)
        lvProduct.Columns.Add("Codigo Item", 70, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Descrição", 250, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Preço Custo", 140, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Quantidade", 150, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Qtde Mínima", 100, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Gaveta", 100, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Fornecedor", 100, HorizontalAlignment.Left)

        If bRedimenciona = False Then Exit Sub

        'Redimenciona as colunas do LV
        For Each lc As ColumnHeader In lvProduct.Columns
            lc.Width = -1
        Next

        Try 'Seleciona a primeira linha do ListBox
            lvProduct.Items(lvProduct.Items.Count).Selected = True
        Catch ex As Exception

        End Try

    End Sub

    Private Sub ToolStripButton3_Click(sender As System.Object, e As System.EventArgs) Handles ToolStripButton3.Click
        If tsSearch.Text = String.Empty Then
            MsgBox("Digite o código ou descrição de um item.", MsgBoxStyle.Critical)
            tsSearch.Focus()
            Exit Sub
        End If

        Call FormataListView(lvProduct)
        Call PreencheListView(sQuery.CONSULTA_OS)


    End Sub

    Private Sub LoadPic(ByVal strCodeBar As String)
        '  Call LoadPic(txtSearch.Text)
        Dim strPath As String = Application.StartupPath + "\Temp\"

        Dim imgCli As Image = picFotoPro.Image
        Dim iRet As Integer
        iRet = LoadPictureProd(strCodeBar, imgCli)

        If iRet <> CodigoRetorno.Sucesso Then

            Call GeraLog("[LoadPic] (iRet) -> " + TrataRetorno(iRet).ToString)
        End If

        Try
            picFotoPro.Image = imgCli
        Catch ex As Exception

        End Try
    End Sub
    Private Function PreencheListView(ByVal iQuery As Integer) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Dim strQueryAux As String = String.Empty
        Dim ICONE As Integer = 0

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            'Dim strQueryPrincipal As String = "SELECT * From tblControleEstoque INNER JOIN tblFornecedor ON (tblControleEstoque.FornecedorID = tblFornecedor.FornecedorID) "
            'strQueryAux = "WHERE CodigoItem LIKE '%" + txtSearch.Text + "%' or DescricaoItem LIKE '%" + txtSearch.Text + "%' "

            Dim strQueryPrincipal As String = "SELECT * From tblControleEstoque "
            strQueryAux = "WHERE CodigoItem LIKE '%" + tsSearch.Text + "%' or DescricaoItem LIKE '%" + tsSearch.Text + "%' "

            Call GeraLog("[frmControleEstoqueView] (PreencheListView) -> " + strQueryPrincipal + strQueryAux)

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                '0=Verde
                '1=Laranja
                '2=Vermelho
                Debug.Print("Qtde Estoque: " + dr("QtdeEstoque").ToString)
                Debug.Print("Qtde Minima: " + dr("QtdeEstoqueMinimo").ToString())
                Debug.Print(dr("PrecoCusto").ToString())

                'Obs:  5 é a faixa para mostrar que o estoque esta acabando
                If (CInt(dr("QtdeEstoque").ToString())) - CInt(dr("QtdeEstoqueMinimo").ToString()) <= 5 Then ICONE = 1
                If CInt(dr("QtdeEstoque").ToString()) < CInt(dr("QtdeEstoqueMinimo").ToString()) Then ICONE = 2
                If (CInt(dr("QtdeEstoque").ToString())) - CInt(dr("QtdeEstoqueMinimo").ToString()) > 5 Then ICONE = 0


                Call AtualizaLV( _
                                dr("CodigoItem").ToString(), _
                                dr("DescricaoItem").ToString(), _
                                CDbl(dr("PrecoCusto").ToString()).ToString, _
                                dr("QtdeEstoque").ToString(), _
                                dr("QtdeEstoqueMinimo").ToString(), _
                                dr("Gaveta").ToString(), _
                                dr("FornecedorID").ToString(),
                                ICONE)
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[PreencheListView] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    Public Sub AtualizaLV(ByVal strCodigoItem As String, _
                          ByVal strDescricaoItem As String, _
                          ByVal strPrecoCusto As String, _
                          ByVal strQtdeEstoque As String, _
                          ByVal strQtdeEstoqueMinimo As String, _
                          ByVal strGaveta As String, _
                          ByVal strFornecedorID As String,
                          ByVal icon As Integer)

        Dim dt As New DataTable
        Dim LVItem As New ListViewItem

        Try

            LVItem.StateImageIndex = icon

            LVItem.Text = ""
            '  Inclui o item no ListView
            lvProduct.Items.Add(LVItem)
            '  Atribui as demais linhas ao subitens
            LVItem.SubItems.Add(strCodigoItem.ToString)
            LVItem.SubItems.Add(strDescricaoItem.ToString)
            LVItem.SubItems.Add("R$" + strPrecoCusto.ToString)
            LVItem.SubItems.Add(strQtdeEstoque.ToString)
            LVItem.SubItems.Add(strQtdeEstoqueMinimo.ToString)
            LVItem.SubItems.Add(strGaveta.ToString)
            LVItem.SubItems.Add(strFornecedorID.ToString)
            'LVItem.SubItems.Add(strDataEntrada.ToString)

        Catch ex As Exception

        End Try

        ''Redimenciona as colunas do LV
        For Each lc As ColumnHeader In lvProduct.Columns
            lc.Width = -1
        Next

        ' permite o usuario rearranjar as colunas
        lvProduct.AllowColumnReorder = True

        ''Seleciona o último ítem no listview
        'lvProduct.EnsureVisible(0)

        'lvProduct.Items(1).Selected = True
    End Sub

    Private Sub RelatórioInventárioToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles RelatórioInventárioToolStripMenuItem.Click

    End Sub
    Private Sub RelatórioDeEntradaESaídaToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles RelatórioDeEntradaESaídaToolStripMenuItem.Click

    End Sub

    Private Sub toolImpEsoqueBaixo_Click(sender As System.Object, e As System.EventArgs) Handles toolImpEsoqueBaixo.Click
        Dim frm As New frmPrintEstoque
        frm.ImprimeBaixoEstoque = True
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub toolImpEstoqueZero_Click(sender As System.Object, e As System.EventArgs) Handles toolImpEstoqueZero.Click
        Dim frm As New frmPrintEstoque
        frm.ImprimeFaltanteEstoque = True
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub toolImpFull_Click(sender As System.Object, e As System.EventArgs) Handles toolImpFull.Click
        Dim frm As New frmPrintEstoque
        frm.ImprimeFaltanteEstoque = True
        frm.ImprimeBaixoEstoque = True
        frm.ShowDialog()
        frm = Nothing
    End Sub

    'Private Function SelectFornecedor(ByVal strSearch As String) As Integer

    '    Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
    '    Dim dr As SqlDataReader 'Colocar no construtor

    '    conexaoAccess.ConnectionString = so.StringConnection
    '    conexaoAccess.Open()
    '    Dim str As String

    '    str = "SELECT * From tblFornecedor WHERE FornecedorID LIKE '%" + strSearch + "%' or FornecedorCNPJ LIKE '%" + strSearch + "%' or FornecedorNomeFantasia LIKE '%" + strSearch + "%'"

    '    Try

    '        Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
    '        dr = cmd.ExecuteReader
    '        While dr.Read()
    '            DataGridView1.Rows.Add( _
    '                                   dr("FornecedorID").ToString, _
    '                                   dr("FornecedorNomeFantasia").ToString, _
    '                                   dr("FornecedorNomeRua").ToString + ", nº " + dr("FornecedorNumeroRua").ToString, _
    '                                   dr("FornecedorBairro").ToString, _
    '                                   dr("FornecedorTelefone1").ToString, _
    '                                   dr("FornecedorTelefone2").ToString, _
    '                                   dr("FornecedorEmail").ToString _
    '                                   )


    '        End While
    '        conexaoAccess.Close()

    '    Catch ex As Exception
    '        Call GeraLog(str)
    '        Call GeraLog("[SelectFornecedor] (exception) -> " + ex.ToString)
    '        Return CodigoRetorno.Exception
    '    End Try

    '    Return CodigoRetorno.Sucesso
    'End Function
End Class