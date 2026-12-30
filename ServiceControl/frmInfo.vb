Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports ServiceControl.ClsProperties

Public Class frmInfo

    Private Function PreencheCamposOS()
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor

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

        strQueryAux = "Where EquipamentoOS = '" + txtOS.Text + "'"


        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                ' Dados do equipamento

                If Not IsDBNull(dr("NotaFiscalNumero".ToString)) Then txtNotaFiscal.Text = dr("NotaFiscalNumero").ToString()
                If Not IsDBNull(dr("EquipamentoStatusDescricao".ToString)) Then txtStatusAtual.Text = dr("EquipamentoStatusDescricao").ToString()
                If Not IsDBNull(dr("TipoEquipamento".ToString)) Then txtTipoEquip.Text = dr("TipoEquipamento").ToString()
                If Not IsDBNull(dr("ModeloEquipamento".ToString)) Then txtModeloEquip.Text = dr("ModeloEquipamento").ToString()
                If Not IsDBNull(dr("MarcaEquipamento".ToString)) Then txtFabricante.Text = dr("MarcaEquipamento").ToString()
                If Not IsDBNull(dr("EquipamentoDefeitoReclamado".ToString)) Then txtDefeitoReclamado.Text = dr("EquipamentoDefeitoReclamado").ToString()
                If Not IsDBNull(dr("OSFinalizadaPor".ToString)) Then txtTecnico.Text = dr("OSFinalizadaPor").ToString()
                If Not IsDBNull(dr("Equip_NumeroSerie".ToString)) Then txtNumSerie.Text = dr("Equip_NumeroSerie").ToString()
                If Not IsDBNull(dr("Descricao".ToString)) Then txtObs.Text = dr("Descricao").ToString()

                If Not IsDBNull(dr("EquipamentoDataEntrada".ToString)) Then txtDataEntrada.Text = FormatDateTime(CDate(dr("EquipamentoDataEntrada").ToString), DateFormat.ShortDate)
                If Not IsDBNull(dr("EquipamentoDataSaida".ToString)) Then txtDataSaida.Text = FormatDateTime(CDate(dr("EquipamentoDataSaida").ToString), DateFormat.ShortDate) 'dr("EquipamentoDataSaida").ToString()

                ' Dados dos valores do serviço
                'txtValMaoObra.Text = dr("").ToString()
                'txtValPecas.Text = dr("").ToString()
                If Not IsDBNull(dr("EquipamentoDiasGarantia".ToString)) Then txtTempoGarantia.Text = dr("EquipamentoDiasGarantia").ToString()
                'txtTmoGarRest.Text = dr("").ToString()

                ' Dados do cliente
                If Not IsDBNull(dr("ClienteID".ToString)) Then txtCodIntCli.Text = dr("ClienteID").ToString()
                If Not IsDBNull(dr("ClienteNome".ToString)) Then txtCliNome.Text = dr("ClienteNome").ToString()
                If Not IsDBNull(dr("ClienteContato".ToString)) Then txtContato.Text = dr("ClienteContato").ToString()
                If Not IsDBNull(dr("ClienteTelefoneFixo".ToString)) Then txtTelFixo.Text = dr("ClienteTelefoneFixo").ToString()
                If Not IsDBNull(dr("ClienteEmail".ToString)) Then txtMail.Text = dr("ClienteEmail").ToString()
                If Not IsDBNull(dr("ClienteCelular".ToString)) Then txtCel.Text = dr("ClienteCelular").ToString()
                If Not IsDBNull(dr("ClienteOperadora".ToString)) Then txtOperadora.Text = dr("ClienteOperadora").ToString()
                If Not IsDBNull(dr("ClienteNomeRua".ToString)) Then txtRua.Text = dr("ClienteNomeRua").ToString()
                If Not IsDBNull(dr("ClienteNumeroRua".ToString)) Then txtNumero.Text = dr("ClienteNumeroRua").ToString()
                If Not IsDBNull(dr("ClienteComplementoRua".ToString)) Then txtComplemento.Text = dr("ClienteComplementoRua").ToString()
                If Not IsDBNull(dr("ClienteNomeBairro".ToString)) Then txtBairro.Text = dr("ClienteNomeBairro").ToString()
                If Not IsDBNull(dr("ClienteCidade".ToString)) Then txtCidade.Text = dr("ClienteCidade").ToString()
                If Not IsDBNull(dr("ClienteUF".ToString)) Then txtUF.Text = dr("ClienteUF").ToString()
                If Not IsDBNull(dr("ClienteCEP".ToString)) Then txtCep.Text = dr("ClienteCEP").ToString()

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[frmInfo.PreencheCamposOS] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Private Sub frmInfo_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Enter Or e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub frmInfo_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        Call PreencheCamposOS()
        Call CalculaValorSeVicos(txtOS.Text, False)
        Call CalculaValorSeVicos(txtOS.Text, True)
    End Sub

    Private Function CalculaValorSeVicos(ByVal strOS As String, ByVal CalculaMaoObra As Boolean) As Integer
        'SELECT SUM(Custo * Quantidade) As Total FROM ServicosOS Where SUBSTRING(CodigoEAN, 1, 3)  = 'MO#' And OS = 1006
        'SELECT SUM(Custo * Quantidade) As Total FROM ServicosOS Where SUBSTRING(CodigoEAN, 1, 3)  <> 'MO#' And OS = 1006

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor

        Dim dr As SqlDataReader 'Colocar no construtor
        Try
            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

        Catch ex As Exception
            Call GeraLog("[frmMain](PreencheListView) Exception ->  " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Dim strQueryAux As String = String.Empty

        Dim strQueryPrincipal = "SELECT SUM(Custo * Quantidade) As Total FROM ServicosOS "

        If CalculaMaoObra = True Then
            strQueryAux = "Where SUBSTRING(CodigoEAN, 1, 3)  = 'MO#' And OS = '" + strOS + "'"
        Else
            strQueryAux = "Where SUBSTRING(CodigoEAN, 1, 3)  <> 'MO#' And OS = '" + strOS + "'"
        End If

        Try

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal + strQueryAux, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                ' Dados do equipamento

                If CalculaMaoObra = True Then If Not IsDBNull(dr("Total".ToString)) Then txtValMaoObra.Text = dr("Total").ToString()
                If CalculaMaoObra = False Then If Not IsDBNull(dr("Total".ToString)) Then txtValPecas.Text = dr("Total").ToString()


            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[frmInfo.CalculaValorSeVicos] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Private Sub pInfo_Click(sender As System.Object, e As System.EventArgs) Handles pInfo.Click

    End Sub

    Private Sub pInfo_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pInfo.MouseDown
        Call PosXY(pInfo.Location.X + 5, pInfo.Location.Y + 5, pInfo)
    End Sub

    Private Sub pInfo_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pInfo.MouseUp
        Call PosXY(pInfo.Location.X - 5, pInfo.Location.Y - 5, pInfo)

        Dim frm As New frmInfoServicosOS
        frm.OSNumero = txtOS.Text
        frm.ShowDialog()
        frm = Nothing
    End Sub

    Private Sub pPrinter_Click(sender As System.Object, e As System.EventArgs) Handles pPrinter.Click

    End Sub

    'Botao Printer
    Private Sub pPrinter_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseDown
        Call PosXY(pPrinter.Location.X + 5, pPrinter.Location.Y + 5, pPrinter)
    End Sub

    Private Sub pPrinter_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pPrinter.MouseUp
        Call PosXY(pPrinter.Location.X - 5, pPrinter.Location.Y - 5, pPrinter)

        If so.userPermiteFecharOS = False And so.UserAdmin = False Then MsgBox("Você não tem acesso a está parte do sistema!!", MsgBoxStyle.Critical) : Exit Sub

        Dim iRet As Integer
        Dim iStatusOS As Integer

        'Verifica o status da OS
        iRet = GetSatusOS(txtOS.Text, iStatusOS)

        If iStatusOS = 0 Or iStatusOS = 7 Then
            'Imprime completa
            Try
                Dim frm As New frmPrint
                frm.lblOS.Text = txtOS.Text.ToString
                'frm.txtTotal.Text = CDbl(txtTotal.Text).ToString("#,###.00") 'txtTotal.Text
                frm.ShowDialog()
                frm = Nothing
            Catch ex As Exception
                Call GeraLog("[pPrinter_MouseUp.0] (Exception) -> " + ex.ToString)
            End Try
        Else
            'Imprime OS de entrada
            Try
                Dim frm As New frmPrint
                'frm.txtD01.Text = "Orçamento"
                frm.ImprimeOrcamento = True
                frm.lblOS.Text = txtOS.Text
                frm.txtTotal.Text = ""
                frm.ShowDialog()
                frm = Nothing
            Catch ex As Exception

            End Try
        End If

    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub


    'txtTempoGarantia
    'txtDataSaida

    Public Function TempoRestanteGarantia(dataInicioStr As String, diasParaSomar As Integer) As Integer
        ' Converte a string para Data
        Dim dataInicio As DateTime = DateTime.Parse(dataInicioStr)

        ' Soma os dias informados
        Dim dataCalculada As DateTime = dataInicio.AddDays(diasParaSomar)

        ' Compara com a data atual e pega a diferença em dias
        Dim diferenca As Integer = (DateTime.Now.Date - dataCalculada.Date).Days

        Return diferenca
    End Function

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        'txtTempoGarantia
        'txtDataSaida

        Dim diasParaSomar As Integer = 0

        If txtTempoGarantia.Text <> "" Then diasParaSomar = (CInt(txtTempoGarantia.Text))

        TempoRestanteGarantia(txtDataSaida.Text, diasParaSomar)

    End Sub
End Class