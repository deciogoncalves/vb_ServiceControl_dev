Imports System.Threading
Imports System.Threading.Tasks

'Imports Google
'Imports Google.Apis.Auth.OAuth2
'Imports Google.Apis.Drive.v2
'Imports Google.Apis.Drive.v2.Data
'Imports Google.Apis.Services

'Imports Google.Apis.Auth
'Imports Google.Apis.Download

Module mGoogleAPI

    'Dev Console:
    'https://console.developers.google.com/

    ''Nuget command:
    ''Install-Package Google.Apis.Drive.v2

    'Private Service As DriveService = New DriveService

    Private Sub CreateService()
        'If Not BeGreen Then
        '    Dim ClientId = "your client ID"
        '    Dim ClientSecret = "your client secret"
        '    Dim MyUserCredential As UserCredential = GoogleWebAuthorizationBroker.AuthorizeAsync(New ClientSecrets() With {.ClientId = ClientId, .ClientSecret = ClientSecret}, {DriveService.Scope.Drive}, "user", CancellationToken.None).Result
        '    Service = New DriveService(New BaseClientService.Initializer() With {.HttpClientInitializer = MyUserCredential, .ApplicationName = "Google Drive VB Dot Net"})
        'End If
    End Sub


    Private Sub UploadFile(FilePath As String)
        'Me.Cursor = Cursors.WaitCursor
        'If Service.ApplicationName <> "Google Drive VB Dot Net" Then CreateService()

        'Dim TheFile As New File()
        'TheFile.Title = "My document"
        'TheFile.Description = "A test document"
        'TheFile.MimeType = "text/plain"

        'Dim ByteArray As Byte() = System.IO.File.ReadAllBytes(FilePath)
        'Dim Stream As New System.IO.MemoryStream(ByteArray)

        'Dim UploadRequest As FilesResource.InsertMediaUpload = Service.Files.Insert(TheFile, Stream, TheFile.MimeType)

        'Me.Cursor = Cursors.Default
        'MsgBox("Upload Finished")
    End Sub

    Private Sub DownloadFile(url As String, DownloadDir As String)
        '    Me.Cursor = Cursors.WaitCursor
        '    If Service.ApplicationName <> "Google Drive VB Dot Net" Then CreateService()

        '    Dim Downloader = New MediaDownloader(Service)
        '    Downloader.ChunkSize = 256 * 1024 '256 KB

        '    ' figure out the right file type base on UploadFileName extension
        '    Dim Filename = DownloadDir & "NewDoc.txt"
        '    Using FileStream = New System.IO.FileStream(Filename, System.IO.FileMode.Create, System.IO.FileAccess.Write)
        '        Dim Progress = Downloader.DownloadAsync(url, FileStream)
        '        Threading.Thread.Sleep(1000)
        '        Do While Progress.Status = TaskStatus.Running
        '        Loop
        '        If Progress.Status = TaskStatus.RanToCompletion Then
        '            MsgBox("Downloaded!")
        '        Else
        '            MsgBox("Not Downloaded :(")
        '        End If
        '    End Using
        '    Me.Cursor = Cursors.Default
    End Sub

    'Private Function Autenticar() As Google.Apis.Auth.OAuth2.UserCredential
    'Dim Credenciais As Google.Apis.Auth.OAuth2.UserCredential

    'Using Stream = New System.IO.FileStream("client_id.json", System.IO.FileMode.Open, System.IO.FileAccess.Read)
    '    Dim DiretorioAtual = System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)
    '    Dim DiretorioCredenciais = System.IO.Path.Combine(DiretorioAtual, "credential")

    '    Credenciais = Google.Apis.Auth.OAuth2.GoogleWebAuthorizationBroker.AuthorizeAsync(
    '        Google.Apis.Auth.OAuth2.GoogleClientSecrets.Load(Stream).Secrets,
    '        New String() {Google.Apis.Drive.v3.DriveService.Scope.DriveReadonly},
    '        "user",
    '        System.Threading.CancellationToken.None,
    '        New Google.Apis.Util.Store.FileDataStore(DiretorioCredenciais, True)).Result
    'End Using

    'Return Credenciais
    'End Function

    'Private Function AbrirServico(Credenciais As Google.Apis.Auth.OAuth2.UserCredential) As Google.Apis.Drive.v3.DriveService
    '    Return New Google.Apis.Drive.v3.DriveService(New Google.Apis.Services.BaseClientService.Initializer() With {
    '        .HttpClientInitializer = Credenciais
    '    })
    'End Function

    'Private Sub ListarArquivos(Servico As Google.Apis.Drive.v3.DriveService)
    '    Dim Request = Servico.Files.List()
    '    Request.Fields = "files(id, name)"
    '    Dim Resultado = Request.Execute()
    '    Dim Arquivos = Resultado.Files

    '    If Arquivos IsNot Nothing AndAlso Arquivos.Any() Then
    '        For Each Arquivo In Arquivos
    '            Console.WriteLine(Arquivo.Name)
    '        Next
    '    End If
    'End Sub

End Module
