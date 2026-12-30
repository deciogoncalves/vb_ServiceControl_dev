Imports System
Imports System.Text
Imports System.Drawing.Printing

Imports System.IO.File
Imports System.IO.Directory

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
Imports Zen.Barcode 'http://barcoderender.codeplex.com/

Public Class frmSelPrint

    Dim pd As New PrintDocument
    Dim MAX_PAGE_COUNT As Double
    Dim PAGE_COUNT As Integer = 1 ' Contador para imprimir o número da página atual
    Dim PONTEIRO_LISTA_ATUAL As Integer = 0
    Dim TotalLinhaPagina As Integer = 27
    Dim ContItem As Integer = 1

    Private strNumOS As String
    Private bImprimeOrcamento As Boolean
    Private iImprimeOSSimplificado As Boolean
    Private iImprimeOSCompleta As Boolean
    Dim ImprimeCodeBar As Boolean

    Dim linhaatual As Integer = 0

    Structure stCliente
        Public NomeCli As String
        Public Endereco As String
        Public Equipamento As String
        Public ValorTotal As String
        Public DataAtual As String
        Public DefeitoReclamado As String
    End Structure

    Structure sDescOS
        Public Linha01 As String
        Public Linha02 As String
        Public Linha03 As String
    End Structure

    Dim DadosImpOS As stCliente
    Dim strDescOS As sDescOS

    Private Sub fmtDefReclma(ByVal strDadosRecOS)
        Try
            Dim tamStr As Integer = Len(strDadosRecOS)
            Dim x As Integer
            strDescOS.Linha01 = String.Empty
            strDescOS.Linha02 = String.Empty
            strDescOS.Linha03 = String.Empty


            For x = 1 To tamStr

                If x <= 68 Then
                    strDescOS.Linha01 += strDadosRecOS.ToString.Substring(x - 1, 1)
                End If

                If x >= 68 And x <= 155 Then
                    strDescOS.Linha02 += strDadosRecOS.ToString.Substring(x - 1, 1)
                End If

                If x >= 156 Then
                    strDescOS.Linha03 += strDadosRecOS.ToString.Substring(x - 1, 1)
                End If


            Next

        Catch ex As Exception
            Call GeraLog("[frmSelPrint.fmtDefReclma] (exception) -> " + ex.ToString)
            Call GeraLog("->" + strDadosRecOS)
        End Try

    End Sub


    Private Sub frmSelPrint_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        ImprimeCodeBar = True
        'Me.numOS = lblOS.Text
        Call GeraLog("-------------------------------------------------------------------")
        Call GeraLog("[Info] frmSelPrint_Load(" + Me.numOS + ")")
        Call GeraLog("[Info] Me.ImprimeOrcamento = " + Me.ImprimeOrcamento.ToString)
        Call GeraLog("[Info] Me.ImprimeOSCompleta = " + Me.ImprimeOSCompleta.ToString)
        Call GeraLog("-------------------------------------------------------------------")

        If Me.ImprimeOrcamento = True Then
            rbSingle.Visible = False
            rbFull.Visible = False
        End If
    End Sub

    Private Sub pPrinter_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseDown
        Call PosXY(pPrinter.Location.X + 5, pPrinter.Location.Y + 5, pPrinter)
    End Sub

    Private Sub pPrinter_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseUp
        Call PosXY(pPrinter.Location.X - 5, pPrinter.Location.Y - 5, pPrinter)

        PrintFormulario(0)

        Me.Close()
   
    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub

    Private Sub pPrinter_Click(sender As System.Object, e As System.EventArgs) Handles pPrinter.Click
        'pPrinter.Enabled = False
    End Sub

    Private Sub pClose_Click(sender As System.Object, e As System.EventArgs) Handles pClose.Click

    End Sub

    Private Sub pClose_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClose.MouseDown
        Call PosXY(pClose.Location.X + 5, pClose.Location.Y + 5, pClose)
    End Sub

    Private Sub pClose_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClose.MouseUp
        Call PosXY(pClose.Location.X - 5, pClose.Location.Y - 5, pClose)
        Me.Close()
    End Sub

    Private Sub pPrintPreview_Click(sender As System.Object, e As System.EventArgs) Handles pPrintPreview.Click
        pPrintPreview.Enabled = False
    End Sub

    Private Sub pPrintPreview_DockChanged(sender As Object, e As System.EventArgs) Handles pPrintPreview.DockChanged

    End Sub

    Private Sub pPrintPreview_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrintPreview.MouseDown
        Call PosXY(pPrintPreview.Location.X + 5, pPrintPreview.Location.Y + 5, pPrintPreview)
    End Sub

    Private Sub pPrintPreview_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrintPreview.MouseUp
        Call PosXY(pPrintPreview.Location.X - 5, pPrintPreview.Location.Y - 5, pPrintPreview)

        PrintFormulario(1)


        Me.Close()

    End Sub

    Private Sub PrintFormulario(ByVal tipoImpressao As Integer)
        ContItem = 1
        PAGE_COUNT = 1 ' Contador para imprimir o número da página atual
        PONTEIRO_LISTA_ATUAL = 0
        ' TotalLinhaPagina = 20 '47

        Dim TotalRegsTabela As Integer
        Dim impRegs As Integer

        PONTEIRO_LISTA_ATUAL = 0
        '--------------------------------------------------------
        'TEMP - Para monitorar erro de impressão
        Dim iTotalCaracter As Integer

        Call LeDadosCliente(Me.numOS) 'Lê dados do cliente 

        Call GeraLog("[Info] pPrintPreview_MouseUp() -> (" + Me.numOS + ")")

        'Total de caracteres nas variaveis preenchidas ns FC_LeDadosCliente
        iTotalCaracter = Len(Me.DadosImpOS.NomeCli) + Len(Me.DadosImpOS.Equipamento) + Len(Me.DadosImpOS.Endereco) + Len(Me.DadosImpOS.DataAtual)
        Call GeraLog("[Info] pPrintPreview_MouseUp() -> " + iTotalCaracter.ToString)

        'Se não conseguiu ler tenta mais uma vez
        If iTotalCaracter = 0 Then
            Call LeDadosCliente(Me.numOS) 'Lê dados do cliente 
            iTotalCaracter = Len(Me.DadosImpOS.NomeCli) + Len(Me.DadosImpOS.Equipamento) + Len(Me.DadosImpOS.Endereco) + Len(Me.DadosImpOS.DataAtual)
            Call GeraLog("[Info] pPrintPreview_MouseUp() -> (nova Tentativa) -> " + iTotalCaracter.ToString)
        End If

        '--------------------------------------------------------

        TotalRegsTabela = LeTotalRegistroTabela() 'Pega o total de registro da tabela para calcular o número de páginas

        Call GeraLog("TotalRegsTabela -> " + TotalRegsTabela.ToString)

        Call CriaListaOS()

        Try
            Dim iResto As Integer
            ' Calcula quantas paginas serão impress
            MAX_PAGE_COUNT = TotalRegsTabela / TotalLinhaPagina

            iResto = (MAX_PAGE_COUNT - Int(MAX_PAGE_COUNT)) * 100 ' Pega o resto para ver se é preciso imprimir mais uma página

            MAX_PAGE_COUNT = Math.Truncate(MAX_PAGE_COUNT) 'Pega o número inteiro sem arredondar

            Call GeraLog("MAX_PAGE_COUNT -> " + MAX_PAGE_COUNT.ToString)
            Call GeraLog("[Info] pPrintPreview_MouseUp() -> iResto = " + iResto.ToString)

            'Verifica se é um numero inteiro.
            If iResto > 0 Then MAX_PAGE_COUNT += 1

            If rbSingle.Checked = True Then
                Me.iImprimeOSSimplificado = True
                MAX_PAGE_COUNT = 1
            Else
                Me.iImprimeOSSimplificado = False
            End If

            Call GeraLog("[Info] pPrintPreview_MouseUp() -> MAX_PAGE_COUNT NEW = " + MAX_PAGE_COUNT.ToString)

        Catch ex As Exception
            Call GeraLog("[Info] (exception) pPrintPreview_MouseUp() -> " + ex.ToString)
        End Try

        '----------------------------------------------------
        'Dim pd1 As New Printing.PrintDocument()
        'AddHandler pd1.PrintPage, AddressOf Me.pd_PrintPage
        'pd1.Print()

        Dim pd1 As New Printing.PrintDocument()
        ' Dim id_hw As String = id.id_equipamento.ToString("0000") ' Resultado: "0000"

        ' pd1.DocumentName = id_hw + "-etiqueta_codigo_barras_" & DateTime.Now.ToString("HHmmss") & ".pdf"

        If tipoImpressao = 0 Then ' Não visualiza o preview da impressão
            Using dlg As New PrintDialog()
                dlg.Document = pd1

                If dlg.ShowDialog() = DialogResult.OK Then

                    AddHandler pd1.PrintPage, AddressOf Me.pd_PrintPage

                    pd1.Print()

                End If
            End Using


            Me.Close()

            Exit Sub
        End If

        '----------------------------------------------------




        For impRegs = 1 To 1 'MAX_PAGE_COUNT

            If impRegs > MAX_PAGE_COUNT Then Exit For

            'onverter para INCH.
            'Dim Relatorio As System.Drawing.Printing.PrintPageEventArgs
            'Relatorio.PageSettings.PaperSize.Height = 25
            'Relatorio.PageSettings.PaperSize.Width = 90

            'cria um novo documento para impressão
            Dim pd As PrintDocument = New PrintDocument()
            'relaciona o objeto pd ao procedimento rptProdutos
            AddHandler pd.PrintPage, AddressOf Me.pd_PrintPage
            'cria uma nova instância do objeto PrintPreviewDialog()
            Dim objPrintPreview = New PrintPreviewDialog()
            'define algumas propriedades do obejto
            'Dim tam As Integer = objPrintPreview.Width
            'MsgBox(tam.ToString)

            With objPrintPreview
                'indica qual o documento vai ser visualizado
                .Document = pd
                .WindowState = FormWindowState.Maximized
                .PrintPreviewControl.Zoom = 1   'maxima a visualização
                .Text = "Preview Ordem de Serviço " + Me.numOS
                .BringToFront()
                '.DialogResult = Windows.Forms.DialogResult.Yes
                'exibe a janela de visualização para o usuário
                .ShowDialog()
            End With
        Next

        pPrintPreview.Enabled = True

    End Sub

    ' Specifies what happens when the PrintPage event is raised.
    Private Sub pd_PrintPage(sender As Object, ev As PrintPageEventArgs)

        Dim strPath As String = Application.StartupPath + "\Temp\" 'Para recuperar QR-CODE
        Dim StartForm As Integer = 265 'Define onde começa a imprimir as linhas(175).
        'Dim StartForm As Integer = 320 'Define onde começa a imprimir as linhas(175).


        Dim fonteColuna As System.Drawing.Font
        Dim X1 As Integer = 0 'Variavel simples para usar em um laço for
        'Dim numLinha As Integer = 180 'Posição inicial das linhas com fonte normal
        Dim numLinha As Integer = 170 'Posição inicial das linhas com fonte normal

        Dim iRet As Integer

        'Margens:
        Dim margemEsq As Single = ev.MarginBounds.Left - 50
        Dim margemSup As Single = ev.MarginBounds.Top
        Dim margemDir As Single = ev.MarginBounds.Right
        Dim margemInf As Single = ev.MarginBounds.Bottom

        'Fonts
        Dim fonteTitulo = New Font("Tahoma", 12, FontStyle.Italic)
        Dim fonteNormal = New Font("Verdana", 9)

        fonteColuna = System.Drawing.SystemFonts.StatusFont

        'impressão do titulo das colunas
        ev.Graphics.DrawString("Item", fonteTitulo, Brushes.Blue, margemEsq - 29, StartForm + 11, New StringFormat())
        ev.Graphics.DrawString("Qtde", fonteTitulo, Brushes.Blue, margemEsq + 25, StartForm + 11, New StringFormat())
        ev.Graphics.DrawString("Descrição", fonteTitulo, Brushes.Blue, margemEsq + 80, StartForm + 11, New StringFormat())
        ev.Graphics.DrawString("Preço Unit", fonteTitulo, Brushes.Blue, margemEsq + 556, StartForm + 11, New StringFormat())
        ev.Graphics.DrawString("Preço Total", fonteTitulo, Brushes.Blue, margemEsq + 663, StartForm + 11, New StringFormat())


        ' Create image.
        'Call GeraLog(strPath + lblOS.Text)
        Dim newImageLogoCli As Image

        Try
            If so.LogoImpressao = String.Empty Then so.LogoImpressao = "Logo_Modelo_Nota.png"

            newImageLogoCli = Image.FromFile(so.LogoImpressao)
        Catch ex As Exception
            Call GeraLog("   -> " + ex.ToString)
            Call GeraLog("[frmSelPrint.pd_PrintPage] Erro carregando figura em " + so.LogoImpressao)
            MsgBox("Ocorreu um erro carregando a figura." + vbCrLf + so.LogoImpressao, MsgBoxStyle.Critical)
        End Try

        'Dim newImageQRCODE As Image = Image.FromFile(strPath + Me.numOS + ".jpg")
        Dim newImageQRCODE As Image = Nothing

        ' Se não for definido a URL do site da empresa coloca apenas o número do OS
        If so.URL <> String.Empty Then
            iRet = bd.ImprimeQRCode(so.URL, newImageQRCODE)
        Else
            iRet = bd.ImprimeQRCode(Me.numOS, newImageQRCODE)
        End If

        If iRet <> CodigoRetorno.Sucesso Then MsgBox("Ocorreu um erro gerando o QR Code", MsgBoxStyle.Critical)

        Dim width As Integer = 0 '= newImageLogoCli.Width
        Dim height As Integer = 0 ' = newImageLogoCli.Height

        Try
            width = newImageLogoCli.Width
            height = newImageLogoCli.Height
        Catch ex As Exception

        End Try

        'Redimenciona a imagem se necessário
        Call RedimensionaImagem(ev.PageSettings.Bounds.Width, height, width)

        Dim widthQR As Integer = newImageQRCODE.Width
        Dim heightQR As Integer = newImageQRCODE.Height

        ' Create coordinates for upper-left corner
        ' of image and for size of image.
        Dim x As Integer = 10
        Dim y As Integer = 10

        Try
            'Print line
            ' Create pen.
            Dim blackPen As New Pen(Color.Black, 1)
            Dim blackPen2 As New Pen(Color.Black, 2)
            Dim pb As New PictureBox

            ' pb.SizeMode = PictureBoxSizeMode.Zoom
            pb.Size = New System.Drawing.Size(width, height)

            pb.Image = newImageLogoCli

            ' Draw image to screen.
            If so.LogNivel >= 5 Then


                Call GeraLog("[Info] pd_PrintPage() -> PageBounds -> " + ev.PageBounds.ToString)
                Call GeraLog("[Info] pd_PrintPage() -> PageSettings -> " + ev.PageSettings.ToString)
                Call GeraLog("[Info] pd_PrintPage() -> width Logo Image  -> " + width.ToString)
                Call GeraLog("[Info] pd_PrintPage() -> height Logo Image -> " + height.ToString)
                Call GeraLog("[Info] pd_PrintPage() -> PageSettings.Widht -> " + ev.PageSettings.Bounds.Width.ToString)
            End If

            'ev.Graphics.DrawImage(newImageLogoCli, x, y, width - 20, height) ' Posiciona e imprime o logo do usuário
            ev.Graphics.DrawImage(pb.Image, x, y, width - 20, height) ' Posiciona e imprime o logo do usuário

            ev.Graphics.DrawImage(newImageQRCODE, 685, 150, widthQR - 60, heightQR - 60) ' Posiciona e imprime o QR-CODE
            'ev.Graphics.DrawImage(newImageQRCODE, 650, 130, widthQR - 60, heightQR - 60) ' Posiciona e imprime o QR-CODE

            '-----------------------------------------------------------------------------------------------------
            ' Create points that define line. Linha abaixo do logo do usuário
            Dim point1 As New Point(20, 145) '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            Dim point2 As New Point(810, 145) '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo
            ev.Graphics.DrawLine(blackPen2, point1, point2) ' Draw line to screen.

            ' Create points that define line. Linha acima da identificação das colunas
            Dim point3 As New Point(20, StartForm + 10) '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            Dim point4 As New Point(810, StartForm + 10) '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo
            ev.Graphics.DrawLine(blackPen, point3, point4) ' Draw line to screen.

            ' Create points that define line. Linha acima do número da Ordem de Serviço
            point3 = New Point(20, StartForm - 20) '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            point4 = New Point(680, StartForm - 20) '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo
            ev.Graphics.DrawLine(blackPen, point3, point4) ' Draw line to screen.

            ' Create points that define line. Linha rodapé
            point3 = New Point(20, StartForm + 865) '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            point4 = New Point(810, StartForm + 865) '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo
            ev.Graphics.DrawLine(blackPen, point3, point4) ' Draw line to screen.

            point1 = New Point(40, StartForm) '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            point2 = New Point(900, StartForm) '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo
            ' Draw line to screen.
            '''''''' ev.Graphics.DrawLine(blackPen2, point1, point2) 'Linha de cima da decrição da coluna
            '----------------------------------------------------------------------------------
            '-----------------------------------------------------------------------------------
            'Desenha as linhas VERTICAIS DO FORMULÁRIO
            '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo
            Dim NewPen As New Pen(Color.Blue, 2)

            'Dim altura As Integer = 970
            Dim altura As Integer = 70

            ''Desenha o primeiro retangulo
            Dim rect1 As New Rectangle(20, StartForm + 35, 50, 25) 'Coordenadas
            'ev.Graphics.DrawRectangle(blackPen, rect1) ' Draw rectangle to screen.

            ''Desenha o segundo retangulo
            Dim rect2 As New Rectangle(75, StartForm + 35, 50, 25)
            'ev.Graphics.DrawRectangle(blackPen, rect2)    ' Draw rectangle to screen.

            ''Desenha o terceiro retangulo
            Dim rect3 As New Rectangle(130, StartForm + 35, 469, 25)
            'ev.Graphics.DrawRectangle(blackPen, rect3)    ' Draw rectangle to screen.

            ''Desenha o quarto retangulo
            Dim rect4 As New Rectangle(605, StartForm + 35, 100, 25)
            'ev.Graphics.DrawRectangle(blackPen, rect4)    ' Draw rectangle to screen.

            ''Desenha o quinto retangulo
            Dim rect5 As New Rectangle(710, StartForm + 35, 100, 25)
            'ev.Graphics.DrawRectangle(blackPen, rect5)    ' Draw rectangle to screen.

            ' Desenha retangulos restantes '----------------------------------------
            Dim ContLinhas As Integer = 30 '65

            For X1 = 1 To TotalLinhaPagina '27 'Loop até terminar toral de linhas

                'Desenha o primeiro retangulo
                rect1 = New Rectangle(20, StartForm + ContLinhas, 50, 25) 'Coordenadas
                ev.Graphics.DrawRectangle(blackPen, rect1) ' Draw rectangle to screen.

                'Desenha o segundo retangulo
                rect2 = New Rectangle(75, StartForm + ContLinhas, 50, 25)
                ev.Graphics.DrawRectangle(blackPen, rect2)    ' Draw rectangle to screen.

                'Desenha o terceiro retangulo
                rect3 = New Rectangle(130, StartForm + ContLinhas, 469, 25)
                ev.Graphics.DrawRectangle(blackPen, rect3)    ' Draw rectangle to screen.

                'Desenha o quarto retangulo
                rect4 = New Rectangle(605, StartForm + ContLinhas, 100, 25)
                ev.Graphics.DrawRectangle(blackPen, rect4)    ' Draw rectangle to screen.

                'Desenha o quinto retangulo
                rect5 = New Rectangle(710, StartForm + ContLinhas, 100, 25)
                ev.Graphics.DrawRectangle(blackPen, rect5)    ' Draw rectangle to screen.

                ContLinhas += 29

            Next
            '************************************************************************
            'Desenha o retangulop para mostrar a descrição da OS
            rect1 = New Rectangle(20, StartForm + ContLinhas + 2, 579, 46) 'Coordenadas
            'ev.Graphics.DrawRectangle(blackPen, rect1) ' Draw rectangle to screen.
            ev.Graphics.FillRectangle(Brushes.WhiteSmoke, rect1) 'Preenche um retangulo

            rect1 = New Rectangle(606, StartForm + ContLinhas + 2, 205, 46) 'Coordenadas
            'ev.Graphics.DrawRectangle(blackPen, rect1) ' Draw rectangle to screen.
            ev.Graphics.FillRectangle(Brushes.WhiteSmoke, rect1) 'Preenche um retangulo

            Dim fonteDescOS = New Font("Verdana", 8.5, FontStyle.Regular)
            Dim fonteDescOSTitulo = New Font("Verdana", 8.5, FontStyle.Bold)

            'DadosImpOS.DefeitoReclamado
            ' strDescOS
            Call fmtDefReclma(DadosImpOS.DefeitoReclamado)

            ev.Graphics.DrawString("Serviço Solicitado:", fonteDescOSTitulo, Brushes.Black, margemEsq - 21, 1079, New StringFormat())
            ev.Graphics.DrawString(strDescOS.Linha01, fonteDescOS, Brushes.Black, margemEsq + 110, 1079, New StringFormat())
            ev.Graphics.DrawString(strDescOS.Linha02, fonteDescOS, Brushes.Black, margemEsq - 26, 1094, New StringFormat())
            ev.Graphics.DrawString(strDescOS.Linha03, fonteDescOS, Brushes.Black, margemEsq - 26, 1109, New StringFormat())


            '--------- Retangulos destacando os dados do Cliente --------------------
            'Desenha o campo 'Nome Cliente' 
            Dim Caneta As New Pen(Color.WhiteSmoke, 1)
            Dim fonteDadosCliente = New Font("Verdana", 10, FontStyle.Regular)

            'Desenha o terceiro retangulo
            Dim rNomeCli As New Rectangle(70, 155, 605, 25)
            ev.Graphics.DrawRectangle(Caneta, rNomeCli)    ' Draw rectangle to screen.
            ev.Graphics.FillRectangle(Brushes.WhiteSmoke, rNomeCli) 'Preenche um retangulo

            ev.Graphics.DrawString("Cliente", fonteDadosCliente, Brushes.Black, margemEsq - 30, 160, New StringFormat())
            ev.Graphics.DrawString(Me.DadosImpOS.NomeCli, fonteDadosCliente, Brushes.Black, margemEsq + 30, 160, New StringFormat())

            If so.LogNivel >= 5 Then
                Call GeraLog("[Info] pd_PrintPage() -> PrintPageEventArgsNomeCli_Len -> " + Len(Me.DadosImpOS.NomeCli).ToString)
                Call GeraLog("[Info] pd_PrintPage() -> PONTEIRO_LISTA_ATUAL-> " + PONTEIRO_LISTA_ATUAL.ToString)
            End If
            '--------
            Dim rEndCli As New Rectangle(70, 185, 605, 25)
            ev.Graphics.DrawRectangle(Caneta, rNomeCli)    ' Draw rectangle to screen.
            ev.Graphics.FillRectangle(Brushes.WhiteSmoke, rEndCli) 'Preenche um retangulo

            ev.Graphics.DrawString("End.", fonteDadosCliente, Brushes.Black, margemEsq - 30, 187, New StringFormat())

            'Se for impressão de orçamento não imprime o endereço do cliente (Alteração a pedido do Cliente)
            If Me.ImprimeOrcamento = False Then ev.Graphics.DrawString(Me.DadosImpOS.Endereco, fonteDadosCliente, Brushes.Black, margemEsq + 30, 189, New StringFormat())
            'ev.Graphics.DrawString(Me.DadosImpOS.Endereco, fonteDadosCliente, Brushes.Black, margemEsq + 30, 189, New StringFormat())
            '------
            Dim rEquipCli As New Rectangle(70, 215, 605, 25)
            ev.Graphics.DrawRectangle(Caneta, rNomeCli)    ' Draw rectangle to screen.
            ev.Graphics.FillRectangle(Brushes.WhiteSmoke, rEquipCli) 'Preenche um retangulo

            ev.Graphics.DrawString("Equip.", fonteDadosCliente, Brushes.Black, margemEsq - 30, 215, New StringFormat())
            ev.Graphics.DrawString(Me.DadosImpOS.Equipamento, fonteDadosCliente, Brushes.Black, margemEsq + 30, 218, New StringFormat())

            '----- Data e número da OS
            Dim fonteNumOS = New Font("Verdana", 15, FontStyle.Bold)
            'ev.Graphics.DrawString("Ordem de Serviço " + Me.numOS, fonteNumOS, Brushes.Red, margemEsq + 449, 245, New StringFormat())
            ev.Graphics.DrawString("Ordem de Serviço " + Me.numOS, fonteNumOS, Brushes.Red, margemEsq + 210, 245, New StringFormat())

            fonteNumOS = New Font("Verdana", 10, FontStyle.Bold)
            ev.Graphics.DrawString("Data: " + Me.DadosImpOS.DataAtual, fonteNumOS, Brushes.Black, margemEsq - 30, 252, New StringFormat())

            '--------------------------------------------------------------------------------------
            'Desenha retangulo para mostar a descrição da OS
            'Dim rDescOs As New Rectangle(70, 800, 605, 25)
            'ev.Graphics.DrawRectangle(Caneta, rNomeCli)    ' Draw rectangle to screen.
            'ev.Graphics.FillRectangle(Brushes.BlueViolet, rEndCli) 'Preenche um retangulo


            '--------------------------------------------------------------------------------------
            'Colocar em LOOP

            ' Posição inicial da primeira linha do formulário 
            Dim Separadorlinha As Integer = 33

            Dim sEquipamentoDesc As String
            Dim iSeq As Integer = 1 ' Contador sequencia do item a ser impresso
            fonteDadosCliente = New Font("Courier New", 12, FontStyle.Regular)

            'Loop até terminar o número total de páginas
            Dim dwPrecoTotal As Double
            Dim sPrecoTotal As String = String.Empty
            Dim tSpace As Integer
            Dim tspc As String = String.Empty

            Dim words() As String

            'Imprime OS Simplificada
            If Me.ImprimeOSSimplificado = True Then
                If Me.ImprimeOrcamento = False Then
                    ev.Graphics.DrawString("001", fonteDadosCliente, Brushes.Black, margemEsq - 21, StartForm + Separadorlinha, New StringFormat()) 'Sequencia
                    ev.Graphics.DrawString("001", fonteDadosCliente, Brushes.Black, margemEsq + 34, StartForm + Separadorlinha, New StringFormat()) 'Quantidade
                    ev.Graphics.DrawString("Mão de Obra", fonteDadosCliente, Brushes.Black, margemEsq + 82, StartForm + Separadorlinha, New StringFormat()) 'Preço unitário

                    'Coloca valor unitário formatado------------------------------------------------
                    tSpace = Len(Me.DadosImpOS.ValorTotal)
                    'Para centralizar
                    If tSpace < 9 Then
                        tspc = Space(9 - tSpace)
                    End If
                    ev.Graphics.DrawString(tspc + Me.DadosImpOS.ValorTotal, fonteDadosCliente, Brushes.Black, margemEsq + 558, StartForm + Separadorlinha, New StringFormat()) 'Preço unitário
                    '---------------------------------------------------------------------------------------------------------------

                    'Para centralizar
                    tSpace = Len(Me.DadosImpOS.ValorTotal)
                    If tSpace < 9 Then
                        tspc = Space(9 - tSpace)
                    End If

                    ev.Graphics.DrawString(tspc + Me.DadosImpOS.ValorTotal, fonteDadosCliente, Brushes.Black, margemEsq + 664, StartForm + Separadorlinha, New StringFormat()) 'Preço total
                End If
            End If

            If Me.ImprimeOSSimplificado = False Then
                For X1 = 1 To TotalLinhaPagina

                    'Se ultrapassar o número total de linhas que existe na lista, cancela a impressão.
                    If PONTEIRO_LISTA_ATUAL > so.info_list_Ordem_Servico.Count - 1 Then
                        Exit For
                    End If

                    ev.Graphics.DrawString(so.FormataQtde(ContItem), fonteDadosCliente, Brushes.Black, margemEsq - 21, StartForm + Separadorlinha, New StringFormat()) 'Sequencia
                    ev.Graphics.DrawString(so.FormataQtde(so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).Qtde), fonteDadosCliente, Brushes.Black, margemEsq + 34, StartForm + Separadorlinha, New StringFormat()) 'Quantidade

                    'Se o texto ultrapassar o campo permitido do formulário, trunca parte do texto.

                    If Len(so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).EquipamentoDesc) > 45 Then
                        sEquipamentoDesc = so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).EquipamentoDesc.Substring(0, 42) + "..."
                    Else
                        sEquipamentoDesc = so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).EquipamentoDesc
                    End If

                    ev.Graphics.DrawString(sEquipamentoDesc, fonteDadosCliente, Brushes.Black, margemEsq + 82, StartForm + Separadorlinha, New StringFormat()) 'Preço unitário

                    '--------------------------------------------------------------------------------------------------------------------
                    tSpace = Len(so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).PrecoUnit.ToString)
                    'Para centralizar
                    If tSpace < 9 Then
                        tspc = Space(9 - tSpace)
                    End If

                    ev.Graphics.DrawString(tspc + so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).PrecoUnit, fonteDadosCliente, Brushes.Black, margemEsq + 558, StartForm + Separadorlinha, New StringFormat()) 'Preço unitário
                    '-----------------------------------------------------------------------------------------------------------------
                    dwPrecoTotal = so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).PrecoUnit * so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).Qtde

                    sPrecoTotal = dwPrecoTotal.ToString("#,###.00")

                    'Para verificar se a formatão de valore menores que 0,99 está correta
                    words = sPrecoTotal.ToString.Split(New Char() {","})

                    If CStr(words(0)) = "" Then
                        sPrecoTotal = "0" + sPrecoTotal
                    End If
                    '---------------------------------------------------------------------------------------------------------------

                    'Para centralizar
                    tSpace = Len(sPrecoTotal)
                    If tSpace < 9 Then
                        tspc = Space(9 - tSpace)
                    End If

                    ev.Graphics.DrawString(tspc + sPrecoTotal, fonteDadosCliente, Brushes.Black, margemEsq + 664, StartForm + Separadorlinha, New StringFormat()) 'Preço total
                    '-------------------------------------------------------------------------------------------------------------------

                    ContItem += 1
                    iSeq += 1
                    Separadorlinha += 29
                    PONTEIRO_LISTA_ATUAL += 1 ' Para continuar a impressão na próxima página a partir do ponto que parou
                Next

            End If

            '-----------------------------------  IMPRIME TOTAL DA NOTA -------------------------------------------

            If Me.ImprimeOrcamento = False Then

                fonteNumOS = New Font("Verdana", 11, FontStyle.Italic)
                ev.Graphics.DrawString("Valor Total R$", fonteNumOS, Brushes.Black, margemEsq + 645, 1079, New StringFormat())

                'Para centralizar a direita
                tSpace = Len(Me.DadosImpOS.ValorTotal)

                If tSpace < 10 Then
                    tspc = Space(10 - tSpace)
                End If

                fonteNumOS = New Font("Verdana", 18, FontStyle.Bold)
                ev.Graphics.DrawString(tspc + Me.DadosImpOS.ValorTotal, fonteNumOS, Brushes.Black, margemEsq + 620, 1096, New StringFormat())

            End If
            '--------------------------------------------------------------------------------------------------------

            'Imprime o nome do arquivo no rodapé
            'ev.Graphics.DrawString("Ordem de Serviço nº " + Me.numOS + " - Página " + PAGE_COUNT.ToString + "/" + MAX_PAGE_COUNT.ToString, fonteNormal, Brushes.Gray, margemEsq, 1140, New StringFormat())
            ev.Graphics.DrawString("Os nº " + Me.numOS + " - Pág. " + PAGE_COUNT.ToString + "/" + MAX_PAGE_COUNT.ToString, fonteNormal, Brushes.Gray, margemEsq - 30, 1140, New StringFormat())

            'Imprime mensagem de aviso para retirada de produto em N dia(s)
            Try
                ev.Graphics.DrawString("- " + rINI("config.ini", "Sistema", "MsgRetirada"), fonteNormal, Brushes.Gray, margemEsq + 130, 1140, New StringFormat())
            Catch ex As Exception

            End Try

            'Copia o nome do arquivo para a memória para que o usuário não precise digitar.
            'Clipboard.SetText("Ordem de Serviço nº " + Me.numOS + " - Página " + PAGE_COUNT.ToString + "/" + MAX_PAGE_COUNT.ToString + " )")
            Clipboard.SetText(Me.numOS + " " + Me.DadosImpOS.NomeCli + " - " + Me.DadosImpOS.Equipamento)


            If PAGE_COUNT < MAX_PAGE_COUNT Then
                PAGE_COUNT += 1
                ev.HasMorePages = True
            Else
                '---------  Acabou de imprimir ---------------
                'ev.HasMorePages = True
                'newImageLogoCli = Image.FromFile("C:\Desenvolvimento\SWT-Controle de Manutenção de Computadores\ServiceControl\ServiceControl\bin\Debug\Geral\Logo_Modelo_Propaganda.jpg")
                'pb.Image = newImageLogoCli
                'ev.Graphics.DrawImage(pb.Image, x, y, width - 20, height) ' Posiciona e imprime o logo do usuário
                '---------------------------------------------
                ev.HasMorePages = False
                PONTEIRO_LISTA_ATUAL = 0
                PAGE_COUNT = 1
                ContItem = 1
            End If

            NewPen.Dispose()
            fonteDadosCliente.Dispose()
            fonteColuna.Dispose()
            fonteTitulo.Dispose()
            fonteNumOS.Dispose()

        Catch ex As Exception
            MessageBox.Show("An error occurred while printing" + ex.ToString())
            Call GeraLog("[Erro] (exception) pd_PrintPage() -> " + ex.ToString)

        End Try

    End Sub

    'Imprime direto da base de dados
    Private Function CriaListaOS() As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor

        Dim dr As SqlDataReader 'Colocar no construtor
        Try

            so.info_list_Ordem_Servico.Clear() 'Limpa a lista de Dados da Ordem de Serviços

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) CriaListaOS() ->  " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Dim strQueryAux As String = String.Empty

        Dim strQueryPrincipal = "SELECT * From ServicosOS "

        strQueryAux = "Where OS = '" + Me.numOS + "' Order By Data Desc"

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                so.info_list_Ordem_Servico.Add(New clsListaOrdemServico(".", dr("Descricao").ToString(), ".", _
                                                   dr("Custo").ToString(), _
                                                   dr("Quantidade").ToString()))
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) CriaListaOS(  -> " + ex.ToString)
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

            Dim strQueryPrincipal As String = "SELECT COUNT(OS) as TotalRegs FROM ServicosOS Where OS = '" + Me.numOS + "'"

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                If Not IsDBNull(dr("TotalRegs".ToString)) Then
                    dwSomaTotal = CDbl(dr("TotalRegs").ToString())
                    If dwSomaTotal = 0 Then dwSomaTotal = 1 'Tem que ter pelo menos um registro para imprimir
                End If

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) LeTotalRegistroTabela() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return dwSomaTotal

    End Function

    Private Function LeDadosCliente(ByVal OSnum As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim Data_hoje As DateTime = DateTime.Now
        'Dim strData As String
        'Dim QtdeLinhas As Integer

        Dim dr As SqlDataReader 'Colocar no construtor

        If OSnum = String.Empty Then Return CodigoRetorno.FaltaParametro

        Try
            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception LeDadosCliente() ->  " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Dim strQueryAux As String = String.Empty
        Dim strQueryPrincipal = "SELECT * From tbEquipamentosOS " _
                     & "INNER JOIN EquipamentoMarca ON (tbEquipamentosOS.Equip_Fabricante = EquipamentoMarca.tbl_ID) " _
                     & "INNER JOIN tbCliente ON (tbEquipamentosOS.ClienteID = tbCliente.ClienteCodigoInterno ) " _
                     & "INNER JOIN EquipamentoModelo ON (tbEquipamentosOS.Equip_Modelo =  EquipamentoModelo.tbl_ID) " _
                     & "INNER JOIN EquipamentoTipo ON (tbEquipamentosOS.Equip_Tipo = EquipamentoTipo.tbl_ID) " _
                     & "INNER JOIN EquipamentoStatusDescricao on (tbEquipamentosOS.EquipamentoStatus = EquipamentoStatusDescricao.EquipamentoStatusCod)"

        strQueryAux = "Where EquipamentoOS = '" + OSnum + "'"

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                Me.DadosImpOS.NomeCli = dr("ClienteNome").ToString()
                Me.DadosImpOS.Equipamento = dr("TipoEquipamento").ToString() + " " + dr("MarcaEquipamento").ToString() + " " + dr("ModeloEquipamento").ToString()
                Me.DadosImpOS.Endereco = dr("ClienteNomeRua").ToString() + ", " + dr("ClienteNumeroRua").ToString() + " - " + dr("ClienteNomeBairro").ToString() + " - " + dr("ClienteCidade").ToString() + " - " + dr("ClienteUF").ToString()
                Me.DadosImpOS.DataAtual = Format(Data_hoje, "dd") + "/" + Format(Data_hoje, "MM") + "/" + Format(Data_hoje, "yyyy")
                Me.DadosImpOS.DefeitoReclamado = dr("EquipamentoDefeitoReclamado").ToString


            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception LeDadosCliente() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Try
            Dim iRet As Integer
            Dim dwSoma As Double

            '-----------------------------------------------------------------
            'OBS ALTERAR PARA SE FOR OS DE ENTRADA NÃO PRECISA SOMAR VALORES
            '-----------------------------------------------------------------
            iRet = SomaValoresItensOS(Me.numOS, dwSoma)

            If iRet <> CodigoRetorno.Sucesso Then
                MsgBox("Ocorreu um erro somando os valores desta Ordem de Serviço. Tente novamente mais tarde.", MsgBoxStyle.Critical)
                Return CodigoRetorno.RegistroNaoEncontrado
            End If

            Me.DadosImpOS.ValorTotal = dwSoma.ToString("#,###.00")

        Catch ex As Exception
            Call GeraLog("[Erro] (exception LeDadosCliente() -> " + ex.ToString)
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    '-------------------------------------------------------------------------------------------------
    Public Property numOS() As String

        Get
            Return strNumOS
        End Get

        Set(ByVal NewValue As String)
            strNumOS = NewValue
        End Set
    End Property

    Public Property ImprimeOrcamento() As Boolean
        Get
            Return bImprimeOrcamento
        End Get
        Set(ByVal newValue As Boolean)
            bImprimeOrcamento = newValue
        End Set
    End Property

    Public Property ImprimeOSSimplificado() As Boolean
        Get
            Return iImprimeOSSimplificado
        End Get
        Set(ByVal newValue As Boolean)
            iImprimeOSSimplificado = newValue
        End Set
    End Property

    'iImprimeOSCompleta
    Public Property ImprimeOSCompleta() As Boolean
        Get
            Return iImprimeOSCompleta
        End Get
        Set(ByVal newValue As Boolean)
            iImprimeOSCompleta = newValue
        End Set
    End Property

    Private Function RedimensionaImagem(ByVal LarguraPaginaPx As Integer, ByRef AlturaImgPx As Integer, ByRef LarguraImgPx As Integer, Optional ByVal AlturaPadraoImgPx As Integer = 133) As Integer

        Dim DifLarguraImgPercentual As Double
        Dim NovaAltura As Double

        Try

            ' Largura da figura é maior do que a página e a altura é menor ou igual ao definido pela figura
            If LarguraPaginaPx < LarguraImgPx And AlturaPadraoImgPx >= AlturaImgPx Then

                DifLarguraImgPercentual = CalculaPercentual(LarguraImgPx, LarguraPaginaPx)
                LarguraImgPx = LarguraImgPx - (LarguraImgPx - LarguraPaginaPx)
                'Calcula a altura da imagem na mesma proporção que diminuiu a largura
                NovaAltura = CalculaPorcentagemAcrescimoDesconto(AlturaImgPx, DifLarguraImgPercentual, "-")

                AlturaImgPx = NovaAltura

            End If
        Catch ex As Exception

        End Try

        Return 0

    End Function

    Private Function CalculaPorcentagemAcrescimoDesconto(ByVal Valor As Double, ByVal Porcentagem As Double, Optional ByVal operacao As String = "+") As Double

        Dim resultado As Double
        Dim ValorCalculado As Double = 0.0


        Try
            Select Case operacao
                Case "+"

                    resultado = Valor * (Porcentagem / 100)

                    ValorCalculado = Valor + resultado

                Case "-"
                    'ValorCalculado = Valor - resultado

                    resultado = Valor * (Porcentagem / 100)

                    ValorCalculado = Valor - resultado

            End Select
        Catch ex As Exception

        End Try


        Return ValorCalculado

    End Function

    Private Function CalculaPercentual(ByVal Valor1 As Double, ByVal Valor2 As Double) As Double

        Dim ValorCalculado As Double

        Try
            If Valor1 < Valor2 Then
                ValorCalculado = Valor1 / Valor2 * 100
            End If

            If Valor2 < Valor1 Then
                ValorCalculado = Valor2 / Valor1 * 100
            End If
        Catch ex As Exception

        End Try

        ValorCalculado = 100 - ValorCalculado

        Return ValorCalculado

    End Function

    Private Sub pPrint_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs) Handles pPrint.Paint

    End Sub
End Class