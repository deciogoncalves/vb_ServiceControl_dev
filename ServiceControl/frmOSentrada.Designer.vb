<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmOSentrada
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
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtOS = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lbClienteInfo = New System.Windows.Forms.Label()
        Me.btEditar = New System.Windows.Forms.Button()
        Me.btNewCli = New System.Windows.Forms.Button()
        Me.btLocalizaCliente = New System.Windows.Forms.Button()
        Me.txtData = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtNumeroSerie = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.pAddEquipamento = New System.Windows.Forms.PictureBox()
        Me.pAddFabricante = New System.Windows.Forms.PictureBox()
        Me.PF_add = New System.Windows.Forms.PictureBox()
        Me.rbNo = New System.Windows.Forms.RadioButton()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.rbYes = New System.Windows.Forms.RadioButton()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtNotaFiscal = New System.Windows.Forms.TextBox()
        Me.lblDesc1 = New System.Windows.Forms.Label()
        Me.txtDescricao = New System.Windows.Forms.TextBox()
        Me.cmbEquiptoModelo = New System.Windows.Forms.ComboBox()
        Me.btAddModelo = New System.Windows.Forms.Button()
        Me.btEquipMarca = New System.Windows.Forms.Button()
        Me.cmbEquiptoMarca = New System.Windows.Forms.ComboBox()
        Me.cmbEquipTipo = New System.Windows.Forms.ComboBox()
        Me.btAddEquip = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.pNewOS = New System.Windows.Forms.PictureBox()
        Me.pSave = New System.Windows.Forms.PictureBox()
        Me.pPrinter = New System.Windows.Forms.PictureBox()
        Me.Panel1.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.pAddEquipamento, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pAddFabricante, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PF_add, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.pNewOS, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pSave, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pPrinter, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(11, 2)
        Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(97, 18)
        Me.Label12.TabIndex = 33
        Me.Label12.Text = "OS Número"
        '
        'txtOS
        '
        Me.txtOS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOS.Enabled = False
        Me.txtOS.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOS.Location = New System.Drawing.Point(15, 21)
        Me.txtOS.Margin = New System.Windows.Forms.Padding(4)
        Me.txtOS.MaxLength = 20
        Me.txtOS.Name = "txtOS"
        Me.txtOS.Size = New System.Drawing.Size(179, 38)
        Me.txtOS.TabIndex = 32
        Me.txtOS.TabStop = False
        Me.txtOS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.lbClienteInfo)
        Me.Panel1.Controls.Add(Me.btEditar)
        Me.Panel1.Controls.Add(Me.btNewCli)
        Me.Panel1.Controls.Add(Me.btLocalizaCliente)
        Me.Panel1.Controls.Add(Me.txtOS)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.txtData)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Location = New System.Drawing.Point(14, 9)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1122, 114)
        Me.Panel1.TabIndex = 35
        '
        'lbClienteInfo
        '
        Me.lbClienteInfo.AutoSize = True
        Me.lbClienteInfo.Font = New System.Drawing.Font("Arial", 19.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbClienteInfo.Location = New System.Drawing.Point(9, 67)
        Me.lbClienteInfo.Name = "lbClienteInfo"
        Me.lbClienteInfo.Size = New System.Drawing.Size(44, 38)
        Me.lbClienteInfo.TabIndex = 39
        Me.lbClienteInfo.Text = "..."
        '
        'btEditar
        '
        Me.btEditar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btEditar.Location = New System.Drawing.Point(695, 16)
        Me.btEditar.Margin = New System.Windows.Forms.Padding(4)
        Me.btEditar.Name = "btEditar"
        Me.btEditar.Size = New System.Drawing.Size(236, 40)
        Me.btEditar.TabIndex = 38
        Me.btEditar.Text = "Editar Cliente"
        Me.btEditar.UseVisualStyleBackColor = True
        Me.btEditar.Visible = False
        '
        'btNewCli
        '
        Me.btNewCli.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btNewCli.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btNewCli.Location = New System.Drawing.Point(451, 18)
        Me.btNewCli.Margin = New System.Windows.Forms.Padding(4)
        Me.btNewCli.Name = "btNewCli"
        Me.btNewCli.Size = New System.Drawing.Size(236, 38)
        Me.btNewCli.TabIndex = 37
        Me.btNewCli.Text = "Novo Cliente"
        Me.btNewCli.UseVisualStyleBackColor = True
        '
        'btLocalizaCliente
        '
        Me.btLocalizaCliente.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btLocalizaCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btLocalizaCliente.Location = New System.Drawing.Point(207, 19)
        Me.btLocalizaCliente.Margin = New System.Windows.Forms.Padding(4)
        Me.btLocalizaCliente.Name = "btLocalizaCliente"
        Me.btLocalizaCliente.Size = New System.Drawing.Size(236, 38)
        Me.btLocalizaCliente.TabIndex = 36
        Me.btLocalizaCliente.Text = "Pesquisar Cliente"
        Me.btLocalizaCliente.UseVisualStyleBackColor = True
        '
        'txtData
        '
        Me.txtData.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtData.Enabled = False
        Me.txtData.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtData.Location = New System.Drawing.Point(984, 23)
        Me.txtData.Margin = New System.Windows.Forms.Padding(4)
        Me.txtData.MaxLength = 50
        Me.txtData.Name = "txtData"
        Me.txtData.Size = New System.Drawing.Size(127, 30)
        Me.txtData.TabIndex = 56
        Me.txtData.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(980, 4)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(108, 20)
        Me.Label3.TabIndex = 57
        Me.Label3.Text = "Data Entrada"
        '
        'DataGridView1
        '
        Me.DataGridView1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.DataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.DataGridView1.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(116, 18)
        Me.DataGridView1.Margin = New System.Windows.Forms.Padding(5)
        Me.DataGridView1.MultiSelect = False
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(739, 79)
        Me.DataGridView1.TabIndex = 121
        Me.DataGridView1.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(386, 11)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(88, 20)
        Me.Label2.TabIndex = 53
        Me.Label2.Text = "Fabricante"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(761, 11)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(63, 20)
        Me.Label1.TabIndex = 49
        Me.Label1.Text = "Modelo"
        '
        'txtNumeroSerie
        '
        Me.txtNumeroSerie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNumeroSerie.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNumeroSerie.Location = New System.Drawing.Point(11, 96)
        Me.txtNumeroSerie.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNumeroSerie.MaxLength = 50
        Me.txtNumeroSerie.Name = "txtNumeroSerie"
        Me.txtNumeroSerie.Size = New System.Drawing.Size(288, 30)
        Me.txtNumeroSerie.TabIndex = 50
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(4, 71)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(133, 20)
        Me.Label9.TabIndex = 51
        Me.Label9.Text = "Número de série"
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.pAddEquipamento)
        Me.Panel2.Controls.Add(Me.pAddFabricante)
        Me.Panel2.Controls.Add(Me.PF_add)
        Me.Panel2.Controls.Add(Me.rbNo)
        Me.Panel2.Controls.Add(Me.Label7)
        Me.Panel2.Controls.Add(Me.rbYes)
        Me.Panel2.Controls.Add(Me.Label6)
        Me.Panel2.Controls.Add(Me.txtNotaFiscal)
        Me.Panel2.Controls.Add(Me.lblDesc1)
        Me.Panel2.Controls.Add(Me.txtDescricao)
        Me.Panel2.Controls.Add(Me.cmbEquiptoModelo)
        Me.Panel2.Controls.Add(Me.btAddModelo)
        Me.Panel2.Controls.Add(Me.btEquipMarca)
        Me.Panel2.Controls.Add(Me.cmbEquiptoMarca)
        Me.Panel2.Controls.Add(Me.cmbEquipTipo)
        Me.Panel2.Controls.Add(Me.btAddEquip)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.Label9)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.txtNumeroSerie)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Location = New System.Drawing.Point(13, 131)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1122, 258)
        Me.Panel2.TabIndex = 54
        '
        'pAddEquipamento
        '
        Me.pAddEquipamento.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pAddEquipamento.Image = Global.ServiceControl.My.Resources.Resources.img_add1
        Me.pAddEquipamento.Location = New System.Drawing.Point(299, 35)
        Me.pAddEquipamento.Name = "pAddEquipamento"
        Me.pAddEquipamento.Size = New System.Drawing.Size(26, 25)
        Me.pAddEquipamento.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pAddEquipamento.TabIndex = 75
        Me.pAddEquipamento.TabStop = False
        '
        'pAddFabricante
        '
        Me.pAddFabricante.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pAddFabricante.Image = Global.ServiceControl.My.Resources.Resources.img_add1
        Me.pAddFabricante.Location = New System.Drawing.Point(702, 35)
        Me.pAddFabricante.Name = "pAddFabricante"
        Me.pAddFabricante.Size = New System.Drawing.Size(26, 25)
        Me.pAddFabricante.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.pAddFabricante.TabIndex = 74
        Me.pAddFabricante.TabStop = False
        '
        'PF_add
        '
        Me.PF_add.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PF_add.Image = Global.ServiceControl.My.Resources.Resources.img_add1
        Me.PF_add.Location = New System.Drawing.Point(1059, 34)
        Me.PF_add.Name = "PF_add"
        Me.PF_add.Size = New System.Drawing.Size(26, 25)
        Me.PF_add.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize
        Me.PF_add.TabIndex = 73
        Me.PF_add.TabStop = False
        '
        'rbNo
        '
        Me.rbNo.AutoSize = True
        Me.rbNo.Checked = True
        Me.rbNo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbNo.Location = New System.Drawing.Point(981, 121)
        Me.rbNo.Margin = New System.Windows.Forms.Padding(4)
        Me.rbNo.Name = "rbNo"
        Me.rbNo.Size = New System.Drawing.Size(69, 29)
        Me.rbNo.TabIndex = 72
        Me.rbNo.TabStop = True
        Me.rbNo.Text = "Não"
        Me.rbNo.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(870, 95)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(203, 20)
        Me.Label7.TabIndex = 71
        Me.Label7.Text = "Equipamento em Garantia"
        '
        'rbYes
        '
        Me.rbYes.AutoSize = True
        Me.rbYes.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbYes.Location = New System.Drawing.Point(868, 121)
        Me.rbYes.Margin = New System.Windows.Forms.Padding(4)
        Me.rbYes.Name = "rbYes"
        Me.rbYes.Size = New System.Drawing.Size(67, 29)
        Me.rbYes.TabIndex = 70
        Me.rbYes.Text = "Sim"
        Me.rbYes.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(385, 71)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(181, 20)
        Me.Label6.TabIndex = 69
        Me.Label6.Text = "Número da Nota Fiscal"
        '
        'txtNotaFiscal
        '
        Me.txtNotaFiscal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNotaFiscal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNotaFiscal.Location = New System.Drawing.Point(382, 95)
        Me.txtNotaFiscal.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNotaFiscal.MaxLength = 40
        Me.txtNotaFiscal.Name = "txtNotaFiscal"
        Me.txtNotaFiscal.Size = New System.Drawing.Size(288, 30)
        Me.txtNotaFiscal.TabIndex = 68
        '
        'lblDesc1
        '
        Me.lblDesc1.AutoSize = True
        Me.lblDesc1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDesc1.Location = New System.Drawing.Point(11, 140)
        Me.lblDesc1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblDesc1.Name = "lblDesc1"
        Me.lblDesc1.Size = New System.Drawing.Size(506, 20)
        Me.lblDesc1.TabIndex = 67
        Me.lblDesc1.Text = "Descrição do problema ou serviço solicitado (max 200 caracteres)"
        '
        'txtDescricao
        '
        Me.txtDescricao.BackColor = System.Drawing.Color.White
        Me.txtDescricao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDescricao.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDescricao.Location = New System.Drawing.Point(8, 162)
        Me.txtDescricao.Margin = New System.Windows.Forms.Padding(4)
        Me.txtDescricao.MaxLength = 200
        Me.txtDescricao.Multiline = True
        Me.txtDescricao.Name = "txtDescricao"
        Me.txtDescricao.Size = New System.Drawing.Size(1097, 74)
        Me.txtDescricao.TabIndex = 66
        '
        'cmbEquiptoModelo
        '
        Me.cmbEquiptoModelo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbEquiptoModelo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbEquiptoModelo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbEquiptoModelo.FormattingEnabled = True
        Me.cmbEquiptoModelo.Location = New System.Drawing.Point(765, 34)
        Me.cmbEquiptoModelo.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbEquiptoModelo.MaxLength = 30
        Me.cmbEquiptoModelo.Name = "cmbEquiptoModelo"
        Me.cmbEquiptoModelo.Size = New System.Drawing.Size(288, 28)
        Me.cmbEquiptoModelo.Sorted = True
        Me.cmbEquiptoModelo.TabIndex = 65
        '
        'btAddModelo
        '
        Me.btAddModelo.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btAddModelo.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btAddModelo.Location = New System.Drawing.Point(1009, 3)
        Me.btAddModelo.Margin = New System.Windows.Forms.Padding(4)
        Me.btAddModelo.Name = "btAddModelo"
        Me.btAddModelo.Size = New System.Drawing.Size(44, 30)
        Me.btAddModelo.TabIndex = 64
        Me.btAddModelo.Text = "+"
        Me.btAddModelo.UseVisualStyleBackColor = True
        Me.btAddModelo.Visible = False
        '
        'btEquipMarca
        '
        Me.btEquipMarca.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btEquipMarca.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btEquipMarca.Location = New System.Drawing.Point(638, 4)
        Me.btEquipMarca.Margin = New System.Windows.Forms.Padding(4)
        Me.btEquipMarca.Name = "btEquipMarca"
        Me.btEquipMarca.Size = New System.Drawing.Size(44, 30)
        Me.btEquipMarca.TabIndex = 63
        Me.btEquipMarca.Text = "+"
        Me.btEquipMarca.UseVisualStyleBackColor = True
        Me.btEquipMarca.Visible = False
        '
        'cmbEquiptoMarca
        '
        Me.cmbEquiptoMarca.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbEquiptoMarca.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbEquiptoMarca.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbEquiptoMarca.FormattingEnabled = True
        Me.cmbEquiptoMarca.Location = New System.Drawing.Point(381, 34)
        Me.cmbEquiptoMarca.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbEquiptoMarca.MaxLength = 30
        Me.cmbEquiptoMarca.Name = "cmbEquiptoMarca"
        Me.cmbEquiptoMarca.Size = New System.Drawing.Size(316, 28)
        Me.cmbEquiptoMarca.Sorted = True
        Me.cmbEquiptoMarca.TabIndex = 62
        '
        'cmbEquipTipo
        '
        Me.cmbEquipTipo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbEquipTipo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbEquipTipo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbEquipTipo.FormattingEnabled = True
        Me.cmbEquipTipo.Location = New System.Drawing.Point(8, 34)
        Me.cmbEquipTipo.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbEquipTipo.MaxLength = 30
        Me.cmbEquipTipo.Name = "cmbEquipTipo"
        Me.cmbEquipTipo.Size = New System.Drawing.Size(288, 28)
        Me.cmbEquipTipo.Sorted = True
        Me.cmbEquipTipo.TabIndex = 61
        '
        'btAddEquip
        '
        Me.btAddEquip.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btAddEquip.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btAddEquip.Location = New System.Drawing.Point(252, -1)
        Me.btAddEquip.Margin = New System.Windows.Forms.Padding(4)
        Me.btAddEquip.Name = "btAddEquip"
        Me.btAddEquip.Size = New System.Drawing.Size(44, 30)
        Me.btAddEquip.TabIndex = 60
        Me.btAddEquip.Text = "+"
        Me.btAddEquip.UseVisualStyleBackColor = True
        Me.btAddEquip.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(7, 9)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(106, 20)
        Me.Label5.TabIndex = 55
        Me.Label5.Text = "Equipamento"
        '
        'Panel3
        '
        Me.Panel3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel3.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.DataGridView1)
        Me.Panel3.Controls.Add(Me.pNewOS)
        Me.Panel3.Controls.Add(Me.pSave)
        Me.Panel3.Controls.Add(Me.pPrinter)
        Me.Panel3.Location = New System.Drawing.Point(13, 397)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1122, 120)
        Me.Panel3.TabIndex = 70
        '
        'pNewOS
        '
        Me.pNewOS.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pNewOS.Enabled = False
        Me.pNewOS.Image = Global.ServiceControl.My.Resources.Resources.logo_e_sic_pequeno_copy_copy_copy
        Me.pNewOS.Location = New System.Drawing.Point(4, 8)
        Me.pNewOS.Margin = New System.Windows.Forms.Padding(4)
        Me.pNewOS.Name = "pNewOS"
        Me.pNewOS.Size = New System.Drawing.Size(103, 98)
        Me.pNewOS.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pNewOS.TabIndex = 148
        Me.pNewOS.TabStop = False
        '
        'pSave
        '
        Me.pSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pSave.Image = Global.ServiceControl.My.Resources.Resources.logo_Save_copy_copy
        Me.pSave.Location = New System.Drawing.Point(1002, 8)
        Me.pSave.Margin = New System.Windows.Forms.Padding(4)
        Me.pSave.Name = "pSave"
        Me.pSave.Size = New System.Drawing.Size(103, 98)
        Me.pSave.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pSave.TabIndex = 147
        Me.pSave.TabStop = False
        '
        'pPrinter
        '
        Me.pPrinter.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pPrinter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pPrinter.Image = Global.ServiceControl.My.Resources.Resources.imprimir_os_copy_002
        Me.pPrinter.Location = New System.Drawing.Point(881, 8)
        Me.pPrinter.Margin = New System.Windows.Forms.Padding(4)
        Me.pPrinter.Name = "pPrinter"
        Me.pPrinter.Size = New System.Drawing.Size(104, 98)
        Me.pPrinter.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pPrinter.TabIndex = 143
        Me.pPrinter.TabStop = False
        '
        'frmOSentrada
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1148, 524)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MinimizeBox = False
        Me.Name = "frmOSentrada"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmOSentrada"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.pAddEquipamento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pAddFabricante, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PF_add, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        CType(Me.pNewOS, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pSave, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pPrinter, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtOS As System.Windows.Forms.TextBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btLocalizaCliente As System.Windows.Forms.Button
    Friend WithEvents btNewCli As System.Windows.Forms.Button
    Friend WithEvents btEditar As System.Windows.Forms.Button
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtNumeroSerie As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtData As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents btAddEquip As System.Windows.Forms.Button
    Friend WithEvents cmbEquipTipo As System.Windows.Forms.ComboBox
    Friend WithEvents btEquipMarca As System.Windows.Forms.Button
    Friend WithEvents cmbEquiptoMarca As System.Windows.Forms.ComboBox
    Friend WithEvents btAddModelo As System.Windows.Forms.Button
    Friend WithEvents cmbEquiptoModelo As System.Windows.Forms.ComboBox
    Friend WithEvents lblDesc1 As System.Windows.Forms.Label
    Friend WithEvents txtDescricao As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtNotaFiscal As System.Windows.Forms.TextBox
    Friend WithEvents rbNo As System.Windows.Forms.RadioButton
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents rbYes As System.Windows.Forms.RadioButton
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents pPrinter As System.Windows.Forms.PictureBox
    Friend WithEvents pSave As System.Windows.Forms.PictureBox
    Friend WithEvents pNewOS As System.Windows.Forms.PictureBox
    Friend WithEvents PF_add As System.Windows.Forms.PictureBox
    Friend WithEvents pAddFabricante As System.Windows.Forms.PictureBox
    Friend WithEvents pAddEquipamento As System.Windows.Forms.PictureBox
    Friend WithEvents lbClienteInfo As System.Windows.Forms.Label
End Class
