Public Class frmLogoImpressaoView

    Private Sub frmLogoImpressaoView_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        '839x133
        Dim newImageLogoCli As Image = Image.FromFile(so.LogoImpressao)

        picFotoCli.Image = newImageLogoCli 'Image.FromFile(so.LogoImpressao)

        Dim width As Integer = newImageLogoCli.Width
        Dim height As Integer = newImageLogoCli.Height

        lblRes.Text = "Resolução da nova imagem " + width.ToString + "px X " + height.ToString + "px (LxA)"

        If width > 839 And height > 133 Then
            lblResIdeal.Text = "* Largura e Altura da imagem maior que o recomendado. A imagem será redimensionada."
        ElseIf width > 839 Then
            lblResIdeal.Text = "* Largura da imagem maior que o recomendado. A imagem será redimensionada."
        ElseIf height > 133 Then
            lblResIdeal.Text = "* Altura da imagem maior que o recomendado. A imagem será redimensionada."
        End If

        Try
            Me.Text = "Sucesso ao carregar o logo do formulário de impressão"
        Catch ex As Exception
            Me.Text = "Erro ao carregar o logo do formulário de impressão"
        End Try

    End Sub
End Class