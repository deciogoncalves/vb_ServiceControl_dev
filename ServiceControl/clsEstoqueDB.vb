Imports System.Drawing.Imaging
Imports System.Data.SqlClient
Imports System.IO

Public Class EstoqueDB


    'Função provisória, apenas para teste de performance.
    Private Function Call_Store_Procedure_InsertNewItemEstoque(ByVal strCodEAN As String, ByVal StrDesc As String) As Integer

        Dim strConnTemp As String = String.Empty

        Try
            Using con As New SqlConnection(so.StringConnection)

                'Using com As New SqlCommand("InserirItemEstoque", con)
                Using com As New SqlCommand("EXECUTE InserirItemEstoque '7890000012','Teste Create Procedure'", con)

                    strConnTemp = com.CommandText

                    'com.CommandType = CommandType.StoredProcedure
                    'com.Parameters.Add(New SqlParameter(@CodEan))
                    con.Open()
                    com.ExecuteNonQuery()
                End Using
            End Using
            'End Using
        Catch ex As Exception
            Call GeraLog(strConnTemp)
            Call GeraLog("[CallStoreProcInsertItem] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function

    '--------------------------------------------------------------------------------------
    Public Function Le_Categoria_Estoque(ByRef info_list_categoria_view As List(Of categoria)) As Integer
        'Dim info_list_categoria_view As New List(Of categoria) 'Lista Global contendo todas as categorias do estoque
        Dim iRet As Integer
        iRet = Le_Categoria_Estoque_Aux(info_list_categoria_view)
        Return iRet
    End Function
    '--------------------------------------------------------------------------------------
    ' Retorna todas as classes de Categoria de Estoque
    ' Parâmetro de entrada: 
    Private Function Le_Categoria_Estoque_Aux(ByRef info_list_categoria_view As List(Of EstoqueDB.categoria)) As Integer

        'Dim info_list_categoria_view As New List(Of categoria) 'Lista Global contendo todas as categorias do estoque

        Dim conexaoAccess As SqlConnection = New SqlConnection 'Colocar no construtor
        Dim dr As SqlDataReader 'Colocar no construtor
        Dim iCount As Integer = 0

        Try

            conexaoAccess.ConnectionString = so.StringConnection
            conexaoAccess.Open()
            Dim str As String
            str = "SELECT * FROM CategoriaDesc"

            Dim cmd As SqlCommand = New SqlCommand(str, conexaoAccess)
            dr = cmd.ExecuteReader

            While dr.Read()
                '  info_list_Batch_Update.Add(New ePopProductList(QtdeItem.ToString, QtdeEpop.ToString, strArquivoProcessado, "0", QtdEpopNaoAtribuido.ToString))
                info_list_categoria_view.Add(New EstoqueDB.categoria(dr("CategoriaDescricao").ToString, CInt(dr("CategoriaID").ToString)))
                iCount += 1
            End While
            conexaoAccess.Close()

        Catch ex As Exception

            Call GeraLog("[Le_Categoria_Estoque_Aux] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function
    '---------------------------------------------------------------------------
    Public Class categoria
        Private strCategoria As String
        Private iCategoriaID As Integer


        Public Sub New(ByVal sCategoriaDesc As String, ByVal sCategoriaID As Integer)

            Me.strCategoria = sCategoriaDesc
            Me.iCategoriaID = sCategoriaID

        End Sub


        '***********************************************************************************************
        Public Property Categoria() As String
            Get
                Return strCategoria
            End Get

            Set(ByVal NewValue As String)
                strCategoria = NewValue
            End Set
        End Property

        Public Property CategoriaID() As Integer
            Get
                Return iCategoriaID
            End Get

            Set(ByVal NewValue As Integer)
                iCategoriaID = NewValue
            End Set
        End Property

    End Class
End Class



