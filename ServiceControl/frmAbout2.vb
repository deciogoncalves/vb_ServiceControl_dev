Public Class frmAbout2

    Private Sub frmAbout2_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

        Dim tipolicenca As String = ""

        If (so.LicencaSoftware = "444543494F20474F4E43414C564553-FREE") Then
            tipolicenca = "  Edson Rocha"
        Else
            tipolicenca = "  Trial"
        End If



        lblLicensed.Text = tipolicenca


        LabelVersion.Text = so.Versao


        'Me.LabelProductName.Text = My.Application.Info.ProductName
        'Me.LabelCopyright.Text = My.Application.Info.Copyright
        'Me.LabelCompanyName.Text = My.Application.Info.CompanyName

    End Sub
End Class