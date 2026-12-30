<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPesquisaAvancada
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
        Me.btPesquisar = New System.Windows.Forms.Button()
        Me.btCancelar = New System.Windows.Forms.Button()
        Me.cmbEquiptoModelo = New System.Windows.Forms.ComboBox()
        Me.cmbEquiptoMarca = New System.Windows.Forms.ComboBox()
        Me.cmbEquipTipo = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.pClear = New System.Windows.Forms.PictureBox()
        Me.Label6 = New System.Windows.Forms.Label()
        CType(Me.pClear, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btPesquisar
        '
        Me.btPesquisar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btPesquisar.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btPesquisar.Location = New System.Drawing.Point(334, 75)
        Me.btPesquisar.Name = "btPesquisar"
        Me.btPesquisar.Size = New System.Drawing.Size(251, 60)
        Me.btPesquisar.TabIndex = 0
        Me.btPesquisar.Text = "Pesquisar"
        Me.btPesquisar.UseVisualStyleBackColor = True
        '
        'btCancelar
        '
        Me.btCancelar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btCancelar.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btCancelar.Location = New System.Drawing.Point(334, 139)
        Me.btCancelar.Name = "btCancelar"
        Me.btCancelar.Size = New System.Drawing.Size(251, 59)
        Me.btCancelar.TabIndex = 1
        Me.btCancelar.Text = "Encerrar pesquisa"
        Me.btCancelar.UseVisualStyleBackColor = True
        '
        'cmbEquiptoModelo
        '
        Me.cmbEquiptoModelo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbEquiptoModelo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbEquiptoModelo.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmbEquiptoModelo.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbEquiptoModelo.ForeColor = System.Drawing.Color.Blue
        Me.cmbEquiptoModelo.FormattingEnabled = True
        Me.cmbEquiptoModelo.Location = New System.Drawing.Point(5, 155)
        Me.cmbEquiptoModelo.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbEquiptoModelo.MaxLength = 30
        Me.cmbEquiptoModelo.Name = "cmbEquiptoModelo"
        Me.cmbEquiptoModelo.Size = New System.Drawing.Size(316, 30)
        Me.cmbEquiptoModelo.Sorted = True
        Me.cmbEquiptoModelo.TabIndex = 71
        '
        'cmbEquiptoMarca
        '
        Me.cmbEquiptoMarca.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbEquiptoMarca.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbEquiptoMarca.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmbEquiptoMarca.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbEquiptoMarca.ForeColor = System.Drawing.Color.Blue
        Me.cmbEquiptoMarca.FormattingEnabled = True
        Me.cmbEquiptoMarca.Location = New System.Drawing.Point(6, 100)
        Me.cmbEquiptoMarca.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbEquiptoMarca.MaxLength = 30
        Me.cmbEquiptoMarca.Name = "cmbEquiptoMarca"
        Me.cmbEquiptoMarca.Size = New System.Drawing.Size(316, 30)
        Me.cmbEquiptoMarca.Sorted = True
        Me.cmbEquiptoMarca.TabIndex = 70
        '
        'cmbEquipTipo
        '
        Me.cmbEquipTipo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.cmbEquipTipo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbEquipTipo.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmbEquipTipo.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbEquipTipo.ForeColor = System.Drawing.Color.Blue
        Me.cmbEquipTipo.FormattingEnabled = True
        Me.cmbEquipTipo.Location = New System.Drawing.Point(5, 45)
        Me.cmbEquipTipo.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbEquipTipo.MaxLength = 30
        Me.cmbEquipTipo.Name = "cmbEquipTipo"
        Me.cmbEquipTipo.Size = New System.Drawing.Size(319, 30)
        Me.cmbEquipTipo.Sorted = True
        Me.cmbEquipTipo.TabIndex = 69
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(195, 21)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(106, 20)
        Me.Label5.TabIndex = 68
        Me.Label5.Text = "Equipamento"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(213, 75)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(88, 20)
        Me.Label2.TabIndex = 67
        Me.Label2.Text = "Fabricante"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(228, 134)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(63, 20)
        Me.Label1.TabIndex = 66
        Me.Label1.Text = "Modelo"
        '
        'cmbStatus
        '
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmbStatus.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbStatus.ForeColor = System.Drawing.Color.Blue
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Location = New System.Drawing.Point(6, 205)
        Me.cmbStatus.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbStatus.MaxLength = 30
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(578, 30)
        Me.cmbStatus.Sorted = True
        Me.cmbStatus.TabIndex = 73
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(6, 187)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(57, 20)
        Me.Label3.TabIndex = 72
        Me.Label3.Text = "Status"
        '
        'txtSearch
        '
        Me.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.ForeColor = System.Drawing.Color.Blue
        Me.txtSearch.Location = New System.Drawing.Point(5, 262)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(421, 28)
        Me.txtSearch.TabIndex = 74
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(2, 240)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(258, 20)
        Me.Label4.TabIndex = 75
        Me.Label4.Text = "Digite um  termo para a pesquisa"
        '
        'pClear
        '
        Me.pClear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pClear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pClear.Image = Global.ServiceControl.My.Resources.Resources.limpar
        Me.pClear.Location = New System.Drawing.Point(513, 241)
        Me.pClear.Name = "pClear"
        Me.pClear.Size = New System.Drawing.Size(44, 51)
        Me.pClear.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pClear.TabIndex = 76
        Me.pClear.TabStop = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(6, 3)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(190, 24)
        Me.Label6.TabIndex = 77
        Me.Label6.Text = "Pesquisa avançada"
        '
        'frmPesquisaAvancada
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(597, 297)
        Me.ControlBox = False
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.pClear)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.cmbStatus)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.cmbEquiptoModelo)
        Me.Controls.Add(Me.cmbEquiptoMarca)
        Me.Controls.Add(Me.cmbEquipTipo)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btCancelar)
        Me.Controls.Add(Me.btPesquisar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmPesquisaAvancada"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        CType(Me.pClear, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btPesquisar As System.Windows.Forms.Button
    Friend WithEvents btCancelar As System.Windows.Forms.Button
    Friend WithEvents cmbEquiptoModelo As System.Windows.Forms.ComboBox
    Friend WithEvents cmbEquiptoMarca As System.Windows.Forms.ComboBox
    Friend WithEvents cmbEquipTipo As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbStatus As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents pClear As System.Windows.Forms.PictureBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
End Class
