Public NotInheritable Class AboutBox1

    Private Sub AboutBox1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' Set the title of the form.
        Dim ApplicationTitle As String

        Dim tipolicenca As String = ""

        If (so.LicencaSoftware = "444543494F20474F4E43414C564553-FREE") Then
            tipolicenca = "  Edson Rocha"
        Else
            tipolicenca = "  Trial"
        End If
        If My.Application.Info.Title <> "" Then
            ApplicationTitle = My.Application.Info.Title
        Else
            ApplicationTitle = System.IO.Path.GetFileNameWithoutExtension(My.Application.Info.AssemblyName)
        End If
        Me.Text = String.Format("About {0}", ApplicationTitle)

        Me.LabelProductName.Text = "Controle de Ordem de Serviço" 'My.Application.Info.ProductName
        'Me.LabelVersion.Text = String.Format("Version {0}", My.Application.Info.Version.ToString)
        Me.LabelCopyright.Text = My.Application.Info.Copyright
        Me.LabelCompanyName.Text = My.Application.Info.CompanyName

        Me.TextBoxDescription.Text = "Descrição:" + vbCrLf _
                                  + "Desenvolvido por: " + vbCrLf _
                                  + "  Décio Gonçalves Serviços de Informática Ltda" + vbCrLf + vbCrLf _
                                  + "Contato: " + vbCrLf _
                                  + "  email   : decio.goncalves@outlook.com" + vbCrLf _
                                  + "  Telefone: WhatsApp (11)95628-3377 (somente mensagens)" + vbCrLf + vbCrLf _
                                  + "Licensed to: " + tipolicenca + vbCrLf _
                                  + "Key: " + so.LicencaSoftware


        Dim sVersion As String

        With My.Application.Info.Version
            'Me.Text = My.Application.Info.AssemblyName + " - Version " & .Major & "." & .Minor
            sVersion = My.Application.Info.AssemblyName + " - Versão " + so.Versao
            Me.Text = sVersion
            LabelVersion.Text = "Versão " + so.Versao
        End With

    End Sub

    Private Sub OKButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OKButton.Click
        Me.Close()
    End Sub

    Private Sub LabelVersion_Click(sender As System.Object, e As System.EventArgs) Handles LabelVersion.Click

    End Sub

    Private Sub TableLayoutPanel_Paint(sender As System.Object, e As System.Windows.Forms.PaintEventArgs) Handles TableLayoutPanel.Paint

    End Sub
End Class
