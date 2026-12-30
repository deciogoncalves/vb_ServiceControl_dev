Public Class frmLogin



    Private Sub btSair_Click(sender As System.Object, e As System.EventArgs)
        End
        'so.info_list_logo_view.Add(New logoView(
    End Sub


    Private Sub frmLogin_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        pAvancada.Top = 0
        pAvancada.Left = 0

        txtUsuario.Text = rINI("config.ini", "Sistema", "User")

        If txtUsuario.Text <> String.Empty Then txtPws.Focus()
        txtPws.Update()

        '  If My.Computer.Keyboard.CapsLock Then
        ' Me.Text = "CAPS LOCK on"
        ' Else
        ' Me.Text = "CAPS LOCK off"
        ' End If

    End Sub

    Private Sub btNewUser_Click(sender As System.Object, e As System.EventArgs)

    End Sub

    Private Sub Timer1_Tick(sender As System.Object, e As System.EventArgs) Handles Timer1.Tick
        'lblMsG.Text = ""
        Timer1.Enabled = False
    End Sub

    Private Sub txtPws_KeyDown(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles txtPws.KeyDown
        'If My.Computer.Keyboard.CapsLock Then
        ' Me.Text = "CAPS LOCK on"
        ' Else
        ' Me.Text = "CAPS LOCK off"
        ' End If

        If e.KeyCode = Keys.Enter Then
            Call Login()
        End If

        If e.KeyCode = Keys.Escape Then
            'Me.Close()
            End
        End If

    End Sub

    Private Sub Login()
        Dim iRet As Integer

        'frmMain.PreencheDataGrid(sQuery.CONSULTA_OS_ABERTA)

        Call wINI("config.ini", "Sistema", "User", txtUsuario.Text) 'Pega o último usuário que se logou no sistema para facilitar o login


        iRet = SelectUser(txtUsuario.Text, criptografar(txtPws.Text))

        Call GeraLog("[Info] Login(pws) digitado -> " + criptografar(txtPws.Text))

        If iRet <> CodigoRetorno.SenhaCorreta Then
            Call GeraLog("[Info] Login() -> Senha incorreta ou usuário não encontrado.")
        End If

        If iRet <> CodigoRetorno.SenhaCorreta Then
            so.UserLogadoSistema = False
            ' lblMsG.Text = "Usuário ou Senha Inválido"
            Timer1.Enabled = True
            '  MsgBox("Usuário ou Senha Inválido", MsgBoxStyle.Critical, "")


            Dim resposta As DialogResult = MessageBox.Show("Usuário ou Senha Inválido" + vbCrLf + vbCrLf + "          Deseja Sair?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If resposta = DialogResult.Yes Then
                ' Código se o usuário clicar em SIM
                End
            Else
                ' Código se o usuário clicar em NÃO
                txtPws.Text = ""
            End If


        Else
            so.UserLogadoSistema = True
            txtPws.Text = String.Empty
            Me.Close()

        End If
    End Sub


    Private Sub iPosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub


    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub

    Private Sub pLogin_Click(sender As System.Object, e As System.EventArgs) Handles pLogin.Click

    End Sub

    Private Sub pLogin_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pLogin.MouseDown
        Call iPosXY(pLogin.Location.X + 5, pLogin.Location.Y + 5, pLogin)
    End Sub

    Private Sub pLogin_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pLogin.MouseUp
        Call iPosXY(pLogin.Location.X - 5, pLogin.Location.Y - 5, pLogin)

        Call Login()

    End Sub


End Class