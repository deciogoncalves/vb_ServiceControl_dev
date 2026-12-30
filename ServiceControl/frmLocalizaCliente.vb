Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb

Public Class frmLocalizaCliente

    Dim PrimeiroClique As Boolean
    Dim ImagemCliente As Image

    Private Sub frmLocalizaCliente_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        ConfigurarUsabilidadeDataGrid(DataGridView1)

        DataGridView1.Rows.Clear()

        'DataGridView1.DefaultCellStyle.Font = New Font("Tahoma", 12)

        '---inclui colunas no controle DataGridView---
        DataGridView1.Columns.Add("001", "Código Interno")
        DataGridView1.Columns.Add("002", "Cliente Nome")
        DataGridView1.Columns.Add("003", "Endereço")
        DataGridView1.Columns.Add("004", "Bairro")
        DataGridView1.Columns.Add("005", "Tel Fixo")
        DataGridView1.Columns.Add("006", "Tel Cel.")
        DataGridView1.Columns.Add("007", "Email")
        DataGridView1.Columns.Add("008", "Contato")

        lblCodInt.Text = ""
        lblNome.Text = ""
        lblEndereço.Text = ""
        lblTelefone1.Text = ""

        so.Cliente.CodigoInterno = ""
        so.Cliente.Nome = ""
        so.Cliente.Endereco = ""
        so.Cliente.Telefone1 = ""
        so.Cliente.Telefone2 = ""
        so.Cliente.Email = ""
        so.Cliente.Contato = ""

        Me.Text = so.NomeEmpresa

    End Sub

    Private Function SelectClienteNome(ByVal strSearch As String) As Integer

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor

        conexaoAccess.ConnectionString = so.StringConnection
        conexaoAccess.Open()
        Dim str As String

        str = "SELECT * From tbCliente WHERE ClienteNome LIKE '%" + strSearch + "%' or ClienteCodigoInterno LIKE '%" + strSearch + "%' Order By ClienteNome"

        Try

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader
            While dr.Read()
                DataGridView1.Rows.Add( _
                                       dr("ClienteCodigoInterno").ToString, _
                                       dr("ClienteNome").ToString, _
                                       dr("ClienteNomeRua").ToString + ", nº " + dr("ClienteNumeroRua").ToString, _
                                       dr("ClienteNomeBairro").ToString, _
                                       dr("ClienteTelefoneFixo").ToString, _
                                       dr("ClienteCelular").ToString, _
                                       dr("ClienteEmail").ToString, _
                                       dr("ClienteContato").ToString _
                                        )
            End While
            conexaoAccess.Close()

        Catch ex As Exception
            Call GeraLog("[SelectClienteNome] (exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso
    End Function

    Private Sub Button1_Click_1(sender As System.Object, e As System.EventArgs) Handles btLocaliza.Click
        Dim iRet As Integer

        DataGridView1.Rows.Clear()
        lblInfo.Visible = False

        txtCliNome.ForeColor = Color.Black

        If txtCliNome.Text = "ex: nome, código cliente, telefone" Then txtCliNome.Text = String.Empty

        iRet = SelectClienteNome(txtCliNome.Text)

        If iRet <> CodigoRetorno.Sucesso Then
            MsgBox(TrataRetorno(iRet))
            Exit Sub
        End If

        ' ZebrarGrid(DataGridView1)

    End Sub

    Private Sub txtCliNome_Click(sender As Object, e As System.EventArgs) Handles txtCliNome.Click
        If PrimeiroClique = False Then txtCliNome.Text = ""
        PrimeiroClique = True
    End Sub

    Sub ZebrarGrid(ByVal DataGrid As DataGridView)
        For Each Linha As DataGridViewRow In DataGrid.Rows
            If (Linha.Index Mod 2) = 0 Then
                For colunas As Integer = 0 To (DataGrid.ColumnCount - 1)
                    Linha.Cells(colunas).Style.BackColor = Color.LightGray 'Cyan 'defina a cor desejada.
                Next
            End If
        Next
    End Sub

    Private Sub btOk_Click(sender As System.Object, e As System.EventArgs) Handles btOk.Click
        Me.Close()
    End Sub

    Private Sub txtCliNome_KeyPress(sender As Object, e As System.Windows.Forms.KeyPressEventArgs) Handles txtCliNome.KeyPress
        txtCliNome.ForeColor = Color.Black
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

        Dim imgCli As Image
        Dim StrClienteID As String = String.Empty
        Try
            StrClienteID = DataGridView1.Rows(e.RowIndex).Cells(0).Value
            txtCliNome.Text = DataGridView1.Rows(e.RowIndex).Cells(1).Value

            lblCodInt.Text = DataGridView1.Rows(e.RowIndex).Cells(0).Value
            lblNome.Text = DataGridView1.Rows(e.RowIndex).Cells(1).Value
            lblEndereço.Text = DataGridView1.Rows(e.RowIndex).Cells(2).Value
            lblTelefone1.Text = DataGridView1.Rows(e.RowIndex).Cells(4).Value
            lblTelefone2.Text = DataGridView1.Rows(e.RowIndex).Cells(5).Value

            so.Cliente.CodigoInterno = DataGridView1.Rows(e.RowIndex).Cells(0).Value
            so.Cliente.Nome = DataGridView1.Rows(e.RowIndex).Cells(1).Value
            so.Cliente.Endereco = DataGridView1.Rows(e.RowIndex).Cells(2).Value
            so.Cliente.Telefone1 = DataGridView1.Rows(e.RowIndex).Cells(4).Value
            so.Cliente.Telefone2 = DataGridView1.Rows(e.RowIndex).Cells(5).Value
            so.Cliente.Email = DataGridView1.Rows(e.RowIndex).Cells(6).Value
            so.Cliente.Contato = DataGridView1.Rows(e.RowIndex).Cells(7).Value
            'so.Cliente.Bairro = DataGridView1.Rows(e.RowIndex).Cells(8).Value

        Catch ex As Exception
            Call GeraLog("[frmLocalizaCliente] (DataGridView1) (Exception) -> " + ex.ToString)
        End Try

        Dim iRet As Integer
        iRet = LoadPictureCli(StrClienteID, imgCli)

        If iRet <> CodigoRetorno.Sucesso Then
            'MsgBox(TrataRetorno(iRet), MsgBoxStyle.Critical)
            Call GeraLog("[frmLocalizaCliente] (DataGridView1) (iRet) -> " + TrataRetorno(iRet).ToString)
        End If

        Try
            picFotoCli.Image = imgCli
        Catch ex As Exception

        End Try

    End Sub

    Public Sub ConfigurarUsabilidadeDataGrid(ByVal dgv As DataGridView)

        ' Desativa os estilos visuais para permitir a personalização
        dgv.EnableHeadersVisualStyles = False

        ' Define a cor de fundo do cabeçalho quando ele é selecionado/clicado
        ' para ser idêntica à cor normal.
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = DataGridView1.ColumnHeadersDefaultCellStyle.BackColor

        ' Se quiser desativar a ordenação chata ao clicar no cabeçalho, defina também:
        For Each coluna As DataGridViewColumn In dgv.Columns
            coluna.SortMode = DataGridViewColumnSortMode.NotSortable
        Next

        '-----------------------------------------
        '   Desativa o visual padrão do SO
        'dgv.EnableHeadersVisualStyles = False

        ' Impede que o cabeçalho mude de cor quando selecionado
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = DataGridView1.ColumnHeadersDefaultCellStyle.BackColor
        dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = DataGridView1.ColumnHeadersDefaultCellStyle.ForeColor
        '......................................
        ' Bloqueia totalmente o DataGridView
        dgv.ReadOnly = True

        ' Opcional: Impede o usuário de adicionar novas linhas ou deletar linhas existentes
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToDeleteRows = False

        ' Seleciona a linha inteira ao invés de apenas uma célula
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        ' Ajusta o tamanho das colunas para preencher o espaço disponível
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        ' Impede o usuário de alterar a ordem das colunas
        dgv.AllowUserToOrderColumns = False

        ' Remove a linha em branco que fica no final para inserção manual
        dgv.AllowUserToAddRows = False

        ' Oculta a coluna lateral padrão de seleção
        dgv.RowHeadersVisible = False
    End Sub


End Class