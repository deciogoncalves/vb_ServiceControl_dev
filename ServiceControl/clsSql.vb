Imports System.Data.SQLite
Imports System.Data.SqlClient
Imports System.Data.OleDb
Imports System.IO

Public Class bdSQL

    'Public Function GetOS(ByVal ImageAUsar As Image) As Integer
    '    Try
    '        Using con As New SqlConnection("Data Source=(LocalDB)\v11.0;Initial Catalog=Cadastro;Integrated Security=True")
    '            Using com As New SqlCommand("Insert into Impressoes(Imagem) values (@Imagem)", con)
    '                Using ms As New IO.MemoryStream
    '                    ImageAUsar.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
    '                    Dim byteArray = ms.ToArray
    '                    com.Parameters.AddWithValue("@Imagem", byteArray)
    '                    con.Open()
    '                    com.ExecuteNonQuery()
    '                    MessageBox.Show("Imagem Salva com sucesso.")
    '                End Using
    '            End Using
    '        End Using
    '    Catch ex As Exception
    '        MessageBox.Show(" Erro " & ex.ToString)
    '    End Try
    'End Function

    Public Function SavePictureCliDB(ByVal CodCli As String, ByRef ImgCli As Image) As Integer
        Try
            Using con As New SqlConnection("Data Source=(local)\SQLEXPRESS; Initial Catalog=dbAssistenciaTec;Integrated Security=True")
                Using com As New SqlCommand("Insert into Impressoes(Imagem) values (@Imagem)", con)
                    Using ms As New IO.MemoryStream
                        '''ImageAUsar.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg)
                        Dim byteArray = ms.ToArray
                        com.Parameters.AddWithValue("@Imagem", byteArray)
                        con.Open()
                        com.ExecuteNonQuery()
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Call GeraLog("[SavePictureCliDB] (Exception) -> " + ex.ToString)
            Return CodigoRetorno.Exception
        End Try

        Return CodigoRetorno.Sucesso

    End Function



    Public Function GetOSAtual(ByRef iOs_Atual As Integer) As Integer
        Dim strConnection As SqlConnection = New SqlConnection()
        Dim iRet As Integer = 0

        Dim strQuery As String = ""

        iOs_Atual = 0

        strConnection.ConnectionString = so.StringConnection '"Data Source=(local)\SQLBOUNCE; Initial Catalog=Bounce;Integrated Security=True"

        Dim dr As SqlDataReader

        Dim cmd As SqlCommand = strConnection.CreateCommand

        Try
            cmd.CommandText = "SELECT OS_ContadorAtual FROM ConfigSoftware"

            strConnection.Open()

            If strConnection.State = 0 Then
                Call GeraLog("[clsSQL] (GetOSAtual) (conexao.Open) -> conexao.State = Erro", True)
                Return CodigoRetorno.ServicoSQLParado
            End If

            dr = cmd.ExecuteReader()

            If Err.Number <> 0 Then
                'Call GeraLog("[ConsultaSQLBounceManager] (conexao.Open) -> Error: conexao.Close() " + Err.Description, True) : Exit Function
                dr.Close()
                strConnection.Close()
                Return -2
            End If

            While dr.Read

                iOs_Atual = dr.Item("OS_ContadorAtual") 'Pega o Código Interno

            End While

            dr.Close()
            strConnection.Close()

        Catch ex As Exception
            Call GeraLog("[GetOSAtual] (Exception)->" + ex.ToString, True)
            Return CodigoRetorno.Exception
        End Try

        Return 0 ' Soma mais 1 pois será criada uma nova OS

    End Function
    '-------------------------------------------------------------------
    'Recebe um número inteiro e retorna uma string formatada
    Public Function FormataOS(ByVal OsNum As Integer) As String

        Return OsNum.ToString("000000")

    End Function


End Class
