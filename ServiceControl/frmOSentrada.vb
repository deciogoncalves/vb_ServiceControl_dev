Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports ServiceControl.ClsProperties

Public Class frmOSentrada
    'Flags para verificar se foi criado um registro novo e o mesmo não foi salvo e evitar erro na gravação da ordem de serviço.
    Dim iVerificaEquipmanto As Boolean
    Dim iVerificaFabricante As Boolean
    Dim iVerificaModelo As Boolean

    Private Sub frmOSentrada_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
 
    End Sub
    '---------------------------------------------------------------------------------------------------------------------------

    Private Sub frmOSentrada_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        'picFotoCli.Image = Image.FromFile(so.LogoCliente)
        lbClienteInfo.Text = ""

        Me.Text = so.NomeEmpresa

        txtData.Text = FormatDateTime(Now, DateFormat.ShortDate)

        'Preenche as combo box
        Try
            'cmbEquipTipo.Items.Clear()
            'cmbEquiptoMarca.Items.Clear()
            'cmbEquiptoModelo.Items.Clear()

            'Call GetEquipTipo()
            'Call GetEquipMarca()
            'Call GetEquipModelo()

            PreencheComboEquipTipo(cmbEquipTipo)
            PreencheComboEquipMarca(cmbEquiptoMarca)
            'PreencheComboEquipModelo(cmbEquiptoModelo)

            DataGridView1.Rows.Clear()

            DataGridView1.DefaultCellStyle.Font = New Font("Tahoma", 12)

            '---inclui colunas no controle DataGridView---
            DataGridView1.Columns.Add("001", "Código Interno")
            DataGridView1.Columns.Add("002", "Cliente Nome")
            DataGridView1.Columns.Add("003", "Endereço")
            DataGridView1.Columns.Add("004", "Bairro")
            DataGridView1.Columns.Add("005", "Tel Fixo")
            DataGridView1.Columns.Add("006", "Email")
            DataGridView1.Columns.Add("007", "Contato")


        Catch ex As Exception

        End Try
    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs)
        frmLocalizaCliente.ShowDialog()
    End Sub

    Private Sub btLocalizaCliente_Click(sender As System.Object, e As System.EventArgs) Handles btLocalizaCliente.Click
        'frmLocalizaCliente.ShowDialog()

        Dim frm As New frmLocalizaCliente
        frm.ShowDialog()
        frm = Nothing

        lbClienteInfo.Text = so.Cliente.CodigoInterno.ToString + " - " + so.Cliente.Nome

    End Sub

    Private Sub btNewCli_Click(sender As System.Object, e As System.EventArgs) Handles btNewCli.Click
        'frmCadastroDeCliente.ShowDialog()
        Dim frm As New frmCadastroDeCliente
        frm.ShowDialog()
        frm = Nothing

    End Sub

    '-------------------- Database --------------------------------------------

    Private Function GetEquipTipo() As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        ' Dim strDr As String

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        Dim str As String
        str = "SELECT DISTINCT TipoEquipamento From EquipamentoTipo"

        Try

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()
                If dr("TipoEquipamento").ToString <> "" Then cmbEquipTipo.Items.Add(dr("TipoEquipamento").ToString)
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) GetEquipTipo() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Private Function GetEquipMarca() As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor


        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()

        Dim strQuery As String = "SELECT DISTINCT MarcaEquipamento From EquipamentoMarca"

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQuery, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()
                If dr("MarcaEquipamento").ToString <> "" Then cmbEquiptoMarca.Items.Add(dr("MarcaEquipamento").ToString)
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) GetEquipTipo() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    Public Function GetEquipModelo() As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor


        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        Dim strQuery As String = "SELECT DISTINCT ModeloEquipamento From EquipamentoModelo"
        'str = "SELECT * From EquipamentoModelo"


        Try

            Dim cmd As SqlCommand = New SqlCommand(strQuery, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()
                If dr("ModeloEquipamento").ToString <> "" Then cmbEquiptoModelo.Items.Add(dr("ModeloEquipamento").ToString.Trim)
                'cmbOperadora.Items.Add("Vivo")
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) GetEquipModelo() -> " + ex.ToString + vbCrLf + strQuery)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Private Sub btAddEquip_Click(sender As System.Object, e As System.EventArgs) Handles btAddEquip.Click

        If btAddEquip.ForeColor = Color.Black Then Exit Sub

        Dim iRet As Integer

        iRet = InsertIntoEquiptoTipo(cmbEquipTipo.Text)

        If iRet = CodigoRetorno.Sucesso Then
            btAddEquip.ForeColor = Color.Black
            iVerificaEquipmanto = False
        End If


    End Sub

    Private Sub cmbEquipTipo_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles cmbEquipTipo.KeyPress
        ' btAddEquip.ForeColor = Color.Red
        ' iVerificaEquipmanto = True
    End Sub

    Private Sub Panel2_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub btEquipMarca_Click(sender As System.Object, e As System.EventArgs) Handles btEquipMarca.Click
        If btEquipMarca.ForeColor = Color.Black Then Exit Sub

        Dim iRet As Integer

        iRet = InsertIntoEquiptoMarca(cmbEquiptoMarca.Text)

        If iRet = CodigoRetorno.Sucesso Then
            iVerificaFabricante = False
            btEquipMarca.ForeColor = Color.Black
        End If

    End Sub

    Private Sub cmbEquiptoMarca_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles cmbEquiptoMarca.KeyPress
        btEquipMarca.ForeColor = Color.Red
        iVerificaFabricante = True
    End Sub

    Private Sub btAddModelo_Click(sender As System.Object, e As System.EventArgs) Handles btAddModelo.Click
        If btAddModelo.ForeColor = Color.Black Then Exit Sub

        Dim iRet As Integer

        iRet = InsertIntoEquiptoModelo(cmbEquiptoModelo.Text)

        If iRet = CodigoRetorno.Sucesso Then
            iVerificaModelo = False
            btAddModelo.ForeColor = Color.Black
        End If

    End Sub


    Private Sub ComboBox3_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles cmbEquiptoModelo.KeyPress
        btAddModelo.ForeColor = Color.Red
        iVerificaModelo = True
    End Sub

    Private Sub cmbEquiptoModelo_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cmbEquiptoModelo.SelectedIndexChanged

    End Sub

    Private Sub SaveOS()
        Dim iRet As Integer

        If so.Cliente.CodigoInterno = String.Empty Then
            MsgBox("Cliente não foi selecionado!!", MsgBoxStyle.Critical, "Erro!!!")
            GeraLog("[Erro] SaveOS() -> Não selecionou nenhum cliente")
            Exit Sub
        End If


        If cmbEquipTipo.SelectedIndex = -1 Then
            MsgBox("Selecione um equipamento!", MsgBoxStyle.Critical, "Erro!!!")
            GeraLog("[Erro] SaveOS() -> Não selecionou nenhum equipamento")
            Exit Sub
        End If

        If cmbEquiptoMarca.SelectedIndex = -1 Then
            MsgBox("Selecione um fabricante!", MsgBoxStyle.Critical, "Erro!!!")
            GeraLog("[Erro] SaveOS() -> Não selecionou nenhum fabricante")
            Exit Sub
        End If

        If cmbEquiptoModelo.SelectedIndex = -1 Then
            MsgBox("Selecione o modelo do equipamento!", MsgBoxStyle.Critical, "Erro!!!")
            GeraLog("[Erro] SaveOS() -> Não selecionou o modelo do equipamento")
            Exit Sub
        End If

        If txtDescricao.Text = "" Then
            MsgBox("Coloque uma breve descrição para melhor identificar esta OS", MsgBoxStyle.Critical)
            GeraLog("[Erro] SaveOS() -> Não digitou uma breve descrição")
            Exit Sub
        End If

        Dim newDateFormat As String = PreparaDataParaSQL(txtData.Text.Trim)

        'btSalvar.Enabled = False

        '----------------------------  Salva o modelo, tipo e fabricante somente se não existir na base de dados ---------------------------------
        If iVerificaEquipmanto = True Then
            iRet = InsertIntoEquiptoTipo(cmbEquipTipo.Text)
            If iRet <> CodigoRetorno.Sucesso Then MsgBox("Ocorreu um erro gravando o registro. Tente novamente mais tarde.", MsgBoxStyle.Critical) : Exit Sub
            iVerificaEquipmanto = False
        End If

        If iVerificaFabricante = True Then
            iRet = InsertIntoEquiptoMarca(cmbEquiptoMarca.Text)
            If iRet <> CodigoRetorno.Sucesso Then MsgBox("Ocorreu um erro gravando o registro. Tente novamente mais tarde.", MsgBoxStyle.Critical) : Exit Sub
            iVerificaFabricante = False
        End If

        If iVerificaModelo = True Then
            iRet = InsertIntoEquiptoModelo(cmbEquiptoModelo.Text)
            If iRet <> CodigoRetorno.Sucesso Then MsgBox("Ocorreu um erro gravando o registro. Tente novamente mais tarde.", MsgBoxStyle.Critical) : Exit Sub
            iVerificaModelo = False
        End If
        '--------------------------------------------------------------------------------------------------
        '----------------------  IMPLEMENTAR AQUI O CÓDIGO DA NOVA OS -------------------------------------
        pSave.Enabled = False

        Dim iOs_Atual As Integer

        ' Dim dt As String = PreparaDataParaSQL(txtData.Text)

        iRet = GetOSAtualEX(iOs_Atual) 'Pega o último número de OS gerado
        iOs_Atual += 1 ' Soma mais 1 para criar uma nova OS

        txtOS.Text = so.FormataOS(iOs_Atual)

        iRet = InsertIntoTblOrdemServiço( _
                                          txtOS.Text, _
                                          so.Cliente.CodigoInterno,
                                          StatusOS.EQUIPAMENTO_AGUARDANDO_ORCAMENTO, _
                                          txtNumeroSerie.Text, _
                                          cmbEquiptoModelo.Text, _
                                          cmbEquipTipo.Text, _
                                          cmbEquiptoMarca.Text,
                                          newDateFormat, _
                                          txtDescricao.Text, _
                                          txtNotaFiscal.Text, _
                                          IIf(rbYes.Checked = True, 1, 0) _
                                          )

        ' pSave.Enabled = True

        Try
            If iRet = CodigoRetorno.Sucesso Then
                Call GeraLog("[Info] SaveOS() --> OS " + txtOS.Text + " criada em " + Now)
                pSave.Enabled = False
                pNewOS.Enabled = True
            Else
                Call GeraLog("[Erro] SaveOS() --> OS " + txtOS.Text + " não criada " + Now)
            End If

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) SaveOS() --> " + ex.ToString)
        End Try

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical, "")
            Exit Sub
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information, "")
        End If

        'txtData.Text = FormatDateTime(Now, DateFormat.ShortDate)


    End Sub

    Private Sub btEditar_Click(sender As System.Object, e As System.EventArgs) Handles btEditar.Click
        Dim frm As New frmUpdateUser
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub txtDescricao_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles txtDescricao.KeyDown
        'Breve descrição do problema ou serviço solicitado (max 200 caracteres)  
        Try
            Dim iCont As Integer
            iCont = 200 - txtDescricao.Text.Length
            lblDesc1.Text = "Descrição do problema ou serviço solicitado (disponível " + iCont.ToString + " caracteres)"
        Catch ex As Exception

        End Try

    End Sub

    Private Sub txtDescricao_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtDescricao.KeyPress

    End Sub

    Private Sub txtDescricao_KeyUp(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles txtDescricao.KeyUp
        'Breve descrição do problema ou serviço solicitado (max 200 caracteres)  
        Try
            Dim iCont As Integer
            iCont = 200 - txtDescricao.Text.Length
            lblDesc1.Text = "Descrição do problema ou serviço solicitado (disponível " + iCont.ToString + " caracteres)"
        Catch ex As Exception

        End Try
    End Sub

    'Botao Printer
    Private Sub pPrinter_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseDown
        Call PosXY(pPrinter.Location.X + 5, pPrinter.Location.Y + 5, pPrinter)
    End Sub

    Private Sub pPrinter_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseUp
        Call PosXY(pPrinter.Location.X - 5, pPrinter.Location.Y - 5, pPrinter)

        Try
            Dim iRet As Integer
            Dim iStatusOS As Integer

            If txtOS.Text = String.Empty Then so.Mensagem("Não existe nenhuma OS criada neste momento para imprimir.", False) : Exit Sub

            'Verifica o status da OS
            iRet = GetSatusOS(txtOS.Text, iStatusOS)

            If iStatusOS = CodigoRetorno.RegistroNaoEncontrado Then
                Call GeraLog("[frmOSentrada.pPrinter_MouseUp] -> Ordem de serviço número " + txtOS.Text + " não encontrada")
                so.Mensagem("Ordem de serviço número " + txtOS.Text + " não encontrada. " + vbCrLf + "Impossível imprimir.", False)
                Exit Sub
            End If

            If iRet <> CodigoRetorno.Sucesso Then so.Mensagem("Não foi possível ler o status desta OS. Tente novamente mais tarde.", False) : Exit Sub

            If iStatusOS <> 1 Then
                so.Mensagem("Esta Ordem de Serviço não é de entrada", False)
                Exit Sub
            End If

            Dim frm As New frmSelPrint
            frm.ImprimeOrcamento = True
            frm.numOS = txtOS.Text
            frm.lblOS.Text = txtOS.Text
            frm.ShowDialog()
            frm = Nothing

        Catch ex As Exception
            Call GeraLog("[frmOSentrada.pPrinter_MouseUp] (exception) -> " + ex.ToString)
        End Try

    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub

    'Botão Fechar
    Private Sub pSave_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseDown
        Call PosXY(pSave.Location.X + 5, pSave.Location.Y + 5, pSave)
    End Sub

    Private Sub pSave_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseUp
        Call PosXY(pSave.Location.X - 5, pSave.Location.Y - 5, pSave)
        Call SaveOS()

    End Sub

    Private Sub pNewOS_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pNewOS.MouseDown
        Call PosXY(pNewOS.Location.X + 5, pNewOS.Location.Y + 5, pNewOS)
    End Sub

    Private Sub pNewOS_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pNewOS.MouseUp

        Call PosXY(pNewOS.Location.X - 5, pNewOS.Location.Y - 5, pNewOS)

        'Limpa a tela
        so.ClearTextBox(Me)

        cmbEquipTipo.Text = ""
        cmbEquiptoMarca.Text = ""
        cmbEquiptoModelo.Text = ""
        lbClienteInfo.Text = ""

        txtData.Text = FormatDateTime(Now, DateFormat.ShortDate)

        Try
            cmbEquipTipo.Items.Clear()
            cmbEquiptoMarca.Items.Clear()
            cmbEquiptoModelo.Items.Clear()

            Call GetEquipTipo()
            Call GetEquipMarca()
            Call GetEquipModelo()

            DataGridView1.Rows.Clear()

            pSave.Enabled = True
            pNewOS.Enabled = False

        Catch ex As Exception
            Call GeraLog("[pNewOS_MouseUp] (exception) -> " + ex.ToString)
        End Try

    End Sub

    Private Sub pSave_Click(sender As System.Object, e As System.EventArgs) Handles pSave.Click

    End Sub

    Private Sub pNewOS_Click(sender As System.Object, e As System.EventArgs) Handles pNewOS.Click

    End Sub

    Private Sub pPrinter_Click(sender As System.Object, e As System.EventArgs) Handles pPrinter.Click

    End Sub

    Private Sub pSave_PaddingChanged(sender As Object, e As System.EventArgs) Handles pSave.PaddingChanged

    End Sub

    Private Sub pNewOS_QueryAccessibilityHelp(sender As Object, e As System.Windows.Forms.QueryAccessibilityHelpEventArgs) Handles pNewOS.QueryAccessibilityHelp

    End Sub

    Private Sub PF_add_Click(sender As System.Object, e As System.EventArgs) Handles PF_add.Click

    End Sub

    Private Sub PF_add_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles PF_add.MouseDown
        Call PosXY(PF_add.Location.X + 5, PF_add.Location.Y + 5, PF_add)
    End Sub

    Private Sub PF_add_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles PF_add.MouseUp
        Call PosXY(PF_add.Location.X - 5, PF_add.Location.Y - 5, PF_add)

        Dim frm As New frmAddModelo
        frm.ShowDialog()
        frm = Nothing

        If RetornoParametro <> "" Then

            cmbEquiptoModelo.Items.Clear()
            Call GetEquipModelo()

            Dim indice As Integer = cmbEquiptoModelo.FindStringExact(RetornoParametro)

            ' Verifica se o item foi encontrado (se -1, não existe na lista)
            If indice <> -1 Then
                cmbEquiptoModelo.SelectedIndex = indice
            End If

        End If

        RetornoParametro = vbEmpty

    End Sub

    Private Sub pAddFabricante_Click(sender As System.Object, e As System.EventArgs) Handles pAddFabricante.Click

    End Sub

    Private Sub pAddFabricante_LoadProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles pAddFabricante.LoadProgressChanged

    End Sub

    Private Sub pAddFabricante_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pAddFabricante.MouseDown
        Call PosXY(pAddFabricante.Location.X + 5, pAddFabricante.Location.Y + 5, pAddFabricante)
    End Sub

    Private Sub pAddFabricante_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pAddFabricante.MouseUp
        Call PosXY(pAddFabricante.Location.X - 5, pAddFabricante.Location.Y - 5, pAddFabricante)

        Dim frm As New frmAddFabricante

        frm.ShowDialog()
        frm = Nothing

        If RetornoParametro <> "" Then

            cmbEquiptoMarca.Items.Clear()
            Call GetEquipMarca()

            'cmbEquipTipo.Items.Clear()
            'cmbEquiptoMarca.Items.Clear()
            'cmbEquiptoModelo.Items.Clear()

            'Call GetEquipTipo()
            'Call GetEquipMarca()
            'Call GetEquipModelo()


            Dim indice As Integer = cmbEquiptoMarca.FindStringExact(RetornoParametro)

            ' Verifica se o item foi encontrado (se -1, não existe na lista)
            If indice <> -1 Then
                cmbEquiptoMarca.SelectedIndex = indice
            End If

        End If

        RetornoParametro = vbEmpty

    End Sub

    Private Sub PictureBox1_Click(sender As System.Object, e As System.EventArgs) Handles pAddEquipamento.Click

    End Sub

    Private Sub pAddEquipamento_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pAddEquipamento.MouseDown
        Call PosXY(pAddEquipamento.Location.X + 5, pAddEquipamento.Location.Y + 5, pAddEquipamento)
    End Sub

    Private Sub pAddEquipamento_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pAddEquipamento.MouseUp
        Call PosXY(pAddEquipamento.Location.X - 5, pAddEquipamento.Location.Y - 5, pAddEquipamento)

        Dim frm As New frmAddEquipamento

        frm.ShowDialog()
        frm = Nothing

        If RetornoParametro <> "" Then

            cmbEquipTipo.Items.Clear()

            Call GetEquipTipo()

            Dim indice As Integer = cmbEquipTipo.FindStringExact(RetornoParametro)

            ' Verifica se o item foi encontrado (se -1, não existe na lista)
            If indice <> -1 Then
                cmbEquipTipo.SelectedIndex = indice
            End If

        End If

        RetornoParametro = vbEmpty


    End Sub

    Public Sub ConfigurarUsabilidadeDataGrid(ByVal dgv As DataGridView)

        ' Desativa os estilos visuais para permitir a personalização
        dgv.EnableHeadersVisualStyles = False

        ' Define a cor de fundo do cabeçalho quando ele é selecionado/clicado
        ' para ser idêntica à cor normal.
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = DataGridView1.ColumnHeadersDefaultCellStyle.BackColor

        ' Se quiser desativar a ordenação chata ao clicar no cabeçalho, defina também:
        For Each coluna As DataGridViewColumn In dgv.Columns
            coluna.SortMode = DataGridViewColumnSortMode.NotSortable
        Next

        '-----------------------------------------
        '   Desativa o visual padrão do SO
        'dgv.EnableHeadersVisualStyles = False

        ' Impede que o cabeçalho mude de cor quando selecionado
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = DataGridView1.ColumnHeadersDefaultCellStyle.BackColor
        dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = DataGridView1.ColumnHeadersDefaultCellStyle.ForeColor
        '......................................
        ' Bloqueia totalmente o DataGridView
        dgv.ReadOnly = True

        ' Opcional: Impede o usuário de adicionar novas linhas ou deletar linhas existentes
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False

        ' Seleciona a linha inteira ao invés de apenas uma célula
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        ' Ajusta o tamanho das colunas para preencher o espaço disponível
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' Impede o usuário de alterar a ordem das colunas
        dgv.AllowUserToOrderColumns = False

        ' Remove a linha em branco que fica no final para inserção manual
        dgv.AllowUserToAddRows = False

        ' Oculta a coluna lateral padrão de seleção
        dgv.RowHeadersVisible = False
    End Sub

    Private Sub cmbEquipTipo_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cmbEquipTipo.SelectedIndexChanged
        preencheModeloEquipamento(cmbEquiptoModelo, cmbEquipTipo.Text, cmbEquiptoMarca.Text)
    End Sub


    Public Function preencheModeloEquipamento(ByVal cmb As ComboBox, ByVal strTipoEquipamento As String, ByVal strMarcaEquipamento As String) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        cmb.Items.Clear()

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        ' Dim strQuery As String = "SELECT DISTINCT ModeloEquipamento From EquipamentoModelo"
        Dim strQueryAux As String = ""
        Dim strQuery As String = "SELECT DISTINCT ModeloEquipamento " + vbCrLf _
                & ",tipoEquipamento " + vbCrLf _
                & ",MarcaEquipamento " + vbCrLf _
                & "FROM tbEquipamentosOS " + vbCrLf _
                & "INNER JOIN EquipamentoTipo " + vbCrLf _
                & "ON EquipamentoTipo.tbl_ID = tbEquipamentosOS.Equip_Tipo " + vbCrLf _
                & "INNER JOIN EquipamentoModelo " + vbCrLf _
                & "ON EquipamentoModelo.tbl_ID = tbEquipamentosOS.Equip_Modelo " + vbCrLf _
                & "INNER JOIN EquipamentoMarca " + vbCrLf _
                & "ON EquipamentoMarca.tbl_ID = tbEquipamentosOS.Equip_Fabricante " + vbCrLf


        If strMarcaEquipamento <> "" Then
            strQueryAux = "WHERE MarcaEquipamento = '" + strMarcaEquipamento + "'" + vbCrLf _
                & " ORDER By ModeloEquipamento"
        End If

        If strTipoEquipamento <> "" Then
            strQueryAux = "WHERE TipoEquipamento  = '" + strTipoEquipamento + "'" + vbCrLf _
               & "ORDER By ModeloEquipamento"
        End If

        ' If strTipoEquipamento And strMarcaEquipamento <> "" Then
        If Not String.IsNullOrEmpty(strTipoEquipamento) AndAlso Not String.IsNullOrEmpty(strMarcaEquipamento) Then
            strQueryAux = "WHERE TipoEquipamento  = '" + strTipoEquipamento + "' AND MarcaEquipamento = '" + strMarcaEquipamento + "' " + vbCrLf _
              & "ORDER By ModeloEquipamento"
        End If

        strQuery = strQuery + strQueryAux

        If so.LogNivel >= 5 Then GeraLog("[Info] preencheModeloEquipamento(strQuery) -> " + vbCrLf + strQuery)

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQuery, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()
                If dr("ModeloEquipamento").ToString <> "" Then cmb.Items.Add(dr("ModeloEquipamento").ToString.Trim)
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) preencheModeloEquipamento() -> " + ex.ToString + vbCrLf + strQuery)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Private Sub cmbEquipTipo_SelectionChangeCommitted(sender As Object, e As System.EventArgs) Handles cmbEquipTipo.SelectionChangeCommitted
        preencheModeloEquipamento(cmbEquiptoModelo, cmbEquipTipo.Text, cmbEquiptoMarca.Text)
    End Sub

    Private Sub cmbEquiptoMarca_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cmbEquiptoMarca.SelectedIndexChanged
        preencheModeloEquipamento(cmbEquiptoModelo, cmbEquipTipo.Text, cmbEquiptoMarca.Text)
    End Sub

    Private Sub cmbEquiptoMarca_SelectionChangeCommitted(sender As Object, e As System.EventArgs) Handles cmbEquiptoMarca.SelectionChangeCommitted
        preencheModeloEquipamento(cmbEquiptoModelo, cmbEquipTipo.Text, cmbEquiptoMarca.Text)
    End Sub
End Class