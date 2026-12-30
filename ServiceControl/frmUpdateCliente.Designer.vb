<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUpdateCliente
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUpdateCliente))
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtCep = New System.Windows.Forms.MaskedTextBox()
        Me.lblCep = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtRua = New System.Windows.Forms.TextBox()
        Me.txtUF = New System.Windows.Forms.TextBox()
        Me.txtNumero = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtCidade = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtBairro = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtComplemento = New System.Windows.Forms.TextBox()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.imgl = New System.Windows.Forms.ImageList(Me.components)
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtID = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtTelFixo = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtContato = New System.Windows.Forms.TextBox()
        Me.cmbOperadora = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblOper = New System.Windows.Forms.Label()
        Me.lblWait = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtCel = New System.Windows.Forms.TextBox()
        Me.txtCliNome = New System.Windows.Forms.TextBox()
        Me.cbWatsApp = New System.Windows.Forms.CheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtCodIntCli = New System.Windows.Forms.TextBox()
        Me.txtMail = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.rbSexoF = New System.Windows.Forms.RadioButton()
        Me.rbSexoM = New System.Windows.Forms.RadioButton()
        Me.tvwDados = New System.Windows.Forms.TreeView()
        Me.picDrop = New System.Windows.Forms.PictureBox()
        Me.picWatsApp = New System.Windows.Forms.PictureBox()
        Me.pSave = New System.Windows.Forms.PictureBox()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.picDrop, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picWatsApp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pSave, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.txtCep)
        Me.Panel2.Controls.Add(Me.lblCep)
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.txtRua)
        Me.Panel2.Controls.Add(Me.txtUF)
        Me.Panel2.Controls.Add(Me.txtNumero)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.txtCidade)
        Me.Panel2.Controls.Add(Me.Label13)
        Me.Panel2.Controls.Add(Me.txtBairro)
        Me.Panel2.Controls.Add(Me.Label4)
        Me.Panel2.Controls.Add(Me.Label10)
        Me.Panel2.Controls.Add(Me.txtComplemento)
        Me.Panel2.Location = New System.Drawing.Point(346, 252)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(730, 180)
        Me.Panel2.TabIndex = 87
        '
        'txtCep
        '
        Me.txtCep.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCep.Location = New System.Drawing.Point(576, 83)
        Me.txtCep.Mask = "99999-999"
        Me.txtCep.Name = "txtCep"
        Me.txtCep.Size = New System.Drawing.Size(89, 26)
        Me.txtCep.TabIndex = 36
        '
        'lblCep
        '
        Me.lblCep.AutoSize = True
        Me.lblCep.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCep.Location = New System.Drawing.Point(573, 65)
        Me.lblCep.Name = "lblCep"
        Me.lblCep.Size = New System.Drawing.Size(34, 15)
        Me.lblCep.TabIndex = 33
        Me.lblCep.Text = "CEP"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(618, 117)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(25, 15)
        Me.Label6.TabIndex = 41
        Me.Label6.Text = "UF"
        '
        'txtRua
        '
        Me.txtRua.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRua.Location = New System.Drawing.Point(13, 26)
        Me.txtRua.MaxLength = 30
        Me.txtRua.Name = "txtRua"
        Me.txtRua.Size = New System.Drawing.Size(549, 26)
        Me.txtRua.TabIndex = 38
        '
        'txtUF
        '
        Me.txtUF.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUF.Location = New System.Drawing.Point(621, 133)
        Me.txtUF.MaxLength = 2
        Me.txtUF.Name = "txtUF"
        Me.txtUF.Size = New System.Drawing.Size(44, 26)
        Me.txtUF.TabIndex = 44
        '
        'txtNumero
        '
        Me.txtNumero.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNumero.Location = New System.Drawing.Point(568, 26)
        Me.txtNumero.MaxLength = 10
        Me.txtNumero.Name = "txtNumero"
        Me.txtNumero.Size = New System.Drawing.Size(97, 26)
        Me.txtNumero.TabIndex = 39
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(314, 117)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(127, 15)
        Me.Label5.TabIndex = 37
        Me.Label5.Text = "Cidade\Localidade"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(10, 10)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(75, 15)
        Me.Label3.TabIndex = 34
        Me.Label3.Text = "Nome Rua"
        '
        'txtCidade
        '
        Me.txtCidade.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCidade.Location = New System.Drawing.Point(317, 133)
        Me.txtCidade.MaxLength = 30
        Me.txtCidade.Name = "txtCidade"
        Me.txtCidade.Size = New System.Drawing.Size(298, 26)
        Me.txtCidade.TabIndex = 43
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(571, 10)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(58, 15)
        Me.Label13.TabIndex = 46
        Me.Label13.Text = "Número"
        '
        'txtBairro
        '
        Me.txtBairro.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBairro.Location = New System.Drawing.Point(13, 128)
        Me.txtBairro.MaxLength = 20
        Me.txtBairro.Name = "txtBairro"
        Me.txtBairro.Size = New System.Drawing.Size(284, 26)
        Me.txtBairro.TabIndex = 42
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(10, 112)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(46, 15)
        Me.Label4.TabIndex = 35
        Me.Label4.Text = "Bairro"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(10, 67)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(96, 15)
        Me.Label10.TabIndex = 45
        Me.Label10.Text = "Complemento"
        '
        'txtComplemento
        '
        Me.txtComplemento.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtComplemento.Location = New System.Drawing.Point(13, 83)
        Me.txtComplemento.MaxLength = 50
        Me.txtComplemento.Name = "txtComplemento"
        Me.txtComplemento.Size = New System.Drawing.Size(557, 26)
        Me.txtComplemento.TabIndex = 40
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(209, 421)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(90, 23)
        Me.Button3.TabIndex = 85
        Me.Button3.Text = "Popular"
        Me.Button3.UseVisualStyleBackColor = True
        Me.Button3.Visible = False
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(113, 421)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(90, 23)
        Me.Button2.TabIndex = 84
        Me.Button2.Text = "Retrair"
        Me.Button2.UseVisualStyleBackColor = True
        Me.Button2.Visible = False
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(17, 421)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(90, 23)
        Me.Button1.TabIndex = 83
        Me.Button1.Text = "Expandir"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'imgl
        '
        Me.imgl.ImageStream = CType(resources.GetObject("imgl.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imgl.TransparentColor = System.Drawing.Color.Transparent
        Me.imgl.Images.SetKeyName(0, "UserMan.jpg")
        Me.imgl.Images.SetKeyName(1, "UserWoman.jpg")
        Me.imgl.Images.SetKeyName(2, "botao-editar-documento_318-25415.jpg")
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.txtID)
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Controls.Add(Me.txtTelFixo)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.txtContato)
        Me.Panel1.Controls.Add(Me.cmbOperadora)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.lblOper)
        Me.Panel1.Controls.Add(Me.lblWait)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.picDrop)
        Me.Panel1.Controls.Add(Me.txtCel)
        Me.Panel1.Controls.Add(Me.txtCliNome)
        Me.Panel1.Controls.Add(Me.cbWatsApp)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.picWatsApp)
        Me.Panel1.Controls.Add(Me.pSave)
        Me.Panel1.Controls.Add(Me.txtCodIntCli)
        Me.Panel1.Controls.Add(Me.txtMail)
        Me.Panel1.Controls.Add(Me.Label9)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.rbSexoF)
        Me.Panel1.Controls.Add(Me.rbSexoM)
        Me.Panel1.Location = New System.Drawing.Point(346, 10)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(730, 232)
        Me.Panel1.TabIndex = 86
        '
        'txtID
        '
        Me.txtID.Enabled = False
        Me.txtID.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtID.Location = New System.Drawing.Point(207, 19)
        Me.txtID.MaxLength = 20
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(178, 26)
        Me.txtID.TabIndex = 146
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(204, 3)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(70, 15)
        Me.Label11.TabIndex = 147
        Me.Label11.Text = "Cliente ID"
        '
        'txtTelFixo
        '
        Me.txtTelFixo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTelFixo.Location = New System.Drawing.Point(12, 139)
        Me.txtTelFixo.MaxLength = 12
        Me.txtTelFixo.Name = "txtTelFixo"
        Me.txtTelFixo.Size = New System.Drawing.Size(178, 26)
        Me.txtTelFixo.TabIndex = 43
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(9, 123)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(94, 15)
        Me.Label7.TabIndex = 46
        Me.Label7.Text = "Telefone Fixo"
        '
        'txtContato
        '
        Me.txtContato.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtContato.Location = New System.Drawing.Point(304, 70)
        Me.txtContato.MaxLength = 12
        Me.txtContato.Name = "txtContato"
        Me.txtContato.Size = New System.Drawing.Size(178, 26)
        Me.txtContato.TabIndex = 39
        '
        'cmbOperadora
        '
        Me.cmbOperadora.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbOperadora.FormattingEnabled = True
        Me.cmbOperadora.Location = New System.Drawing.Point(452, 139)
        Me.cmbOperadora.MaxLength = 12
        Me.cmbOperadora.Name = "cmbOperadora"
        Me.cmbOperadora.Size = New System.Drawing.Size(178, 28)
        Me.cmbOperadora.TabIndex = 45
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(301, 54)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(56, 15)
        Me.Label2.TabIndex = 54
        Me.Label2.Text = "Contato"
        '
        'lblOper
        '
        Me.lblOper.AutoSize = True
        Me.lblOper.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOper.Location = New System.Drawing.Point(449, 123)
        Me.lblOper.Name = "lblOper"
        Me.lblOper.Size = New System.Drawing.Size(155, 15)
        Me.lblOper.TabIndex = 51
        Me.lblOper.Text = "Selecione a Operadora"
        '
        'lblWait
        '
        Me.lblWait.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblWait.AutoSize = True
        Me.lblWait.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWait.Location = New System.Drawing.Point(632, 118)
        Me.lblWait.Name = "lblWait"
        Me.lblWait.Size = New System.Drawing.Size(72, 15)
        Me.lblWait.TabIndex = 145
        Me.lblWait.Text = "Aguarde..."
        Me.lblWait.Visible = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(203, 123)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(53, 15)
        Me.Label8.TabIndex = 50
        Me.Label8.Text = "Celular"
        '
        'txtCel
        '
        Me.txtCel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCel.Location = New System.Drawing.Point(206, 139)
        Me.txtCel.MaxLength = 12
        Me.txtCel.Name = "txtCel"
        Me.txtCel.Size = New System.Drawing.Size(178, 26)
        Me.txtCel.TabIndex = 44
        '
        'txtCliNome
        '
        Me.txtCliNome.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCliNome.Location = New System.Drawing.Point(10, 70)
        Me.txtCliNome.MaxLength = 50
        Me.txtCliNome.Name = "txtCliNome"
        Me.txtCliNome.Size = New System.Drawing.Size(284, 26)
        Me.txtCliNome.TabIndex = 37
        '
        'cbWatsApp
        '
        Me.cbWatsApp.AutoSize = True
        Me.cbWatsApp.Location = New System.Drawing.Point(431, 145)
        Me.cbWatsApp.Name = "cbWatsApp"
        Me.cbWatsApp.Size = New System.Drawing.Size(15, 14)
        Me.cbWatsApp.TabIndex = 47
        Me.cbWatsApp.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(7, 54)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(159, 15)
        Me.Label1.TabIndex = 38
        Me.Label1.Text = "Cliente Nome Completo"
        '
        'txtCodIntCli
        '
        Me.txtCodIntCli.Enabled = False
        Me.txtCodIntCli.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCodIntCli.Location = New System.Drawing.Point(11, 19)
        Me.txtCodIntCli.MaxLength = 20
        Me.txtCodIntCli.Name = "txtCodIntCli"
        Me.txtCodIntCli.Size = New System.Drawing.Size(178, 26)
        Me.txtCodIntCli.TabIndex = 52
        '
        'txtMail
        '
        Me.txtMail.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMail.Location = New System.Drawing.Point(12, 189)
        Me.txtMail.MaxLength = 50
        Me.txtMail.Name = "txtMail"
        Me.txtMail.Size = New System.Drawing.Size(372, 26)
        Me.txtMail.TabIndex = 40
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(9, 173)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(43, 15)
        Me.Label9.TabIndex = 48
        Me.Label9.Text = "email"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(8, 3)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(150, 15)
        Me.Label12.TabIndex = 53
        Me.Label12.Text = "Cliente Código Interno"
        '
        'rbSexoF
        '
        Me.rbSexoF.AutoSize = True
        Me.rbSexoF.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbSexoF.Location = New System.Drawing.Point(115, 98)
        Me.rbSexoF.Name = "rbSexoF"
        Me.rbSexoF.Size = New System.Drawing.Size(75, 17)
        Me.rbSexoF.TabIndex = 42
        Me.rbSexoF.TabStop = True
        Me.rbSexoF.Text = "Feminino"
        Me.rbSexoF.UseVisualStyleBackColor = True
        '
        'rbSexoM
        '
        Me.rbSexoM.AutoSize = True
        Me.rbSexoM.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbSexoM.Location = New System.Drawing.Point(10, 98)
        Me.rbSexoM.Name = "rbSexoM"
        Me.rbSexoM.Size = New System.Drawing.Size(82, 17)
        Me.rbSexoM.TabIndex = 41
        Me.rbSexoM.TabStop = True
        Me.rbSexoM.Text = "Masculino"
        Me.rbSexoM.UseVisualStyleBackColor = True
        '
        'tvwDados
        '
        Me.tvwDados.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.tvwDados.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.tvwDados.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tvwDados.ImageIndex = 0
        Me.tvwDados.ImageList = Me.imgl
        Me.tvwDados.Location = New System.Drawing.Point(6, 10)
        Me.tvwDados.Name = "tvwDados"
        Me.tvwDados.SelectedImageIndex = 0
        Me.tvwDados.Size = New System.Drawing.Size(333, 422)
        Me.tvwDados.TabIndex = 82
        '
        'picDrop
        '
        Me.picDrop.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.picDrop.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picDrop.Image = Global.ServiceControl.My.Resources.Resources.logo_User_add_copy_2_copy_copy
        Me.picDrop.Location = New System.Drawing.Point(506, 12)
        Me.picDrop.Name = "picDrop"
        Me.picDrop.Size = New System.Drawing.Size(96, 103)
        Me.picDrop.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picDrop.TabIndex = 144
        Me.picDrop.TabStop = False
        '
        'picWatsApp
        '
        Me.picWatsApp.Image = Global.ServiceControl.My.Resources.Resources.whatsapp02
        Me.picWatsApp.Location = New System.Drawing.Point(390, 136)
        Me.picWatsApp.Name = "picWatsApp"
        Me.picWatsApp.Size = New System.Drawing.Size(35, 35)
        Me.picWatsApp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.picWatsApp.TabIndex = 49
        Me.picWatsApp.TabStop = False
        '
        'pSave
        '
        Me.pSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pSave.Image = Global.ServiceControl.My.Resources.Resources.logo_Save_copy_copy
        Me.pSave.Location = New System.Drawing.Point(618, 12)
        Me.pSave.Name = "pSave"
        Me.pSave.Size = New System.Drawing.Size(96, 103)
        Me.pSave.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pSave.TabIndex = 143
        Me.pSave.TabStop = False
        '
        'frmUpdateCliente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1088, 505)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.tvwDados)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmUpdateCliente"
        Me.Text = "Editar Cadastro de Clientes"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.picDrop, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picWatsApp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pSave, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents picDrop As System.Windows.Forms.PictureBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents imgl As System.Windows.Forms.ImageList
    Friend WithEvents pSave As System.Windows.Forms.PictureBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblWait As System.Windows.Forms.Label
    Friend WithEvents tvwDados As System.Windows.Forms.TreeView
    Friend WithEvents txtContato As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtCliNome As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtTelFixo As System.Windows.Forms.TextBox
    Friend WithEvents txtCodIntCli As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents cmbOperadora As System.Windows.Forms.ComboBox
    Friend WithEvents lblOper As System.Windows.Forms.Label
    Friend WithEvents rbSexoM As System.Windows.Forms.RadioButton
    Friend WithEvents rbSexoF As System.Windows.Forms.RadioButton
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtCel As System.Windows.Forms.TextBox
    Friend WithEvents cbWatsApp As System.Windows.Forms.CheckBox
    Friend WithEvents picWatsApp As System.Windows.Forms.PictureBox
    Friend WithEvents txtMail As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtCep As System.Windows.Forms.MaskedTextBox
    Friend WithEvents lblCep As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtRua As System.Windows.Forms.TextBox
    Friend WithEvents txtUF As System.Windows.Forms.TextBox
    Friend WithEvents txtNumero As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtCidade As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtBairro As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtComplemento As System.Windows.Forms.TextBox
    Friend WithEvents txtID As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
End Class
