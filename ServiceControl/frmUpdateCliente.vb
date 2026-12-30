'Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports ServiceControl.ClsProperties

Public Class frmUpdateCliente
    Private Const WM_NCLBUTTONDOWN As Integer = &HA1
    Private Const WM_SYSCOMMAND As Integer = &H112
    Private Const HTCAPTION As Integer = &H2
    Private Const SC_MOVE As Integer = &HF010
    Dim ClienteSexo As String

    Protected Overrides Sub WndProc(ByRef m As System.Windows.Forms.Message)
        If (m.Msg = WM_SYSCOMMAND AndAlso _
           m.WParam.ToInt32() = SC_MOVE) OrElse _
          (m.Msg = WM_NCLBUTTONDOWN AndAlso _
          m.WParam.ToInt32() = HTCAPTION) Then
            Return
        Else
            MyBase.WndProc(m)
        End If
    End Sub
    '-----------------------------------------------------------------------------------------
    Dim fCriptografia As Boolean

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        'expande todos os nós
        tvwDados.ExpandAll()
    End Sub

    Private Sub tvwDados_AfterSelect(sender As System.Object, e As System.Windows.Forms.TreeViewEventArgs) Handles tvwDados.AfterSelect
        'obtem o item selecionado
        Dim itemSelecionado As String = tvwDados.SelectedNode.ToString
        Dim iRet As Integer

        'remove a string TreeNode
        itemSelecionado = itemSelecionado.Replace("TreeNode: ", "")

        'verifica se o item é nulo
        If (e.Node.Parent IsNot Nothing) Then
            'verifica o tipo do no
            If (e.Node.Parent.GetType() Is GetType(TreeNode)) Then
                If e.Node.Parent.Text = "Usuário" Then
                    'mostra o nome da tabela e da coluna selecionada
                    MessageBox.Show(e.Node.Parent.Text + "." + itemSelecionado)
                Else
                    'mostra so o nome da tabela
                    'MessageBox.Show(itemSelecionado)
                    iRet = SelectUser(itemSelecionado)

                End If

            End If
        End If

    End Sub

    '--------------------------  Preenche a TreeView ------------------------------------------------

    Private Function PreencheTreeView() As Integer

        'define os nodes que iremos usar no treeview
        Dim NoRaiz As TreeNode = Nothing
        Dim NoPrincipal As TreeNode = Nothing
        Dim NoFilho As TreeNode = Nothing
        Dim strTitulo As String = "Cliente"

        'define algumas constanes e variaveis usadas
        Dim nomePrincipal As String = String.Empty
        Dim nomeFilho As String = String.Empty
        Dim strClientName As String = ""

        'retorna as tabelas do esquema
        tvwDados.Nodes.Clear()
        'inclui o node raiz
        NoRaiz = tvwDados.Nodes.Add(key:="Root", text:=strTitulo, imageIndex:=0, selectedImageIndex:=0)

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim strVerificaNull As String = String.Empty
        Dim strRegsOld As String = String.Empty

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String

            str = "Select DISTINCT * From tbCliente Order By ClienteNome"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                strClientName = dr("ClienteNome").ToString

                If strRegsOld <> strClientName Then
                    NoPrincipal = NoRaiz.Nodes.Add(key:="Table", text:=strClientName, imageIndex:=2, selectedImageIndex:=2)
                    strRegsOld = strClientName
                End If

            End While

            conexaoAccess.Close()

            'expande todos os nós
            tvwDados.ExpandAll()


        Catch ex As Exception
            Call GeraLog("[SelectUser] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.UsuarioNaoEncontrado

    End Function

    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click
        'retrai todos os nós
        tvwDados.CollapseAll()
    End Sub

    Private Sub frmUpdateUser_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        cmbOperadora.Items.Add("Vivo")
        cmbOperadora.Items.Add("TIM")
        cmbOperadora.Items.Add("OI")
        cmbOperadora.Items.Add("Claro")
        cmbOperadora.Items.Add("Outra")
        'Popula a TreeView
        Call PreencheTreeView()
    End Sub
    '------------   Preenche os texts box com os dados do usuário escolhido -------------------------


    '--------------------------  Preenche a TreeView ------------------------------------------------

    Private Function SelectUser(ByVal strClientName As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim strVerificaNull As String = String.Empty

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String

            str = "Select * From tbCliente Where ClienteNome = '" + strClientName.Trim + "'"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()


                If Not IsDBNull(dr("ClienteID".ToString)) Then txtID.Text = dr("ClienteID".ToString)
                If Not IsDBNull(dr("ClienteCodigoInterno".ToString)) Then txtCodIntCli.Text = dr("ClienteCodigoInterno".ToString)
                If Not IsDBNull(dr("ClienteEmail".ToString)) Then txtMail.Text = dr("ClienteEmail".ToString)
                If Not IsDBNull(dr("ClienteNome".ToString)) Then txtCliNome.Text = dr("ClienteNome".ToString)
                If Not IsDBNull(dr("ClienteContato".ToString)) Then txtContato.Text = dr("ClienteContato".ToString)
                If Not IsDBNull(dr("ClienteTelefoneFixo".ToString)) Then txtTelFixo.Text = dr("ClienteTelefoneFixo".ToString)
                If Not IsDBNull(dr("ClienteCelular".ToString)) Then txtCel.Text = dr("ClienteCelular".ToString)
                If Not IsDBNull(dr("ClienteCEP".ToString)) Then txtCep.Text = dr("ClienteCEP".ToString)
                If Not IsDBNull(dr("ClienteNomeRua".ToString)) Then txtRua.Text = dr("ClienteNomeRua".ToString)
                If Not IsDBNull(dr("ClienteNumeroRua".ToString)) Then txtNumero.Text = dr("ClienteNumeroRua".ToString)
                If Not IsDBNull(dr("ClienteComplementoRua".ToString)) Then txtComplemento.Text = dr("ClienteComplementoRua".ToString)
                If Not IsDBNull(dr("ClienteNomeBairro".ToString)) Then txtBairro.Text = dr("ClienteNomeBairro".ToString)
                If Not IsDBNull(dr("ClienteCidade".ToString)) Then txtCidade.Text = dr("ClienteCidade".ToString)
                If Not IsDBNull(dr("ClienteUF".ToString)) Then txtUF.Text = dr("ClienteUF".ToString)

                rbSexoF.Checked = False
                rbSexoM.Checked = False

                If dr("ClienteSexo").ToString = "M" Then
                    rbSexoM.Checked = True
                Else
                    rbSexoM.Checked = False
                End If

                If dr("ClienteSexo").ToString = "F" Then
                    rbSexoF.Checked = True
                Else
                    rbSexoF.Checked = False
                End If

                cmbOperadora.SelectedIndex = cmbOperadora.FindString(dr("ClienteOperadora".ToString))

                Try
                    If CBool(dr("ClienteWatsApp").ToString) = True Then
                        cbWatsApp.Checked = True
                    Else
                        cbWatsApp.Checked = False
                    End If
                Catch ex As Exception

                End Try


            End While

            conexaoAccess.Close()


        Catch ex As Exception
            Call GeraLog("[frmUpdateUser] (SelectUser) (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.UsuarioNaoEncontrado

    End Function

    Private Sub pSave_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseDown
        Call PosXY(pSave.Location.X + 5, pSave.Location.Y + 5, pSave)
    End Sub

    Private Sub pSave_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseUp
        Call PosXY(pSave.Location.X - 5, pSave.Location.Y - 5, pSave)

        If so.UserEditarUsuario = False And so.UserAdmin = False Then
            MsgBox("Você não tem permissão para continuar.", MsgBoxStyle.Critical, "Erro") : Exit Sub
        End If

        If txtID.Text = "" Then MsgBox("Selecione um cliente primeiro", MsgBoxStyle.Critical) : Exit Sub
        lblWait.Visible = True
        Call UpdateClient()
        'Atualiza a TreView
        Call PreencheTreeView()

        lblWait.Visible = False
    End Sub


    Private Sub UpdateClient()

        Dim iRet As Integer

        iRet = UpdateTblClient( _
                                  txtID.Text _
                                 , txtCodIntCli.Text _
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
                                 , txtContato.Text _
                                 )

        If iRet <> CodigoRetorno.Sucesso Then
            Call GeraLog("[frmUpdateCliente] (UpdateClient) -> Código do erro: " + iRet.ToString)
            MsgBox(iRet.ToString + ": " + TrataRetorno(iRet), MsgBoxStyle.Critical)
            Exit Sub
        Else
            so.ClearTextBox(Me)
            txtCep.Text = ""
            cmbOperadora.Text = ""
            cbWatsApp.Checked = False
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        End If

    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub


    Private Sub picDrop_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles picDrop.MouseDown
        Call PosXY(picDrop.Location.X + 5, picDrop.Location.Y + 5, picDrop)
    End Sub

    Private Sub picDrop_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles picDrop.MouseUp
        Call PosXY(picDrop.Location.X - 5, picDrop.Location.Y - 5, picDrop)
        Dim iRet As Integer
        Dim bVerificaOSAberta As Boolean

        If so.UserExcluirUsuario = False And so.UserAdmin = False Then
            MsgBox("Você não tem permissão para continuar.", MsgBoxStyle.Critical, "Erro") : Exit Sub
        End If

        If txtID.Text = "" Then MsgBox("Selecione um Cliente primeiro", MsgBoxStyle.Critical) : Exit Sub

        If MsgBox("Tem Certeza que deseja excluir este registro?", MsgBoxStyle.YesNo, "Excluir Registro") = MsgBoxResult.Yes Then
            'Verifica se Cliente já tem ou teve uma OS aberta. Se tiver não permite excluir

            iRet = GetOSCli(txtCodIntCli.Text, bVerificaOSAberta)

            If iRet <> CodigoRetorno.Sucesso Then
                MsgBox("Ocorreu um Erro lendo o status deste Cliente. Tente novamente mais tarde ou contate o suporte.", MsgBoxStyle.Critical) : Exit Sub
            End If

            If bVerificaOSAberta = True Then
                If MsgBox("Atenção este Cliente tem Ordem de Serviço aberta. Excluir assim mesmo??", MsgBoxStyle.YesNo, "Excluir Registro") = MsgBoxResult.No Then
                    Exit Sub
                End If
            End If

            'Se não existir OS aberta pode excluir o regisrto
            iRet = DropClient(txtID.Text)

        Else
            Exit Sub
        End If

        If iRet <> CodigoRetorno.Sucesso Then

            'Limpa todos os campos

            so.ClearTextBox(Me)
            cbWatsApp.Checked = False
            cmbOperadora.Text = ""
            rbSexoM.Checked = False
            rbSexoF.Checked = False

            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        End If

        'Atualiza a TreView
        Call PreencheTreeView()

    End Sub

    '----------------------------------------------

    Private Sub UpdateUSer()
        'Dim iRet As Integer

        'If txtSenha.Text = "" Then MsgBox("Verifique o campo [Senha]", MsgBoxStyle.Critical, "") : Exit Sub
        'If txtNome.Text = "" Then MsgBox("Verifique os campo [Nome Login]", MsgBoxStyle.Critical, "") : Exit Sub
        'If txtCodIdentUser.Text = "" Then MsgBox("Verifique os campo [Código de Identificação]", MsgBoxStyle.Critical, "") : Exit Sub

        'iRet = UpdateTblUser( _
        '                         txtUserID.Text, _
        '                         txtNome.Text, _
        '                         txtCodIdentUser.Text, _
        '                         criptografar(txtSenha.Text), _
        '                         chkAdmin.CheckState, _
        '                         chkAcessaFinanc.CheckState, _
        '                         chkAbriOS.CheckState, _
        '                         chkFecharOS.CheckState, _
        '                         chkConfigSis.CheckState, _
        '                         chkCriaUser.CheckState, _
        '                         chkExcluiUser.CheckState, _
        '                         chkEditaUser.CheckState, _
        '                         ckControleEstoque.CheckState, _
        '                         chkConsultarOS.CheckState, _
        '                         chkUserTecnico.CheckState _
        '                         )

        'lblWait.Visible = False

        'If iRet <> CodigoRetorno.Sucesso Then
        '    Call GeraLog("[UpdateUSer] Código do erro: " + TrataRetorno(iRet))
        '    MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        'Else
        '    MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        'End If

    End Sub



    Private Sub pSave_Click(sender As System.Object, e As System.EventArgs) Handles pSave.Click

    End Sub

    Private Sub rbSexoM_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbSexoM.CheckedChanged
        ClienteSexo = "M"
    End Sub

    Private Sub rbSexoF_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles rbSexoF.CheckedChanged
        ClienteSexo = "F"
    End Sub

    Private Sub picDrop_Click(sender As System.Object, e As System.EventArgs) Handles picDrop.Click

    End Sub
End Class