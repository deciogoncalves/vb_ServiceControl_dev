<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConfig
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmConfig))
        Me.txtNomeFantasia = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.btSave = New System.Windows.Forms.Button()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.grEmpresa = New System.Windows.Forms.GroupBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtMsgAvisoRet = New System.Windows.Forms.TextBox()
        Me.lblLine = New System.Windows.Forms.Label()
        Me.pSave = New System.Windows.Forms.PictureBox()
        Me.txtLogoAlternativo = New System.Windows.Forms.TextBox()
        Me.linkLogoImpressao = New System.Windows.Forms.LinkLabel()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtLogoFormPrint = New System.Windows.Forms.TextBox()
        Me.lblTimePic = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtURL = New System.Windows.Forms.TextBox()
        Me.txtUF = New System.Windows.Forms.TextBox()
        Me.txtBairro = New System.Windows.Forms.TextBox()
        Me.TrackBar1 = New System.Windows.Forms.TrackBar()
        Me.LinkLabel3 = New System.Windows.Forms.LinkLabel()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.btSaveLogo = New System.Windows.Forms.Button()
        Me.txtNumero = New System.Windows.Forms.TextBox()
        Me.btSaveFolderLogo = New System.Windows.Forms.Button()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtTelefone02 = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtTelefone01 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtEndereco = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtLogoEmpresa = New System.Windows.Forms.TextBox()
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.rbNormal = New System.Windows.Forms.RadioButton()
        Me.rbStretch = New System.Windows.Forms.RadioButton()
        Me.rbCenterImage = New System.Windows.Forms.RadioButton()
        Me.rbAutoSize = New System.Windows.Forms.RadioButton()
        Me.rbZoom = New System.Windows.Forms.RadioButton()
        Me.grSoftware = New System.Windows.Forms.GroupBox()
        Me.picHash = New System.Windows.Forms.PictureBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtSerialHD = New System.Windows.Forms.TextBox()
        Me.LinkLabel2 = New System.Windows.Forms.LinkLabel()
        Me.txtSerialKey = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtNumeroOS = New System.Windows.Forms.TextBox()
        Me.lbltitulo = New System.Windows.Forms.Label()
        Me.btTestaConn = New System.Windows.Forms.Button()
        Me.cmbBD = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtStringConn = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmbPrinter = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.FolderPictureLogo = New System.Windows.Forms.FolderBrowserDialog()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.picFotoCli = New System.Windows.Forms.PictureBox()
        Me.ToolTip2 = New System.Windows.Forms.ToolTip(Me.components)
        Me.lblMsG = New System.Windows.Forms.Label()
        Me.tm_msg = New System.Windows.Forms.Timer(Me.components)
        Me.grEmpresa.SuspendLayout()
        CType(Me.pSave, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TrackBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grSoftware.SuspendLayout()
        CType(Me.picHash, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtNomeFantasia
        '
        Me.txtNomeFantasia.Location = New System.Drawing.Point(17, 230)
        Me.txtNomeFantasia.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNomeFantasia.MaxLength = 50
        Me.txtNomeFantasia.Name = "txtNomeFantasia"
        Me.txtNomeFantasia.Size = New System.Drawing.Size(640, 26)
        Me.txtNomeFantasia.TabIndex = 1
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(17, 210)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(146, 18)
        Me.Label5.TabIndex = 48
        Me.Label5.Text = "Nome da empresa"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "serial.txt"
        '
        'btSave
        '
        Me.btSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btSave.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btSave.Location = New System.Drawing.Point(9, 763)
        Me.btSave.Margin = New System.Windows.Forms.Padding(4)
        Me.btSave.Name = "btSave"
        Me.btSave.Size = New System.Drawing.Size(193, 53)
        Me.btSave.TabIndex = 12
        Me.btSave.Text = "Salvar Tudo"
        Me.btSave.UseVisualStyleBackColor = True
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "UserWoman.jpg")
        Me.ImageList1.Images.SetKeyName(1, "UserMan.jpg")
        Me.ImageList1.Images.SetKeyName(2, "whatsapp01.png")
        Me.ImageList1.Images.SetKeyName(3, "ponto-de-interrogacao_318-52837.jpg")
        Me.ImageList1.Images.SetKeyName(4, "alert_red.png")
        Me.ImageList1.Images.SetKeyName(5, "alert_green.png")
        Me.ImageList1.Images.SetKeyName(6, "alert_orange.png")
        Me.ImageList1.Images.SetKeyName(7, "Certo.bmp")
        '
        'grEmpresa
        '
        Me.grEmpresa.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grEmpresa.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.grEmpresa.Controls.Add(Me.Label14)
        Me.grEmpresa.Controls.Add(Me.txtMsgAvisoRet)
        Me.grEmpresa.Controls.Add(Me.lblLine)
        Me.grEmpresa.Controls.Add(Me.pSave)
        Me.grEmpresa.Controls.Add(Me.txtLogoAlternativo)
        Me.grEmpresa.Controls.Add(Me.linkLogoImpressao)
        Me.grEmpresa.Controls.Add(Me.Label12)
        Me.grEmpresa.Controls.Add(Me.txtLogoFormPrint)
        Me.grEmpresa.Controls.Add(Me.lblTimePic)
        Me.grEmpresa.Controls.Add(Me.Label11)
        Me.grEmpresa.Controls.Add(Me.Label10)
        Me.grEmpresa.Controls.Add(Me.txtURL)
        Me.grEmpresa.Controls.Add(Me.txtUF)
        Me.grEmpresa.Controls.Add(Me.txtBairro)
        Me.grEmpresa.Controls.Add(Me.TrackBar1)
        Me.grEmpresa.Controls.Add(Me.LinkLabel3)
        Me.grEmpresa.Controls.Add(Me.Label9)
        Me.grEmpresa.Controls.Add(Me.btSaveLogo)
        Me.grEmpresa.Controls.Add(Me.txtNumero)
        Me.grEmpresa.Controls.Add(Me.btSaveFolderLogo)
        Me.grEmpresa.Controls.Add(Me.Label8)
        Me.grEmpresa.Controls.Add(Me.txtTelefone02)
        Me.grEmpresa.Controls.Add(Me.Label7)
        Me.grEmpresa.Controls.Add(Me.txtTelefone01)
        Me.grEmpresa.Controls.Add(Me.Label6)
        Me.grEmpresa.Controls.Add(Me.txtEndereco)
        Me.grEmpresa.Controls.Add(Me.Label4)
        Me.grEmpresa.Controls.Add(Me.txtLogoEmpresa)
        Me.grEmpresa.Controls.Add(Me.LinkLabel1)
        Me.grEmpresa.Controls.Add(Me.txtNomeFantasia)
        Me.grEmpresa.Controls.Add(Me.Label5)
        Me.grEmpresa.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grEmpresa.Location = New System.Drawing.Point(4, 138)
        Me.grEmpresa.Margin = New System.Windows.Forms.Padding(4)
        Me.grEmpresa.Name = "grEmpresa"
        Me.grEmpresa.Padding = New System.Windows.Forms.Padding(4)
        Me.grEmpresa.Size = New System.Drawing.Size(1229, 373)
        Me.grEmpresa.TabIndex = 70
        Me.grEmpresa.TabStop = False
        Me.grEmpresa.Text = "Dados da Empresa"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(23, 316)
        Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(244, 18)
        Me.Label14.TabIndex = 150
        Me.Label14.Text = "Mensagem de Aviso de retirada"
        '
        'txtMsgAvisoRet
        '
        Me.txtMsgAvisoRet.Location = New System.Drawing.Point(20, 338)
        Me.txtMsgAvisoRet.Margin = New System.Windows.Forms.Padding(4)
        Me.txtMsgAvisoRet.Name = "txtMsgAvisoRet"
        Me.txtMsgAvisoRet.Size = New System.Drawing.Size(1193, 26)
        Me.txtMsgAvisoRet.TabIndex = 149
        '
        'lblLine
        '
        Me.lblLine.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblLine.BackColor = System.Drawing.Color.Gray
        Me.lblLine.Location = New System.Drawing.Point(23, 196)
        Me.lblLine.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblLine.Name = "lblLine"
        Me.lblLine.Size = New System.Drawing.Size(1192, 12)
        Me.lblLine.TabIndex = 148
        '
        'pSave
        '
        Me.pSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pSave.Image = Global.ServiceControl.My.Resources.Resources.logo_Save_copy_copy
        Me.pSave.Location = New System.Drawing.Point(1093, 60)
        Me.pSave.Margin = New System.Windows.Forms.Padding(4)
        Me.pSave.Name = "pSave"
        Me.pSave.Size = New System.Drawing.Size(97, 86)
        Me.pSave.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pSave.TabIndex = 147
        Me.pSave.TabStop = False
        '
        'txtLogoAlternativo
        '
        Me.txtLogoAlternativo.Location = New System.Drawing.Point(20, 113)
        Me.txtLogoAlternativo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtLogoAlternativo.MaxLength = 50
        Me.txtLogoAlternativo.Name = "txtLogoAlternativo"
        Me.txtLogoAlternativo.Size = New System.Drawing.Size(655, 26)
        Me.txtLogoAlternativo.TabIndex = 78
        '
        'linkLogoImpressao
        '
        Me.linkLogoImpressao.AutoSize = True
        Me.linkLogoImpressao.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.linkLogoImpressao.Image = Global.ServiceControl.My.Resources.Resources.default16
        Me.linkLogoImpressao.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.linkLogoImpressao.Location = New System.Drawing.Point(561, 31)
        Me.linkLogoImpressao.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.linkLogoImpressao.Name = "linkLogoImpressao"
        Me.linkLogoImpressao.Size = New System.Drawing.Size(395, 24)
        Me.linkLogoImpressao.TabIndex = 88
        Me.linkLogoImpressao.TabStop = True
        Me.linkLogoImpressao.Text = "      Carregar Logo do formulário de impressão"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(20, 143)
        Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(176, 18)
        Me.Label12.TabIndex = 90
        Me.Label12.Text = "url do site da empresa"
        '
        'txtLogoFormPrint
        '
        Me.txtLogoFormPrint.Location = New System.Drawing.Point(561, 60)
        Me.txtLogoFormPrint.Margin = New System.Windows.Forms.Padding(4)
        Me.txtLogoFormPrint.MaxLength = 10
        Me.txtLogoFormPrint.Name = "txtLogoFormPrint"
        Me.txtLogoFormPrint.Size = New System.Drawing.Size(473, 26)
        Me.txtLogoFormPrint.TabIndex = 87
        '
        'lblTimePic
        '
        Me.lblTimePic.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTimePic.Location = New System.Drawing.Point(732, 194)
        Me.lblTimePic.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTimePic.Name = "lblTimePic"
        Me.lblTimePic.Size = New System.Drawing.Size(87, 18)
        Me.lblTimePic.TabIndex = 84
        Me.lblTimePic.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(983, 194)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(0, 18)
        Me.Label11.TabIndex = 83
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(1152, 260)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(30, 18)
        Me.Label10.TabIndex = 77
        Me.Label10.Text = "UF"
        '
        'txtURL
        '
        Me.txtURL.Location = New System.Drawing.Point(20, 164)
        Me.txtURL.Margin = New System.Windows.Forms.Padding(4)
        Me.txtURL.MaxLength = 60
        Me.txtURL.Name = "txtURL"
        Me.txtURL.Size = New System.Drawing.Size(1015, 26)
        Me.txtURL.TabIndex = 89
        '
        'txtUF
        '
        Me.txtUF.Location = New System.Drawing.Point(1156, 279)
        Me.txtUF.Margin = New System.Windows.Forms.Padding(4)
        Me.txtUF.MaxLength = 2
        Me.txtUF.Name = "txtUF"
        Me.txtUF.Size = New System.Drawing.Size(57, 26)
        Me.txtUF.TabIndex = 7
        '
        'txtBairro
        '
        Me.txtBairro.Location = New System.Drawing.Point(765, 279)
        Me.txtBairro.Margin = New System.Windows.Forms.Padding(4)
        Me.txtBairro.MaxLength = 50
        Me.txtBairro.Name = "txtBairro"
        Me.txtBairro.Size = New System.Drawing.Size(381, 26)
        Me.txtBairro.TabIndex = 6
        '
        'TrackBar1
        '
        Me.TrackBar1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.TrackBar1.Location = New System.Drawing.Point(684, 108)
        Me.TrackBar1.Margin = New System.Windows.Forms.Padding(4)
        Me.TrackBar1.Name = "TrackBar1"
        Me.TrackBar1.Size = New System.Drawing.Size(181, 56)
        Me.TrackBar1.TabIndex = 86
        Me.TrackBar1.TickStyle = System.Windows.Forms.TickStyle.TopLeft
        Me.TrackBar1.Value = 5
        '
        'LinkLabel3
        '
        Me.LinkLabel3.AutoSize = True
        Me.LinkLabel3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LinkLabel3.Image = Global.ServiceControl.My.Resources.Resources.default16
        Me.LinkLabel3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LinkLabel3.Location = New System.Drawing.Point(15, 91)
        Me.LinkLabel3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LinkLabel3.Name = "LinkLabel3"
        Me.LinkLabel3.Size = New System.Drawing.Size(326, 24)
        Me.LinkLabel3.TabIndex = 80
        Me.LinkLabel3.TabStop = True
        Me.LinkLabel3.Text = "      Selecionar pasta para vários logos"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(765, 260)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(54, 18)
        Me.Label9.TabIndex = 74
        Me.Label9.Text = "Bairro"
        '
        'btSaveLogo
        '
        Me.btSaveLogo.BackColor = System.Drawing.Color.Gainsboro
        Me.btSaveLogo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btSaveLogo.Location = New System.Drawing.Point(354, 15)
        Me.btSaveLogo.Margin = New System.Windows.Forms.Padding(4)
        Me.btSaveLogo.Name = "btSaveLogo"
        Me.btSaveLogo.Size = New System.Drawing.Size(161, 31)
        Me.btSaveLogo.TabIndex = 85
        Me.btSaveLogo.Text = "Salvar "
        Me.btSaveLogo.UseVisualStyleBackColor = False
        Me.btSaveLogo.Visible = False
        '
        'txtNumero
        '
        Me.txtNumero.Location = New System.Drawing.Point(601, 279)
        Me.txtNumero.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNumero.MaxLength = 50
        Me.txtNumero.Name = "txtNumero"
        Me.txtNumero.Size = New System.Drawing.Size(155, 26)
        Me.txtNumero.TabIndex = 5
        '
        'btSaveFolderLogo
        '
        Me.btSaveFolderLogo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btSaveFolderLogo.Location = New System.Drawing.Point(377, 15)
        Me.btSaveFolderLogo.Margin = New System.Windows.Forms.Padding(4)
        Me.btSaveFolderLogo.Name = "btSaveFolderLogo"
        Me.btSaveFolderLogo.Size = New System.Drawing.Size(161, 31)
        Me.btSaveFolderLogo.TabIndex = 81
        Me.btSaveFolderLogo.Text = "Salvar "
        Me.btSaveFolderLogo.UseVisualStyleBackColor = True
        Me.btSaveFolderLogo.Visible = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(601, 260)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(68, 18)
        Me.Label8.TabIndex = 72
        Me.Label8.Text = "Número"
        '
        'txtTelefone02
        '
        Me.txtTelefone02.Location = New System.Drawing.Point(944, 230)
        Me.txtTelefone02.Margin = New System.Windows.Forms.Padding(4)
        Me.txtTelefone02.MaxLength = 15
        Me.txtTelefone02.Name = "txtTelefone02"
        Me.txtTelefone02.Size = New System.Drawing.Size(268, 26)
        Me.txtTelefone02.TabIndex = 3
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(944, 210)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(87, 18)
        Me.Label7.TabIndex = 70
        Me.Label7.Text = "Telefone 2"
        '
        'txtTelefone01
        '
        Me.txtTelefone01.Location = New System.Drawing.Point(667, 230)
        Me.txtTelefone01.Margin = New System.Windows.Forms.Padding(4)
        Me.txtTelefone01.MaxLength = 15
        Me.txtTelefone01.Name = "txtTelefone01"
        Me.txtTelefone01.Size = New System.Drawing.Size(268, 26)
        Me.txtTelefone01.TabIndex = 2
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(667, 210)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(87, 18)
        Me.Label6.TabIndex = 68
        Me.Label6.Text = "Telefone 1"
        '
        'txtEndereco
        '
        Me.txtEndereco.Location = New System.Drawing.Point(19, 279)
        Me.txtEndereco.Margin = New System.Windows.Forms.Padding(4)
        Me.txtEndereco.MaxLength = 50
        Me.txtEndereco.Name = "txtEndereco"
        Me.txtEndereco.Size = New System.Drawing.Size(573, 26)
        Me.txtEndereco.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(19, 260)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(80, 18)
        Me.Label4.TabIndex = 66
        Me.Label4.Text = "Endereço"
        '
        'txtLogoEmpresa
        '
        Me.txtLogoEmpresa.Location = New System.Drawing.Point(19, 60)
        Me.txtLogoEmpresa.Margin = New System.Windows.Forms.Padding(4)
        Me.txtLogoEmpresa.MaxLength = 10
        Me.txtLogoEmpresa.Name = "txtLogoEmpresa"
        Me.txtLogoEmpresa.Size = New System.Drawing.Size(533, 26)
        Me.txtLogoEmpresa.TabIndex = 0
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LinkLabel1.Image = Global.ServiceControl.My.Resources.Resources.default16
        Me.LinkLabel1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LinkLabel1.Location = New System.Drawing.Point(15, 30)
        Me.LinkLabel1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(266, 24)
        Me.LinkLabel1.TabIndex = 53
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "      Carregar Logo da empresa"
        '
        'rbNormal
        '
        Me.rbNormal.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rbNormal.AutoSize = True
        Me.rbNormal.Location = New System.Drawing.Point(656, 12)
        Me.rbNormal.Margin = New System.Windows.Forms.Padding(4)
        Me.rbNormal.Name = "rbNormal"
        Me.rbNormal.Size = New System.Drawing.Size(84, 24)
        Me.rbNormal.TabIndex = 65
        Me.rbNormal.TabStop = True
        Me.rbNormal.Text = "Normal"
        Me.rbNormal.UseVisualStyleBackColor = True
        Me.rbNormal.Visible = False
        '
        'rbStretch
        '
        Me.rbStretch.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rbStretch.AutoSize = True
        Me.rbStretch.Location = New System.Drawing.Point(1087, 12)
        Me.rbStretch.Margin = New System.Windows.Forms.Padding(4)
        Me.rbStretch.Name = "rbStretch"
        Me.rbStretch.Size = New System.Drawing.Size(139, 24)
        Me.rbStretch.TabIndex = 64
        Me.rbStretch.TabStop = True
        Me.rbStretch.Text = "Stretch Image "
        Me.rbStretch.UseVisualStyleBackColor = True
        Me.rbStretch.Visible = False
        '
        'rbCenterImage
        '
        Me.rbCenterImage.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rbCenterImage.AutoSize = True
        Me.rbCenterImage.Location = New System.Drawing.Point(951, 12)
        Me.rbCenterImage.Margin = New System.Windows.Forms.Padding(4)
        Me.rbCenterImage.Name = "rbCenterImage"
        Me.rbCenterImage.Size = New System.Drawing.Size(130, 24)
        Me.rbCenterImage.TabIndex = 63
        Me.rbCenterImage.TabStop = True
        Me.rbCenterImage.Text = "Center Image"
        Me.rbCenterImage.UseVisualStyleBackColor = True
        Me.rbCenterImage.Visible = False
        '
        'rbAutoSize
        '
        Me.rbAutoSize.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rbAutoSize.AutoSize = True
        Me.rbAutoSize.Location = New System.Drawing.Point(831, 12)
        Me.rbAutoSize.Margin = New System.Windows.Forms.Padding(4)
        Me.rbAutoSize.Name = "rbAutoSize"
        Me.rbAutoSize.Size = New System.Drawing.Size(107, 24)
        Me.rbAutoSize.TabIndex = 62
        Me.rbAutoSize.TabStop = True
        Me.rbAutoSize.Text = "Auto Size "
        Me.rbAutoSize.UseVisualStyleBackColor = True
        Me.rbAutoSize.Visible = False
        '
        'rbZoom
        '
        Me.rbZoom.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rbZoom.AutoSize = True
        Me.rbZoom.Location = New System.Drawing.Point(753, 12)
        Me.rbZoom.Margin = New System.Windows.Forms.Padding(4)
        Me.rbZoom.Name = "rbZoom"
        Me.rbZoom.Size = New System.Drawing.Size(71, 24)
        Me.rbZoom.TabIndex = 61
        Me.rbZoom.TabStop = True
        Me.rbZoom.Text = "Zoom"
        Me.rbZoom.UseVisualStyleBackColor = True
        Me.rbZoom.Visible = False
        '
        'grSoftware
        '
        Me.grSoftware.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grSoftware.BackColor = System.Drawing.Color.Gainsboro
        Me.grSoftware.Controls.Add(Me.picHash)
        Me.grSoftware.Controls.Add(Me.Label3)
        Me.grSoftware.Controls.Add(Me.txtSerialHD)
        Me.grSoftware.Controls.Add(Me.LinkLabel2)
        Me.grSoftware.Controls.Add(Me.txtSerialKey)
        Me.grSoftware.Controls.Add(Me.rbAutoSize)
        Me.grSoftware.Controls.Add(Me.rbZoom)
        Me.grSoftware.Controls.Add(Me.rbCenterImage)
        Me.grSoftware.Controls.Add(Me.rbStretch)
        Me.grSoftware.Controls.Add(Me.rbNormal)
        Me.grSoftware.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grSoftware.Location = New System.Drawing.Point(9, 518)
        Me.grSoftware.Margin = New System.Windows.Forms.Padding(4)
        Me.grSoftware.Name = "grSoftware"
        Me.grSoftware.Padding = New System.Windows.Forms.Padding(4)
        Me.grSoftware.Size = New System.Drawing.Size(1231, 85)
        Me.grSoftware.TabIndex = 73
        Me.grSoftware.TabStop = False
        Me.grSoftware.Text = "Dados da Licença do Software"
        '
        'picHash
        '
        Me.picHash.Location = New System.Drawing.Point(620, 48)
        Me.picHash.Margin = New System.Windows.Forms.Padding(4)
        Me.picHash.Name = "picHash"
        Me.picHash.Size = New System.Drawing.Size(29, 25)
        Me.picHash.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.picHash.TabIndex = 73
        Me.picHash.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(349, 27)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(146, 18)
        Me.Label3.TabIndex = 72
        Me.Label3.Text = "Chave de ativação"
        '
        'txtSerialHD
        '
        Me.txtSerialHD.ForeColor = System.Drawing.Color.Black
        Me.txtSerialHD.Location = New System.Drawing.Point(349, 48)
        Me.txtSerialHD.Margin = New System.Windows.Forms.Padding(4)
        Me.txtSerialHD.MaxLength = 10
        Me.txtSerialHD.Name = "txtSerialHD"
        Me.txtSerialHD.Size = New System.Drawing.Size(261, 26)
        Me.txtSerialHD.TabIndex = 71
        Me.txtSerialHD.TabStop = False
        '
        'LinkLabel2
        '
        Me.LinkLabel2.AutoSize = True
        Me.LinkLabel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LinkLabel2.Image = Global.ServiceControl.My.Resources.Resources.default16
        Me.LinkLabel2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LinkLabel2.Location = New System.Drawing.Point(13, 22)
        Me.LinkLabel2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LinkLabel2.Name = "LinkLabel2"
        Me.LinkLabel2.Size = New System.Drawing.Size(178, 24)
        Me.LinkLabel2.TabIndex = 70
        Me.LinkLabel2.TabStop = True
        Me.LinkLabel2.Text = "      Carregar licença"
        '
        'txtSerialKey
        '
        Me.txtSerialKey.Location = New System.Drawing.Point(9, 47)
        Me.txtSerialKey.Margin = New System.Windows.Forms.Padding(4)
        Me.txtSerialKey.MaxLength = 10
        Me.txtSerialKey.Name = "txtSerialKey"
        Me.txtSerialKey.Size = New System.Drawing.Size(331, 26)
        Me.txtSerialKey.TabIndex = 8
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.BackColor = System.Drawing.Color.Gainsboro
        Me.GroupBox1.Controls.Add(Me.lblMsG)
        Me.GroupBox1.Controls.Add(Me.txtNumeroOS)
        Me.GroupBox1.Controls.Add(Me.lbltitulo)
        Me.GroupBox1.Controls.Add(Me.btTestaConn)
        Me.GroupBox1.Controls.Add(Me.cmbBD)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtStringConn)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(9, 610)
        Me.GroupBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBox1.Size = New System.Drawing.Size(1224, 145)
        Me.GroupBox1.TabIndex = 74
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Conexão com a base de Dados"
        '
        'txtNumeroOS
        '
        Me.txtNumeroOS.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtNumeroOS.Enabled = False
        Me.txtNumeroOS.Location = New System.Drawing.Point(1085, 47)
        Me.txtNumeroOS.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNumeroOS.MaxLength = 10
        Me.txtNumeroOS.Name = "txtNumeroOS"
        Me.txtNumeroOS.Size = New System.Drawing.Size(128, 26)
        Me.txtNumeroOS.TabIndex = 77
        Me.txtNumeroOS.TabStop = False
        '
        'lbltitulo
        '
        Me.lbltitulo.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lbltitulo.AutoSize = True
        Me.lbltitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltitulo.Location = New System.Drawing.Point(1084, 27)
        Me.lbltitulo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbltitulo.Name = "lbltitulo"
        Me.lbltitulo.Size = New System.Drawing.Size(73, 18)
        Me.lbltitulo.TabIndex = 76
        Me.lbltitulo.Text = "OS atual"
        '
        'btTestaConn
        '
        Me.btTestaConn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btTestaConn.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btTestaConn.Location = New System.Drawing.Point(305, 12)
        Me.btTestaConn.Margin = New System.Windows.Forms.Padding(4)
        Me.btTestaConn.Name = "btTestaConn"
        Me.btTestaConn.Size = New System.Drawing.Size(199, 85)
        Me.btTestaConn.TabIndex = 10
        Me.btTestaConn.Text = "Testar Conexão"
        Me.btTestaConn.UseVisualStyleBackColor = True
        '
        'cmbBD
        '
        Me.cmbBD.FormattingEnabled = True
        Me.cmbBD.Location = New System.Drawing.Point(8, 48)
        Me.cmbBD.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbBD.Name = "cmbBD"
        Me.cmbBD.Size = New System.Drawing.Size(264, 28)
        Me.cmbBD.TabIndex = 9
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(4, 26)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(123, 18)
        Me.Label1.TabIndex = 73
        Me.Label1.Text = "Base de Dados"
        '
        'txtStringConn
        '
        Me.txtStringConn.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtStringConn.Location = New System.Drawing.Point(12, 105)
        Me.txtStringConn.Margin = New System.Windows.Forms.Padding(4)
        Me.txtStringConn.MaxLength = 255
        Me.txtStringConn.Name = "txtStringConn"
        Me.txtStringConn.Size = New System.Drawing.Size(1201, 26)
        Me.txtStringConn.TabIndex = 39
        Me.txtStringConn.TabStop = False
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(8, 82)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(143, 18)
        Me.Label13.TabIndex = 38
        Me.Label13.Text = "String Connection"
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.BackColor = System.Drawing.Color.Gainsboro
        Me.GroupBox2.Controls.Add(Me.cmbPrinter)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(13, 823)
        Me.GroupBox2.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBox2.Size = New System.Drawing.Size(1216, 64)
        Me.GroupBox2.TabIndex = 75
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Visible = False
        '
        'cmbPrinter
        '
        Me.cmbPrinter.FormattingEnabled = True
        Me.cmbPrinter.Location = New System.Drawing.Point(12, 27)
        Me.cmbPrinter.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbPrinter.Name = "cmbPrinter"
        Me.cmbPrinter.Size = New System.Drawing.Size(264, 28)
        Me.cmbPrinter.TabIndex = 11
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(8, 5)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(93, 18)
        Me.Label2.TabIndex = 42
        Me.Label2.Text = "Impressora"
        '
        'picFotoCli
        '
        Me.picFotoCli.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.picFotoCli.BackColor = System.Drawing.Color.White
        Me.picFotoCli.ImageLocation = ""
        Me.picFotoCli.InitialImage = Global.ServiceControl.My.Resources.Resources.UserWoman
        Me.picFotoCli.Location = New System.Drawing.Point(9, 5)
        Me.picFotoCli.Margin = New System.Windows.Forms.Padding(4)
        Me.picFotoCli.Name = "picFotoCli"
        Me.picFotoCli.Size = New System.Drawing.Size(1231, 126)
        Me.picFotoCli.TabIndex = 47
        Me.picFotoCli.TabStop = False
        '
        'lblMsG
        '
        Me.lblMsG.AutoSize = True
        Me.lblMsG.Font = New System.Drawing.Font("Arial Narrow", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMsG.Location = New System.Drawing.Point(679, 23)
        Me.lblMsG.Name = "lblMsG"
        Me.lblMsG.Size = New System.Drawing.Size(272, 69)
        Me.lblMsG.TabIndex = 78
        Me.lblMsG.Text = "SUCESSO"
        Me.lblMsG.Visible = False
        '
        'tm_msg
        '
        Me.tm_msg.Interval = 2000
        '
        'frmConfig
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(1241, 902)
        Me.Controls.Add(Me.grEmpresa)
        Me.Controls.Add(Me.picFotoCli)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.grSoftware)
        Me.Controls.Add(Me.btSave)
        Me.Controls.Add(Me.GroupBox2)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmConfig"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Configuração do Sistema"
        Me.grEmpresa.ResumeLayout(False)
        Me.grEmpresa.PerformLayout()
        CType(Me.pSave, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TrackBar1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grSoftware.ResumeLayout(False)
        Me.grSoftware.PerformLayout()
        CType(Me.picHash, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtNomeFantasia As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents ToolTip1 As System.Windows.Forms.ToolTip
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents btSave As System.Windows.Forms.Button
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents grEmpresa As System.Windows.Forms.GroupBox
    Friend WithEvents rbNormal As System.Windows.Forms.RadioButton
    Friend WithEvents rbStretch As System.Windows.Forms.RadioButton
    Friend WithEvents rbCenterImage As System.Windows.Forms.RadioButton
    Friend WithEvents rbAutoSize As System.Windows.Forms.RadioButton
    Friend WithEvents rbZoom As System.Windows.Forms.RadioButton
    Friend WithEvents txtLogoEmpresa As System.Windows.Forms.TextBox
    Friend WithEvents LinkLabel1 As System.Windows.Forms.LinkLabel
    Friend WithEvents grSoftware As System.Windows.Forms.GroupBox
    Friend WithEvents picHash As System.Windows.Forms.PictureBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtSerialHD As System.Windows.Forms.TextBox
    Friend WithEvents LinkLabel2 As System.Windows.Forms.LinkLabel
    Friend WithEvents txtSerialKey As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtStringConn As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents btTestaConn As System.Windows.Forms.Button
    Friend WithEvents cmbBD As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents cmbPrinter As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtNumeroOS As System.Windows.Forms.TextBox
    Friend WithEvents lbltitulo As System.Windows.Forms.Label
    Friend WithEvents txtEndereco As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtTelefone01 As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtBairro As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtNumero As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtTelefone02 As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtUF As System.Windows.Forms.TextBox
    Friend WithEvents picFotoCli As System.Windows.Forms.PictureBox
    Friend WithEvents txtLogoAlternativo As System.Windows.Forms.TextBox
    Friend WithEvents LinkLabel3 As System.Windows.Forms.LinkLabel
    Friend WithEvents FolderPictureLogo As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents btSaveFolderLogo As System.Windows.Forms.Button
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents lblTimePic As System.Windows.Forms.Label
    Friend WithEvents btSaveLogo As System.Windows.Forms.Button
    Friend WithEvents TrackBar1 As System.Windows.Forms.TrackBar
    Friend WithEvents txtLogoFormPrint As System.Windows.Forms.TextBox
    Friend WithEvents linkLogoImpressao As System.Windows.Forms.LinkLabel
    Friend WithEvents txtURL As System.Windows.Forms.TextBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents pSave As System.Windows.Forms.PictureBox
    Friend WithEvents lblLine As System.Windows.Forms.Label
    Friend WithEvents txtMsgAvisoRet As System.Windows.Forms.TextBox
    Friend WithEvents ToolTip2 As System.Windows.Forms.ToolTip
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents lblMsG As System.Windows.Forms.Label
    Friend WithEvents tm_msg As System.Windows.Forms.Timer
End Class
