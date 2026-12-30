Public Class frmCadastroDeUsuario

    Private Sub frmCadastroDeUsuario_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        DataGridView1.DefaultCellStyle.Font = New Font("Tahoma", 12)

        '---inclui colunas no controle DataGridView---
        DataGridView1.Columns.Add("001", "Nome Login")
        DataGridView1.Columns.Add("002", "Código Identificação")
        DataGridView1.Columns.Add("003", "Administrador")
        DataGridView1.Columns.Add("004", "Abrir OS")
        DataGridView1.Columns.Add("005", "Fechar OS")
        DataGridView1.Columns.Add("006", "Consultar OS")
        DataGridView1.Columns.Add("007", "Criar Usuário")
        DataGridView1.Columns.Add("008", "Editar Usuario")
        DataGridView1.Columns.Add("009", "Exclúir Usuário")
        DataGridView1.Columns.Add("010", "Acessar Financeiro")
        DataGridView1.Columns.Add("011", "Movimentar Estoque")
        DataGridView1.Columns.Add("012", "Configurar Sistema")
        DataGridView1.Columns.Add("013", "Técnico")

    End Sub

    Private Sub btSaveCadCli_Click(sender As System.Object, e As System.EventArgs) Handles btSaveCadCli.Click
        Dim iRet As Integer

        If txtSenhaCompara.Text = "" Then MsgBox("Verifique o campo [Digite a senha novamente]", MsgBoxStyle.Critical, "") : Exit Sub
        If txtSenha.Text = "" Then MsgBox("Verifique o campo [Senha]", MsgBoxStyle.Critical, "") : Exit Sub
        If txtNome.Text = "" Then MsgBox("Verifique os campo [Nome Login]", MsgBoxStyle.Critical, "") : Exit Sub
        If txtSenhaCompara.Text <> txtSenha.Text Then MsgBox("Senha não confere. Digite novamente ", MsgBoxStyle.Critical, "") : Exit Sub
        btSaveCadCli.Enabled = False

        iRet = InsertIntoTblUser( _
                                 txtNome.Text, _
                                 txtCodIdentUser.Text, _
                                 criptografar(txtSenha.Text), _
                                 chkAdmin.CheckState, _
                                 chkAcessaFinanc.CheckState, _
                                 chkAbriOS.CheckState, _
                                 chkFecharOS.CheckState, _
                                 chkConfigSis.CheckState, _
                                 chkCriaUser.CheckState, _
                                 chkExcluiUser.CheckState, _
                                 chkEditaUser.CheckState, _
                                 ckControleEstoque.CheckState, _
                                 chkConsultarOS.CheckState, _
                                 chkUserTecnico.CheckState _
                                 )

        If iRet <> CodigoRetorno.Sucesso Then
            Call GeraLog("[btSaveCadCli_Click] Código do erro: " + iRet.ToString)
            MsgBox(iRet.ToString + ": " + TrataRetorno(iRet), MsgBoxStyle.Critical)
        Else
            DataGridView1.Rows.Add(txtNome.Text, _
                                   txtCodIdentUser.Text, _
                                   IIf(chkAdmin.CheckState = CheckState.Checked, "SIM", "NÃO"), _
                                   IIf(chkAbriOS.CheckState = CheckState.Checked, "SIM", "NÃO"), _
                                   IIf(chkFecharOS.CheckState = CheckState.Checked, "SIM", "NÃO"), _
                                   IIf(chkConsultarOS.CheckState = CheckState.Checked, "SIM", "NÃO"), _
                                   IIf(chkCriaUser.CheckState = CheckState.Checked, "SIM", "NÃO"), _
                                   IIf(chkEditaUser.CheckState = CheckState.Checked, "SIM", "NÃO"), _
                                   IIf(chkExcluiUser.CheckState = CheckState.Checked, "SIM", "NÃO"), _
                                   IIf(chkAcessaFinanc.CheckState = CheckState.Checked, "SIM", "NÃO"), _
                                   IIf(ckControleEstoque.CheckState = CheckState.Checked, "SIM", "NÃO"), _
                                   IIf(chkConfigSis.CheckState = CheckState.Checked, "SIM", "NÃO"), _
                                   IIf(chkUserTecnico.CheckState = CheckState.Checked, "SIM", "NÃO") _
                                    )

            ZebrarGrid(DataGridView1)


            so.ClearTextBox(Me)
            so.ClearChekBox(Me)

            MsgBox("Sucesso!!!", MsgBoxStyle.Information, "Sucesso")
        End If

        btSaveCadCli.Enabled = True

    End Sub

    Sub ZebrarGrid(ByVal DataGrid As DataGridView)
        For Each Linha As DataGridViewRow In DataGrid.Rows
            If (Linha.Index Mod 2) = 0 Then
                For colunas As Integer = 0 To (DataGrid.ColumnCount - 1)
                    Linha.Cells(colunas).Style.BackColor = Color.Cyan 'defina a cor desejada.
                Next
            End If
        Next
    End Sub

    Private Sub chkAdmin_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles chkAdmin.CheckedChanged

        If chkAdmin.Checked = True Then
            chkAbriOS.Checked = True
            chkFecharOS.Checked = True
            chkConsultarOS.Checked = True
            chkCriaUser.Checked = True
            chkEditaUser.Checked = True
            chkExcluiUser.Checked = True
            chkAcessaFinanc.Checked = True
            ckControleEstoque.Checked = True
            chkConfigSis.Checked = True
            chkUserTecnico.Checked = True
        End If

    End Sub

    Private Sub chkAdmin_Click(sender As Object, e As System.EventArgs) Handles chkAdmin.Click

    End Sub
End Class