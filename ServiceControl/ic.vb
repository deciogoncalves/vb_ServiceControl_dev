Public Class ic
    Public Enum icones
        EQUIPAMENTO_AGUARDANDO_ORCAMENTO = 1 'APARELHO DEU ENTRADA NA OFICINA MAS AINDA ^NÃO TEVE OS TRABALHOS INICIADOS
        EQUIPAMENTO_EM_MANUTENCAO = 2
        EQUIPAMENTO_AGUARDANDO_PECAS = 3
        EQUIPAMENTO_AGUARDANDO_APROVAR_ORCAMENTO = 4
        EQUIPAMENTO_AGUARDANDO_RETIRADA_CLIENTE = 5
        EQUIPAMENTO_ORCAMENTO_NAO_APROVADO = 6
        EQUIPAMENTO_RETIRADO_CLIENTE_A = 7 'Cliente retirou equipamento e aprovou o orçamento
        EQUIPAMENTO_RETIRADO_CLIENTE_N = 8 'Cliente retirou equipamento mas não aprovou o orçamento
        UserWoman = 9
        UserMan = 10
    End Enum
    '   EQUIPAMENTO_AGUARDANDO_ORCAMENTO = 1 'APARELHO DEU ENTRADA NA OFICINA
    '   EQUIPAMENTO_EM_MANUTENCAO = 2
    '   EQUIPAMENTO_AGUARDANDO_PECAS = 3
    '   EQUIPAMENTO_AGUARDANDO_APROVAR_ORCAMENTO = 4
    '   EQUIPAMENTO_AGUARDANDO_RETIRADA_CLIENTE = 5
    '   EQUIPAMENTO_ORCAMENTO_NAO_APROVADO = 6
    '   EQUIPAMENTO_RETIRADO_CLIENTE_A = 7 'Cliente retirou equipamento e aprovou o orçamento
    '   EQUIPAMENTO_RETIRADO_CLIENTE_N = 8 'Cliente retirou equipamento mas não aprovou o orçamento


    Public Enum erro
        Exception = -1
        SUCCESS = 0
        UPDATE_ERROR = 1
        WARNING = 2
        ServiceDatabaseStopped = 3
        InvalidParameter = 4
    End Enum

End Class