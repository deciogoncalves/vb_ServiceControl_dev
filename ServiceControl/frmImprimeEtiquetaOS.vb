Imports System
Imports System.Text
Imports System.Drawing.Printing

'Imports System.Drawing.Printing
'The Report.NET library contains classes that generate precise PDF documents. It's written in C# for the .NET platform. ASP.NET can be used to create dynamic PDF-response pages.
#Region "Importado Para Ej,PrintForm"
Imports System.Windows.Forms
Imports System.Drawing
#End Region

'Imports System
Imports System.Data.SqlClient
Imports System.Data.OleDb
'Imports Microsoft.VisualBasic.PowerPacks.Printing.PrintForm 'Para PrintForm

'http://www.macoratti.net/vbn_prn2.htm
'Imports Root.Reports

Public Class frmImprimeEtiquetaOS

    Dim pd As New PrintDocument
    Dim MAX_PAGE_COUNT As Double
    Dim PAGE_COUNT As Integer = 1 ' Contador para imprimir o número da página atual
    Dim PONTEIRO_LISTA_ATUAL As Integer = 0
    Dim TotalLinhaPagina As Integer = 32 '27 '47
    Dim ContItem As Integer = 1

    Dim linhaatual As Integer = 0


    Private Sub btViewPDF_Click(sender As System.Object, e As System.EventArgs) Handles btViewPDF.Click

        ContItem = 1
        PAGE_COUNT = 1 ' Contador para imprimir o número da página atual
        PONTEIRO_LISTA_ATUAL = 0
        ' TotalLinhaPagina = 20 '47

        Dim TotalRegsTabela As Integer
        Dim impRegs As Integer

        PONTEIRO_LISTA_ATUAL = 0

        TotalRegsTabela = LeTotalRegistroTabela() 'Pega o total de registro da tabela para calcular o número de páginas

        Call CriaListaOS(Me.NumOS)

        Try
            Dim iResto As Integer
            ' Calcula quantas paginas serão impress
            MAX_PAGE_COUNT = TotalRegsTabela / TotalLinhaPagina

            iResto = (MAX_PAGE_COUNT - Int(MAX_PAGE_COUNT)) * 100 ' Pega o resto para ver se é preciso imprimir mais uma página

            'Math.Truncate(d * 100) / 100;
            MAX_PAGE_COUNT = Math.Truncate(MAX_PAGE_COUNT)

            'Verifica se é um numero inteiro.
            If iResto > 0 Then MAX_PAGE_COUNT += 1

        Catch ex As Exception
            Call GeraLog(" (exception) " + ex.ToString)
        End Try

        For impRegs = 1 To 1 'MAX_PAGE_COUNT

            If impRegs > MAX_PAGE_COUNT Then Exit For

            'cria um novo documento para impressão
            Dim pd As PrintDocument = New PrintDocument()
            'relaciona o objeto pd ao procedimento rptProdutos
            AddHandler pd.PrintPage, AddressOf Me.pd_PrintPage
            'cria uma nova instância do objeto PrintPreviewDialog()
            Dim objPrintPreview = New PrintPreviewDialog()
            'define algumas propriedades do obejto
            With objPrintPreview
                'indica qual o documento vai ser visualizado
                .Document = pd
                .WindowState = FormWindowState.Maximized
                .PrintPreviewControl.Zoom = 1   'maxima a visualização
                .Text = "Impressão de etiqueta de identificação de OS"
                '.DialogResult = Windows.Forms.DialogResult.Yes
                'exibe a janela de visualização para o usuário
                .ShowDialog()
            End With
        Next
    End Sub

    ' Specifies what happens when the PrintPage event is raised.
    Private Sub pd_PrintPage(sender As Object, ev As PrintPageEventArgs)

        Dim StartForm As Integer = 145 'Define onde começa a imprimir as linhas(175).
        Dim X1 As Integer = 0 'Variavel simples para usar em um laço for
        Dim numLinha As Integer = 180 'Posição inicial das linhas com fonte normal
        Dim tSpace As String = String.Empty

        'Margens:
        Dim margemEsq As Single = ev.MarginBounds.Left - 50
        Dim margemSup As Single = ev.MarginBounds.Top
        Dim margemDir As Single = ev.MarginBounds.Right
        Dim margemInf As Single = ev.MarginBounds.Bottom

        'Fonts
        Dim fonteTitulo = New Font("Tahoma", 16, FontStyle.Bold)
        Dim fonteNormal = New Font("Verdana", 9)


        ' Create image.
        ' Dim newImage As Image = Image.FromFile(so.LogoImpressao)

        ' Create coordinates for upper-left corner
        ' of image and for size of image.
        Dim x As Integer = 10
        Dim y As Integer = 10

        Dim blackPen As New Pen(Color.Black, 1)
        Dim blackPen2 As New Pen(Color.Black, 2)

        ''Desenha o primeiro retangulo
        Dim rect1 As New Rectangle(40, 35, 250, 110) 'Coordenadas
        'ev.Graphics.DrawRectangle(blackPen, rect1) ' Draw rectangle to screen.

        ''Desenha o segundo retangulo
        Dim rect2 As New Rectangle(75, StartForm + 35, 50, 25)
        'ev.Graphics.DrawRectangle(blackPen, rect2)    ' Draw rectangle to screen.

        ''Desenha o terceiro retangulo
        Dim rect3 As New Rectangle(130, StartForm + 35, 469, 25)
        ' ev.Graphics.DrawRectangle(blackPen, rect3)    ' Draw rectangle to screen.

        'Dim strPath As String = Application.StartupPath + "\Temp\" 'Para recuperar QR-CODE
        Dim sDadosQRCode As String = String.Empty
        Dim img As Image = Nothing
        Dim iRet As Integer

        Try
            sDadosQRCode = so.info_list_Ordem_Servico(0).NumOrdemServico + vbCrLf
            sDadosQRCode += so.info_list_Ordem_Servico(0).EquipamentoDesc + vbCrLf
            sDadosQRCode += so.info_list_Ordem_Servico(0).StatusEquip
        Catch ex As Exception
            Call GeraLog("[frmImprimeEtiquetaOS] (exception) -> " + ex.ToString)
        End Try

        iRet = bd.ImprimeQRCode(sDadosQRCode, img)

        Dim newImageQRCODE As Image = img

        Dim widthQR As Integer = newImageQRCODE.Width
        Dim heightQR As Integer = newImageQRCODE.Height

        ' Create coordinates for upper-left corner
        ' of image and for size of image.

        Try

            Dim Col As Integer = 34
            For X1 = 1 To 3

                rect1 = New Rectangle(Col - 4, 35, 250, 110) 'Coordenadas
                ev.Graphics.DrawRectangle(blackPen, rect1) ' Draw rectangle to screen.

                ' Draw image to screen.
                ev.Graphics.DrawImage(newImageQRCODE, Col, 40, widthQR - 80, heightQR - 80) ' Posiciona e imprime o QR-CODE

                ev.Graphics.DrawString("OS " + Me.NumOS, fonteTitulo, Brushes.Black, margemEsq + (Col + 57), 74, New StringFormat())
                Col += 260

            Next

            'Copia o nome do arquivo para a memória para que o usuário não precise digitar.
            Clipboard.SetText("Etiqueta de Identificacao de OS - " + Me.NumOS)

            fonteTitulo.Dispose()

        Catch ex As Exception
            MessageBox.Show("An error occurred while printing" + ex.ToString())
            Call GeraLog("(pd_PrintPage) (Exception) An error occurred while printing " + ex.ToString)
        End Try

    End Sub

    'Imprime direto da base de dados
    Private Function CriaListaOS(ByVal sNumOS As String) As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor

        Dim dr As SqlDataReader 'Colocar no construtor
        Try

            so.info_list_Ordem_Servico.Clear() 'Limpa a lista de Dados da Ordem de Serviços

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

        Catch ex As Exception
            Call GeraLog("[CriaListaOS[ (Exception) ->  " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Dim strQueryAux As String = String.Empty

        Dim strQueryPrincipal = "SELECT * From tbEquipamentosOS " _
                     & "INNER JOIN EquipamentoMarca ON (tbEquipamentosOS.Equip_Fabricante = EquipamentoMarca.tbl_ID) " _
                     & "INNER JOIN tbCliente ON (tbEquipamentosOS.ClienteID = tbCliente.ClienteCodigoInterno ) " _
                     & "INNER JOIN EquipamentoModelo ON (tbEquipamentosOS.Equip_Modelo =  EquipamentoModelo.tbl_ID) " _
                     & "INNER JOIN EquipamentoTipo ON (tbEquipamentosOS.Equip_Tipo = EquipamentoTipo.tbl_ID) " _
                     & "INNER JOIN EquipamentoStatusDescricao on (tbEquipamentosOS.EquipamentoStatus = EquipamentoStatusDescricao.EquipamentoStatusCod)"

        strQueryAux = "Where EquipamentoOS = '" + sNumOS + "'"
        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                so.info_list_Ordem_Servico.Add(New clsListaOrdemServico(sNumOS, dr("ClienteNome").ToString(), dr("ClienteCelular").ToString(), _
                                                   dr("ClienteTelefoneFixo").ToString(), _
                                                   0))
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[CriaListaOS] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Private Function LeTotalRegistroTabela() As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim dwSomaTotal As Integer

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            'SELECT * From ServicosOS Where OS = 

            Dim strQueryPrincipal As String = "SELECT COUNT(OS) as TotalRegs FROM tblControleEstoque Where QtdeEstoque < QtdeEstoqueMinimo  Or QtdeEstoque =  QtdeEstoqueMinimo  Or  QtdeEstoque =0"

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                If Not IsDBNull(dr("TotalRegs".ToString)) Then
                    dwSomaTotal = CDbl(dr("TotalRegs").ToString())
                End If

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[LeTotalRegistroTabela] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return dwSomaTotal

    End Function

    Private Sub btPrint_Click(sender As System.Object, e As System.EventArgs) Handles btPrint.Click

        ContItem = 1
        PAGE_COUNT = 1 ' Contador para imprimir o número da página atual
        PONTEIRO_LISTA_ATUAL = 0
        'TotalLinhaPagina = 27 '47

        Dim TotalRegsTabela As Integer
        Dim impRegs As Integer

        'Dim linhaporpagina As Integer = 46
        Dim linhaatual As Integer = 0

        PONTEIRO_LISTA_ATUAL = 0

        TotalRegsTabela = LeTotalRegistroTabela() 'Pega o total de registro da tabela

        Call CriaListaOS(Me.NumOS)

        Try
            Dim iResto As Double
            ' Calcula quantas paginas serão impress
            MAX_PAGE_COUNT = TotalRegsTabela / TotalLinhaPagina

            Dim words As String() = MAX_PAGE_COUNT.ToString.Split(New Char() {","})
            MAX_PAGE_COUNT = CInt(words(0))

            iResto = CInt(words(1))

            'Verifica se é um numero inteiro.
            If iResto > 0 Then MAX_PAGE_COUNT += 1
        Catch ex As Exception
            Call GeraLog("[frmImprimeEtiquetaOS] (exception) " + ex.ToString)
        End Try

        For impRegs = 1 To 1 'MAX_PAGE_COUNT

            If impRegs > MAX_PAGE_COUNT Then Exit For

            'cria um novo documento para impressão
            Dim pd As PrintDocument = New PrintDocument()
            'relaciona o objeto pd ao procedimento rptProdutos
            AddHandler pd.PrintPage, AddressOf Me.pd_PrintPage

            pd.Print()
        Next

    End Sub

    Private sNumOS As String


    Public Property NumOS() As String
        Get
            Return sNumOS
        End Get

        Set(ByVal NewValue As String)
            sNumOS = NewValue
        End Set
    End Property


    Private Sub frmImprimeEtiquetaOS_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        If Me.NumOS = "" Then MsgBox("Não foi indicado o número da OS. Impossível continuar", MsgBoxStyle.Critical)
    End Sub
End Class