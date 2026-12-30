Public Class frmAddModelo

    ' Propriedade que guarda o parâmetro a ser retornado


    Private Sub btSave_Click(sender As System.Object, e As System.EventArgs) Handles btSave.Click

        If txtModeloEquipamento.Text = "" Then
            MsgBox("Digite algo antes de salvar!", MsgBoxStyle.Critical, "Erro!")
            Exit Sub
        End If

        Dim rc As Integer = InsertIntoEquiptoModelo(txtModeloEquipamento.Text.Trim)


        If rc = CodigoRetorno.Sucesso Then
            RetornoParametro = txtModeloEquipamento.Text.Trim
            'frmOSentrada.cmbEquiptoModelo.Items.Add(txtModeloEquipamento.Text.Trim)
            'SelecionaItemComboBoxCliente(txtModeloEquipamento.Text.Trim)
        Else
            MsgBox("Ocorreu um erro ao criar um novo modelo de equipamento.", MsgBoxStyle.Critical, "Erro!!!")
        End If

        Me.Close()

    End Sub

    Private Sub SelecionaItemComboBoxCliente(ByVal FindString As String)


        Try
            'frmOSentrada.cmbEquiptoModelo.Items.Clear()
            'frmOSentrada.GetEquipModelo()
        Catch ex As Exception

        End Try


        'Dim indice As Integer = frmOSentrada.cmbEquiptoModelo.FindStringExact(FindString.Trim)

        '' Verifica se o item foi encontrado (se -1, não existe na lista)
        'If indice <> -1 Then
        ' frmOSentrada.cmbEquiptoModelo.SelectedIndex = indice
        ' End If


        '-------------------------
        ''Dim indice As Integer = -1
        'For i As Integer = 0 To frmOSentrada.cmbEquiptoModelo.Items.Count - 1
        ' If frmOSentrada.cmbEquiptoModelo.GetItemText(frmOSentrada.cmbEquiptoModelo.Items(i)).Trim().ToLower() = FindString.Trim().ToLower() Then
        ' indice = i
        ' Exit For
        ' End If
        ' Next

        ' frmOSentrada.cmbEquiptoModelo.SelectedIndex = indice

        '-------------------------
    End Sub


    Private Sub Label1_Click(sender As System.Object, e As System.EventArgs) Handles Label1.Click

    End Sub
    Private Sub txtModeloEquipamento_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtModeloEquipamento.TextChanged

    End Sub
End Class