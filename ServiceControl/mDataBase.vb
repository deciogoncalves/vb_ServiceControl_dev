Imports System.Drawing.Imaging
Imports System.Data.SqlClient
Imports System.IO


Module bd

    Public Property RetornoParametro As String ' Para retornar algum valor de outro formulãrio. Use com cuidado

    Public Enum historico
        DEL_CLI = 0   'Apagou um cliente
        DEL_OS = 1    'Apagou um registro
        ADD_CLI = 2   'Adicionou um cliente
        ADD_OS = 3    'Adicionou uma OS
    End Enum

    'Public sw As New AtualizaRetorno 'Acessa Classe com várias funçoes do aplicativo

    'Private ImageAUsar As Image

    'Public strConn As String = "Data Source=(local)\SQLEXPRESS; Initial Catalog=dbAssistenciaTec;Integrated Security=True"

    Public Function ImprimeQRCode(ByVal sDadosQRCode As String, ByRef img_QR As Image, Optional ByVal iAlturaCodeBar As Integer = 25) As Integer

        img_QR = Nothing

        Try

            'Dim altura As Long = 25

            Dim codigoQrCode As Zen.Barcode.CodeQrBarcodeDraw = Zen.Barcode.BarcodeDrawFactory.CodeQr

            img_QR = codigoQrCode.Draw(sDadosQRCode, iAlturaCodeBar)

            'Dim codigoBarras As Zen.Barcode.Code128BarcodeDraw = Zen.Barcode.BarcodeDrawFactory.Code128WithChecksum
            'picCodBar.Image = codigoBarras.Draw(lblNumOS.Text, altura)

        Catch ex As Exception
            Call GeraLog("[ImprimeQRCode] (exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    '-----------------------------------------------------------------------------------------------------------------

    Public Function InsertIntoSerialKey(ByVal str_SW_Serial_PC As String, ByVal strSW_Numero_Licenca As String) As Integer
        Dim strConnTemp As String = vbNullString
        Try

            If strSW_Numero_Licenca = "444543494F20474F4E43414C564553-FREE" Then strSW_Numero_Licenca = "444543494F20474F4E43414C564553" 'Return CodigoRetorno.Sucesso

            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into SerialKey(SW_Serial_PC, SW_Numero_Serie) values ('" + str_SW_Serial_PC.ToString + "','" + strSW_Numero_Licenca.ToString + "')", con)
                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[Erro] (exception) InsertIntoSerialKey() -> paramêtro entrada: " + str_SW_Serial_PC + "||" + strSW_Numero_Licenca)
            Call GeraLog("[Erro] (exception) InsertIntoSerialKey() -> Err description: " + ex.ToString)
            Call GeraLog("[Erro] (exception) InsertIntoSerialKey() -> Conn String: " + strConnTemp.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    'Função recebe o número de série do PC onde esta instalado o software e recebe de volta o n~umero de série gravado no banco de dados para comparar o nº série lido do computador
    Public Function SelectSerialKey(ByVal strSW_Serial_PC As String, ByRef strSW_Numero_Serie As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Dim strDr As String

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String
            str = "SELECT * From SerialKey WHERE SW_Serial_PC = '" + strSW_Serial_PC.ToString + "'"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                strDr = dr("SW_Numero_Serie").ToString
                strSW_Numero_Serie = strDr 'Achou a licença
            End While
            conexaoAccess.Close()

        Catch ex As Exception
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    '-------------------------------------------------------------------------------------------------------------
    Public Function InserIntoTblClienteFoto(ByVal strCodigoCliente As String, ByVal ImageAUsar As Image) As Integer
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into tblClienteFoto(Imagem, ClienteID) values (@Imagem, " + strCodigoCliente + ")", con)
                    Using ms As New IO.MemoryStream
                        ImageAUsar.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
                        Dim byteArray = ms.ToArray
                        com.Parameters.AddWithValue("@Imagem", byteArray)
                        con.Open()
                        com.ExecuteNonQuery()
                    End Using
                End Using
            End Using
        Catch ex As Exception
            'MessageBox.Show(" Erro " & ex.ToString)
            Call GeraLog("[InserIntoTblClienteFoto] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    'Insere uma foto do produto que será inserido no estoque
    Public Function InserIntoTblEstoqueFoto(ByVal strCodigoProduto As String, ByVal ImageAUsar As Image) As Integer
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into EstoqueFotoProduto(Imagem, ProdutoID) values (@Imagem, '" + strCodigoProduto + "')", con)
                    Using ms As New IO.MemoryStream
                        ImageAUsar.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
                        Dim byteArray = ms.ToArray
                        com.Parameters.AddWithValue("@Imagem", byteArray)
                        con.Open()
                        com.ExecuteNonQuery()
                    End Using
                End Using
            End Using
        Catch ex As Exception
            'MessageBox.Show(" Erro " & ex.ToString)
            Call GeraLog("[InserIntoTblEstoqueFoto] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function
    Public Function InsertIntoTbCliente(ByVal ClienteCodigoInterno As Integer, _
                                        ByVal ClienteNomeRua As String,
                                        ByVal ClienteNomeBairro As String,
                                        ByVal ClienteCEP As String,
                                        ByVal ClienteUF As String,
                                        ByVal ClienteNumeroRua As String,
                                        ByVal ClienteCidade As String,
                                        ByVal ClienteComplementoRua As String,
                                        ByVal ClienteEmail As String,
                                        ByVal ClienteNome As String,
                                        ByVal ClienteTelefoneFixo As String,
                                        ByVal ClienteCelular As String,
                                        ByVal ClienteOperadora As String,
                                        ByVal ClienteWatsApp As Boolean,
                                        ByVal ClienteSexo As String,
                                        ByVal ClienteContato As String) As Integer

        Dim strConnTemp As String = ""
        Try

            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into tbCliente(" _
                                            & "ClienteCodigoInterno," _
                                            & "ClienteNomeRua," _
                                            & "ClienteNomeBairro," _
                                            & "ClienteCEP," _
                                            & "ClienteUF," _
                                            & "ClienteNumeroRua," _
                                            & "ClienteCidade," _
                                            & "ClienteComplementoRua," _
                                            & "ClienteEmail," _
                                            & "ClienteNome," _
                                            & "ClienteTelefoneFixo," _
                                            & "ClienteCelular," _
                                            & "ClienteOperadora," _
                                            & "ClienteWatsApp," _
                                            & "ClienteSexo," _
                                            & "ClienteContato" _
                                            & ") values (" _
                                            & "'" + ClienteCodigoInterno.ToString + "'," _
                                            & "'" + ClienteNomeRua + "'," _
                                            & "'" + ClienteNomeBairro + "'," _
                                            & "'" + ClienteCEP + "'," _
                                            & "'" + ClienteUF + "'," _
                                            & "'" + ClienteNumeroRua + "'," _
                                            & "'" + ClienteCidade + "'," _
                                            & "'" + ClienteComplementoRua + "'," _
                                            & "'" + ClienteEmail + "'," _
                                            & "'" + ClienteNome + "'," _
                                            & "'" + ClienteTelefoneFixo + "'," _
                                            & "'" + ClienteCelular + "'," _
                                            & "'" + ClienteOperadora + "'," _
                                            & CInt(ClienteWatsApp).ToString + "," _
                                            & "'" + ClienteSexo + "'," _
                                            & "'" + ClienteContato + "'" _
                                            & ")", con)
                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[InsertIntoTbCliente] => " + strConnTemp)
            Call GeraLog("[InsertIntoTbCliente] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    '--------------------------------------------------------------------------
    Public Function InsertIntoTblUser(ByVal strUserNome As String, _
                                      ByVal UserCodInt As String, _
                                      ByVal UserPWS As String, _
                                      ByVal uAdmin As Boolean, _
                                      ByVal uPerFinanceiro As Boolean, _
                                      ByVal uPerAbriOS As Boolean, _
                                      ByVal uPerFecharOS As Boolean, _
                                      ByVal uPermConfigSistema As Boolean, _
                                      ByVal uPerCriarUser As Boolean, _
                                      ByVal uPermApagarUser As Boolean, _
                                      ByVal uPerEditarUser As Boolean, _
                                      ByVal uPermAcessoEstoque As Boolean, _
                                      ByVal uPermiteConsultarOS As Boolean, _
                                      ByVal uTecnico As Boolean _
                                      ) As Integer

        Dim iRet As Integer

        If strUserNome = String.Empty Then Return CodigoRetorno.ParametroInvalido 'não deixa inserir registro em branco
        If UserPWS = String.Empty Then Return CodigoRetorno.ParametroInvalido 'não deixa inserir registro em branco

        iRet = SelectUser(strUserNome) 'Verifica se o novo usuário que precisa ser criado já existe na base de dados

        If iRet = 7 Then '   UsuarioEncontrado não pode existir usuários com o mesmo nome
            Return CodigoRetorno.UsuarioJaExiste
        End If

        Try

            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into tblUsuarios(" _
                                            & "usuarioNome," _
                                            & "usuarioCodigoInterno," _
                                            & "usuarioSenha," _
                                            & "userAdmin," _
                                            & "userPermiteFinanceiro," _
                                            & "userPermiteAbrirOS," _
                                            & "userPermiteFecharOS," _
                                            & "userPermiteConfigSistema," _
                                            & "UserPermiteCriarUsuario," _
                                            & "UserPermiteApagarUsuario," _
                                            & "UserPermiteEditarUsuario," _
                                            & "UserControleEstoque," _
                                            & "UserPermiteConsultarOS," _
                                            & "UserTecnico" _
                                            & ") values (" _
                                            & "'" + strUserNome + "'," _
                                            & "'" + UserCodInt + "'," _
                                            & "'" + UserPWS + "'," _
                                            & CInt(uAdmin).ToString + "," _
                                            & CInt(uPerFinanceiro).ToString + "," _
                                            & CInt(uPerAbriOS).ToString + "," _
                                            & CInt(uPerFecharOS).ToString + "," _
                                            & CInt(uPermConfigSistema).ToString + "," _
                                            & CInt(uPerCriarUser).ToString + "," _
                                            & CInt(uPermApagarUser).ToString + "," _
                                            & CInt(uPerEditarUser).ToString + "," _
                                            & CInt(uPermAcessoEstoque).ToString + "," _
                                            & CInt(uPermiteConsultarOS).ToString + "," _
                                            & CInt(uTecnico).ToString _
                                            & ")", con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[ InsertIntoTblUser] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    'Função para verificar se já existe usuário cadastrado na base de dados
    'DESCRIÇÃO
    'Pode ser usada para verificar se um determinado usuário existe ou se usuário existe e senha esta correta.
    'Também é possível o aplicativo que chamou a função receber a senha para fazer a validação.  

    Public Function SelectUser(ByVal strUserName As String, Optional ByVal strPws As String = "", Optional ByRef pUser As String = "", Optional ByRef pSenha As String = "") As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim strVerificaNull As String = String.Empty

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String

            If strPws = String.Empty Then
                str = "Select * From tblUsuarios WHERE usuarioNome = '" + strUserName.ToString + "'"
            Else
                str = "Select * From tblUsuarios WHERE usuarioNome = '" + strUserName.ToString + "' And usuarioSenha = '" + strPws + "'"
            End If

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                pUser = dr("usuarioNome").ToString 'Achou o usuário
                pSenha = dr("usuarioSenha").ToString
                so.UserNome = pUser

                Call GeraLog("[Info] SelectUser(user) db -> " + pUser)
                Call GeraLog("[Info] SelectUser(pws)  db -> " + pSenha)

                If strPws = String.Empty Then
                    Return CodigoRetorno.UsuarioJaExiste   'UsuarioEncontrado = 7
                ElseIf pSenha = strPws Then
                    'Se Senha OK seta a permissão dos usuários

                    'UserPermiteApagarUsuario

                    '-----------------------------------------------------------------------------------------
                    If dr("UserPermiteApagarUsuario").ToString <> vbNullString Then
                        so.UserExcluirUsuario = CBool(dr("UserPermiteApagarUsuario").ToString)
                    Else
                        so.UserExcluirUsuario = False

                    End If

                    '-----------------------------------------------------------------------------------------
                    If dr("UserPermiteEditarUsuario").ToString <> vbNullString Then
                        so.UserEditarUsuario = CBool(dr("UserPermiteEditarUsuario").ToString)
                    Else
                        so.UserEditarUsuario = False

                    End If

                    '-----------------------------------------------------------------------------------------
                    If dr("UserTecnico").ToString <> vbNullString Then
                        so.UserTecnico = CBool(dr("UserTecnico").ToString)
                    Else
                        so.UserTecnico = False

                    End If
                    '-----------------------------------------------------------------------------------------
                    If dr("userPermiteFecharOS").ToString <> vbNullString Then
                        so.userPermiteFecharOS = CBool(dr("userPermiteFecharOS").ToString)
                    Else
                        so.userPermiteFecharOS = False
                    End If
                    '-----------------------------------------------------------------------------------------
                    If dr("UserPermiteConsultarOS").ToString <> vbNullString Then
                        so.UserPermiteConsultarOS = CBool(dr("UserPermiteConsultarOS").ToString)
                    Else
                        so.UserPermiteConsultarOS = False
                    End If

                    '-----------------------------------------------------------------------------------------
                    If dr("userPermiteConfigSistema").ToString <> vbNullString Then
                        so.userPermiteConfigSistema = CBool(dr("userPermiteConfigSistema").ToString)
                    Else
                        so.userPermiteConfigSistema = False
                    End If
                    '-----------------------------------------------------------------------------------------
                    If dr("userPermiteAbrirOS").ToString <> vbNullString Then
                        so.userPermiteAbrirOS = CBool(dr("userPermiteAbrirOS").ToString)
                    Else
                        so.userPermiteAbrirOS = False
                    End If
                    '-----------------------------------------------------------------------------------------
                    If dr("userPermiteFinanceiro").ToString <> vbNullString Then
                        so.UserControleFinanceiro = CBool(dr("userPermiteFinanceiro").ToString)
                    Else
                        so.UserControleFinanceiro = False
                    End If
                    '-----------------------------------------------------------------------------------------
                    If dr("UserControleEstoque").ToString <> vbNullString Then
                        so.UserControleEstoque = CBool(dr("UserControleEstoque").ToString)
                    Else
                        so.UserControleEstoque = False
                    End If

                    '-----------------------------------------------------------------------------------------
                    If dr("UserPermiteCriarUsuario").ToString <> vbNullString Then
                        so.UserCadastroUsuarios = CBool(dr("UserPermiteCriarUsuario").ToString)
                    Else
                        so.UserCadastroUsuarios = False
                    End If
                    '-----------------------------------------------------------------------------------------
                    If dr("userAdmin").ToString <> vbNullString Then
                        so.UserAdmin = CBool(dr("userAdmin").ToString)
                    Else
                        so.UserAdmin = False
                    End If

                    Return CodigoRetorno.SenhaCorreta  ' SenhaCorreta = 9
                ElseIf pSenha <> strPws Then
                    Return CodigoRetorno.SenhaInvalida  ' SenhaInCorreta = 8
                End If


            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (Exception) SelectUser() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Call GeraLog("[Warn] SelectUser() ->  Usuário Não encontrado")

        Return CodigoRetorno.UsuarioNaoEncontrado

    End Function


    'Apaga todos os dados da tabela ConfigSoftware
    Public Function DeleteAllConfigSoftware() As Integer

        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("DELETE FROM ConfigSoftware", con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[DeleteAllConfigSoftware] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Public Function InsertIntoConfigSoftware(ByVal sLogoEmpresa As String, _
                                             ByVal sNomeFantasia As String, _
                                             ByVal sLogoModo As String, _
                                             ByVal sImp As String, _
                                             ByVal sTelefone1 As String, _
                                             ByVal sTelefone2 As String, _
                                             ByVal sEndereco As String, _
                                             ByVal iNumero As Integer, _
                                             ByVal sBairro As String, _
                                             ByVal sUF As String _
                                             ) As Integer

        Try
            Call DeleteAllConfigSoftware()
        Catch ex As Exception

        End Try


        Try

            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into ConfigSoftware(" _
                                            & "LogoEmpresa," _
                                            & "NomeFantasia," _
                                            & "LogoModoVizualizacao," _
                                            & "Impressora," _
                                            & "Telefone1," _
                                            & "Telefone2," _
                                            & "Endereco," _
                                            & "Numero," _
                                            & "Bairro," _
                                            & "UF" _
                                            & ") values (" _
                                            & "'" + sLogoEmpresa + "'," _
                                            & "'" + sNomeFantasia + "'," _
                                            & "'" + sLogoModo + "'," _
                                            & "'" + sImp + "'," _
                                            & "'" + sTelefone1 + "'," _
                                            & "'" + sTelefone2 + "'," _
                                            & "'" + sEndereco + "'," _
                                            & iNumero.ToString + "," _
                                            & "'" + sBairro + "'," _
                                            & "'" + sUF + "'" _
                                            & ")", con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    Public Function Get_SQL_Version() As String
        Dim versao As String = ""

        Using conn As New SqlConnection(so.StringConnection)
            conn.Open()

            Using cmd As New SqlCommand("SELECT @@VERSION", conn)
                versao = cmd.ExecuteScalar().ToString()
            End Using
        End Using

        Return versao

    End Function



    Public Function Get_SQL_Version2() As String
        Dim versao As String = ""

        Using conn As New SqlConnection(so.StringConnection)
            conn.Open()

            Using cmd As New SqlCommand("SELECT SERVERPROPERTY('ProductVersion') AS Versao", conn)
                versao = cmd.ExecuteScalar().ToString()
            End Using
        End Using

        Return versao

    End Function

    Public Function GetOSAtual(ByRef iOs_Atual As Integer, ByVal tblUpdate As Boolean) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Dim strDr As String
        conexaoAccess.ConnectionString = so.StringConnection

        Try

            conexaoAccess.Open()
        Catch ex As Exception
            Call GeraLog("[GetOsAtual] (Exception 01) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Dim str As String
        str = "SELECT MAX (CAST(OS_ContadorAtual as Int )) as OS_Atrual From tblContadores"

        Try

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                strDr = dr("OS_Atrual").ToString
                iOs_Atual = CInt(strDr) 'Soma mais na sequencia
                iOs_Atual += 1
                If tblUpdate = True Then Call UpdateNumeroOS(iOs_Atual) 'Atualiza a tabela
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[GetOsAtual] (Exception 02) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function
    '#################################################################################
    'Correção para a perda de sequencia da OS e do ID do Cliente 
    '#################################################################################
    'Esta função vai substituir o antiga função "GetOSAtual" 
    Public Function GetOSAtualEX(ByRef iOs_Atual As Integer) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Dim strDr As String
        conexaoAccess.ConnectionString = so.StringConnection

        Try

            conexaoAccess.Open()
        Catch ex As Exception
            Call GeraLog("[GetOsAtualEx] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Dim str As String
        'SELECT MAX (CAST(EquipamentoOS as int)) as OS_Atual From tbEquipamentosOS
        'str = "SELECT MAX (EquipamentoOS) as OS_Atual From tbEquipamentosOS"
        str = "SELECT MAX (CAST(EquipamentoOS as int)) as OS_Atual From tbEquipamentosOS"

        Try

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                strDr = dr("OS_Atual").ToString
                iOs_Atual = CInt(strDr)
                'iOs_Atual += 1 'Soma mais na sequencia
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[GetOsAtualEx] (Exception 02) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Public Function GetClienteCodIntEx(ByRef iClienteCodInt As Integer) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Dim strDr As String

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String
            'str = "SELECT * From tblContadores"
            'SELECT MAX ( CAST (ClienteCodigoInterno as int))  as CliIdAtual From tbCliente
            'str = "SELECT MAX (ClienteCodigoInterno) as CliIdAtual From tbCliente"
            str = "SELECT MAX (CAST (ClienteCodigoInterno as int))  as CliIdAtual From tbCliente"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                strDr = dr("CliIdAtual").ToString
                iClienteCodInt = CInt(strDr)

            End While
            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[GetClienteCodIntEx] (Exception) -> " + ex.ToString)
            MsgBox(ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    '############ End ######################################################
    Public Function UpdateNumeroOS(ByVal newValue_OS As Integer) As Integer

        'UPDATE ConfigSoftware SET OS_ContadorAtual = 1001
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Update tblContadores Set OS_ContadorAtual = " + newValue_OS.ToString, con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
            'End Using
        Catch ex As Exception
            Call GeraLog("[UpdateNumeroOS] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    Public Function GetClienteCodInt(ByRef iClienteCodInt As Integer, ByVal tblUpdate As Boolean) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Dim strDr As String

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String
            'str = "SELECT * From tblContadores"
            str = "SELECT MAX (CAST(CodigoClienteAtual as Int)) as CodCli From tblContadores"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                strDr = dr("CodCli").ToString
                iClienteCodInt = CInt(strDr)
                If tblUpdate = True Then iClienteCodInt += 1 'insere + 1 na sequencia do 'Código do cliente'
                If tblUpdate = True Then Call UpdateClienteCodInt(iClienteCodInt) 'Atualiza a tabela
            End While
            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[GetClienteCodInt] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    Public Function UpdateClienteCodInt(ByVal newValue_OS As Integer) As Integer

        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Update tblContadores Set CodigoClienteAtual = " + newValue_OS.ToString, con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
            'End Using
        Catch ex As Exception
            Call GeraLog("[UpdateClienteCodInt] (Exception) -> " + ex.ToString)
            Call GeraLog("newValue_OS -> " + newValue_OS.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Public Function LoadPictureCli(ByVal oClienteID As String, ByRef img As Image) As Integer
        Dim strPath As String = Application.StartupPath + "\Temp\"

        If oClienteID = String.Empty Then Return CodigoRetorno.ParametroInvalido

        Try
            'Dim oValor As String = InputBox("Informe o código da Imagem", "Recupera Imagens", "1", 400, 400)
            If String.IsNullOrWhiteSpace(oClienteID) Then
                Return -1
            End If
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Select imagem From tblClienteFoto where ClienteID=@oClienteID", con)
                    'com.Parameters.AddWithValue("@ID", Convert.ToInt32(oValor))
                    com.Parameters.AddWithValue("@oClienteID", Convert.ToInt32(oClienteID))
                    con.Open()

                    Dim tempImagem As Byte() = DirectCast(com.ExecuteScalar(), Byte())
                    If tempImagem Is Nothing Then
                        'MessageBox.Show("Imagem não localizada", "Erro")
                        Return CodigoRetorno.ArquivoNaoEncontrado
                    Else
                        Dim strArquivo As String = Convert.ToString(DateTime.Now.ToFileTime())
                        Dim fs As New FileStream(strPath + strArquivo, FileMode.CreateNew, FileAccess.Write)
                        fs.Write(tempImagem, 0, tempImagem.Length)
                        fs.Flush()
                        fs.Close()
                        'picImagem.Image = 
                        img = Image.FromFile(strPath + strArquivo)
                    End If
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[LoadPictureCli] (Exception) -> " + ex.ToString)
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Public Function LoadPictureProd(ByVal sCodeBar As String, ByRef img As Image) As Integer
        Dim strPath As String = Application.StartupPath + "\Temp\"

        If sCodeBar = String.Empty Then Return CodigoRetorno.ParametroInvalido

        Try
            'Dim oValor As String = InputBox("Informe o código da Imagem", "Recupera Imagens", "1", 400, 400)
            If String.IsNullOrWhiteSpace(sCodeBar) Then
                Return -1
            End If
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Select imagem From EstoqueFotoProduto where ProdutoID=@sCodeBar", con)
                    'com.Parameters.AddWithValue("@ID", Convert.ToInt32(oValor))
                    com.Parameters.AddWithValue("@sCodeBar", Convert.ToInt64(sCodeBar))
                    con.Open()

                    Dim tempImagem As Byte() = DirectCast(com.ExecuteScalar(), Byte())
                    If tempImagem Is Nothing Then
                        'MessageBox.Show("Imagem não localizada", "Erro")
                        Return CodigoRetorno.ArquivoNaoEncontrado
                    Else
                        Dim strArquivo As String = Convert.ToString(DateTime.Now.ToFileTime())
                        Dim fs As New FileStream(strPath + strArquivo + ".tmp", FileMode.CreateNew, FileAccess.Write)
                        fs.Write(tempImagem, 0, tempImagem.Length)
                        fs.Flush()
                        fs.Close()
                        'picImagem.Image = 
                        img = Image.FromFile(strPath + strArquivo + ".tmp")
                    End If
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[LoadPicturePro] (Exception) -> " + ex.ToString)
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Public Function InsertIntoEquiptoTipo(ByVal str_EQIPTO_TIPO As String) As Integer
        'Dim strConnTemp As String = vbNullString

        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into EquipamentoTipo(TipoEquipamento) values ('" + str_EQIPTO_TIPO.ToString + "')", con)
                    'strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[Erro] (exception) InsertIntoEquiptoTipo() -> " + ex.ToString)
            Call GeraLog("[Erro] (exception) InsertIntoEquiptoTipo() -> parametro: " + str_EQIPTO_TIPO)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Public Function InsertIntoEquiptoMarca(ByVal str_EQIPTO_MARCA As String) As Integer
        'Dim strConnTemp As String = vbNullString

        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into EquipamentoMarca(MarcaEquipamento) values ('" + str_EQIPTO_MARCA.ToString + "')", con)
                    'strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[InsertIntoEquiptoMarca] (exception) -> " + ex.ToString)
            Call GeraLog("Paramêtro -> " + str_EQIPTO_MARCA)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function
    Public Function InsertIntoEquiptoModelo(ByVal str_EQIPTO_MODELO As String) As Integer
        'Dim strConnTemp As String = vbNullString

        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into EquipamentoModelo(ModeloEquipamento) values ('" + str_EQIPTO_MODELO.ToString + "')", con)
                    'strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[Erro] (exception) InsertIntoEquiptoModelo(ex.ToString) -> " + ex.ToString)
            Call GeraLog("[Erro] (exception) InsertIntoEquiptoModelo(arg) -> " + str_EQIPTO_MODELO)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    Public Function InsertIntoTblOrdemServiço( _
                                             ByVal strEquipamentoOS As String, _
                                             ByVal iClienteID As Integer, _
                                             ByVal iEquipamentoStatus As Integer, _
                                             ByVal strEquip_NumeroSerie As String, _
                                             ByVal strEquip_Modelo As String, _
                                             ByVal strEquip_Tipo As String, _
                                             ByVal strEquip_Fabricante As String, _
                                             ByVal dtEquipamentoDataEntrada As String, _
                                             ByVal strEquipamentoDefeitoReclamado As String, _
                                             ByVal strNotaFiscal As String, _
                                             ByVal iEquipGarantia As Integer _
                                             ) As Integer

        Dim iRet As Integer = 0




        iRet = GetEquipModelo(strEquip_Modelo)
        iRet = GetEquipMarca(strEquip_Fabricante)
        iRet = GetEquipTipo(strEquip_Tipo)

        Dim strTemp As String = ""
        'Call GeraLog(strTemp)
        Try

            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into tbEquipamentosOS(" _
                                            & "EquipamentoOS," _
                                            & "Equip_NumeroSerie," _
                                            & "Equip_Modelo," _
                                            & "Equip_Tipo," _
                                            & "Equip_Fabricante," _
                                            & "EquipamentoDataEntrada," _
                                            & "EquipamentoStatus," _
                                            & "ClienteID," _
                                            & "EquipamentoDefeitoReclamado," _
                                            & "NotaFiscalNumero," _
                                            & "EquipamentoEmGarantia" _
                                            & ") values (" _
                                            & "'" + strEquipamentoOS + "'," _
                                            & "'" + strEquip_NumeroSerie + "'," _
                                            & CInt(strEquip_Modelo).ToString + "," _
                                            & CInt(strEquip_Tipo).ToString + "," _
                                            & CInt(strEquip_Fabricante).ToString + "," _
                                            & "Convert(datetime,'" + dtEquipamentoDataEntrada.ToString + "',103)," _
                                            & iEquipamentoStatus.ToString + "," _
                                            & iClienteID.ToString + "," _
                                            & "'" + strEquipamentoDefeitoReclamado + "'," _
                                            & "'" + strNotaFiscal + "'," _
                                            & iEquipGarantia.ToString _
                                            & ")", con)

                    strTemp = com.CommandText

                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[Erro] (exception) InsertIntoTblOrdemServiço() -> " + ex.ToString)
            Call GeraLog("[Info] (exception) InsertIntoTblOrdemServiço (Query) -> " + vbCrLf + strTemp)
            Return CodigoRetorno.Exception
        End Try

        ' Se ocorreu sucesso, Atualiza número sa OS
        '         ByVal strEquipamentoOS As String, _
        '

        Return CodigoRetorno.Sucesso

    End Function

    'Recebe a descrição do campo e retorna o ID
    Private Function GetEquipModelo(ByRef strDesc As String) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Try
            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String
            str = "SELECT * From EquipamentoModelo WHERE ModeloEquipamento = '" + strDesc.ToString + "'"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                strDesc = CInt(dr("tbl_ID")).ToString
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[GetEquipModelo] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    'Recebe a descrição do campo e retorna o ID
    Private Function GetEquipMarca(ByRef strDesc As String) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String
            str = "SELECT * From EquipamentoMarca WHERE MarcaEquipamento = '" + strDesc.ToString + "'"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                strDesc = CInt(dr("tbl_ID")).ToString
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[GetEquipMarca] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    'Recebe a descrição do campo e retorna o ID
    Private Function GetEquipTipo(ByRef strDesc As String) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String
            str = "SELECT * From EquipamentoTipo WHERE TipoEquipamento = '" + strDesc.ToString + "'"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                strDesc = CInt(dr("tbl_ID")).ToString
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[GetEquipTipo] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Public Function InsertIntoServicoOS( _
                                       ByVal strNumOS As String, _
                                       ByVal strDEscricao As String, _
                                       ByVal strCusto As String, _
                                       ByVal dtDataEntrada As Date, _
                                       ByVal bFinalizado As Boolean, _
                                       ByVal iQuantidade As Integer, _
                                       ByVal strCodigo As String, _
                                       ByVal strCodigoRastreio As String _
                                       ) As Integer

        Dim strConnTemp As String = ""

        strCusto = Replace(strCusto, ",", ".", 1, , CompareMethod.Text) 'Substitui vígula por ponto

        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into ServicosOS (OS,Descricao,Data,Custo,Finalizado,Quantidade,CodigoEAN,CodigoRastreio) values (" _
                                            & "'" + strNumOS + "'," _
                                            & "'" + strDEscricao + "'," _
                                            & "Convert(datetime,'" + dtDataEntrada.ToString + "',103)," _
                                            & "" + strCusto + "," _
                                            & CInt(bFinalizado).ToString + "," _
                                            & CInt(iQuantidade).ToString + "," _
                                            & "'" + strCodigo + "'," _
                                            & "'" + strCodigoRastreio + "'" _
                                            & ")", con)

                    strConnTemp = com.CommandText

                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog(strConnTemp)
            Call GeraLog("[InsertIntoServicoOS] (exception) " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    Public Function InsertIntoHistorico(ByVal strEquipamentoOS As String, ByVal ModeloEquipamento As String, ByVal strData As Date) As Integer
        Dim strConnTemp As String = vbNullString
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into HistoricoConserto(" _
                                            & "EquipamentoOS," _
                                            & "ModeloEquipamento," _
                                            & "DataInicio)" _
                                            & "Values (" _
                                            & "'" + strEquipamentoOS.ToString + "'," _
                                            & "'" + ModeloEquipamento.ToString + "'," _
                                            & " Convert(datetime,'" + strData.ToString + "',103)" _
                                            & ")", con)

                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[InsertIntoHistorico] (exception) " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    'Retorna o código do Status da OS a partir da descrição da OS
    Public Function GetEquipStatusCod(ByVal strStatusDesc As String, ByRef iCodDescricao As Integer) As Integer 'Preenche ListBox com descrição statusw
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        iCodDescricao = -1 'Se não encontrar registro devolve -1

        Try

            If strStatusDesc = String.Empty Then Return CodigoRetorno.ParametroInvalido

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "SELECT * From EquipamentoStatusDescricao Where EquipamentoStatusDescricao = '" + strStatusDesc + "'"


            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                iCodDescricao = CInt(dr("EquipamentoStatusCod").ToString())
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[SelectFromEquipStsDesc] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    'Retorna a decrição do Status da OS a partir do Código do Status
    Public Function GetEquipStatusDesc(ByVal iCodDesc As String, ByRef strDescricao As String) As Integer 'Preenche ListBox com descrição statusw
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "SELECT * From EquipamentoStatusDescricao Where EquipamentoStatusCod = " + iCodDesc.ToString + ""


            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                strDescricao = dr("EquipamentoStatusDescricao").ToString()
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[GetEquipStatusDesc] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function



    Public Function UpdateStatusOS(ByVal strOS As String, ByVal newValue_OS As Integer) As Integer

        'UPDATE ConfigSoftware SET OS_ContadorAtual = 1001
        Dim strConnTemp As String = ""
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Update tbEquipamentosOS Set EquipamentoStatus = " + newValue_OS.ToString + " Where EquipamentoOS = '" + strOS + "'", con)
                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
            'End Using
        Catch ex As Exception
            Call GeraLog("[UpdateStatusOS] (Exception) -> " + ex.ToString)
            Call GeraLog(" Query -> " + strConnTemp)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    'Função para inserir o nome do técnico que foi atribuido para fazer op serviço.
    'Parâmetro de entrada: 
    '- Número da OS (String)
    '- Nome do técnico que realizara a OS

    Public Function UpdateUserOS(ByVal strOS As String, ByVal newValue_User As String) As Integer
        Dim strConnTemp As String = ""

        Try

            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Update tbEquipamentosOS Set OSFinalizadaPor = '" + newValue_User.ToString + "' Where EquipamentoOS = '" + strOS + "'", con)
                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[UpdateUserOS] (Exception) -> " + ex.ToString)
            'Call GeraLog("strOS= " + strOS + " - strUser= " + newValue_User)
            Call GeraLog(" Query -> " + strConnTemp)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    Public Function InsertIntoCadFornecedor( _
                                        ByVal strFornecedorNomeFantasia As String, _
                                        ByVal strFornecedorCNPJ As String,
                                        ByVal strFornecedorIE As String,
                                        ByVal strFornecedorIM As String,
                                        ByVal strFornecedorNomeRua As String,
                                        ByVal strFornecedorBairro As String,
                                        ByVal strFornecedorCEP As String,
                                        ByVal strFornecedorUF As String,
                                        ByVal strFornecedorNumeroRua As String,
                                        ByVal strFornecedorCidade As String,
                                        ByVal strFornecedorComplementoRua As String,
                                        ByVal strFornecedorEmail As String,
                                        ByVal strFornecedorTelefone1 As String,
                                        ByVal strFornecedorTelefone2 As String)

        Dim strConnTemp As String = vbNullString

        Try

            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into tblFornecedor(" _
                                            & "FornecedorNomeFantasia," _
                                            & "FornecedorCNPJ," _
                                            & "FornecedorIE," _
                                            & "FornecedorIM," _
                                            & "FornecedorNomeRua," _
                                            & "FornecedorBairro," _
                                            & "FornecedorCEP," _
                                            & "FornecedorUF," _
                                            & "FornecedorNumeroRua," _
                                            & "FornecedorCidade," _
                                            & "FornecedorComplementoRua," _
                                            & "FornecedorEmail," _
                                            & "FornecedorTelefone1," _
                                            & "FornecedorTelefone2" _
                                            & ") values (" _
                                            & "'" + strFornecedorNomeFantasia + "'," _
                                            & "'" + strFornecedorCNPJ + "'," _
                                            & "'" + strFornecedorIE + "'," _
                                            & "'" + strFornecedorIM + "'," _
                                            & "'" + strFornecedorNomeRua + "'," _
                                            & "'" + strFornecedorBairro + "'," _
                                            & "'" + strFornecedorCEP + "'," _
                                            & "'" + strFornecedorUF + "'," _
                                            & "'" + strFornecedorNumeroRua + "'," _
                                            & "'" + strFornecedorCidade + "'," _
                                            & "'" + strFornecedorComplementoRua + "'," _
                                            & "'" + strFornecedorEmail + "'," _
                                            & "'" + strFornecedorTelefone1 + "'," _
                                            & "'" + strFornecedorTelefone2 + "'" _
                                            & ")", con)
                    strConnTemp = com.CommandText

                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[InsertIntoCadFornecedor] -> " + strConnTemp)
            Call GeraLog("[InsertIntoCadFornecedor] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    'Retorna o código interno do Status do fornecdor
    'Retorna se o CNPJ procurado existe na base de dados
    'Por pedido de um cliente a pesquisa será feita pelo Nome Fantasia e não pelo CNPJ 
    'Public Function GetFornecedorCodInt(ByVal strCNPJ As String, ByRef iCodInterno As Integer, Optional ByRef CNPJExiste As Boolean = False) As Integer
    Public Function GetFornecedorCodInt(ByVal strNomeFantasia As String, ByRef iCodInterno As Integer, Optional ByRef CNPJExiste As Boolean = False) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Try

            If strNomeFantasia = String.Empty Then Return CodigoRetorno.ParametroInvalido

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "SELECT * From tblFornecedor Where FornecedorNomeFantasia = '" + strNomeFantasia + "'"

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                iCodInterno = CInt(dr("FornecedorID").ToString())
                CNPJExiste = True
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[GetFornecedorCodInt] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Public Function FornecedorUltimoCodigoGerado(ByRef iCodInterno As Integer) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "Select Max (CAST(FornecedorID as Int)) from tblFornecedor"

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                iCodInterno = CInt(dr("FornecedorID").ToString())
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[FornecedorUltimoCodigoGerado] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    Public Function InsertIntoTblFornecdorContato( _
                                                 ByVal strFornecedorID As String, _
                                                 ByVal strFornecedorNomeContato As String, _
                                                 ByVal strFornecedorRamal As String, _
                                                 ByVal strFornecedorCelular As String, _
                                                 ByVal strFornecedorEmail As String)


        Dim strConnTemp As String = vbNullString
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into tblFornecdorContato(" _
                                            & "FornecedorID," _
                                            & "FornecedorNomeContato," _
                                            & "FornecedorRamal," _
                                            & "FornecedorCelular," _
                                            & "FornecedorEmail)" _
                                            & "Values (" _
                                            & "'" + strFornecedorID + "'," _
                                            & "'" + strFornecedorNomeContato + "'," _
                                            & "'" + strFornecedorRamal + "'," _
                                            & "'" + strFornecedorCelular + "'," _
                                            & "'" + strFornecedorEmail + "'" _
                                            & ")", con)
                    'FornecedorRamal
                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog(strConnTemp)
            Call GeraLog("[InsertIntoTblFornecdorContato] (exception) " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Public Function InsertIntoTblControleEstoque( _
                                                ByVal strDescricaoItem As String, _
                                                ByVal strCodigoItem As String, _
                                                ByVal strPrecoCusto As String, _
                                                ByVal iQtdeEstoque As Integer, _
                                                ByVal iQtdeEstoqueMinimo As Integer, _
                                                ByVal iFornecedorID As Integer, _
                                                ByVal iGaveta As Integer, _
                                                ByVal strNotaFiscalNumero As String, _
                                                ByVal iCategoriaID As Integer _
                                                ) As Integer

        Dim strConnTemp As String = vbNullString

        If strCodigoItem = String.Empty Then Return CodigoRetorno.FaltaParametro

        strPrecoCusto = Replace(strPrecoCusto, ",", ".", 1, , CompareMethod.Text)

        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into tblControleEstoque(" _
                                            & "DescricaoItem," _
                                            & "CodigoItem," _
                                            & "PrecoCusto," _
                                            & "QtdeEstoque," _
                                            & "QtdeEstoqueMinimo," _
                                            & "FornecedorID," _
                                            & "Gaveta," _
                                            & "NumeroNotaFiscal," _
                                            & "CategoriaID" _
                                            & ")" _
                                            & "Values (" _
                                            & "'" + strDescricaoItem + "'," _
                                            & "'" + strCodigoItem + "'," _
                                            & strPrecoCusto + "," _
                                            & iQtdeEstoque.ToString + "," _
                                            & iQtdeEstoqueMinimo.ToString + "," _
                                            & iFornecedorID.ToString + "," _
                                            & iGaveta.ToString + "," _
                                            & "'" + strNotaFiscalNumero.ToString + "'," _
                                            & iCategoriaID.ToString _
                                            & ")", con)
                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog(strConnTemp)
            Call GeraLog("[InsertIntoTblControleEstoque] (exception) " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Public Function VerificaItemEstoque(ByVal strCodigoItem As String, _
                                         Optional ByRef bItemExiste As Boolean = False, _
                                         Optional ByRef strDescProduto As String = "", _
                                         Optional ByRef dPrecoCusto As Double = 0.0, _
                                         Optional ByRef iQtdEstoque As Integer = 0, _
                                         Optional ByRef iQtdeEstoqueMin As Integer = 0, _
                                         Optional ByRef iCodFornecedor As Integer = 0 _
                                         ) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "SELECT * From tblControleEstoque Where CodigoItem = '" + strCodigoItem + "'"

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                iQtdEstoque = CInt(dr("QtdeEstoque").ToString())
                iQtdeEstoqueMin = CInt(dr("QtdeEstoqueMinimo").ToString())
                strDescProduto = dr("DescricaoItem").ToString()
                dPrecoCusto = CDbl(dr("PrecoCusto").ToString())
                iCodFornecedor = CInt(dr("FornecedorID").ToString())
                bItemExiste = True
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[SelectFromEquipStsDesc] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function
    '-------------------------------------------------------------------------------
    'Retorna o caminho do backup do banco de dados
    Public Function LeCaminhoBackupDatabase(ByVal strNomeArquivoBackup As String, ByRef strCaminhoDoBackup As String) As Integer

        Dim strQueryPrincipal As String = String.Empty
        Dim strPathEncontrada As String = String.Empty

        strCaminhoDoBackup = ""

        strQueryPrincipal = "SELECT physical_device_name FROM msdb.dbo.backupmediafamily " _
                          & "INNER JOIN msdb.dbo.backupset ON msdb.dbo.backupmediafamily.media_" _
                          & "set_id = msdb.dbo.backupset.media_set_id " _
                          & "WHERE (msdb.dbo.backupset.database_name LIKE 'dbAssistenciaTec')"

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            ' Dim strQueryPrincipal As String = "SELECT * From tblControleEstoque Where CodigoItem = '" + strCodigoItem + "'"

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                System.Windows.Forms.Application.DoEvents()

                strPathEncontrada = dr("physical_device_name").ToString()

                If InStr(1, strPathEncontrada, strNomeArquivoBackup, CompareMethod.Text) > 0 Then
                    Exit While
                End If
            End While

            conexaoAccess.Close()

            strCaminhoDoBackup = strPathEncontrada

            If strCaminhoDoBackup = "" Then Return CodigoRetorno.ArquivoNaoEncontrado

        Catch ex As Exception
            Call GeraLog("[LeCaminhoBackupDatabase] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Public Function BackupDatabase(ByVal strDatabaseName As String) As Integer


        Dim strPathTMP As String = Application.StartupPath + "\BackupDB\"

        Dim conexao As New SqlConnection(so.StringConnection)

        Dim comando As New SqlCommand()

        comando.Connection = conexao
        'Usando Power Shell
        'Backup-SqlDatabase -ServerInstance Computer\Instance -Database MyDB -BackupAction Database 
        Try

            'comando.CommandText = "BACKUP DATABASE dbAssistenciaTec to Disk = " & caminhobackup + "\dbAssistenciaTec.bak" & ""
            comando.CommandText = "BACKUP DATABASE dbAssistenciaTec to Disk = '" + strPathTMP + strDatabaseName + "'"
            'comando.CommandText = "BACKUP DATABASE dbAssistenciaTec to Disk = '" + strDatabaseName + "'"

            conexao.Open()

            comando.ExecuteNonQuery()

            conexao.Close()

        Catch ex As Exception
            Call GeraLog("[BackupDatabase] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Public Function InsertIntoMeioPagto(ByVal strMeioPagamento As String, ByVal strValorOS As String, ByVal MPOs As String, ByVal strData As String) As Integer
        'Dim strConnTemp As String = vbNullString
        Dim strMP_ID As String = String.Empty

        Dim iRet As Integer
        'Dim strConnTemp As String

        If strMeioPagamento = "" Or strValorOS = "" Or MPOs = "" Or strData = "" Then Return CodigoRetorno.ParametroInvalido

        Try

            strValorOS = Replace(strValorOS, ",", ".", 1, , CompareMethod.Text)

            iRet = GetMP_ID(strMeioPagamento, strMP_ID)

            If iRet <> CodigoRetorno.Sucesso Then Return iRet

            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into MeioPagamentoOS(" _
                                            & "MPID," _
                                            & "MPNumeroOS," _
                                            & "DataPagamento," _
                                            & "ValorOS" _
                                            & ") values (" _
                                            & "'" + strMP_ID + "'," _
                                            & "'" + MPOs + "'," _
                                            & "Convert(datetime,'" + strData.ToString + "',103)," _
                                            & "'" + strValorOS + "'" _
                                            & ")", con)

                    'strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[InsertIntoMeioPagto] (exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    'Função recebe o número de série do PC onde esta instalado o software e recebe de volta o n~umero de série gravado no banco de dados para comparar o nº série lido do computador
    Private Function GetMP_ID(ByVal strMPDesc As String, ByRef strMPID As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String

            str = "SELECT * From MeioPagamentoDesc WHERE MPDescricao = '" + strMPDesc + "'"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                'strDr = dr("MPDescrica").ToString
                strMPID = dr("MP_ID").ToString
            End While
            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("GetMP_ID] (exception)" + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    'Finaliza Ordem de Serviço

    Public Function FinalizaOrdemDeServico(ByVal strOS As String, ByVal strEquipamentoDiasGarantia As Integer, ByVal strDescricao As String) As Integer

        'OSFinalizadaPor
        'EquipamentoStatus
        'EquipamentoDataSaida
        'EquipamentoDiasGarantia
        ' (7, 'Ordem de Serviço finalizada')
        Dim strConnTemp As String = ""

        'UPDATE ConfigSoftware SET OS_ContadorAtual = 1001

        'CORRIGIR FORMATO DE DATA (FALTA VALIDAR)

        Dim newDateFormat As String = PreparaDataParaSQL(Now.Date.ToString)


        ' Dim sqlQuery As String = "Update tbEquipamentosOS SET " _
        '                                   & "EquipamentoStatus = 7," _
        '                                  & "OSFinalizadaPor = '" + so.UserNome + "'," _
        '                                 & "EquipamentoDataSaida = Convert(datetime,'" + Now.Date.ToString + "',103)," _
        '                                & "EquipamentoDiasGarantia = " + strEquipamentoDiasGarantia.ToString + "," _
        '                               & "Descricao = '" + strDescricao + "'" _
        '                              & "Where EquipamentoOS = '" + strOS + "'"



        Dim sqlQuery As String = "Update tbEquipamentosOS SET " _
                                           & "EquipamentoStatus = 7," _
                                          & "OSFinalizadaPor = '" + so.UserNome + "'," _
                                         & "EquipamentoDataSaida = '" + newDateFormat + "', " _
                                        & "EquipamentoDiasGarantia = " + strEquipamentoDiasGarantia.ToString + "," _
                                       & "Descricao = '" + strDescricao + "'" _
                                      & "Where EquipamentoOS = '" + strOS + "'"

        Try
            Using con As New SqlConnection(so.StringConnection)

                Using com As New SqlCommand(sqlQuery, con)

                    strConnTemp = com.CommandText

                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
            'End Using
        Catch ex As Exception
            'Call GeraLog(strConnTemp)
            Call GeraLog("[Erro] (exception) FinalizaOrdemDeServico() -> " + ex.ToString)
            Call GeraLog("[Erro] (exception) FinalizaOrdemDeServico(strQyery) -> " + vbCrLf + sqlQuery)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    'Recebe o numero da os e retorna o código de status da OS
    Public Function GetSatusOS(ByVal strOSNum As String, ByRef iStatusOS As Integer) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        iStatusOS = CodigoRetorno.RegistroNaoEncontrado

        Try
            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            '[EquipamentoStatusDescricao] ?????????????????
            Dim strQueryPrincipal As String = "SELECT EquipamentoStatus From tbEquipamentosOS Where EquipamentoOS = '" + strOSNum + "'"

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                iStatusOS = CInt(dr("EquipamentoStatus").ToString())
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[GetSatusOS] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Public Function GetEquipGarantia(ByVal strOSNum As String, ByRef iEquipGarantia As Boolean) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Try
            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "SELECT EquipamentoEmGarantia From tbEquipamentosOS Where EquipamentoOS = '" + strOSNum + "'"
            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                '
                If dr("EquipamentoEmGarantia").ToString = "" Then
                    iEquipGarantia = False
                Else
                    iEquipGarantia = CBool(dr("EquipamentoEmGarantia").ToString())
                End If

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[GetEquipGarantia] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    '-----------------------------------------------------------------

    Public Function UpdateTblUser( _
                                 ByVal iUserID As String, _
                                 ByVal strUserNome As String, _
                                 ByVal strCodIdentUser As String, _
                                 ByVal strSenha As String, _
                                 ByVal bAdmin As Boolean, _
                                 ByVal bAcessaFinanc As Boolean, _
                                 ByVal bAbrirOS As Boolean, _
                                 ByVal bFecharOS As Boolean, _
                                 ByVal bConfigSist As Boolean, _
                                 ByVal bCriaUser As Boolean, _
                                 ByVal bExcluiUser As Boolean, _
                                 ByVal bEditaUser As Boolean, _
                                 ByVal bControleEstoque As Boolean, _
                                 ByVal bConsultarOS As Boolean, _
                                 ByVal bUserTecnico As Boolean _
                                 ) As Integer

        Dim strConnTemp As String = ""
        'UPDATE ConfigSoftware SET OS_ContadorAtual = 1001
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Update tblUsuarios SET " _
                           & "usuarioNome = '" + strUserNome + "'," _
                           & "usuarioCodigoInterno = '" + strCodIdentUser + "'," _
                           & "usuarioSenha = '" + strSenha + "'," _
                           & "userAdmin = " + CStr(CInt(bAdmin)) + "," _
                           & "userPermiteFinanceiro = " + CStr(CInt(bAcessaFinanc)) + "," _
                           & "userPermiteAbrirOS = " + CStr(CInt(bAbrirOS)) + "," _
                           & "userPermiteFecharOS = " + CStr(CInt(bFecharOS)) + "," _
                           & "userPermiteConfigSistema = " + CStr(CInt(bConfigSist)) + "," _
                           & "UserPermiteCriarUsuario = " + CStr(CInt(bCriaUser)) + "," _
                           & "UserPermiteApagarUsuario = " + CStr(CInt(bExcluiUser)) + "," _
                           & "UserPermiteEditarUsuario = " + CStr(CInt(bEditaUser)) + "," _
                           & "UserControleEstoque = " + CStr(CInt(bControleEstoque)) + "," _
                           & "UserPermiteConsultarOS = " + CStr(CInt(bConsultarOS)) + "," _
                           & "UserTecnico = " + CStr(CInt(bUserTecnico)) _
                           & "Where usuarioID = " + iUserID, con)

                    strConnTemp = com.CommandText

                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) UpdateTblUser() -> " + ex.ToString)
            Call GeraLog("[Erro] (exception) UpdateTblUser() -> " + strConnTemp.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function


    'DELETE FROM tblUsuarios WHERE usuarioID =


    Public Function DropUser(ByVal strUsuarioID As String) As Integer
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("DELETE FROM tblUsuarios WHERE usuarioID = " + strUsuarioID, con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[Erro] (exception) DropUser() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Public Function DropClient(ByVal strClienteTblID As String) As Integer

        'OBS: ANTES DE EXCLUIR CLIENTES É PRECISO VERIFICAR AS TABELAS RELACIONADAS

        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("DELETE FROM tbCliente WHERE ClienteID = " + strClienteTblID, con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[Erro] (exception) DropClient() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function
    '--------------------------------------------------------------------------------------------
    Public Function UpdateTblClient( _
                                ByVal strTblID As String _
                              , ByVal strCodIntCli As String _
                              , ByVal strRua As String _
                              , ByVal strBairro As String _
                              , ByVal strCep As String _
                              , ByVal strUF As String _
                              , ByVal strNumero As String _
                              , ByVal strCidade As String _
                              , ByVal strComplemento As String _
                              , ByVal strMail As String _
                              , ByVal strCliNome As String _
                              , ByVal strTelFixo As String _
                              , ByVal strCel As String _
                              , ByVal strOperadora As String _
                              , ByVal bWatsApp As Boolean _
                              , ByVal strClienteSexo As String _
                              , ByVal strContato As String _
                              ) As Integer

        Dim strConnTemp As String = ""
        'UPDATE ConfigSoftware SET OS_ContadorAtual = 1001
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Update tbCliente SET " _
                           & "ClienteCodigoInterno = '" + strCodIntCli + "'," _
                           & "ClienteNomeRua = '" + strRua + "'," _
                           & "ClienteNomeBairro = '" + strBairro + "'," _
                           & "ClienteCEP = '" + strCep + "'," _
                           & "ClienteUF = '" + strUF + "'," _
                           & "ClienteNumeroRua = '" + strNumero + "'," _
                           & "ClienteCidade = '" + strCidade + "'," _
                           & "ClienteComplementoRua = '" + strComplemento + "'," _
                           & "ClienteEmail = '" + strMail + "'," _
                           & "ClienteNome = '" + strCliNome + "'," _
                           & "ClienteTelefoneFixo = '" + strTelFixo + "'," _
                           & "ClienteCelular = '" + strCel + "'," _
                           & "ClienteOperadora = '" + strOperadora + "'," _
                           & "ClienteWatsApp = " + CStr(CInt(bWatsApp)) + "," _
                           & "ClienteSexo = '" + strClienteSexo + "'," _
                           & "ClienteContato = '" + strContato + "'" _
                           & "Where ClienteID = " + strTblID, con)

                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) UpdateTblClient() -> " + ex.ToString)
            Call GeraLog("Query -> " + strConnTemp.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function
    'UpdateOrdemServiço
    Public Function UpdateOrdemServiço( _
                            ByVal strOS As String _
                          , ByVal strNumeroSerie As String _
                          , ByVal strEquiptoModelo As String _
                          , ByVal strEquipTipo As String _
                          , ByVal strEquiptoMarca As String _
                          , ByVal strDescricao As String _
                          , ByVal strNotaFiscal As String _
                          , ByVal bEquipGarantia As Boolean _
                          , ByVal iCodDesc As Integer _
                          ) As Integer

        Dim strConnTemp As String = ""
        Dim iRet As Integer = 0

        Try

            iRet = GetEquipModelo(strEquiptoModelo)
            iRet = GetEquipMarca(strEquiptoMarca)
            iRet = GetEquipTipo(strEquipTipo)


            Using con As New SqlConnection(so.StringConnection)

                Using com As New SqlCommand("Update tbEquipamentosOS SET " _
                           & "Equip_NumeroSerie = '" + strNumeroSerie + "'," _
                           & "Equip_Modelo = '" + strEquiptoModelo + "'," _
                           & "Equip_Tipo = '" + strEquipTipo + "'," _
                           & "Equip_Fabricante = '" + strEquiptoMarca + "'," _
                           & "EquipamentoDefeitoReclamado = '" + strDescricao + "'," _
                           & "NotaFiscalNumero = '" + strNotaFiscal + "'," _
                           & "EquipamentoEmGarantia = " + CStr(CInt(bEquipGarantia)) + "," _
                           & "EquipamentoStatus = " + iCodDesc.ToString + " " _
                           & "Where EquipamentoOS = " + strOS, con)

                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            Call GeraLog("[erro] (exception) UpdateOrdemServiço() -> " + ex.ToString)
            Call GeraLog("Query -> " + strConnTemp.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Public Function UpdateServicoOS( _
                        ByVal strServicoId As String _
                      , ByVal strCodigo As String _
                      , ByVal strQtde As String _
                      , ByVal strDescricao As String _
                      , ByVal strPrecoUnitario As String _
                      , ByVal strCodigoRastreio As String _
                       ) As Integer


        Dim strConnTemp As String = ""
        Dim iRet As Integer = 0
        '
        strPrecoUnitario = Replace(strPrecoUnitario, ",", ".", 1, , CompareMethod.Text) 'Substitui vígula por ponto

        Try

            Using con As New SqlConnection(so.StringConnection)

                Using com As New SqlCommand("Update ServicosOS SET " _
                           & "Descricao = '" + strDescricao + "'," _
                           & "Custo = " + strPrecoUnitario + "," _
                           & "Quantidade = " + strQtde + "," _
                           & "CodigoEAN = '" + strCodigo + "'," _
                           & "CodigoRastreio = '" + strCodigoRastreio + "'" _
                           & "Where servicoID = " + strServicoId, con)

                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) UpdateServicoOS() -> " + ex.ToString)
            Call GeraLog("Query -> " + strConnTemp.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Public Function UpdateFornecdorContato( _
                        ByVal strContatoID As String _
                      , ByVal strContatoNome As String _
                      , ByVal strContatoRamal As String _
                      , ByVal strContatoCel As String _
                      , ByVal strContatoEmail As String _
                                         ) As Integer


        Dim strConnTemp As String = ""
        Dim iRet As Integer = 0
        '
        Try

            Using con As New SqlConnection(so.StringConnection)

                Using com As New SqlCommand("Update tblFornecdorContato SET " _
                           & "FornecedorNomeContato = '" + strContatoNome + "'," _
                           & "FornecedorRamal = '" + strContatoRamal + "'," _
                           & "FornecedorCelular = '" + strContatoCel + "'," _
                           & "FornecedorEmail = '" + strContatoEmail + "'" _
                           & "Where ContatoID = " + strContatoID, con)

                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) UpdateFornecdorContato() -> " + ex.ToString)
            Call GeraLog("Query -> " + strConnTemp.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    'Função para verificar se existe uma OS aberta para um determinado Cliente
    Public Function GetOSCli(ByVal strClienteID As String, ByRef iOSAberta As Boolean) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Try
            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "SELECT * FROM tbEquipamentosOS Where ClienteID = " + strClienteID

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                'Se encontrou qualquer registro é porque cliente já teve uma OS aberta
                iOSAberta = True
                Exit While
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) GetOSCli() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Public Function DropFornecedor(ByVal strFornecedorID As String) As Integer

        'OBS: ANTES DE EXCLUIR CLIENTES É PRECISO VERIFICAR AS TABELAS RELACIONADAS

        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("DELETE FROM tblFornecedor WHERE fornecedorID = " + strFornecedorID, con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[Erro] (exception) DropFornecedor() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function
    'DeleteMeioPagamento

    Public Function DeleteMeioPagamentoOS(ByVal strOSnum As String) As Integer


        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("DELETE FROM MeioPagamentoOS WHERE MPNumeroOS = '" + strOSnum + "'", con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[Erro] (exception) DeleteMeioPagamentoOS() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Public Function DropFornecedorContato(ByVal strFornecedorContatoID As String) As Integer

        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("DELETE FROM tblFornecdorContato WHERE ContatoID = " + strFornecedorContatoID, con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[Erro] (exception) DropFornecedorContato() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    Public Function UpdateTblFornecedor( _
                        ByVal strFornecedorID As String _
                      , ByVal strNomeFantasia As String _
                      , ByVal strTel1 As String _
                      , ByVal strTel2 As String _
                      , ByVal strMailFornecedor As String _
                      , ByVal strCNPJ As String _
                      , ByVal strInscEstadual As String _
                      , ByVal strIM As String _
                      , ByVal strRua As String _
                      , ByVal strNumero As String _
                      , ByVal strCep As String _
                      , ByVal strComplemento As String _
                      , ByVal strBairro As String _
                      , ByVal strCidade As String _
                      , ByVal strUF As String _
                      ) As Integer


        Dim strConnTemp As String = ""
        Dim iRet As Integer = 0

        Try

            Using con As New SqlConnection(so.StringConnection)

                Using com As New SqlCommand("Update tblFornecedor SET " _
                           & "FornecedorNomeFantasia = '" + strNomeFantasia + "'," _
                           & "FornecedorTelefone1 = '" + strTel1 + "'," _
                           & "FornecedorTelefone2 = '" + strTel2 + "'," _
                           & "FornecedorEmail = '" + strMailFornecedor + "'," _
                           & "FornecedorCNPJ = '" + strCNPJ + "'," _
                           & "FornecedorIE = '" + strInscEstadual + "'," _
                           & "FornecedorIM = '" + strIM + "'," _
                           & "FornecedorNomeRua = '" + strRua + "'," _
                           & "FornecedorNumeroRua = '" + strNumero + "'," _
                           & "FornecedorCEP = '" + strCep + "'," _
                           & "FornecedorComplementoRua = '" + strComplemento + "'," _
                           & "FornecedorBairro = '" + strBairro + "'," _
                           & "FornecedorCidade = '" + strCidade + "' " _
                           & "Where FornecedorID = " + strFornecedorID, con)

                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) UpdateFornecedor() -> " + ex.ToString)
            Call GeraLog("[Erro] (exception) UpdateFornecedor(Query) -> " + strConnTemp.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    '##################################################################################################
    'Funções temporárias

    Public Function Drop_Constraint_tbEquip_OS_TEMP() As Integer
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Alter Table tbEquipamentosOS Drop Constraint PK_tbEquipamentos", con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[Erro] (exception) Drop_Constraint_tbEquip_OS_TEMP () -> UPDATE 001-----------------------------")
            Call GeraLog("[Erro] (exception) [Drop_ConstrainttbEquip_OS_TEMP] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Public Function AlterTable_EquipDefeitoReclamado_TEMP() As Integer
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("alter table tbEquipamentosOS alter column EquipamentoDefeitoReclamado varchar(200)", con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[AlterTable_EquipDefeitoReclamado_TEMP] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Public Function AlterTable_tblFornecdorContato_TEMP() As Integer
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("ALTER TABLE tblFornecdorContato ADD ContatoID [int] IDENTITY(1,1) NOT NULL", con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[AlterTable_tblFornecdorContato_TEMP] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    'AlterTable_ServicosOS_TEMP() ''servicoID'
    Public Function AlterTable_ServicosOS_TEMP() As Integer
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("ALTER TABLE ServicosOS ADD servicoID [int] IDENTITY(1,1) NOT NULL", con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[AlterTable_ServicosOS_TEMP] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    'Public Function AlterTable_tbEquipamentosOS_TEMP() As Integer
    '    Try
    '        Using con As New SqlConnection(so.StringConnection)
    '            Using com As New SqlCommand("ALTER TABLE tbEquipamentosOS ADD Descricao varchar (200) NULL", con)
    '                con.Open()
    '                com.ExecuteNonQuery()
    '            End Using
    '        End Using
    '    Catch ex As Exception
    '        Call GeraLog("[AlterTable_tbEquipamentosOS_TEMP] (Exception) -> " + ex.ToString)
    '        Return CodigoRetorno.Exception
    '    End Try

    '    Return CodigoRetorno.Sucesso
    'End Function

    Public Function DropItensOS(ByVal strID As String) As Integer
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("DELETE FROM ServicosOS WHERE servicoID = " + strID, con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[DropItensOS] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    'Retorna o nome do coontato no fornecedor a partir do ID
    Public Function SelectContatoFornecedor(ByVal strID As String, ByRef strNomeContato As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        ' Dim strDr As String

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String
            str = "SELECT * From tblFornecdorContato WHERE ContatoID = " + strID

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                strNomeContato = dr("FornecedorNomeContato").ToString
                Exit While
            End While
            conexaoAccess.Close()

        Catch ex As Exception
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    'SomaValoresPagosOSFechada
    'SomaValoresItensOS
    Public Function SomaValoresItensOS(ByVal strOS As String, ByRef dwSomaTotal As Double) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Try
            dwSomaTotal = 0.0

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "SELECT SUM (Custo * Quantidade) As Total FROM ServicosOS Where OS = '" + strOS + "'"

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                If Not IsDBNull(dr("Total".ToString)) Then
                    dwSomaTotal = CDbl(dr("Total").ToString())
                End If

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[SomaValoresItensOS] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Public Function SomaValoresPagosOSFechada(ByVal strOS As String, ByRef dwSomaTotal As Double) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Try
            dwSomaTotal = 0.0

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "SELECT SUM (ValorOS) As Total FROM MeioPagamentoOS Where MPNumeroOS = '" + strOS + "'"

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                If Not IsDBNull(dr("Total".ToString)) Then
                    dwSomaTotal = CDbl(dr("Total").ToString())
                End If

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[SomaValoresPagosOSFechada] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    'Retorna o CategoriaID da tabela CategoriaDesc (Descrição da categoria da tabela tblControleEstoque)
    'Paramêtro de entrada: Descricão da Categoria
    Public Function LeCategoriaID(ByVal strCategoriaDesc As String, ByRef iCategoriaID As Integer) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        iCategoriaID = CodigoRetorno.RegistroNaoEncontrado   'Não encontrou descrição 

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim str As String
            str = "SELECT * From CategoriaDesc Where CategoriaDescricao = '" + strCategoriaDesc + "'"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                iCategoriaID = CInt(dr("CategoriaID").ToString)
                Exit While
            End While
            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[LeCategoriaID] (exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    Public Function InsertCategoriaDesc(ByVal strCategoriaDesc As String) As Integer
        Dim strConnTemp As String = vbNullString
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into CategoriaDesc (CategoriaDescricao) values ('" + strCategoriaDesc + "')", con)
                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[InsertCategoriaDesc] (exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function
    '    DECLARE @name VARCHAR(50) -- database name  
    'DECLARE @path VARCHAR(256) -- path for backup files  
    'DECLARE @fileName VARCHAR(256) -- filename for backup  
    'DECLARE @fileDate VARCHAR(20) -- used for file name

    '-- specify database backup directory
    'SET @path = 'C:\Backup\'  

    '-- specify filename format
    'SELECT @fileDate = CONVERT(VARCHAR(20),GETDATE(),112) 

    'DECLARE db_cursor CURSOR READ_ONLY FOR  
    'SELECT name 
    'FROM master.dbo.sysdatabases 
    'WHERE name NOT IN ('master','model','msdb','tempdb')  -- exclude these datab  ases

    'OPEN db_cursor   
    'FETCH NEXT FROM db_cursor INTO @name   

    'WHILE @@FETCH_STATUS = 0   
    'BEGIN   
    '   SET @fileName = @path + @name + '_' + @fileDate + '.BAK'  
    '   BACKUP DATABASE @name TO DISK = @fileName  

    '   FETCH NEXT FROM db_cursor INTO @name   
    'END   


    'CLOSE db_cursor   
    'DEALLOCATE db_cursor

    '----- Funções temporárias ------------------------------------

    Public Function InsertIntoTblStatusOS_TEMP( _
                                         ByVal iCodStatus As Integer, _
                                         ByVal strStatusDesc As String) As Integer

        Dim strConnTemp As String = vbNullString
        Dim iRet As Integer
        Dim iCodDesc As Integer

        iRet = GetEquipStatusCod(strStatusDesc, iCodDesc)

        If iCodDesc <> -1 Then Return CodigoRetorno.Sucesso ' Se função retornar <> de '-1' é porque o novo registro já existe na tabela, e não precisa mais ser gravado 

        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into EquipamentoStatusDescricao(" _
                                            & "EquipamentoStatusCod," _
                                            & "EquipamentoStatusDescricao)" _
                                            & " Values (" _
                                            & iCodStatus.ToString + "," _
                                            & "'" + strStatusDesc + "'" _
                                            & ")", con)
                    'FornecedorRamal
                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog(strConnTemp)
            Call GeraLog("[InsertIntoTblStatusOS] (exception) " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    ' Cria Tabelas
    'Parametro de entrada: Query com o comando SQL a ser executado

    Public Function Update_DataBase(ByVal newQuery As String) As Integer

        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand(newQuery, con)
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
            'End Using
        Catch ex As Exception
            Call GeraLog("Update_Database] (Exception) -> " + ex.ToString)
            Call GeraLog("Query -> " + newQuery.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function
    '-----------------------------------------------------------------
    Public Function GravaHistorico(ByVal NumOS As String, ByVal CodIntCli As String, ByVal UserName As String, ByVal descricao As historico)

        Dim strConnTemp As String = vbNullString
        Dim iRet As Integer
        Dim iCodDesc As Integer
        Try
            Using con As New SqlConnection(so.StringConnection)
                Using com As New SqlCommand("Insert into tblHistorico(" _
                                            & "EquipamentoOS," _
                                            & "ClienteCodigoInterno," _
                                            & "User," _
                                            & "Data)," _
                                            & " Values (" _
                                            & NumOS + "," _
                                            & " Values (" _
                                            & CodIntCli + "," _
                                            & UserName + "," _
                                            & descricao + "," _
                                            & "Convert(datetime,'" + Now + "',103)," _
                                            & ")", con)
                    '"Convert(datetime,'" + dtEquipamentoDataEntrada.ToString + "',103)," _

                    'FornecedorRamal
                    strConnTemp = com.CommandText
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog(strConnTemp)
            Call GeraLog("[GravaHistorico] (exception) " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    '-----------------------------------------------------------------
    Public Class CodigoBarras

        Public Function ImprimeCode128(ByVal sDadosCode128 As String, ByRef img_CodeBar As Image, Optional ByVal iAlturaCodeBar As Integer = 25) As Integer

            img_CodeBar = Nothing

            Try

                'Dim altura As Long = 25

                Dim codigoQrCode As Zen.Barcode.CodeQrBarcodeDraw = Zen.Barcode.BarcodeDrawFactory.CodeQr

                'img_QR = codigoQrCode.Draw(sDadosQRCode, iAlturaCodeBar)

                Dim codigoBarras As Zen.Barcode.Code128BarcodeDraw = Zen.Barcode.BarcodeDrawFactory.Code128WithChecksum
                img_CodeBar = codigoBarras.Draw(sDadosCode128, iAlturaCodeBar)

            Catch ex As Exception
                Call GeraLog("[ImprimeQRCode] (exception) -> " + ex.ToString)
                Return CodigoRetorno.Exception
            End Try

            Return CodigoRetorno.Sucesso

        End Function
    End Class


    Public Function PreparaDataParaSQL(ByVal dt As String) As String
        Dim newDt As String = ""

        Dim agora As DateTime = DateTime.Now

        ' Ano com 4 dígitos (AAAA)
        Dim ano As String = agora.ToString("yyyy")

        ' Outros componentes separados
        Dim mes As String = agora.ToString("MM")
        Dim dia As String = agora.ToString("dd")
        Dim hora As String = agora.ToString("HH")
        Dim minuto As String = agora.ToString("mm")
        Dim segundo As String = agora.ToString("ss")

        'Convert(datetime,'2026-07-24 07:42:43',103)

        'newDt = ano + "-" + mes + "-" + dia + " " + hora + ":" + minuto + ":" + segundo
        newDt = dia + "-" + mes + "-" + ano

        GeraLog("[Info] PreparaDataParaSQL() -> Formato da data atual: " + dt)

        GeraLog("[Info] PreparaDataParaSQL() -> Formato da data após formatação: " + newDt)

        Return newDt

    End Function

    '

    Public Function PreencheComboEquipTipo(ByVal cmb As ComboBox) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        cmb.Items.Clear()

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        Dim str As String
        str = "SELECT DISTINCT TipoEquipamento From EquipamentoTipo"

        Try

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()
                If dr("TipoEquipamento").ToString <> "" Then cmb.Items.Add(dr("TipoEquipamento").ToString)
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) PreencheComboEquipTipo() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    Public Function PreencheComboEquipMarca(ByVal cmb As ComboBox) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        cmb.Items.Clear()

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()

        Dim strQuery As String = "SELECT DISTINCT MarcaEquipamento From EquipamentoMarca"

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQuery, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()
                If dr("MarcaEquipamento").ToString <> "" Then cmb.Items.Add(dr("MarcaEquipamento").ToString)
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) PreencheComboEquipMarca() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    Public Function PreencheComboEquipModelo(ByVal cmb As ComboBox) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        cmb.Items.Clear()

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        Dim strQuery As String = "SELECT DISTINCT ModeloEquipamento From EquipamentoModelo"

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQuery, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()
                If dr("ModeloEquipamento").ToString <> "" Then cmb.Items.Add(dr("ModeloEquipamento").ToString.Trim)
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) PreencheComboEquipModelo() -> " + ex.ToString + vbCrLf + strQuery)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


    Public Function PreencheComboStatus(ByVal cmb As ComboBox) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        cmb.Items.Clear()

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        Dim strQuery As String = "SELECT DISTINCT EquipamentoStatusDescricao From EquipamentoStatusDescricao"

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQuery, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()
                If dr("EquipamentoStatusDescricao").ToString <> "" Then cmb.Items.Add(dr("EquipamentoStatusDescricao").ToString.Trim)
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) PreencheComboStatus() -> " + ex.ToString + vbCrLf + strQuery)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function


End Module
