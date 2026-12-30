'Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports ServiceControl.ClsProperties

Public Class frmUpdateUser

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
        Dim strTitulo As String = "Usuários"

        'define algumas constanes e variaveis usadas
        Dim nomePrincipal As String = String.Empty
        Dim nomeFilho As String = String.Empty
        Dim strUserName As String = ""

        'retorna as tabelas do esquema
        tvwDados.Nodes.Clear()
        'inclui o node raiz
        NoRaiz = tvwDados.Nodes.Add(key:="Root", text:=strTitulo, imageIndex:=0, selectedImageIndex:=0)

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim strVerificaNull As String = String.Empty

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String

            str = "Select * From tblUsuarios Order By usuarioNome ASC"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                strUserName = dr("usuarioNome").ToString
                NoPrincipal = NoRaiz.Nodes.Add(key:="Table", text:=strUserName, imageIndex:=2, selectedImageIndex:=2)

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
        'Popula a TreeView
        Call PreencheTreeView()
    End Sub
    '------------   Preenche os texts box com os dados do usuário escolhido -------------------------


    '--------------------------  Preenche a TreeView ------------------------------------------------

    Private Function SelectUser(ByVal strUserName As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim strVerificaNull As String = String.Empty

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String

            str = "Select * From tblUsuarios Where usuarioNome = '" + strUserName.Trim + "'"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                txtUserID.Text = dr("usuarioID".ToString)
                txtNome.Text = dr("usuarioNome").ToString
                txtCodIdentUser.Text = dr("usuarioCodigoInterno").ToString

                'If chkVerSenha.Checked = True Then
                txtSenha.Text = criptografar(dr("usuarioSenha").ToString)
                'Else
                'txtSenha.Text = dr("usuarioSenha").ToString
                'End If

                '-----------------------------------------------------------------------------------------
                If dr("UserTecnico").ToString <> vbNullString Then
                    chkUserTecnico.Checked = CBool(dr("UserTecnico").ToString)
                Else
                    chkUserTecnico.Checked = False
                End If
                '-----------------------------------------------------------------------------------------
                If dr("userPermiteFecharOS").ToString <> vbNullString Then
                    chkFecharOS.Checked = CBool(dr("userPermiteFecharOS").ToString)
                Else
                    chkFecharOS.Checked = False
                End If
                '-----------------------------------------------------------------------------------------
                If dr("UserPermiteConsultarOS").ToString <> vbNullString Then
                    chkConsultarOS.Checked = CBool(dr("UserPermiteConsultarOS").ToString)
                Else
                    chkConsultarOS.Checked = False
                End If

                '-----------------------------------------------------------------------------------------
                If dr("userPermiteConfigSistema").ToString <> vbNullString Then
                    chkConfigSis.Checked = CBool(dr("userPermiteConfigSistema").ToString)
                Else
                    chkConfigSis.Checked = False
                End If
                '-----------------------------------------------------------------------------------------
                If dr("userPermiteAbrirOS").ToString <> vbNullString Then
                    chkAbriOS.Checked = CBool(dr("userPermiteAbrirOS").ToString)
                Else
                    chkAbriOS.Checked = False
                End If
                '-----------------------------------------------------------------------------------------
                If dr("userPermiteFinanceiro").ToString <> vbNullString Then
                    chkAcessaFinanc.Checked = CBool(dr("userPermiteFinanceiro").ToString)
                Else
                    chkAcessaFinanc.Checked = False
                End If
                '-----------------------------------------------------------------------------------------
                If dr("UserControleEstoque").ToString <> vbNullString Then
                    ckControleEstoque.Checked = CBool(dr("UserControleEstoque").ToString)
                Else
                    ckControleEstoque.Checked = False
                End If

                '-----------------------------------------------------------------------------------------
                If dr("UserPermiteCriarUsuario").ToString <> vbNullString Then
                    chkCriaUser.Checked = CBool(dr("UserPermiteCriarUsuario").ToString)
                Else
                    chkCriaUser.Checked = False
                End If
                '-----------------------------------------------------------------------------------------
                If dr("userAdmin").ToString <> vbNullString Then
                    chkAdmin.Checked = (CBool(dr("userAdmin").ToString))
                Else
                    chkAdmin.Checked = False
                End If
                '-----------------------------------------------------------------------------------------
                If dr("UserPermiteApagarUsuario").ToString <> vbNullString Then
                    chkExcluiUser.Checked = CBool(dr("UserPermiteApagarUsuario").ToString)
                Else
                    chkExcluiUser.Checked = False

                End If

                '-----------------------------------------------------------------------------------------
                If dr("UserPermiteEditarUsuario").ToString <> vbNullString Then
                    chkEditaUser.Checked = CBool(dr("UserPermiteEditarUsuario").ToString)
                Else
                    chkEditaUser.Checked = False
                End If

            End While

            conexaoAccess.Close()


        Catch ex As Exception
            Call GeraLog("[frmUpdateUser] (SelectUser) (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.UsuarioNaoEncontrado

    End Function

    Private Sub chkVerSenha_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles chkVerSenha.CheckedChanged
        If chkVerSenha.Checked = True Then
            criptografar(txtSenha.Text)
        Else
            criptografar(txtSenha.Text)

        End If
    End Sub

    Private Sub pSave_Invalidated(sender As Object, e As System.Windows.Forms.InvalidateEventArgs) Handles pSave.Invalidated

    End Sub

    Private Sub pSave_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseDown
        Call PosXY(pSave.Location.X + 5, pSave.Location.Y + 5, pSave)
    End Sub

    Private Sub pSave_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseUp
        Call PosXY(pSave.Location.X - 5, pSave.Location.Y - 5, pSave)

        If so.UserEditarUsuario = False And so.UserAdmin = False Then
            MsgBox("Você não tem permissão para continuar.", MsgBoxStyle.Critical, "Erro") : Exit Sub
        End If

        If txtUserID.Text = "" Then MsgBox("Selecione um usuário primeiro", MsgBoxStyle.Critical) : Exit Sub
        lblWait.Visible = True
        Call UpdateUSer()
        'Atualiza a TreView
        Call PreencheTreeView()

    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub

    Private Sub picDrop_EnabledChanged(sender As Object, e As System.EventArgs) Handles picDrop.EnabledChanged

    End Sub


    Private Sub picDrop_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles picDrop.MouseDown
        Call PosXY(picDrop.Location.X + 5, picDrop.Location.Y + 5, picDrop)
    End Sub

    Private Sub picDrop_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles picDrop.MouseUp
        Call PosXY(picDrop.Location.X - 5, picDrop.Location.Y - 5, picDrop)
        Dim iRet As Integer
        ' Dim bPodeExcluir As Boolean

        If so.UserExcluirUsuario = False And so.UserAdmin = False Then
            MsgBox("Você não tem permissão para continuar.", MsgBoxStyle.Critical, "Erro") : Exit Sub
        End If

        If txtUserID.Text = "" Then MsgBox("Selecione um usuário primeiro", MsgBoxStyle.Critical) : Exit Sub

        If MsgBox("Tem Certeza que deseja excluir este registro?", MsgBoxStyle.YesNo, "Excluir Registro") = MsgBoxResult.Yes Then

            ' iRet = ConsultaUsuario(txtUserID.Text, bPodeExcluir)
            iRet = DropUser(txtUserID.Text)
        Else
            Exit Sub
        End If


        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        End If

        'Atualiza a TreView
        Call PreencheTreeView()


    End Sub

    '----------------------------------------------

    Private Sub UpdateUSer()
        Dim iRet As Integer

        If txtSenha.Text = "" Then MsgBox("Verifique o campo [Senha]", MsgBoxStyle.Critical, "") : Exit Sub
        If txtNome.Text = "" Then MsgBox("Verifique os campo [Nome Login]", MsgBoxStyle.Critical, "") : Exit Sub
        If txtCodIdentUser.Text = "" Then MsgBox("Verifique os campo [Código de Identificação]", MsgBoxStyle.Critical, "") : Exit Sub

        iRet = UpdateTblUser( _
                                 txtUserID.Text, _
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

        lblWait.Visible = False

        If iRet <> CodigoRetorno.Sucesso Then
            Call GeraLog("[UpdateUSer] Código do erro: " + TrataRetorno(iRet))
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        End If

    End Sub

    Private Sub pSave_Click(sender As System.Object, e As System.EventArgs) Handles pSave.Click

    End Sub

    Private Sub picDrop_Click(sender As System.Object, e As System.EventArgs) Handles picDrop.Click

    End Sub

    Private Sub chkAdmin_CheckedChanged_1(sender As System.Object, e As System.EventArgs) Handles chkAdmin.CheckedChanged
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

End Class