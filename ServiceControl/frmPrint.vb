'Imports System.Drawing.Printing
'The Report.NET library contains classes that generate precise PDF documents. It's written in C# for the .NET platform. ASP.NET can be used to create dynamic PDF-response pages.
Imports System
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports Microsoft.VisualBasic.PowerPacks.Printing.PrintForm 'Para PrintForm


Public Class frmPrint
    Dim NewPointX As Integer = 12
    Dim NewPointY As Integer = 200
    Private bImprimeOrcamento As Boolean = False
    Private iImprimeOSSimplificado As Boolean
    Private iImprimeOSCompleta As Boolean

    Private Sub frmPrint_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        Try

            Me.AutoScroll = True


            Try
                If so.LogoImpressao <> "" Then picFotoCli.Image = Image.FromFile(so.LogoImpressao)
            Catch ex As Exception

            End Try

            txtData.Text = vbCrLf + "COMPROVANTE NÃO FISCAL"

            Call ImprimeDadosNotaFiscal()

            If iImprimeOSCompleta = True Then
                Call PopTextBox()
            End If

            Timer1.Enabled = True

            'If bImprimeOrcamento = False Then

        Catch ex As Exception
            Call GeraLog("[frmPrint_Load] (exception) -> " + ex.ToString)
        End Try
    End Sub

    Private Sub PopTextBox()
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim iSeq As Integer = 1
        Dim iSomaMaoObra As Double = 0.0

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "SELECT * From ServicosOS Where OS = " + lblOS.Text

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()

                If dr("Descricao").ToString() = "Mão de Obra" Then
                    iSomaMaoObra += CDbl(dr("Custo").ToString)
                    iSeq -= 1
                Else
                    Call PopTextView( _
                        dr("Quantidade").ToString(), _
                         iSeq.ToString, _
                        dr("Descricao").ToString(), _
                        dr("Custo").ToString())

                End If

                iSeq += 1
            End While

            conexaoAccess.Close()

            If iSomaMaoObra > 0 Then
                Call PopTextView( _
                        "1", _
                        iSeq.ToString, _
                        "Mão de Obra", _
                        iSomaMaoObra.ToString)
            End If

        Catch ex As Exception
            Call GeraLog("[frmPrint.PopTextBox] (exception) " + ex.ToString)
        End Try

        Try
            Dim iRet As Integer
            Dim dwSoma As Double
            iRet = SomaValoresItensOS(lblOS.Text, dwSoma)

            If iRet <> CodigoRetorno.Sucesso Then MsgBox("Ocorreu um erro somando os valores desta Ordem de Serviço. Tente novamente mais tarde.", MsgBoxStyle.Critical) : Exit Sub

            txtTotal.Text = dwSoma.ToString("#,###.00")

        Catch ex As Exception

        End Try

    End Sub

    Private Function PopTextView(ByVal iQuantidade As Integer, ByVal strItemSeq As String, ByVal strDescricao As String, ByVal strPrecoUnitario As String) As Integer
        'Cria uma instância de um controle TextBox
        'Quantidade----------------------------------------------------------------------
        Dim strquantidade As String = so.FormataQtde(iQuantidade)
        If strItemSeq <> "" Then strItemSeq = so.FormataQtde(CInt(strItemSeq))

        'Dim strPrecoTotal As String
        Dim iTotal As Double
        Dim iPrecoUnitario As Double

        Try
            iTotal = (CDbl(iQuantidade) * CDbl(strPrecoUnitario))
        Catch ex As Exception

        End Try

        'Item Sequencia------------------------------------------------------------------
        Dim txtUnid As New TextBox()
        txtUnid.Text = " " + strItemSeq
        txtUnid.Location = New Point(12, NewPointY) 'Define a posição (X e Y) do controle
        txtUnid.BorderStyle = BorderStyle.FixedSingle
        txtUnid.Font = New Font("Microsoft Sans Serif", 12)
        txtUnid.Size = New Size(41, 26)
        txtUnid.TextAlign = HorizontalAlignment.Center
        Me.Controls.Add(txtUnid)

        'Quantidade----------------------------------------------------------------------
        Dim txtQtde As New TextBox()

        If Me.ImprimeOrcamento = False Then
            txtQtde.Text = " " + strquantidade
        Else
            txtQtde.Text = ""
        End If

        txtQtde.Location = New Point(56, NewPointY) 'Define a posição (X e Y) do controle
        txtQtde.BorderStyle = BorderStyle.FixedSingle
        txtQtde.Font = New Font("Microsoft Sans Serif", 12)
        txtQtde.Size = New Size(39, 26)
        txtQtde.TextAlign = HorizontalAlignment.Center
        Me.Controls.Add(txtQtde)

        If Me.ImprimeOrcamento = False And strItemSeq = "001" Then txtUnid01.Text = strquantidade

        'Descrição----------------------------------------------------------------------
        Dim txtDescricao As New TextBox()
        txtDescricao.Text = " " + strDescricao
        txtDescricao.Location = New Point(102, NewPointY) 'Define a posição (X e Y) do controle
        txtDescricao.BorderStyle = BorderStyle.FixedSingle
        txtDescricao.Font = New Font("Microsoft Sans Serif", 12)
        txtDescricao.Size = New Size(429, 26)
        Me.Controls.Add(txtDescricao)


        If Me.ImprimeOrcamento = False And strItemSeq = "001" Then txtD01.Text = strDescricao

        'Preço Unitario ------------------------------------------------------------------
        Dim txtPrecoUnit As New TextBox()

        If Me.ImprimeOrcamento = False Then
            iPrecoUnitario = CDbl(strPrecoUnitario)
            txtPrecoUnit.Text = " " + iPrecoUnitario.ToString '("#,###.00")  'strPrecoUnitario
            txtPrecoUnit.Text = CDbl(txtPrecoUnit.Text).ToString("#,###.00") 'Formata o valor
        Else
            txtPrecoUnit.Text = ""
            txtPrecoUnit.Text = ""
        End If

        txtPrecoUnit.Location = New Point(539, NewPointY) 'Define a posição (X e Y) do controle
        txtPrecoUnit.BorderStyle = BorderStyle.FixedSingle
        txtPrecoUnit.Font = New Font("Microsoft Sans Serif", 12)
        txtPrecoUnit.Size = New Size(112, 26)
        txtPrecoUnit.TextAlign = HorizontalAlignment.Right
        Me.Controls.Add(txtPrecoUnit)

        If Me.ImprimeOrcamento = False And strItemSeq = "001" Then txtPU01.Text = txtPrecoUnit.Text

        'Preço Total ----------------------------------------------------------------------
        Dim txtPrecoTotal As New TextBox()

        If Me.ImprimeOrcamento = False Then
            txtPrecoTotal.Text = " " + iTotal.ToString 'strPrecoTotal
            txtPrecoTotal.Text = CDbl(txtPrecoTotal.Text).ToString("#,###.00") 'Formata o valor 
        Else
            txtPrecoTotal.Text = ""
            txtPrecoTotal.Text = ""
        End If

        txtPrecoTotal.Location = New Point(658, NewPointY) 'Define a posição (X e Y) do controle
        txtPrecoTotal.BorderStyle = BorderStyle.FixedSingle
        txtPrecoTotal.Font = New Font("Microsoft Sans Serif", 12)
        txtPrecoTotal.Size = New Size(112, 26)
        txtPrecoTotal.TextAlign = HorizontalAlignment.Right
        Me.Controls.Add(txtPrecoTotal)

        If Me.ImprimeOrcamento = False And strItemSeq = "001" Then txtPT01.Text = txtPrecoTotal.Text

        '------------------------------------------------------------------------------------

        NewPointY += 30

        txtBarra001.Location = New Point(12, NewPointY + 4)
        txtBarra02.Location = New Point(541, NewPointY + 4)
        txtTotal.Location = New Point(659, NewPointY + 4)

        txtService.Location = New Point(12, NewPointY + 40)
        txtData.Location = New Point(539, NewPointY + 40)

        Return CodigoRetorno.Sucesso

    End Function

    Private Function ImprimeDadosNotaFiscal() As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim Data_hoje As DateTime = DateTime.Now
        Dim strData As String
        Dim QtdeLinhas As Integer

        Dim dr As SqlDataReader 'Colocar no construtor
        Try
            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

        Catch ex As Exception
            Call GeraLog("[frmMain](PreencheListView) Exception ->  " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try


        Dim strQueryAux As String = String.Empty

        Dim strQueryPrincipal = "SELECT * From tbEquipamentosOS " _
                     & "INNER JOIN EquipamentoMarca ON (tbEquipamentosOS.Equip_Fabricante = EquipamentoMarca.tbl_ID) " _
                     & "INNER JOIN tbCliente ON (tbEquipamentosOS.ClienteID = tbCliente.ClienteCodigoInterno ) " _
                     & "INNER JOIN EquipamentoModelo ON (tbEquipamentosOS.Equip_Modelo =  EquipamentoModelo.tbl_ID) " _
                     & "INNER JOIN EquipamentoTipo ON (tbEquipamentosOS.Equip_Tipo = EquipamentoTipo.tbl_ID) " _
                     & "INNER JOIN EquipamentoStatusDescricao on (tbEquipamentosOS.EquipamentoStatus = EquipamentoStatusDescricao.EquipamentoStatusCod)"

        strQueryAux = "Where EquipamentoOS = '" + lblOS.Text.Trim + "'"

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                txtCliente.Text = " " + dr("ClienteNome").ToString()
                txtEquipamento.Text = " " + dr("TipoEquipamento").ToString() + " " + dr("MarcaEquipamento").ToString() + " " + dr("ModeloEquipamento").ToString()
                txtEnd.Text = dr("ClienteNomeRua").ToString() + ", " + dr("ClienteNumeroRua").ToString() + " - " + dr("ClienteNomeBairro").ToString() + " - " + dr("ClienteCidade").ToString() + " - " + dr("ClienteUF").ToString()

                strData = Format(Data_hoje, "dd") + "/" + Format(Data_hoje, "MM") + "/" + Format(Data_hoje, "yyyy")
                lblData.Text = strData
                lblMsG.Visible = False

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[ImprimeDadosNotaFiscal] (Exception 01) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Try
            Dim iRet As Integer
            Dim dwSoma As Double

            '-----------------------------------------------------------------
            'OBS ALTERAR PARA SE FOR OS DE ENTRADA NÃO PRECISA SOMAR VALORES
            '-----------------------------------------------------------------
            iRet = SomaValoresItensOS(lblOS.Text, dwSoma)

            If iRet <> CodigoRetorno.Sucesso Then MsgBox("Ocorreu um erro somando os valores desta Ordem de Serviço. Tente novamente mais tarde.", MsgBoxStyle.Critical) : Exit Function

            txtTotal.Text = dwSoma.ToString("#,###.00")
            'txtPT01.Text = txtTotal.Text
            'txtPU01.Text = txtTotal.Text

            txtQtde01.Text = "001"
            txtUnid01.Text = "001"

            txtPT01.Text = txtTotal.Text
            txtPU01.Text = txtPT01.Text

        Catch ex As Exception
            Call GeraLog("[ImprimeDadosNotaFiscal] (Exception 02) -> " + ex.ToString)
        End Try

        If Me.ImprimeOrcamento = True Then
            txtQtde01.Text = ""
            txtUnid01.Text = ""
            txtBarra02.Text = ""

            'If txtD01.Text.Trim = "Orçamento" Then
            txtPT01.Text = ""
            txtPU01.Text = ""
            'txtService.Text = "O equipamento " + txtEquipamento.Text.Trim + " deu entrada neste estabelecimento em " + lblData.Text.Trim + " e está aguardando orçamento."

            txtTotal.Text = ""
            'txtD01.Text = " Orçamento"
            txtD01.Text = ""

            '------ Imprime algumas linhas--------

            For QtdeLinhas = 1 To 8
                Call PopTextView(0, "", "", "")
            Next
        End If

        ''''''''''''''''''  If Me.ImprimeOrcamento = True Then Call PopTextBox()

        Return CodigoRetorno.Sucesso

    End Function

    Private Sub Timer1_Tick(sender As System.Object, e As System.EventArgs) Handles Timer1.Tick

        Timer1.Enabled = False

        Clipboard.SetText(CStr(CInt(lblOS.Text.Trim)) + " " + txtCliente.Text.Trim + " - " + txtEquipamento.Text.Trim)

        PrintForm1.PrinterSettings.PrintFileName = "c:\teste"

        PrintForm1.PrinterSettings.DefaultPageSettings.Margins = New System.Drawing.Printing.Margins(10, 10, 10, 10)

        Dim pkCustomSize1 As New System.Drawing.Printing.PaperSize("A4", 850, 1100)

        'paper size required is 8 inches width & 6 inches height 
        PrintForm1.PrinterSettings.DefaultPageSettings.PaperSize = pkCustomSize1

        PrintForm1.PrinterSettings.DefaultPageSettings.PrinterResolution.Kind = Printing.PrinterResolutionKind.High

        Try
            'PrintForm1.PrintFileName = "teste.pdf"
            PrintForm1.Print()

            ' pPrint.Visible = True

        Catch ex As Exception
            'pPrint.Visible = True
            Call GeraLog("[Timer1_Tick] (exception) -> " + ex.ToString)
        End Try

        Me.Close()

    End Sub

    Private Function ImprimeOSFull() As Integer
        Return CodigoRetorno.Sucesso
    End Function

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

    Private Sub pPrinter_Click(sender As System.Object, e As System.EventArgs)

    End Sub

End Class