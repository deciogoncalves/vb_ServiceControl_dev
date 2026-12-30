
Imports System
Imports System.IO
Imports System.IO.File 'Fornece métodos estáticos para criar , copiar , mover e abrir arquivos. 
Imports System.IO.Directory 'Expõe métodos estáticos para criar , mover , enumerar diretórios e subdiretórios.
'Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports ServiceControl.ClsProperties

Public Class frmExecutaOS

    Public Property estadoAtual As String
    Public Property estadoNovo As String

    Private Sub frmExecutaOS_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing

        If linkAtualizaStatus.Visible = True Then
            Dim resultado As DialogResult = MessageBox.Show("A alteração do Status não foi salvo. Deseja realmente sair assim mesmo?", "Status não alterado", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            ' Verifica se o usuário clicou em 'Não'
            If resultado = DialogResult.No Then
                ' Cancela o fechamento do formulário
                e.Cancel = True
                Exit Sub
            End If

        End If

      
    End Sub


    Private Sub frmExecutaOS_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim iRet As Integer
        Dim iStatusOS As Integer
        Dim bEquipamentoEmGarantia As Boolean


        If lblOS.Text = String.Empty Then so.Mensagem("Ocorreu um erro carregando o formulário, tente novamente", False)

        iRet = GetEquipGarantia(lblOS.Text, bEquipamentoEmGarantia)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox("Ocorreu um erro ao ler o Status desta Ordem de Serviço. Por favor. Tente de novo mais tarde,", MsgBoxStyle.Critical, "")
            Exit Sub
        End If

        If bEquipamentoEmGarantia = True Then
            lblGarantia.Visible = True
            'btAddMaoObra.Enabled = False
            'txtValMaoObra.Enabled = False
        Else
            lblGarantia.Visible = False
            'btAddMaoObra.Enabled = True
            'txtValMaoObra.Enabled = True

        End If


        Call FormataListView(lvProduct, False) 'Faz a formatação inicial da ListView

        ' Exemplo de configuração da cor da grade no DataGridView




        If lblOS.Text <> String.Empty Then
            'Call FormataListView(lvProduct) 'Faz a formatação inicial da ListView
            Call SelectFromtbEquipamentosOS(sQuery.CONSULTA_OS) 'Carrega OS selecionada em frmMain
            Call PreencheListView() 'Preenche ListView com os materiais usados na OS selecionada
            'Call PreencheHistorico() 'Preenche ListBox com as últimas OSs utilizadas
            Call PreencheStatusOS() 'Preenche comboBox com a descrição dos Status da OS
            'Adiciona histórico
            ''''''' Call InsertIntoHistorico(txtSearch.Text, txtTipoEquip.Text, Now)

        End If

        'Verifica o status da OS
        iRet = GetSatusOS(lblOS.Text, iStatusOS)

        If iRet <> CodigoRetorno.Sucesso Then
            Call GeraLog("[Erro] frmExecutaOS_Load(" + iRet.ToString + ")")

            MsgBox("Ocorreu um erro ao ler o Status desta Ordem de Serviço. Por favor. Tente de novo mais tarde,", MsgBoxStyle.Critical, "")
            Exit Sub
        End If
        ' OS ja foi fechada
        If iStatusOS = 7 Then
            lblGarantia.Visible = True
            lblGarantia.Text = lblGarantia.Text + " \ OS Fechada"
            cmbAlteraStatus.Enabled = False
            linkAtualizaStatus.Enabled = False
            txtDefeitoReclamado.Enabled = False
            ' btAddService.Enabled = False
        End If

        Try
            SelecionaItemComboBoxEquipamento(estadoAtual)
        Catch ex As Exception
            Call GeraLog("[Erro] (exception) frmExecutaOS_Load(" + iRet.ToString + ")")

        End Try

        AplicarEfeitoZebrado(lvProduct)


        Call geraOStxt(lvProduct)

    End Sub


    Private Sub geraOStxt(ByVal LV As ListView)


        Dim str As String
        Dim str2 As String
        Dim osName As String = lblOS.Text + ".csv"

        str = "OS|" + lblOS.Text + vbCrLf
        str = str + "Cliente ID|" + lblIDCli.Text + vbCrLf
        str = str + "Cliente|" + lblCliente.Text + vbCrLf
        str = str + "Equipamento|" + lblEquipamento.Text + vbCrLf
        str = str + "Data de entrada|" + lblDataEntrada.Text + vbCrLf
        str = str + "Descrição|" + txtDefeitoReclamado.Text + vbCrLf
        str = str + "Status Atual|" + cmbAlteraStatus.Text + vbCrLf
        str = str + "Valor total em peças|" + lblTotal.Text + vbCrLf
        str = str + "|CÓDIGO|QTDE|DESCRIÇÃO|VALOR UNIT|VALOR TOTAL|DATA|"

        GeraOScsv(str, osName, True) ' Cria o arquivo ou apaga o anterior se existir

        str = ""

        Try
            For i As Integer = 0 To LV.Items.Count - 1


                For subitem As Integer = 0 To LV.Items(i).SubItems.Count - 1
                    str2 = Trim(LV.Items(i).SubItems(subitem).Text)
                    If str2 = "N" Or str2 = "S" Then
                        'str = str + vbCrLf
                        GeraOScsv(str, osName)
                        str = ""
                    Else
                        str = str + str2 + "|"
                    End If

                Next
            Next



            GeraOScsv(vbCrLf + vbCrLf + "Arquivo gerado em " + Now.ToString, osName)

        Catch ex As Exception

        End Try



    End Sub

    Public Sub GeraOScsv(ByVal Mensagem As String, ByVal nomeArquivo As String, Optional ByVal apagar As Boolean = False)

        Dim strPath As String = Application.StartupPath + "\OS"

        Try

            MkDir("OS")
        Catch ex As Exception

        End Try

        strPath += "\"

        Try
            If apagar = True Then
                If File.Exists(strPath + nomeArquivo) Then
                    File.Delete(strPath + nomeArquivo)
                End If
            End If
        Catch ex As Exception

        End Try


        'Define um objeto do tipo StreamWriter
        Dim objWriter As New StreamWriter(strPath + nomeArquivo, True)

        Try

            objWriter.WriteLine(Mensagem)

        Catch ex As Exception
            'MsgBox(ex.ToString)
            FileClose(2)
        End Try

        objWriter.Close()
        FileClose(2)


    End Sub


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
        lvProduct.Columns.Add("UN", 180, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Total", 180, HorizontalAlignment.Left)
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

    Private Function SelectFromtbEquipamentosOS(ByVal iQuery As Integer) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()

        Dim strQueryAux As String = String.Empty

        Dim strQueryPrincipal = "SELECT * From tbEquipamentosOS " _
                     & "INNER JOIN EquipamentoMarca ON (tbEquipamentosOS.Equip_Fabricante = EquipamentoMarca.tbl_ID) " _
                     & "INNER JOIN tbCliente ON (tbEquipamentosOS.ClienteID = tbCliente.ClienteCodigoInterno ) " _
                     & "INNER JOIN EquipamentoModelo ON (tbEquipamentosOS.Equip_Modelo =  EquipamentoModelo.tbl_ID) " _
                     & "INNER JOIN EquipamentoTipo ON (tbEquipamentosOS.Equip_Tipo = EquipamentoTipo.tbl_ID) " _
                     & "INNER JOIN EquipamentoStatusDescricao on (tbEquipamentosOS.EquipamentoStatus = EquipamentoStatusDescricao.EquipamentoStatusCod)"

        Select Case iQuery
            Case sQuery.CONSULTA_OS_ABERTA 'Equipamento entrou na oficina mas ainda não foi iniciado o trabalho de conserto
                strQueryAux = "Where EquipamentoStatus = " + CStr(StatusOS.EQUIPAMENTO_AGUARDANDO_ORCAMENTO)

            Case sQuery.CONSULTA_OS
                strQueryAux = "Where EquipamentoOS = " + lblOS.Text

            Case sQuery.CONSULTA_TODAS_OS
                strQueryAux = ""

        End Select

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                System.Windows.Forms.Application.DoEvents()

                ' txtStatusAtual.Text = dr("EquipamentoStatusDescricao").ToString()
                txtDefeitoReclamado.Text = dr("EquipamentoDefeitoReclamado").ToString()
                ' lblCodCli.Text = dr("ClienteID").ToString()
                'txtTipoEquip.Text = dr("TipoEquipamento").ToString() + " " + dr("MarcaEquipamento").ToString()

                'txtModeloEquip.Text = dr("ModeloEquipamento").ToString()

                lblEquipamento.Text = dr("TipoEquipamento").ToString().Trim + " " + dr("MarcaEquipamento").ToString().Trim + " " + dr("ModeloEquipamento").ToString().Trim


                lblDataEntrada.Text = FormatDateTime(CDate(dr("EquipamentoDataEntrada").ToString), DateFormat.ShortDate) 'dr("EquipamentoDataEntrada")
                ' txtNotaFiscal.Text = dr("NotaFiscalNumero").ToString()
                estadoAtual = dr("EquipamentoStatusDescricao").ToString()
                lblCliente.Text = dr("ClienteNome").ToString()

                lblIDCli.Text = dr("ClienteID").ToString()
                lblIDCli.Text = CStr(CInt(lblIDCli.Text).ToString("D5")) ' Resultado no Label: 00000

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) SelectFromtbEquipamentosOS() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function
    '*******************************************************************************************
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
        Dim str As String = ""
        Try
        'lblIDCli.Text = CStr(CInt(lblIDCli.Text).ToString("D5")) ' Resultado no Label: 00000
            LVItem.StateImageIndex = ic.icones.EQUIPAMENTO_AGUARDANDO_APROVAR_ORCAMENTO

            iCustoTotal = iQuantidade * CDbl(mCusto)

            LVItem.Text = ""
            '  Inclui o item no ListView
            lvProduct.Items.Add(LVItem)
            '  Atribui as demais linhas ao subitens
            ' strCodigo = CStr(CInt(strCodigo).ToString("D10")) ' Resultado no Label: 00000
            LVItem.SubItems.Add(strCodigo.ToString)

            LVItem.SubItems.Add(so.FormataQtde(iQuantidade))
            LVItem.SubItems.Add(strDescricao.ToString)
            LVItem.SubItems.Add(mCusto.ToString)
            LVItem.SubItems.Add(iCustoTotal.ToString("#,###.00"))
            LVItem.SubItems.Add(FormatDateTime(CDate(strData), DateFormat.ShortDate))
            LVItem.SubItems.Add(IIf(strFinalizado = True, "S", "N"))

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) AtualizaLV() -> " + ex.ToString)
        End Try

        ''Redimenciona as colunas do LV
        For Each lc As ColumnHeader In lvProduct.Columns
            lc.Width = -1
        Next

        ''Seleciona o último ítem no listview
        lvProduct.EnsureVisible(0)

    End Sub


    Private Function PreencheListView() As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim iCustoTotal As Double = 0.0


        Dim strQueryPrincipal As String = "SELECT * From ServicosOS Where OS = " + lblOS.Text + " ORDER By ServicoID DESC;"

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()


            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()

                ' dr("CodigoEAN").ToString)
                ' Se tiver valor de mão de obra já incluso não mostra o valor para o técnico
                If InStr(1, dr("CodigoEAN").ToString, "MO#", CompareMethod.Text) <> 1 Then

                    Call AtualizaLV( _
                                    dr("Quantidade").ToString(), _
                                    dr("Descricao").ToString(), _
                                    dr("Custo").ToString(), _
                                    dr("Data").ToString(), _
                                    CBool(dr("Finalizado").ToString()), _
                                    dr("CodigoEAN").ToString)

                    iCustoTotal = iCustoTotal + CDbl(dr("Custo")) * CDbl(dr("Quantidade")) 'CDbl(mCusto)

                    lblTotal.Text = iCustoTotal.ToString("#,###.00")


                End If

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] PreencheListView() -> " + ex.ToString)
            Call GeraLog("[Erro] PreencheListView(strQuery) -> " + vbCrLf + strQueryPrincipal)

            Return CodigoRetorno.Exception
        End Try

        
        Return CodigoRetorno.Sucesso

    End Function


    Private Function PreencheHistorico() As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        ' Dim texto As String
        ' Dim i As Integer

        Dim strQueryPrincipal As String = "SELECT TOP 50 EquipamentoOS, ModeloEquipamento,DataInicio FROM HistoricoConserto Order By DataInicio Desc "

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                lstHistorico.Items.Add(dr("DataInicio").ToString() + " : " + dr("EquipamentoOS").ToString() + " : " + dr("ModeloEquipamento").ToString())
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) PreencheHistorico() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    Private Sub linkAtualizaStatus_LinkClicked(sender As System.Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles linkAtualizaStatus.LinkClicked
        Dim iRet As Integer
        Dim iCodDesc As Integer = 0

        If cmbAlteraStatus.SelectedIndex = -1 Then
            If cmbAlteraStatus.Text = String.Empty Then MsgBox("Selecione um novo status primeiro.", MsgBoxStyle.Critical, "Erro")
            Exit Sub
        End If

        If cmbAlteraStatus.Text = String.Empty Then MsgBox("Selecione uma opção primeiro.", MsgBoxStyle.Critical, "Erro") : Exit Sub

        'If txtStatusAtual.Text = "Ordem de Serviço finalizada" Then MsgBox("Não é possível alterar o status de uma Ordem de Serviços Finalizada", MsgBoxStyle.Critical, "Erro") : Exit Sub

        iRet = GetEquipStatusCod(cmbAlteraStatus.Text, iCodDesc)

        If iRet <> CodigoRetorno.Sucesso Then MsgBox(TrataRetorno(iRet)) : Exit Sub

        'Retorna o código do status a partir da descrição do status
        iRet = GetEquipStatusCod(cmbAlteraStatus.Text, iCodDesc)

        If iRet = CodigoRetorno.Sucesso Then UpdateStatusOS(lblOS.Text, iCodDesc)

        MsgBox(TrataRetorno(iRet))

        If iRet = CodigoRetorno.Sucesso Then
            ' txtStatusAtual.Text = cmbAlteraStatus.Text
            linkAtualizaStatus.LinkColor = Color.Blue
            ' Label5.Text = "Status Atual: " + cmbAlteraStatus.Text

            GeraLog("[Info] linkAtualizaStatus() => Status atual alterado para: " + cmbAlteraStatus.Text)

            linkAtualizaStatus.Visible = False
        End If



    End Sub

    Private Function PreencheStatusOS() As Integer 'Preenche ListBox com descrição statusw
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()

        Dim strQueryPrincipal As String = "SELECT * From EquipamentoStatusDescricao WHERE EquipamentoStatusCod <> 7" ' 7 = FINALIZAR O´S). 

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                'If dr("EquipamentoStatusCod").ToString <> "1" And dr("EquipamentoStatusCod").ToString <> "0" And dr("EquipamentoStatusCod").ToString() <> "7" Then ' Se for sttus inicial não precisa aparecer para o técnico 
                cmbAlteraStatus.Items.Add(dr("EquipamentoStatusDescricao").ToString())
                'End If
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) PreencheStatusOS() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Private Sub btFinalizaOS_Click(sender As System.Object, e As System.EventArgs) Handles btFinalizaOS.Click

        FecharOS()

    End Sub


    Private Sub cmbAlteraStatus_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cmbAlteraStatus.SelectedIndexChanged

        'If cmbAlteraStatus.Text <> txtStatusAtual.Text Then
        'linkAtualizaStatus.LinkColor = Color.Red
        'Else
        'linkAtualizaStatus.LinkColor = Color.Blue
        'End If

        estadoNovo = cmbAlteraStatus.Text ' Valor selecionado no combobox

        If estadoNovo <> estadoAtual Then
            linkAtualizaStatus.LinkColor = Color.Red
            linkAtualizaStatus.Visible = True
        End If

    End Sub

    Private Sub FecharOS()
        Dim iRet As Integer
        Dim iStatusOS As Integer

        ' If txtStatusAtual.Text = "Aguardando Orçamento" Then
        'MsgBox("Não é possivel finalizar uma OS aberta!! Mude o status do serviço primeiro.", MsgBoxStyle.Critical, "Erro no processo")
        'Exit Sub
        'End If

        'Verifica o status da OS
        iRet = GetSatusOS(lblOS.Text, iStatusOS)

        If iRet <> CodigoRetorno.Sucesso Then
            Call GeraLog("[Erro] frmFecharOS_Load() -> iRet= " + iRet.ToString)
            MsgBox("Ocorreu um erro ao ler o Status desta Ordem de Serviço. Por favor. Tente de novo mais tarde,", MsgBoxStyle.Critical, "")
            Exit Sub
        End If

        If iStatusOS = 0 Then
            'MsgBox("Esta Ordem de Serviço não pode ser fechada. Altere para um status válido.", MsgBoxStyle.Critical)
            Dim frm1 As New frmMsgFecharOS
            frm1.lblMensagem.Text = "Não é possível fechar uma OS excluída."
            frm1.GroupBox1.Visible = False
            frm1.ShowDialog()
            frm1 = Nothing
            Exit Sub
        End If

        If iStatusOS = 7 Then
            'MsgBox("Esta Ordem de Serviço não pode ser fechada. Altere para um status válido.", MsgBoxStyle.Critical)
            Dim frm1 As New frmMsgFecharOS
            frm1.lblMensagem.Text = "Está OS já está fechada." + vbCrLf + "Abra uma nova OS se necessário."
            frm1.GroupBox1.Visible = False
            frm1.ShowDialog()
            frm1 = Nothing

            Exit Sub
        End If

        If iStatusOS <> 6 And iStatusOS <> 8 And iStatusOS <> 9 Then
            ' MsgBox("Esta Ordem de Serviço não pode ser fechada. Altere para um status válido.", MsgBoxStyle.Critical)
            Dim frm1 As New frmMsgFecharOS
            frm1.lblMensagem.Text = "Esta Ordem de Serviço não pode ser fechada." + vbCrLf + "Altere para um status válido."
            frm1.GroupBox1.Visible = True
            frm1.ShowDialog()
            frm1 = Nothing

            Exit Sub
        End If

        If so.userPermiteFecharOS = False And so.UserAdmin = False Then
            MsgBox("Você não tem acesso a está parte do sistema!!", MsgBoxStyle.Critical)
            Dim frm1 As New frmMsgFecharOS
            frm1.lblMensagem.Text = "Você não tem acesso a está parte do sistema!!" + vbCrLf + "Solicite permissão ao ADM."
            frm1.GroupBox1.Visible = False
            frm1.ShowDialog()
            frm1 = Nothing
            Exit Sub
        End If


        Dim frm As New frmFecharOS
        frm.txtOS.Text = lblOS.Text
        frm.Show()
        frm = Nothing
    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub


    Private Sub pFecharOS_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pFecharOS.MouseDown
        PosXY(pFecharOS.Location.X + 5, pFecharOS.Location.Y + 5, pFecharOS)
    End Sub

    Private Sub pFecharOS_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pFecharOS.MouseUp
        PosXY(pFecharOS.Location.X - 5, pFecharOS.Location.Y - 5, pFecharOS)

        Call FecharOS()
    End Sub

    Private Sub SelecionaItemComboBoxEquipamento(ByVal FindString As String)

        Dim indice As Integer = cmbAlteraStatus.FindStringExact(FindString)

        ' Verifica se o item foi encontrado (se -1, não existe na lista)
        If indice <> -1 Then
            cmbAlteraStatus.SelectedIndex = indice
        End If
    End Sub

    Private Sub cmbAlteraStatus_SelectionChangeCommitted(sender As Object, e As System.EventArgs) Handles cmbAlteraStatus.SelectionChangeCommitted
        estadoAtual = cmbAlteraStatus.Text ' Valor atual no combobox antes da alteração
    End Sub

    Private Sub p2_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles p2.MouseDown
        PosXY(p2.Location.X + 5, p2.Location.Y + 5, p2)
    End Sub

    Private Sub p1_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles p1.MouseDown
        PosXY(p1.Location.X + 5, p1.Location.Y + 5, p1)
    End Sub

    Private Sub p2_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles p2.MouseUp
        PosXY(p2.Location.X - 5, p2.Location.Y - 5, p2)

        addGastos()

        AplicarEfeitoZebrado(lvProduct)

        Call geraOStxt(lvProduct)

    End Sub


    Private Sub p1_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles p1.MouseUp
        PosXY(p1.Location.X - 5, p1.Location.Y - 5, p1)

        txtCodigo.Text = ""
        txtQtde.Text = ""
        txtDesc.Text = ""
        txtPrecoUnit.Text = ""
        txtCodigoRastreio.Text = ""

    End Sub


    Private Sub addGastos()
        If cmbAlteraStatus.Text = "Aguardando Orçamento" Then
            MsgBox("Não é possivel adicionar itens em uma OS aberta!! Mude o status do serviço primeiro.", MsgBoxStyle.Critical, "Erro no processo")
            Exit Sub
        End If

        Dim iRet As Integer = 0

        If cmbAlteraStatus.Text = "Ordem de Serviço finalizada" Then MsgBox("Não é possível adicionarpeças e serviços em uma Ordem de Serviços Finalizada", MsgBoxStyle.Critical, "Erro") : Exit Sub

        If txtDesc.Text = String.Empty Then MsgBox("Preencha a descrição do item", MsgBoxStyle.Critical, "Erro") : Exit Sub

        Call FormataListView(lvProduct, False) 'Faz a formatação inicial da ListView

        iRet = InsertIntoServicoOS(lblOS.Text, txtDesc.Text, txtPrecoUnit.Text, Now, chkWait.CheckState, CInt(txtQtde.Text), txtCodigo.Text, txtCodigoRastreio.Text)

        Call PreencheListView() 'Preenche ListView com os materiais usados na OS selecionada

        'MsgBox(TrataRetorno(iRet))

    End Sub

    Private Sub frmExecutaOS_Resize(sender As Object, e As System.EventArgs) Handles Me.Resize
        Try

            lblDt.Left = Me.Width - lblDt.Width - 40
            lblDataEntrada.Left = Me.Width - lblDataEntrada.Width - 40
            pFecharOS.Left = Me.Width - pFecharOS.Width - 30
            lblMsg1.Left = 5

            lblGarantia.Left = Me.Width - lblGarantia.Width - lblDt.Width - 60

            Panel1.Width = Me.Width - 50
            txtDefeitoReclamado.Width = Me.Width - 50


            cmbAlteraStatus.Left = Me.Width - cmbAlteraStatus.Width - pFecharOS.Width - 70
            lblStsAtual.Left = cmbAlteraStatus.Left
            linkAtualizaStatus.Left = cmbAlteraStatus.Left + cmbAlteraStatus.Width - linkAtualizaStatus.Width - 10

            'pFecharOS.Left = Panel2.Width - pFecharOS.Width
        Catch ex As Exception

        End Try

    End Sub

    Public Sub AplicarEfeitoZebrado(ByVal lv As ListView)
        ' Desativa as linhas de grade padrão para não chocar com as cores
        lv.GridLines = False

        ' Percorre todas as linhas do ListView
        For i As Integer = 0 To lv.Items.Count - 1
            If i Mod 2 = 0 Then
                ' Linhas pares: cor branca padrão
                lv.Items(i).BackColor = Color.White
            Else
                ' Linhas ímpares: cor personalizada (Ex: Cinza bem claro)
                lv.Items(i).BackColor = Color.FromArgb(240, 240, 240)
            End If
        Next
    End Sub


    Private Sub p2_Click(sender As System.Object, e As System.EventArgs) Handles p2.Click

    End Sub

    Private Sub pFecharOS_Click(sender As System.Object, e As System.EventArgs) Handles pFecharOS.Click

    End Sub
End Class