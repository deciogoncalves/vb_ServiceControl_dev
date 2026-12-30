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
Imports Microsoft.VisualBasic.PowerPacks.Printing.PrintForm 'Para PrintForm

Public Class frmPrintEstoque

    Dim pd As New PrintDocument
    Dim MAX_PAGE_COUNT As Double
    Dim PAGE_COUNT As Integer = 1 ' Contador para imprimir o número da página atual
    Dim PONTEIRO_LISTA_ATUAL As Integer = 0
    Dim TotalLinhaPagina As Integer = 32 '27 '47
    Dim ContItem As Integer = 1

    Dim linhaatual As Integer = 0

    Structure stCliente
        Public NomeCli As String
        Public Endereco As String
        Public Equipamento As String
        Public ValorTotal As String
        Public DataAtual As String
    End Structure

    Dim DadosImpOS As stCliente
    '--------------------------------------------------------------------------------------------------------------------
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

        Dim TotalRegsTabela As Integer
        Dim impRegs As Integer

        'Dim linhaporpagina As Integer = 46
        Dim linhaatual As Integer = 0

        PONTEIRO_LISTA_ATUAL = 0

        TotalRegsTabela = LeTotalRegistroTabela() 'Pega o total de registro da tabela

        Call CriaListaOS()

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
    '--------------------------------------------------------------------------------------------------------------------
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

        Dim TotalRegsTabela As Integer
        Dim impRegs As Integer

        PONTEIRO_LISTA_ATUAL = 0

        TotalRegsTabela = LeTotalRegistroTabela() 'Pega o total de registro da tabela para calcular o número de páginas

        Call CriaListaOS()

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
                .Text = "Lista de Compra"
                .BringToFront()
                '.DialogResult = Windows.Forms.DialogResult.Yes
                'exibe a janela de visualização para o usuário
                .ShowDialog()
            End With
        Next

    End Sub
    '--------------------------------------------------------------------------------------------------------------------
    'Botão Fechar
    Private Sub pClose_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClose.MouseDown
        Call PosXY(pClose.Location.X + 5, pClose.Location.Y + 5, pClose)
    End Sub

    Private Sub pClose_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClose.MouseUp
        Call PosXY(pClose.Location.X - 5, pClose.Location.Y - 5, pClose)
        Me.Close()
    End Sub
    '--------------------------------------------------------------------------------------------------------------------

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub
    '----------------------------------------------------------------------------------------------------------------------

    Private Sub frmPrintEstoque_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load


    End Sub

    ' Specifies what happens when the PrintPage event is raised.
    Private Sub pd_PrintPage(sender As Object, ev As PrintPageEventArgs)

        Dim StartForm As Integer = 145 'Define onde começa a imprimir as linhas(175).
        Dim fonteColuna As System.Drawing.Font
        Dim X1 As Integer = 0 'Variavel simples para usar em um laço for
        Dim numLinha As Integer = 180 'Posição inicial das linhas com fonte normal
        Dim sEquipamentoDesc As String
        Dim tSpace As String = String.Empty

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
        ev.Graphics.DrawString("Estoque qtd", fonteTitulo, Brushes.Blue, margemEsq + 553, StartForm + 11, New StringFormat())
        ev.Graphics.DrawString("Preço Custo", fonteTitulo, Brushes.Blue, margemEsq + 663, StartForm + 11, New StringFormat())

        ' Create image.
        Dim newImage As Image = Image.FromFile(so.LogoImpressao)

        ' Create coordinates for upper-left corner
        ' of image and for size of image.
        Dim x As Integer = 10
        Dim y As Integer = 10

        Dim width As Integer = newImage.Width
        Dim height As Integer = newImage.Height

        Try
            'Print line
            ' Create pen.
            Dim blackPen As New Pen(Color.Black, 1)
            Dim blackPen2 As New Pen(Color.Black, 2)

            ' Draw image to screen.
            'ev.Graphics.DrawImage(newImage, x, y, width - 190, height - 20)
            ev.Graphics.DrawImage(newImage, x, y, width - 21, height) ' Posiciona e imprime o logo do usuário
            '-----------------------------------------------------------------------------------------------------
            ' Create points that define line. Linha abaixo do logo do usuário
            Dim point1 As New Point(20, 145) '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            Dim point2 As New Point(810, 145) '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo
            ev.Graphics.DrawLine(blackPen2, point1, point2) ' Draw line to screen.

            '' Create points that define line. Linha acima da identificação das colunas
            Dim point3 As New Point(20, StartForm + 10) '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            Dim point4 As New Point(810, StartForm + 10) '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo
            'ev.Graphics.DrawLine(blackPen, point3, point4) ' Draw line to screen.

            ' Create points that define line. Linha acima do número da Ordem de Serviço
            point3 = New Point(20, StartForm - 20) '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            point4 = New Point(810, StartForm - 20) '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo
            'ev.Graphics.DrawLine(blackPen, point3, point4) ' Draw line to screen.

            ' Create points that define line. Linha rodapé
            point3 = New Point(20, StartForm + 865) '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            point4 = New Point(810, StartForm + 865) '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo
            'ev.Graphics.DrawLine(blackPen, point3, point4) ' Draw line to screen.

            point1 = New Point(40, StartForm) '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            point2 = New Point(900, StartForm) '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo
            ' Draw line to screen.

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

            For X1 = 1 To 32 'Loop até terminar toral de linhas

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

            '-------------------------------------------------------------------
            'Desenha o campo 'Nome Cliente' 
            Dim Caneta As New Pen(Color.WhiteSmoke, 1)
            Dim fonteDadosCliente = New Font("Verdana", 11, FontStyle.Regular)

            'Desenha o terceiro retangulo
            Dim rNomeCli As New Rectangle(125, 155, 685, 25)
            'ev.Graphics.DrawRectangle(Caneta, rNomeCli)    ' Draw rectangle to screen.
            'ev.Graphics.FillRectangle(Brushes.WhiteSmoke, rNomeCli) 'Preenche um retangulo

            '--------
            Dim rEndCli As New Rectangle(125, 185, 685, 25)
            'ev.Graphics.DrawRectangle(Caneta, rNomeCli)    ' Draw rectangle to screen.
            'ev.Graphics.FillRectangle(Brushes.WhiteSmoke, rEndCli) 'Preenche um retangulo

            '------
            Dim rEquipCli As New Rectangle(125, 215, 685, 25)
            'ev.Graphics.DrawRectangle(Caneta, rNomeCli)    ' Draw rectangle to screen.
            'ev.Graphics.FillRectangle(Brushes.WhiteSmoke, rEquipCli) 'Preenche um retangulo

            '--------------------------------------------------------------------------------------
            'Colocar em LOOP

            ' Posição inicial da primeira linha do formulário 
            Dim Separadorlinha As Integer = 33
            Dim sQtdeEstoque As String
            Dim iSeq As Integer = 1 ' Contador sequencia do item a ser impresso
            fonteDadosCliente = New Font("Courier New", 12, FontStyle.Regular)
            Dim Words() As String

            'Loop até terminar o número total de páginas
            Dim dwPrecoTotal As Double
            Dim sPrecoTotal As String = String.Empty
            'Dim tSpace As Integer
            Dim tspc As String = String.Empty

            'Dim words() As String

            For X1 = 1 To TotalLinhaPagina

                'Se ultrapassar o número total de linhas que existe na lista, cancela a impressão.
                If PONTEIRO_LISTA_ATUAL > so.info_list_Ordem_Servico.Count - 1 Then
                    Exit For
                End If

                ev.Graphics.DrawString(so.FormataQtde(ContItem), fonteDadosCliente, Brushes.Black, margemEsq - 21, StartForm + Separadorlinha, New StringFormat()) 'Sequencia
                'ev.Graphics.DrawString(so.FormataQtde(so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).Qtde), fonteDadosCliente, Brushes.Black, margemEsq + 34, StartForm + Separadorlinha, New StringFormat()) 'Quantidade

                'Se o texto ultrapassar o campo permitido do formulário, trunca parte do texto.

                If Len(so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).EquipamentoDesc) > 45 Then
                    sEquipamentoDesc = so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).EquipamentoDesc.Substring(1, 42) + "..."
                Else
                    sEquipamentoDesc = so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).EquipamentoDesc
                End If

                ev.Graphics.DrawString(sEquipamentoDesc, fonteDadosCliente, Brushes.Black, margemEsq + 82, StartForm + Separadorlinha, New StringFormat()) 'Preço unitário

                '--------------------------------------------------------------------------------------------------------------------
                Try

                    sQtdeEstoque = so.FormataOS(so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).Qtde.ToString())

                    tSpace = Len(sQtdeEstoque)

                    'Para centralizar
                    If tSpace < 9 Then
                        tspc = Space(9 - tSpace)
                    End If

                    ev.Graphics.DrawString(tspc + sQtdeEstoque, fonteDadosCliente, Brushes.Black, margemEsq + 558, StartForm + Separadorlinha, New StringFormat()) 'Preço unitário

                Catch ex As Exception

                End Try
                tSpace = Len(so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).Qtde)
                '-----------------------------------------------------------------------------------------------------------------
                dwPrecoTotal = so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).PrecoUnit

                sPrecoTotal = dwPrecoTotal.ToString("#,###.00")

                'Para verificar se a formatão de valore menores que 0,99 está correta
                words = sPrecoTotal.ToString.Split(New Char() {","})

                If CStr(Words(0)) = "" Then
                    sPrecoTotal = "0" + sPrecoTotal
                End If
                ''---------------------------------------------------------------------------------------------------------------

                'Para(centralizar)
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

            '--------------------------------------------------------------------------------------------------
            'Imprime o nome do arquivo no rodapé
            ev.Graphics.DrawString("Lista de Compras " + " - Página " + PAGE_COUNT.ToString + "/" + MAX_PAGE_COUNT.ToString, fonteNormal, Brushes.Gray, margemEsq, 1140, New StringFormat())

            'Copia o nome do arquivo para a memória para que o usuário não precise digitar.
            'Clipboard.SetText("Ordem de Serviço nº " + Me.numOS + " - Página " + PAGE_COUNT.ToString + "/" + MAX_PAGE_COUNT.ToString + " )")
            Clipboard.SetText("Lista de Compra " + " " + Me.DadosImpOS.NomeCli + " - " + Me.DadosImpOS.Equipamento)

            If PAGE_COUNT < MAX_PAGE_COUNT Then
                PAGE_COUNT += 1
                ev.HasMorePages = True
            Else
                ev.HasMorePages = False
                PONTEIRO_LISTA_ATUAL = 0
                PAGE_COUNT = 1
                ContItem = 1
            End If

            NewPen.Dispose()
            fonteDadosCliente.Dispose()
            fonteColuna.Dispose()
            fonteTitulo.Dispose()
            'fonteNumOS.Dispose()

        Catch ex As Exception
            MessageBox.Show("An error occurred while printing" + ex.ToString())
            Call GeraLog("(pd_PrintPage) (Exception) An error occurred while printing " + ex.ToString)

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
            Call GeraLog("[CriaListaOS[ (Exception) ->  " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Dim strQueryAux As String = String.Empty

        Dim strQueryPrincipal = "SELECT * From tblControleEstoque "

        'Imprime somente estoque baixo.
        If ImprimeBaixoEstoque = True And ImprimeFaltanteEstoque = False Then
            strQueryAux = "Where QtdeEstoque <= QtdeEstoqueMinimo"
        End If

        'Imprime somente estoque faltante.
        If ImprimeBaixoEstoque = False And ImprimeFaltanteEstoque = True Then
            strQueryAux = "Where QtdeEstoque = 0"
        End If

        'Imprime estoque baixo e faltante.
        If ImprimeBaixoEstoque = True And ImprimeFaltanteEstoque = True Then
            strQueryAux = "Where QtdeEstoque <= QtdeEstoqueMinimo Or QtdeEstoque = QtdeEstoqueMinimo Or QtdeEstoque = 0 "
        End If

        ' Não imprime nada.
        If ImprimeBaixoEstoque = False And ImprimeFaltanteEstoque = False Then
            strQueryAux = "Where QtdeEstoque = -1 "
        End If

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                so.info_list_Ordem_Servico.Add(New clsListaOrdemServico(".", dr("DescricaoItem").ToString(), ".", _
                                                   dr("PrecoCusto").ToString(), _
                                                   dr("QtdeEstoque").ToString()))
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

    '-------------------------------------------------------------------------------------------------------------------------------
    Private bImprimeBaixoEstoque As Boolean
    Private bImprimeFaltanteEstoque As Boolean

    Public Property ImprimeBaixoEstoque() As Boolean
        Get
            Return bImprimeBaixoEstoque
        End Get

        Set(ByVal NewValue As Boolean)
            bImprimeBaixoEstoque = NewValue
        End Set
    End Property

    Public Property ImprimeFaltanteEstoque() As Boolean
        Get
            Return bImprimeFaltanteEstoque
        End Get

        Set(ByVal NewValue As Boolean)
            bImprimeFaltanteEstoque = NewValue
        End Set
    End Property

    Private Sub pClose_Click(sender As System.Object, e As System.EventArgs)

    End Sub
    Private Sub pPrinter_Click(sender As System.Object, e As System.EventArgs)

    End Sub
    Private Sub pPrintPreview_Click(sender As System.Object, e As System.EventArgs)

    End Sub

    Private Sub pPrintPreview_Click_1(sender As System.Object, e As System.EventArgs) Handles pPrintPreview.Click

    End Sub
End Class