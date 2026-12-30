'System.Data.SQLite Download
'https://system.data.sqlite.org/index.html/doc/trunk/www/downloads.wiki
Imports System
Imports System.IO
Imports System.IO.File 'Fornece métodos estáticos para criar , copiar , mover e abrir arquivos. 
Imports System.IO.Directory 'Expõe métodos estáticos para criar , mover , enumerar diretórios e subdiretórios.
'Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports ServiceControl.ClsProperties
Imports System.Diagnostics
Imports System.Runtime.InteropServices



Public Class frmMain
    Dim logoAtual As Integer
    Dim VarTempIgnoraLicenca As Boolean
    ' Dim strInfoSoft As String = " 1.0.4.51.29032020"
    Dim strInfoSoft As String = " 1.0.4.54.30122026"
    Dim msgErroINI As String = vbEmpty

    'Item Sequencia------------------------------------------------------------------
    Dim txtUnid As New TextBox()

    'Private Sub txtLocalizar_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs)
    '    If e.KeyChar = vbCr Then
    '        MsgBox("ENTER")
    '    End If
    'End Sub
    Private Function IniSystem() As Integer

        Dim strPath As String = Application.StartupPath + "\Figuras" 'Pega o caminho de onde está instalado o software"
        Dim strPathLogoImp As String = Application.StartupPath + "\Geral\"

        Try
            'Criar as pastas do sistema caso ela não exista
            MkDir(strPath)

        Catch ex As Exception

        End Try

        Try
            MkDir("Temp")
        Catch ex As Exception

        End Try

        Try
            MkDir("Update")
        Catch ex As Exception

        End Try

        Try


            ''----------------------  NOVA VERSAO DO SISTEMA -------------------------

            '[Layout]
            'Version = 2.0
            so.VersaoLeiaute = rINI("config.ini", "Layout", "Version")

            If so.VersaoLeiaute = "" Then ' Verifica se existe a chave e se não existir, cria
                wINI("config.ini", "Layout", "Version", "2.0")
                so.VersaoLeiaute = rINI("config.ini", "Layout", "Version")
            End If

            GeraLog("[Info] Versão do leiaute -> " + so.VersaoLeiaute)


            so.ProtTela = rINI("config.ini", "Sistema", "ProtecaoTela")
            If so.ProtTela = "" Then ' Verifica se existe a chave e se não existir, cria
                wINI("config.ini", "Sistema", "ProtecaoTela", "N")
                so.ProtTela = rINI("config.ini", "Sistema", "ProtecaoTela")
            End If


            '--------------------------------------------------------------------------------

            so.LicencaSoftware = rINI("licenseKey.txt", "License", "LicenseKey")

            If (so.LicencaSoftware = "444543494F20474F4E43414C564553-FREE") Then
                wINI("config.ini", "Sistema", "Licenca", so.LicencaSoftware)
                GeraLog("[info] LicenseKey = " + so.LicencaSoftware)
            End If


            'Carrega a chave de licença recebida pelo desenvoldedor do software
            so.LicencaSoftware = rINI("config.ini", "Sistema", "Licenca")

            If so.LicencaSoftware = String.Empty Then
                Call GeraLog("[Erro] IniSystem() -> Licença não encontrada")
                frmMensagemIni.ShowDialog()
                Return CodigoRetorno.LicencaNaoEncontrada
            End If

            'Verifica se a licença é valida: Retorna 'True' se licenca ok
            Dim bRet As Boolean = ValidaLicencaSoftware(so.SerialKeyHD, so.LicencaSoftware)


            If so.LicencaSoftware = "444543494F20474F4E43414C564553-FREE" Then bRet = True

            ' If VarTempIgnoraLicenca = True Then bRet = True

            If bRet = False Then
                Call GeraLog("[Erro] IniSystem() -> Licença Inválida para este computador")
                Return (CodigoRetorno.LicencaInvalida)   'No Math
            End If

            so.LogoCliente = rINI("config.ini", "Sistema", "Logo")
            If so.LogoCliente = String.Empty Then
                Call GeraLog("[Warn] IniSystem() -> -> Logo so Cliente não definido")
                ' Return CodigoRetorno.ErroArquivoINI
            End If

            Try
                so.LogoCliente = strPath + "\" + so.LogoCliente 'Concatena o caminho da figura com o logo do cliente mais o nome nda figura
            Catch ex As Exception
                Call GeraLog("[Erro] (exception) IniSystem() -> " + ex.ToString)
            End Try

            so.LogoImpressao = strPathLogoImp + rINI("config.ini", "Sistema", "LogoFormImp")


            so.SqlServiceName = rINI("config.ini", "Database", "ServiceName") '/* esta dando erro aqui */

            If so.SqlServiceName = String.Empty Then
                If so.LogNivel >= 2 Then Call GeraLog("[Warn] IniSystem(so.SqlServiceName) ->  null")
                msgErroINI = "Chave [Database][ServiceName] Não pode ser NULL"
                Return CodigoRetorno.ErroArquivoINI
            End If


            so.StringConnection = criptografar(rINI("config.ini", "Database", "StringConnection"))
            If so.StringConnection = String.Empty Then
                If so.LogNivel >= 2 Then Call GeraLog("[Erro] IniSystem(so.StringConnection) -> null")
                Return CodigoRetorno.ErroArquivoINI
            End If

            so.BancoDeDadosTipo = rINI("config.ini", "Database", "BD")
            If so.BancoDeDadosTipo = String.Empty Then
                If so.LogNivel >= 2 Then Call GeraLog("[Erro] IniSystem(so.BancoDeDadosTipo) null")
                Return CodigoRetorno.ErroArquivoINI
            End If

            so.NomeEmpresa = rINI("config.ini", "Sistema", "Empresa")
            If so.NomeEmpresa = String.Empty Then
                If so.LogNivel >= 2 Then Call GeraLog("[Warn] IniSystem(so.nomeempresa) -> null")
                Return CodigoRetorno.ErroArquivoINI
            End If

            'Carrega Multiplos logos
            so.FolderLogoView = rINI("config.ini", "Sistema", "LogoFolder")

            If so.FolderLogoView = String.Empty Then
                If so.LogNivel >= 2 Then Call GeraLog("[Warn] IniSystem(so.FolderLogoView) -> null")
            End If

            Try
                tmPicLogo.Interval = CInt(rINI("config.ini", "Sistema", "LogoTime")) * 1000
            Catch ex As Exception
                Call GeraLog("[tmPicLogo.Interval] (Exception) -> " + ex.ToString)
            End Try

            If so.FolderLogoView <> String.Empty Then
                Dim iQtd As Integer
                Call LeArquivosLogo(so.FolderLogoView, iQtd)
                If iQtd > 0 Then tmPicLogo.Enabled = True 'AtivaMultiploLogo = true
                so.TotalFigLogo = iQtd
            End If

            'Carrega a URL da empresa
            so.URL = rINI("config.ini", "Sistema", "url")

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) IniSystem() -> " + ex.ToString)
            Return CodigoRetorno.ErroArquivoINI
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Private Function VerificaConfiguracao() As Integer
        Dim iRet As Integer

        iRet = IniSystem() ' Verifica se o software esta ativado e carrega váriaveis do sistema

        If iRet <> 0 Then
            Call GeraLog("Erro] VerificaConfiguracao(" + TrataRetorno(iRet) + ")")
            Return iRet
        End If

        'Verifica se o serviço de banco de dados está iniciado
        iRet = IniciarServico(so.SqlServiceName) ' Verifica de o Serviço Sql Server esta ativo

        If iRet = ic.erro.SUCCESS Then
            dbConn.Image = ImageList1.Images(4) 'Mostra imagem Banco de Dados Sucesso no StatusStrip1 
        Else
            dbConn.Image = ImageList1.Images(5) 'Mostra imagem Banco de Dados com Erro no StatusStrip1
            Return iRet
        End If

        Return CodigoRetorno.Sucesso

    End Function

    Private Sub frmMain_Disposed(sender As Object, e As System.EventArgs) Handles Me.Disposed
        Dim strPath As String = Application.StartupPath + "\Temp\"
        Try
            'Apaga pasta de arquivos temporários 
            Directory.Delete(strPath, True)
        Catch ex As Exception
            Call GeraLog("[frmMain] (exception) Erro apaganto arquivos temporários -> " + ex.ToString)
        End Try

    End Sub

    Private Sub frmMain_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Dim resultado As DialogResult = MessageBox.Show("Deseja realmente sair do sistema?", "Confirmação de Saída", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        ' Verifica se o usuário clicou em 'Não'
        If resultado = DialogResult.No Then
            ' Cancela o fechamento do formulário
            e.Cancel = True
            Exit Sub
        End If
    End Sub

    Private Sub frmMain_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            tProtTela.Enabled = False
            Dim frm As New frmNewAbout
            frm.ShowDialog()
            frm = Nothing
            tProtTela.Enabled = True
        End If
        ' Me.Close()
    End Sub



    Private Sub frmMain_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Dim argumentos() As String = Environment.GetCommandLineArgs
        Dim iRet As Integer = 0
        Dim sRet As String = ""

        'Me.Hide()

        so.Versao = strInfoSoft

        ToolStripStatusLabel1.Text = so.Versao

        ' Dim sVersion As String

        With My.Application.Info.Version
            'Me.Text = My.Application.Info.AssemblyName + " - Version " & .Major & "." & .Minor
            ' sVersion = My.Application.Info.AssemblyName + " - Version " & .Major & "." & .Minor & " (Build " & .Build & "." & .Revision & ")" + " - (P) Jun 2015 - API 3.7.60.0 SP2"
        End With

        Try
            '======= TEMP para ignorar a licenca ============
            If Environment.GetCommandLineArgs.Length > 1 Then
                If argumentos(1).ToString = "NoKey" Then
                    VarTempIgnoraLicenca = True
                    '================================================
                    MsgBox("Licença desabilitada", MsgBoxStyle.Information)
                End If

            End If

        Catch ex As Exception

        End Try

        '-----------------------------------------------------------------------------------------------------------
        Dim strNivelLog As String
        strNivelLog = rINI("config.ini", "LOG", "Nivel")

        If strNivelLog = String.Empty Then
            Call wINI("config.ini", "LOG", "Nivel", "2") 'Define o nivel do log =2 por default
            so.LogNivel = 2
        End If

        Try
            so.LogNivel = CInt(strNivelLog)

            rbAsc.Checked = CBool(rINI("config.ini", "CONFIG", "Asc"))
            rbDesc.Checked = CBool(rINI("config.ini", "CONFIG", "Desc"))

        Catch ex As Exception

        End Try
        '-----------------------------------------------------------------------------------------------------------
        If so.VersaoLeiaute = "1.0" Then Call FormataListView(lvProduct)
        '************************************************************************************************************



        'Para ativar log, crie manualmente uma chave no Config.ini conforme exemplo abaixo:
        '[LOG]
        'Nivel=?
        ' Sendo que:
        ' = 0 -> Log Desabilitado. Gera log apenas em caso de erro crítico
        ' = 1 -> Log nivel mínimo, somente gera informação em caso de erro inesperado ou de erro de operação.
        ' = 2 -> Log alto nível. Mostra todas operações que estão sen realizada, independente de ocorrer erro ou não  
        '*************************************************************************************************************
        Call GeraLog("<---------------------------------------------------->")
        Call GeraLog("[Info] frmMain_Load()  -> " + Now)

        iRet = VerificaConfiguracao()

        If so.VersaoLeiaute = "2.0" Then
            DataGridView1.Visible = True
            Call leiaute2()
        Else
            lvProduct.Visible = True
        End If


        Try
            picFotoCli.Image = Image.FromFile(so.LogoCliente)
        Catch ex As Exception

        End Try

        If iRet = 0 Then

            '  Me.Hide()
            ' RotinaDemorada()

            frmLogin.ShowDialog() ' Chama tela de login

            If so.ProtTela = "S" Then tProtTela.Enabled = True

            ' Esta linha só executa APÓS o Form2 ser fechado
            ' Me.Show()

        ElseIf iRet <> CodigoRetorno.LicencaNaoEncontrada Then 'Não mostra msg de licença não encontrada pois o sistema já informou o usuário antes de apresentar esta mensagem.  
            sRet = TrataRetorno(iRet)
            Call GeraLog("[Erro] frmMain_Load() -> Erro em VerificaConfiguracao() -> " + msgErroINI + iRet.ToString)
            MsgBox(sRet, MsgBoxStyle.Critical, "Configure o sistema corretamente. Entre na opção 'Configura Sistema + Configuração Inicial'")
            msgErroINI = String.Empty
        End If

        CadastroGeralToolStripMenuItem.Enabled = True
        ConsultasToolStripMenuItem.Enabled = True
        'Seta Permissões
        'If so.UserCadastroUsuarios = False Then CadastroDeUsuárioToolStripMenuItem.Enabled = False

        Call FormataListView(lvProduct)
        Call FormataListView(lvProduct, False)

        Me.Text = so.NomeEmpresa + " - " + DateTime.Now.ToShortDateString() 'strInfoSoft.ToString

        Call GeraLog("[Info] frmMain_Load() -> OS Version " + Environment.OSVersion.ToString, True)

        With My.Application.Info.Version
            'Me.Text = My.Application.Info.AssemblyName + " - Version " & .Major & "." & .Minor
            Call GeraLog("[Info] frmMain_Load() -> " + My.Application.Info.AssemblyName + " - Version " + strInfoSoft)
        End With

        Try
            Dim v As String = Get_SQL_Version2()
            GeraLog("[info] frmMain_Load() -> SQL Server - Version " + v)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub CadastroDeClienteToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles CadastroDeClienteToolStripMenuItem.Click
        frmCadastroDeCliente.ShowDialog()
    End Sub

    Private Sub NovaOrdemDeServiçoToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles NovaOrdemDeServiçoToolStripMenuItem.Click
        frmOSentrada.ShowDialog()
    End Sub

    Private Sub TesteCameraToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles TesteCameraToolStripMenuItem.Click
        frmWebCam.ShowDialog()
    End Sub

    Private Sub CriaçãoDeUsuárioToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles CriaçãoDeUsuárioToolStripMenuItem.Click
        'frmCadastroDeUsuario.ShowDialog()
        Dim frm As New frmCadastroDeUsuario
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub ConfiguraçãoDoSistemaToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ConfiguraçãoDoSistemaToolStripMenuItem.Click
        'frmConfig.ShowDialog()
        Dim frm As New frmConfig
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub frmMain_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseMove
        ' GeraLog("frmMain_MouseMove")
        'tProtTela.Enabled = False
        'tProtTela.Enabled = True
    End Sub

    Private Sub frmMain_MouseWheel(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseWheel

    End Sub

    Private Sub frmMain_Resize(sender As Object, e As System.EventArgs) Handles Me.Resize
        Try

            If so.VersaoLeiaute = "2.0" Then
                pFuncoesAux.Top = 30
                Panel1.Top = pFuncoesAux.Top + pFuncoesAux.Height + 15
            End If

            lvProduct.Width = Me.Width - 40 - Panel1.Width
            lvProduct.Height = Me.Height - picFotoCli.Height - 80

            pFuncoesAux.Width = Me.Width - 20

            '---- Datagrid1 ------------------pFuncoesAux
            DataGridView1.Left = Panel1.Width + 10
            DataGridView1.Top = pFuncoesAux.Top + pFuncoesAux.Height + 5
            DataGridView1.Width = Me.Width - Panel1.Width - 40
            DataGridView1.Height = Me.Height - pFuncoesAux.Height - 128 '125


            Panel1.Height = DataGridView1.Height
            '--------------------------------------------------

            pPrinter.Left = pFuncoesAux.Width - pPrinter.Width - 10

        Catch ex As Exception
            ' ignora erros de resize
        End Try
    End Sub

    Private Sub ProcuraOS(ByVal strSearch As String)
        If so.UserLogadoSistema = False Then Exit Sub
        If txtSearch.Text = String.Empty Then MsgBox("Digite o número da ordem de serviço.", MsgBoxStyle.Critical) : Exit Sub


        If so.VersaoLeiaute = "2.0" Then
            DataGridView1.Rows.Clear()
            PreencheDataGrid(sQuery.CONSULTA_OS, strSearch)
            Exit Sub
        End If

        Call FormataListView(lvProduct)
        Call PreencheListView(sQuery.CONSULTA_OS)
        rbOSAbertas.Checked = False
        rbOSFechadas.Checked = False
    End Sub
    Private Sub linkConsularOS_LinkClicked(sender As System.Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs)

    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As System.Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs)
        so.UserLogadoSistema = False
        'frmLogin.ShowDialog()
        Dim frm As New frmLogin
        frm.ShowDialog()
        frm = Nothing

    End Sub

    Private Sub CadastroDeUsuárioToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles CadastroDeUsuárioToolStripMenuItem.Click
        If so.UserCadastroUsuarios = False Then MsgBox("Você não tem permissão para acessar esta parte do sistema.", MsgBoxStyle.Critical)
        'frmCadastroDeUsuario.ShowDialog()
        Dim frm As New frmCadastroDeUsuario
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub CadastroClienteToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles CadastroClienteToolStripMenuItem.Click
        'frmCadastroDeCliente.ShowDialog()
        If so.UserCadastroUsuarios = False And so.UserAdmin = False Then
            MsgBox("Acesso negado.", MsgBoxStyle.Critical, "Acesso negado") : Exit Sub
        End If

        Dim frm As New frmCadastroDeCliente
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Public Sub AtualizaLV(ByVal strNumeroOS As String, _
                          ByVal strStatusOS As String, _
                          ByVal strClienteNome As String, _
                          ByVal strClienteCodigoInterno As String, _
                          ByVal strClienteEndereco As String, _
                          ByVal strClienteTelefone As String, _
                          ByVal strEquipamentoTipo As String, _
                          ByVal strEquipamentoModelo As String, _
                          ByVal strDataEntrada As String, _
                          ByVal strOSAtribuidaPara As String, _
                          ByVal icon As ic.icones)

        Dim dt As New DataTable
        Dim LVItem As New ListViewItem

        Try

            LVItem.StateImageIndex = icon

            LVItem.Text = ""
            '  Inclui o item no ListView
            lvProduct.Items.Add(LVItem)
            '  Atribui as demais linhas ao subitens
            LVItem.SubItems.Add(strNumeroOS.ToString)
            LVItem.SubItems.Add(strStatusOS.ToString)

            If so.UserPermiteConsultarOS = True Then
                LVItem.SubItems.Add(strClienteNome.ToString)
                LVItem.SubItems.Add(strClienteCodigoInterno.ToString)
                LVItem.SubItems.Add(strClienteEndereco.ToString)
                LVItem.SubItems.Add(strClienteTelefone.ToString)

            Else
                LVItem.SubItems.Add("...")
                LVItem.SubItems.Add("...")
                LVItem.SubItems.Add("...")

            End If

            LVItem.SubItems.Add(strEquipamentoTipo.ToString)
            LVItem.SubItems.Add(strEquipamentoModelo.ToString)
            'LVItem.SubItems.Add(strDataEntrada.ToString()
            LVItem.SubItems.Add(FormatDateTime(strDataEntrada.ToString, DateFormat.ShortDate))
            If so.UserTecnico = True Then LVItem.SubItems.Add(strOSAtribuidaPara.ToString) 'strOSAtribuidaPara
        Catch ex As Exception

        End Try

        ''Redimenciona as colunas do LV
        For Each lc As ColumnHeader In lvProduct.Columns
            lc.Width = -1
        Next

        ''Seleciona o último ítem no listview
        'lvProduct.EnsureVisible(0)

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
        'lv.CheckBoxes = True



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
        lvProduct.Columns.Add("Ordem Serviço", 70, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Status Equipamento", 250, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Cliente", 140, HorizontalAlignment.Left)
        lvProduct.Columns.Add("CliID", 140, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Endereço", 150, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Telefone", 100, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Equipamento", 100, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Modelo", 100, HorizontalAlignment.Left)
        lvProduct.Columns.Add("Data", 100, HorizontalAlignment.Left)

        If so.UserTecnico = True Then lvProduct.Columns.Add("Técnico", 100, HorizontalAlignment.Left)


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

    Private Function PreencheListView(ByVal iQuery As Integer) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim strClass As String = "Desc"

        Dim dr As SqlDataReader 'Colocar no construtor
        Try
            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

        Catch ex As Exception
            Call GeraLog("[frmMain](PreencheListView) Exception ->  " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Dim strQueryAux As String = String.Empty

        If rbDesc.Checked = True Then strClass = " Desc"
        If rbAsc.Checked = True Then strClass = " Asc"


        Dim strQueryPrincipal = "SELECT DISTINCT * From tbEquipamentosOS " _
                     & "INNER JOIN EquipamentoMarca ON (tbEquipamentosOS.Equip_Fabricante = EquipamentoMarca.tbl_ID) " _
                     & "INNER JOIN tbCliente ON (tbEquipamentosOS.ClienteID = tbCliente.ClienteCodigoInterno ) " _
                     & "INNER JOIN EquipamentoModelo ON (tbEquipamentosOS.Equip_Modelo =  EquipamentoModelo.tbl_ID) " _
                     & "INNER JOIN EquipamentoTipo ON (tbEquipamentosOS.Equip_Tipo = EquipamentoTipo.tbl_ID) " _
                     & "INNER JOIN EquipamentoStatusDescricao on (tbEquipamentosOS.EquipamentoStatus = EquipamentoStatusDescricao.EquipamentoStatusCod)"

        Select Case iQuery
            Case sQuery.CONSULTA_OS_ABERTA 'Equipamento entrou na oficina mas ainda não foi iniciado o trabalho de conserto
                strQueryAux = "Where EquipamentoStatus = " + CStr(StatusOS.EQUIPAMENTO_AGUARDANDO_ORCAMENTO) + "  Order By EquipamentoOS " + strClass.ToString

            Case sQuery.CONSULTA_OS
                strQueryAux = "Where EquipamentoOS = " + txtSearch.Text + "  Order By EquipamentoOS " + strClass.ToString

            Case sQuery.CONSULTA_TODAS_OS
                strQueryAux = " Order By EquipamentoOS " + strClass.ToString

            Case sQuery.CONSULTA_OS_FECHADA
                strQueryAux = "Where EquipamentoStatus = " + CStr(StatusOS.EQUIPAMENTO_OS_FINALIZADA) + "  Order By EquipamentoOS " + strClass.ToString

            Case sQuery.CONSULTA_OS_EXECUCAO
                strQueryAux = "Where EquipamentoStatus = 2 Or EquipamentoStatus = 3 Or EquipamentoStatus = 4 Or EquipamentoStatus = 5 Or EquipamentoStatus = 6  Order By EquipamentoOS " + strClass.ToString

            Case sQuery.CONSULTA_AGUARDANDO_PECAS
                strQueryAux = "Where EquipamentoStatus = 3 Order By EquipamentoOS " + strClass.ToString

            Case sQuery.CONSULTA_OS_EXCLUIDAS
                strQueryAux = "Where EquipamentoStatus = 0 Order By EquipamentoOS " + strClass.ToString

            Case sQuery.CONSULTA_AGUARDANDO_RETIRADA
                strQueryAux = "Where EquipamentoStatus = 6 Or EquipamentoStatus = 8 Or EquipamentoStatus = 9 Order By EquipamentoOS " + strClass.ToString

        End Select

        Dim regAtual As String = ""

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)


            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                Call AtualizaLV( _
                                dr("EquipamentoOS").ToString(), _
                                dr("EquipamentoStatusDescricao").ToString(), _
                                dr("ClienteNome").ToString(), _
                                dr("ClienteCodigoInterno"), _
                                dr("ClienteNomeRua").ToString(), _
                                dr("ClienteTelefoneFixo").ToString(), _
                                dr("TipoEquipamento").ToString(), _
                                dr("ModeloEquipamento").ToString(), _
                                dr("EquipamentoDataEntrada").ToString(), _
                                dr("OSFinalizadaPor").ToString(), _
                                dr("EquipamentoStatusCod").ToString())

                regAtual = dr("EquipamentoOS").ToString()

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[PreencheListView] (Exception) (" + regAtual + ") -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Private Sub rbOSAbertas_Click(sender As Object, e As System.EventArgs) Handles rbOSAbertas.Click

        If (so.UserPermiteConsultarOS = False) And (so.UserTecnico = False) And (so.UserAdmin = False) Then MsgBox("Você não tem permissão", MsgBoxStyle.Critical) : Exit Sub
        pPrinter.Visible = True
        txtSearch.Text = String.Empty

        If so.VersaoLeiaute = "2.0" Then
            DataGridView1.Rows.Clear()
            PreencheDataGrid(sQuery.CONSULTA_OS_ABERTA)
            Exit Sub
        End If


        Call FormataListView(lvProduct)
        Call PreencheListView(sQuery.CONSULTA_OS_ABERTA)
    End Sub

    Private Sub lvProduct_Click(sender As Object, e As System.EventArgs) Handles lvProduct.Click

        Try
            txtSearch.Text = lvProduct.SelectedItems(0).SubItems(1).Text()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub lvProduct_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles lvProduct.SelectedIndexChanged

    End Sub

    Private Sub rbTodasOS_CheckedChanged(sender As System.Object, e As System.EventArgs)

    End Sub

    Private Sub CadastroDeFornecedoresToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles CadastroDeFornecedoresToolStripMenuItem.Click
        frmCadastroFornecedor.ShowDialog()
    End Sub

    Private Sub CadastroDeFornecedorToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles CadastroDeFornecedorToolStripMenuItem.Click
        frmCadastroFornecedor.ShowDialog()
    End Sub

    Private Sub CadstroDeEquipamentoToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs)

    End Sub

    Private Sub ConsultarOSToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs)
        If so.UserLogadoSistema = False Then Exit Sub
        Call FormataListView(lvProduct)
        ' pnConsultaOS.Visible = True
        Call FormataListView(lvProduct, False)
    End Sub

    Private Sub ConsultarClienteToolStripMenuItem1_Click(sender As System.Object, e As System.EventArgs) Handles ConsultarClienteToolStripMenuItem1.Click
        'frmLocalizaCliente.ShowDialog()
        Dim frm As New frmLocalizaCliente
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub ConsultarFornecedoresToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ConsultarFornecedoresToolStripMenuItem.Click
        'frmLocalizaFonecedor.ShowDialog()
        Dim frm As New frmLocalizaFonecedor
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub ConfiguraçãoInicialToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ConfiguraçãoInicialToolStripMenuItem.Click
        frmConfig.ShowDialog()
    End Sub

    Private Sub CadstroDeUsuárioToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs)
        frmCadastroDeUsuario.ShowDialog()
    End Sub

    Private Sub SairToolStripMenuItem1_Click(sender As System.Object, e As System.EventArgs) Handles SairToolStripMenuItem1.Click
        End
    End Sub

    Private Sub EntradaDeMaterialToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles EntradaDeMaterialToolStripMenuItem.Click
        'frmControleEstoque.ShowDialog()
        Dim frm As New frmControleEstoque
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub ConsultarItemEmEstoqueToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ConsultarItemEmEstoqueToolStripMenuItem.Click
        'frmControleEstoqueView.ShowDialog()
        Dim frm As New frmControleEstoqueView
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub lnkClean_Click(sender As Object, e As System.EventArgs)

    End Sub

    Private Sub BackupBaseDeDadosToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles BackupBaseDeDadosToolStripMenuItem.Click
        Dim iRet As Integer
        'Dim strNomeBackup As String
        'Dim strCamninhoBackup As String = String.Empty

        'BackupBaseDeDadosToolStripMenuItem.Enabled = False

        'strNomeBackup = so.GeraNomeArquivoBackup("dbSisTec")

        'iRet = BackupDatabase(strNomeBackup)

        'BackupBaseDeDadosToolStripMenuItem.Enabled = True

        'If iRet = CodigoRetorno.Sucesso Then iRet = LeCaminhoBackupDatabase(strNomeBackup, strCamninhoBackup)

        Dim frm As New frmBackupDataBase
        frm.ShowDialog()
        frm = Nothing


    End Sub

    Private Sub AboutToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles AboutToolStripMenuItem.Click
        AboutBox1.ShowDialog()
        'frmAbout2.ShowDialog()

    End Sub

    Private Sub rbOSFechadas_Click(sender As Object, e As System.EventArgs) Handles rbOSFechadas.Click
        If (so.UserPermiteConsultarOS = False) And (so.UserAdmin = False) Then MsgBox("Você não tem permissão", MsgBoxStyle.Critical) : Exit Sub
        pPrinter.Visible = True
        txtSearch.Text = String.Empty

        If so.VersaoLeiaute = "2.0" Then
            DataGridView1.Rows.Clear()
            PreencheDataGrid(sQuery.CONSULTA_OS_FECHADA)
            Exit Sub
        End If

        Call FormataListView(lvProduct)
        Call PreencheListView(sQuery.CONSULTA_OS_FECHADA)
    End Sub

    Private Sub rbEmExecucao_Click(sender As Object, e As System.EventArgs) Handles rbEmExecucao.Click
        If (so.UserPermiteConsultarOS = False) And (so.UserTecnico = False) And (so.UserAdmin = False) Then MsgBox("Você não tem permissão", MsgBoxStyle.Critical) : Exit Sub
        pPrinter.Visible = False
        txtSearch.Text = String.Empty

        If so.VersaoLeiaute = "2.0" Then
            DataGridView1.Rows.Clear()
            PreencheDataGrid(sQuery.CONSULTA_OS_EXECUCAO)
            Exit Sub
        End If

        Call FormataListView(lvProduct)
        Call PreencheListView(sQuery.CONSULTA_OS_EXECUCAO)
    End Sub

    Private Sub txtSearch_Click(sender As Object, e As System.EventArgs) Handles txtSearch.Click
        txtSearch.Text = ""
    End Sub

    Private Sub txtSearch_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles txtSearch.KeyDown
        If e.KeyCode = Keys.Enter Then
            'MsgBox(txtSearch.Text)
            Call ProcuraOS(txtSearch.Text.Trim)
        End If
    End Sub

    Private Sub pNewOS_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pNewOS.MouseDown
        Call PosXY(pNewOS.Location.X + 5, pNewOS.Location.Y + 5, pNewOS)
    End Sub

    Private Sub pNewOS_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pNewOS.MouseUp
        Call PosXY(pNewOS.Location.X - 5, pNewOS.Location.Y - 5, pNewOS)
        If so.UserLogadoSistema = False Then Exit Sub

        If so.userPermiteAbrirOS = False And so.UserAdmin = False Then
            GeraLog("[Warn] pNewOS_MouseUp() -> Usuário " + so.UserNome + "sem permissão para criar uma nova OS ")
            MsgBox("Você não tem permissão", MsgBoxStyle.Critical)
            Exit Sub
        End If

        Call FormataListView(lvProduct)
        Dim frm As New frmOSentrada
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub pExecOS_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pExecOS.MouseDown
        Call PosXY(pExecOS.Location.X + 5, pExecOS.Location.Y + 5, pExecOS)
    End Sub

    Private Sub pExecOS_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pExecOS.MouseUp
        Call PosXY(pExecOS.Location.X - 5, pExecOS.Location.Y - 5, pExecOS)

        If so.UserTecnico = False And so.UserAdmin = False Then MsgBox("Você não tem permissão", MsgBoxStyle.Critical) : Exit Sub

        If txtSearch.Text = String.Empty Then MsgBox("Selecione uma Ordem de Serviço primeiro", MsgBoxStyle.Critical, "") : Exit Sub

        Try
            If (lvProduct.SelectedItems(0).SubItems(9).Text.Trim = "") And (so.UserAdmin = False) Then MsgBox("Ordem de Serviço ainda não foi atribuida.", MsgBoxStyle.Critical) : Exit Sub
            If (lvProduct.SelectedItems(0).SubItems(9).Text.Trim <> so.UserNome.Trim) And (so.UserAdmin = False) Then MsgBox("Ordem de Serviço não atribuida para " + so.UserNome, MsgBoxStyle.Critical) : Exit Sub
        Catch ex As Exception
            'Call GeraLog("[Erro] (exception) pExecOS_MouseUp() -> " + ex.ToString)
            '-> InvalidArgument=Value '0' não é um valor válido para 'index'.
        End Try

        Dim frm As New frmExecutaOS
        frm.lblOS.Text = txtSearch.Text
        frm.ShowDialog()
        frm = Nothing

        Call FormataListView(lvProduct)
        txtSearch.Text = ""

    End Sub

    Private Sub pMoreInfo_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pMoreInfo.MouseDown
        Call PosXY(pMoreInfo.Location.X + 5, pMoreInfo.Location.Y + 5, pMoreInfo)
    End Sub

    Private Sub pMoreInfo_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pMoreInfo.MouseUp
        Call PosXY(pMoreInfo.Location.X - 5, pMoreInfo.Location.Y - 5, pMoreInfo)

        If so.userPermiteConfigSistema = False And so.UserAdmin = False Then MsgBox("Você não tem permissão", MsgBoxStyle.Critical) : Exit Sub

        Call FormataListView(lvProduct)
        'frmGerenciarTarefas.ShowDialog()
        Dim frm As New frmGerenciarTarefas
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub pLogOff_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pLogOff.MouseDown
        Call PosXY(pLogOff.Location.X + 5, pLogOff.Location.Y + 5, pLogOff)
    End Sub

    Private Sub pLogOff_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pLogOff.MouseUp
        Call PosXY(pLogOff.Location.X - 5, pLogOff.Location.Y - 5, pLogOff)
        so.UserLogadoSistema = False
        so.UserNome = ""
        Call FormataListView(lvProduct)
        txtSearch.Text = ""
        frmLogin.ShowDialog()
    End Sub

    Private Sub pSearch_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSearch.MouseDown
        Call PosXY(pSearch.Location.X + 5, pSearch.Location.Y + 5, pSearch)
    End Sub

    Private Sub pSearch_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSearch.MouseUp
        Call PosXY(pSearch.Location.X - 5, pSearch.Location.Y - 5, pSearch)
        Call ProcuraOS(txtSearch.Text.Trim)
    End Sub

    Private Sub pClean_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClean.MouseDown
        Call PosXY(pClean.Location.X + 5, pClean.Location.Y + 5, pClean)
    End Sub

    Private Sub pClean_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClean.MouseUp
        Call PosXY(pClean.Location.X - 5, pClean.Location.Y - 5, pClean)
        Call FormataListView(lvProduct)
        txtSearch.Text = ""
    End Sub

    Private Sub pConfig_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pConfig.MouseDown
        Call PosXY(pConfig.Location.X + 5, pConfig.Location.Y + 5, pConfig)
    End Sub

    Private Sub pConfig_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pConfig.MouseUp
        Call PosXY(pConfig.Location.X - 5, pConfig.Location.Y - 5, pConfig)

        If so.userPermiteConfigSistema = False And so.UserAdmin = False Then MsgBox("Você não tem permissão", MsgBoxStyle.Critical) : Exit Sub

        If txtSearch.Text = "" Then MsgBox("Selecione uma Ordem de Serviço primeiro", MsgBoxStyle.Critical) : Exit Sub

        Dim frm As New frmInfo 'frmConfig
        frm.txtOS.Text = txtSearch.Text
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub

    Private Sub pNewOS_Click(sender As System.Object, e As System.EventArgs) Handles pNewOS.Click

    End Sub

    Private Sub pConfig_Click(sender As System.Object, e As System.EventArgs) Handles pConfig.Click

    End Sub

    Private Sub lnkExecutarOS_LinkClicked(sender As System.Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs)

    End Sub

    Private Sub pExecOS_Click(sender As System.Object, e As System.EventArgs) Handles pExecOS.Click

    End Sub

    Private Sub lnkClean_LinkClicked(sender As System.Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs)

    End Sub

    Private Sub pClean_Click(sender As System.Object, e As System.EventArgs) Handles pClean.Click

    End Sub
    Private Sub pFecharOS_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pFecharOS.MouseDown
        Call PosXY(pFecharOS.Location.X + 5, pFecharOS.Location.Y + 5, pFecharOS)
    End Sub

    Private Sub pFecharOS_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pFecharOS.MouseUp
        Call PosXY(pFecharOS.Location.X - 5, pFecharOS.Location.Y - 5, pFecharOS)
        Call FecharOS()
    End Sub
    Private Sub pSearch_Click(sender As System.Object, e As System.EventArgs) Handles pSearch.Click

    End Sub

    Private Sub tmPicLogo_Tick(sender As System.Object, e As System.EventArgs) Handles tmPicLogo.Tick
        'so.info_list_logo_view(2)
        tmPicLogo.Enabled = False
        Try
            If logoAtual >= so.info_list_logo_view.Count Then logoAtual = 0

            picFotoCli.Image = Image.FromFile(so.info_list_logo_view(logoAtual).FiguraLogo)
            logoAtual += 1

        Catch ex As Exception

        End Try

        tmPicLogo.Enabled = True

    End Sub

    Private Sub EditarUsuárioDoSistemaToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles EditarUsuárioDoSistemaToolStripMenuItem.Click
        Dim frm As New frmUpdateUser
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub EditarCadastroDeClientesToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles EditarCadastroDeClientesToolStripMenuItem.Click
        'frmUpdateCliente
        Dim frm As New frmUpdateCliente
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub EditarCadastroDeFornecedoresToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles EditarCadastroDeFornecedoresToolStripMenuItem.Click
        'frmUpdateFornecedor
        Dim frm As New frmUpdateFornecedor
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub EditarOrdemDeServiçoToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles EditarOrdemDeServiçoToolStripMenuItem.Click
        'frmUpdateOS
        If so.UserAdmin = False Then MsgBox("Você não tem permissão. Consulte o administrador do sistema.", MsgBoxStyle.Critical) : Exit Sub
        Dim frm As New frmUpdateOS
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub ControleFinanceiToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ControleFinanceiToolStripMenuItem.Click
        Dim frm As New frmControleFinanceiro
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub pPrinter_Click(sender As System.Object, e As System.EventArgs) Handles pPrinter.Click

    End Sub

    'Botao Printer
    Private Sub pPrinter_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseDown
        Call PosXY(pPrinter.Location.X + 5, pPrinter.Location.Y + 5, pPrinter)
    End Sub

    Private Sub pPrinter_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseUp
        Call PosXY(pPrinter.Location.X - 5, pPrinter.Location.Y - 5, pPrinter)
        If txtSearch.Text = String.Empty Then MsgBox("Selecione uma Ordem de Serviço primeiro", MsgBoxStyle.Critical, "") : Exit Sub

        If so.userPermiteFecharOS = False And so.UserAdmin = False Then MsgBox("Você não tem acesso a está parte do sistema!!", MsgBoxStyle.Critical) : Exit Sub

        Dim iRet As Integer
        Dim iStatusOS As Integer

        'Verifica o status da OS
        iRet = GetSatusOS(txtSearch.Text, iStatusOS)

        If iStatusOS = 0 Or iStatusOS = 7 Then
            'Imprime completa
            Try
                'Dim frm As New frmPrint
                Dim frm As New frmSelPrint 'frmPrint
                frm.numOS = txtSearch.Text
                frm.lblOS.Text = txtSearch.Text
                frm.ShowDialog()
                frm = Nothing
            Catch ex As Exception
                Call GeraLog("[pPrinter_MouseUp] (Exception 0) -> " + ex.ToString)
            End Try
        ElseIf iStatusOS = 1 Then 'Imprime OS de entrada

            Try
                Dim frm As New frmSelPrint
                'frm.txtD01.Text = "Orçamento"
                frm.ImprimeOrcamento = True
                frm.numOS = txtSearch.Text
                frm.lblOS.Text = txtSearch.Text
                frm.ShowDialog()
                frm = Nothing
            Catch ex As Exception
                Call GeraLog("[pPrinter_MouseUp] (Exception 1) -> " + ex.ToString)
            End Try
        End If

    End Sub

    Private Sub rbRetirada_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbRetirada.CheckedChanged

    End Sub

    Private Sub rbRetirada_Click(sender As Object, e As System.EventArgs) Handles rbRetirada.Click
        If (so.UserPermiteConsultarOS = False) And (so.UserTecnico = False) And (so.UserAdmin = False) Then MsgBox("Você não tem permissão", MsgBoxStyle.Critical) : Exit Sub
        pPrinter.Visible = False
        txtSearch.Text = String.Empty

        If so.VersaoLeiaute = "2.0" Then
            DataGridView1.Rows.Clear()
            PreencheDataGrid(sQuery.CONSULTA_AGUARDANDO_RETIRADA)
            Exit Sub
        End If

        Call FormataListView(lvProduct)
        Call PreencheListView(sQuery.CONSULTA_AGUARDANDO_RETIRADA)
    End Sub

    Private Sub FecharToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles FecharToolStripMenuItem.Click
        'iRet = GetEquipGarantia(txtSearch.Text, bEquipamentoEmGarantia)
        'If iRet <> CodigoRetorno.Sucesso Then
        '    MsgBox("Ocorreu um erro ao ler o Status desta Ordem de Serviço. Por favor. Tente de novo mais tarde,", MsgBoxStyle.Critical, "")
        '    Exit Sub
        'End If
        'Call FormataListView(lvProduct)
        Call FecharOS()
    End Sub

    Private Sub FecharOS()
        Dim iRet As Integer
        Dim iStatusOS As Integer

        If txtSearch.Text = "" Then
            MsgBox("Selecione uma Ordem de Serviço primeiro", MsgBoxStyle.Critical, "")
            Exit Sub
        End If

        'Verifica o status da OS
        iRet = GetSatusOS(txtSearch.Text, iStatusOS)

        If iRet <> CodigoRetorno.Sucesso Then
            Call GeraLog("[Info] frmFecharOS_Load.GetSatusOS(" + iRet.ToString + ") ")

            MsgBox("Ocorreu um erro ao ler o Status desta Ordem de Serviço. Por favor. Tente de novo mais tarde,", MsgBoxStyle.Critical, "")
            Exit Sub
        End If

        'If iStatusOS = 1 Then '"Aguardando Orçamento"
        'MsgBox("Não é possivel finalizar uma OS aberta!! Mude o status do serviço primeiro.", MsgBoxStyle.Critical, "Erro no processo")
        'Exit Sub
        'End If

        If iStatusOS = 0 Then
            Dim frm1 As New frmMsgFecharOS
            frm1.GroupBox1.Visible = False
            frm1.lblMensagem.Text = "Não é possível fechar uma OS excluída."
            frm1.ShowDialog()
            frm1 = Nothing

            Exit Sub
        End If


        If iStatusOS <> 6 And iStatusOS <> 8 And iStatusOS <> 9 Then
            'MsgBox("Esta Ordem de Serviço não pode ser fechada. Altere para um status válido.", MsgBoxStyle.Critical) : Exit Sub
            Dim frm1 As New frmMsgFecharOS
            frm1.ShowDialog()
            frm1 = Nothing

            Exit Sub
        End If

        If so.userPermiteFecharOS = False And so.UserAdmin = False Then MsgBox("Você não tem acesso a está parte do sistema!!", MsgBoxStyle.Critical) : Exit Sub

        Dim frm As New frmFecharOS
        frm.txtOS.Text = txtSearch.Text
        frm.Show()
        frm = Nothing
    End Sub


    Private Sub ImprimirToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ImprimirToolStripMenuItem.Click
        Try
            Dim iRet As Integer
            Dim iStatusOS As Integer

            If txtSearch.Text = String.Empty Then so.Mensagem("Selecione uma Ordem de Serviço primeiro.", False) : Exit Sub

            'Verifica o status da OS
            iRet = GetSatusOS(txtSearch.Text, iStatusOS)

            If iRet <> CodigoRetorno.Sucesso Then so.Mensagem("Não foi possível ler o status desta OS. TEnte novamente mais tarde.", False) : Exit Sub

            If iStatusOS <> 1 Then
                so.Mensagem("Esta Ordem de Serviço não é de entrada", False)
                Exit Sub
            End If

            Dim frm As New frmSelPrint
            frm.ImprimeOrcamento = True
            frm.numOS = txtSearch.Text
            frm.lblOS.Text = txtSearch.Text
            frm.ShowDialog()
            frm = Nothing
        Catch ex As Exception

        End Try
    End Sub

    Private Sub rbOSAbertas_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbOSAbertas.CheckedChanged

    End Sub

    Private Sub VisualizarÚltimas50OSToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles VisualizarÚltimas50OSToolStripMenuItem.Click
        If (so.UserPermiteConsultarOS = False) And (so.UserAdmin = False) Then MsgBox("Você não tem permissão", MsgBoxStyle.Critical) : Exit Sub
        pPrinter.Visible = False
        MsgBox("Desculpe. Função não implementada", MsgBoxStyle.Information)
        Exit Sub
        txtSearch.Text = String.Empty
        Call FormataListView(lvProduct)
        Call PreencheListView(sQuery.CONSULTA_TODAS_OS)
    End Sub

    Private Sub VisualizarOSExclúidasToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles VisualizarOSExclúidasToolStripMenuItem.Click
        If (so.UserPermiteConsultarOS = False) And (so.UserTecnico = False) And (so.UserAdmin = False) Then MsgBox("Você não tem permissão", MsgBoxStyle.Critical) : Exit Sub
        pPrinter.Visible = False
        txtSearch.Text = String.Empty

        If so.VersaoLeiaute = "2.0" Then
            DataGridView1.Rows.Clear()
            PreencheDataGrid(sQuery.CONSULTA_OS_EXCLUIDAS)
            Exit Sub
        End If

        Call FormataListView(lvProduct)
        Call PreencheListView(sQuery.CONSULTA_OS_EXCLUIDAS)
    End Sub

    Private Sub ImprimirOSDeSaídaToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ImprimirOSDeSaídaToolStripMenuItem.Click
        Dim iRet As Integer
        Dim iStatusOS As Integer

        If txtSearch.Text = String.Empty Then so.Mensagem("Selecione uma Ordem de Serviço primeiro.", False) : Exit Sub

        'Verifica o status da OS
        iRet = GetSatusOS(txtSearch.Text, iStatusOS)

        If iRet <> CodigoRetorno.Sucesso Then so.Mensagem("Não foi possível ler o status desta OS. TEnte novamente mais tarde.", False) : Exit Sub

        If iStatusOS <> 7 And iStatusOS <> 0 Then
            so.Mensagem("Esta Ordem de Serviço não é de saída", False)
            Exit Sub
        End If

        Try
            Dim frm As New frmSelPrint
            frm.numOS = txtSearch.Text
            frm.ImprimeOrcamento = False
            frm.lblOS.Text = txtSearch.Text
            frm.ShowDialog()
            frm = Nothing
        Catch ex As Exception

        End Try

    End Sub

    Private Sub ControleDeEstoqueToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ControleDeEstoqueToolStripMenuItem.Click
        Dim frm As New frmToolStripDemo
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub pFecharOS_Click(sender As System.Object, e As System.EventArgs) Handles pFecharOS.Click

    End Sub

    Private Sub VisualizarOSAguardandoPeçasToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles VisualizarOSAguardandoPeçasToolStripMenuItem.Click
        If (so.UserPermiteConsultarOS = False) And (so.UserTecnico = False) And (so.UserAdmin = False) Then MsgBox("Você não tem permissão", MsgBoxStyle.Critical) : Exit Sub
        pPrinter.Visible = False
        txtSearch.Text = String.Empty

        If so.VersaoLeiaute = "2.0" Then
            DataGridView1.Rows.Clear()
            PreencheDataGrid(sQuery.CONSULTA_AGUARDANDO_PECAS)
            Exit Sub
        End If


        Call FormataListView(lvProduct)
        Call PreencheListView(sQuery.CONSULTA_AGUARDANDO_PECAS)
    End Sub

    Private Sub ImprimirLIstaDeOSToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ImprimirLIstaDeOSToolStripMenuItem.Click
        Dim frm As New frmPrintListaOS
        frm.ShowDialog()
        frm = Nothing

    End Sub

    Private Sub ImprimirListaDeClientesToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ImprimirListaDeClientesToolStripMenuItem.Click
        Dim frm As New frmPrintCli
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub ExportarCadastroClienteParaCSVToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ExportarCadastroClienteParaCSVToolStripMenuItem.Click
        Dim frm As New frmBackupDataBase
        frm.ShowDialog()
        frm = Nothing

    End Sub

    Private Sub PrintTestToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles PrintTestToolStripMenuItem.Click

        Dim frm As New frmImprimeEtiquetaOS
        'frm.numOS = txtSearch.Text.Trim
        'frm.ImprimeBaixoEstoque = True
        'frm.ImprimeFaltanteEstoque = False
        frm.NumOS = txtSearch.Text
        frm.ShowDialog()
        frm = Nothing

    End Sub

    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs)
        Dim cntrl As Control
        For Each cntrl In Me.Controls

            MsgBox(cntrl.Name)
        Next cntrl

    End Sub

    Private Sub ImprimeEtiquetaDeIdentificaçãToolStripMenuItem_Click(sender As System.Object, e As System.EventArgs) Handles ImprimeEtiquetaDeIdentificaçãToolStripMenuItem.Click
        Dim frm As New frmPrintEtiqIdentOS

        If txtSearch.Text = "" Then MsgBox("Selecione um número de OS antes de continuar.", MsgBoxStyle.Critical) : Exit Sub
        frm.NumOS = txtSearch.Text
        frm.ShowDialog()

        frm = Nothing

    End Sub

    Private Sub rbDesc_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbDesc.CheckedChanged

    End Sub

    Private Sub rbDesc_Click(sender As Object, e As System.EventArgs) Handles rbDesc.Click
        wINI("config.ini", "CONFIG", "Asc", "False")
        wINI("config.ini", "CONFIG", "Desc", "True")
        rbAsc.Checked = False

    End Sub

    Private Sub rbAsc_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbAsc.CheckedChanged

    End Sub

    Private Sub rbAsc_Click(sender As Object, e As System.EventArgs) Handles rbAsc.Click
        wINI("config.ini", "CONFIG", "Asc", "True")
        wINI("config.ini", "CONFIG", "Desc", "False")
        rbDesc.Checked = False

    End Sub


    Private Sub leiaute2()

        '---- Datagrid1 ------------------pFuncoesAux
        picFotoCli.Visible = False
        pFuncoesAux.Top = 30
        Panel1.Top = pFuncoesAux.Top + pFuncoesAux.Height + 15

        DataGridView1.Left = Panel1.Width + 10
        DataGridView1.Top = pFuncoesAux.Top + pFuncoesAux.Height + 5
        DataGridView1.Width = Me.Width - Panel1.Width - 40
        DataGridView1.Height = Me.Height - pFuncoesAux.Height - 128
        '--------------------------------------------------


        ConfigurarUsabilidadeDataGrid(DataGridView1)
        CriaHeaderDataGridPrincipal(DataGridView1)

        DataGridView1.Visible = True
        lvProduct.Visible = False
        pMoreInfo.Visible = False

        '-----

        '      DataGridView1.Top = Panel1.Top

    End Sub


    Public Sub ConfigurarUsabilidadeDataGrid(ByVal dgv As DataGridView)

        'DataGridView1.ClearSelection()
        dgv.CurrentCell = Nothing

        ' Desativa os estilos visuais para permitir a personalização
        dgv.EnableHeadersVisualStyles = False

        ' Define a cor de fundo do cabeçalho quando ele é selecionado/clicado
        ' para ser idêntica à cor normal.
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgv.ColumnHeadersDefaultCellStyle.BackColor 'DataGridView1.ColumnHeadersDefaultCellStyle.BackColor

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


        '--- ESTILIZAR ----

        ' Limpa a seleção inicial automaticamente
        ' dgv.ClearSelection()

        ' Define o estilo das linhas de células
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical

        ' Define o estilo das linhas de cabeçalho, se desejar alterar também
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        '-----------------------------------------------------------------
        ' Zebrado nas linhas
        dgv.RowsDefaultCellStyle.BackColor = Color.White
        'dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)'Cinza
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(135, 206, 235) '(135,206,235)

        ' Estilo do Cabeçalho
        dgv.EnableHeadersVisualStyles = False
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 12, FontStyle.Regular) 'Fonte do Header
        dgv.DefaultCellStyle.Font = New Font("Arial", 11, FontStyle.Regular) ' Fonte da célula

        ' dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Arial", 12, FontStyle.Regular)

        ' Linhas de grade e bordas
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgv.GridColor = Color.LightGray
    End Sub

    Public Sub CriaHeaderDataGridPrincipal(ByVal dgv As DataGridView)
        Dim i As Integer


        'Formatação do DataGridView
        'Call ConfigurarUsabilidadeDataGrid(DataGridView1)
        ' Call EstilizarDataGridView(DataGridView1)

        'Cria o cabeçalho Header)
        dgv.Columns.Add("col_id", "OS")
        dgv.Columns.Add("col_hw", "Equipamento")
        dgv.Columns.Add("col_id", "Fabricante")
        dgv.Columns.Add("col_modelo", "Modelo")
        dgv.Columns.Add("col_interface", "Cliente")
        ' dgv.Columns.Add("col_interface", "COD-CLI")
        dgv.Columns.Add("col_cliente", "Status do Equipamento")
        'dgv.Columns.Add("col_cliente", "Etapa")
        'dgv.Columns.Add("col_cliente", "Status Atual")

        ' Redimenciona coluna do DataGridView
        dgv.Columns(0).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        dgv.Columns(0).Width = 100
        dgv.Columns(1).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        dgv.Columns(1).Width = 200
        dgv.Columns(2).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        dgv.Columns(2).Width = 200 'Fabricante
        dgv.Columns(3).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        dgv.Columns(3).Width = 200 'Modelo
        dgv.Columns(4).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        dgv.Columns(4).Width = 250 'Cliente
        'dgv.Columns(5).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        'dgv.Columns(5).Width = 80 ' ID Cliente
        dgv.Columns(5).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        dgv.Columns(5).Width = 570 ' Status do equipamento
        dgv.Columns(5).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill

        'dgv.Columns(7).AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        'dgv.Columns(7).Width = 75 'Status atual do equipamento

        ' dgv.Columns(8).Width = 500 ' Defina um tamanho inicial
        '' Ativa o auto-tamanho apenas na coluna desejada
        ''dgv.Columns(8).AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
        'dgv.Columns(8).AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill

        For i = 0 To 5
            ' Centralizar o Cabeçalho (Header)
            dgv.Columns(i).HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        Next

        ' Centralizar pelo índice da coluna
        dgv.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft
        'dgv.Columns(7).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        dgv.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft

        'dgv.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

    End Sub



    Public Function PreencheDataGrid(ByVal iQuery As Integer, Optional ByVal osNumber As String = "") As Integer

        Dim tempoExecucao As Long
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim strClass As String = "Desc"

        Dim totalRegistro As Integer = 0


        Dim dr As SqlDataReader 'Colocar no construtor
        Try


            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

        Catch ex As Exception
            Call GeraLog("[Info] (exception) PreencheDataGrid (PreencheListView) ->  " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Dim strQueryAux As String = String.Empty

        If rbDesc.Checked = True Then strClass = " Desc"
        If rbAsc.Checked = True Then strClass = " Asc"


        Dim strQueryPrincipal = "SELECT DISTINCT * From tbEquipamentosOS " + vbCrLf _
                     & "INNER JOIN EquipamentoMarca ON (tbEquipamentosOS.Equip_Fabricante = EquipamentoMarca.tbl_ID) " + vbCrLf _
                     & "INNER JOIN tbCliente ON (tbEquipamentosOS.ClienteID = tbCliente.ClienteCodigoInterno ) " + vbCrLf _
                     & "INNER JOIN EquipamentoModelo ON (tbEquipamentosOS.Equip_Modelo =  EquipamentoModelo.tbl_ID) " + vbCrLf _
                     & "INNER JOIN EquipamentoTipo ON (tbEquipamentosOS.Equip_Tipo = EquipamentoTipo.tbl_ID) " + vbCrLf _
                     & "INNER JOIN EquipamentoStatusDescricao on (tbEquipamentosOS.EquipamentoStatus = EquipamentoStatusDescricao.EquipamentoStatusCod)" + vbCrLf

        Select Case iQuery

            Case sQuery.CONSULTA_OS_PESQUISA_AVANCADA
                strQueryAux = "Where " + osNumber

            Case sQuery.CONSULTA_OS_ABERTA 'Equipamento entrou na oficina mas ainda não foi iniciado o trabalho de conserto
                strQueryAux = " Where EquipamentoStatus = " + CStr(StatusOS.EQUIPAMENTO_AGUARDANDO_ORCAMENTO) + "  Order By EquipamentoOS " + strClass.ToString

            Case sQuery.CONSULTA_OS
                'ALTERAR AQUI COM %LIKE%
                strQueryAux = "Where EquipamentoOS = " + osNumber.Trim + "  Order By EquipamentoOS " + strClass.ToString

            Case sQuery.CONSULTA_TODAS_OS
                strQueryAux = " Order By EquipamentoOS " + strClass.ToString

            Case sQuery.CONSULTA_OS_FECHADA
                strQueryAux = "Where EquipamentoStatus = " + CStr(StatusOS.EQUIPAMENTO_OS_FINALIZADA) + "  Order By EquipamentoOS " + strClass.ToString

            Case sQuery.CONSULTA_OS_EXECUCAO
                strQueryAux = "Where EquipamentoStatus = 2 Or EquipamentoStatus = 3 Or EquipamentoStatus = 4 Or EquipamentoStatus = 5 Or EquipamentoStatus = 6  Order By EquipamentoOS " + strClass.ToString

            Case sQuery.CONSULTA_AGUARDANDO_PECAS
                strQueryAux = "Where EquipamentoStatus = 3 Order By EquipamentoOS " + strClass.ToString

            Case sQuery.CONSULTA_OS_EXCLUIDAS
                strQueryAux = "Where EquipamentoStatus = 0 Order By EquipamentoOS " + strClass.ToString

            Case sQuery.CONSULTA_AGUARDANDO_RETIRADA
                strQueryAux = "Where EquipamentoStatus = 6 Or EquipamentoStatus = 8 Or EquipamentoStatus = 9 Order By EquipamentoOS " + strClass.ToString

        End Select

        Call GeraLog("[Info] PreencheDataGrid(Query) -> " + vbCrLf + strQueryPrincipal + strQueryAux)

        Try

            ' Cria e inicia o Stopwatch
            Dim cronometro As Stopwatch = Stopwatch.StartNew()

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader

            Dim campo1 As String
            Dim campo2 As String
            Dim campo3 As String
            Dim campo4 As String
            Dim campo4Formatado As String


            While dr.Read()

                totalRegistro += 1


                System.Windows.Forms.Application.DoEvents()

                campo1 = dr("TipoEquipamento").ToString.Trim()
                campo2 = dr("MarcaEquipamento").ToString.Trim()
                campo3 = dr("ClienteNome").ToString.Trim()
                campo4 = dr("ClienteCodigoInterno").ToString.Trim()

                If campo1 <> "" Then
                    campo1 = campo1.Substring(0, 1).ToUpper() & campo1.Substring(1).ToLower()
                End If

                If campo2 <> "" Then
                    campo2 = campo2.Substring(0, 1).ToUpper() & campo2.Substring(1).ToLower()
                End If

                If campo3 <> "" Then
                    campo3 = campo3.Substring(0, 1).ToUpper() & campo3.Substring(1).ToLower()
                End If

                'campo1 = dr("TipoEquipamento").ToString.Substring(0, 1).ToUpper() & dr("TipoEquipamento").ToString.Substring(1).ToLower()
                'campo2 = dr("MarcaEquipamento").ToString.Substring(0, 1).ToUpper() & dr("MarcaEquipamento").ToString.Substring(1).ToLower()
                'campo3 = dr("ClienteNome").ToString.Substring(0, 1).ToUpper() & dr("ClienteNome").ToString.Substring(1).ToLower()
                'campo4 = dr("ClienteCodigoInterno") '.ToString("D5")

                campo4Formatado = Format(CInt(campo4), "00000")

                ' Preenche o DataGridView
                DataGridView1.Rows.Add(dr("EquipamentoOS").ToString(),
                 campo1,
                 campo2,
                 dr("ModeloEquipamento").ToString(),
                 campo4Formatado + "  -  " + campo3,
                 dr("EquipamentoStatusDescricao").ToString()
                  )

            End While

            conexaoAccess.Close()

            ' Para o cronômetro
            cronometro.Stop()

            ' Obtém o tempo total em milissegundos
            tempoExecucao = cronometro.ElapsedMilliseconds

            'Para não deixar a primeira linha selecionada
            ' DataGridView1.CurrentCell = Nothing
            'txtSearch.Text = ""

            If DataGridView1.Rows.Count > 0 Then
                ' Define a primeira célula da primeira linha como ativa
                DataGridView1.CurrentCell = DataGridView1.Rows(0).Cells(0)

                ' Foca o controle na tela
                DataGridView1.Focus()
            End If


        Catch ex As Exception
            Call GeraLog("[PreencheListView] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Dim msg As String = "Total de registro(s) encontrado(s) = " + totalRegistro.ToString + "  -  Tempo de consulta " + tempoExecucao.ToString + " ms"

        ToolStripStatusLabel1.Text = msg '"Total de registro(s) encontrado(s) = " + totalRegistro.ToString + "    - Tempo de consulta " + tempoExecucao.ToString + " ms"

        Timer1.Enabled = True

        GeraLog("[Info] PreencheDataGrid(" + iQuery.ToString + ") -> " + msg)

        Return CodigoRetorno.Sucesso

    End Function

    Private Sub DataGridView1_CellClick(sender As Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        ' Verifica se não clicou no cabeçalho
        If e.RowIndex >= 0 Then

            txtSearch.Text = DataGridView1.Rows(e.RowIndex).Cells(0).Value.ToString()

        End If
    End Sub

    Private Sub DataGridView1_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles DataGridView1.KeyDown

        ' Verifica se é Enter e evita pular para a próxima linha

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True

            If so.userPermiteConfigSistema = False And so.UserAdmin = False Then MsgBox("Você não tem permissão", MsgBoxStyle.Critical) : Exit Sub

            If txtSearch.Text = "" Then MsgBox("Selecione uma Ordem de Serviço primeiro", MsgBoxStyle.Critical) : Exit Sub

            Dim frm As New frmInfo 'frmConfig
            frm.txtOS.Text = txtSearch.Text
            frm.ShowDialog()
            frm = Nothing

            ' Acessa a linha atual e pega o valor da célula (ajuste o índice ou nome)
            If DataGridView1.CurrentRow IsNot Nothing Then

                Try

                Catch ex As Exception
                    GeraLog("[Erro] (exception) PictureBox1.Image() -> " + ex.ToString.ToString)
                End Try

            End If
        End If

    End Sub


    Private Sub DataGridView1_SelectionChanged(sender As Object, e As System.EventArgs) Handles DataGridView1.SelectionChanged
        'Seleciona registros a cada mudança no grid
        ' Garante que há uma linha selecionada para evitar erros
        If DataGridView1.CurrentRow IsNot Nothing AndAlso DataGridView1.CurrentRow.Index >= 0 Then
            txtSearch.Text = DataGridView1.CurrentRow.Cells(0).Value.ToString()
            ' Chame sua função aqui

        End If
    End Sub


    Public Class CustomRadioButton
        Inherits RadioButton

        Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
            Select Case keyData
                Case Keys.Up, Keys.Down, Keys.Left, Keys.Right
                    Return True ' Informa ao sistema que o controle processa estas teclas manualmente
                Case Else
                    Return MyBase.IsInputKey(keyData)
            End Select
        End Function

        Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
            If e.KeyCode = Keys.Up OrElse e.KeyCode = Keys.Down OrElse
               e.KeyCode = Keys.Left OrElse e.KeyCode = Keys.Right Then
                e.Handled = True ' Cancela o comportamento padrão da seta (mudar o foco/seleção)
                Exit Sub
            End If
            MyBase.OnKeyDown(e)
        End Sub
    End Class

    Private Sub Timer1_Tick(sender As System.Object, e As System.EventArgs) Handles Timer1.Tick
        Timer1.Enabled = False
        ToolStripStatusLabel1.Text = so.Versao

    End Sub


    Private Sub pAvancada_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pAvancada.MouseDown
        Call PosXY(pAvancada.Location.X + 5, pAvancada.Location.Y + 5, pAvancada)
    End Sub

    Private Sub pAvancada_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pAvancada.MouseUp
        Call PosXY(pAvancada.Location.X - 5, pAvancada.Location.Y - 5, pAvancada)


        Dim frm As New frmPesquisaAvancada
        frm.Show(Me)
        frm = Nothing

        If RetornoParametro <> "" Then

            If (so.UserPermiteConsultarOS = False) And (so.UserTecnico = False) And (so.UserAdmin = False) Then MsgBox("Você não tem permissão", MsgBoxStyle.Critical) : Exit Sub
            pPrinter.Visible = True
            txtSearch.Text = String.Empty

            ' If so.VersaoLeiaute = "2.0" Then
            'DataGridView1.Rows.Clear()
            'PreencheDataGrid(sQuery.CONSULTA_OS_PESQUISA_AVANCADA, RetornoParametro)
            'RetornoParametro = ""
            'End If
        End If


        'GeraLog("[Info] pAvancada_MouseUp(RetornoParametro) " + RetornoParametro)

        '
    End Sub


    Private Sub tProtTela_Tick(sender As System.Object, e As System.EventArgs) Handles tProtTela.Tick

        'GeraLog("tProtTela_Tick(" + IdleTime.GetIdleTime.TotalMinutes.ToString + ")")

        If IdleTime.GetIdleTime.TotalMinutes >= 1 Then

            GeraLog("tProtTela_Tick(" + IdleTime.GetIdleTime.TotalMinutes.ToString + ") -> Entrou na protecao de tela")

            tProtTela.Enabled = False

            Dim frm As New frmNewAbout
            frm.ShowDialog()
            frm = Nothing

            tProtTela.Enabled = True

            'frmProtetorTela.ShowDialog()

        End If

    End Sub

    Public Class IdleTime

        <StructLayout(LayoutKind.Sequential)>
        Private Structure LASTINPUTINFO
            Public cbSize As UInteger
            Public dwTime As UInteger
        End Structure

        <DllImport("user32.dll")>
        Private Shared Function GetLastInputInfo(ByRef plii As LASTINPUTINFO) As Boolean
        End Function

        Public Shared Function GetIdleTime() As TimeSpan

            Dim lii As New LASTINPUTINFO
            lii.cbSize = CUInt(Marshal.SizeOf(lii))

            GetLastInputInfo(lii)

            Dim idle As UInteger = CUInt(Environment.TickCount) - lii.dwTime

            Return TimeSpan.FromMilliseconds(idle)

        End Function

    End Class

    Private Sub pAvancada_Click(sender As System.Object, e As System.EventArgs) Handles pAvancada.Click

    End Sub

    Private Sub pAvancada_RegionChanged(sender As Object, e As System.EventArgs) Handles pAvancada.RegionChanged

    End Sub

    Private Sub StatusStrip1_ItemClicked(sender As System.Object, e As System.Windows.Forms.ToolStripItemClickedEventArgs) Handles StatusStrip1.ItemClicked

    End Sub
End Class
