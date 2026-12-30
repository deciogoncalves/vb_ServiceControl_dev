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

Imports Zen.Barcode

Public Class frmPrintEtiqIdentOS

    Dim MAX_PAGE_COUNT As Double
    Dim PAGE_COUNT As Integer = 1 ' Contador para imprimir o número da página atual
    Dim PONTEIRO_LISTA_ATUAL As Integer = 0
    Dim TotalLinhaPagina As Integer = 32 '27 '47
    Dim ContItem As Integer = 1
    Private sNumOS As String

    '--------------------------------------------------------------------------------------------------------------------

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub
    '----------------------------------------------------------------------------------------------------------------------

    '--------------------------------------------------------------------------------------------------------------------
    'Botão Fechar
    Private Sub pClose_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClose.MouseDown
        Call PosXY(pClose.Location.X + 5, pClose.Location.Y + 5, pClose)
    End Sub

    Private Sub pClose_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClose.MouseUp
        Call PosXY(pClose.Location.X - 5, pClose.Location.Y - 5, pClose)
        Me.Close()
    End Sub

    'Botao pPrintPreview
    Private Sub pPrinterPreview_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrintPreview.MouseDown
        Call PosXY(pPrintPreview.Location.X + 5, pPrintPreview.Location.Y + 5, pPrintPreview)
    End Sub

    Private Sub pPrinterPreview_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrintPreview.MouseUp
        Call PosXY(pPrintPreview.Location.X - 5, pPrintPreview.Location.Y - 5, pPrintPreview)
        ContItem = 1
        PAGE_COUNT = 1 ' Contador para imprimir o número da página atual
        PONTEIRO_LISTA_ATUAL = 0
        ' TotalLinhaPagina = 20 '47

        Dim TotalRegsTabela As Integer = 1
        Dim impRegs As Integer

        PONTEIRO_LISTA_ATUAL = 0

        'TotalRegsTabela = LeTotalRegistroTabela() 'Pega o total de registro da tabela para calcular o número de páginas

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
            Call GeraLog("[Erro] (exception) pPrinterPreview_MouseUp() -> " + ex.ToString)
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
                .BringToFront()
                '.DialogResult = Windows.Forms.DialogResult.Yes
                'exibe a janela de visualização para o usuário
                .ShowDialog()
                .BringToFront()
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
            Call GeraLog("[Erro] (exception) frmImprimeEtiquetaOS.pd_PrintPage() -> " + ex.ToString)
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
            Call GeraLog("[Erro] (exception) pd_PrintPage() -> " + ex.ToString)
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
            Call GeraLog("[Erro] (exception) CriaListaOS(1) ->  " + ex.ToString)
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
            Call GeraLog("[Erro] (exception) CriaListaOS(2) ->  " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    'Botao Printer
    Private Sub pPrinter_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseDown
        Call PosXY(pPrinter.Location.X + 5, pPrinter.Location.Y + 5, pPrinter)
    End Sub

    Private Sub pPrinter_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseUp
        Call PosXY(pPrinter.Location.X - 5, pPrinter.Location.Y - 5, pPrinter)

        ContItem = 1
        PAGE_COUNT = 1 ' Contador para imprimir o número da página atual
        PONTEIRO_LISTA_ATUAL = 0
        'TotalLinhaPagina = 27 '47

        Dim TotalRegsTabela As Integer = 1
        Dim impRegs As Integer

        'Dim linhaporpagina As Integer = 46
        Dim linhaatual As Integer = 0

        PONTEIRO_LISTA_ATUAL = 0

        ' TotalRegsTabela = LeTotalRegistroTabela() 'Pega o total de registro da tabela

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
            Call GeraLog("[Erro] (exception) frmImprimeEtiquetaOS.pPrinter_MouseUp() -> " + ex.ToString)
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




    Public Property NumOS() As String
        Get
            Return sNumOS
        End Get

        Set(ByVal NewValue As String)
            sNumOS = NewValue
        End Set
    End Property

    Private Sub pPrinter_Click(sender As System.Object, e As System.EventArgs) Handles pPrinter.Click

    End Sub

    Private Sub pPrintPreview_Click(sender As System.Object, e As System.EventArgs) Handles pPrintPreview.Click

    End Sub

    Private Sub frmPrintEtiqIdentOS_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        If Me.NumOS = "" Then MsgBox("Selecione um número de OS antes de continuar.", MsgBoxStyle.Critical)
    End Sub
End Class