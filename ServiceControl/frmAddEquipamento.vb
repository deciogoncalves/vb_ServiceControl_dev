Public Class frmAddEquipamento

    Private Sub btSave_Click(sender As System.Object, e As System.EventArgs) Handles btSave.Click
        If txtModeloEquipamento.Text = "" Then
            MsgBox("Digite algo antes de salvar!", MsgBoxStyle.Critical, "Erro!")
            Exit Sub
        End If

        Dim rc As Integer = InsertIntoEquiptoTipo(txtModeloEquipamento.Text)

        If rc = CodigoRetorno.Sucesso Then
            RetornoParametro = txtModeloEquipamento.Text.Trim

        Else
            MsgBox("Ocorreu um erro ao criar registro do novo equipamento.", MsgBoxStyle.Critical, "Erro!!!")
        End If

        Me.Close()
    End Sub
End Class