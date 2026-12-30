Public Class frmPesquisaAvancada

    Private dragging As Boolean = False
    Private startPoint As Point


    Private Sub btPesquisar_Click(sender As System.Object, e As System.EventArgs) Handles btPesquisar.Click

        Dim indice_equipamento As Integer = cmbEquipTipo.SelectedIndex
        Dim indice_fabricante = cmbEquiptoMarca.SelectedIndex
        Dim indice_modelo = cmbEquiptoModelo.SelectedIndex
        Dim indice_status = cmbStatus.SelectedIndex

        ' Dim complementoQuery As String = " WHERE "

        Dim cont As Integer = 0
        Dim id As String = ""

        Dim complementoQuery As String = vbCrLf + " AND "
        Dim sqlCondicao As String = ""

        If indice_equipamento <> -1 Then
            'id = procura_id_equipamento(cmbEquipPesquisa.Text)
            sqlCondicao = sqlCondicao + "TipoEquipamento = '" + cmbEquipTipo.Text + "'"
            cont += 1
        End If

        If indice_fabricante <> -1 Then
            If cont > 0 Then sqlCondicao = sqlCondicao + " AND "
            sqlCondicao = sqlCondicao + "MarcaEquipamento = '" + cmbEquiptoMarca.Text + "'"
            cont += 1
        End If

        If indice_modelo <> -1 Then
            If cont > 0 Then sqlCondicao = sqlCondicao + " AND "
            sqlCondicao = sqlCondicao + "ModeloEquipamento = '" + cmbEquiptoModelo.Text + "'"
            cont += 1
        End If

        If indice_status <> -1 Then
            If cont > 0 Then sqlCondicao = sqlCondicao + " AND "
            sqlCondicao = sqlCondicao + "EquipamentoStatusDescricao = '" + cmbStatus.Text + "'"
            cont += 1
        End If


        If txtSearch.Text <> "" Then
            If cont = 0 Then complementoQuery = ""

            sqlCondicao = sqlCondicao + complementoQuery + vbCrLf + "(EquipamentoOS LIKE '%" + txtSearch.Text.Trim + "%' OR " + vbCrLf + "EquipamentoDefeitoReclamado LIKE '%" + txtSearch.Text.Trim + "%' OR Descricao LIKE '%" + txtSearch.Text.Trim + "%' OR " + vbCrLf + "ClienteEmail LIKE '%" + txtSearch.Text.Trim + "%' OR " + vbCrLf + "ClienteCelular LIKE '%" + txtSearch.Text.Trim + "%' OR " + vbCrLf + "ClienteNome LIKE '%" + txtSearch.Text.Trim + "%'  OR " + vbCrLf + "TipoEquipamento LIKE '%" + txtSearch.Text.Trim + "%' OR " + vbCrLf + "ModeloEquipamento LIKE '%" + txtSearch.Text.Trim + "%' OR " + vbCrLf + "MarcaEquipamento LIKE '%" + txtSearch.Text.Trim + "%')"


        End If


        sqlCondicao = sqlCondicao + " ORDER BY EquipamentoOS DESC;"

        If sqlCondicao <> "" Then
            ' carregaGridPrincipal(DataGridView1, " WHERE " + sqlCondicao)
        Else
            ' carregaGridPrincipal(DataGridView1)
        End If


        RetornoParametro = sqlCondicao

        Try
            frmMain.DataGridView1.Rows.Clear()
            frmMain.PreencheDataGrid(5, RetornoParametro)
            RetornoParametro = ""
        Catch ex As Exception

        End Try



        ' Me.Close()
    End Sub

    Private Sub btCancelar_Click(sender As System.Object, e As System.EventArgs) Handles btCancelar.Click
        Me.Close()
    End Sub

    Private Sub frmPesquisaAvancada_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        PreencheComboEquipTipo(cmbEquipTipo)
        PreencheComboEquipMarca(cmbEquiptoMarca)
        PreencheComboEquipModelo(cmbEquiptoModelo)
        PreencheComboStatus(cmbStatus)

    End Sub

    Private Sub frmPesquisaAvancada_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseDown
        ' No MouseDown, inicie o arrasto:
        If e.Button = MouseButtons.Left Then
            Me.Cursor = Cursors.NoMove2D
            dragging = True
            startPoint = New Point(e.X, e.Y)
        End If
    End Sub

    Private Sub frmPesquisaAvancada_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseMove
        ' No MouseMove, atualize a posição do formulário:
        If dragging Then
            Dim p As Point = PointToScreen(e.Location)
            Location = New Point(p.X - startPoint.X, p.Y - startPoint.Y)
        End If
    End Sub

    Private Sub frmPesquisaAvancada_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles Me.MouseUp
        ' No MouseUp, finalize o processo:
        If e.Button = MouseButtons.Left Then
            dragging = False

        End If
        Me.Cursor = Cursors.Arrow
    End Sub



    Private Sub pClear_Click(sender As System.Object, e As System.EventArgs) Handles pClear.Click

    End Sub

    Private Sub pClear_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClear.MouseDown
        PosXY(pClear.Location.X + 5, pClear.Location.Y + 5, pClear)
    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub

    Private Sub pClear_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClear.MouseUp
        PosXY(pClear.Location.X - 5, pClear.Location.Y - 5, pClear)

        cmbEquipTipo.SelectedIndex = -1
        cmbEquiptoMarca.SelectedIndex = -1
        cmbEquiptoModelo.SelectedIndex = -1
        cmbStatus.SelectedIndex = -1
        txtSearch.Text = ""

    End Sub

End Class