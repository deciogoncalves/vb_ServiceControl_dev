'See more at: http://www.maestrodotnet.com.br/?p=408#sthash.2EhTEADn.dpuf
Imports System.Security.Cryptography

Module mHashX
    Private TemporaryKey = "DGSOFTWARE"


    Public Function ValidaLicencaSoftware(ByVal strSerialHD As String, strSerialKey As String) As Boolean
        Dim strHash As String = String.Empty
        'Concatena a chave pública (Serial do HD) com a chave privada.

        Try

            strHash = GeraMD5(strSerialHD + TemporaryKey) 'Pega o MD5 do Serial do HD e verifica se é igual ao MD5 da licença fornecida para o cliente. 

            'Compara igualdade do Hash calculado com o Hash informado
            If strHash.ToString = strSerialKey Then 'Serial do HD = Chave de licença fornecida para o usuário?
                'zbd.UserLogged = True
                'zbd.MobileSerial = strHash.ToString
                Return True 'Match
            Else
                'zbd.UserLogged = False
                'Not Match
            End If

        Catch ex As Exception
            Call GeraLog("[ValidaLicencaSoftware] (Exception) -> " + ex.ToString)
        End Try

        Return False
    End Function


    Private Function GeraMD5(ByVal texto As String) As String
        'Cria a instância do Provider MD5
        Dim provider As New MD5CryptoServiceProvider
        Dim bytHash() As Byte
        Dim hash As String = String.Empty

        Try

            'Gera o Hash
            bytHash = provider.ComputeHash(System.Text.Encoding.UTF8.GetBytes(texto))
            provider.Clear()
            'Converção de Bit para String e remove o caracter "-" (se existir)
            hash = BitConverter.ToString(bytHash).Replace("-", String.Empty)
        Catch ex As Exception
            Call GeraLog("[GeraMD5] (Exception) -> " + ex.ToString)
        End Try

        Return hash

    End Function

    'Lê o arquivo que contém a chave de licença
    Public Function ReadKey(ByVal strFileName As String) As String

        Dim fluxoTexto As IO.StreamReader
        Dim linhaTexto As String = String.Empty
        Try

            If IO.File.Exists(strFileName) Then

                fluxoTexto = New IO.StreamReader(strFileName)

                linhaTexto = fluxoTexto.ReadLine

                fluxoTexto.Close()
            End If

            Call GeraLog("[ReadKey] Path\Info => " + strFileName + "\" + linhaTexto)

        Catch ex As Exception
            Call GeraLog("[ReadKey] (Exception) -> " + ex.ToString)
        End Try

        Return linhaTexto

    End Function

    ''Salva o serial do Coletor de dados para gerar a senha futuramente.
    'Public Sub SaveKey(ByVal strKey As String)

    '    Dim strData As String = String.Empty

    '    Try
    '        System.IO.Directory.CreateDirectory(GetLocalAppPath() + "ColetorID")
    '    Catch ex As Exception
    '    End Try

    '    Try

    '        'Define um objeto do tipo StreamWriter
    '        Dim objWriter As New StreamWriter(GetLocalAppPath() + "ColetorID\ColetorID.txt", False)
    '        strData = GeraChavePrivadaI()
    '        'objWriter.WriteLine(strKey.ToString.Trim + "-" + strData)
    '        objWriter.WriteLine(strKey.ToString.Trim)
    '        objWriter.Close()

    '    Catch ex As Exception
    '        Call GeraLog("[SaveKey] (Exception) -> " + ex.ToString)
    '    End Try

    'End Sub

    ''Gera uma chave a partir da data da primeira utilização do software
    'Public Function GeraChavePrivadaI() As String

    '    Dim strTemp As String = String.Empty

    '    Try
    '        Return Date.Now.Day.ToString + Date.Now.Month.ToString + Date.Now.Year.ToString + Date.Now.Minute.ToString + Date.Now.Second.ToString + Date.Now.Millisecond.ToString
    '    Catch ex As Exception
    '        Return String.Empty
    '    End Try

    'End Function


End Module
