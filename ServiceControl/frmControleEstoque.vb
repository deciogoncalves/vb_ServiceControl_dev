Imports System
Imports System.IO
Imports System.IO.File 'Fornece métodos estáticos para criar , copiar , mover e abrir arquivos. 
Imports System.IO.Directory 'Expõe métodos estáticos para criar , mover , enumerar diretórios e subdiretórios.
Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports ServiceControl.ClsProperties

Public Class frmControleEstoque

    Dim bAbort As Boolean = False
    Dim PrimeiroClique As Boolean
    Dim ImagemSelecionada As Boolean


    Private Function SelectFornecedor(ByVal strSearch As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        Dim str As String

        str = "SELECT * From tblFornecedor WHERE FornecedorID LIKE '%" + strSearch + "%' or FornecedorCNPJ LIKE '%" + strSearch + "%' or FornecedorNomeFantasia LIKE '%" + strSearch + "%'"

        Try

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                DataGridView1.Rows.Add( _
                                       dr("FornecedorID").ToString, _
                                       dr("FornecedorNomeFantasia").ToString, _
                                       dr("FornecedorNomeRua").ToString + ", nº " + dr("FornecedorNumeroRua").ToString, _
                                       dr("FornecedorBairro").ToString, _
                                       dr("FornecedorTelefone1").ToString, _
                                       dr("FornecedorTelefone2").ToString, _
                                       dr("FornecedorEmail").ToString _
                                       )

            End While
            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog(str)
            Call GeraLog("[SelectFornecedor] (exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Sub ZebrarGrid(ByVal DataGrid As DataGridView)
        For Each Linha As DataGridViewRow In DataGrid.Rows
            If (Linha.Index Mod 2) = 0 Then
                For colunas As Integer = 0 To (DataGrid.ColumnCount - 1)
                    Linha.Cells(colunas).Style.BackColor = Color.LightGray 'defina a cor desejada.
                Next
            End If
        Next
    End Sub

    Private Sub frmControleEstoque_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        DataGridView1.Rows.Clear()

        DataGridView1.DefaultCellStyle.Font = New Font("Tahoma", 12)

        '---inclui colunas no controle DataGridView---
        DataGridView1.Columns.Add("001", "Código Interno")
        DataGridView1.Columns.Add("002", "Empresa")
        DataGridView1.Columns.Add("003", "Endereço")


        Call PreencheComboCategoria()

        cmbCategoria.SelectedIndex = cmbCategoria.FindString("Geral")
        'Call Le_Categoria()' Não deu muito certo. Fica pra próxima

        Me.Text = so.NomeEmpresa
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

        Dim StrClienteID As String = String.Empty
        Try
            StrClienteID = DataGridView1.Rows(e.RowIndex).Cells(0).Value

            txtCodFornecedor.Text = so.FormataOS(DataGridView1.Rows(e.RowIndex).Cells(0).Value)
            txtFornecedor.Text = DataGridView1.Rows(e.RowIndex).Cells(1).Value

        Catch ex As Exception

        End Try
    End Sub

    Private Sub btAdd_Click(sender As System.Object, e As System.EventArgs) Handles btAdd.Click

        Dim iRet As Integer
        Dim bItemExiste As Boolean


        If txtCodFornecedor.Text = String.Empty And bAbort = False Then
            If MsgBox("Não foi selecionado um fornecedor. Continuar? " + vbCrLf + "Selecionando [OK] esta pergunta não será mais feita.", MsgBoxStyle.OkCancel, "Continuar sem selecionar fornecedor?") = MsgBoxResult.Ok Then
                bAbort = True
            Else
                MsgBox("Selecione um fornecedor", MsgBoxStyle.Information, "")
                Exit Sub
            End If

        End If

        If txtQtde.Text = String.Empty Then txtQtde.Text = "0"
        If txtEstoqueMin.Text = String.Empty Then txtEstoqueMin.Text = "0"
        If txtCodFornecedor.Text = String.Empty Then txtCodFornecedor.Text = "0"
        If txtGaveta.Text = String.Empty Then txtGaveta.Text = "0"

        iRet = VerificaItemEstoque(txtCodigo.Text, bItemExiste)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical, "Verifica Item Estoque")
            Exit Sub
        End If

        If bItemExiste = True Then
            MsgBox("Este item já existe no estoque e não pode ser adicionado", MsgBoxStyle.Critical, "Item já existe")
            Exit Sub
        End If

        '--------------------  Pega o ID da Categoria --------------------------------
        'InsertCategoriaDesc
        'LeCategoriaID
        Dim iCategoriaID As Integer

        iRet = LeCategoriaID(cmbCategoria.Text, iCategoriaID)

        If iCategoriaID = CodigoRetorno.RegistroNaoEncontrado Then 'Não encontrou nenhum registro
            iRet = InsertCategoriaDesc(cmbCategoria.Text) ' Cria um novo registro
            If iRet = CodigoRetorno.Sucesso Then iRet = LeCategoriaID(cmbCategoria.Text, iCategoriaID) 'Lê o ID do novo registro criado
        End If

        '-----------------------------------------------------------------------------

        If iRet = CodigoRetorno.Sucesso Then iRet = InsertIntoTblControleEstoque(txtDesc.Text, txtCodigo.Text, txtPrecoUnit.Text, CInt(txtQtde.Text), CInt(txtEstoqueMin.Text), CInt(txtCodFornecedor.Text), CInt(txtGaveta.Text), txtNotaFiscalNumero.Text, iCategoriaID)


        If iRet = CodigoRetorno.Sucesso Then
            If ImagemSelecionada = True Then 'Selecionou imagem do produto

                iRet = InserIntoTblEstoqueFoto(txtCodFornecedor.ToString, picFotoPro.Image) 'Salva foto do cliente na tabela do BD

                If iRet <> CodigoRetorno.Sucesso Then
                    Call GeraLog("[btAdd] (InserIntoTblEstoqueFoto) -> Código do erro: " + iRet.ToString)
                    MsgBox(iRet.ToString + ": " + TrataRetorno(iRet), MsgBoxStyle.Critical, "Erro Inserindo uma foto")
                    'Exit Sub
                End If
            End If
        End If

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical, "Erro")
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information, "Sucesso")

        End If

    End Sub

    Private Sub txtLocalizaFornecedor_Click(sender As Object, e As System.EventArgs) Handles txtLocalizaFornecedor.Click
        If PrimeiroClique = False Then txtLocalizaFornecedor.Text = ""
        PrimeiroClique = True
    End Sub

    Private Sub txtLocalizaFornecedor_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtLocalizaFornecedor.KeyPress
        txtLocalizaFornecedor.ForeColor = Color.Black
    End Sub

    Private Sub txtLocalizaFornecedor_TextChanged(sender As System.Object, e As System.EventArgs) Handles txtLocalizaFornecedor.TextChanged

    End Sub

    Private Sub btClear_Click(sender As System.Object, e As System.EventArgs) Handles btClear.Click
        txtCodFornecedor.Text = ""
        txtFornecedor.Text = ""
        txtCodigo.Text = ""
        txtQtde.Text = ""
        txtEstoqueMin.Text = ""
        txtDesc.Text = ""
        txtPrecoUnit.Text = ""
        txtGaveta.Text = ""
    End Sub

    Private Sub Le_Categoria()

        Dim dbe As New EstoqueDB
        Dim info_list_categoria_view_load As New List(Of EstoqueDB.categoria) 'Lista Global contendo todas as categorias do estoque
        Dim cd As New CodigoRetorno
        Dim iRet As Integer
        Dim iCont As Integer

        iRet = dbe.Le_Categoria_Estoque(info_list_categoria_view_load)

        If iRet <> CodigoRetorno.Sucesso Then
            so.Mensagem(TrataRetorno(iRet), False)
            Exit Sub
        End If

        Do
            cmbCategoria.Items.Add(info_list_categoria_view_load.Item(iCont).Categoria)
            iCont += 1
        Loop Until iCont <= info_list_categoria_view_load.Count


    End Sub

    Private Sub picFotoPro_Click(sender As System.Object, e As System.EventArgs) Handles picFotoPro.Click
        Dim nomeArquivo As String = ""

        ImagemSelecionada = False
        'Dim strPath As String = Application.StartupPath + "\Figuras" 'Directory.GetCurrentDirectory()
        'Try
        'Directory.CreateDirectory(strPath)
        'Catch ex As Exception

        ' End Try

        OpenFileDialog1.Filter = "Image files (*.*)|*.*"
        OpenFileDialog1.FilterIndex = 2
        OpenFileDialog1.RestoreDirectory = True
        OpenFileDialog1.FileName = "Arquivos de imagem"

        'verifica se foi escolhido um arquivo
        If (OpenFileDialog1.ShowDialog() = Windows.Forms.DialogResult.OK) Then
            nomeArquivo = OpenFileDialog1.FileName
        Else
            MsgBox("Selecione um arquivo de imagem!!", MsgBoxStyle.Critical) : Exit Sub
        End If
        '-----------------

        'txtLogoEmpresa.Text = Path.GetFileName(nomeArquivo)

        nomeArquivo = OpenFileDialog1.FileName

        'Try
        '    strPath += "\" + txtLogoEmpresa.Text

        '    Call CopyFile(nomeArquivo, strPath, True)
        'Catch ex As Exception
        '    Call GeraLog("[LinkLabel1] ->  Call CopyFile(" + nomeArquivo + " || " + strPath + ")")
        '    MsgBox("Exception!!!" + ex.ToString, MsgBoxStyle.Critical)
        'End Try

        Try
            picFotoPro.Image = Image.FromFile(nomeArquivo)
            ImagemSelecionada = True

        Catch ex As Exception
            Call GeraLog("[picFotoPro_Click] -> picFotoPro.Image = Image.FromFile(" + nomeArquivo + ")")
            MsgBox(ex.ToString, MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub PosXY(ByVal x As Integer, ByVal y As Integer, ByVal pNew As PictureBox)
        pNew.Location = New Point(x, y)
    End Sub

    Private Sub pSave_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseDown
        Call PosXY(pSave.Location.X + 5, pSave.Location.Y + 5, pSave)
    End Sub

    Private Sub pSave_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSave.MouseUp
        Call PosXY(pSave.Location.X - 5, pSave.Location.Y - 5, pSave)

        Dim iRet As Integer
        Dim bItemExiste As Boolean


        If txtCodFornecedor.Text = String.Empty And bAbort = False Then
            If MsgBox("Não foi selecionado um fornecedor. Continuar? " + vbCrLf + "Selecionando [OK] esta pergunta não será mais feita.", MsgBoxStyle.OkCancel, "Continuar sem selecionar fornecedor?") = MsgBoxResult.Ok Then
                bAbort = True
            Else
                MsgBox("Selecione um fornecedor", MsgBoxStyle.Information, "")
                Exit Sub
            End If

        End If

        If txtQtde.Text = String.Empty Then txtQtde.Text = "0"
        If txtEstoqueMin.Text = String.Empty Then txtEstoqueMin.Text = "0"
        If txtCodFornecedor.Text = String.Empty Then txtCodFornecedor.Text = "0"
        If txtGaveta.Text = String.Empty Then txtGaveta.Text = "0"

        iRet = VerificaItemEstoque(txtCodigo.Text, bItemExiste)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical, "Verifica Item Estoque")
            Exit Sub
        End If

        If bItemExiste = True Then
            MsgBox("Este item já existe no estoque e não pode ser adicionado", MsgBoxStyle.Critical, "Item já existe")
            Exit Sub
        End If

        '--------------------  Pega o ID da Categoria --------------------------------
        'InsertCategoriaDesc
        'LeCategoriaID
        Dim iCategoriaID As Integer

        iRet = LeCategoriaID(cmbCategoria.Text, iCategoriaID)

        If iCategoriaID = CodigoRetorno.RegistroNaoEncontrado Then 'Não encontrou nenhum registro
            iRet = InsertCategoriaDesc(cmbCategoria.Text) ' Cria um novo registro
            If iRet = CodigoRetorno.Sucesso Then iRet = LeCategoriaID(cmbCategoria.Text, iCategoriaID) 'Lê o ID do novo registro criado
        End If

        '-----------------------------------------------------------------------------

        If iRet = CodigoRetorno.Sucesso Then iRet = InsertIntoTblControleEstoque(txtDesc.Text, txtCodigo.Text, txtPrecoUnit.Text, CInt(txtQtde.Text), CInt(txtEstoqueMin.Text), CInt(txtCodFornecedor.Text), CInt(txtGaveta.Text), txtNotaFiscalNumero.Text, iCategoriaID)

        'Recuper o ID do novo item.
        If iRet = CodigoRetorno.Sucesso Then

        End If

        If iRet = CodigoRetorno.Sucesso Then
            If ImagemSelecionada = True Then 'Selecionou imagem do produto

                iRet = InserIntoTblEstoqueFoto(txtCodigo.Text, picFotoPro.Image) 'Salva foto do cliente na tabela do BD

                If iRet <> CodigoRetorno.Sucesso Then
                    Call GeraLog("[btAdd] (InserIntoTblEstoqueFoto) -> Código do erro: " + iRet.ToString)
                    MsgBox(iRet.ToString + ": " + TrataRetorno(iRet), MsgBoxStyle.Critical, "Erro Inserindo uma foto")
                    'Exit Sub
                End If
            End If
        End If

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical, "Erro")
        Else
            MsgBox(TrataRetorno(iRet), MsgBoxStyle.Information, "Sucesso")

        End If
    End Sub

    Private Sub pClean_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClean.MouseDown
        Call PosXY(pClean.Location.X + 5, pClean.Location.Y + 5, pClean)

        txtCodFornecedor.Text = ""
        txtFornecedor.Text = ""
        txtCodigo.Text = ""
        txtQtde.Text = ""
        txtEstoqueMin.Text = ""
        txtDesc.Text = ""
        txtPrecoUnit.Text = ""
        txtGaveta.Text = ""
    End Sub

    Private Sub pClean_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pClean.MouseUp
        Call PosXY(pClean.Location.X - 5, pClean.Location.Y - 5, pClean)

        txtCodFornecedor.Text = ""
        txtFornecedor.Text = ""
        txtCodigo.Text = ""
        DataGridView1.Rows.Clear()
        'txtQtde.Text = ""
        'txtEstoqueMin.Text = ""
        'txtDesc.Text = ""
        'txtPrecoUnit.Text = ""
        'txtGaveta.Text = ""

    End Sub


    Private Sub pSearch_Click(sender As System.Object, e As System.EventArgs) Handles pSearch.Click

    End Sub

    Private Sub pSearch_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSearch.MouseDown
        Call PosXY(pSearch.Location.X + 5, pSearch.Location.Y + 5, pSearch)
    End Sub

    Private Sub pSearch_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pSearch.MouseUp

        Call PosXY(pSearch.Location.X - 5, pSearch.Location.Y - 5, pSearch)

        Dim iRet As Integer

        DataGridView1.Rows.Clear()

        txtLocalizaFornecedor.ForeColor = Color.Black

        iRet = SelectFornecedor(txtLocalizaFornecedor.Text)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet))
            Exit Sub
        End If

        ZebrarGrid(DataGridView1)
    End Sub

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        Dim frm As New frmCadastroFornecedor
        frm.ShowDialog()
        frm = Nothing
    End Sub

    'Verifica se já existe a categoria Selecionada. Se não existir cria uma nova categoria
    Private Function PreencheComboCategoria() As Integer
        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()

            Dim strQueryPrincipal As String = "SELECT * FROM CategoriaDesc"

            Dim cmd As SqlCommand = New SqlCommand(strQueryPrincipal, conexaoAccess)

            dr = cmd.ExecuteReader

            While dr.Read()
                If Not IsDBNull(dr("CategoriaDescricao".ToString)) Then
                    cmbCategoria.Items.Add(dr("CategoriaDescricao").ToString())
                End If

            End While

            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[PreencheComboCategoria] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    Private Sub pSave_Click(sender As System.Object, e As System.EventArgs) Handles pSave.Click

    End Sub

    Private Sub pClean_Click(sender As System.Object, e As System.EventArgs) Handles pClean.Click

    End Sub

    Private Sub pCleanPro_Click(sender As System.Object, e As System.EventArgs) Handles pCleanPro.Click

    End Sub

    Private Sub pCleanPro_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pCleanPro.MouseDown
        Call PosXY(pCleanPro.Location.X + 5, pCleanPro.Location.Y + 5, pCleanPro)
    End Sub

    Private Sub pCleanPro_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pCleanPro.MouseUp
        Call PosXY(pCleanPro.Location.X - 5, pCleanPro.Location.Y - 5, pCleanPro)
        txtQtde.Text = ""
        txtEstoqueMin.Text = ""
        txtDesc.Text = ""
        txtPrecoUnit.Text = ""
        txtGaveta.Text = ""
    End Sub

    Private Sub pAddForn_Click(sender As System.Object, e As System.EventArgs) Handles pAddForn.Click

    End Sub

    'pAddForn
    Private Sub pAddForn_MouseDown(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pAddForn.MouseDown
        Call PosXY(pAddForn.Location.X + 5, pAddForn.Location.Y + 5, pAddForn)
    End Sub

    Private Sub pAddForn_MouseUp(sender As Object, e As System.Windows.Forms.MouseEventArgs) Handles pAddForn.MouseUp
        Call PosXY(pAddForn.Location.X - 5, pAddForn.Location.Y - 5, pAddForn)

        Dim frm As New frmCadastroFornecedor
        frm.ShowDialog()
        frm = Nothing

    End Sub

End Class