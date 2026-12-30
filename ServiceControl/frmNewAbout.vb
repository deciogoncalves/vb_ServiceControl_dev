Public Class frmNewAbout

    Private Sub PictureBox1_Click(sender As System.Object, e As System.EventArgs) Handles PictureBox1.Click
        Me.Close()
    End Sub

    Private Sub frmNewAbout_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles Me.KeyDown
        Me.Close()
    End Sub

    Private Sub frmNewAbout_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        GeraLog("[Info] frmNewAbout_Load() -> Entrou na proteção de tela")
    End Sub

    Private Sub frmNewAbout_Resize(sender As Object, e As System.EventArgs) Handles Me.Resize
        PictureBox1.Top = 1
        PictureBox1.Left = 1

        PictureBox1.Width = Me.Width
        PictureBox1.Height = Me.Height

    End Sub

    Private Sub PictureBox1_MouseMove(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles PictureBox1.MouseMove
        ' Me.Close()
    End Sub
End Class