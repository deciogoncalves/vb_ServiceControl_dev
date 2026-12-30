Imports System
Imports System.IO
Imports System.IO.File 'Fornece métodos estáticos para criar , copiar , mover e abrir arquivos. 
Imports System.IO.Directory 'Expõe métodos estáticos para criar , mover , enumerar diretórios e subdiretórios.

Public Class ClsProperties
    Public info_list_logo_view As New List(Of logoView) 'Lista Global para guardar todos os Logos da empresa
    Public info_list_Ordem_Servico As New List(Of clsListaOrdemServico) ' Para guardar as OS abertas lidas do banco de dados. Para faciliar a paginação na impressão pois não existe campo com numeração sequencia na base de dados 

    'Variaveis encapsuladas
    Private bUserExcluirUsuario As Boolean
    Private bUserEditarUsuario As Boolean
    Private bUserPermiteConsultarOS As Boolean
    Private bUserControleEstoque As Boolean
    Private bUserAdmin As Boolean
    Private buserPermiteAbrirOS As Boolean
    Private buserPermiteFecharOS As Boolean
    Private buserPermiteConfigSistema As Boolean
    Private bUserLogadoSistema As Boolean
    Private bUserControleFinanceiro As Boolean
    Private bUserCadastroUsuarios As Boolean
    Private strUserNome As String
    Private strSqlServiceName As String
    Private strLicencaSoftware As String
    Private strVersaoLeiaute As String
    Private iAlturaTopo As Integer
    Private strSerialKeyHD As String
    Private strStringConnection As String
    Private strBancoDeDadosTipo As String
    Private strNomeEmpresa As String
    Private strLogoMode As String
    Private strImpressora As String
    Private strLogoCliente As String
    Private iGetOrdenServicoAtual As Integer
    Private iLogNivel As Integer
    Private bUserTecnico As Boolean
    Private strFolderLogoView As String
    Private iTotalFigLogo As Integer
    Private strLogoImpressao As String
    Private sURL As String
    Private sVersao As String
    Private strProtTela As String

    Structure stCliente
        Public Nome As String
        Public Endereco As String
        Public Bairro As String
        Public Numero As Integer
        Public Telefone1 As String
        Public Telefone2 As String
        Public Contato As String
        Public Email As String
        Private Sexo As String
        Public CodigoInterno As String
    End Structure

    Public Cliente As stCliente

    Public Enum StatusOS
        EQUIPAMENTO_AGUARDANDO_ORCAMENTO = 1 'APARELHO DEU ENTRADA NA OFICINA
        EQUIPAMENTO_EM_MANUTENCAO = 2
        EQUIPAMENTO_AGUARDANDO_PECAS = 3
        EQUIPAMENTO_EM_TESTE = 4
        EQUIPAMENTO_AGUARDANDO_APROVAR_ORCAMENTO = 5
        EQUIPAMENTO_AGUARDANDO_RETIRADA = 6
        EQUIPAMENTO_OS_FINALIZADA = 7 'Cliente retirou equipamento mas não aprovou o orçamento
    End Enum

    Public Enum sQuery
        CONSULTA_OS_PESQUISA_AVANCADA = 5
        CONSULTA_OS = 9
        CONSULTA_OS_ABERTA = 1
        CONSULTA_TODAS_OS = 2
        CONSULTA_OS_FECHADA = 7
        CONSULTA_OS_EXECUCAO = 4
        CONSULTA_AGUARDANDO_RETIRADA = 6
        CONSULTA_AGUARDANDO_PECAS = 3
        CONSULTA_OS_EXCLUIDAS = 0
    End Enum
    'Construtor
    Public Sub New()
        strSerialKeyHD = GetSerialHD()
    End Sub

    Public Property Versao() As String
        Get
            Return sVersao
        End Get
        Set(ByVal newValue As String)
            sVersao = newValue
        End Set
    End Property


    Public Property URL() As String
        Get
            Return sURL
        End Get
        Set(ByVal newValue As String)
            sURL = newValue
        End Set
    End Property


    Public Property LogoImpressao() As String
        Get
            Return strLogoImpressao
        End Get
        Set(ByVal newValue As String)
            strLogoImpressao = newValue
        End Set
    End Property

    Public Property UserExcluirUsuario() As Boolean
        Get
            Return bUserExcluirUsuario
        End Get
        Set(ByVal newValue As Boolean)
            bUserExcluirUsuario = newValue
        End Set
    End Property


    Public Property UserEditarUsuario() As Boolean
        Get
            Return bUserEditarUsuario
        End Get
        Set(ByVal newValue As Boolean)
            bUserEditarUsuario = newValue
        End Set
    End Property

    Public Property TotalFigLogo() As Integer
        Get
            Return iTotalFigLogo
        End Get
        Set(ByVal newValue As Integer)
            iTotalFigLogo = newValue
        End Set
    End Property

    Public Property FolderLogoView() As String
        Get
            Return strFolderLogoView
        End Get
        Set(ByVal newValue As String)
            strFolderLogoView = newValue
        End Set
    End Property

    Public Property UserTecnico() As Boolean
        Get
            Return bUserTecnico
        End Get
        Set(ByVal newValue As Boolean)
            bUserTecnico = newValue
        End Set
    End Property

    Public Property LogNivel() As Integer
        Get
            Return iLogNivel
        End Get
        Set(ByVal newValue As Integer)
            iLogNivel = newValue
        End Set
    End Property

    'UserPermiteConsultarOS
    Public Property UserPermiteConsultarOS() As Boolean
        Get
            Return bUserPermiteConsultarOS
        End Get
        Set(ByVal newValue As Boolean)
            bUserPermiteConsultarOS = newValue
        End Set
    End Property

    Public Property UserControleEstoque() As Boolean
        Get
            Return bUserControleEstoque
        End Get
        Set(ByVal newValue As Boolean)
            bUserControleEstoque = newValue
        End Set
    End Property

    Public Property GetOrdenServicoAtual() As Integer
        Get
            iGetOrdenServicoAtual = GetOSAtual(iGetOrdenServicoAtual, False)
            Return iGetOrdenServicoAtual
        End Get
        Set(ByVal newValue As Integer)
            iGetOrdenServicoAtual = GetOSAtual(iGetOrdenServicoAtual, True)
            iGetOrdenServicoAtual = newValue
        End Set
    End Property

    Public Property UserCadastroUsuarios() As Boolean
        Get
            Return bUserCadastroUsuarios
        End Get
        Set(ByVal newValue As Boolean)
            bUserCadastroUsuarios = newValue
        End Set
    End Property

    Public Property Impressora() As String
        Get
            Return strImpressora
        End Get
        Set(ByVal newValue As String)
            strImpressora = newValue
        End Set
    End Property


    Public Property ProtTela() As String
        Get
            Return strProtTela
        End Get
        Set(ByVal newValue As String)
            strProtTela = newValue
        End Set
    End Property






    Public Property LogoMode() As String
        Get
            Return strLogoMode
        End Get
        Set(ByVal newValue As String)
            strLogoMode = newValue
        End Set
    End Property

    Public Property NomeEmpresa() As String
        Get
            Return strNomeEmpresa
        End Get
        Set(ByVal newValue As String)
            strNomeEmpresa = newValue
        End Set
    End Property

    Public Property BancoDeDadosTipo() As String
        Get
            Return strBancoDeDadosTipo
        End Get
        Set(ByVal newValue As String)
            strBancoDeDadosTipo = newValue
        End Set
    End Property

    Public Property StringConnection() As String
        Get
            Return strStringConnection
        End Get
        Set(ByVal newValue As String)
            strStringConnection = newValue
        End Set
    End Property

    Public Property LogoCliente() As String
        Get
            Return strLogoCliente
        End Get
        Set(ByVal newValue As String)
            strLogoCliente = newValue
        End Set
    End Property

    Public Property UserNome() As String
        Get
            Return strUserNome
        End Get
        Set(ByVal newValue As String)
            strUserNome = newValue
        End Set
    End Property

    Public Property LicencaSoftware() As String
        Get
            Return strLicencaSoftware
        End Get
        Set(ByVal newValue As String)
            strLicencaSoftware = newValue
        End Set
    End Property

    Public Property VersaoLeiaute() As String
        Get
            Return strVersaoLeiaute
        End Get
        Set(ByVal newValue As String)
            strVersaoLeiaute = newValue
        End Set
    End Property



    Public Property SqlServiceName() As String
        Get
            Return strSqlServiceName
        End Get
        Set(ByVal newValue As String)
            strSqlServiceName = newValue
        End Set
    End Property

    Public Property UserControleFinanceiro() As Boolean
        Get
            Return bUserControleFinanceiro
        End Get
        Set(ByVal newValue As Boolean)
            bUserControleFinanceiro = newValue
        End Set
    End Property

    Public Property UserLogadoSistema() As Boolean
        Get
            Return bUserLogadoSistema
        End Get
        Set(ByVal newValue As Boolean)
            bUserLogadoSistema = newValue
        End Set
    End Property

    Public Property userPermiteConfigSistema() As Boolean
        Get
            Return buserPermiteConfigSistema
        End Get
        Set(ByVal newValue As Boolean)
            buserPermiteConfigSistema = newValue
        End Set
    End Property

    Public Property userPermiteFecharOS() As Boolean
        Get
            Return buserPermiteFecharOS
        End Get
        Set(ByVal newValue As Boolean)
            buserPermiteFecharOS = newValue
        End Set
    End Property

    Public Property UserAdmin() As Boolean
        Get
            Return bUserAdmin
        End Get
        Set(ByVal newValue As Boolean)
            bUserAdmin = newValue
        End Set
    End Property

    Public Property userPermiteAbrirOS() As Boolean
        Get
            Return buserPermiteAbrirOS
        End Get
        Set(ByVal newValue As Boolean)
            buserPermiteAbrirOS = newValue
        End Set
    End Property

    '---------- ReadOnly Property -----------
    Public ReadOnly Property SerialKeyHD() As String
        Get
            Return strSerialKeyHD
        End Get
    End Property

    '---------------------- Private functions -----------------------
    Private Function GetSerialHD() As String
        'Pega o número de série do HD
        'Pega número de série do HD
        Dim DriveInfo As ClsDriveInfo.enCdRomInfo
        Dim driveApp As String = Application.StartupPath 'Pega o caminho de onde está instalado o software
        driveApp = Path.GetPathRoot(driveApp)

        DriveInfo = ClsDriveInfo.GetDriveInfo(driveApp)

        GetSerialHD = DriveInfo.strSn

    End Function

    Public Function FormataOS(ByVal OsNum As Integer) As String
        Try
            Return OsNum.ToString("000000")

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) FormataOS() ->" + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

    End Function


    Public Function FormataQtde(ByVal OsNum As Integer) As String
        Return OsNum.ToString("000")
    End Function

    '--------  limpa todos os textboxs -----------------
    Public Sub ClearTextBox(ByVal controlP As Control)

        Dim ctl As Control

        For Each ctl In controlP.Controls

            If TypeOf ctl Is TextBox Then

                DirectCast(ctl, TextBox).Text = String.Empty

            ElseIf ctl.Controls.Count > 0 Then

                ClearTextBox(ctl)

            End If

        Next

    End Sub
    '-----------------------

    Public Sub ClearChekBox(ByVal controlP As Control)

        Dim ctl As Control

        For Each ctl In controlP.Controls

            If TypeOf ctl Is CheckBox Then

                DirectCast(ctl, CheckBox).Checked = False

            ElseIf ctl.Controls.Count > 0 Then

                ClearChekBox(ctl)

            End If

        Next

    End Sub

    Public Function Mensagem(ByVal strMensagem As String, Optional ByVal bMsgDeSucesso As Boolean = True) As Integer
        If bMsgDeSucesso = True Then
            MsgBox(strMensagem, MsgBoxStyle.Information, "")
        Else
            MsgBox(strMensagem, MsgBoxStyle.Critical, "")
        End If

        Return CodigoRetorno.Sucesso

    End Function

    Public Function GeraNomeArquivoBackup(ByVal nomeDatabase As String) As String
        Dim strNomeArquivo As String = ""
        Dim v As String = "" ' Versão do SQL Server

        v = Get_SQL_Version2()

        strNomeArquivo = "[" + nomeDatabase + "] " + Date.Now.ToString("dd") + Date.Now.ToString("MM") + Date.Now.ToString("yyyy") + FormatDateTime(Now, DateFormat.ShortTime) + "-" + v + ".bak"

        strNomeArquivo = strNomeArquivo.Replace(":", "")

        Return strNomeArquivo

    End Function
End Class

