<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFecharOS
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
        Me.btConfirma = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lvProduct = New System.Windows.Forms.ListView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtOS = New System.Windows.Forms.Label()
        Me.txtValPecas = New System.Windows.Forms.TextBox()
        Me.txtValServicos = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.p1 = New System.Windows.Forms.PictureBox()
        Me.pFecharOS = New System.Windows.Forms.PictureBox()
        Me.txtObs = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.pPrinter = New System.Windows.Forms.PictureBox()
        Me.txtFalta = New System.Windows.Forms.TextBox()
        Me.TextBox7 = New System.Windows.Forms.TextBox()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.TextBox5 = New System.Windows.Forms.TextBox()
        Me.lblGarantia = New System.Windows.Forms.Label()
        Me.lbMeiosPgto = New System.Windows.Forms.ListBox()
        Me.btInsertPgto = New System.Windows.Forms.Button()
        Me.txtValPgto = New System.Windows.Forms.TextBox()
        Me.txtDataPagto = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbMeioPagto = New System.Windows.Forms.ComboBox()
        Me.MonthCalendar1 = New System.Windows.Forms.MonthCalendar()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtGarantia = New System.Windows.Forms.TextBox()
        Me.txtPagto = New System.Windows.Forms.TextBox()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.TextBox6 = New System.Windows.Forms.TextBox()
        Me.TextBox4 = New System.Windows.Forms.TextBox()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.p2 = New System.Windows.Forms.PictureBox()
        Me.btAddMaoObra = New System.Windows.Forms.Button()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.txtValMaoObra = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtDescMO = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.txtQtdeMO = New System.Windows.Forms.TextBox()
        Me.txtCodigoMO = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        CType(Me.p1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pFecharOS, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pPrinter, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.p2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btConfirma
        '
        Me.btConfirma.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btConfirma.BackColor = System.Drawing.Color.LightGreen
        Me.btConfirma.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btConfirma.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btConfirma.Location = New System.Drawing.Point(1091, 12)
        Me.btConfirma.Margin = New System.Windows.Forms.Padding(4)
        Me.btConfirma.Name = "btConfirma"
        Me.btConfirma.Size = New System.Drawing.Size(216, 60)
        Me.btConfirma.TabIndex = 0
        Me.btConfirma.Text = "Fechar OS"
        Me.btConfirma.UseVisualStyleBackColor = False
        Me.btConfirma.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(5, 5)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(346, 31)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Fechar Ordem de Serviço"
        '
        'lvProduct
        '
        Me.lvProduct.AccessibleRole = System.Windows.Forms.AccessibleRole.None
        Me.lvProduct.Alignment = System.Windows.Forms.ListViewAlignment.Left
        Me.lvProduct.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lvProduct.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.lvProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lvProduct.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lvProduct.GridLines = True
        Me.lvProduct.Location = New System.Drawing.Point(11, 516)
        Me.lvProduct.Margin = New System.Windows.Forms.Padding(4)
        Me.lvProduct.Name = "lvProduct"
        Me.lvProduct.Size = New System.Drawing.Size(1364, 147)
        Me.lvProduct.TabIndex = 114
        Me.lvProduct.UseCompatibleStateImageBehavior = False
        Me.lvProduct.View = System.Windows.Forms.View.Details
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(17, 495)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(71, 17)
        Me.Label2.TabIndex = 115
        Me.Label2.Text = "Descrição"
        '
        'txtOS
        '
        Me.txtOS.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtOS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtOS.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOS.ForeColor = System.Drawing.Color.DimGray
        Me.txtOS.Location = New System.Drawing.Point(3, 44)
        Me.txtOS.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.txtOS.Name = "txtOS"
        Me.txtOS.Size = New System.Drawing.Size(309, 57)
        Me.txtOS.TabIndex = 118
        Me.txtOS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'txtValPecas
        '
        Me.txtValPecas.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtValPecas.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtValPecas.Location = New System.Drawing.Point(317, 74)
        Me.txtValPecas.Margin = New System.Windows.Forms.Padding(4)
        Me.txtValPecas.Name = "txtValPecas"
        Me.txtValPecas.ReadOnly = True
        Me.txtValPecas.Size = New System.Drawing.Size(196, 30)
        Me.txtValPecas.TabIndex = 123
        Me.txtValPecas.Text = "0,00"
        Me.txtValPecas.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtValServicos
        '
        Me.txtValServicos.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtValServicos.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtValServicos.Location = New System.Drawing.Point(517, 74)
        Me.txtValServicos.Margin = New System.Windows.Forms.Padding(4)
        Me.txtValServicos.Name = "txtValServicos"
        Me.txtValServicos.ReadOnly = True
        Me.txtValServicos.Size = New System.Drawing.Size(173, 30)
        Me.txtValServicos.TabIndex = 125
        Me.txtValServicos.Text = "0,00"
        Me.txtValServicos.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.p1)
        Me.Panel1.Controls.Add(Me.pFecharOS)
        Me.Panel1.Controls.Add(Me.txtObs)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.pPrinter)
        Me.Panel1.Controls.Add(Me.txtFalta)
        Me.Panel1.Controls.Add(Me.TextBox7)
        Me.Panel1.Controls.Add(Me.txtTotal)
        Me.Panel1.Controls.Add(Me.TextBox5)
        Me.Panel1.Controls.Add(Me.lblGarantia)
        Me.Panel1.Controls.Add(Me.lbMeiosPgto)
        Me.Panel1.Controls.Add(Me.btInsertPgto)
        Me.Panel1.Controls.Add(Me.txtValPgto)
        Me.Panel1.Controls.Add(Me.txtDataPagto)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.cmbMeioPagto)
        Me.Panel1.Controls.Add(Me.MonthCalendar1)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.txtOS)
        Me.Panel1.Controls.Add(Me.txtGarantia)
        Me.Panel1.Controls.Add(Me.txtPagto)
        Me.Panel1.Controls.Add(Me.txtValPecas)
        Me.Panel1.Controls.Add(Me.txtValServicos)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.TextBox2)
        Me.Panel1.Controls.Add(Me.TextBox6)
        Me.Panel1.Controls.Add(Me.TextBox4)
        Me.Panel1.Controls.Add(Me.TextBox3)
        Me.Panel1.Location = New System.Drawing.Point(9, 6)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1362, 374)
        Me.Panel1.TabIndex = 129
        '
        'p1
        '
        Me.p1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.p1.Image = Global.ServiceControl.My.Resources.Resources.add_data_base4
        Me.p1.Location = New System.Drawing.Point(1063, 136)
        Me.p1.Name = "p1"
        Me.p1.Size = New System.Drawing.Size(37, 37)
        Me.p1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.p1.TabIndex = 157
        Me.p1.TabStop = False
        '
        'pFecharOS
        '
        Me.pFecharOS.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pFecharOS.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pFecharOS.Image = Global.ServiceControl.My.Resources.Resources.logo_fechar_os
        Me.pFecharOS.Location = New System.Drawing.Point(1184, 137)
        Me.pFecharOS.Margin = New System.Windows.Forms.Padding(4)
        Me.pFecharOS.Name = "pFecharOS"
        Me.pFecharOS.Size = New System.Drawing.Size(127, 98)
        Me.pFecharOS.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pFecharOS.TabIndex = 145
        Me.pFecharOS.TabStop = False
        '
        'txtObs
        '
        Me.txtObs.BackColor = System.Drawing.Color.White
        Me.txtObs.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtObs.Location = New System.Drawing.Point(11, 322)
        Me.txtObs.Margin = New System.Windows.Forms.Padding(4)
        Me.txtObs.MaxLength = 200
        Me.txtObs.Multiline = True
        Me.txtObs.Name = "txtObs"
        Me.txtObs.Size = New System.Drawing.Size(1110, 46)
        Me.txtObs.TabIndex = 147
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(299, 298)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(38, 17)
        Me.Label6.TabIndex = 146
        Me.Label6.Text = "Obs:"
        '
        'pPrinter
        '
        Me.pPrinter.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pPrinter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pPrinter.Image = Global.ServiceControl.My.Resources.Resources.imprimir_os_Transp
        Me.pPrinter.Location = New System.Drawing.Point(1189, 246)
        Me.pPrinter.Margin = New System.Windows.Forms.Padding(4)
        Me.pPrinter.Name = "pPrinter"
        Me.pPrinter.Size = New System.Drawing.Size(120, 97)
        Me.pPrinter.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pPrinter.TabIndex = 142
        Me.pPrinter.TabStop = False
        Me.pPrinter.Visible = False
        '
        'txtFalta
        '
        Me.txtFalta.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtFalta.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFalta.Location = New System.Drawing.Point(1032, 74)
        Me.txtFalta.Margin = New System.Windows.Forms.Padding(4)
        Me.txtFalta.Name = "txtFalta"
        Me.txtFalta.ReadOnly = True
        Me.txtFalta.Size = New System.Drawing.Size(149, 30)
        Me.txtFalta.TabIndex = 143
        Me.txtFalta.Text = "0,00"
        Me.txtFalta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TextBox7
        '
        Me.TextBox7.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBox7.Enabled = False
        Me.TextBox7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox7.Location = New System.Drawing.Point(1032, 44)
        Me.TextBox7.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.Size = New System.Drawing.Size(149, 26)
        Me.TextBox7.TabIndex = 144
        Me.TextBox7.Text = "Faltante"
        Me.TextBox7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtTotal
        '
        Me.txtTotal.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.Location = New System.Drawing.Point(696, 74)
        Me.txtTotal.Margin = New System.Windows.Forms.Padding(4)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.ReadOnly = True
        Me.txtTotal.Size = New System.Drawing.Size(173, 30)
        Me.txtTotal.TabIndex = 141
        Me.txtTotal.Text = "0,00"
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TextBox5
        '
        Me.TextBox5.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBox5.Enabled = False
        Me.TextBox5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox5.Location = New System.Drawing.Point(696, 44)
        Me.TextBox5.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.Size = New System.Drawing.Size(173, 26)
        Me.TextBox5.TabIndex = 140
        Me.TextBox5.Text = "Total"
        Me.TextBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lblGarantia
        '
        Me.lblGarantia.AutoSize = True
        Me.lblGarantia.BackColor = System.Drawing.Color.Red
        Me.lblGarantia.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGarantia.ForeColor = System.Drawing.Color.Yellow
        Me.lblGarantia.Location = New System.Drawing.Point(427, 6)
        Me.lblGarantia.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblGarantia.Name = "lblGarantia"
        Me.lblGarantia.Size = New System.Drawing.Size(315, 29)
        Me.lblGarantia.TabIndex = 139
        Me.lblGarantia.Text = "Equipamento em Garantia"
        Me.lblGarantia.Visible = False
        '
        'lbMeiosPgto
        '
        Me.lbMeiosPgto.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbMeiosPgto.FormattingEnabled = True
        Me.lbMeiosPgto.ItemHeight = 20
        Me.lbMeiosPgto.Location = New System.Drawing.Point(298, 180)
        Me.lbMeiosPgto.Margin = New System.Windows.Forms.Padding(4)
        Me.lbMeiosPgto.Name = "lbMeiosPgto"
        Me.lbMeiosPgto.Size = New System.Drawing.Size(823, 104)
        Me.lbMeiosPgto.TabIndex = 138
        '
        'btInsertPgto
        '
        Me.btInsertPgto.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btInsertPgto.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btInsertPgto.Location = New System.Drawing.Point(1042, 283)
        Me.btInsertPgto.Margin = New System.Windows.Forms.Padding(4)
        Me.btInsertPgto.Name = "btInsertPgto"
        Me.btInsertPgto.Size = New System.Drawing.Size(79, 32)
        Me.btInsertPgto.TabIndex = 134
        Me.btInsertPgto.Text = "+"
        Me.btInsertPgto.UseVisualStyleBackColor = True
        Me.btInsertPgto.Visible = False
        '
        'txtValPgto
        '
        Me.txtValPgto.BackColor = System.Drawing.SystemColors.Window
        Me.txtValPgto.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtValPgto.ForeColor = System.Drawing.Color.Red
        Me.txtValPgto.Location = New System.Drawing.Point(838, 144)
        Me.txtValPgto.Margin = New System.Windows.Forms.Padding(4)
        Me.txtValPgto.Name = "txtValPgto"
        Me.txtValPgto.Size = New System.Drawing.Size(201, 34)
        Me.txtValPgto.TabIndex = 131
        Me.txtValPgto.Text = "0,00"
        Me.txtValPgto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtDataPagto
        '
        Me.txtDataPagto.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtDataPagto.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDataPagto.Location = New System.Drawing.Point(298, 140)
        Me.txtDataPagto.Margin = New System.Windows.Forms.Padding(4)
        Me.txtDataPagto.Name = "txtDataPagto"
        Me.txtDataPagto.ReadOnly = True
        Me.txtDataPagto.Size = New System.Drawing.Size(171, 30)
        Me.txtDataPagto.TabIndex = 135
        Me.txtDataPagto.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(838, 121)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(218, 20)
        Me.Label4.TabIndex = 133
        Me.Label4.Text = "Digite o valor do pagamento"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(298, 122)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(157, 20)
        Me.Label5.TabIndex = 136
        Me.Label5.Text = "Data do Pagamento"
        '
        'cmbMeioPagto
        '
        Me.cmbMeioPagto.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbMeioPagto.FormattingEnabled = True
        Me.cmbMeioPagto.Location = New System.Drawing.Point(477, 143)
        Me.cmbMeioPagto.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbMeioPagto.Name = "cmbMeioPagto"
        Me.cmbMeioPagto.Size = New System.Drawing.Size(352, 33)
        Me.cmbMeioPagto.TabIndex = 130
        '
        'MonthCalendar1
        '
        Me.MonthCalendar1.Location = New System.Drawing.Point(9, 108)
        Me.MonthCalendar1.Margin = New System.Windows.Forms.Padding(12, 11, 12, 11)
        Me.MonthCalendar1.Name = "MonthCalendar1"
        Me.MonthCalendar1.TabIndex = 137
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(481, 122)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(325, 20)
        Me.Label3.TabIndex = 132
        Me.Label3.Text = "Selecione um ou mais meio de pagamento"
        '
        'txtGarantia
        '
        Me.txtGarantia.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtGarantia.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtGarantia.Location = New System.Drawing.Point(1189, 74)
        Me.txtGarantia.Margin = New System.Windows.Forms.Padding(4)
        Me.txtGarantia.Name = "txtGarantia"
        Me.txtGarantia.Size = New System.Drawing.Size(159, 30)
        Me.txtGarantia.TabIndex = 133
        Me.txtGarantia.Text = "0"
        Me.txtGarantia.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtPagto
        '
        Me.txtPagto.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtPagto.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPagto.Location = New System.Drawing.Point(873, 74)
        Me.txtPagto.Margin = New System.Windows.Forms.Padding(4)
        Me.txtPagto.Name = "txtPagto"
        Me.txtPagto.ReadOnly = True
        Me.txtPagto.Size = New System.Drawing.Size(149, 30)
        Me.txtPagto.TabIndex = 127
        Me.txtPagto.Text = "0,00"
        Me.txtPagto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TextBox2
        '
        Me.TextBox2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBox2.Enabled = False
        Me.TextBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox2.Location = New System.Drawing.Point(1189, 44)
        Me.TextBox2.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(159, 26)
        Me.TextBox2.TabIndex = 132
        Me.TextBox2.Text = "Garantia (em dias)"
        Me.TextBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TextBox6
        '
        Me.TextBox6.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBox6.Enabled = False
        Me.TextBox6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox6.Location = New System.Drawing.Point(873, 44)
        Me.TextBox6.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBox6.Name = "TextBox6"
        Me.TextBox6.Size = New System.Drawing.Size(149, 26)
        Me.TextBox6.TabIndex = 131
        Me.TextBox6.Text = "Pagto efetuado"
        Me.TextBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TextBox4
        '
        Me.TextBox4.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBox4.Enabled = False
        Me.TextBox4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox4.Location = New System.Drawing.Point(517, 44)
        Me.TextBox4.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBox4.Name = "TextBox4"
        Me.TextBox4.Size = New System.Drawing.Size(173, 26)
        Me.TextBox4.TabIndex = 129
        Me.TextBox4.Text = "Serviços\Mão Obra"
        Me.TextBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TextBox3
        '
        Me.TextBox3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.TextBox3.Enabled = False
        Me.TextBox3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox3.Location = New System.Drawing.Point(317, 44)
        Me.TextBox3.Margin = New System.Windows.Forms.Padding(4)
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(196, 26)
        Me.TextBox3.TabIndex = 128
        Me.TextBox3.Text = "Peças\Componentes"
        Me.TextBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(1165, 21)
        Me.Button1.Margin = New System.Windows.Forms.Padding(4)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(112, 47)
        Me.Button1.TabIndex = 145
        Me.Button1.Text = "debug"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'Panel3
        '
        Me.Panel3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel3.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.p2)
        Me.Panel3.Controls.Add(Me.btAddMaoObra)
        Me.Panel3.Controls.Add(Me.Label21)
        Me.Panel3.Controls.Add(Me.txtValMaoObra)
        Me.Panel3.Controls.Add(Me.Label17)
        Me.Panel3.Controls.Add(Me.btConfirma)
        Me.Panel3.Controls.Add(Me.txtDescMO)
        Me.Panel3.Controls.Add(Me.Label18)
        Me.Panel3.Controls.Add(Me.Label20)
        Me.Panel3.Controls.Add(Me.txtQtdeMO)
        Me.Panel3.Controls.Add(Me.txtCodigoMO)
        Me.Panel3.Controls.Add(Me.Label19)
        Me.Panel3.Controls.Add(Me.Button1)
        Me.Panel3.Location = New System.Drawing.Point(11, 388)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1360, 99)
        Me.Panel3.TabIndex = 130
        '
        'p2
        '
        Me.p2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.p2.Image = Global.ServiceControl.My.Resources.Resources.add_data_base4
        Me.p2.Location = New System.Drawing.Point(899, 44)
        Me.p2.Name = "p2"
        Me.p2.Size = New System.Drawing.Size(37, 37)
        Me.p2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.p2.TabIndex = 156
        Me.p2.TabStop = False
        '
        'btAddMaoObra
        '
        Me.btAddMaoObra.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btAddMaoObra.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btAddMaoObra.Location = New System.Drawing.Point(538, 4)
        Me.btAddMaoObra.Margin = New System.Windows.Forms.Padding(4)
        Me.btAddMaoObra.Name = "btAddMaoObra"
        Me.btAddMaoObra.Size = New System.Drawing.Size(55, 48)
        Me.btAddMaoObra.TabIndex = 140
        Me.btAddMaoObra.Text = "+"
        Me.btAddMaoObra.UseVisualStyleBackColor = True
        Me.btAddMaoObra.Visible = False
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.Blue
        Me.Label21.Location = New System.Drawing.Point(20, 9)
        Me.Label21.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(330, 25)
        Me.Label21.TabIndex = 155
        Me.Label21.Text = "Adicionar o valor da mão de obra"
        '
        'txtValMaoObra
        '
        Me.txtValMaoObra.BackColor = System.Drawing.Color.White
        Me.txtValMaoObra.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtValMaoObra.Location = New System.Drawing.Point(235, 55)
        Me.txtValMaoObra.Margin = New System.Windows.Forms.Padding(4)
        Me.txtValMaoObra.Name = "txtValMaoObra"
        Me.txtValMaoObra.Size = New System.Drawing.Size(108, 26)
        Me.txtValMaoObra.TabIndex = 139
        Me.txtValMaoObra.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.DimGray
        Me.Label17.Location = New System.Drawing.Point(236, 36)
        Me.Label17.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(48, 20)
        Me.Label17.TabIndex = 154
        Me.Label17.Text = "Valor"
        '
        'txtDescMO
        '
        Me.txtDescMO.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.txtDescMO.Enabled = False
        Me.txtDescMO.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDescMO.Location = New System.Drawing.Point(352, 55)
        Me.txtDescMO.Margin = New System.Windows.Forms.Padding(4)
        Me.txtDescMO.Name = "txtDescMO"
        Me.txtDescMO.Size = New System.Drawing.Size(528, 26)
        Me.txtDescMO.TabIndex = 150
        Me.txtDescMO.Text = "Mão de Obra"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.DimGray
        Me.Label18.Location = New System.Drawing.Point(353, 33)
        Me.Label18.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(86, 20)
        Me.Label18.TabIndex = 153
        Me.Label18.Text = "Descrição"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.DimGray
        Me.Label20.Location = New System.Drawing.Point(13, 34)
        Me.Label20.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(61, 20)
        Me.Label20.TabIndex = 151
        Me.Label20.Text = "Código"
        '
        'txtQtdeMO
        '
        Me.txtQtdeMO.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.txtQtdeMO.Enabled = False
        Me.txtQtdeMO.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQtdeMO.Location = New System.Drawing.Point(168, 55)
        Me.txtQtdeMO.Margin = New System.Windows.Forms.Padding(4)
        Me.txtQtdeMO.Name = "txtQtdeMO"
        Me.txtQtdeMO.Size = New System.Drawing.Size(57, 26)
        Me.txtQtdeMO.TabIndex = 148
        Me.txtQtdeMO.Text = "1"
        Me.txtQtdeMO.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtCodigoMO
        '
        Me.txtCodigoMO.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.txtCodigoMO.Enabled = False
        Me.txtCodigoMO.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCodigoMO.Location = New System.Drawing.Point(17, 55)
        Me.txtCodigoMO.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCodigoMO.Name = "txtCodigoMO"
        Me.txtCodigoMO.Size = New System.Drawing.Size(141, 26)
        Me.txtCodigoMO.TabIndex = 147
        Me.txtCodigoMO.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.DimGray
        Me.Label19.Location = New System.Drawing.Point(171, 36)
        Me.Label19.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(45, 20)
        Me.Label19.TabIndex = 152
        Me.Label19.Text = "Qtde"
        '
        'frmFecharOS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1373, 705)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lvProduct)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MinimizeBox = False
        Me.Name = "frmFecharOS"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "    "
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.p1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pFecharOS, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pPrinter, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.p2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btConfirma As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lvProduct As System.Windows.Forms.ListView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtOS As System.Windows.Forms.Label
    Friend WithEvents txtValPecas As System.Windows.Forms.TextBox
    Friend WithEvents txtValServicos As System.Windows.Forms.TextBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txtPagto As System.Windows.Forms.TextBox
    Friend WithEvents TextBox4 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox3 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox6 As System.Windows.Forms.TextBox
    Friend WithEvents txtGarantia As System.Windows.Forms.TextBox
    Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents cmbMeioPagto As System.Windows.Forms.ComboBox
    Friend WithEvents txtValPgto As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents btInsertPgto As System.Windows.Forms.Button
    Friend WithEvents txtDataPagto As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents MonthCalendar1 As System.Windows.Forms.MonthCalendar
    Friend WithEvents lbMeiosPgto As System.Windows.Forms.ListBox
    Friend WithEvents lblGarantia As System.Windows.Forms.Label
    Friend WithEvents txtTotal As System.Windows.Forms.TextBox
    Friend WithEvents TextBox5 As System.Windows.Forms.TextBox
    Friend WithEvents pPrinter As System.Windows.Forms.PictureBox
    Friend WithEvents txtFalta As System.Windows.Forms.TextBox
    Friend WithEvents TextBox7 As System.Windows.Forms.TextBox
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents btAddMaoObra As System.Windows.Forms.Button
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents txtValMaoObra As System.Windows.Forms.TextBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtDescMO As System.Windows.Forms.TextBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtQtdeMO As System.Windows.Forms.TextBox
    Friend WithEvents txtCodigoMO As System.Windows.Forms.TextBox
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents pFecharOS As System.Windows.Forms.PictureBox
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents txtObs As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents p2 As System.Windows.Forms.PictureBox
    Friend WithEvents p1 As System.Windows.Forms.PictureBox
End Class
