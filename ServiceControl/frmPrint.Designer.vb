<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPrint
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPrint))
        Me.PrintForm1 = New Microsoft.VisualBasic.PowerPacks.Printing.PrintForm(Me.components)
        Me.txtQtde01 = New System.Windows.Forms.TextBox()
        Me.txtD01 = New System.Windows.Forms.TextBox()
        Me.txtPU01 = New System.Windows.Forms.TextBox()
        Me.txtUnid01 = New System.Windows.Forms.TextBox()
        Me.txtPT01 = New System.Windows.Forms.TextBox()
        Me.lblOS = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtBarra001 = New System.Windows.Forms.TextBox()
        Me.txtBarra02 = New System.Windows.Forms.TextBox()
        Me.txtTotal = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtCliente = New System.Windows.Forms.TextBox()
        Me.txtEquipamento = New System.Windows.Forms.TextBox()
        Me.txtService = New System.Windows.Forms.TextBox()
        Me.txtData = New System.Windows.Forms.TextBox()
        Me.txtEnd = New System.Windows.Forms.TextBox()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.lblMsG = New System.Windows.Forms.Label()
        Me.lblData = New System.Windows.Forms.Label()
        Me.lblCliente = New System.Windows.Forms.Label()
        Me.lblEndereco = New System.Windows.Forms.Label()
        Me.lblEquip = New System.Windows.Forms.Label()
        Me.picFotoCli = New System.Windows.Forms.PictureBox()
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PrintForm1
        '
        Me.PrintForm1.DocumentName = "document"
        Me.PrintForm1.Form = Me
        Me.PrintForm1.PrintAction = System.Drawing.Printing.PrintAction.PrintToPrinter
        Me.PrintForm1.PrinterSettings = CType(resources.GetObject("PrintForm1.PrinterSettings"), System.Drawing.Printing.PrinterSettings)
        Me.PrintForm1.PrintFileName = Nothing
        '
        'txtQtde01
        '
        Me.txtQtde01.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtQtde01.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtQtde01.Location = New System.Drawing.Point(12, 200)
        Me.txtQtde01.Name = "txtQtde01"
        Me.txtQtde01.Size = New System.Drawing.Size(39, 26)
        Me.txtQtde01.TabIndex = 53
        Me.txtQtde01.TabStop = False
        Me.txtQtde01.Text = "001"
        Me.txtQtde01.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtD01
        '
        Me.txtD01.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtD01.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtD01.Location = New System.Drawing.Point(102, 200)
        Me.txtD01.Name = "txtD01"
        Me.txtD01.Size = New System.Drawing.Size(429, 26)
        Me.txtD01.TabIndex = 54
        Me.txtD01.TabStop = False
        Me.txtD01.Text = " Serviço de manutenção eletrônica"
        '
        'txtPU01
        '
        Me.txtPU01.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPU01.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPU01.Location = New System.Drawing.Point(539, 200)
        Me.txtPU01.Name = "txtPU01"
        Me.txtPU01.Size = New System.Drawing.Size(112, 26)
        Me.txtPU01.TabIndex = 55
        Me.txtPU01.TabStop = False
        Me.txtPU01.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtUnid01
        '
        Me.txtUnid01.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUnid01.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUnid01.Location = New System.Drawing.Point(56, 200)
        Me.txtUnid01.Name = "txtUnid01"
        Me.txtUnid01.Size = New System.Drawing.Size(41, 26)
        Me.txtUnid01.TabIndex = 56
        Me.txtUnid01.TabStop = False
        Me.txtUnid01.Text = "001"
        Me.txtUnid01.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtPT01
        '
        Me.txtPT01.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPT01.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPT01.Location = New System.Drawing.Point(658, 200)
        Me.txtPT01.Name = "txtPT01"
        Me.txtPT01.Size = New System.Drawing.Size(112, 26)
        Me.txtPT01.TabIndex = 57
        Me.txtPT01.TabStop = False
        Me.txtPT01.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblOS
        '
        Me.lblOS.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOS.ForeColor = System.Drawing.Color.Red
        Me.lblOS.Location = New System.Drawing.Point(667, 39)
        Me.lblOS.Name = "lblOS"
        Me.lblOS.Size = New System.Drawing.Size(97, 33)
        Me.lblOS.TabIndex = 95
        Me.lblOS.Text = "00000000"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(53, 180)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(40, 18)
        Me.Label6.TabIndex = 97
        Me.Label6.Text = "Qtde"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(12, 180)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(36, 18)
        Me.Label5.TabIndex = 98
        Me.Label5.Text = "Item"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(540, 179)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(82, 18)
        Me.Label7.TabIndex = 99
        Me.Label7.Text = "Preço Unit."
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(102, 180)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(76, 18)
        Me.Label8.TabIndex = 100
        Me.Label8.Text = "Descrição"
        '
        'txtBarra001
        '
        Me.txtBarra001.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtBarra001.BackColor = System.Drawing.Color.White
        Me.txtBarra001.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBarra001.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBarra001.Location = New System.Drawing.Point(14, 258)
        Me.txtBarra001.Name = "txtBarra001"
        Me.txtBarra001.Size = New System.Drawing.Size(519, 26)
        Me.txtBarra001.TabIndex = 101
        Me.txtBarra001.TabStop = False
        '
        'txtBarra02
        '
        Me.txtBarra02.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtBarra02.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtBarra02.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBarra02.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBarra02.Location = New System.Drawing.Point(540, 258)
        Me.txtBarra02.Name = "txtBarra02"
        Me.txtBarra02.Size = New System.Drawing.Size(112, 26)
        Me.txtBarra02.TabIndex = 102
        Me.txtBarra02.TabStop = False
        Me.txtBarra02.Text = "TOTAL"
        Me.txtBarra02.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtTotal
        '
        Me.txtTotal.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.txtTotal.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotal.Location = New System.Drawing.Point(658, 258)
        Me.txtTotal.Name = "txtTotal"
        Me.txtTotal.Size = New System.Drawing.Size(112, 26)
        Me.txtTotal.TabIndex = 103
        Me.txtTotal.TabStop = False
        Me.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Red
        Me.Label9.Location = New System.Drawing.Point(687, 14)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(51, 25)
        Me.Label9.TabIndex = 104
        Me.Label9.Text = "OS"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(662, 179)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(89, 18)
        Me.Label10.TabIndex = 105
        Me.Label10.Text = "Preço Total."
        '
        'txtCliente
        '
        Me.txtCliente.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtCliente.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCliente.ForeColor = System.Drawing.Color.Black
        Me.txtCliente.Location = New System.Drawing.Point(111, 108)
        Me.txtCliente.Name = "txtCliente"
        Me.txtCliente.Size = New System.Drawing.Size(654, 19)
        Me.txtCliente.TabIndex = 107
        Me.txtCliente.TabStop = False
        '
        'txtEquipamento
        '
        Me.txtEquipamento.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtEquipamento.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtEquipamento.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEquipamento.ForeColor = System.Drawing.Color.Black
        Me.txtEquipamento.Location = New System.Drawing.Point(112, 154)
        Me.txtEquipamento.Name = "txtEquipamento"
        Me.txtEquipamento.Size = New System.Drawing.Size(653, 19)
        Me.txtEquipamento.TabIndex = 109
        Me.txtEquipamento.TabStop = False
        '
        'txtService
        '
        Me.txtService.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtService.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtService.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtService.Location = New System.Drawing.Point(12, 290)
        Me.txtService.Multiline = True
        Me.txtService.Name = "txtService"
        Me.txtService.Size = New System.Drawing.Size(519, 51)
        Me.txtService.TabIndex = 110
        Me.txtService.TabStop = False
        '
        'txtData
        '
        Me.txtData.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtData.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtData.ForeColor = System.Drawing.Color.DarkGray
        Me.txtData.Location = New System.Drawing.Point(539, 291)
        Me.txtData.Multiline = True
        Me.txtData.Name = "txtData"
        Me.txtData.Size = New System.Drawing.Size(233, 51)
        Me.txtData.TabIndex = 117
        Me.txtData.TabStop = False
        Me.txtData.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.txtData.UseSystemPasswordChar = True
        '
        'txtEnd
        '
        Me.txtEnd.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtEnd.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtEnd.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEnd.ForeColor = System.Drawing.Color.Black
        Me.txtEnd.Location = New System.Drawing.Point(112, 131)
        Me.txtEnd.Name = "txtEnd"
        Me.txtEnd.Size = New System.Drawing.Size(653, 19)
        Me.txtEnd.TabIndex = 220
        Me.txtEnd.TabStop = False
        '
        'Timer1
        '
        Me.Timer1.Interval = 2000
        '
        'lblMsG
        '
        Me.lblMsG.AutoSize = True
        Me.lblMsG.BackColor = System.Drawing.Color.WhiteSmoke
        Me.lblMsG.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMsG.ForeColor = System.Drawing.Color.Red
        Me.lblMsG.Location = New System.Drawing.Point(130, 108)
        Me.lblMsG.Name = "lblMsG"
        Me.lblMsG.Size = New System.Drawing.Size(458, 25)
        Me.lblMsG.TabIndex = 286
        Me.lblMsG.Text = "ORDEM DE SERVIÇO NÃO ENCONTRADA"
        '
        'lblData
        '
        Me.lblData.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblData.ForeColor = System.Drawing.Color.Black
        Me.lblData.Location = New System.Drawing.Point(666, 78)
        Me.lblData.Name = "lblData"
        Me.lblData.Size = New System.Drawing.Size(93, 25)
        Me.lblData.TabIndex = 287
        Me.lblData.Text = "00/00/0000"
        Me.lblData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblCliente
        '
        Me.lblCliente.AutoSize = True
        Me.lblCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCliente.Location = New System.Drawing.Point(5, 111)
        Me.lblCliente.Name = "lblCliente"
        Me.lblCliente.Size = New System.Drawing.Size(58, 20)
        Me.lblCliente.TabIndex = 288
        Me.lblCliente.Text = "Cliente"
        '
        'lblEndereco
        '
        Me.lblEndereco.AutoSize = True
        Me.lblEndereco.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEndereco.Location = New System.Drawing.Point(5, 130)
        Me.lblEndereco.Name = "lblEndereco"
        Me.lblEndereco.Size = New System.Drawing.Size(78, 20)
        Me.lblEndereco.TabIndex = 289
        Me.lblEndereco.Text = "Endereço"
        '
        'lblEquip
        '
        Me.lblEquip.AutoSize = True
        Me.lblEquip.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEquip.Location = New System.Drawing.Point(5, 153)
        Me.lblEquip.Name = "lblEquip"
        Me.lblEquip.Size = New System.Drawing.Size(104, 20)
        Me.lblEquip.TabIndex = 290
        Me.lblEquip.Text = "Equipamento"
        '
        'picFotoCli
        '
        Me.picFotoCli.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.picFotoCli.BackColor = System.Drawing.Color.White
        Me.picFotoCli.Image = Global.ServiceControl.My.Resources.Resources.Logo_Modelo_Nota
        Me.picFotoCli.ImageLocation = ""
        Me.picFotoCli.InitialImage = Global.ServiceControl.My.Resources.Resources.Logo_Modelo
        Me.picFotoCli.Location = New System.Drawing.Point(6, -1)
        Me.picFotoCli.Name = "picFotoCli"
        Me.picFotoCli.Size = New System.Drawing.Size(655, 103)
        Me.picFotoCli.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picFotoCli.TabIndex = 96
        Me.picFotoCli.TabStop = False
        '
        'frmPrint
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(800, 763)
        Me.Controls.Add(Me.lblEquip)
        Me.Controls.Add(Me.lblEndereco)
        Me.Controls.Add(Me.lblCliente)
        Me.Controls.Add(Me.lblData)
        Me.Controls.Add(Me.lblMsG)
        Me.Controls.Add(Me.txtEnd)
        Me.Controls.Add(Me.lblOS)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txtService)
        Me.Controls.Add(Me.txtEquipamento)
        Me.Controls.Add(Me.txtCliente)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txtTotal)
        Me.Controls.Add(Me.txtBarra02)
        Me.Controls.Add(Me.txtBarra001)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.picFotoCli)
        Me.Controls.Add(Me.txtData)
        Me.Controls.Add(Me.txtQtde01)
        Me.Controls.Add(Me.txtUnid01)
        Me.Controls.Add(Me.txtD01)
        Me.Controls.Add(Me.txtPU01)
        Me.Controls.Add(Me.txtPT01)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmPrint"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmPrint"
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents PrintForm1 As Microsoft.VisualBasic.PowerPacks.Printing.PrintForm
    Friend WithEvents txtPT01 As System.Windows.Forms.TextBox
    Friend WithEvents txtUnid01 As System.Windows.Forms.TextBox
    Friend WithEvents txtPU01 As System.Windows.Forms.TextBox
    Friend WithEvents txtD01 As System.Windows.Forms.TextBox
    Friend WithEvents txtQtde01 As System.Windows.Forms.TextBox
    Friend WithEvents lblOS As System.Windows.Forms.Label
    Friend WithEvents picFotoCli As System.Windows.Forms.PictureBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtBarra02 As System.Windows.Forms.TextBox
    Friend WithEvents txtBarra001 As System.Windows.Forms.TextBox
    Friend WithEvents txtTotal As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtCliente As System.Windows.Forms.TextBox
    Friend WithEvents txtEquipamento As System.Windows.Forms.TextBox
    Friend WithEvents txtService As System.Windows.Forms.TextBox
    Friend WithEvents txtData As System.Windows.Forms.TextBox
    Friend WithEvents txtEnd As System.Windows.Forms.TextBox
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents lblMsG As System.Windows.Forms.Label
    Friend WithEvents lblData As System.Windows.Forms.Label
    Friend WithEvents lblCliente As System.Windows.Forms.Label
    Friend WithEvents lblEndereco As System.Windows.Forms.Label
    Friend WithEvents lblEquip As System.Windows.Forms.Label
End Class
