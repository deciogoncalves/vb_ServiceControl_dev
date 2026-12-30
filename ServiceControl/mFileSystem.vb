Imports System.IO
Imports System.IO.File 'Fornece métodos estáticos para criar , copiar , mover e abrir arquivos. 
Imports System.IO.Directory 'Expõe métodos estáticos para criar , mover , enumerar diretórios e subdiretórios.

Imports System.Text 'Para Regex()
Imports System.Text.RegularExpressions 'Para Regex()
Imports Microsoft.Win32

'Para dados do HD
Imports System.Management
Imports System.Management.Instrumentation


Module mFileSystem

    ' Public info_list_logo_view As New List(Of logoView) 'Lista Global

    'Public strConn As String = "Data Source=(local)\SQLEXPRESS; Initial Catalog=dbAssistenciaTec;Integrated Security=True"

    Public Sub GeraLog(ByVal Mensagem As String, Optional ByVal Force As Boolean = False)

        Dim strPath As String = Application.StartupPath + "\Log"

        Dim dd As String = ""

        Dim newName As String = ""


        Try

            MkDir(strPath)
        Catch ex As Exception

        End Try

        strPath += "\"

        Try

            'Define um objeto do tipo StreamWriter
            Dim objWriter As New StreamWriter(strPath + "service[" & Date.Now.ToString("dd") & "].Log", True)

            objWriter.WriteLine("[" & Date.Now.ToString & "] : " & Mensagem)

            ' MsgBox(strPath + "service[" & Date.Now.ToString("dd") & "].Log")
            Try ''Verifica se existe arquivo com 30 dias arquivado, para apagar.
                dd = CStr(Date.Now.ToString("dd") + 1)

                Dim d As String = dd.ToString
                If dd < 10 Then d = "0" + d


                If dd = 32 Then dd = "01"
                Dim caminhoOrigem As String = strPath + "service[" + d + "].Log"
                Dim caminhoDestino As String = strPath + "service[" + d + "].Ant"
                newName = "service[" + d + "].Log"


                Console.WriteLine("caminhoOrigem -> " + caminhoOrigem)
                Console.WriteLine("caminhoDestino -> " + caminhoDestino)


                If File.Exists(strPath + newName) Then
                    'If File.Exists(strPath + "service[" & Date.Now.ToString("dd") + 1 + "].Log") Then
                    'dd = CStr(Date.Now.ToString("dd") + 1)
                    File.Copy(caminhoOrigem, caminhoDestino, True)

                    File.Delete(strPath + newName)
                    'GeraLog("[Info] Geralog() -> Arquivo '" + newName + "' apagado por ter mais de 30 dias"))
                    'End If
                End If
            Catch ex As Exception
                'MsgBox(ex.ToString)
            End Try


            '    ''Se existir, compacta o arquivo do dia anterior;
            ' dd = CStr(Date.Now.ToString("dd") - 1)
            ' If File.Exists(zbd.ePopDir & "\Log\ePopMonitor[" + dd + "].Log") Then
            'Call ZIP(zbd.ePopDir + "\Log\ePopMonitor[" + dd + "].Log", zbd.ePopDir & "\Log\ePopMonitor[" + dd + "].ZIP")
            'File.Delete(zbd.ePopDir & "\Log\ePopMonitor[" + dd + "].Log")
            'End If

            objWriter.Close()
            FileClose(1)

        Catch ex As Exception
            ' MsgBox(ex.ToString)
            FileClose(1)

        End Try

            '-------------------------------  Crypto ---------------------------------------

    End Sub

    '
    Public Function criptografar(ByVal strTexto As String) As String
        Dim i As Integer = 0
        Dim strTempChar As String = " "
        'Dim txtsenha As String
        Try

        For i = 1 To Len(strTexto)

            If Asc(Mid$(strTexto, i, 1)) < 128 Then
                strTempChar = Asc(Mid$(strTexto, i, 1)) + 128
            ElseIf Asc(Mid$(strTexto, i, 1)) > 128 Then
                strTempChar = Asc(Mid$(strTexto, i, 1)) - 128
            End If

            Mid$(strTexto, i, 1) = Chr(strTempChar)

        Next i

        Catch ex As Exception

        End Try


        criptografar = strTexto

    End Function

    'Valida CEP

    Public Function isValidCep(ByVal cep As String) As Boolean
        'cria o padrão regex
        Dim padraoRegex As String = "^\d{5}-\d{3}$"
        Dim verifica As New RegularExpressions.Regex(padraoRegex)
        'variavel boolean para tratar o status
        Dim valida As Boolean = False
        'verifica se o recurso foi fornecido
        If cep = "" Then
            'cep invalido
            valida = False
        Else
            'usa o método IsMatch Method para validar o regex
            valida = verifica.IsMatch(cep, 0)
        End If
        Return valida
    End Function


    Public Function CopyFile(ByVal strArquiOrigem As String, ByVal strArqDestino As String, Optional ByVal OverWriteFlag As Boolean = False) As Boolean
        ' ** Copiar um arquivo **
        My.Computer.FileSystem.CopyFile(strArquiOrigem, strArqDestino, OverWriteFlag = True)

        If Err.Number = 0 Then
            Call GeraLog("[CopyFile] -> Sucesso ao copiar o arquivo " & strArquiOrigem.ToString)
            Return False
        Else
            Call GeraLog("[CopyFile] -> Erro ao copiar o arquivo " & strArquiOrigem.ToString, True)
            Return True
        End If

    End Function

    '------------------------------------------------------------

    'Recebe o caminho e nome do arquivo "Seriasl.txt", lê a primeira linha e devolve o resultado
    Public Function GetSerialKey(ByVal pathArquivo As String) As String

        Dim linhaTexto As String = String.Empty


        Dim fi As New System.IO.FileInfo(pathArquivo)

        'cria um novo objeto StreamReader
        Dim objReader As New StreamReader(pathArquivo, System.Text.Encoding.UTF8)
        Dim i As Integer = 1

        Try

            linhaTexto = objReader.ReadLine() 'Lê uma linha 

            objReader.Close()

            FileClose(1)

        Catch ex As Exception
            Call GeraLog("[GetSerialKey] (Exception) ->  pathArquivo = " + pathArquivo)
            Return "-1"
        End Try

        Return linhaTexto

    End Function

    '--------------------------------------------------------------------------------------------------
    'Função para pegar todos arquivos de logo do cliente e guardar em uma lista
    Public Function LeArquivosLogo(ByVal strPath As String, ByRef iQtdeArquivo As Integer) As Integer

        iQtdeArquivo = 0

        Try
            For Each nomearq In Directory.GetFiles(strPath)
                iQtdeArquivo += 1
                so.info_list_logo_view.Add(New logoView(New String(nomearq)))
            Next
        Catch ex As Exception

        End Try

        Return 0

    End Function

End Module
