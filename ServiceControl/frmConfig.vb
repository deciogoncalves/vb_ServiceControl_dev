Imports System
Imports System.IO
Imports System.IO.File 'Fornece métodos estáticos para criar , copiar , mover e abrir arquivos. 
Imports System.IO.Directory 'Expõe métodos estáticos para criar , mover , enumerar diretórios e subdiretórios.
Imports System.Management
Imports System.Management.Instrumentation
'Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb
'MySql
Imports MySql.Data.MySqlClient

'Imports System.Data.SQLite
'Imports System.Data.SqlClient
'Imports System.Data.OleDb

Public Class frmConfig
    Dim strLogoMode As String = "normal"
    Dim SqlServiceName As String
    Dim flVerifica As Boolean = False

    Structure bComparaDados
        Public sLogoEmpresa As String
        Public sLogoImpressao As String
        Public sPastaLogo As String
        Public sUrlEmpresa As String
        Public sNomeEmpresa As String
        Public sTelefone1 As String
        Public sTelefone2 As String
        Public sEndereco As String
        Public sBairro As String
        Public sUF As String
        Public sLicenca As String
        Public sChaveAtivacao As String
        Public sBaseDados As String
        Public sStringConection As String
        Public sNumero As String
        Public msgAvisoRet As String
    End Structure

    Dim cComp As bComparaDados

    Private Sub IniForm()
        txtLogoEmpresa.Text = rINI("Config.ini", "Sistema", "logo")
        txtNomeFantasia.Text = rINI("Config.ini", "Sistema", "Empresa")
        txtSerialKey.Text = rINI("Config.ini", "Sistema", "Licenca")
        txtStringConn.Text = criptografar(rINI("Config.ini", "Database", "StringConnection"))

        txtURL.Text = rINI("config.ini", "Sistema", "url")

        'http://www.edtecnica-somvintage.com.br/home.html

        txtLogoFormPrint.Text = rINI("config.ini", "Sistema", "LogoFormImp")

        txtMsgAvisoRet.Text = rINI("config.ini", "Sistema", "MsgRetirada")

        Try
            lblTimePic.Text = rINI("config.ini", "Sistema", "LogoTime")
            If lblTimePic.Text = "" Then lblTimePic.Text = "5"

            TrackBar1.Value = CInt(lblTimePic.Text)

        Catch ex As Exception

        End Try

        Try

            Dim bRet As Boolean = ValidaLicencaSoftware(txtSerialHD.Text, txtSerialKey.Text)
            If bRet = True Then
                picHash.Image = ImageList1.Images(7) 'Match
            Else
                picHash.Image = ImageList1.Images(4) 'No Math
            End If

            picFotoCli.Image = Image.FromFile(so.LogoCliente)

        Catch ex As Exception
            Call GeraLog("[frmConfig.IniForm] (exception) -> " + ex.ToString)
        End Try

    End Sub

    Private Sub VerificaCampos()
        Dim msg As String = vbNullString

        If cComp.sLogoEmpresa <> txtLogoEmpresa.Text Then
            msg = "[Carregar Logo da Empresa]"
        End If
        If cComp.sLogoImpressao <> txtLogoFormPrint.Text Then
            msg = "[Carregar Logo do formulário de impressão]"
        End If
        If cComp.sPastaLogo <> txtLogoAlternativo.Text Then
            msg = "[Selecionar pasta para vários logos]"
        End If
        If cComp.sUrlEmpresa <> txtURL.Text Then
            msg = "[url do site da empresa]"
        End If
        If cComp.sNomeEmpresa <> txtNomeFantasia.Text Then
            msg = "[Nome da Empresa]"
        End If
        If cComp.sTelefone1 <> txtTelefone01.Text Then
            msg = "[Telefone 1]"
        End If
        If cComp.sTelefone2 <> txtTelefone02.Text Then
            msg = "[Telefone 2]"
        End If
        If cComp.sEndereco <> txtEndereco.Text Then
            msg = "[Endereço]"
        End If
        If cComp.sNumero <> txtNumero.Text Then
            msg = "[Número]"
        End If
        If cComp.sBairro <> txtBairro.Text Then
            msg = "[Bairro]"
        End If
        If cComp.sUF <> txtUF.Text Then
            msg = "[UF]"
        End If
        If cComp.sLicenca <> txtSerialKey.Text Then
            msg = " [Carregar licença]"
        End If
        If cComp.sChaveAtivacao <> txtSerialHD.Text Then
            msg = "[Chave de ativação]"
        End If
        If cComp.sBaseDados <> cmbBD.Text Then
            msg = "[Base de Dados]"
        End If
        If cComp.sStringConection <> txtStringConn.Text Then
            msg = "[String Connection]"
        End If

        If msg <> vbNullString Then
            so.Mensagem("O campo " + msg + " foi modificado e não foi salvo. A alteração pode não ter efeito quando o sistema for reiniciado.", False)
        End If

    End Sub

    Private Sub frmConfig_FormClosing(sender As Object, e As System.Windows.Forms.FormClosingEventArgs) Handles Me.FormClosing
        Call VerificaCampos()
    End Sub

    Private Sub frmConfig_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        lblMsG.Text = ""
        cmbPrinter.Items.Add("Jato de Tinta\Laser")
        cmbPrinter.Items.Add("Impressora Térmica Serial")

        cmbBD.Items.Add("SQL Server Express 2025")
        cmbBD.Items.Add("SQL Server Express 2012")
        cmbBD.Items.Add("SQL Server 2016 Express LocalDB")
        cmbBD.Items.Add("SQLite")
        cmbBD.Items.Add("MariaDb")
        cmbBD.Items.Add("MySql")
        cmbBD.Items.Add("CSV")
        cmbBD.Items.Add("Customizado")

        picHash.Image = ImageList1.Images(6) 'logo cliente

        Call IniForm()

        Try
            'Pega número de série do HD
            Dim DriveInfo As ClsDriveInfo.enCdRomInfo
            Dim driveApp As String = Application.StartupPath
            driveApp = Path.GetPathRoot(driveApp)

            DriveInfo = ClsDriveInfo.GetDriveInfo(driveApp)

            txtSerialHD.Text = DriveInfo.strSn

            Dim bRet As Boolean = ValidaLicencaSoftware(txtSerialHD.Text, txtSerialKey.Text)

            If txtSerialKey.Text.Trim = "444543494F20474F4E43414C564553-FREE" Then
                bRet = True 'Licença FREE
                txtSerialHD.Text = "00000000"
            End If



            If bRet = True Then
                picHash.Image = ImageList1.Images(7) 'Match
            Else
                picHash.Image = ImageList1.Images(4) 'No Math
            End If

            'Recuper dados da empresa 
            Call LeTabelaConfigSoftware()

            'Posiciona comvo box na última configuração
            cmbBD.SelectedIndex = cmbBD.FindString(so.BancoDeDadosTipo)
            cmbPrinter.SelectedIndex = cmbPrinter.FindString(so.Impressora)

            txtLogoAlternativo.Text = rINI("config.ini", "Sistema", "LogoFolder")

        Catch ex As Exception
            Call GeraLog("[frmConfig_Load] (Exception) -> " + ex.ToString)
        End Try

        'Carrega os valores atuais para comparar no final da edição e avisar se algum dado não foi gravado.
        Call AtualizaCampoEditado()

    End Sub

    Private Sub AtualizaCampoEditado()
        Try
            cComp.sLogoEmpresa = txtLogoEmpresa.Text
            cComp.sLogoImpressao = txtLogoFormPrint.Text
            cComp.sPastaLogo = txtLogoAlternativo.Text
            cComp.sUrlEmpresa = txtURL.Text
            cComp.sNomeEmpresa = txtNomeFantasia.Text
            cComp.sTelefone1 = txtTelefone01.Text
            cComp.sTelefone2 = txtTelefone02.Text
            cComp.sEndereco = txtEndereco.Text
            cComp.sNumero = txtNumero.Text
            cComp.sBairro = txtBairro.Text
            cComp.sUF = txtUF.Text
            cComp.sLicenca = txtSerialKey.Text
            cComp.sChaveAtivacao = txtSerialHD.Text
            cComp.sBaseDados = cmbBD.Text
            cComp.sStringConection = txtStringConn.Text
            cComp.sChaveAtivacao = txtSerialHD.Text
            cComp.sBaseDados = cmbBD.Text
            cComp.msgAvisoRet = txtMsgAvisoRet.Text
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btSave_Click(sender As System.Object, e As System.EventArgs) Handles btSave.Click

        Dim iRet As Integer

        iRet = InsertIntoSerialKey(txtSerialHD.Text, txtSerialKey.Text)

        If iRet <> CodigoRetorno.Sucesso Then
            'MsgBox(TrataRetorno(iRet))
            lblMsG.Visible = True
            lblMsG.Text = "ERRO!!!"
            tm_msg.Enabled = True
            Exit Sub
        End If

        If txtNumero.Text = "" Then txtNumero.Text = "0"

        Try

            iRet = InsertIntoConfigSoftware( _
                                       txtLogoEmpresa.Text, _
                                       txtNomeFantasia.Text, _
                                       strLogoMode, _
                                       cmbPrinter.Text, _
                                       txtTelefone01.Text, _
                                       txtTelefone02.Text, _
                                       txtEndereco.Text, _
                                       txtNumero.Text, _
                                       txtBairro.Text, _
                                       UCase(txtUF.Text))
        Catch ex As Exception

            GeraLog("[InsertIntoConfigSoftware][Erro] " + ex.ToString)

        End Try


        If iRet <> CodigoRetorno.Sucesso Then
            'MsgBox(TrataRetorno(iRet))
            lblMsG.Visible = True
            lblMsG.Text = "ERRO!!!"
            tm_msg.Enabled = True
            Exit Sub
        End If

        btSave.Text = "Aguarde..."

        btSave.Enabled = False

        Try
            'Salva no arquivo INI

            Call wINI("config.ini", "Sistema", "Logo", txtLogoEmpresa.Text)
            Call wINI("config.ini", "Sistema", "Logo_Modo", strLogoMode)
            Call wINI("config.ini", "Sistema", "Empresa", txtNomeFantasia.Text)
            Call wINI("config.ini", "Sistema", "Impressora", cmbPrinter.Text)
            Call wINI("config.ini", "Sistema", "Licenca", txtSerialKey.Text)
            Call wINI("config.ini", "Sistema", "LogoFolder", txtLogoAlternativo.Text)
            Call wINI("config.ini", "Sistema", "LogoFormImp", txtLogoFormPrint.Text)
            Call wINI("config.ini", "Sistema", "MsgRetirada", txtMsgAvisoRet.Text)

            Call wINI("config.ini", "Database", "BD", cmbBD.Text)
            Call wINI("config.ini", "Database", "StringConnection", criptografar(txtStringConn.Text))
            Call wINI("config.ini", "Database", "ServiceName", SqlServiceName)
            Call wINI("config.ini", "Sistema", "LogoTime", TrackBar1.Value.ToString)
            Call wINI("config.ini", "LOG", "Nivel", "2")

            Call AtualizaCampoEditado()

        Catch ex As Exception
            MsgBox(ex.ToString)
            btSave.Enabled = True
            btSave.Text = "Salvar Tudo"
            Call GeraLog(Me.Name + "[btSave] (Exception) - cmd= ")
            Exit Sub
        End Try

        btSave.Enabled = True
        btSave.Text = "Salvar Tudo"

        lblMsG.Visible = True
        lblMsG.Text = "SUCESSO!!!"
        tm_msg.Enabled = True

        'MsgBox("Sucesso", MsgBoxStyle.Information)

    End Sub

    Private Sub btTestaConn_Click_1(sender As System.Object, e As System.EventArgs) Handles btTestaConn.Click
        Dim bd As New bdSQL
        Dim iRet As Integer
        Dim iOsAtual As Integer = 0
        Dim b As New bdSQL

        lblMsG.Visible = True

        tm_msg.Enabled = True

        txtNumeroOS.Text = String.Empty
        so.StringConnection = txtStringConn.Text

        Try
            btTestaConn.Text = "Aguarde..."
            btTestaConn.Enabled = False
            btTestaConn.Update()

            iRet = GetOSAtualEX(iOsAtual)

            If iRet <> CodigoRetorno.Sucesso Then
                'MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical, "Erro!!")
                lblMsG.Text = "ERRO!!!"
            End If

            txtNumeroOS.Text = so.FormataOS(iOsAtual)

        Catch ex As Exception
            MsgBox(ex.ToString, MsgBoxStyle.Critical)
        End Try

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        Else
            'MsgBox("Sucesso!!", MsgBoxStyle.Information)
            lblMsG.Text = "SUCESSO!!!"
        End If

        btTestaConn.Enabled = True
        btTestaConn.Text = "Testar Conexão"

    End Sub

    Private Sub cmbBD_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) Handles cmbBD.SelectedIndexChanged

        If cmbBD.Text = "SQL Server Express 2025" Then
            txtStringConn.Text = "Data Source=(local)\SQLEXPRESS01; Database=dbAssistenciaTec;Integrated Security=True;User Id=; Password=;Trusted_Connection=True"
            SqlServiceName = "MSSQL$SQLEXPRESS01"
            '                     Data Source=(LocalDB)\v11.0;Initial Catalog=Cadastro;Integrated Security=True
        End If

        If cmbBD.Text = "SQL Server Express 2012" Then
            txtStringConn.Text = "Data Source=(local)\SQLEXPRESS; Initial Catalog=dbAssistenciaTec;Integrated Security=True;User Id=; Password=;"
            SqlServiceName = "MSSQL$SQLEXPRESS"
            '                     Data Source=(LocalDB)\v11.0;Initial Catalog=Cadastro;Integrated Security=True
        End If

        If cmbBD.Text = "SQL Server 2016 Express LocalDB" Then
            Dim dbName As String = "dbAssistenciaTec"
            Dim dbServer As String = ".\SQLEXPRESS"
            txtStringConn.Text = "Data Source=(local); Initial Catalog=dbAssistenciaTec;Integrated Security=True;User Id=; Password=;"

            'txtStringConn.Text = "Data Source=" & dbServer & ";Initial Catalog=" & dbName & ";Integrated Security = SSPI"
            'txtStringConn.Text = "Data Source=(local)\MSSQLSERVER; Initial Catalog=dbAssistenciaTec;Integrated Security=True"

        End If

        If cmbBD.Text = "MySql" Then
            txtStringConn.Text = "server=127.0.0.1;uid=root;pwd=@Decio2017@;database=dbAssistenciaTec"
            SqlServiceName = "MySQL57"
        End If

        'MySql -> connString = "Server=localhost;DataBase=Vendas;Uid=root;Pwd=sua_senha"
    End Sub

    Private Sub rbNormal_CheckedChanged_1(sender As System.Object, e As System.EventArgs) Handles rbNormal.CheckedChanged
        picFotoCli.Anchor = AnchorStyles.Top + AnchorStyles.Left + AnchorStyles.Right
        picFotoCli.Width = Me.Width
        picFotoCli.Height = 68
        picFotoCli.SizeMode = PictureBoxSizeMode.Normal
        strLogoMode = "Normal"
    End Sub

    Private Sub rbZoom_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbZoom.CheckedChanged
        picFotoCli.SizeMode = PictureBoxSizeMode.Zoom
        strLogoMode = "Zoom"
    End Sub

    Private Sub rbAutoSize_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbAutoSize.CheckedChanged
        picFotoCli.SizeMode = PictureBoxSizeMode.AutoSize
        strLogoMode = "AutoSize"
    End Sub

    Private Sub rbCenterImage_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbCenterImage.CheckedChanged
        picFotoCli.SizeMode = PictureBoxSizeMode.CenterImage
        strLogoMode = "CenterImage"
    End Sub

    Private Sub rbStretch_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbStretch.CheckedChanged
        picFotoCli.SizeMode = PictureBoxSizeMode.StretchImage
        strLogoMode = "StretchImage"
    End Sub

    Private Sub grSoftware_Enter(sender As System.Object, e As System.EventArgs) Handles grSoftware.Enter

    End Sub

    Private Sub LinkLabel1_LinkClicked_1(sender As System.Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim nomeArquivo As String = ""


        Dim strPath As String = Application.StartupPath + "\Figuras" 'Directory.GetCurrentDirectory()
        Try
            Directory.CreateDirectory(strPath)
        Catch ex As Exception

        End Try

        OpenFileDialog1.Filter = "Image files (*.*)|*.*"
        OpenFileDialog1.FilterIndex = 2
        OpenFileDialog1.RestoreDirectory = True
        OpenFileDialog1.FileName = "Arquivos de imagem"

        'verifica se foi escolhido um arquivo
        If (OpenFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK) Then
            nomeArquivo = OpenFileDialog1.FileName
        Else
            MsgBox("Selecione um arquivo de imagem!!", MsgBoxStyle.Critical) : Exit Sub
        End If
        '-----------------

        txtLogoEmpresa.Text = Path.GetFileName(nomeArquivo)

        nomeArquivo = OpenFileDialog1.FileName

        Try
            strPath += "\" + txtLogoEmpresa.Text

            Call CopyFile(nomeArquivo, strPath, True)
        Catch ex As Exception
            Call GeraLog("[LinkLabel1] ->  Call CopyFile(" + nomeArquivo + " || " + strPath + ")")
            MsgBox("Exception!!!" + ex.ToString, MsgBoxStyle.Critical)
        End Try

        Try
            picFotoCli.Image = Image.FromFile(nomeArquivo)
        Catch ex As Exception
            Call GeraLog("[LinkLabel1] -> picFotoCli.Image = Image.FromFile(" + nomeArquivo + ")")
            MsgBox(ex.ToString, MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub LinkLabel2_LinkClicked_1(sender As System.Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Dim nomeArquivo As String = ""

        OpenFileDialog1.Filter = "TXT files (*.txt)|*.TXT"
        OpenFileDialog1.FilterIndex = 2
        OpenFileDialog1.RestoreDirectory = True
        OpenFileDialog1.FileName = "SerialKey.txt"
        'verifica se foi escolhido um arquivo
        If (OpenFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK) Then
            nomeArquivo = OpenFileDialog1.FileName
        End If

        If nomeArquivo = "" Then MsgBox("Nenhum arquivo selecionado.", MsgBoxStyle.Critical) : Exit Sub

        txtSerialKey.Text = GetSerialKey(nomeArquivo)

        ' Valida licença

        Dim bRet As Boolean = ValidaLicencaSoftware(txtSerialHD.Text, txtSerialKey.Text)

        If bRet = True Then
            picHash.Image = ImageList1.Images(7) 'Match
        Else
            picHash.Image = ImageList1.Images(4) 'No Math
        End If
    End Sub

    Private Sub LinkLabel3_LinkClicked(sender As System.Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        'Define as propriedades do controle FolderBrowserDialog

        FolderPictureLogo.Description = "Selecione a pasta com os logos da empresa"
        FolderPictureLogo.RootFolder = Environment.SpecialFolder.MyComputer
        FolderPictureLogo.ShowNewFolderButton = True

        'Exibe a caixa de diálogo
        If FolderPictureLogo.ShowDialog = Windows.Forms.DialogResult.OK Then

            'Exibe a pasta selecionada
            txtLogoAlternativo.Text = FolderPictureLogo.SelectedPath

        End If
    End Sub

    Private Sub btSaveFolderLogo_Click(sender As System.Object, e As System.EventArgs) Handles btSaveFolderLogo.Click
        Call wINI("config.ini", "Sistema", "LogoFolder", txtLogoAlternativo.Text)
        Call wINI("config.ini", "Sistema", "LogoTime", TrackBar1.Value.ToString)
        Call wINI("config.ini", "Sistema", "url", txtURL.Text)

        'http://www.edtecnica-somvintage.com.br/home.html


        MsgBox("Sucesso", MsgBoxStyle.Information, "")
    End Sub


    'Recebe a descrição do campo e retorna o ID
    Private Function LeTabelaConfigSoftware() As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        Dim str As String
        str = "SELECT * From ConfigSoftware"

        Try

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                txtNomeFantasia.Text = dr("NomeFantasia").ToString
                txtTelefone01.Text = dr("Telefone1").ToString()
                txtTelefone02.Text = dr("Telefone2").ToString()
                txtEndereco.Text = dr("Endereco").ToString()
                txtNumero.Text = dr("Numero").ToString()
                txtBairro.Text = dr("Bairro").ToString()
                txtUF.Text = dr("UF").ToString()
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[LeTabelaConfigSoftware] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    Private Sub TrackBar1_Scroll(sender As System.Object, e As System.EventArgs) Handles TrackBar1.Scroll
        lblTimePic.Text = TrackBar1.Value.ToString + " seg"
    End Sub

    Private Sub linkLogoImpressao_Click(sender As Object, e As System.EventArgs) Handles linkLogoImpressao.Click
        Dim nomeArquivo As String = ""
        Dim strPath As String = Application.StartupPath + "\Geral" 'Directory.GetCurrentDirectory()
        Dim strComparaTextoEntrada As String = txtLogoEmpresa.Text + txtLogoFormPrint.Text

        Try
            'Criar as pastas do sistema caso ela não exista e ignora erro de criação, caso a pasta já exista
            MkDir(strPath)

        Catch ex As Exception

        End Try

        Try
            Directory.CreateDirectory(strPath)
        Catch ex As Exception

        End Try

        OpenFileDialog1.Filter = "Image files (*.*)|*.*"
        OpenFileDialog1.FilterIndex = 2
        OpenFileDialog1.RestoreDirectory = True
        OpenFileDialog1.FileName = "Arquivos de imagem"

        'verifica se foi escolhido um arquivo
        If (OpenFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK) Then
            nomeArquivo = OpenFileDialog1.FileName
        Else
            MsgBox("Selecione um arquivo de imagem!!", MsgBoxStyle.Critical) : Exit Sub
        End If
        '-----------------

        txtLogoFormPrint.Text = Path.GetFileName(nomeArquivo)

        nomeArquivo = OpenFileDialog1.FileName

        Try
            strPath += "\" + txtLogoFormPrint.Text

            Call CopyFile(nomeArquivo, strPath, True)

        Catch ex As Exception
            Call GeraLog("[frmConfig.linkLogoImpressao] (Exception) ->  Call CopyFile(" + nomeArquivo + " || " + strPath + ")")
            Call GeraLog(" er -> " + ex.ToString)
            MsgBox("Exception!!!" + ex.ToString, MsgBoxStyle.Critical)
        End Try

        Try
            so.LogoImpressao = strPath

            Dim frm As New frmLogoImpressaoView
            frm.ShowDialog()
            frm = Nothing

        Catch ex As Exception
            Call GeraLog("[LinkLabel1] -> picFotoCli.Image = Image.FromFile(" + nomeArquivo + ")")
            MsgBox(ex.ToString, MsgBoxStyle.Critical)
        End Try

        If strComparaTextoEntrada <> txtLogoEmpresa.Text + txtLogoFormPrint.Text Then btSaveLogo.ForeColor = Color.Red

    End Sub

    Private Sub linkLogoImpressao_LinkClicked(sender As System.Object, e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles linkLogoImpressao.LinkClicked

    End Sub

    Private Sub grEmpresa_Enter(sender As System.Object, e As System.EventArgs) Handles grEmpresa.Enter

    End Sub

    Private Sub btSaveLogo_Click(sender As System.Object, e As System.EventArgs) Handles btSaveLogo.Click
        Dim strComp1 As String 'Variável para comparar se arquivo INI foi gravado com sucesso
        Dim strComp2 As String 'Variável para comparar se arquivo INI foi gravado com sucesso

        Call wINI("config.ini", "Sistema", "Logo", txtLogoEmpresa.Text)
        Call wINI("config.ini", "Sistema", "LogoFormImp", txtLogoFormPrint.Text)

        strComp1 = rINI("config.ini", "Sistema", "Logo")
        If txtLogoEmpresa.Text <> strComp1 Then
            MsgBox("Erro ao gravar configurações tente novamente.", MsgBoxStyle.Critical)
            Exit Sub
        End If

        strComp2 = rINI("config.ini", "Sistema", "LogoFormImp")
        If txtLogoFormPrint.Text <> strComp2 Then
            MsgBox("Erro ao gravar configurações tente novamente.", MsgBoxStyle.Critical)
            Exit Sub
        End If

        btSaveLogo.ForeColor = Color.Black

        MsgBox("Sucesso", MsgBoxStyle.Information, "")
    End Sub

    '--------------------------------------------------------------------------------------------------------------------

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub

    '----------------------------------------------------------------------------------------------------------------------

    Private Sub pSave_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseDown
        Call PosXY(pSave.Location.X + 5, pSave.Location.Y + 5, pSave)
    End Sub

    Private Sub pSave_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseUp
        Call PosXY(pSave.Location.X - 5, pSave.Location.Y - 5, pSave)

        Dim iSucesso As Boolean = True

        Call wINI("config.ini", "Sistema", "LogoFolder", txtLogoAlternativo.Text)
        Call wINI("config.ini", "Sistema", "LogoTime", TrackBar1.Value.ToString)
        Call wINI("config.ini", "Sistema", "url", txtURL.Text)
        Call wINI("config.ini", "Sistema", "MsgRetirada", txtMsgAvisoRet.Text)


        'http://www.edtecnica-somvintage.com.br/home.html

        'Verifica se salvou com sucesso

        so.URL = rINI("config.ini", "Sistema", "url")

        If so.URL <> txtURL.Text Then iSucesso = False

        If iSucesso = True Then
            If rINI("config.ini", "Sistema", "LogoFolder") <> txtLogoAlternativo.Text Then iSucesso = False
        End If

        If iSucesso = True Then
            Call GeraLog("[frmConfig] -> Gravou INI com sucesso")
            MsgBox("Sucesso", MsgBoxStyle.Information, "")
        Else
            Call GeraLog("Ocorreu um erro gravando no arquivo INI")
            MsgBox("Ocorreu um erro salvando as informações. Tente novamente", MsgBoxStyle.Critical)
        End If

        Call AtualizaCampoEditado()

    End Sub

    Private Sub pSave_Click(sender As System.Object, e As System.EventArgs) Handles pSave.Click

    End Sub

    Private Sub tm_msg_Tick(sender As System.Object, e As System.EventArgs) Handles tm_msg.Tick
        lblMsG.Visible = False
        tm_msg.Enabled = False
    End Sub
End Class