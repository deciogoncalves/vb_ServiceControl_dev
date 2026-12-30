'The Report.NET library contains classes that generate precise PDF documents. It's written in C# for the .NET platform. ASP.NET can be used to create dynamic PDF-response pages.
Imports System
Imports System.IO
Imports System.IO.File 'Fornece métodos estáticos para criar , copiar , mover e abrir arquivos. 
Imports System.IO.Directory 'Expõe métodos estáticos para criar , mover , enumerar diretórios e subdiretórios.
Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports ServiceControl.ClsProperties

Public Class frmFecharOS
    Dim iStatusOS As Integer = 0
    Dim bEquipamentoEmGarantia As Boolean

    Private Sub frmFecharOS_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim iRet As Integer
        Dim dwTotalPago As Decimal = 0.0
        'Try
        '    Me.Text = so.NomeEmpresa
        '    picFotoCli.Image = Image.FromFile(so.LogoCliente)
        '    txtDataPagto.Text = Now.Date
        '    Call RecuperaMeioPagto()

        'Catch ex As Exception



        'End Try


        txtCodigoMO.Text = "MO#" + txtOS.Text

        'Verifica o status da OS
        iRet = GetSatusOS(txtOS.Text, iStatusOS)

        If iRet <> CodigoRetorno.Sucesso Then
            Call GeraLog("[frmFecharOS_Load] (GetSatusOS) -> iRet= " + iRet.ToString)

            MsgBox("Ocorreu um erro ao ler o Status desta Ordem de Serviço. Por favor. Tente de novo mais tarde,", MsgBoxStyle.Critical, "")
            Exit Sub
        End If

        '' OS ja foi fechada
        If iStatusOS = 7 Then
            '    Call DesabilitaFC()
            '    lblGarantia.Visible = True
            '    'lblGarantia.Text = lblGarantia.Text + " \ OS Fechada"
            '    lblGarantia.Text = "OS Fechada"
            pPrinter.Visible = True
            pFecharOS.Enabled = False
            '    txtPagto.Text = txtTotal.Text
            '    If txtValPecas.Text = ",00" Then txtValPecas.Text = "0,00"
        End If
        '' OS -> 8 = Orçamento não aprovado, 9 = Não foi possível o conserto  
        If iStatusOS = 8 Or iStatusOS = 9 Then
            Dim strDescricao As String = ""
            lblGarantia.Visible = True
            iRet = GetEquipStatusDesc(iStatusOS, strDescricao)
            lblGarantia.Text = strDescricao

            Call DesabilitaFC()

        End If


        'OS ainda nao foi aberta 
        If iStatusOS = 1 Then
            MsgBox("Ainda não existe nenhuma informação para esta Ordem de Serviços.", MsgBoxStyle.Exclamation, "")
            Call DesabilitaFC()
        End If

        iRet = GetEquipGarantia(txtOS.Text, bEquipamentoEmGarantia)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox("Ocorreu um erro ao ler o Status desta Ordem de Serviço. Por favor. Tente de novo mais tarde,", MsgBoxStyle.Critical, "")
            Exit Sub
        End If

        If bEquipamentoEmGarantia = True Then
            lblGarantia.Visible = True
            btInsertPgto.Enabled = False
        End If

        Call FormataListView(lvProduct, False) 'Faz a formatação inicial da ListView

        If txtOS.Text <> String.Empty Then
            Call PreencheListView() 'Preenche ListView com os materiais usados na OS selecionada
            Call PreencheCombo()
        End If

        ' OS ja foi fechada
        If iStatusOS = 7 Then
            Call DesabilitaFC()
            lblGarantia.Visible = True
            'lblGarantia.Text = lblGarantia.Text + " \ OS Fechada"
            lblGarantia.Text = "OS Fechada"
            pPrinter.Visible = True
            txtPagto.Text = txtTotal.Text
            If txtValPecas.Text = ",00" Then txtValPecas.Text = "0,00"
            txtFalta.Text = "0,00"
        End If

        iRet = SomaValoresPagosOSFechada(txtOS.Text, dwTotalPago)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox("Ocorreu um erro ao recuperar total pago. Por favor. Tente novamente mais tarde,", MsgBoxStyle.Critical, "")
        End If

        Try
            txtPagto.Text = dwTotalPago.ToString("#,###.00")

            Call FormataMonetario()

            cmbMeioPagto.SelectedIndex = cmbMeioPagto.FindString("Dinheiro")

            txtDataPagto.Text = FormatDateTime(Now, DateFormat.ShortDate)

            Call RecuperaDescMeioPagto(txtOS.Text)
            Call SelectFromtbEquipamentosOS(txtOS.Text)

        Catch ex As Exception
            Call GeraLog("(exception) -> " + ex.ToString)
        End Try

    End Sub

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
            LVItem.SubItems.Add(mCusto.ToString())
            LVItem.SubItems.Add(iCustoTotal.ToString("#,###.00"))
            LVItem.SubItems.Add(FormatDateTime(CDate(strData), DateFormat.ShortDate))
            LVItem.SubItems.Add(IIf(strFinalizado = True, "S", "N"))
            'Format(iCustoMaoObra.ToString, "#,##0.00;(#,##0.00)")

        Catch ex As Exception
            Call GeraLog("[AtualizaLV.frmExecutaOS] (Exception) -> " + ex.ToString)
        End Try

        ''Redimenciona as colunas do LV
        For Each lc As ColumnHeader In lvProduct.Columns
            lc.Width = -1
        Next

        ''Seleciona o último ítem no listview
        lvProduct.EnsureVisible(0)

        'lvProduct.Items(1).Selected = True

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

        lvProduct.Columns.Add("S", 1, HorizontalAlignment.Center)
        lvProduct.Columns.Add("Código", 80, HorizontalAlignment.Center)
        lvProduct.Columns.Add("Qtd", 80, HorizontalAlignment.Center)
        lvProduct.Columns.Add("Descrição", 500, HorizontalAlignment.Left)
        lvProduct.Columns.Add("UN", 140, HorizontalAlignment.Left)
        lvProduct.Columns.Add("TO", 140, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Data", 140, HorizontalAlignment.Left)
        lvProduct.Columns.Add("F", 130, HorizontalAlignment.Center)
        'lvProduct.Columns.Add("Telefone", 100, HorizontalAlignment.Left)
        'lvProduct.Columns.Add("Equipamento", 100, HorizontalAlignment.Left)
        'lvProduct.Columns.Add("Modelo", 100, HorizontalAlignment.Left)
        'lvProduct.Columns.Add("Data", 100, HorizontalAlignment.Left)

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

    Private Function PreencheListView() As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim SomaServicos As Double = 0.0
        Dim iCustoMaoObra As Double = 0.0

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()

        Dim strQueryPrincipal As String = "SELECT * From ServicosOS Where OS = " + txtOS.Text

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                System.Windows.Forms.Application.DoEvents()

                If InStr(1, dr("CodigoEAN").ToString, "MO#", CompareMethod.Text) = 1 Then
                    iCustoMaoObra = iCustoMaoObra + CDbl(dr("Custo").ToString())
                    txtValServicos.Text = iCustoMaoObra.ToString("#,###.00")

                    'strValor = valor.ToString("R$ #,###.00")
                Else
                    SomaServicos = SomaServicos + (CDbl(dr("Quantidade").ToString()) * CDbl(dr("Custo").ToString()))
                End If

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
            Call GeraLog("[PreencheListView.frmExecutaOS.vb] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Try

            '-----------  MOSTRA NOS TEXTBOX A SOMA DOS VALORES DOS MATERIAIS USADOS NA OS ------------------------- 
            txtValPecas.Text = SomaServicos.ToString("#,###.00")

            txtTotal.Text = CDbl(txtValPecas.Text) + CDbl(txtValServicos.Text)

            'valor.ToString("R$ #,###.00")
            If IsNumeric(txtTotal.Text) And IsNumeric(txtPagto.Text) Then
                txtFalta.Text = (CDbl(txtTotal.Text) - CDbl(txtPagto.Text)).ToString("#,###.00")
                If CDbl(txtFalta.Text) <> 0 Then
                    txtFalta.ForeColor = Color.Red
                Else
                    txtFalta.ForeColor = Color.Black
                End If

            End If

            '--------------------------------------------------------------------------------------------------------
        Catch ex As Exception
            Call GeraLog("[PreencheListView] (erro na conversão e soma de valores -> )" + ex.ToString)
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Private Sub btPrint_Click(sender As System.Object, e As System.EventArgs)
        frmPrint.ShowDialog()
    End Sub

    'Verifica se foi incluido o valor da mão de obra
    Private Function VerificaValorMO(ByVal LV As ListView, ByVal TextToFind As String) As Integer
        ' percorre os ListViewItems.
        For i As Integer = 0 To LV.Items.Count - 1
            If Trim(LV.Items(i).Text) = Trim(TextToFind) Then
                ' Se encontrar retorna o numero da linha
                Return (i)
            End If
            For subitem As Integer = 0 To LV.Items(i).SubItems.Count - 1
                If Trim(LV.Items(i).SubItems(subitem).Text) = Trim(TextToFind) Then
                    ' se encontrar retorna o numero da linha
                    Return (i)
                End If
            Next
        Next
        ' Se não encontrar nada retorna -1.
        Return -1
    End Function

    Private Sub btConfirma_Click(sender As System.Object, e As System.EventArgs) Handles btConfirma.Click
        Call FecharOS()
    End Sub

    Private Sub FecharOS_Garantia()
        Dim iRet As Integer
        'txtFalta.Text = "0,00"

        iRet = FinalizaOrdemDeServico(txtOS.Text.Trim, txtGarantia.Text, txtObs.Text)


        btConfirma.Enabled = False
        pPrinter.Visible = True
        pFecharOS.Enabled = False

        Call DesabilitaFC()

        If iRet = CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        End If

    End Sub

    Private Sub FecharOS()
        Dim iRet As Integer
        Dim iStatusOS As Integer
        Dim strConnTemp As String = String.Empty
        Dim str As String = ""

        Try

            ' Verifica se o equipamento esta em garantia
            iRet = GetEquipGarantia(txtOS.Text, bEquipamentoEmGarantia)

            ' Verifica o status da OS
            If iRet = CodigoRetorno.Sucesso Then iRet = GetSatusOS(txtOS.Text, iStatusOS)

            If iRet <> CodigoRetorno.Sucesso Then
                str = "Ocorreu um erro ao ler o Status desta Ordem de Serviço. Por favor. Tente de novo mais tarde"

                Call GeraLog("[Erro] FecharOS(" + +iRet.ToString + ") -> Ocorreu um erro ao ler o Status desta Ordem de Serviço")
                MsgBox("Ocorreu um erro ao ler o Status desta Ordem de Serviço. Por favor. Tente de novo mais tarde,", MsgBoxStyle.Critical, "")
                Exit Sub
            End If

            ' Verifica se a OS pode ser fechada 
            If iStatusOS = 0 Then
                Call GeraLog("[Info] FecharOS(" + iStatusOS.ToString + ") -> O status atual desta Ordem de Serviços não permite o fechamento")
                MsgBox(" Não é possível fechar uma OS excluída.", MsgBoxStyle.Critical)
                Exit Sub
            End If

            ' Verifica se a OS pode ser fechada 
            If iStatusOS <> 6 And iStatusOS <> 8 And iStatusOS <> 9 Then
                Call GeraLog("[Info] FecharOS(" + iStatusOS.ToString + ") -> O status atual desta Ordem de Serviços não permite o fechamento")
                MsgBox(" O status atual desta Ordem de Serviços não permite o fechamento.", MsgBoxStyle.Critical)
                Exit Sub
            End If

            ' Fecha a OS de equipamentos em garantia (tratamento diferente pois não gera cobrança).
            If bEquipamentoEmGarantia = True Then
                Call GeraLog("[Info] FecharOS(" + iStatusOS.ToString + ") -> OS fechada em garantia")
                Call FecharOS_Garantia()
                Exit Sub
            End If

            'OS 8 e 9 (Não aprovada e não foi possível consertar) tem o mesmo tratamento que OS em garantia (não gera cobrança)
            If iStatusOS = 8 Or iStatusOS = 9 Then
                Call GeraLog("[Info] FecharOS(" + iStatusOS.ToString + ") -> OS Não aprovada ou não foi possível consertar")
                Call FecharOS_Garantia()
                Exit Sub
            End If
            '--------------------------------------------------------------------------------------------------------------------

            ' Verifica se foi incluido o valor da mão de obra
            If txtValServicos.Text = String.Empty Or CDbl(txtValServicos.Text) = 0 Then
                Call GeraLog("[Info] FecharOS() -> Valor da mão de obra ou serviço não foi informado'. Continuar??")
                If MsgBox("ATENÇÃO!! Valor da mão de obra ou serviço não foi informado'. Continuar?", MsgBoxStyle.YesNo, "") = MsgBoxResult.No Then
                    Call GeraLog("[Info] FecharOS() -> NÃO")
                    Exit Sub
                End If
                Call GeraLog("[Info] FecharOS() -> SIM")
            End If
            'End If

            'Ainda tem valor a pagar 
            'If bEquipamentoEmGarantia = False Then ' Se equipamento esta em garantia não faz verificação de pagamento
            If CDbl(txtFalta.Text) > 0 Then
                Call GeraLog("[Info] FecharOS() -> Faltam " + txtFalta.Text + " para completar o pagamento.")
                MsgBox("ATENÇÃO!! Faltam " + txtFalta.Text + " para completar o pagamento.", MsgBoxStyle.Critical)
                Exit Sub
            End If
            'End If

            'Verifica se foi pago a Ordem de serviço
            If txtPagto.Text = String.Empty Or CDbl(txtPagto.Text) = 0 Then
                Call GeraLog("[Info] FecharOS() -> Valor total do serviço não foi informado. Informe o valor ou mude o status desta OS para 'Equipamento em Garantia.")
                MsgBox("ATENÇÃO!! Valor total do serviço não foi informado. Informe o valor ou mude o status desta OS para 'Equipamento em Garantia'", MsgBoxStyle.Critical)
                Exit Sub
            End If

            If txtGarantia.Text = "" Or txtGarantia.Text = "0" Then
                Call GeraLog("[Info] FecharOS() -> Tempo de garantia igual a '0'. Continuar assim mesmo?")
                iRet = MsgBox("Tempo de garantia igual a '0'. Continuar assim mesmo?", MsgBoxStyle.YesNo, "")

                If iRet = MsgBoxResult.No Then
                    Call GeraLog("[Info] FecharOS() -> NÃO")
                    ' Perform some action.
                    Exit Sub
                End If

                Call GeraLog("[Info] FecharOS() -> SIM")

            End If

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) FecharOS() -> " + ex.ToString)
        End Try

        'If bEquipamentoEmGarantia = False Then
        'If iStatusOS = False Then

        'Verifica se foi incluido o valor da mão de obra
        iRet = VerificaValorMO(lvProduct, "MO#" + txtOS.Text.Trim)

        If iRet = -1 Then
            iRet = MsgBox("Não foi encontrado o valor [Serviços\mão de obra]. Continuar assim mesmo?", MsgBoxStyle.YesNo, "")

            If iRet = MsgBoxResult.Yes Then
                ' Perform some action.
                iRet = FinalizaOrdemDeServico(txtOS.Text.Trim, txtGarantia.Text, txtObs.Text)
            Else
                ' Perform some other action.
                Exit Sub
            End If
        End If

        iRet = FinalizaOrdemDeServico(txtOS.Text.Trim, txtGarantia.Text, txtObs.Text)

        ' End If

        ''Fecha OS em Garantia
        'If bEquipamentoEmGarantia = True Then
        '    iRet = FinalizaOrdemDeServico(txtOS.Text.Trim, txtGarantia.Text, txtObs.Text)
        'End If

        btConfirma.Enabled = False
        pPrinter.Visible = True
        pFecharOS.Enabled = False

        Call DesabilitaFC()

        If iRet = CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        End If

    End Sub

    Private Function PreencheCombo() As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()


        Dim strQueryPrincipal As String = "SELECT * From MeioPagamentoDesc"

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()

                cmbMeioPagto.Items.Add(dr("MPDescricao").ToString())

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[PreencheCombo.frmFecharOS.vb] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    Private Sub btInsertPgto_Click(sender As System.Object, e As System.EventArgs) Handles btInsertPgto.Click
        insertPagto()

    End Sub


    Private Sub InsertPagto()
        Dim iRet As Integer
        Dim mPagamentoCliente As Double = 0.0

        Try
            ' Não digitou valor nenhum
            If txtValPgto.Text = String.Empty Then MsgBox("Digite o valor do pagamento") : Exit Sub

            ' Valor digitado não é numérico 
            If IsNumeric(txtValPgto.Text) = False Then MsgBox("Digite um valor monetário válido") : Exit Sub

            ' Tentativa de pagar Valor maior que o Serviço
            If (CDbl(txtValPecas.Text) + CDbl(txtValServicos.Text)) < (CDbl(txtPagto.Text) + CDbl(txtValPgto.Text)) Then
                GeraLog("[Erro] frmGecharOS.InsertPgto(1) ->  O valor deste pagamento  (R$ " + txtValPecas.Text + " + R$ " + txtValServicos.Text + +") somado ao que já foi pago (R$ " + txtPagto.Text + " + R$ " + txtValPgto.Text + ") é MENOR que o valor do serviço")
                MsgBox("O valor deste pagamento somado ao que já foi pago é MENOR que o valor do serviço", MsgBoxStyle.Critical, "")
                Exit Sub
            End If

            ' Tentativa de incluir pagamento sendo que o valor já está correto
            If (CDbl(txtValPgto.Text) > CDbl(txtFalta.Text)) Then
                MsgBox("O valor deste pagamento já está completo. Não é preciso adicionar mais dinheiro.", MsgBoxStyle.Information, "")
                Exit Sub
            End If

            ' Não digitou valor nenhum
            If CDbl(txtValPgto.Text) = 0 Then MsgBox("Digite um valor para o pagamento") : Exit Sub

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) frmGecharOS.InsertPgto() -> " + ex.ToString)
            MsgBox(ex.ToString, MsgBoxStyle.Critical)
        End Try

        iRet = InsertIntoMeioPagto(cmbMeioPagto.Text, txtValPgto.Text, txtOS.Text, Now)

        If iRet = CodigoRetorno.Sucesso Then
            mPagamentoCliente = CDbl(txtValPgto.Text) + CDbl(txtPagto.Text)
            txtPagto.Text = mPagamentoCliente.ToString("#,###.00")
            lbMeiosPgto.Items.Add(cmbMeioPagto.Text + " + r$ " + txtValPgto.Text)
            txtValPgto.Text = "0,00"
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information, "")
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        End If

        If CDbl(txtValPecas.Text) + CDbl(txtValServicos.Text) > CDbl(txtPagto.Text) Then
            lbMeiosPgto.Items.Add("Falta R$ " + CStr(CDbl(txtValPecas.Text) + CDbl(txtValServicos.Text) - CDbl(txtPagto.Text)))
        End If

        txtFalta.Text = CDbl(txtFalta.Text) - CDbl(txtPagto.Text)

        Call FormataMonetario()

        If txtFalta.Text = ",00" Then txtFalta.Text = "0,00"

    End Sub

    Private Sub MonthCalendar1_DateChanged(sender As System.Object, e As System.Windows.Forms.DateRangeEventArgs) Handles MonthCalendar1.DateChanged
        txtDataPagto.Text = e.Start.Date
    End Sub

    Private Sub RecuperaMeioPagto()

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim dValor As Double
        Dim strQueryTemp As String = ""


        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()


            Dim strQueryPrincipal As String = "SELECT * From MeioPagamentoOS "
            Dim strAux As String = "INNER JOIN MeioPagamentoDesc ON (MeioPagamentoOS.MPID = MeioPagamentoDesc.MP_ID)"
            strAux += "Where MPNumeroOS = '" + txtOS.Text.Trim + "'"
            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strAux, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()

                dValor = dValor + CDbl(dr("ValorOS").ToString())

                lbMeiosPgto.Items.Add(dr("MPDescricao").ToString() + " r$ " + dValor.ToString("#,###.00"))

            End While

            strQueryTemp = cmd.CommandText

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[RecuperaMeioPagto] (Exception) -> " + ex.ToString)
            Call GeraLog("Query -> " + strQueryTemp)
            'Return CodigoRetorno.Exception
        End Try

        txtPagto.Text = dValor.ToString("#,###.00")

        If txtPagto.Text = ",00" Then txtPagto.Text = "0,00"

        If txtValPecas.Text = ",00" Then txtValPecas.Text = "0,00"


    End Sub

    Private Sub DesabilitaFC()
        btConfirma.Enabled = False
        btInsertPgto.Enabled = False
        txtValPgto.Enabled = False
        txtDataPagto.Enabled = False
        cmbMeioPagto.Enabled = False
        btAddMaoObra.Enabled = False
    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub

    Private Sub pPrinter_Click(sender As System.Object, e As System.EventArgs) Handles pPrinter.Click
    End Sub

    Private Sub pPrinter_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseDown
        Call PosXY(pPrinter.Location.X + 5, pPrinter.Location.Y + 5, pPrinter)
    End Sub

    Private Sub pPrinter_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseUp
        Call PosXY(pPrinter.Location.X - 5, pPrinter.Location.Y - 5, pPrinter)
        ' MsgBox("Função em desenvolvimento. Aguarde!!", MsgBoxStyle.Information)
        Try
            'Dim frm As New frmSelPrint 'frmPrint
            'frm.lblOS.Text = txtOS.Text.ToString
            'frm.ShowDialog()
            'frm = Nothing

            Dim frm As New frmSelPrint 'frmPrint
            frm.numOS = txtOS.Text
            frm.lblOS.Text = txtOS.Text
            frm.ShowDialog()
            frm = Nothing

        Catch ex As Exception
            Call GeraLog("[pPrinter_MouseUp] (Exception) -> " + ex.ToString)
        End Try

    End Sub


    Private Sub btAddMaoObra_Click(sender As System.Object, e As System.EventArgs) Handles btAddMaoObra.Click

        adicionaValMaoObra()

    End Sub


    Private Sub adicionaValMaoObra()
        Dim iRet As Integer
        Dim iStatusOS As Integer

        'Verifica o status da OS
        iRet = GetSatusOS(txtOS.Text, iStatusOS)

        If IsNumeric(txtValMaoObra.Text) = False Then
            MsgBox("Verifique o formato do campo valor. Deve ser apenas numérico.", MsgBoxStyle.Critical, "")
        End If

        If txtValMaoObra.Text = String.Empty Then
            MsgBox("Insira o valor da mão de obra", MsgBoxStyle.Critical, "Falta valor mão de obra")
            Exit Sub
        End If

        If iStatusOS = 1 Then ' "Aguardando Orçamento"
            MsgBox("Não é possivel adicionar valor da mão de obra em uma OS aberta!! Mude o status do serviço primeiro.", MsgBoxStyle.Critical, "Erro no processo")
            Exit Sub
        End If

        Call FormataListView(lvProduct, False) 'Faz a formatação inicial da ListView

        If iStatusOS = 7 Then 'Ordem de Serviço finalizada Then 
            MsgBox("Não é possível adicionar valor de mão de obra em uma Ordem de Serviço Finalizada", MsgBoxStyle.Critical, "Erro")
            Exit Sub
        End If

        iRet = InsertIntoServicoOS(txtOS.Text, "Mão de Obra", txtValMaoObra.Text, Now, False, 1, txtCodigoMO.Text, "")

        Call PreencheListView() 'Preenche ListView com os materiais usados na OS selecionada

        txtValMaoObra.Text = String.Empty

        txtFalta.Text = CStr(CDbl(txtTotal.Text) - CDbl(txtPagto.Text))

        Call FormataMonetario()

        MsgBox(TrataRetorno(iRet))
    End Sub

    Private Sub pFecharOS_Click(sender As System.Object, e As System.EventArgs) Handles pFecharOS.Click

    End Sub
    Private Sub pFecharOS_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pFecharOS.MouseDown
        Call PosXY(pFecharOS.Location.X + 5, pFecharOS.Location.Y + 5, pFecharOS)
    End Sub

    Private Sub pFecharOS_MouseHover(sender As Object, e As System.EventArgs) Handles pFecharOS.MouseHover

    End Sub

    Private Sub pFecharOS_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pFecharOS.MouseUp
        Call PosXY(pFecharOS.Location.X - 5, pFecharOS.Location.Y - 5, pFecharOS)
        Call FecharOS()
    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        Dim iRet As Integer
        Dim dwTotalPago As Decimal
        Dim dwTotalCustoOS As Decimal
        'Dim dwTotalMaoObraOS As Decimal


        iRet = SomaValoresPagosOSFechada(txtOS.Text, dwTotalPago)
        MsgBox("Total de meio de pagamento: R$" + dwTotalPago.ToString)

        iRet = SomaValoresItensOS(txtOS.Text, dwTotalCustoOS)
        MsgBox("Total de meio do custo total da OS: R$" + dwTotalCustoOS.ToString)
        'SomaValoresItensOS

    End Sub

    Private Function RecuperaDescMeioPagto(ByVal strNumOS As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Dim strMsG As String = String.Empty
        Dim strFormataMonetario As String

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String
            str = "Select * From MeioPagamentoOS INNER JOIN MeioPagamentoDesc ON (MeioPagamentoOS.MPID = MeioPagamentoDesc.MP_ID ) Where MPNumeroOS = '" + strNumOS + "'"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                strMsG = dr("DataPagamento").ToString + " : "
                strMsG += dr("MPDescricao").ToString + " R$ "
                strFormataMonetario = CDbl(dr("ValorOS")).ToString("#,###.00")
                strMsG += strFormataMonetario
                Exit While
            End While

            lbMeiosPgto.Items.Add(strMsG)
            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[RecuperaDescMeioPagto] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    Private Sub FormataMonetario()
        txtFalta.Text = CStr(CDbl(txtTotal.Text) - CDbl(txtPagto.Text))
        txtFalta.Text = CDbl(txtFalta.Text).ToString("#,###.00")
        txtPagto.Text = CDbl(txtPagto.Text).ToString("#,###.00")
        txtTotal.Text = CDbl(txtTotal.Text).ToString("#,###.00")
        txtValServicos.Text = CDbl(txtValServicos.Text).ToString("#,###.00")
        txtValPecas.Text = CDbl(txtValPecas.Text).ToString("#,###.00")

        If txtFalta.Text = ",00" Then txtFalta.Text = "0,00"
        If txtPagto.Text = ",00" Then txtPagto.Text = "0,00"
        If txtTotal.Text = ",00" Then txtTotal.Text = "0,00"
        If txtValServicos.Text = ",00" Then txtValServicos.Text = "0,00"
        If txtValPecas.Text = ",00" Then txtValPecas.Text = "0,00"

    End Sub

    '-------------------------------------------------------------
    Private Function SelectFromtbEquipamentosOS(ByVal iQuery As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()


        Dim strQueryAux As String = String.Empty

        Dim strQueryPrincipal = "SELECT Descricao From tbEquipamentosOS "
        strQueryAux = "Where EquipamentoOS = '" + iQuery + "'"

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                'System.Windows.Forms.Application.DoEvents()
                If dr("Descricao").ToString <> vbNullString Then txtObs.Text = dr("Descricao").ToString()
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[frmFecharOS.SelectFromtbEquipamentosOS] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Private Sub Panel1_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub p2_Click(sender As System.Object, e As System.EventArgs) Handles p2.Click

    End Sub

    Private Sub p2_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles p2.MouseDown
        PosXY(p2.Location.X + 5, p2.Location.Y + 5, p2)
    End Sub

    Private Sub p2_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles p2.MouseUp
        PosXY(p2.Location.X - 5, p2.Location.Y - 5, p2)
        adicionaValMaoObra()
    End Sub

    Private Sub p1_Click(sender As System.Object, e As System.EventArgs) Handles p1.Click

    End Sub

    Private Sub p1_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles p1.MouseDown
        PosXY(p1.Location.X + 5, p1.Location.Y + 5, p1)
    End Sub

    Private Sub p1_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles p1.MouseUp
        PosXY(p1.Location.X - 5, p1.Location.Y - 5, p1)

        InsertPagto()
    End Sub
End Class