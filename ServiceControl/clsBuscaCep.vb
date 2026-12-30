Public Class clsBuscaCep
    Function BuscaCepRepublicaVirtual(ByVal cep As String) As Hashtable
        Dim ds As DataSet
        Dim _resultado As String
        Dim ht As System.Collections.Hashtable
        Try
            ds = New DataSet()
            ds.ReadXml("http://cep.republicavirtual.com.br/web_cep.php?cep=" + cep.Replace("-", "").Trim() + "&formato=xml")
            'ds.ReadXml("http://viacep.com.br/ws/09392020/xml/")


            If Not IsNothing(ds) Then
                If (ds.Tables(0).Rows.Count > 0) Then
                    _resultado = ds.Tables(0).Rows(0).Item("resultado").ToString()


                    ht = New Hashtable
                    Select Case _resultado
                        Case "1"
                            ht.Add("UF", ds.Tables(0).Rows(0).Item("uf").ToString().Trim())
                            ht.Add("cidade", ds.Tables(0).Rows(0).Item("cidade").ToString().Trim())
                            ht.Add("bairro", ds.Tables(0).Rows(0).Item("bairro").ToString().Trim())
                            ht.Add("tipologradouro", ds.Tables(0).Rows(0).Item("tipo_logradouro").ToString().Trim())
                            ht.Add("logradouro", ds.Tables(0).Rows(0).Item("logradouro").ToString().Trim())
                            ht.Add("tipo", 1)

                        Case "2"
                            ht.Add("UF", ds.Tables(0).Rows(0).Item("uf").ToString().Trim())
                            ht.Add("cidade", ds.Tables(0).Rows(0).Item("cidade").ToString().Trim())
                            ht.Add("tipo", 2)
                        Case Else
                            ht.Add("tipo", 0)
                    End Select
                End If
            End If
            Return ht
        Catch ex As Exception
            Throw New Exception("Falha ao Buscar o Cep" & vbCrLf & ex.ToString)
            Return Nothing
        End Try
    End Function

    '-------------------------------------------------------------------------------------------
    'Contingencia
    Function BuscaCepViaCep(ByVal cep As String) As Hashtable

        Dim ds As DataSet
        ' Dim _resultado As String
        Dim ht As System.Collections.Hashtable
        Dim iCont As Integer = 1

        Try
            ds = New DataSet()

            ds.ReadXml("http://viacep.com.br/ws/" + cep + "/xml/")


            'Return:
            '<xmlcep>
            '<cep>09392-020</cep>
            '<logradouro>Rua Céu Azul</logradouro>
            '<complemento/>
            '<bairro>Jardim Cruzeiro do Sul</bairro>
            '<localidade>Mauá</localidade>
            '<uf>SP</uf>
            '<unidade/>
            '<ibge>3529401</ibge>
            '<gia>4420</gia>
            '</xmlcep>

            If Not IsNothing(ds) Then
                If (ds.Tables(0).Rows.Count > 0) Then

                    ht = New Hashtable

                    ht.Add("CEP", ds.Tables(0).Rows(0).Item("cep").ToString().Trim())
                    iCont += 1
                    ht.Add("bairro", ds.Tables(0).Rows(0).Item("bairro").ToString().Trim())
                    iCont += 1
                    ht.Add("logradouro", ds.Tables(0).Rows(0).Item("logradouro").ToString().Trim())
                    iCont += 1
                    ht.Add("localidade", ds.Tables(0).Rows(0).Item("localidade").ToString().Trim())
                    iCont += 1
                    ht.Add("uf", ds.Tables(0).Rows(0).Item("uf").ToString().Trim())
                    iCont += 1
                    ht.Add("complemento", ds.Tables(0).Rows(0).Item("complemento").ToString().Trim())

                End If
            End If

        Catch ex As Exception
            'Throw New Exception("Falha ao Buscar o Cep" & vbCrLf & ex.ToString)
            Call GeraLog("BuscaCepViaCep (Exception) " + ex.ToString + "  -  CEP: " + cep)
            Return Nothing 'CodigoRetorno.Exception
        End Try
        ' Return CodigoRetorno.Sucesso

        Try
            Return ht
        Catch ex As Exception

        End Try

    End Function


    'Webservice SIGEP dos Correios

End Class
