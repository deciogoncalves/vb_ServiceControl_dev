<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLocalizaFonecedor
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
        Me.lblCodInt = New System.Windows.Forms.Label()
        Me.lblTelefone1 = New System.Windows.Forms.Label()
        Me.lblEndereço = New System.Windows.Forms.Label()
        Me.lblNome = New System.Windows.Forms.Label()
        Me.btOk = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.btLocaliza = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtLocalizaFornecedor = New System.Windows.Forms.TextBox()
        Me.dtViewContato = New System.Windows.Forms.DataGridView()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtViewContato, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblCodInt
        '
        Me.lblCodInt.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCodInt.BackColor = System.Drawing.Color.Silver
        Me.lblCodInt.Font = New System.Drawing.Font("Courier New", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCodInt.Location = New System.Drawing.Point(536, 14)
        Me.lblCodInt.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblCodInt.Name = "lblCodInt"
        Me.lblCodInt.Size = New System.Drawing.Size(727, 27)
        Me.lblCodInt.TabIndex = 136
        Me.lblCodInt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTelefone1
        '
        Me.lblTelefone1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTelefone1.BackColor = System.Drawing.Color.Silver
        Me.lblTelefone1.Font = New System.Drawing.Font("Courier New", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTelefone1.Location = New System.Drawing.Point(536, 117)
        Me.lblTelefone1.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblTelefone1.Name = "lblTelefone1"
        Me.lblTelefone1.Size = New System.Drawing.Size(727, 27)
        Me.lblTelefone1.TabIndex = 135
        '
        'lblEndereço
        '
        Me.lblEndereço.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblEndereço.BackColor = System.Drawing.Color.Silver
        Me.lblEndereço.Font = New System.Drawing.Font("Courier New", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEndereço.Location = New System.Drawing.Point(536, 84)
        Me.lblEndereço.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblEndereço.Name = "lblEndereço"
        Me.lblEndereço.Size = New System.Drawing.Size(727, 27)
        Me.lblEndereço.TabIndex = 134
        Me.lblEndereço.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblNome
        '
        Me.lblNome.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblNome.BackColor = System.Drawing.Color.Silver
        Me.lblNome.Font = New System.Drawing.Font("Courier New", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNome.Location = New System.Drawing.Point(536, 50)
        Me.lblNome.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblNome.Name = "lblNome"
        Me.lblNome.Size = New System.Drawing.Size(727, 27)
        Me.lblNome.TabIndex = 133
        '
        'btOk
        '
        Me.btOk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btOk.Location = New System.Drawing.Point(275, 94)
        Me.btOk.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.btOk.Name = "btOk"
        Me.btOk.Size = New System.Drawing.Size(245, 48)
        Me.btOk.TabIndex = 132
        Me.btOk.Text = "Ok"
        Me.btOk.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(13, 156)
        Me.DataGridView1.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.DataGridView1.MultiSelect = False
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(1245, 341)
        Me.DataGridView1.TabIndex = 131
        '
        'btLocaliza
        '
        Me.btLocaliza.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btLocaliza.Location = New System.Drawing.Point(15, 95)
        Me.btLocaliza.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.btLocaliza.Name = "btLocaliza"
        Me.btLocaliza.Size = New System.Drawing.Size(245, 47)
        Me.btLocaliza.TabIndex = 130
        Me.btLocaliza.Text = "Localizar"
        Me.btLocaliza.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(9, 7)
        Me.Label1.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(261, 29)
        Me.Label1.TabIndex = 128
        Me.Label1.Text = "Localizar Fornecedor"
        '
        'txtLocalizaFornecedor
        '
        Me.txtLocalizaFornecedor.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLocalizaFornecedor.ForeColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtLocalizaFornecedor.Location = New System.Drawing.Point(15, 53)
        Me.txtLocalizaFornecedor.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.txtLocalizaFornecedor.MaxLength = 50
        Me.txtLocalizaFornecedor.Name = "txtLocalizaFornecedor"
        Me.txtLocalizaFornecedor.Size = New System.Drawing.Size(504, 30)
        Me.txtLocalizaFornecedor.TabIndex = 127
        Me.txtLocalizaFornecedor.Text = "Digite nome fornecedor, código ou CNPJ"
        '
        'dtViewContato
        '
        Me.dtViewContato.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dtViewContato.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dtViewContato.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dtViewContato.Location = New System.Drawing.Point(15, 507)
        Me.dtViewContato.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.dtViewContato.MultiSelect = False
        Me.dtViewContato.Name = "dtViewContato"
        Me.dtViewContato.Size = New System.Drawing.Size(1245, 87)
        Me.dtViewContato.TabIndex = 137
        '
        'frmLocalizaFonecedor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1276, 625)
        Me.Controls.Add(Me.dtViewContato)
        Me.Controls.Add(Me.lblCodInt)
        Me.Controls.Add(Me.lblTelefone1)
        Me.Controls.Add(Me.lblEndereço)
        Me.Controls.Add(Me.lblNome)
        Me.Controls.Add(Me.btOk)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.btLocaliza)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtLocalizaFornecedor)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.MinimizeBox = False
        Me.Name = "frmLocalizaFonecedor"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmLocalizaFonecedor"
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtViewContato, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblCodInt As System.Windows.Forms.Label
    Friend WithEvents lblTelefone1 As System.Windows.Forms.Label
    Friend WithEvents lblEndereço As System.Windows.Forms.Label
    Friend WithEvents lblNome As System.Windows.Forms.Label
    Friend WithEvents btOk As System.Windows.Forms.Button
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents btLocaliza As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtLocalizaFornecedor As System.Windows.Forms.TextBox
    Friend WithEvents dtViewContato As System.Windows.Forms.DataGridView
End Class
