Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports ServiceControl.ClsProperties

Public Class frmUpdateOS
    'Flags para verificar se foi criado um registro novo e o mesmo não foi salvo e evitar erro na gravação da ordem de serviço.
    Dim iVerificaEquipmanto As Boolean
    Dim iVerificaFabricante As Boolean
    Dim iVerificaModelo As Boolean

    Private Sub frmUpdateOS_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Call iGetEquipTipo()
        Call iGetEquipMarca()
        Call iGetEquipModelo()
        'Popula a TreeView
        Call PreencheTreeView()

        'Popula a comboBox com todos os status possíveis da OS
        Call PreencheStatusOS()

        Call FormataListView(lvProduct, False) 'Faz a formatação inicial da ListView 

        txtDescricao.MaxLength = 200
    End Sub
    Public Function iGetEquipTipo() As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Dim strDr As String

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        Dim str As String
        str = "SELECT * From EquipamentoTipo"

        Try

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()
                cmbEquipTipo.Items.Add(dr("TipoEquipamento").ToString)
                'cmbOperadora.Items.Add("Vivo")
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[GetEquipTipo] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    Public Function iGetEquipMarca() As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        Dim str As String
        str = "SELECT * From EquipamentoMarca"

        Try

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()
                cmbEquiptoMarca.Items.Add(dr("MarcaEquipamento").ToString)
                'cmbOperadora.Items.Add("Vivo")
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[GetEquipTipo] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Public Function iGetEquipModelo() As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        Dim str As String
        str = "SELECT * From EquipamentoModelo"

        Try

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()
                cmbEquiptoModelo.Items.Add(dr("ModeloEquipamento").ToString)
                'cmbOperadora.Items.Add("Vivo")
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[GetEquipModelo] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    Private Function PreencheTreeView() As Integer

        'define os nodes que iremos usar no treeview
        Dim NoRaiz As TreeNode = Nothing
        Dim NoPrincipal As TreeNode = Nothing
        Dim NoFilho As TreeNode = Nothing
        Dim strTitulo As String = "Ordem de Serviço"

        'define algumas constanes e variaveis usadas
        Dim nomePrincipal As String = String.Empty
        Dim nomeFilho As String = String.Empty
        Dim strOS As String = ""

        'retorna as tabelas do esquema
        tvwDados.Nodes.Clear()
        'inclui o node raiz
        NoRaiz = tvwDados.Nodes.Add(key:="Root", text:=strTitulo, imageIndex:=0, selectedImageIndex:=0)

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim strVerificaNull As String = String.Empty

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String

            ' str = "Select * From tbEquipamentosOS Order By EquipamentoOS ASC"

            str = "SELECT DISTINCT * From tbEquipamentosOS " _
                     & "INNER JOIN EquipamentoMarca ON (tbEquipamentosOS.Equip_Fabricante = EquipamentoMarca.tbl_ID) " _
                     & "INNER JOIN tbCliente ON (tbEquipamentosOS.ClienteID = tbCliente.ClienteCodigoInterno ) " _
                     & "INNER JOIN EquipamentoModelo ON (tbEquipamentosOS.Equip_Modelo =  EquipamentoModelo.tbl_ID) " _
                     & "INNER JOIN EquipamentoTipo ON (tbEquipamentosOS.Equip_Tipo = EquipamentoTipo.tbl_ID) " _
                     & "INNER JOIN EquipamentoStatusDescricao on (tbEquipamentosOS.EquipamentoStatus = EquipamentoStatusDescricao.EquipamentoStatusCod)" _
                     & "Where EquipamentoStatus = 0 Or EquipamentoStatus = 1 Or EquipamentoStatus = 2 Or EquipamentoStatus = 3 Or EquipamentoStatus = 4 Or EquipamentoStatus = 5 Or EquipamentoStatus = 6 Or EquipamentoStatus = 7 Order By EquipamentoOS ASC"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                strOS = dr("EquipamentoOS").ToString
                NoPrincipal = NoRaiz.Nodes.Add(key:="Table", text:=strOS, imageIndex:=2, selectedImageIndex:=3)

            End While

            conexaoAccess.Close()

            'expande todos os nós
            tvwDados.ExpandAll()

        Catch ex As Exception
            Call GeraLog("[frmUpdateOS] (PreencheTreeView) (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.UsuarioNaoEncontrado

    End Function

    Private Sub tvwDados_AfterSelect(sender As System.Object, e As System.Windows.Forms.TreeViewEventArgs) Handles tvwDados.AfterSelect
        'obtem o item selecionado
        Dim itemSelecionado As String = tvwDados.SelectedNode.ToString
        Dim iRet As Integer

        'remove a string TreeNode
        itemSelecionado = itemSelecionado.Replace("TreeNode: ", "")

        'verifica se o item é nulo
        If (e.Node.Parent IsNot Nothing) Then
            'verifica o tipo do no
            If (e.Node.Parent.GetType() Is GetType(TreeNode)) Then
                If e.Node.Parent.Text = "Usuário" Then
                    'mostra o nome da tabela e da coluna selecionada
                    MessageBox.Show(e.Node.Parent.Text + "." + itemSelecionado)
                Else
                    'mostra so o nome da tabela
                    'MessageBox.Show(itemSelecionado)
                    iRet = SelectOS(itemSelecionado)
                    Call FormataListView(lvProduct) 'Apaga tudo da listView
                    Call PreencheListView(itemSelecionado) 'Preenche a listView com os itens usados na OS

                End If

            End If
        End If
    End Sub


    Private Function SelectOS(ByVal strOS As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim strVerificaNull As String = String.Empty

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String

            'str = "Select * From tbEquipamentosOS Where EquipamentoOS = '" + strOS.Trim + "'"

            str = "SELECT * From tbEquipamentosOS " _
                    & "INNER JOIN EquipamentoMarca ON (tbEquipamentosOS.Equip_Fabricante = EquipamentoMarca.tbl_ID) " _
                    & "INNER JOIN tbCliente ON (tbEquipamentosOS.ClienteID = tbCliente.ClienteCodigoInterno ) " _
                    & "INNER JOIN EquipamentoModelo ON (tbEquipamentosOS.Equip_Modelo =  EquipamentoModelo.tbl_ID) " _
                    & "INNER JOIN EquipamentoTipo ON (tbEquipamentosOS.Equip_Tipo = EquipamentoTipo.tbl_ID) " _
                    & "INNER JOIN EquipamentoStatusDescricao on (tbEquipamentosOS.EquipamentoStatus = EquipamentoStatusDescricao.EquipamentoStatusCod)" _
                    & " Where EquipamentoOS = '" + strOS.Trim + "'"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                If Not IsDBNull(dr("Equip_NumeroSerie".ToString)) Then
                    txtNumeroSerie.Text = dr("Equip_NumeroSerie".ToString)
                End If

                If Not IsDBNull(dr("NotaFiscalNumero".ToString)) Then
                    txtNotaFiscal.Text = dr("NotaFiscalNumero".ToString)
                End If

                If Not IsDBNull(dr("EquipamentoDataEntrada".ToString)) Then
                    txtData.Text = dr("EquipamentoDataEntrada".ToString).ToString.Substring(1, 10)
                End If

                If Not IsDBNull(dr("EquipamentoDefeitoReclamado".ToString)) Then
                    txtDescricao.Text = dr("EquipamentoDefeitoReclamado".ToString)
                End If

                If Not IsDBNull(dr("ClienteID".ToString)) Then
                    txtClienteID.Text = dr("ClienteID".ToString)
                End If

                If Not IsDBNull(dr("ClienteNome".ToString)) Then
                    txtClienteNome.Text = dr("ClienteNome".ToString)
                End If

                If Not IsDBNull(dr("EquipamentoOS".ToString)) Then
                    txtOS.Text = dr("EquipamentoOS".ToString)
                End If

                cmbEquipTipo.SelectedIndex = cmbEquipTipo.FindString(dr("TipoEquipamento".ToString))
                cmbEquiptoMarca.SelectedIndex = cmbEquiptoMarca.FindString(dr("MarcaEquipamento".ToString))
                cmbEquiptoModelo.SelectedIndex = cmbEquiptoModelo.FindString(dr("ModeloEquipamento".ToString))

                cmbAlteraStatus.SelectedIndex = cmbAlteraStatus.FindString(dr("EquipamentoStatusDescricao".ToString))

                rbNo.Checked = True
                rbYes.Checked = False

                Try
                    If CBool(dr("EquipamentoEmGarantia").ToString) = True Then
                        rbNo.Checked = False
                        rbYes.Checked = True
                    End If
                Catch ex As Exception

                End Try

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[frmUpdateUser] (SelectUser) (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.UsuarioNaoEncontrado

    End Function

    Private Sub pSave_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseDown
        Call PosXY(pSave.Location.X + 5, pSave.Location.Y + 5, pSave)
    End Sub

    Private Sub pSave_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseUp
        Call PosXY(pSave.Location.X - 5, pSave.Location.Y - 5, pSave)

        If so.UserAdmin = False Then
            MsgBox("Você não tem permissão para continuar. Consulte um administrador do sistema", MsgBoxStyle.Critical, "Erro") : Exit Sub
        End If

        If txtOS.Text = "" Then MsgBox("Selecione uma Ordem de Serviço primeiro", MsgBoxStyle.Critical) : Exit Sub
        lblWait.Visible = True

        ' verifica se OS esta fechada e se o usuário quer excluir os meios de pagamentos --------------------

        'Verifica o status da OS
        Dim iStatusOS As Integer
        Dim iRet As Integer = GetSatusOS(txtOS.Text, iStatusOS)

        If iStatusOS = 7 Then
            If MsgBox("Esta Ordem de Serviço já foi fechada. Deseja excluir os meios de pagamentos usados?", MsgBoxStyle.YesNo, "Excluir Meio de Pagamento") = MsgBoxResult.Yes Then
                iRet = DeleteMeioPagamentoOS(txtOS.Text.Trim)
                If iRet <> CodigoRetorno.Sucesso Then MsgBox("Ocorreu um erro excluindo os meios de pagamentos", MsgBoxStyle.Critical)
            End If

        End If

        Call UpdateOS()

        '--------------------------------------------------------------------------------
        'Atualiza a TreView
        Call PreencheTreeView()

        cmbEquipTipo.Items.Clear()
        cmbEquiptoMarca.Items.Clear()
        cmbEquiptoModelo.Items.Clear()

        Call iGetEquipTipo()
        Call iGetEquipMarca()
        Call iGetEquipModelo()

    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub

    Private Sub picDrop_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles picDrop.MouseDown
        Call PosXY(picDrop.Location.X + 5, picDrop.Location.Y + 5, picDrop)
    End Sub

    Private Sub picDrop_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles picDrop.MouseUp
        Call PosXY(picDrop.Location.X - 5, picDrop.Location.Y - 5, picDrop)
        Dim iRet As Integer

        If txtOS.Text = "" Then MsgBox("Selecione uma Ordem de Serviço primeiro", MsgBoxStyle.Critical) : Exit Sub

        If so.UserAdmin = False Then
            MsgBox("Somente o administrador do sistema pode executar esta ação.", MsgBoxStyle.Critical) : Exit Sub
        End If

        If MsgBox("Tem Certeza que deseja excluir a Ordem de Serviço " + txtOS.Text + " ? Ação não podera ser desfeita.", MsgBoxStyle.YesNo, "Excluir OS") = MsgBoxResult.Yes Then
            'Altera o Status da OS par '0' -> Excluida mas não apaga do sistema
            iRet = UpdateStatusOS(txtOS.Text, 0)
        Else
            Exit Sub
        End If

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical) : Exit Sub
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
            'Popula a TreeView
            Call PreencheTreeView()
        End If

    End Sub

    Private Sub UpdateOS()
        Dim iRet As Integer
        Dim iCodDesc As Integer

        If so.UserAdmin = False Then
            MsgBox("Somente o administrador do sistema pode executar esta ação.", MsgBoxStyle.Critical) : Exit Sub
        End If

        'Retorna o código do status a partir da descrição do status
        iRet = GetEquipStatusCod(cmbAlteraStatus.Text, iCodDesc)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox("Ocorreu um erro tentando ler o Status da OS. Tente novamente ou contate o administrador do sistema", MsgBoxStyle.Critical) : Exit Sub
        End If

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



        ' iRet = UpdateTblUser( _
        '==================================================================================================================
        If txtDescricao.Text = "" Then MsgBox("Coloque uma breve descrição do motivo da OS", MsgBoxStyle.Critical) : Exit Sub

        '=========  Verifica se o nome, modelo e fafricante de equipamentos recem criados foram salvos ==============
        ''If iVerificaEquipmanto = True Then MsgBox("Campo 'Tipo de Equipamento' precisa ser gravado antes de continuar", MsgBoxStyle.Critical) : Exit Sub
        ''If iVerificaFabricante = True Then MsgBox("Campo 'Fabricante' precisa ser gravado antes de continuar", MsgBoxStyle.Critical) : Exit Sub
        ''If iVerificaModelo = True Then MsgBox("Campo 'Modelo' precisa ser gravado antes de continuar", MsgBoxStyle.Critical) : Exit Sub
        '============================================================================================================

        lblWait.Visible = True

        iRet = UpdateOrdemServiço( _
                                          txtOS.Text,
                                          txtNumeroSerie.Text, _
                                          cmbEquiptoModelo.Text, _
                                          cmbEquipTipo.Text, _
                                          cmbEquiptoMarca.Text,
                                          txtDescricao.Text, _
                                          txtNotaFiscal.Text, _
                                          IIf(rbYes.Checked = True, 1, 0), _
                                          iCodDesc
                                          )

        '==================================================================================================================

        lblWait.Visible = False

        If iRet <> CodigoRetorno.Sucesso Then
            Call GeraLog("[UpdateUSer] Código do erro: " + TrataRetorno(iRet))
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        End If

    End Sub

    Private Function PreencheStatusOS() As Integer 'Preenche ListBox com descrição statusw
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()

        Dim strQueryPrincipal As String = "SELECT DISTINCT EquipamentoStatusDescricao From EquipamentoStatusDescricao "

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()

                'If dr("EquipamentoStatusDescricao").ToString() <> "Ordem de Serviço finalizada" Then _
                cmbAlteraStatus.Items.Add(dr("EquipamentoStatusDescricao").ToString())
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[PreencheStatusOS] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Private Sub cmbEquipTipo_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles cmbEquipTipo.KeyPress
        iVerificaEquipmanto = True
    End Sub

    Private Sub cmbEquiptoMarca_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles cmbEquiptoMarca.KeyPress
        iVerificaFabricante = True
    End Sub

    Private Sub cmbEquiptoModelo_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles cmbEquiptoModelo.KeyPress
        iVerificaModelo = True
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

        lvProduct.Columns.Add("-", 1, HorizontalAlignment.Center)
        lvProduct.Columns.Add("Código", 80, HorizontalAlignment.Center)
        lvProduct.Columns.Add("Qtd", 80, HorizontalAlignment.Center)
        lvProduct.Columns.Add("Descrição", 500, HorizontalAlignment.Left)
        lvProduct.Columns.Add("UN", 140, HorizontalAlignment.Left)
        lvProduct.Columns.Add("X", 140, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Data", 140, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Codigo Rastreio", 300, HorizontalAlignment.Center)
        lvProduct.Columns.Add("ID", 100, HorizontalAlignment.Center)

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

    Private Sub Panel2_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs) Handles Panel2.Paint

    End Sub
    Private Function PreencheListView(ByVal strOS As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()


        Dim strQueryPrincipal As String = "SELECT * From ServicosOS Where OS = " + strOS

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()

                Call AtualizaLV( _
                                dr("Quantidade").ToString(), _
                                dr("Descricao").ToString(), _
                                dr("Custo").ToString(), _
                                dr("Data").ToString(), _
                                dr("CodigoRastreio").ToString(), _
                                dr("CodigoEAN").ToString, _
                                dr("servicoID").ToString())
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[PreencheListView.frmUpdateOS.vb] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Private Sub AtualizaLV( _
                         ByVal iQuantidade As String, _
                         ByVal strDescricao As String, _
                         ByVal mCusto As String, _
                         ByVal strData As String, _
                         ByVal strCodigoRastreio As String, _
                         ByVal strCodigo As String, _
                         ByVal strID As String)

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

            LVItem.SubItems.Add(strCodigo.ToString)
            LVItem.SubItems.Add(so.FormataQtde(iQuantidade))
            LVItem.SubItems.Add(strDescricao.ToString)
            LVItem.SubItems.Add(mCusto.ToString)
            LVItem.SubItems.Add(iCustoTotal.ToString("#,###.00"))
            LVItem.SubItems.Add(FormatDateTime(CDate(strData), DateFormat.ShortDate))
            LVItem.SubItems.Add(strCodigoRastreio.ToString)
            'LVItem.SubItems.Add(IIf(strFinalizado = True, "S", "N"))
            LVItem.SubItems.Add(strID)

        Catch ex As Exception
            Call GeraLog("[AtualizaLV.frmUpdateOS] (Exception) -> " + ex.ToString)
        End Try

        ''Redimenciona as colunas do LV
        For Each lc As ColumnHeader In lvProduct.Columns
            lc.Width = -1
        Next

        ''Seleciona o último ítem no listview
        lvProduct.EnsureVisible(0)

        'lvProduct.Items(1).Selected = True

    End Sub

    Private Sub lvProduct_Click(sender As Object, e As System.EventArgs) Handles lvProduct.Click
        Try
            txtCodigo.Text = lvProduct.SelectedItems(0).SubItems(1).Text()
            txtQtde.Text = lvProduct.SelectedItems(0).SubItems(2).Text()
            txtDesc.Text = lvProduct.SelectedItems(0).SubItems(3).Text()
            txtPrecoUnit.Text = lvProduct.SelectedItems(0).SubItems(4).Text()
            txtCodigoRastreio.Text = lvProduct.SelectedItems(0).SubItems(7).Text()
            txtID.Text = lvProduct.SelectedItems(0).SubItems(8).Text()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub lvProduct_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lvProduct.SelectedIndexChanged

    End Sub

    Private Sub btExcluir_Click(sender As System.Object, e As System.EventArgs) Handles btExcluir.Click
        If MsgBox("Tem Certeza que deseja excluir este item? ? Esta ação não podera ser desfeita.", MsgBoxStyle.YesNo, "Excluir OS") = MsgBoxResult.Yes Then
            Call DeleteItem()
        End If
    End Sub

    Private Sub DeleteItem()
        Dim iRet As Integer = DropItensOS(txtID.Text)

        'Se não selecionar nenhuma OS ou não existir daods para a OS selecionada não executa nenhuma ação.
        If txtID.Text = String.Empty Then Exit Sub

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        Else
            Call FormataListView(lvProduct) 'Apaga tudo da listView
            Call PreencheListView(txtOS.Text) 'Preenche a listView com os itens usados na OS
            ' Apga os campos
            txtCodigo.Text = String.Empty
            txtQtde.Text = String.Empty
            txtDesc.Text = String.Empty
            txtPrecoUnit.Text = String.Empty
            txtCodigoRastreio.Text = String.Empty
            txtID.Text = String.Empty

            ' MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        End If
    End Sub
    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click

        If txtID.Text = "" Then MsgBox("Preencha os dados para editar.") : Exit Sub


        Dim iRet As Integer = UpdateServicoOS( _
                                              txtID.Text, _
                                              txtCodigo.Text, _
                                              txtQtde.Text, _
                                              txtDesc.Text, _
                                              txtPrecoUnit.Text, _
                                              txtCodigoRastreio.Text)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        End If

        Call FormataListView(lvProduct) 'Apaga tudo da listView
        Call PreencheListView(txtOS.Text) 'Preenche a listView com os itens usados na OS


    End Sub

    Private Sub picDrop_Click(sender As System.Object, e As System.EventArgs) Handles picDrop.Click

    End Sub

    Private Sub pSave_Click(sender As System.Object, e As System.EventArgs) Handles pSave.Click

    End Sub

    Private Sub txtDescricao_TextChanged(sender As System.Object, e As System.EventArgs)

    End Sub
End Class