Public Class clsListaOrdemServico

    'Public info_list_Ordem_Servico As New List(Of clsListaOrdemServico)

    'Gera uma lista para facilitar a criação de uma listagen de OS onde será preciso fazer uma paginação 

    Private strNumOrdemServico As String
    Private strEquipamentoDesc As String
    Private strStatusEquip As String

    Private iQtde As Integer
    Private strPrecoUnit As String

    '***********************************************************************************************
    Public Sub New(ByVal sOS As String, ByVal sEquipamentoDesc As String, ByVal sStatusEquip As String, Optional ByVal sPrecoUnit As String = "", Optional ByVal intQtde As Integer = 0)

        Me.NumOrdemServico = sOS
        Me.EquipamentoDesc = sEquipamentoDesc
        Me.StatusEquip = sStatusEquip

        Me.PrecoUnit = sPrecoUnit
        Me.iQtde = intQtde

    End Sub

    Public Property Qtde() As Integer
        Get
            Return iQtde
        End Get

        Set(ByVal NewValue As Integer)
            iQtde = NewValue
        End Set
    End Property


    Public Property PrecoUnit() As String
        Get
            Return strPrecoUnit
        End Get

        Set(ByVal NewValue As String)
            strPrecoUnit = NewValue
        End Set
    End Property


    Public Property NumOrdemServico() As String
        Get
            Return strNumOrdemServico
        End Get

        Set(ByVal NewValue As String)
            strNumOrdemServico = NewValue
        End Set
    End Property


    Public Property StatusEquip() As String
        Get
            Return strStatusEquip
        End Get

        Set(ByVal NewValue As String)
            strStatusEquip = NewValue
        End Set
    End Property


    Public Property EquipamentoDesc() As String
        Get
            Return strEquipamentoDesc
        End Get

        Set(ByVal NewValue As String)
            strEquipamentoDesc = NewValue
        End Set
    End Property

End Class
