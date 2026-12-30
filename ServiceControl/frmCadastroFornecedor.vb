Public Class frmCadastroFornecedor

    Private Sub btAdd_Click(sender As System.Object, e As System.EventArgs) Handles btAdd.Click
        Dim iRet As Integer

        If txtCodIntFornecedor.Text = "" Or txtCodIntFornecedor.Text = "0" Then
            MsgBox("É preciso primeiro criar um cadastro de fornecedor antes de inserir um contato.", MsgBoxStyle.Critical, "Erro")
            Exit Sub
        End If


        iRet = InsertIntoTblFornecdorContato(txtCodIntFornecedor.Text, txtContato.Text, txtFornecedorRamal.Text, txtFornecedorCel.Text, txtMail.Text)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical) : Exit Sub
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Exclamation)
        End If


        btAdd.ForeColor = Color.Black

        'Limpa campos
        'txtCodIntFornecedor.Text = String.Empty
        txtContato.Text = String.Empty
        txtFornecedorRamal.Text = String.Empty
        txtFornecedorCel.Text = String.Empty
        txtMail.Text = String.Empty

    End Sub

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
            Call GeraLog("btConsultaCep (Exception 02) " + ex.ToString)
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
                MsgBox("CEP não encontrado", MsgBoxStyle.Critical)
        End Select

    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        txtNomeFantasia.Text = "Alana e Bernardo Entulhos Ltda"
        txtTel1.Text = "(16) 2768-6788"
        txtTel2.Text = "(16) 2768-6775"
        txtMailFornecedor.Text = "desenvolvimento@alanaebernardoentulhosltda.com.br"
        txtCNPJ.Text = "29.577.183/0001-94"
        txtInscEstadual.Text = "232.478.404.826"
        txtIM.Text = "1111.1111.1111-11"
        txtCep.Text = "15995-290"
        txtComplemento.Text = "Galeria Albertina - Loja 28"
        txtNumero.Text = "2017"
    End Sub

    Private Sub txtContato_KeyUp(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles txtContato.KeyUp
        btAdd.ForeColor = Color.Red
    End Sub

    Private Sub txtContato_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtContato.TextChanged

    End Sub

    Private Sub txtFornecedorRamal_KeyUp(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles txtFornecedorRamal.KeyUp
        btAdd.ForeColor = Color.Red
    End Sub

    Private Sub txtFornecedorRamal_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtFornecedorRamal.TextChanged

    End Sub

    Private Sub txtFornecedorCel_KeyUp(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles txtFornecedorCel.KeyUp
        btAdd.ForeColor = Color.Red
    End Sub

    Private Sub txtFornecedorCel_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtFornecedorCel.TextChanged

    End Sub

    Private Sub txtMail_KeyUp(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles txtMail.KeyUp
        btAdd.ForeColor = Color.Red
    End Sub

    Private Sub txtMail_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtMail.TextChanged

    End Sub

    Private Sub pSave_Click(sender As System.Object, e As System.EventArgs) Handles pSave.Click

    End Sub

    Private Sub pSave_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseDown
        Call PosXY(pSave.Location.X + 5, pSave.Location.Y + 5, pSave)
    End Sub

    Private Sub pSave_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseUp
        Call PosXY(pSave.Location.X - 5, pSave.Location.Y - 5, pSave)

        Dim iRet As Integer
        Dim iCodFornInt As Integer = 0
        Dim iCodInt As Integer
        Dim NomeFantasiaeExiste As Boolean = False

        '############  Retirado verificação do CNPJ a pedido do cliente ############ 
        ''Verifica se já existe o CNPJ cadastrado
        iRet = GetFornecedorCodInt(txtNomeFantasia.Text.Trim, iCodInt, NomeFantasiaeExiste)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
            Exit Sub
        Else
            If NomeFantasiaeExiste = True Then MsgBox("Já existe este Nome Fantasia cadastrado na base de dados", MsgBoxStyle.Critical, "CNPJ já existente") : Exit Sub
        End If
        '#############################################################################

        'iRet = GetClienteCodInt(iCodFornInt, False) 'Pega o código sequencia do cliente atual
        'If iRet <> CodigoRetorno.Sucesso Then MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical) : Exit Sub
        'txtCodIntFornecedor.Text = so.FormataOS(iCodFornInt)

        iRet = InsertIntoCadFornecedor(txtNomeFantasia.Text, _
                                       txtCNPJ.Text, _
                                       txtInscEstadual.Text, _
                                       txtIM.Text, _
                                       txtRua.Text, _
                                       txtBairro.Text, _
                                       txtCep.Text, _
                                       txtUF.Text, _
                                       txtNumero.Text, _
                                       txtCidade.Text, _
                                       txtComplemento.Text, _
                                       txtMailFornecedor.Text, _
                                       txtTel2.Text, _
                                       txtTel1.Text)

        If iRet <> CodigoRetorno.Sucesso Then
            Call GeraLog("[btSaveCadCli] (InsertIntoTbCliente) -> Código do erro: " + iRet.ToString)
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
            Exit Sub
        End If

        'Se tudo ok, pega o código interno gerado
        iRet = GetFornecedorCodInt(txtNomeFantasia.Text, iCodInt)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox("Ocorreu um erro lendo o Código Interno gerado para este Cliente.", MsgBoxStyle.Critical)
        Else
            txtCodIntFornecedor.Text = so.FormataOS(iCodInt)
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        End If

        'MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)

        'limpa todos os campos

        'so.ClearTextBox(Me)

        ' txtCep.Text = ""

    End Sub

    Private Sub pClean_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClean.MouseDown
        Call PosXY(pClean.Location.X + 5, pClean.Location.Y + 5, pClean)
    End Sub

    Private Sub pClean_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClean.MouseUp
        Call PosXY(pClean.Location.X - 5, pClean.Location.Y - 5, pClean)
        txtNomeFantasia.Text = String.Empty
        txtTel1.Text = String.Empty
        txtTel2.Text = String.Empty
        txtMailFornecedor.Text = String.Empty
        txtCNPJ.Text = String.Empty
        txtInscEstadual.Text = String.Empty
        txtIM.Text = String.Empty

        txtCep.Text = String.Empty
        txtComplemento.Text = String.Empty
        txtNumero.Text = String.Empty
        txtRua.Text = String.Empty
        txtBairro.Text = String.Empty
        txtCidade.Text = String.Empty
        txtUF.Text = String.Empty
        txtCodIntFornecedor.Text = String.Empty
        txtCodIntFornecedor.Text = "0"

    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub

    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click
        Dim iRet As Integer
        Dim iCodInt As Integer

        iRet = FornecedorUltimoCodigoGerado(iCodInt)

        so.Mensagem(TrataRetorno(iRet))
        so.Mensagem(TrataRetorno(iCodInt.ToString))

    End Sub

    Private Sub pClean_Click(sender As System.Object, e As System.EventArgs) Handles pClean.Click

    End Sub
End Class