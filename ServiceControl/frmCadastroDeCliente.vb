Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb

Public Class frmCadastroDeCliente
    Private imgFotoCliente As Image
    Dim ClienteSexo As String
    Dim ImagemSelecionada As Boolean


    Private Sub btConsultaCep_Click(sender As System.Object, e As System.EventArgs) Handles btConsultaCep.Click

        Dim ProcuraCep As New clsBuscaCep
        Dim retCep As System.Collections.Hashtable
        Dim iCont As Integer

        retCep = ProcuraCep.BuscaCepViaCep(Replace(txtCep.Text, "-", "", 1, 1, CompareMethod.Text))

        Try
            If retCep.Count = 0 Then MsgBox("CEP não encontrado", MsgBoxStyle.Information) : Exit Sub
        Catch ex As Exception
            Call GeraLog("btConsultaCep (Exception 01) " + ex.ToString)
            MsgBox("Não foi possivel localizar o CEP " + txtCep.Text, MsgBoxStyle.Information) : Exit Sub
        End Try

        Try

            For iCont = 0 To retCep.Count - 1
                Call PreencheEnderecoCliente(retCep.Keys(iCont).ToString, retCep.Values(iCont).ToString)
            Next

        Catch ex As Exception
            Call GeraLog("btConsultaCep (Exception) " + ex.ToString)
        End Try

    End Sub

    Private Sub PreencheEnderecoCliente(ByVal strKey As String, strDadosCli As String)

        Select Case strKey

            Case "logradouro"
                txtRua.Text = strDadosCli

            Case "uf"
                txtUF.Text = strDadosCli
            Case "complemento"
                txtComplemento.Text = strDadosCli
            Case "localidade"
                txtCidade.Text = strDadosCli
            Case "bairro"
                txtBairro.Text = strDadosCli
            Case "CEP"
            Case Else
                GeraLog("[Warm] PreencheEnderecoCliente() -> CEP não encontrado ")

                MsgBox("CEP não encontrado", MsgBoxStyle.Critical)
        End Select

    End Sub


    Private Sub rbSexo_Click(sender As Object, e As System.EventArgs) Handles rbSexoM.Click
        picFotoCli.Image = ImageList1.Images(1)
        picFotoCli.Update()
    End Sub


    Private Sub RadioButton1_Click(sender As Object, e As System.EventArgs) Handles rbSexoF.Click
        picFotoCli.Image = ImageList1.Images(0)
        picFotoCli.Update()
    End Sub


    Private Sub frmCadastroDeCliente_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        'picFotoCli.Image = ImageList1.Images(3)

        cmbOperadora.Items.Add("Vivo")
        cmbOperadora.Items.Add("TIM")
        cmbOperadora.Items.Add("OI")
        cmbOperadora.Items.Add("Claro")
        cmbOperadora.Items.Add("Outra")
    End Sub


    Private Function ValidaForm() As Integer
        Dim validaCampo As Boolean = False
        Dim iRet As Boolean

        If rbSexoF.Checked = False And rbSexoM.Checked = False Then
            rbSexoF.ForeColor = Color.Red
            rbSexoM.ForeColor = Color.Red
            validaCampo = True
        Else
            rbSexoM.ForeColor = Color.Black
            rbSexoF.ForeColor = Color.Black
        End If

        If cmbOperadora.SelectedIndex < 0 Then
            lblOper.ForeColor = Color.Red
            validaCampo = True
        Else
            lblOper.ForeColor = Color.Black

        End If

        iRet = isValidCep(txtCep.Text)

        If iRet = False Then
            lblCep.ForeColor = Color.Red
            validaCampo = True
        Else
            lblCep.ForeColor = Color.Black
        End If

        '-----------------------------------------------
        If validaCampo = True Then
            Return ic.erro.UPDATE_ERROR
        Else
            Return ic.erro.SUCCESS
        End If


    End Function

    Private Sub MaskedTextBox1_MaskInputRejected(sender As System.Object, e As System.Windows.Forms.MaskInputRejectedEventArgs) Handles txtCep.MaskInputRejected

    End Sub


    Private Sub rbSexoM_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbSexoM.CheckedChanged
        imgFotoCliente = picFotoCli.Image
        ClienteSexo = "M"
    End Sub


    Private Sub picFotoCli_Click(sender As System.Object, e As System.EventArgs) Handles picFotoCli.Click
        frmWebCam.ShowDialog()

        Dim strPath As String = Application.StartupPath + "\Temp\picturetmp.bmp" 'Directory.GetCurrentDirectory()
        picFotoCli.ImageLocation = strPath

        ImagemSelecionada = True

    End Sub

    Private Sub rbSexoF_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbSexoF.CheckedChanged
        ClienteSexo = "F"
    End Sub

    Private Sub PrepareStringForSql()

        Try
            txtRua.Text = txtRua.Text.Replace("'", "''")
            txtComplemento.Text = txtComplemento.Text.Replace("'", "''")
            txtCidade.Text = txtCidade.Text.Replace("'", "''")
            txtBairro.Text = txtBairro.Text.Replace("'", "''")
            txtCliNome.Text = txtCliNome.Text.Replace("'", "''")
            txtContato.Text = txtContato.Text.Replace("'", "''")
            txtMail.Text = txtMail.Text.Replace("'", "''")
            txtTelFixo.Text = txtTelFixo.Text.Replace("'", "''")
            txtCel.Text = txtCel.Text.Replace("'", "''")
            txtUF.Text = txtUF.Text.Replace("'", "''")
        Catch ex As Exception

        End Try

    End Sub

    Private Sub pSave_Click(sender As System.Object, e As System.EventArgs) Handles pSave.Click

    End Sub

    Private Sub pSave_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseDown
        Call PosXY(pSave.Location.X + 5, pSave.Location.Y + 5, pSave)
    End Sub

    Private Sub pSave_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseUp
        '03908-060 
        Call PosXY(pSave.Location.X - 5, pSave.Location.Y - 5, pSave)
        Dim iRet As Integer
        Dim iCodCliInt As Integer = 0
        Dim erCont As Integer = 0

        If txtCliNome.Text = "" Then erCont += 1
        If txtRua.Text = "" Then erCont += 1
        If txtNumero.Text = "" Then erCont += 1

        If erCont > 0 Then MsgBox("Verifique o preenchimento dos campos e tente novamente. Os campos com cor escura são obrigatórios", MsgBoxStyle.Critical) : Exit Sub

        pSave.Enabled = False

        'iRet = GetClienteCodInt(iCodCliInt, False) 'Pega o código sequencial do cliente
        iRet = GetClienteCodIntEx(iCodCliInt) 'Pega o último código sequencial do cliente
        iCodCliInt += 1

        If iRet <> CodigoRetorno.Sucesso Then
            Call GeraLog("[btSaveCadCli] (GetClienteCodInt.False) -> Código do erro: " + iRet.ToString)
            MsgBox(iRet.ToString + ": " + TrataRetorno(iRet), MsgBoxStyle.Critical)
            Exit Sub
        End If

        txtCodIntCli.Text = so.FormataOS(iCodCliInt)

        If iRet <> CodigoRetorno.Sucesso Then
            Call GeraLog("[btSaveCadCli] GetClienteCodInt( " + iCodCliInt.ToString + " ) -> iRet = " + iRet.ToString)
            MsgBox(iRet.ToString + ": " + TrataRetorno(iRet), MsgBoxStyle.Critical)
            Exit Sub
        End If

        Call PrepareStringForSql()

        iRet = InsertIntoTbCliente(iCodCliInt _
                                 , txtRua.Text _
                                 , txtBairro.Text _
                                 , txtCep.Text _
                                 , txtUF.Text _
                                 , txtNumero.Text _
                                 , txtCidade.Text _
                                 , txtComplemento.Text _
                                 , txtMail.Text _
                                 , txtCliNome.Text _
                                 , txtTelFixo.Text _
                                 , txtCel.Text _
                                 , cmbOperadora.Text _
                                 , cbWatsApp.CheckState _
                                 , ClienteSexo _
                                 , txtContato.Text)

        If iRet <> CodigoRetorno.Sucesso Then
            Call GeraLog("[btSaveCadCli] (InsertIntoTbCliente) -> Código do erro: " + iRet.ToString)
            pSave.Enabled = True
            MsgBox(iRet.ToString + ": " + TrataRetorno(iRet), MsgBoxStyle.Critical)
            Exit Sub
        End If

        'iRet = GetClienteCodInt(iCodCliInt, True) 'Salva código sequencial do cliente
        If ImagemSelecionada = True Then 'Selecionou imagem do cliente

            iRet = InserIntoTblClienteFoto(iCodCliInt.ToString, picFotoCli.Image) 'Salva foto do cliente na tabela do BD

            If iRet <> CodigoRetorno.Sucesso Then
                Call GeraLog("[btSaveCadCli] (InserIntoTblClienteFoto) -> Código do erro: " + iRet.ToString)
                MsgBox(iRet.ToString + ": " + TrataRetorno(iRet), MsgBoxStyle.Critical)
                ' Exit Sub
            End If
        End If

        'iRet = GetClienteCodInt(iCodCliInt, True) 'Atualiza a tabela com o sequencial do código do cliente

        'If iRet <> CodigoRetorno.Sucesso Then
        'Call GeraLog("[btSaveCadCli] (GetClienteCodInt.True) -> Código do erro: " + iRet.ToString)
        ' MsgBox(iRet.ToString + ": " + TrataRetorno(iRet), MsgBoxStyle.Critical)
        ' Exit Sub
        ' End If

        pSave.Enabled = True

        MsgBox("Sucesso", MsgBoxStyle.Information)

        Call so.ClearTextBox(Me)

        txtCep.Text = ""
        cmbOperadora.Text = ""
        rbSexoM.Checked = False
        rbSexoF.Checked = False
        cbWatsApp.Checked = False
        '---------------------------------------------------

    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub

End Class

