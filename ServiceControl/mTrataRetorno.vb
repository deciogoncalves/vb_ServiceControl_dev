Module e

    Public Enum CodigoRetorno
        Exception = -1 '
        ParametroInvalido = -2 '
        ServicoSQLParado = -3
        ErroDeSintax = -4
        ConfiguracaoInvalida = -5
        ConnectionStateClose = -6
        RegistroNaoEncontrado = -13
        Sucesso = 0
        ArquivoIvalido = 1
        ArquivoNaoEncontrado = 2
        SoftwareNaoAtivado = 3
        LicencaNaoEncontrada = 4
        LicencaInvalida = 5
        ErroArquivoINI = 6
        UsuarioJaExiste = 7
        SenhaInvalida = 8
        SenhaCorreta = 9
        UsuarioNaoEncontrado = 10
        FaltaParametro = 11
        CEPNaoEncontrado = 12

    End Enum
    'Recebe o codigo do erro e retorna uma string com a descrição do erro 
    Public Function TrataRetorno(ByVal CodRetorno As Integer) As String

        Select Case CodRetorno

            Case CodigoRetorno.Sucesso '0
                Return "Sucesso ao executar o comando."

            Case CodigoRetorno.Exception '-1 
                Call GeraLog("[Info] TrataRetorno(" + CodRetorno.ToString + ") -> Ocorreu um erro de exceção")
                Return "Ocorreu um erro de exceção."

            Case CodigoRetorno.ParametroInvalido, CodigoRetorno.ErroDeSintax, CodigoRetorno.FaltaParametro '10 '-4 '-2
                Call GeraLog("[Info] TrataRetorno(" + CodRetorno.ToString + ") -> Parâmetro de comando inválido!!!. Verifique todos os campos digitados e tente novamente.")
                Return "Parâmetro de comando inválido!!!. Verifique todos os campos digitados e tente novamente."

            Case CodigoRetorno.ServicoSQLParado '-3
                Call GeraLog("[Info] TrataRetorno(" + CodRetorno.ToString + ") -> Não foi Possível Iniciar o Serviço SQL")
                Return "Não foi Possível Iniciar o Serviço SQL"

            Case CodigoRetorno.ArquivoIvalido '1
                Call GeraLog("[Info] TrataRetorno(" + CodRetorno.ToString + ") -> Arquivo inválido para o contexto atual")
                Return "Arquivo inválido para o contexto atual"

            Case CodigoRetorno.ArquivoNaoEncontrado '2
                Call GeraLog("[Info] TrataRetorno(" + CodRetorno.ToString + ") -> Arquivo não encontrado")
                Return "Arquivo não encontrado"

            Case CodigoRetorno.SoftwareNaoAtivado - 3
                Call GeraLog("[Info] TrataRetorno(" + CodRetorno.ToString + ") -> Software não foi ativado corretamente")
                Return "Software não foi ativado corretamente."

            Case CodigoRetorno.LicencaNaoEncontrada '4
                Call GeraLog("[Info] TrataRetorno(" + CodRetorno.ToString + ") -> Licença do Software não foi encontrada")
                Return "Licença do Software não foi encontrada"

            Case CodigoRetorno.LicencaInvalida '5
                Call GeraLog("[Info] TrataRetorno(" + CodRetorno.ToString + ") Código de retorno inválido")
                Return "Licença inválida. Solicite uma licença para este terminal."

            Case CodigoRetorno.ErroArquivoINI '6
                Call GeraLog("[Info] TrataRetorno(" + CodRetorno.ToString + ") Erro arquivo 'Config.Ini' em -> " + Application.StartupPath.ToString)
                Return "[" + so.Versao.ToString + "]" + " Erro no arquivo 'Config.ini' em: " + vbCrLf + Application.StartupPath.ToString

            Case CodigoRetorno.UsuarioJaExiste '7
                Call GeraLog("[Info] TrataRetorno(" + CodRetorno.ToString + ") Código de retorno inválido")
                Return "Usuário já existe. Escolha outro nome."

            Case CodigoRetorno.ConnectionStateClose
                Call GeraLog("[Info] TrataRetorno(" + CodRetorno.ToString + ") Código de retorno inválido")
                Return "Conexão com a base de dados solicitada não foi aberta."

            Case CodigoRetorno.SenhaCorreta
                Return ("Senha Correta")

            Case CodigoRetorno.SenhaInvalida
                Return ("Senha Invalida")

            Case CodigoRetorno.UsuarioNaoEncontrado
                Return ("Usuário Não Encontrado")

            Case CodigoRetorno.CEPNaoEncontrado
                Call GeraLog("[Info] TrataRetorno(" + CodRetorno.ToString + ") Código de retorno inválido")
                Return "Cep não encontrado"

            Case CodigoRetorno.RegistroNaoEncontrado
                Return "Registro Não Encontrado"

        End Select

        Call GeraLog("[Info] TrataRetorno(" + CodRetorno.ToString + ") Código de retorno inválido")
        Return "Código de erro não cadastrado"

    End Function
End Module
