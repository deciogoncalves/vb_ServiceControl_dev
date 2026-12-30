<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmExecutaOS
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmExecutaOS))
        Me.pnConsultaOS = New System.Windows.Forms.Panel()
        Me.pFecharOS = New System.Windows.Forms.PictureBox()
        Me.lblOS = New System.Windows.Forms.Label()
        Me.lblDataEntrada = New System.Windows.Forms.Label()
        Me.lstHistorico = New System.Windows.Forms.ListBox()
        Me.lblEquipamento = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.p2 = New System.Windows.Forms.PictureBox()
        Me.p1 = New System.Windows.Forms.PictureBox()
        Me.chkWait = New System.Windows.Forms.CheckBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.txtCodigoRastreio = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.txtDesc = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtQtde = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtCodigo = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtPrecoUnit = New System.Windows.Forms.TextBox()
        Me.lblCliente = New System.Windows.Forms.Label()
        Me.cmbAlteraStatus = New System.Windows.Forms.ComboBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtDefeitoReclamado = New System.Windows.Forms.TextBox()
        Me.lblDt = New System.Windows.Forms.Label()
        Me.lblStsAtual = New System.Windows.Forms.Label()
        Me.linkAtualizaStatus = New System.Windows.Forms.LinkLabel()
        Me.lblGarantia = New System.Windows.Forms.Label()
        Me.btFinalizaOS = New System.Windows.Forms.Button()
        Me.lblMsg1 = New System.Windows.Forms.Label()
        Me.lvProduct = New System.Windows.Forms.ListView()
        Me.ImgListView = New System.Windows.Forms.ImageList(Me.components)
        Me.lblIDCli = New System.Windows.Forms.Label()
        Me.pnConsultaOS.SuspendLayout()
        CType(Me.pFecharOS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.p2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.p1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnConsultaOS
        '
        Me.pnConsultaOS.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnConsultaOS.BackColor = System.Drawing.Color.WhiteSmoke
        Me.pnConsultaOS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnConsultaOS.Controls.Add(Me.lblIDCli)
        Me.pnConsultaOS.Controls.Add(Me.pFecharOS)
        Me.pnConsultaOS.Controls.Add(Me.lblOS)
        Me.pnConsultaOS.Controls.Add(Me.lblDataEntrada)
        Me.pnConsultaOS.Controls.Add(Me.lstHistorico)
        Me.pnConsultaOS.Controls.Add(Me.lblEquipamento)
        Me.pnConsultaOS.Controls.Add(Me.Panel1)
        Me.pnConsultaOS.Controls.Add(Me.lblCliente)
        Me.pnConsultaOS.Controls.Add(Me.cmbAlteraStatus)
        Me.pnConsultaOS.Controls.Add(Me.Label16)
        Me.pnConsultaOS.Controls.Add(Me.Label8)
        Me.pnConsultaOS.Controls.Add(Me.txtDefeitoReclamado)
        Me.pnConsultaOS.Controls.Add(Me.lblDt)
        Me.pnConsultaOS.Controls.Add(Me.lblStsAtual)
        Me.pnConsultaOS.Controls.Add(Me.linkAtualizaStatus)
        Me.pnConsultaOS.Controls.Add(Me.lblGarantia)
        Me.pnConsultaOS.Location = New System.Drawing.Point(5, 9)
        Me.pnConsultaOS.Margin = New System.Windows.Forms.Padding(4)
        Me.pnConsultaOS.Name = "pnConsultaOS"
        Me.pnConsultaOS.Size = New System.Drawing.Size(1434, 376)
        Me.pnConsultaOS.TabIndex = 48
        '
        'pFecharOS
        '
        Me.pFecharOS.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pFecharOS.Image = Global.ServiceControl.My.Resources.Resources.logo_fechar_os
        Me.pFecharOS.Location = New System.Drawing.Point(1278, 56)
        Me.pFecharOS.Margin = New System.Windows.Forms.Padding(4)
        Me.pFecharOS.Name = "pFecharOS"
        Me.pFecharOS.Size = New System.Drawing.Size(126, 93)
        Me.pFecharOS.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pFecharOS.TabIndex = 145
        Me.pFecharOS.TabStop = False
        '
        'lblOS
        '
        Me.lblOS.AutoSize = True
        Me.lblOS.Font = New System.Drawing.Font("Microsoft Sans Serif", 28.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOS.Location = New System.Drawing.Point(5, 26)
        Me.lblOS.Name = "lblOS"
        Me.lblOS.Size = New System.Drawing.Size(164, 55)
        Me.lblOS.TabIndex = 149
        Me.lblOS.Text = "00000"
        '
        'lblDataEntrada
        '
        Me.lblDataEntrada.AutoSize = True
        Me.lblDataEntrada.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDataEntrada.Location = New System.Drawing.Point(1284, 28)
        Me.lblDataEntrada.Name = "lblDataEntrada"
        Me.lblDataEntrada.Size = New System.Drawing.Size(131, 29)
        Me.lblDataEntrada.TabIndex = 148
        Me.lblDataEntrada.Text = "00/00/0000"
        '
        'lstHistorico
        '
        Me.lstHistorico.BackColor = System.Drawing.Color.WhiteSmoke
        Me.lstHistorico.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstHistorico.FormattingEnabled = True
        Me.lstHistorico.ItemHeight = 18
        Me.lstHistorico.Location = New System.Drawing.Point(1456, 518)
        Me.lstHistorico.Margin = New System.Windows.Forms.Padding(4)
        Me.lstHistorico.Name = "lstHistorico"
        Me.lstHistorico.Size = New System.Drawing.Size(217, 76)
        Me.lstHistorico.TabIndex = 114
        Me.lstHistorico.Visible = False
        '
        'lblEquipamento
        '
        Me.lblEquipamento.AutoSize = True
        Me.lblEquipamento.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEquipamento.Location = New System.Drawing.Point(232, 51)
        Me.lblEquipamento.Name = "lblEquipamento"
        Me.lblEquipamento.Size = New System.Drawing.Size(156, 29)
        Me.lblEquipamento.TabIndex = 147
        Me.lblEquipamento.Text = "Equipamento"
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.lblTotal)
        Me.Panel1.Controls.Add(Me.p2)
        Me.Panel1.Controls.Add(Me.p1)
        Me.Panel1.Controls.Add(Me.chkWait)
        Me.Panel1.Controls.Add(Me.Label14)
        Me.Panel1.Controls.Add(Me.txtCodigoRastreio)
        Me.Panel1.Controls.Add(Me.Label13)
        Me.Panel1.Controls.Add(Me.txtDesc)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.txtQtde)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label11)
        Me.Panel1.Controls.Add(Me.txtCodigo)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.txtPrecoUnit)
        Me.Panel1.Location = New System.Drawing.Point(12, 274)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1410, 94)
        Me.Panel1.TabIndex = 121
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(978, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(79, 17)
        Me.Label1.TabIndex = 151
        Me.Label1.Text = "Total gasto"
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.Location = New System.Drawing.Point(985, 48)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(58, 29)
        Me.lblTotal.TabIndex = 150
        Me.lblTotal.Text = "0,00"
        '
        'p2
        '
        Me.p2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.p2.Image = Global.ServiceControl.My.Resources.Resources.add_data_base4
        Me.p2.Location = New System.Drawing.Point(896, 42)
        Me.p2.Name = "p2"
        Me.p2.Size = New System.Drawing.Size(41, 39)
        Me.p2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.p2.TabIndex = 148
        Me.p2.TabStop = False
        '
        'p1
        '
        Me.p1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.p1.Image = Global.ServiceControl.My.Resources.Resources.limpar2
        Me.p1.Location = New System.Drawing.Point(95, 7)
        Me.p1.Name = "p1"
        Me.p1.Size = New System.Drawing.Size(29, 37)
        Me.p1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.p1.TabIndex = 147
        Me.p1.TabStop = False
        '
        'chkWait
        '
        Me.chkWait.AutoSize = True
        Me.chkWait.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkWait.Location = New System.Drawing.Point(1223, 56)
        Me.chkWait.Margin = New System.Windows.Forms.Padding(4)
        Me.chkWait.Name = "chkWait"
        Me.chkWait.Size = New System.Drawing.Size(165, 22)
        Me.chkWait.TabIndex = 146
        Me.chkWait.Text = "Aguardando Material"
        Me.chkWait.UseVisualStyleBackColor = True
        Me.chkWait.Visible = False
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.Black
        Me.Label14.Location = New System.Drawing.Point(1206, 7)
        Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(129, 20)
        Me.Label14.TabIndex = 145
        Me.Label14.Text = "Código Rastreio"
        Me.Label14.Visible = False
        '
        'txtCodigoRastreio
        '
        Me.txtCodigoRastreio.BackColor = System.Drawing.Color.White
        Me.txtCodigoRastreio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCodigoRastreio.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCodigoRastreio.Location = New System.Drawing.Point(1206, 27)
        Me.txtCodigoRastreio.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCodigoRastreio.Name = "txtCodigoRastreio"
        Me.txtCodigoRastreio.Size = New System.Drawing.Size(196, 26)
        Me.txtCodigoRastreio.TabIndex = 137
        Me.txtCodigoRastreio.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtCodigoRastreio.Visible = False
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(236, 34)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(88, 20)
        Me.Label13.TabIndex = 143
        Me.Label13.Text = "Preço Unit"
        '
        'txtDesc
        '
        Me.txtDesc.BackColor = System.Drawing.Color.White
        Me.txtDesc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDesc.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDesc.Location = New System.Drawing.Point(352, 54)
        Me.txtDesc.Margin = New System.Windows.Forms.Padding(4)
        Me.txtDesc.Name = "txtDesc"
        Me.txtDesc.Size = New System.Drawing.Size(528, 26)
        Me.txtDesc.TabIndex = 136
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(353, 33)
        Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(86, 20)
        Me.Label12.TabIndex = 142
        Me.Label12.Text = "Descrição"
        '
        'txtQtde
        '
        Me.txtQtde.BackColor = System.Drawing.Color.White
        Me.txtQtde.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtQtde.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQtde.Location = New System.Drawing.Point(168, 54)
        Me.txtQtde.Margin = New System.Windows.Forms.Padding(4)
        Me.txtQtde.Name = "txtQtde"
        Me.txtQtde.Size = New System.Drawing.Size(57, 26)
        Me.txtQtde.TabIndex = 134
        Me.txtQtde.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(164, 5)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(689, 24)
        Me.Label3.TabIndex = 120
        Me.Label3.Text = "Adicionar gastos gerais (ex: compra de componentes,estacionamento,frete,etc...)"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(171, 34)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(45, 20)
        Me.Label11.TabIndex = 141
        Me.Label11.Text = "Qtde"
        '
        'txtCodigo
        '
        Me.txtCodigo.BackColor = System.Drawing.Color.White
        Me.txtCodigo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCodigo.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCodigo.Location = New System.Drawing.Point(17, 54)
        Me.txtCodigo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtCodigo.Name = "txtCodigo"
        Me.txtCodigo.Size = New System.Drawing.Size(141, 26)
        Me.txtCodigo.TabIndex = 133
        Me.txtCodigo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(13, 34)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(61, 20)
        Me.Label10.TabIndex = 140
        Me.Label10.Text = "Código"
        '
        'txtPrecoUnit
        '
        Me.txtPrecoUnit.BackColor = System.Drawing.Color.White
        Me.txtPrecoUnit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrecoUnit.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPrecoUnit.Location = New System.Drawing.Point(236, 54)
        Me.txtPrecoUnit.Margin = New System.Windows.Forms.Padding(4)
        Me.txtPrecoUnit.Name = "txtPrecoUnit"
        Me.txtPrecoUnit.Size = New System.Drawing.Size(107, 26)
        Me.txtPrecoUnit.TabIndex = 135
        Me.txtPrecoUnit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'lblCliente
        '
        Me.lblCliente.AutoSize = True
        Me.lblCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCliente.Location = New System.Drawing.Point(357, 7)
        Me.lblCliente.Name = "lblCliente"
        Me.lblCliente.Size = New System.Drawing.Size(195, 36)
        Me.lblCliente.TabIndex = 146
        Me.lblCliente.Text = "Edson rocha"
        '
        'cmbAlteraStatus
        '
        Me.cmbAlteraStatus.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.cmbAlteraStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbAlteraStatus.FormattingEnabled = True
        Me.cmbAlteraStatus.Location = New System.Drawing.Point(704, 107)
        Me.cmbAlteraStatus.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbAlteraStatus.Name = "cmbAlteraStatus"
        Me.cmbAlteraStatus.Size = New System.Drawing.Size(563, 33)
        Me.cmbAlteraStatus.TabIndex = 123
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.Black
        Me.Label16.Location = New System.Drawing.Point(16, 5)
        Me.Label16.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(121, 20)
        Me.Label16.TabIndex = 143
        Me.Label16.Text = "Ordem Serviço"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(16, 129)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(337, 20)
        Me.Label8.TabIndex = 129
        Me.Label8.Text = "Serviço a ser executado\Defeito Reclamado"
        '
        'txtDefeitoReclamado
        '
        Me.txtDefeitoReclamado.BackColor = System.Drawing.Color.White
        Me.txtDefeitoReclamado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDefeitoReclamado.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDefeitoReclamado.Location = New System.Drawing.Point(12, 151)
        Me.txtDefeitoReclamado.Margin = New System.Windows.Forms.Padding(4)
        Me.txtDefeitoReclamado.Multiline = True
        Me.txtDefeitoReclamado.Name = "txtDefeitoReclamado"
        Me.txtDefeitoReclamado.Size = New System.Drawing.Size(1410, 116)
        Me.txtDefeitoReclamado.TabIndex = 130
        '
        'lblDt
        '
        Me.lblDt.AutoSize = True
        Me.lblDt.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDt.ForeColor = System.Drawing.Color.Black
        Me.lblDt.Location = New System.Drawing.Point(1284, 7)
        Me.lblDt.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblDt.Name = "lblDt"
        Me.lblDt.Size = New System.Drawing.Size(131, 20)
        Me.lblDt.TabIndex = 126
        Me.lblDt.Text = "Data de Entrada"
        '
        'lblStsAtual
        '
        Me.lblStsAtual.AutoSize = True
        Me.lblStsAtual.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStsAtual.ForeColor = System.Drawing.Color.Black
        Me.lblStsAtual.Location = New System.Drawing.Point(706, 81)
        Me.lblStsAtual.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblStsAtual.Name = "lblStsAtual"
        Me.lblStsAtual.Size = New System.Drawing.Size(118, 25)
        Me.lblStsAtual.TabIndex = 124
        Me.lblStsAtual.Text = "Status Atual"
        '
        'linkAtualizaStatus
        '
        Me.linkAtualizaStatus.AutoSize = True
        Me.linkAtualizaStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.linkAtualizaStatus.Location = New System.Drawing.Point(1129, 79)
        Me.linkAtualizaStatus.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.linkAtualizaStatus.Name = "linkAtualizaStatus"
        Me.linkAtualizaStatus.Size = New System.Drawing.Size(116, 24)
        Me.linkAtualizaStatus.TabIndex = 134
        Me.linkAtualizaStatus.TabStop = True
        Me.linkAtualizaStatus.Text = "Salvar Status"
        Me.linkAtualizaStatus.Visible = False
        '
        'lblGarantia
        '
        Me.lblGarantia.AutoSize = True
        Me.lblGarantia.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.lblGarantia.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblGarantia.ForeColor = System.Drawing.Color.Gray
        Me.lblGarantia.Location = New System.Drawing.Point(1002, 3)
        Me.lblGarantia.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblGarantia.Name = "lblGarantia"
        Me.lblGarantia.Size = New System.Drawing.Size(261, 25)
        Me.lblGarantia.TabIndex = 142
        Me.lblGarantia.Text = "Equipamento em Garantia"
        Me.lblGarantia.Visible = False
        '
        'btFinalizaOS
        '
        Me.btFinalizaOS.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btFinalizaOS.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btFinalizaOS.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btFinalizaOS.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btFinalizaOS.Location = New System.Drawing.Point(1297, 412)
        Me.btFinalizaOS.Margin = New System.Windows.Forms.Padding(4)
        Me.btFinalizaOS.Name = "btFinalizaOS"
        Me.btFinalizaOS.Size = New System.Drawing.Size(82, 49)
        Me.btFinalizaOS.TabIndex = 135
        Me.btFinalizaOS.Text = "Finalizar\Consultar Ordem de Serviço"
        Me.btFinalizaOS.UseVisualStyleBackColor = False
        Me.btFinalizaOS.Visible = False
        '
        'lblMsg1
        '
        Me.lblMsg1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblMsg1.AutoSize = True
        Me.lblMsg1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMsg1.ForeColor = System.Drawing.Color.Black
        Me.lblMsg1.Location = New System.Drawing.Point(8, 388)
        Me.lblMsg1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblMsg1.Name = "lblMsg1"
        Me.lblMsg1.Size = New System.Drawing.Size(318, 20)
        Me.lblMsg1.TabIndex = 133
        Me.lblMsg1.Text = "Materiais utilizados e serviços realizados"
        '
        'lvProduct
        '
        Me.lvProduct.AccessibleRole = System.Windows.Forms.AccessibleRole.None
        Me.lvProduct.Alignment = System.Windows.Forms.ListViewAlignment.Left
        Me.lvProduct.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lvProduct.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.lvProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lvProduct.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lvProduct.GridLines = True
        Me.lvProduct.LargeImageList = Me.ImgListView
        Me.lvProduct.Location = New System.Drawing.Point(5, 412)
        Me.lvProduct.Margin = New System.Windows.Forms.Padding(4)
        Me.lvProduct.Name = "lvProduct"
        Me.lvProduct.Size = New System.Drawing.Size(1431, 359)
        Me.lvProduct.SmallImageList = Me.ImgListView
        Me.lvProduct.StateImageList = Me.ImgListView
        Me.lvProduct.TabIndex = 113
        Me.lvProduct.UseCompatibleStateImageBehavior = False
        Me.lvProduct.View = System.Windows.Forms.View.Details
        '
        'ImgListView
        '
        Me.ImgListView.ImageStream = CType(resources.GetObject("ImgListView.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImgListView.TransparentColor = System.Drawing.Color.Transparent
        Me.ImgListView.Images.SetKeyName(0, "alert_green.png")
        Me.ImgListView.Images.SetKeyName(1, "alert_orange.png")
        Me.ImgListView.Images.SetKeyName(2, "alert_red.png")
        Me.ImgListView.Images.SetKeyName(3, "grey_dot_legend.png")
        Me.ImgListView.Images.SetKeyName(4, "Certo.bmp")
        Me.ImgListView.Images.SetKeyName(5, "warning.png")
        '
        'lblIDCli
        '
        Me.lblIDCli.AutoSize = True
        Me.lblIDCli.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblIDCli.Location = New System.Drawing.Point(237, 7)
        Me.lblIDCli.Name = "lblIDCli"
        Me.lblIDCli.Size = New System.Drawing.Size(105, 36)
        Me.lblIDCli.TabIndex = 150
        Me.lblIDCli.Text = "00000"
        '
        'frmExecutaOS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1456, 784)
        Me.Controls.Add(Me.pnConsultaOS)
        Me.Controls.Add(Me.lvProduct)
        Me.Controls.Add(Me.lblMsg1)
        Me.Controls.Add(Me.btFinalizaOS)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MinimizeBox = False
        Me.Name = "frmExecutaOS"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Trabalhar na Ordem de Serviço"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnConsultaOS.ResumeLayout(False)
        Me.pnConsultaOS.PerformLayout()
        CType(Me.pFecharOS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.p2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.p1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pnConsultaOS As System.Windows.Forms.Panel
    Friend WithEvents lvProduct As System.Windows.Forms.ListView
    Friend WithEvents lstHistorico As System.Windows.Forms.ListBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents cmbAlteraStatus As System.Windows.Forms.ComboBox
    Friend WithEvents lblStsAtual As System.Windows.Forms.Label
    Friend WithEvents lblDt As System.Windows.Forms.Label
    Friend WithEvents txtDefeitoReclamado As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents lblMsg1 As System.Windows.Forms.Label
    Friend WithEvents ImgListView As System.Windows.Forms.ImageList
    Friend WithEvents linkAtualizaStatus As System.Windows.Forms.LinkLabel
    Friend WithEvents txtQtde As System.Windows.Forms.TextBox
    Friend WithEvents txtCodigo As System.Windows.Forms.TextBox
    Friend WithEvents txtPrecoUnit As System.Windows.Forms.TextBox
    Friend WithEvents txtDesc As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents txtCodigoRastreio As System.Windows.Forms.TextBox
    Friend WithEvents chkWait As System.Windows.Forms.CheckBox
    Friend WithEvents btFinalizaOS As System.Windows.Forms.Button
    Friend WithEvents lblGarantia As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents pFecharOS As System.Windows.Forms.PictureBox
    Friend WithEvents lblCliente As System.Windows.Forms.Label
    Friend WithEvents p1 As System.Windows.Forms.PictureBox
    Friend WithEvents p2 As System.Windows.Forms.PictureBox
    Friend WithEvents lblEquipamento As System.Windows.Forms.Label
    Friend WithEvents lblDataEntrada As System.Windows.Forms.Label
    Friend WithEvents lblOS As System.Windows.Forms.Label
    Friend WithEvents lblTotal As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblIDCli As System.Windows.Forms.Label
End Class
