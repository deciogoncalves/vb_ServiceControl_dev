<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmGerenciarTarefas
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DataGridView_OS = New System.Windows.Forms.DataGridView()
        Me.DataGridView_Tecnicos = New System.Windows.Forms.DataGridView()
        Me.DataGridView_Lista_Tarefas = New System.Windows.Forms.DataGridView()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtOS = New System.Windows.Forms.TextBox()
        Me.txtUser = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.rbOSAll = New System.Windows.Forms.RadioButton()
        Me.rbOSSingle = New System.Windows.Forms.RadioButton()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.btExcluir = New System.Windows.Forms.Button()
        Me.pPrinter = New System.Windows.Forms.PictureBox()
        Me.pSave = New System.Windows.Forms.PictureBox()
        CType(Me.DataGridView_OS, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView_Tecnicos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView_Lista_Tarefas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.pPrinter, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pSave, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 63)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(116, 24)
        Me.Label1.TabIndex = 48
        Me.Label1.Text = "OS Abertas"
        '
        'DataGridView_OS
        '
        Me.DataGridView_OS.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView_OS.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.DataGridView_OS.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.DataGridView_OS.BackgroundColor = System.Drawing.Color.LightSteelBlue
        Me.DataGridView_OS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView_OS.Location = New System.Drawing.Point(7, 5)
        Me.DataGridView_OS.Margin = New System.Windows.Forms.Padding(4)
        Me.DataGridView_OS.MultiSelect = False
        Me.DataGridView_OS.Name = "DataGridView_OS"
        Me.DataGridView_OS.Size = New System.Drawing.Size(950, 213)
        Me.DataGridView_OS.TabIndex = 132
        '
        'DataGridView_Tecnicos
        '
        Me.DataGridView_Tecnicos.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.DataGridView_Tecnicos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.DataGridView_Tecnicos.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.DataGridView_Tecnicos.BackgroundColor = System.Drawing.Color.LightSteelBlue
        Me.DataGridView_Tecnicos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView_Tecnicos.Location = New System.Drawing.Point(6, 4)
        Me.DataGridView_Tecnicos.Margin = New System.Windows.Forms.Padding(4)
        Me.DataGridView_Tecnicos.MultiSelect = False
        Me.DataGridView_Tecnicos.Name = "DataGridView_Tecnicos"
        Me.DataGridView_Tecnicos.Size = New System.Drawing.Size(326, 260)
        Me.DataGridView_Tecnicos.TabIndex = 138
        '
        'DataGridView_Lista_Tarefas
        '
        Me.DataGridView_Lista_Tarefas.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView_Lista_Tarefas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.DataGridView_Lista_Tarefas.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.DataGridView_Lista_Tarefas.BackgroundColor = System.Drawing.Color.LightSteelBlue
        Me.DataGridView_Lista_Tarefas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView_Lista_Tarefas.Location = New System.Drawing.Point(6, 8)
        Me.DataGridView_Lista_Tarefas.Margin = New System.Windows.Forms.Padding(4)
        Me.DataGridView_Lista_Tarefas.MultiSelect = False
        Me.DataGridView_Lista_Tarefas.Name = "DataGridView_Lista_Tarefas"
        Me.DataGridView_Lista_Tarefas.Size = New System.Drawing.Size(608, 256)
        Me.DataGridView_Lista_Tarefas.TabIndex = 139
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 319)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(77, 18)
        Me.Label2.TabIndex = 140
        Me.Label2.Text = "Técnicos"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(349, 317)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(115, 18)
        Me.Label3.TabIndex = 141
        Me.Label3.Text = "Tarefas atuais"
        '
        'txtOS
        '
        Me.txtOS.Enabled = False
        Me.txtOS.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtOS.Location = New System.Drawing.Point(229, 12)
        Me.txtOS.Name = "txtOS"
        Me.txtOS.Size = New System.Drawing.Size(222, 29)
        Me.txtOS.TabIndex = 142
        Me.txtOS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtUser
        '
        Me.txtUser.Enabled = False
        Me.txtUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUser.Location = New System.Drawing.Point(229, 50)
        Me.txtUser.Name = "txtUser"
        Me.txtUser.Size = New System.Drawing.Size(222, 29)
        Me.txtUser.TabIndex = 145
        Me.txtUser.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(182, 54)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(41, 20)
        Me.Label4.TabIndex = 146
        Me.Label4.Text = "para"
        '
        'Panel3
        '
        Me.Panel3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel3.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.DataGridView_Lista_Tarefas)
        Me.Panel3.Location = New System.Drawing.Point(350, 338)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(623, 270)
        Me.Panel3.TabIndex = 147
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.DataGridView_Tecnicos)
        Me.Panel1.Location = New System.Drawing.Point(7, 338)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(337, 270)
        Me.Panel1.TabIndex = 148
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.DataGridView_OS)
        Me.Panel2.Location = New System.Drawing.Point(7, 90)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(966, 224)
        Me.Panel2.TabIndex = 149
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(124, 18)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(99, 20)
        Me.Label5.TabIndex = 150
        Me.Label5.Text = "Atribuir a OS"
        '
        'rbOSAll
        '
        Me.rbOSAll.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rbOSAll.AutoSize = True
        Me.rbOSAll.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbOSAll.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbOSAll.ForeColor = System.Drawing.Color.Navy
        Me.rbOSAll.Location = New System.Drawing.Point(484, 58)
        Me.rbOSAll.Name = "rbOSAll"
        Me.rbOSAll.Size = New System.Drawing.Size(201, 20)
        Me.rbOSAll.TabIndex = 152
        Me.rbOSAll.Text = "Todas OS abertas\Execução"
        Me.rbOSAll.UseVisualStyleBackColor = True
        '
        'rbOSSingle
        '
        Me.rbOSSingle.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.rbOSSingle.AutoSize = True
        Me.rbOSSingle.Checked = True
        Me.rbOSSingle.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbOSSingle.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbOSSingle.ForeColor = System.Drawing.Color.Navy
        Me.rbOSSingle.Location = New System.Drawing.Point(484, 32)
        Me.rbOSSingle.Name = "rbOSSingle"
        Me.rbOSSingle.Size = New System.Drawing.Size(136, 20)
        Me.rbOSSingle.TabIndex = 151
        Me.rbOSSingle.TabStop = True
        Me.rbOSSingle.Text = "OS sem atribuição"
        Me.rbOSSingle.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(480, 9)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(53, 16)
        Me.Label6.TabIndex = 153
        Me.Label6.Text = "Mostrar"
        '
        'btExcluir
        '
        Me.btExcluir.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btExcluir.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btExcluir.ForeColor = System.Drawing.Color.Red
        Me.btExcluir.Location = New System.Drawing.Point(844, 305)
        Me.btExcluir.Name = "btExcluir"
        Me.btExcluir.Size = New System.Drawing.Size(121, 47)
        Me.btExcluir.TabIndex = 154
        Me.btExcluir.Text = "EXCLUIR OS"
        Me.btExcluir.UseVisualStyleBackColor = True
        Me.btExcluir.Visible = False
        '
        'pPrinter
        '
        Me.pPrinter.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pPrinter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pPrinter.Image = Global.ServiceControl.My.Resources.Resources.imprimir_os_copy_002
        Me.pPrinter.Location = New System.Drawing.Point(796, 12)
        Me.pPrinter.Name = "pPrinter"
        Me.pPrinter.Size = New System.Drawing.Size(82, 67)
        Me.pPrinter.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pPrinter.TabIndex = 155
        Me.pPrinter.TabStop = False
        Me.pPrinter.Visible = False
        '
        'pSave
        '
        Me.pSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pSave.Image = Global.ServiceControl.My.Resources.Resources.logo_Save_copy_copy
        Me.pSave.Location = New System.Drawing.Point(898, 3)
        Me.pSave.Name = "pSave"
        Me.pSave.Size = New System.Drawing.Size(67, 78)
        Me.pSave.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pSave.TabIndex = 156
        Me.pSave.TabStop = False
        '
        'frmGerenciarTarefas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(979, 664)
        Me.Controls.Add(Me.pSave)
        Me.Controls.Add(Me.pPrinter)
        Me.Controls.Add(Me.btExcluir)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.rbOSAll)
        Me.Controls.Add(Me.rbOSSingle)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtUser)
        Me.Controls.Add(Me.txtOS)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmGerenciarTarefas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.DataGridView_OS, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView_Tecnicos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView_Lista_Tarefas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.pPrinter, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pSave, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents DataGridView_OS As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridView_Tecnicos As System.Windows.Forms.DataGridView
    Friend WithEvents DataGridView_Lista_Tarefas As System.Windows.Forms.DataGridView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtOS As System.Windows.Forms.TextBox
    Friend WithEvents txtUser As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents rbOSAll As System.Windows.Forms.RadioButton
    Friend WithEvents rbOSSingle As System.Windows.Forms.RadioButton
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents btExcluir As System.Windows.Forms.Button
    Friend WithEvents pPrinter As System.Windows.Forms.PictureBox
    Friend WithEvents pSave As System.Windows.Forms.PictureBox
End Class
