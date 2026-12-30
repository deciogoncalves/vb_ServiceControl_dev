Public Class frmAddFabricante

    Private Sub btSave_Click(sender As System.Object, e As System.EventArgs) Handles btSave.Click

        If txtModeloEquipamento.Text = "" Then
            MsgBox("Digite algo antes de salvar!", MsgBoxStyle.Critical, "Erro!")
            Exit Sub
        End If

        Dim rc As Integer = InsertIntoEquiptoMarca(txtModeloEquipamento.Text.Trim)

        If rc = CodigoRetorno.Sucesso Then
            RetornoParametro = txtModeloEquipamento.Text.Trim

        Else
            MsgBox("Ocorreu um erro ao criar registro do novo fabricante de equipamento.", MsgBoxStyle.Critical, "Erro!!!")
        End If

        Me.Close()
    End Sub

    Private Sub Label1_Click(sender As System.Object, e As System.EventArgs) Handles Label1.Click

    End Sub

    Private Sub txtModeloEquipamento_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtModeloEquipamento.TextChanged

    End Sub
End Class