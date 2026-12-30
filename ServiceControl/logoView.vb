
Public Class logoView
    Public info_list_logo_view As New List(Of logoView)
    'Private strArquivoProcessado As String
    'Private strQtdeItensUpdate As String
    'Private strQtdeEpops As String
    'Private strRetry As String
    'Private strepopNAtribuido As String
    Private strFiguraLogo As String

    '***********************************************************************************************
    Public Sub New(ByVal strFiguraLogo As String)

        Me.strFiguraLogo = strFiguraLogo

    End Sub
    '***********************************************************************************************

    Public Property FiguraLogo() As String
        Get
            Return strFiguraLogo
        End Get

        Set(ByVal NewValue As String)
            strFiguraLogo = NewValue
        End Set
    End Property


End Class
