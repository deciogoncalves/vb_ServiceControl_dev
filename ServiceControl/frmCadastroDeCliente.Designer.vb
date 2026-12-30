<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCadastroDeCliente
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCadastroDeCliente))
        Me.btConsultaCep = New System.Windows.Forms.Button()
        Me.txtCliNome = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblCep = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtRua = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtBairro = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtCidade = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtUF = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtTelFixo = New System.Windows.Forms.TextBox()
        Me.txtCel = New System.Windows.Forms.TextBox()
        Me.cbWatsApp = New System.Windows.Forms.CheckBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtMail = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtComplemento = New System.Windows.Forms.TextBox()
        Me.rbSexoM = New System.Windows.Forms.RadioButton()
        Me.rbSexoF = New System.Windows.Forms.RadioButton()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.Label8 = New System.Windows.Forms.Label()
        Me.lblOper = New System.Windows.Forms.Label()
        Me.cmbOperadora = New System.Windows.Forms.ComboBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtCodIntCli = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtNumero = New System.Windows.Forms.TextBox()
        Me.txtCep = New System.Windows.Forms.MaskedTextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtContato = New System.Windows.Forms.TextBox()
        Me.pnDadosCliente = New System.Windows.Forms.Panel()
        Me.picFotoCli = New System.Windows.Forms.PictureBox()
        Me.picWatsApp = New System.Windows.Forms.PictureBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pSave = New System.Windows.Forms.PictureBox()
        Me.lblTituloForm = New System.Windows.Forms.Label()
        Me.pnDadosCliente.SuspendLayout()
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picWatsApp, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.pSave, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btConsultaCep
        '
        Me.btConsultaCep.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btConsultaCep.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btConsultaCep.Location = New System.Drawing.Point(175, 24)
        Me.btConsultaCep.Margin = New System.Windows.Forms.Padding(4)
        Me.btConsultaCep.Name = "btConsultaCep"
        Me.btConsultaCep.Size = New System.Drawing.Size(104, 32)
        Me.btConsultaCep.TabIndex = 0
        Me.btConsultaCep.Text = "Buscar CEP"
        Me.btConsultaCep.UseVisualStyleBackColor = True
        '
        'txtCliNome
        '
        Me.txtCliNome.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCliNome.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCliNome.Location = New System.Drawing.Point(181, 19)
        Me.txtCliNome.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCliNome.MaxLength = 50
        Me.txtCliNome.Name = "txtCliNome"
        Me.txtCliNome.Size = New System.Drawing.Size(743, 30)
        Me.txtCliNome.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(182, 1)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(188, 18)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Cliente Nome Completo"
        '
        'lblCep
        '
        Me.lblCep.AutoSize = True
        Me.lblCep.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCep.Location = New System.Drawing.Point(16, 0)
        Me.lblCep.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCep.Name = "lblCep"
        Me.lblCep.Size = New System.Drawing.Size(42, 18)
        Me.lblCep.TabIndex = 4
        Me.lblCep.Text = "CEP"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(16, 59)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(88, 18)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Nome Rua"
        '
        'txtRua
        '
        Me.txtRua.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtRua.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRua.Location = New System.Drawing.Point(20, 78)
        Me.txtRua.Margin = New System.Windows.Forms.Padding(4)
        Me.txtRua.MaxLength = 30
        Me.txtRua.Name = "txtRua"
        Me.txtRua.Size = New System.Drawing.Size(405, 30)
        Me.txtRua.TabIndex = 10
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(16, 115)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(54, 18)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Bairro"
        '
        'txtBairro
        '
        Me.txtBairro.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBairro.Location = New System.Drawing.Point(20, 135)
        Me.txtBairro.Margin = New System.Windows.Forms.Padding(4)
        Me.txtBairro.MaxLength = 20
        Me.txtBairro.Name = "txtBairro"
        Me.txtBairro.Size = New System.Drawing.Size(392, 30)
        Me.txtBairro.TabIndex = 13
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(421, 115)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(146, 18)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Cidade\Localidade"
        '
        'txtCidade
        '
        Me.txtCidade.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCidade.Location = New System.Drawing.Point(425, 135)
        Me.txtCidade.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCidade.MaxLength = 30
        Me.txtCidade.Name = "txtCidade"
        Me.txtCidade.Size = New System.Drawing.Size(377, 30)
        Me.txtCidade.TabIndex = 14
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(827, 115)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(30, 18)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "UF"
        '
        'txtUF
        '
        Me.txtUF.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUF.Location = New System.Drawing.Point(831, 135)
        Me.txtUF.Margin = New System.Windows.Forms.Padding(4)
        Me.txtUF.MaxLength = 2
        Me.txtUF.Name = "txtUF"
        Me.txtUF.Size = New System.Drawing.Size(57, 30)
        Me.txtUF.TabIndex = 15
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(172, 98)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(110, 18)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "Telefone Fixo"
        '
        'txtTelFixo
        '
        Me.txtTelFixo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTelFixo.Location = New System.Drawing.Point(176, 118)
        Me.txtTelFixo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtTelFixo.MaxLength = 12
        Me.txtTelFixo.Name = "txtTelFixo"
        Me.txtTelFixo.Size = New System.Drawing.Size(236, 30)
        Me.txtTelFixo.TabIndex = 6
        '
        'txtCel
        '
        Me.txtCel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCel.Location = New System.Drawing.Point(435, 118)
        Me.txtCel.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCel.MaxLength = 12
        Me.txtCel.Name = "txtCel"
        Me.txtCel.Size = New System.Drawing.Size(236, 30)
        Me.txtCel.TabIndex = 7
        '
        'cbWatsApp
        '
        Me.cbWatsApp.AutoSize = True
        Me.cbWatsApp.Location = New System.Drawing.Point(735, 125)
        Me.cbWatsApp.Margin = New System.Windows.Forms.Padding(4)
        Me.cbWatsApp.Name = "cbWatsApp"
        Me.cbWatsApp.Size = New System.Drawing.Size(18, 17)
        Me.cbWatsApp.TabIndex = 17
        Me.cbWatsApp.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(554, 48)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(48, 18)
        Me.Label9.TabIndex = 19
        Me.Label9.Text = "email"
        '
        'txtMail
        '
        Me.txtMail.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMail.Location = New System.Drawing.Point(558, 67)
        Me.txtMail.Margin = New System.Windows.Forms.Padding(4)
        Me.txtMail.MaxLength = 50
        Me.txtMail.Name = "txtMail"
        Me.txtMail.Size = New System.Drawing.Size(610, 30)
        Me.txtMail.TabIndex = 3
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(536, 59)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(113, 18)
        Me.Label10.TabIndex = 21
        Me.Label10.Text = "Complemento"
        '
        'txtComplemento
        '
        Me.txtComplemento.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtComplemento.Location = New System.Drawing.Point(540, 78)
        Me.txtComplemento.Margin = New System.Windows.Forms.Padding(4)
        Me.txtComplemento.MaxLength = 50
        Me.txtComplemento.Name = "txtComplemento"
        Me.txtComplemento.Size = New System.Drawing.Size(335, 30)
        Me.txtComplemento.TabIndex = 12
        '
        'rbSexoM
        '
        Me.rbSexoM.AutoSize = True
        Me.rbSexoM.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbSexoM.Location = New System.Drawing.Point(171, 55)
        Me.rbSexoM.Margin = New System.Windows.Forms.Padding(4)
        Me.rbSexoM.Name = "rbSexoM"
        Me.rbSexoM.Size = New System.Drawing.Size(101, 21)
        Me.rbSexoM.TabIndex = 4
        Me.rbSexoM.TabStop = True
        Me.rbSexoM.Text = "Masculino"
        Me.rbSexoM.UseVisualStyleBackColor = True
        Me.rbSexoM.Visible = False
        '
        'rbSexoF
        '
        Me.rbSexoF.AutoSize = True
        Me.rbSexoF.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbSexoF.Location = New System.Drawing.Point(311, 55)
        Me.rbSexoF.Margin = New System.Windows.Forms.Padding(4)
        Me.rbSexoF.Name = "rbSexoF"
        Me.rbSexoF.Size = New System.Drawing.Size(94, 21)
        Me.rbSexoF.TabIndex = 5
        Me.rbSexoF.TabStop = True
        Me.rbSexoF.Text = "Feminino"
        Me.rbSexoF.UseVisualStyleBackColor = True
        Me.rbSexoF.Visible = False
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "UserWoman.jpg")
        Me.ImageList1.Images.SetKeyName(1, "UserMan.jpg")
        Me.ImageList1.Images.SetKeyName(2, "whatsapp01.png")
        Me.ImageList1.Images.SetKeyName(3, "ponto-de-interrogacao_318-52837.jpg")
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(437, 95)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(61, 18)
        Me.Label8.TabIndex = 27
        Me.Label8.Text = "Celular"
        '
        'lblOper
        '
        Me.lblOper.AutoSize = True
        Me.lblOper.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOper.Location = New System.Drawing.Point(431, 150)
        Me.lblOper.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblOper.Name = "lblOper"
        Me.lblOper.Size = New System.Drawing.Size(181, 18)
        Me.lblOper.TabIndex = 28
        Me.lblOper.Text = "Selecione a Operadora"
        '
        'cmbOperadora
        '
        Me.cmbOperadora.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbOperadora.FormattingEnabled = True
        Me.cmbOperadora.Location = New System.Drawing.Point(435, 169)
        Me.cmbOperadora.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbOperadora.MaxLength = 12
        Me.cmbOperadora.Name = "cmbOperadora"
        Me.cmbOperadora.Size = New System.Drawing.Size(236, 33)
        Me.cmbOperadora.TabIndex = 8
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(18, 1)
        Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(119, 18)
        Me.Label12.TabIndex = 31
        Me.Label12.Text = "Cliente Código"
        '
        'txtCodIntCli
        '
        Me.txtCodIntCli.Enabled = False
        Me.txtCodIntCli.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCodIntCli.Location = New System.Drawing.Point(4, 23)
        Me.txtCodIntCli.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCodIntCli.MaxLength = 20
        Me.txtCodIntCli.Name = "txtCodIntCli"
        Me.txtCodIntCli.Size = New System.Drawing.Size(153, 30)
        Me.txtCodIntCli.TabIndex = 30
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(439, 59)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(68, 18)
        Me.Label13.TabIndex = 32
        Me.Label13.Text = "Número"
        '
        'txtNumero
        '
        Me.txtNumero.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtNumero.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNumero.Location = New System.Drawing.Point(435, 78)
        Me.txtNumero.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNumero.MaxLength = 10
        Me.txtNumero.Name = "txtNumero"
        Me.txtNumero.Size = New System.Drawing.Size(95, 30)
        Me.txtNumero.TabIndex = 11
        '
        'txtCep
        '
        Me.txtCep.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCep.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCep.Location = New System.Drawing.Point(20, 23)
        Me.txtCep.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCep.Mask = "99999-999"
        Me.txtCep.Name = "txtCep"
        Me.txtCep.Size = New System.Drawing.Size(117, 30)
        Me.txtCep.TabIndex = 9
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(928, -1)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(68, 18)
        Me.Label2.TabIndex = 36
        Me.Label2.Text = "Contato"
        '
        'txtContato
        '
        Me.txtContato.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtContato.Location = New System.Drawing.Point(932, 19)
        Me.txtContato.Margin = New System.Windows.Forms.Padding(4)
        Me.txtContato.MaxLength = 12
        Me.txtContato.Name = "txtContato"
        Me.txtContato.Size = New System.Drawing.Size(236, 30)
        Me.txtContato.TabIndex = 2
        '
        'pnDadosCliente
        '
        Me.pnDadosCliente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnDadosCliente.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.pnDadosCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDadosCliente.Controls.Add(Me.picFotoCli)
        Me.pnDadosCliente.Controls.Add(Me.txtContato)
        Me.pnDadosCliente.Controls.Add(Me.Label2)
        Me.pnDadosCliente.Controls.Add(Me.txtCliNome)
        Me.pnDadosCliente.Controls.Add(Me.Label1)
        Me.pnDadosCliente.Controls.Add(Me.Label12)
        Me.pnDadosCliente.Controls.Add(Me.txtTelFixo)
        Me.pnDadosCliente.Controls.Add(Me.txtCodIntCli)
        Me.pnDadosCliente.Controls.Add(Me.Label7)
        Me.pnDadosCliente.Controls.Add(Me.cmbOperadora)
        Me.pnDadosCliente.Controls.Add(Me.lblOper)
        Me.pnDadosCliente.Controls.Add(Me.rbSexoM)
        Me.pnDadosCliente.Controls.Add(Me.rbSexoF)
        Me.pnDadosCliente.Controls.Add(Me.Label8)
        Me.pnDadosCliente.Controls.Add(Me.txtCel)
        Me.pnDadosCliente.Controls.Add(Me.cbWatsApp)
        Me.pnDadosCliente.Controls.Add(Me.picWatsApp)
        Me.pnDadosCliente.Controls.Add(Me.txtMail)
        Me.pnDadosCliente.Controls.Add(Me.Label9)
        Me.pnDadosCliente.Location = New System.Drawing.Point(28, 62)
        Me.pnDadosCliente.Margin = New System.Windows.Forms.Padding(4)
        Me.pnDadosCliente.Name = "pnDadosCliente"
        Me.pnDadosCliente.Size = New System.Drawing.Size(1223, 216)
        Me.pnDadosCliente.TabIndex = 38
        '
        'picFotoCli
        '
        Me.picFotoCli.BackColor = System.Drawing.Color.White
        Me.picFotoCli.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picFotoCli.Image = Global.ServiceControl.My.Resources.Resources.ponto_de_interrogacao_318_52837
        Me.picFotoCli.ImageLocation = ""
        Me.picFotoCli.InitialImage = Global.ServiceControl.My.Resources.Resources.UserWoman
        Me.picFotoCli.Location = New System.Drawing.Point(19, 73)
        Me.picFotoCli.Margin = New System.Windows.Forms.Padding(4)
        Me.picFotoCli.Name = "picFotoCli"
        Me.picFotoCli.Size = New System.Drawing.Size(125, 124)
        Me.picFotoCli.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picFotoCli.TabIndex = 24
        Me.picFotoCli.TabStop = False
        Me.picFotoCli.Tag = "Clique aqui para inserir uma foto"
        '
        'picWatsApp
        '
        Me.picWatsApp.Image = Global.ServiceControl.My.Resources.Resources.whatsapp02
        Me.picWatsApp.Location = New System.Drawing.Point(680, 114)
        Me.picWatsApp.Margin = New System.Windows.Forms.Padding(4)
        Me.picWatsApp.Name = "picWatsApp"
        Me.picWatsApp.Size = New System.Drawing.Size(35, 35)
        Me.picWatsApp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.picWatsApp.TabIndex = 22
        Me.picWatsApp.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.pSave)
        Me.Panel1.Controls.Add(Me.txtCep)
        Me.Panel1.Controls.Add(Me.btConsultaCep)
        Me.Panel1.Controls.Add(Me.lblCep)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.txtRua)
        Me.Panel1.Controls.Add(Me.txtUF)
        Me.Panel1.Controls.Add(Me.txtNumero)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.txtCidade)
        Me.Panel1.Controls.Add(Me.Label13)
        Me.Panel1.Controls.Add(Me.txtBairro)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.txtComplemento)
        Me.Panel1.Location = New System.Drawing.Point(28, 287)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1223, 190)
        Me.Panel1.TabIndex = 39
        '
        'pSave
        '
        Me.pSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pSave.Image = Global.ServiceControl.My.Resources.Resources.logo_Save_copy_copy
        Me.pSave.Location = New System.Drawing.Point(1057, 24)
        Me.pSave.Margin = New System.Windows.Forms.Padding(4)
        Me.pSave.Name = "pSave"
        Me.pSave.Size = New System.Drawing.Size(120, 129)
        Me.pSave.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pSave.TabIndex = 145
        Me.pSave.TabStop = False
        '
        'lblTituloForm
        '
        Me.lblTituloForm.AutoSize = True
        Me.lblTituloForm.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloForm.Location = New System.Drawing.Point(16, 11)
        Me.lblTituloForm.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTituloForm.Name = "lblTituloForm"
        Me.lblTituloForm.Size = New System.Drawing.Size(367, 42)
        Me.lblTituloForm.TabIndex = 40
        Me.lblTituloForm.Text = "Cadastro de Cliente"
        '
        'frmCadastroDeCliente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(1276, 512)
        Me.Controls.Add(Me.lblTituloForm)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnDadosCliente)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCadastroDeCliente"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cadastro de cliente"
        Me.pnDadosCliente.ResumeLayout(False)
        Me.pnDadosCliente.PerformLayout()
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picWatsApp, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.pSave, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btConsultaCep As System.Windows.Forms.Button
    Friend WithEvents txtCliNome As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblCep As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtRua As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtBairro As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtCidade As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtUF As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtTelFixo As System.Windows.Forms.TextBox
    Friend WithEvents txtCel As System.Windows.Forms.TextBox
    Friend WithEvents cbWatsApp As System.Windows.Forms.CheckBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtMail As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtComplemento As System.Windows.Forms.TextBox
    Friend WithEvents picWatsApp As System.Windows.Forms.PictureBox
    Friend WithEvents picFotoCli As System.Windows.Forms.PictureBox
    Friend WithEvents rbSexoM As System.Windows.Forms.RadioButton
    Friend WithEvents rbSexoF As System.Windows.Forms.RadioButton
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents lblOper As System.Windows.Forms.Label
    Friend WithEvents cmbOperadora As System.Windows.Forms.ComboBox
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtCodIntCli As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtNumero As System.Windows.Forms.TextBox
    Friend WithEvents txtCep As System.Windows.Forms.MaskedTextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtContato As System.Windows.Forms.TextBox
    Friend WithEvents pnDadosCliente As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblTituloForm As System.Windows.Forms.Label
    Friend WithEvents pSave As System.Windows.Forms.PictureBox
End Class
