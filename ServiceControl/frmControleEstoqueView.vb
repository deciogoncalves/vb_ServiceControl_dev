'System.Data.SQLite Download
'https://system.data.sqlite.org/index.html/doc/trunk/www/downloads.wiki
Imports System
Imports System.IO
Imports System.IO.File 'Fornece métodos estáticos para criar , copiar , mover e abrir arquivos. 
Imports System.IO.Directory 'Expõe métodos estáticos para criar , mover , enumerar diretórios e subdiretórios.
Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports ServiceControl.ClsProperties

Public Class frmControleEstoqueView

    Private Sub frmControleEstoqueView_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Me.Text = so.NomeEmpresa
        Try
            picFotoCli.Image = Image.FromFile(so.LogoCliente)
            Call FormataListView(lvProduct)

            Call PreencheComboCategoria()

            cmbCategoria.SelectedIndex = cmbCategoria.FindString("Todos")

        Catch ex As Exception
            Call GeraLog("[frmControleEstoqueView_Load] (exception) -> " + ex.ToString)
        End Try
    End Sub

    Private Sub pnConsultaOS_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs) Handles pnConsultaOS.Paint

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


    Private Function PreencheListView(ByVal sCategoria As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Dim strQueryAux As String = String.Empty
        Dim ICONE As Integer = 0
        Dim iCatID As Integer

        iCatID = LeCategoriaID(sCategoria)

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "SELECT * From tblControleEstoque "

            If cmbCategoria.Text <> "Todos" Then
                strQueryAux = "WHERE CodigoItem LIKE '%" + txtSearch.Text + "%' or DescricaoItem LIKE '%" + txtSearch.Text + "%' And CategoriaID = " + iCatID.ToString + ""
            Else
                strQueryAux = "WHERE CodigoItem LIKE '%" + txtSearch.Text + "%' or DescricaoItem LIKE '%" + txtSearch.Text + "%' "
            End If


            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                '0=Verde
                '1=Laranja
                '2=Vermelho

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
            LVItem.SubItems.Add(so.FormataOS(strQtdeEstoque.ToString))
            LVItem.SubItems.Add(so.FormataOS(strQtdeEstoqueMinimo.ToString))
            LVItem.SubItems.Add(so.FormataOS(strGaveta.ToString))
            LVItem.SubItems.Add(so.FormataOS(strFornecedorID.ToString))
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


    Private Sub lvProduct_Click(sender As Object, e As System.EventArgs) Handles lvProduct.Click
        Try
            txtSearch.Text = lvProduct.SelectedItems(0).SubItems(1).Text()
            Call LoadPic(txtSearch.Text) 'Carrega figura do produto (se existir)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub lvProduct_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lvProduct.SelectedIndexChanged

    End Sub

    Private Sub pSearch_Click(sender As System.Object, e As System.EventArgs) Handles pSearch.Click

    End Sub

    Private Sub pSearch_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSearch.MouseDown
        Call PosXY(pSearch.Location.X + 5, pSearch.Location.Y + 5, pSearch)
    End Sub

    Private Sub pSearch_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSearch.MouseUp
        Call PosXY(pSearch.Location.X - 5, pSearch.Location.Y - 5, pSearch)

        If txtSearch.Text = String.Empty Then
            MsgBox("Digite o código ou descrição de um item.", MsgBoxStyle.Critical)
            txtSearch.Focus()
            Exit Sub
        End If

        Call FormataListView(lvProduct)
        Call PreencheListView(cmbCategoria.Text)

    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            If txtSearch.Text = String.Empty Then MsgBox("Digite o código ou descrição de um item.", MsgBoxStyle.Critical) : Exit Sub
            Call FormataListView(lvProduct)
            Call PreencheListView(sQuery.CONSULTA_OS)
        End If
    End Sub

    Private Sub txtSearch_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtSearch.TextChanged

    End Sub


    'Call FormataListView(lvProduct)
    '  txtSearch.Text = ""

    Private Sub pClean_Click(sender As System.Object, e As System.EventArgs) Handles pClean.Click

    End Sub

    Private Sub pClean_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClean.MouseDown
        Call PosXY(pClean.Location.X + 5, pClean.Location.Y + 5, pClean)
    End Sub

    Private Sub pClean_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClean.MouseUp
        Call PosXY(pClean.Location.X - 5, pClean.Location.Y - 5, pClean)
        Call FormataListView(lvProduct)
        txtSearch.Text = ""
    End Sub

    Private Sub pPrinter_Click(sender As System.Object, e As System.EventArgs) Handles pPrinter.Click

    End Sub
    'Botao Printer
    Private Sub pPrinter_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseDown
        Call PosXY(pPrinter.Location.X + 5, pPrinter.Location.Y + 5, pPrinter)
    End Sub

    Private Sub pPrinter_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseUp
        Call PosXY(pPrinter.Location.X - 5, pPrinter.Location.Y - 5, pPrinter)
        Dim frm As New frmPrintEstoque
        frm.ImprimeBaixoEstoque = True
        frm.ImprimeFaltanteEstoque = True
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub lblTituloForm_Click(sender As System.Object, e As System.EventArgs) Handles lblTituloForm.Click

    End Sub

    Private Sub LoadPic(ByVal strCodeBar As String)
        '  Call LoadPic(txtSearch.Text)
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

    Private Function PreencheComboCategoria() As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        cmbCategoria.Items.Add("Todos")

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "SELECT * FROM CategoriaDesc"

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                If Not IsDBNull(dr("CategoriaDescricao".ToString)) Then
                    cmbCategoria.Items.Add(dr("CategoriaDescricao").ToString())
                End If

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[frmControleEstoqueView.PreencheComboCategoria] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    '---------------------------------------
    'Retorna o ID da categoria passando a string com o nome da categoria. 
    Private Function LeCategoriaID(ByVal sCategoriaDesc As String) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Dim strQueryAux As String = String.Empty

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "SELECT * From CategoriaDesc "

            strQueryAux = "WHERE CategoriaDescricao = '" + sCategoriaDesc + "'"

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                Try
                    Return CInt(dr("CategoriaID").ToString())
                Catch ex As Exception

                End Try

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[PreencheListView] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

End Class