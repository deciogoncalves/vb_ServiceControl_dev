<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCadastroFornecedor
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCadastroFornecedor))
        Me.txtCNPJ = New System.Windows.Forms.TextBox()
        Me.btConsultaCep = New System.Windows.Forms.Button()
        Me.txtContato = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.pnDadosCliente = New System.Windows.Forms.Panel()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtMailFornecedor = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtCodIntFornecedor = New System.Windows.Forms.TextBox()
        Me.pnContatoAdd = New System.Windows.Forms.Panel()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.txtFornecedorCel = New System.Windows.Forms.TextBox()
        Me.txtFornecedorRamal = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.btAdd = New System.Windows.Forms.Button()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtMail = New System.Windows.Forms.TextBox()
        Me.txtInscMunicipal = New System.Windows.Forms.Label()
        Me.txtIM = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtInscEstadual = New System.Windows.Forms.TextBox()
        Me.lblTituloForm = New System.Windows.Forms.Label()
        Me.txtNomeFantasia = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtTel2 = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtTel1 = New System.Windows.Forms.TextBox()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtBairro = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtComplemento = New System.Windows.Forms.TextBox()
        Me.pClean = New System.Windows.Forms.PictureBox()
        Me.pSave = New System.Windows.Forms.PictureBox()
        Me.pnDadosCliente.SuspendLayout()
        Me.pnContatoAdd.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.pClean, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pSave, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtCNPJ
        '
        Me.txtCNPJ.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCNPJ.Location = New System.Drawing.Point(12, 139)
        Me.txtCNPJ.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtCNPJ.MaxLength = 30
        Me.txtCNPJ.Name = "txtCNPJ"
        Me.txtCNPJ.Size = New System.Drawing.Size(289, 30)
        Me.txtCNPJ.TabIndex = 5
        '
        'btConsultaCep
        '
        Me.btConsultaCep.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btConsultaCep.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btConsultaCep.Location = New System.Drawing.Point(175, 31)
        Me.btConsultaCep.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btConsultaCep.Name = "btConsultaCep"
        Me.btConsultaCep.Size = New System.Drawing.Size(104, 32)
        Me.btConsultaCep.TabIndex = 0
        Me.btConsultaCep.Text = "Buscar CEP"
        Me.btConsultaCep.UseVisualStyleBackColor = True
        '
        'txtContato
        '
        Me.txtContato.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtContato.Location = New System.Drawing.Point(19, 27)
        Me.txtContato.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtContato.MaxLength = 30
        Me.txtContato.Name = "txtContato"
        Me.txtContato.Size = New System.Drawing.Size(265, 30)
        Me.txtContato.TabIndex = 16
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(20, 7)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(68, 18)
        Me.Label2.TabIndex = 36
        Me.Label2.Text = "Contato"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(11, 119)
        Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(52, 18)
        Me.Label12.TabIndex = 31
        Me.Label12.Text = "CNPJ"
        '
        'pnDadosCliente
        '
        Me.pnDadosCliente.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnDadosCliente.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.pnDadosCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnDadosCliente.Controls.Add(Me.Button2)
        Me.pnDadosCliente.Controls.Add(Me.Button1)
        Me.pnDadosCliente.Controls.Add(Me.Label17)
        Me.pnDadosCliente.Controls.Add(Me.txtMailFornecedor)
        Me.pnDadosCliente.Controls.Add(Me.Label14)
        Me.pnDadosCliente.Controls.Add(Me.txtCodIntFornecedor)
        Me.pnDadosCliente.Controls.Add(Me.pnContatoAdd)
        Me.pnDadosCliente.Controls.Add(Me.txtInscMunicipal)
        Me.pnDadosCliente.Controls.Add(Me.txtIM)
        Me.pnDadosCliente.Controls.Add(Me.Label11)
        Me.pnDadosCliente.Controls.Add(Me.txtInscEstadual)
        Me.pnDadosCliente.Controls.Add(Me.lblTituloForm)
        Me.pnDadosCliente.Controls.Add(Me.txtNomeFantasia)
        Me.pnDadosCliente.Controls.Add(Me.Label1)
        Me.pnDadosCliente.Controls.Add(Me.Label12)
        Me.pnDadosCliente.Controls.Add(Me.txtTel2)
        Me.pnDadosCliente.Controls.Add(Me.txtCNPJ)
        Me.pnDadosCliente.Controls.Add(Me.Label7)
        Me.pnDadosCliente.Controls.Add(Me.Label8)
        Me.pnDadosCliente.Controls.Add(Me.txtTel1)
        Me.pnDadosCliente.Location = New System.Drawing.Point(12, 10)
        Me.pnDadosCliente.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnDadosCliente.Name = "pnDadosCliente"
        Me.pnDadosCliente.Size = New System.Drawing.Size(1214, 269)
        Me.pnDadosCliente.TabIndex = 41
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(663, 10)
        Me.Button2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(169, 55)
        Me.Button2.TabIndex = 49
        Me.Button2.Text = "Retorna ID"
        Me.Button2.UseVisualStyleBackColor = True
        Me.Button2.Visible = False
        '
        'Button1
        '
        Me.Button1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button1.Location = New System.Drawing.Point(1055, 21)
        Me.Button1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(143, 33)
        Me.Button1.TabIndex = 48
        Me.Button1.Text = "DEBUG"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(907, 119)
        Me.Label17.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(166, 18)
        Me.Label17.TabIndex = 47
        Me.Label17.Text = "Email do Fornecedor"
        '
        'txtMailFornecedor
        '
        Me.txtMailFornecedor.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMailFornecedor.Location = New System.Drawing.Point(907, 139)
        Me.txtMailFornecedor.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtMailFornecedor.MaxLength = 40
        Me.txtMailFornecedor.Name = "txtMailFornecedor"
        Me.txtMailFornecedor.Size = New System.Drawing.Size(292, 30)
        Me.txtMailFornecedor.TabIndex = 4
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(9, 62)
        Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(124, 18)
        Me.Label14.TabIndex = 45
        Me.Label14.Text = "Código Interno "
        '
        'txtCodIntFornecedor
        '
        Me.txtCodIntFornecedor.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtCodIntFornecedor.Enabled = False
        Me.txtCodIntFornecedor.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCodIntFornecedor.Location = New System.Drawing.Point(13, 84)
        Me.txtCodIntFornecedor.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtCodIntFornecedor.MaxLength = 12
        Me.txtCodIntFornecedor.Name = "txtCodIntFornecedor"
        Me.txtCodIntFornecedor.Size = New System.Drawing.Size(157, 30)
        Me.txtCodIntFornecedor.TabIndex = 44
        Me.txtCodIntFornecedor.Text = "0"
        Me.txtCodIntFornecedor.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'pnContatoAdd
        '
        Me.pnContatoAdd.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnContatoAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pnContatoAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnContatoAdd.Controls.Add(Me.Label16)
        Me.pnContatoAdd.Controls.Add(Me.txtFornecedorCel)
        Me.pnContatoAdd.Controls.Add(Me.txtFornecedorRamal)
        Me.pnContatoAdd.Controls.Add(Me.Label15)
        Me.pnContatoAdd.Controls.Add(Me.txtContato)
        Me.pnContatoAdd.Controls.Add(Me.btAdd)
        Me.pnContatoAdd.Controls.Add(Me.Label9)
        Me.pnContatoAdd.Controls.Add(Me.txtMail)
        Me.pnContatoAdd.Controls.Add(Me.Label2)
        Me.pnContatoAdd.Location = New System.Drawing.Point(13, 181)
        Me.pnContatoAdd.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnContatoAdd.Name = "pnContatoAdd"
        Me.pnContatoAdd.Size = New System.Drawing.Size(1186, 71)
        Me.pnContatoAdd.TabIndex = 43
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(472, 7)
        Me.Label16.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(61, 18)
        Me.Label16.TabIndex = 46
        Me.Label16.Text = "Celular"
        '
        'txtFornecedorCel
        '
        Me.txtFornecedorCel.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFornecedorCel.Location = New System.Drawing.Point(472, 27)
        Me.txtFornecedorCel.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtFornecedorCel.MaxLength = 15
        Me.txtFornecedorCel.Name = "txtFornecedorCel"
        Me.txtFornecedorCel.Size = New System.Drawing.Size(227, 30)
        Me.txtFornecedorCel.TabIndex = 18
        '
        'txtFornecedorRamal
        '
        Me.txtFornecedorRamal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFornecedorRamal.Location = New System.Drawing.Point(293, 27)
        Me.txtFornecedorRamal.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtFornecedorRamal.MaxLength = 10
        Me.txtFornecedorRamal.Name = "txtFornecedorRamal"
        Me.txtFornecedorRamal.Size = New System.Drawing.Size(169, 30)
        Me.txtFornecedorRamal.TabIndex = 17
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(295, 7)
        Me.Label15.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(56, 18)
        Me.Label15.TabIndex = 44
        Me.Label15.Text = "Ramal"
        '
        'btAdd
        '
        Me.btAdd.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btAdd.Location = New System.Drawing.Point(1123, 28)
        Me.btAdd.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btAdd.Name = "btAdd"
        Me.btAdd.Size = New System.Drawing.Size(47, 28)
        Me.btAdd.TabIndex = 42
        Me.btAdd.Text = "+"
        Me.btAdd.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(709, 7)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(48, 18)
        Me.Label9.TabIndex = 19
        Me.Label9.Text = "email"
        '
        'txtMail
        '
        Me.txtMail.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMail.Location = New System.Drawing.Point(708, 27)
        Me.txtMail.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtMail.MaxLength = 30
        Me.txtMail.Name = "txtMail"
        Me.txtMail.Size = New System.Drawing.Size(405, 30)
        Me.txtMail.TabIndex = 19
        '
        'txtInscMunicipal
        '
        Me.txtInscMunicipal.AutoSize = True
        Me.txtInscMunicipal.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInscMunicipal.Location = New System.Drawing.Point(612, 119)
        Me.txtInscMunicipal.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.txtInscMunicipal.Name = "txtInscMunicipal"
        Me.txtInscMunicipal.Size = New System.Drawing.Size(153, 18)
        Me.txtInscMunicipal.TabIndex = 41
        Me.txtInscMunicipal.Text = "Inscrição Municipal"
        '
        'txtIM
        '
        Me.txtIM.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIM.Location = New System.Drawing.Point(609, 140)
        Me.txtIM.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtIM.MaxLength = 30
        Me.txtIM.Name = "txtIM"
        Me.txtIM.Size = New System.Drawing.Size(289, 30)
        Me.txtIM.TabIndex = 7
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(319, 119)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(147, 18)
        Me.Label11.TabIndex = 39
        Me.Label11.Text = "Inscrição Estadual"
        '
        'txtInscEstadual
        '
        Me.txtInscEstadual.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInscEstadual.Location = New System.Drawing.Point(311, 139)
        Me.txtInscEstadual.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtInscEstadual.MaxLength = 30
        Me.txtInscEstadual.Name = "txtInscEstadual"
        Me.txtInscEstadual.Size = New System.Drawing.Size(289, 30)
        Me.txtInscEstadual.TabIndex = 6
        '
        'lblTituloForm
        '
        Me.lblTituloForm.AutoSize = True
        Me.lblTituloForm.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloForm.Location = New System.Drawing.Point(8, 10)
        Me.lblTituloForm.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTituloForm.Name = "lblTituloForm"
        Me.lblTituloForm.Size = New System.Drawing.Size(488, 42)
        Me.lblTituloForm.TabIndex = 37
        Me.lblTituloForm.Text = "Cadastro de Fornecedores"
        '
        'txtNomeFantasia
        '
        Me.txtNomeFantasia.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNomeFantasia.Location = New System.Drawing.Point(177, 84)
        Me.txtNomeFantasia.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtNomeFantasia.MaxLength = 50
        Me.txtNomeFantasia.Name = "txtNomeFantasia"
        Me.txtNomeFantasia.Size = New System.Drawing.Size(657, 30)
        Me.txtNomeFantasia.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(180, 64)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(122, 18)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Nome Fantasia"
        '
        'txtTel2
        '
        Me.txtTel2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTel2.Location = New System.Drawing.Point(1024, 84)
        Me.txtTel2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtTel2.MaxLength = 14
        Me.txtTel2.Name = "txtTel2"
        Me.txtTel2.Size = New System.Drawing.Size(171, 30)
        Me.txtTel2.TabIndex = 3
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(840, 64)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(87, 18)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "Telefone 1"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(1021, 65)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(87, 18)
        Me.Label8.TabIndex = 27
        Me.Label8.Text = "Telefone 2"
        '
        'txtTel1
        '
        Me.txtTel1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTel1.Location = New System.Drawing.Point(844, 84)
        Me.txtTel1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtTel1.MaxLength = 14
        Me.txtTel1.Name = "txtTel1"
        Me.txtTel1.Size = New System.Drawing.Size(171, 30)
        Me.txtTel1.TabIndex = 2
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
        'txtCep
        '
        Me.txtCep.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCep.Location = New System.Drawing.Point(20, 30)
        Me.txtCep.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtCep.Mask = "99999-999"
        Me.txtCep.Name = "txtCep"
        Me.txtCep.Size = New System.Drawing.Size(117, 30)
        Me.txtCep.TabIndex = 8
        '
        'lblCep
        '
        Me.lblCep.AutoSize = True
        Me.lblCep.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCep.Location = New System.Drawing.Point(16, 7)
        Me.lblCep.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblCep.Name = "lblCep"
        Me.lblCep.Size = New System.Drawing.Size(42, 18)
        Me.lblCep.TabIndex = 4
        Me.lblCep.Text = "CEP"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(977, 133)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(30, 18)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "UF"
        '
        'txtRua
        '
        Me.txtRua.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtRua.Location = New System.Drawing.Point(20, 90)
        Me.txtRua.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtRua.MaxLength = 30
        Me.txtRua.Name = "txtRua"
        Me.txtRua.Size = New System.Drawing.Size(469, 30)
        Me.txtRua.TabIndex = 59
        '
        'txtUF
        '
        Me.txtUF.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUF.Location = New System.Drawing.Point(981, 153)
        Me.txtUF.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtUF.MaxLength = 2
        Me.txtUF.Name = "txtUF"
        Me.txtUF.Size = New System.Drawing.Size(57, 30)
        Me.txtUF.TabIndex = 14
        '
        'txtNumero
        '
        Me.txtNumero.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNumero.Location = New System.Drawing.Point(497, 90)
        Me.txtNumero.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtNumero.MaxLength = 10
        Me.txtNumero.Name = "txtNumero"
        Me.txtNumero.Size = New System.Drawing.Size(128, 30)
        Me.txtNumero.TabIndex = 10
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(591, 133)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(146, 18)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Cidade\Localidade"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(16, 70)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(88, 18)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Nome Rua"
        '
        'txtCidade
        '
        Me.txtCidade.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCidade.Location = New System.Drawing.Point(595, 153)
        Me.txtCidade.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtCidade.MaxLength = 30
        Me.txtCidade.Name = "txtCidade"
        Me.txtCidade.Size = New System.Drawing.Size(377, 30)
        Me.txtCidade.TabIndex = 13
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(501, 70)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(68, 18)
        Me.Label13.TabIndex = 32
        Me.Label13.Text = "Número"
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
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
        Me.Panel1.Location = New System.Drawing.Point(12, 290)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1214, 215)
        Me.Panel1.TabIndex = 42
        '
        'txtBairro
        '
        Me.txtBairro.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBairro.Location = New System.Drawing.Point(20, 153)
        Me.txtBairro.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtBairro.MaxLength = 30
        Me.txtBairro.Name = "txtBairro"
        Me.txtBairro.Size = New System.Drawing.Size(565, 30)
        Me.txtBairro.TabIndex = 12
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(16, 133)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(54, 18)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Bairro"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(629, 70)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(113, 18)
        Me.Label10.TabIndex = 21
        Me.Label10.Text = "Complemento"
        '
        'txtComplemento
        '
        Me.txtComplemento.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtComplemento.Location = New System.Drawing.Point(633, 90)
        Me.txtComplemento.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtComplemento.MaxLength = 50
        Me.txtComplemento.Name = "txtComplemento"
        Me.txtComplemento.Size = New System.Drawing.Size(405, 30)
        Me.txtComplemento.TabIndex = 11
        '
        'pClean
        '
        Me.pClean.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pClean.Image = Global.ServiceControl.My.Resources.Resources.logo_limpar_pesquisa
        Me.pClean.Location = New System.Drawing.Point(12, 517)
        Me.pClean.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pClean.Name = "pClean"
        Me.pClean.Size = New System.Drawing.Size(133, 119)
        Me.pClean.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pClean.TabIndex = 145
        Me.pClean.TabStop = False
        '
        'pSave
        '
        Me.pSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pSave.Image = Global.ServiceControl.My.Resources.Resources.logo_Save_copy_copy
        Me.pSave.Location = New System.Drawing.Point(1085, 510)
        Me.pSave.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pSave.Name = "pSave"
        Me.pSave.Size = New System.Drawing.Size(128, 127)
        Me.pSave.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pSave.TabIndex = 144
        Me.pSave.TabStop = False
        '
        'frmCadastroFornecedor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1239, 646)
        Me.Controls.Add(Me.pClean)
        Me.Controls.Add(Me.pSave)
        Me.Controls.Add(Me.pnDadosCliente)
        Me.Controls.Add(Me.Panel1)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCadastroFornecedor"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cadastro de Fornecedores"
        Me.pnDadosCliente.ResumeLayout(False)
        Me.pnDadosCliente.PerformLayout()
        Me.pnContatoAdd.ResumeLayout(False)
        Me.pnContatoAdd.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.pClean, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pSave, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents txtCNPJ As System.Windows.Forms.TextBox
    Friend WithEvents btConsultaCep As System.Windows.Forms.Button
    Friend WithEvents txtContato As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents pnDadosCliente As System.Windows.Forms.Panel
    Friend WithEvents txtNomeFantasia As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtTel2 As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtTel1 As System.Windows.Forms.TextBox
    Friend WithEvents txtMail As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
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
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txtBairro As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtComplemento As System.Windows.Forms.TextBox
    Friend WithEvents lblTituloForm As System.Windows.Forms.Label
    Friend WithEvents txtInscMunicipal As System.Windows.Forms.Label
    Friend WithEvents txtIM As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtInscEstadual As System.Windows.Forms.TextBox
    Friend WithEvents btAdd As System.Windows.Forms.Button
    Friend WithEvents pnContatoAdd As System.Windows.Forms.Panel
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtCodIntFornecedor As System.Windows.Forms.TextBox
    Friend WithEvents txtFornecedorRamal As System.Windows.Forms.TextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents txtFornecedorCel As System.Windows.Forms.TextBox
    Friend WithEvents txtMailFornecedor As System.Windows.Forms.TextBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents pSave As System.Windows.Forms.PictureBox
    Friend WithEvents pClean As System.Windows.Forms.PictureBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
End Class
