'Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports ServiceControl.ClsProperties

Public Class frmUpdateFornecedor

    Private Sub tvwDados_AfterSelect(sender As System.Object, e As System.Windows.Forms.TreeViewEventArgs)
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
        Dim strTitulo As String = "Fornecedor"
        Dim strContato As String = ""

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
        Dim strID As String = ""
        Dim strIDOld As String = ""

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String

            str = "Select DISTINCT * From tblFornecedor Order By FornecedorNomeFantasia"
            'str = "SELECT * From tblFornecedor LEFT JOIN tblFornecdorContato ON (tblFornecedor.FornecedorID = tblFornecdorContato.FornecedorID) Order By FornecedorNomeFantasia ASC"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                strClientName = dr("FornecedorNomeFantasia").ToString
                strID = dr("FornecedorID").ToString

                'Nó pai
                If strRegsOld <> strClientName Then
                    'Me.tvwDados.Nodes.Add("plaInfo.PlaConta", "plaInfo.PlaDescr")

                    NoPrincipal = NoRaiz.Nodes.Add(key:="Table", text:=strClientName, imageIndex:=2, selectedImageIndex:=2)
                    strRegsOld = strClientName

                    'strID = dr("FornecedorID").ToString
                    'strIDOld = strID

                End If

                ''Nó filho
                'If strID = strIDOld Then
                '    nomeFilho = dr("FornecedorNomeContato").ToString
                '    If nomeFilho <> "" Then NoFilho = NoPrincipal.Nodes.Add(key:="Column", text:=nomeFilho, imageIndex:=4, selectedImageIndex:=4)

                'End If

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


    Private Sub frmUpdateUser_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        'Popula a TreeView
        Call PreencheTreeView()
    End Sub
    '------------   Preenche os texts box com os dados do usuário escolhido -------------------------


    '--------------------------  Preenche a TreeView ------------------------------------------------

    Private Function SelectFornecedor(ByVal strClientName As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim strVerificaNull As String = String.Empty

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String

            str = "Select * From tblFornecedor Where FornecedorNomeFantasia = '" + strClientName.Trim + "'"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                If Not IsDBNull(dr("FornecedorID".ToString)) Then txtFornecedorID.Text = dr("FornecedorID".ToString)
                If Not IsDBNull(dr("FornecedorNomeFantasia".ToString)) Then txtNomeFantasia.Text = dr("FornecedorNomeFantasia".ToString)
                If Not IsDBNull(dr("FornecedorEmail".ToString)) Then txtMailFornecedor.Text = dr("FornecedorEmail".ToString)
                If Not IsDBNull(dr("FornecedorTelefone1".ToString)) Then txtTel1.Text = dr("FornecedorTelefone1".ToString)
                If Not IsDBNull(dr("FornecedorTelefone2".ToString)) Then txtTel2.Text = dr("FornecedorTelefone2".ToString)
                If Not IsDBNull(dr("FornecedorCNPJ".ToString)) Then txtCNPJ.Text = dr("FornecedorCNPJ".ToString)
                If Not IsDBNull(dr("FornecedorIE".ToString)) Then txtInscEstadual.Text = dr("FornecedorIE".ToString)
                If Not IsDBNull(dr("FornecedorIM".ToString)) Then txtIM.Text = dr("FornecedorIM".ToString)
                If Not IsDBNull(dr("FornecedorCEP".ToString)) Then txtCep.Text = dr("FornecedorCEP".ToString)
                If Not IsDBNull(dr("FornecedorNomeRua".ToString)) Then txtRua.Text = dr("FornecedorNomeRua".ToString)
                If Not IsDBNull(dr("FornecedorNumeroRua".ToString)) Then txtNumero.Text = dr("FornecedorNumeroRua".ToString)
                If Not IsDBNull(dr("FornecedorComplementoRua".ToString)) Then txtComplemento.Text = dr("FornecedorComplementoRua".ToString)
                If Not IsDBNull(dr("FornecedorBairro".ToString)) Then txtBairro.Text = dr("FornecedorBairro".ToString)
                If Not IsDBNull(dr("FornecedorCidade".ToString)) Then txtCidade.Text = dr("FornecedorCidade".ToString)
                If Not IsDBNull(dr("FornecedorUF".ToString)) Then txtUF.Text = dr("FornecedorUF".ToString)
            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[frmUpdateFornecedor] (SelectFornecedor) (Exception) -> " + ex.ToString)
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

        If txtFornecedorID.Text = "" Then MsgBox("Selecione um fornecedor primeiro", MsgBoxStyle.Critical) : Exit Sub
        lblWait.Visible = True
        Call UpdateFornecedor()
        ''Atualiza a TreView
        Call PreencheTreeView()

        lblWait.Visible = False
    End Sub


    Private Sub UpdateClient()

        'Dim iRet As Integer

        'iRet = UpdateTblClient( _
        '                          txtID.Text _
        '                         , txtCodIntCli.Text _
        '                         , txtRua.Text _
        '                         , txtBairro.Text _
        '                         , txtCep.Text _
        '                         , txtUF.Text _
        '                         , txtNumero.Text _
        '                         , txtCidade.Text _
        '                         , txtComplemento.Text _
        '                         , txtMail.Text _
        '                         , txtCliNome.Text _
        '                         , txtTelFixo.Text _
        '                         , txtCel.Text _
        '                         , cmbOperadora.Text _
        '                         , cbWatsApp.CheckState _
        '                         , ClienteSexo _
        '                         , txtContato.Text _
        '                         )

        'If iRet <> CodigoRetorno.Sucesso Then
        '    Call GeraLog("[frmUpdateCliente] (UpdateClient) -> Código do erro: " + iRet.ToString)
        '    MsgBox(iRet.ToString + ": " + TrataRetorno(iRet), MsgBoxStyle.Critical)
        '    Exit Sub
        'Else
        '    so.ClearTextBox(Me)
        '    txtCep.Text = ""
        '    cmbOperadora.Text = ""
        '    cbWatsApp.Checked = False
        '    MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        'End If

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
        ' Dim bPodeExcluir As Boolean

        If so.UserExcluirUsuario = False And so.UserAdmin = False Then
            MsgBox("Você não tem permissão para continuar.", MsgBoxStyle.Critical, "Erro") : Exit Sub
        End If

        If txtFornecedorID.Text = "" Then MsgBox("Selecione um fornecedor primeiro", MsgBoxStyle.Critical) : Exit Sub

        If MsgBox("Tem Certeza que deseja excluir este registro?", MsgBoxStyle.YesNo, "Excluir Registro") = MsgBoxResult.Yes Then

            ' iRet = ConsultaUsuario(txtUserID.Text, bPodeExcluir)
            iRet = DropFornecedor(txtFornecedorID.Text)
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


    Private Sub tvwDados_AfterSelect_1(sender As System.Object, e As System.Windows.Forms.TreeViewEventArgs) Handles tvwDados.AfterSelect
        'obtem o item selecionado
        Dim itemSelecionado As String = tvwDados.SelectedNode.ToString
        Dim iRet As Integer

        'remove a string TreeNode
        itemSelecionado = itemSelecionado.Replace("TreeNode: ", "")

        'verifica se o item é nulo
        If (e.Node.Parent IsNot Nothing) Then
            'verifica o tipo do no
            If (e.Node.Parent.GetType() Is GetType(TreeNode)) Then
                If e.Node.Parent.Text = "Column" Then
                    'mostra o nome da tabela e da coluna selecionada
                    MessageBox.Show(e.Node.Parent.Text + "." + itemSelecionado)
                Else
                    'mostra so o nome da tabela
                    'MessageBox.Show(itemSelecionado)
                    iRet = SelectFornecedor(itemSelecionado)

                    If txtFornecedorID.Text <> "" Then
                        Call PreencheTreeViewII(txtFornecedorID.Text)
                    End If

                End If

            End If
        End If

    End Sub



    Private Sub frmUpdateFornecedor_Resize(sender As Object, e As System.EventArgs) Handles Me.Resize
        Try
            tvwDados.Height = Me.Height / 2 - 30
            tvContato.Height = Me.Height / 2 + 30

            tvContato.Top = tvwDados.Height - 30

        Catch ex As Exception

        End Try
    End Sub

    Private Function PreencheTreeViewII(ByVal strCodContato As String) As Integer

        'define os nodes que iremos usar no treeview
        Dim NoRaiz As TreeNode = Nothing
        Dim NoPrincipal As TreeNode = Nothing
        Dim NoFilho As TreeNode = Nothing
        Dim strTitulo As String = "Contato"
        Dim strContato As String = ""

        'define algumas constanes e variaveis usadas
        Dim nomePrincipal As String = String.Empty
        Dim nomeFilho As String = String.Empty
        Dim strClientName As String = ""

        txtContato.Text = ""
        txtFornecedorRamal.Text = ""
        txtFornecedorCel.Text = ""
        txtMail.Text = ""

        'retorna as tabelas do esquema
        tvContato.Nodes.Clear()
        'inclui o node raiz
        NoRaiz = tvContato.Nodes.Add(key:="Root", text:=strTitulo, imageIndex:=0, selectedImageIndex:=0)

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim strVerificaNull As String = String.Empty
        Dim strRegsOld As String = String.Empty
        Dim strID As String = ""
        Dim strIDOld As String = ""

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String

            str = "Select * From tblFornecdorContato Where FornecedorID = " + strCodContato + " Order By FornecedorNomeContato"
            'str = "SELECT * From tblFornecedor LEFT JOIN tblFornecdorContato ON (tblFornecedor.FornecedorID = tblFornecdorContato.FornecedorID) Order By FornecedorNomeFantasia ASC"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                strClientName = dr("FornecedorNomeContato").ToString
                strID = dr("FornecedorID").ToString

                'Nó pai
                If strRegsOld <> strClientName Then
                    'Me.tvwDados.Nodes.Add("plaInfo.PlaConta", "plaInfo.PlaDescr")

                    NoPrincipal = NoRaiz.Nodes.Add(key:="Table", text:=strClientName, imageIndex:=4, selectedImageIndex:=4)
                    strRegsOld = strClientName

                End If

            End While

            conexaoAccess.Close()

            'expande todos os nós
            tvContato.ExpandAll()


        Catch ex As Exception
            Call GeraLog("[SelectUser] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.UsuarioNaoEncontrado

    End Function

    Private Sub tvContato_AfterSelect(sender As System.Object, e As System.Windows.Forms.TreeViewEventArgs) Handles tvContato.AfterSelect
        'obtem o item selecionado
        Dim itemSelecionado As String = tvContato.SelectedNode.ToString
        Dim iRet As Integer

        'remove a string TreeNode
        itemSelecionado = itemSelecionado.Replace("TreeNode: ", "")

        'verifica se o item é nulo
        If (e.Node.Parent IsNot Nothing) Then
            'verifica o tipo do no
            If (e.Node.Parent.GetType() Is GetType(TreeNode)) Then
                If e.Node.Parent.Text = "Column" Then
                    'mostra o nome da tabela e da coluna selecionada
                    ' MessageBox.Show(e.Node.Parent.Text + "." + itemSelecionado)
                Else
                    'mostra so o nome da tabela
                    'MessageBox.Show(itemSelecionado)
                    If txtFornecedorID.Text <> "" Then iRet = SelectContato(txtFornecedorID.Text, itemSelecionado)

                End If

            End If
        End If
    End Sub

    Private Function SelectContato(ByVal strContatoID As String, ByVal strContatoSelecionado As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim strVerificaNull As String = String.Empty

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String
            Dim strTemp As String = ""

            str = "Select * From tblFornecdorContato Where FornecedorID  = " + strContatoID + " And FornecedorNomeContato = '" + strContatoSelecionado + "'"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()

                System.Windows.Forms.Application.DoEvents()

                txtContato.Text = dr("FornecedorNomeContato".ToString)
                txtFornecedorRamal.Text = dr("FornecedorRamal".ToString)
                txtFornecedorCel.Text = dr("FornecedorCelular".ToString)
                txtMail.Text = dr("FornecedorEmail".ToString)
                txtContatoID.Text = dr("ContatoID".ToString)

            End While

            strTemp = cmd.CommandText

            conexaoAccess.Close()

            Call GeraLog("Query -> " + strTemp)

        Catch ex As Exception
            Call GeraLog("[frmUpdateFornecedor] (SelectContato) (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.UsuarioNaoEncontrado

    End Function

    'UpdateFornecedor()
    Private Sub UpdateFornecedor()
        Dim iRet As Integer

        lblWait.Visible = True

        iRet = UpdateTblFornecedor( _
                                  txtFornecedorID.Text,
                                  txtNomeFantasia.Text, _
                                  txtTel1.Text, _
                                  txtTel2.Text, _
                                  txtMailFornecedor.Text,
                                  txtCNPJ.Text, _
                                  txtInscEstadual.Text, _
                                  txtIM.Text, _
                                  txtRua.Text,
                                  txtNumero.Text,
                                  txtCep.Text,
                                  txtComplemento.Text,
                                  txtBairro.Text,
                                  txtCidade.Text,
                                  txtUF.Text
                                 )

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical, "")
            Exit Sub
        Else
            txtContato.Text = ""
            txtFornecedorRamal.Text = ""
            txtFornecedorCel.Text = ""
            txtMail.Text = ""

            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information, "")
        End If
        'Limpa a tela
        ' so.ClearTextBox(Me)

        '==================================================================================================================

        lblWait.Visible = False


    End Sub

    Private Sub picAdd_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles picAdd.MouseDown
        Call PosXY(picAdd.Location.X + 5, picAdd.Location.Y + 5, picAdd)
    End Sub

    Private Sub picAdd_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles picAdd.MouseUp
        Call PosXY(picAdd.Location.X - 5, picAdd.Location.Y - 5, picAdd)
        Call AddContato() ' Adiciona um contato
    End Sub

    Private Sub picDellCont_Click(sender As System.Object, e As System.EventArgs) Handles picDellCont.Click

    End Sub

    Private Sub picDellCont_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles picDellCont.MouseDown
        Call PosXY(picDellCont.Location.X + 5, picDellCont.Location.Y + 5, picDellCont)
    End Sub

    Private Sub picDellCont_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles picDellCont.MouseUp
        Call PosXY(picDellCont.Location.X - 5, picDellCont.Location.Y - 5, picDellCont)
        Dim iRet As Integer
        ' Dim bPodeExcluir As Boolean

        If so.UserExcluirUsuario = False And so.UserAdmin = False Then
            MsgBox("Você não tem permissão para continuar.", MsgBoxStyle.Critical, "Erro") : Exit Sub
        End If

        If txtContato.Text = "" Then MsgBox("Selecione um contato do fornecedor primeiro", MsgBoxStyle.Critical) : Exit Sub

        If MsgBox("Tem Certeza que deseja excluir este registro?", MsgBoxStyle.YesNo, "Excluir Registro") = MsgBoxResult.Yes Then

            ' iRet = ConsultaUsuario(txtUserID.Text, bPodeExcluir)
            iRet = DropFornecedorContato(txtContatoID.Text)
        Else
            Exit Sub
        End If


        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        End If

        'Atualiza a TreView
        'Call PreencheTreeView()
    End Sub

    Private Sub picSaveCont_Click(sender As System.Object, e As System.EventArgs) Handles picSaveCont.Click

    End Sub

    Private Sub picSaveCont_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles picSaveCont.MouseDown
        Call PosXY(picSaveCont.Location.X + 5, picSaveCont.Location.Y + 5, picSaveCont)
    End Sub

    Private Sub picSaveCont_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles picSaveCont.MouseUp
        Call PosXY(picSaveCont.Location.X - 5, picSaveCont.Location.Y - 5, picSaveCont)
        Call UpdateFornecedorContato()
    End Sub

    Private Sub UpdateFornecedorContato()

        If so.UserEditarUsuario = False And so.UserAdmin = False Then
            MsgBox("Você não tem permissão para continuar.", MsgBoxStyle.Critical, "Erro") : Exit Sub
        End If

        If txtContatoID.Text = "" Then MsgBox("Selecione um contato do fornecedor antes de editar", MsgBoxStyle.Critical) : Exit Sub

        If txtContato.Text = "" Then MsgBox("Selecione um nome para o contato", MsgBoxStyle.Critical) : Exit Sub


        Dim iRet As Integer = UpdateFornecdorContato(txtContatoID.Text _
                                                   , txtContato.Text _
                                                   , txtFornecedorRamal.Text _
                                                   , txtFornecedorCel.Text _
                                                   , txtMail.Text)


        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information)
        End If
    End Sub



    Private Function AddContato() As Integer
        Dim iRet As Integer
        Dim strNomeEncontrado As String = ""

        If so.UserEditarUsuario = False And so.UserAdmin = False Then
            MsgBox("Você não tem permissão para continuar.", MsgBoxStyle.Critical, "Erro")
            Return CodigoRetorno.UsuarioNaoEncontrado
        End If

        If txtFornecedorID.Text = "" Then
            MsgBox("Selecione um fornecedor antes de inserir um contato.", MsgBoxStyle.Critical, "Erro")
            Return CodigoRetorno.ParametroInvalido
        End If

        If txtContatoID.Text <> "" Then
            iRet = SelectContatoFornecedor(txtContatoID.Text, strNomeEncontrado)
            If strNomeEncontrado = txtContato.Text Then MsgBox("Este contato só pode ser editado ou exclúido.", MsgBoxStyle.Critical) : Return 0

        End If

        iRet = InsertIntoTblFornecdorContato(txtFornecedorID.Text, txtContato.Text, txtFornecedorRamal.Text, txtFornecedorCel.Text, txtMail.Text)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Exclamation)
        End If

        Call PreencheTreeViewII(txtFornecedorID.Text)

        Return CodigoRetorno.Sucesso
    End Function

    Private Sub tvwDados_Click(sender As Object, e As System.EventArgs) Handles tvwDados.Click
        txtContato.Text = ""
        txtFornecedorRamal.Text = ""
        txtFornecedorCel.Text = ""
        txtMail.Text = ""
    End Sub

    Private Sub picDrop_Click(sender As System.Object, e As System.EventArgs) Handles picDrop.Click

    End Sub

    Private Sub pSave_Click(sender As System.Object, e As System.EventArgs) Handles pSave.Click

    End Sub

    Private Sub picAdd_Click(sender As System.Object, e As System.EventArgs) Handles picAdd.Click

    End Sub
End Class