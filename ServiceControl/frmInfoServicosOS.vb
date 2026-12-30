Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports ServiceControl.ClsProperties

Public Class frmInfoServicosOS
    Private strOSNumero As String

    Private Sub FormataListView(ByVal lv As ListView, Optional ByVal bRedimenciona As Boolean = False)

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

        lvProduct.Columns.Add("S", 1, HorizontalAlignment.Center)
        lvProduct.Columns.Add("Código", 80, HorizontalAlignment.Center)
        lvProduct.Columns.Add("Qtd", 80, HorizontalAlignment.Center)
        lvProduct.Columns.Add("Descrição", 500, HorizontalAlignment.Left)
        lvProduct.Columns.Add("UN", 140, HorizontalAlignment.Left)
        lvProduct.Columns.Add("X", 140, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Data", 140, HorizontalAlignment.Left)
        lvProduct.Columns.Add("F", 130, HorizontalAlignment.Center)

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

    Private Sub frmInfoServicosOS_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Call FormataListView(lvProduct, False) 'Faz a formatação inicial da ListView
        Call PreencheListView() 'Preenche ListView com os materiais usados na OS selecionada
    End Sub

    Private Function PreencheListView() As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Try
            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "SELECT * From ServicosOS Where OS = " + Me.OSNumero


            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()

                Call AtualizaLV( _
                                dr("Quantidade").ToString(), _
                                dr("Descricao").ToString(), _
                                dr("Custo").ToString(), _
                                dr("Data").ToString(), _
                                CBool(dr("Finalizado").ToString()), _
                                dr("CodigoEAN").ToString)
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[erro] (exception) frmInfoServicoOS.PreencheListView() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    Private Sub AtualizaLV( _
                         ByVal iQuantidade As String, _
                         ByVal strDescricao As String, _
                         ByVal mCusto As String, _
                         ByVal strData As String, _
                         ByVal strFinalizado As Boolean, _
                         ByVal strCodigo As String)

        Dim dt As New DataTable
        Dim LVItem As New ListViewItem
        Dim iCustoTotal As Double = 0.0
        Try

            LVItem.StateImageIndex = ic.icones.EQUIPAMENTO_AGUARDANDO_APROVAR_ORCAMENTO

            iCustoTotal = iQuantidade * CDbl(mCusto)

            '    MsgBox(Format(iCustoTotal.ToString, "#,##0.00;(#,##0.00)"))

            LVItem.Text = ""
            '  Inclui o item no ListView
            lvProduct.Items.Add(LVItem)
            '  Atribui as demais linhas ao subitens
            'LVItem.SubItems.Add("")
            LVItem.SubItems.Add(strCodigo.ToString)
            LVItem.SubItems.Add(so.FormataQtde(iQuantidade))
            LVItem.SubItems.Add(strDescricao.ToString)
            LVItem.SubItems.Add(mCusto.ToString)
            LVItem.SubItems.Add(iCustoTotal.ToString("#,###.00"))
            LVItem.SubItems.Add(FormatDateTime(CDate(strData), DateFormat.ShortDate))
            LVItem.SubItems.Add(IIf(strFinalizado = True, "S", "N"))


        Catch ex As Exception
            Call GeraLog("[Erro] (Exception) frmExecutaOS.AtualizaLV() -> " + ex.ToString)
        End Try

        ''Redimenciona as colunas do LV
        For Each lc As ColumnHeader In lvProduct.Columns
            lc.Width = -1
        Next

        ''Seleciona o último ítem no listview
        lvProduct.EnsureVisible(0)

        'lvProduct.Items(1).Selected = True

    End Sub

    Public Property OSNumero() As String
        Get
            Return strOSNumero
        End Get
        Set(ByVal newValue As String)
            strOSNumero = newValue
        End Set
    End Property

    Private Sub lvProduct_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lvProduct.SelectedIndexChanged

    End Sub
End Class