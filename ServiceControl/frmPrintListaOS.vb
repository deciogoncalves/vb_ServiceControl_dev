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

Public Class frmPrintListaOS

    Dim MAX_PAGE_COUNT As Double
    Dim PAGE_COUNT As Integer = 1 ' Contador para imprimir o número da página atual
    Dim PONTEIRO_LISTA_ATUAL As Integer = 0
    Dim TotalLinhaPagina As Integer = 47

    'Dim linhaporpagina As Integer = 46
    Dim linhaatual As Integer = 0

    Private Sub pPrinter_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseDown
        Call PosXY(pPrinter.Location.X + 5, pPrinter.Location.Y + 5, pPrinter)
    End Sub

    Private Sub pPrinter_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseUp
        Call PosXY(pPrinter.Location.X - 5, pPrinter.Location.Y - 5, pPrinter)

        PAGE_COUNT = 1 ' Contador para imprimir o número da página atual
        PONTEIRO_LISTA_ATUAL = 0
       
        Dim TotalRegsTabela As Integer
        Dim impRegs As Integer

        'Dim linhaporpagina As Integer = 46
        Dim linhaatual As Integer = 0

        PONTEIRO_LISTA_ATUAL = 0

        TotalRegsTabela = LeTotalRegistroTabela() 'Pega o total de registro da tabela

        Call CriaListaOS()

        Try

            Dim iResto As Integer
            ' Calcula quantas paginas serão impress
            MAX_PAGE_COUNT = TotalRegsTabela / TotalLinhaPagina

            iResto = (MAX_PAGE_COUNT - Int(MAX_PAGE_COUNT)) * 100 ' Pega o resto para ver se é preciso imprimir mais uma página

            MAX_PAGE_COUNT = Math.Truncate(MAX_PAGE_COUNT) 'Pegar o número inteiro sem arredondar

            'Verifica se é um numero inteiro.
            If iResto > 0 Then MAX_PAGE_COUNT += 1

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) pPrinter_MouseUp() -> " + ex.ToString)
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

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub

    Private Sub pClose_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClose.MouseDown
        Call PosXY(pClose.Location.X + 5, pClose.Location.Y + 5, pClose)
    End Sub

    Private Sub pClose_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClose.MouseUp
        Call PosXY(pClose.Location.X - 5, pClose.Location.Y - 5, pClose)
        Me.Close()
    End Sub

    Private Sub pPrintPreview_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrintPreview.MouseDown
        Call PosXY(pPrintPreview.Location.X + 5, pPrintPreview.Location.Y + 5, pPrintPreview)
    End Sub

    Private Sub pPrintPreview_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrintPreview.MouseUp
        Call PosXY(pPrintPreview.Location.X - 5, pPrintPreview.Location.Y - 5, pPrintPreview)

        PAGE_COUNT = 1 ' Contador para imprimir o número da página atual
        PONTEIRO_LISTA_ATUAL = 0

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

            MAX_PAGE_COUNT = Math.Truncate(MAX_PAGE_COUNT) 'Pegar o número inteiro sem arredondar

            'Verifica se é um numero inteiro.
            If iResto > 0 Then MAX_PAGE_COUNT += 1

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) pPrintPreview_MouseUp() -> " + ex.ToString)
        End Try

        For impRegs = 1 To 1 'MAX_PAGE_COUNT
            'For impRegs = 1 To MAX_PAGE_COUNT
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
                .Text = "Lista de Ordem de Serviço"
                .BringToFront()
                '.DialogResult = Windows.Forms.DialogResult.Yes
                'exibe a janela de visualização para o usuário
                .ShowDialog()
            End With
        Next

        Me.Close()
    End Sub
    '---------------------------------------------------------------------------------------------------------------------
    ' Specifies what happens when the PrintPage event is raised.
    Private Sub pd_PrintPage(sender As Object, ev As PrintPageEventArgs)

        Dim fonteColuna As System.Drawing.Font
        Dim X1 As Integer = 0
        Dim numLinha As Integer = 180 'Posição inicial das linhas com fonte normal

        'Margens:
        Dim margemEsq As Single = ev.MarginBounds.Left - 50
        Dim margemSup As Single = ev.MarginBounds.Top
        Dim margemDir As Single = ev.MarginBounds.Right
        Dim margemInf As Single = ev.MarginBounds.Bottom

        'Fonts
        Dim fonteTitulo = New Font("Tahoma", 14)
        Dim fonteNormal = New Font("Verdana", 10)

        fonteColuna = System.Drawing.SystemFonts.StatusFont

        'impressão do titulo das colunas
        ev.Graphics.DrawString(" OS", fonteTitulo, Brushes.Red, margemEsq, 150, New StringFormat())
        ev.Graphics.DrawString("Equipamento", fonteTitulo, Brushes.Red, margemEsq + 80, 150, New StringFormat())
        ev.Graphics.DrawString("Status Atual", fonteTitulo, Brushes.Red, margemEsq + 480, 150, New StringFormat())

        ' Create image.
        Dim newImage As Image = Image.FromFile(so.LogoImpressao)

        ' Create coordinates for upper-left corner
        ' of image and for size of image.
        Dim x As Integer = 10
        Dim y As Integer = 10

        Dim width As Integer = newImage.Width
        Dim height As Integer = newImage.Height

        Try
            ' Draw image to screen.
            ev.Graphics.DrawImage(newImage, x, y, width - 20, height - 20)
            '----------------------------------------------------------------------------------
            'Print line
            ' Create pen.
            Dim blackPen As New Pen(Color.Black, 1)
            Dim blackPen2 As New Pen(Color.Black, 2)

            ' Create points that define line.
            Dim point1 As New Point(40, 150) '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            Dim point2 As New Point(800, 150) '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo

            ' Draw line to screen.
            ev.Graphics.DrawLine(blackPen, point1, point2)

            point1 = New Point(40, 175) '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            point2 = New Point(800, 175) '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo

            ' Draw line to screen.
            ev.Graphics.DrawLine(blackPen2, point1, point2) 'Linha de cima da decrição da coluna
            '----------------------------------------------------------------------------------
            'Desenha as linhas VERTICAIS DO FORMULÁRIO
            '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo
            Dim NewPen As New Pen(Color.Blue, 2)

            Dim altura As Integer = 970

            Dim rect1 As New Rectangle(40, 150, 80, altura)

            ' Draw rectangle to screen.
            ev.Graphics.DrawRectangle(blackPen, rect1)

            Dim rect2 As New Rectangle(40, 150, 480, altura)
            ' Draw rectangle to screen.
            ev.Graphics.DrawRectangle(blackPen, rect2)

            Dim rect3 As New Rectangle(40, 150, 760, altura)
            ' Draw rectangle to screen.
            ev.Graphics.DrawRectangle(blackPen, rect3)
            '----------------------------------------------------------------------------------

            'Linha de cima da decrição dos campos
            Dim blackPen3 As New Pen(Color.Gray, 1)
            point1 = New Point(40, 198) '(A, B) A= Inicio Linha a partir da margem esquerda  -  B=Inicio da Linha a partir do topo
            point2 = New Point(800, 198) '(C, D)C = Distancia da linha a partir da margem direita  -   D=Final da Linha a partir do topo
            ev.Graphics.DrawLine(blackPen3, point1, point2) '

            ' Posição inicial da primeira linha do formulário 
            Dim Separadorlinha As Integer = 219

            '***************************************************************************************************
            '***************************************************************************************************

            'Imprime todas as linhas do formulário
            For X1 = 1 To TotalLinhaPagina '46
                point1 = New Point(40, Separadorlinha)
                point2 = New Point(800, Separadorlinha)
                ev.Graphics.DrawLine(blackPen3, point1, point2) 'Linha de cima da decrição da coluna
                Separadorlinha += 20
            Next

            Dim sEquipamentoDesc As String
            Dim sStatusEqip As String

            'Loop até terminar o número total de páginas
            For X1 = 1 To TotalLinhaPagina

                'Se ultrapassar o número total de linhas que existe na lista, cancela a impressão.
                If PONTEIRO_LISTA_ATUAL > so.info_list_Ordem_Servico.Count - 1 Then
                    Exit For
                End If

                'Se o texto ultrapassar o campo permitido do formulário, trunca parte do texto.
                If Len(so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).EquipamentoDesc) > 46 Then
                    sEquipamentoDesc = so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).EquipamentoDesc.Substring(1, 44) + "..."
                Else
                    sEquipamentoDesc = so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).EquipamentoDesc
                End If

                'Se o texto ultrapassar o campo permitido do formulário, trunca parte do texto.
                If Len(so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).StatusEquip) > 34 Then
                    sStatusEqip = so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).StatusEquip.Substring(1, 31) + "..."
                Else
                    sStatusEqip = so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).StatusEquip
                End If

                'Imprime os dados que o usuário quer visualizar na impressão.
                ev.Graphics.DrawString(so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).NumOrdemServico, fonteNormal, Brushes.Black, margemEsq, numLinha, New StringFormat())
                ev.Graphics.DrawString(sEquipamentoDesc, fonteNormal, Brushes.Black, margemEsq + 80, numLinha, New StringFormat())
                ev.Graphics.DrawString(so.info_list_Ordem_Servico(PONTEIRO_LISTA_ATUAL).StatusEquip, fonteNormal, Brushes.Black, margemEsq + 480, numLinha, New StringFormat())

                PONTEIRO_LISTA_ATUAL += 1 ' Para continuar a impressão na próxima página a partir do ponto que parou

                numLinha += 20 'Para posicionar a próxima linha
            Next

            'Imprime o nome do arquivo no rodapé
            ev.Graphics.DrawString("Lista de Ordem de Serviço - Página " + PAGE_COUNT.ToString + "/" + MAX_PAGE_COUNT.ToString, fonteNormal, Brushes.Green, margemEsq, 1140, New StringFormat())

            'Copia o nome do arquivo para a memória para que o usuário não precise digitar.
            Clipboard.SetText("Lista de Ordem de Serviço - ( Total de pagina(s) " + MAX_PAGE_COUNT.ToString + " )")

            If PAGE_COUNT < MAX_PAGE_COUNT Then
                PAGE_COUNT += 1
                ev.HasMorePages = True
            Else
                ev.HasMorePages = False
                PONTEIRO_LISTA_ATUAL = 0
                PAGE_COUNT = 1
            End If

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) pd_PrintPage() -> " + ex.ToString)
            MessageBox.Show("Ocorreu um erro imprimindo a página" + ex.ToString())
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

        Dim strQueryPrincipal = "SELECT DISTINCT * From tbEquipamentosOS " _
                     & "INNER JOIN EquipamentoMarca ON (tbEquipamentosOS.Equip_Fabricante = EquipamentoMarca.tbl_ID) " _
                     & "INNER JOIN tbCliente ON (tbEquipamentosOS.ClienteID = tbCliente.ClienteCodigoInterno ) " _
                     & "INNER JOIN EquipamentoModelo ON (tbEquipamentosOS.Equip_Modelo =  EquipamentoModelo.tbl_ID) " _
                     & "INNER JOIN EquipamentoTipo ON (tbEquipamentosOS.Equip_Tipo = EquipamentoTipo.tbl_ID) " _
                     & "INNER JOIN EquipamentoStatusDescricao on (tbEquipamentosOS.EquipamentoStatus = EquipamentoStatusDescricao.EquipamentoStatusCod)"

        strQueryAux = "Where EquipamentoStatus = 1 or EquipamentoStatus = 2 Or EquipamentoStatus = 3 Or EquipamentoStatus = 4 Or EquipamentoStatus = 5 Or EquipamentoStatus = 6  Order By EquipamentoOS ASC"

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                so.info_list_Ordem_Servico.Add(New clsListaOrdemServico(dr("EquipamentoOS").ToString(), _
                                                   dr("TipoEquipamento").ToString() + " " + dr("MarcaEquipamento").ToString() + dr("ModeloEquipamento").ToString(), _
                                                   dr("EquipamentoStatusDescricao").ToString()))
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) CriaListaOS() -> " + ex.ToString)
            Call GeraLog("[Erro] (exception) CriaListaOS(strQueryPrincipal) -> : " + vbCrLf + strQueryPrincipal)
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

            Dim strQueryPrincipal As String = "SELECT DISTINCT COUNT(EquipamentoOS) as TotalRegs FROM tbEquipamentosOS " _
                                             & "Where EquipamentoStatus = 1 " _
                                             & "or EquipamentoStatus = 2 " _
                                             & "Or EquipamentoStatus = 3 " _
                                             & "Or EquipamentoStatus = 4 " _
                                             & "Or EquipamentoStatus = 5 " _
                                             & "Or EquipamentoStatus = 6"

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                If Not IsDBNull(dr("TotalRegs".ToString)) Then
                    dwSomaTotal = CDbl(dr("TotalRegs").ToString())
                End If

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[Erro] (exception) LeTotalRegistroTabela() -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return dwSomaTotal

    End Function


    Private Sub pPrinter_Click(sender As System.Object, e As System.EventArgs) Handles pPrinter.Click

    End Sub

    Private Sub pPrintPreview_Click(sender As System.Object, e As System.EventArgs) Handles pPrintPreview.Click

    End Sub

    Private Sub pClose_Click(sender As System.Object, e As System.EventArgs) Handles pClose.Click

    End Sub
End Class