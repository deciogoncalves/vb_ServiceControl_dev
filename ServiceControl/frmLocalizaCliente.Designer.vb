<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLocalizaCliente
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
        Me.btLocaliza = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtCliNome = New System.Windows.Forms.TextBox()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.btOk = New System.Windows.Forms.Button()
        Me.lblNome = New System.Windows.Forms.Label()
        Me.lblEndereço = New System.Windows.Forms.Label()
        Me.lblTelefone1 = New System.Windows.Forms.Label()
        Me.lblCodInt = New System.Windows.Forms.Label()
        Me.picFotoCli = New System.Windows.Forms.PictureBox()
        Me.lblInfo = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblTelefone2 = New System.Windows.Forms.Label()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btLocaliza
        '
        Me.btLocaliza.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btLocaliza.Location = New System.Drawing.Point(122, 67)
        Me.btLocaliza.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.btLocaliza.Name = "btLocaliza"
        Me.btLocaliza.Size = New System.Drawing.Size(122, 69)
        Me.btLocaliza.TabIndex = 119
        Me.btLocaliza.Text = "Localizar"
        Me.btLocaliza.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(119, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(60, 18)
        Me.Label1.TabIndex = 115
        Me.Label1.Text = "Cliente"
        '
        'txtCliNome
        '
        Me.txtCliNome.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCliNome.ForeColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtCliNome.Location = New System.Drawing.Point(121, 27)
        Me.txtCliNome.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.txtCliNome.MaxLength = 50
        Me.txtCliNome.Name = "txtCliNome"
        Me.txtCliNome.Size = New System.Drawing.Size(250, 30)
        Me.txtCliNome.TabIndex = 114
        Me.txtCliNome.Text = "ex: nome, código cliente, telefone"
        '
        'DataGridView1
        '
        Me.DataGridView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.DataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(12, 151)
        Me.DataGridView1.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.DataGridView1.MultiSelect = False
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(996, 371)
        Me.DataGridView1.TabIndex = 120
        '
        'btOk
        '
        Me.btOk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btOk.Location = New System.Drawing.Point(250, 67)
        Me.btOk.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.btOk.Name = "btOk"
        Me.btOk.Size = New System.Drawing.Size(122, 69)
        Me.btOk.TabIndex = 121
        Me.btOk.Text = "Confirmar"
        Me.btOk.UseVisualStyleBackColor = True
        '
        'lblNome
        '
        Me.lblNome.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNome.BackColor = System.Drawing.Color.White
        Me.lblNome.Font = New System.Drawing.Font("Arial", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNome.Location = New System.Drawing.Point(492, 33)
        Me.lblNome.Name = "lblNome"
        Me.lblNome.Size = New System.Drawing.Size(516, 21)
        Me.lblNome.TabIndex = 122
        '
        'lblEndereço
        '
        Me.lblEndereço.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblEndereço.BackColor = System.Drawing.Color.White
        Me.lblEndereço.Font = New System.Drawing.Font("Arial", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEndereço.Location = New System.Drawing.Point(493, 60)
        Me.lblEndereço.Name = "lblEndereço"
        Me.lblEndereço.Size = New System.Drawing.Size(515, 22)
        Me.lblEndereço.TabIndex = 123
        '
        'lblTelefone1
        '
        Me.lblTelefone1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTelefone1.BackColor = System.Drawing.Color.White
        Me.lblTelefone1.Font = New System.Drawing.Font("Arial", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTelefone1.Location = New System.Drawing.Point(492, 87)
        Me.lblTelefone1.Name = "lblTelefone1"
        Me.lblTelefone1.Size = New System.Drawing.Size(516, 22)
        Me.lblTelefone1.TabIndex = 124
        '
        'lblCodInt
        '
        Me.lblCodInt.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCodInt.BackColor = System.Drawing.Color.White
        Me.lblCodInt.Font = New System.Drawing.Font("Arial", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCodInt.Location = New System.Drawing.Point(493, 5)
        Me.lblCodInt.Name = "lblCodInt"
        Me.lblCodInt.Size = New System.Drawing.Size(515, 22)
        Me.lblCodInt.TabIndex = 126
        '
        'picFotoCli
        '
        Me.picFotoCli.BackColor = System.Drawing.Color.White
        Me.picFotoCli.Image = Global.ServiceControl.My.Resources.Resources.ponto_de_interrogacao_318_52837
        Me.picFotoCli.ImageLocation = ""
        Me.picFotoCli.InitialImage = Global.ServiceControl.My.Resources.Resources.UserWoman
        Me.picFotoCli.Location = New System.Drawing.Point(12, 27)
        Me.picFotoCli.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.picFotoCli.Name = "picFotoCli"
        Me.picFotoCli.Size = New System.Drawing.Size(100, 103)
        Me.picFotoCli.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picFotoCli.TabIndex = 118
        Me.picFotoCli.TabStop = False
        '
        'lblInfo
        '
        Me.lblInfo.Font = New System.Drawing.Font("Arial", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblInfo.Location = New System.Drawing.Point(55, 189)
        Me.lblInfo.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.lblInfo.Name = "lblInfo"
        Me.lblInfo.Size = New System.Drawing.Size(508, 85)
        Me.lblInfo.TabIndex = 127
        Me.lblInfo.Text = "Digite o nome ou uma parte do nome que deseja encontrar. Após clique em [LOCALIZA" & _
    "R]. Se o nome for encontrado,  clique em [Cliente Nome] correspondente e após cl" & _
    "ique em [OK]"
        Me.lblInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.White
        Me.Label2.Font = New System.Drawing.Font("Arial", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(378, 5)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(108, 22)
        Me.Label2.TabIndex = 128
        Me.Label2.Text = "Cod Interno"
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.White
        Me.Label3.Font = New System.Drawing.Font("Arial", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(378, 33)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(108, 21)
        Me.Label3.TabIndex = 129
        Me.Label3.Text = "Nome"
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.White
        Me.Label4.Font = New System.Drawing.Font("Arial", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(378, 60)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(108, 21)
        Me.Label4.TabIndex = 130
        Me.Label4.Text = "Endereço"
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.White
        Me.Label5.Font = New System.Drawing.Font("Arial", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(377, 87)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(108, 22)
        Me.Label5.TabIndex = 131
        Me.Label5.Text = "Telefone 1"
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.Color.White
        Me.Label6.Font = New System.Drawing.Font("Arial", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(377, 114)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(108, 22)
        Me.Label6.TabIndex = 133
        Me.Label6.Text = "Telefone 2"
        '
        'lblTelefone2
        '
        Me.lblTelefone2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTelefone2.BackColor = System.Drawing.Color.White
        Me.lblTelefone2.Font = New System.Drawing.Font("Arial", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTelefone2.Location = New System.Drawing.Point(493, 114)
        Me.lblTelefone2.Name = "lblTelefone2"
        Me.lblTelefone2.Size = New System.Drawing.Size(515, 22)
        Me.lblTelefone2.TabIndex = 132
        '
        'frmLocalizaCliente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 22.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1020, 536)
        Me.Controls.Add(Me.lblInfo)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.lblTelefone2)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblCodInt)
        Me.Controls.Add(Me.lblTelefone1)
        Me.Controls.Add(Me.lblEndereço)
        Me.Controls.Add(Me.lblNome)
        Me.Controls.Add(Me.btOk)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.btLocaliza)
        Me.Controls.Add(Me.picFotoCli)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtCliNome)
        Me.Font = New System.Drawing.Font("Arial Narrow", 10.2!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(3, 5, 3, 5)
        Me.MinimizeBox = False
        Me.Name = "frmLocalizaCliente"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btLocaliza As System.Windows.Forms.Button
    Friend WithEvents picFotoCli As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtCliNome As System.Windows.Forms.TextBox
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents btOk As System.Windows.Forms.Button
    Friend WithEvents lblNome As System.Windows.Forms.Label
    Friend WithEvents lblEndereço As System.Windows.Forms.Label
    Friend WithEvents lblTelefone1 As System.Windows.Forms.Label
    Friend WithEvents lblCodInt As System.Windows.Forms.Label
    Friend WithEvents lblInfo As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents lblTelefone2 As System.Windows.Forms.Label
End Class
