<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBackupDataBase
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
        Me.btStart = New System.Windows.Forms.Button()
        Me.lblWarning = New System.Windows.Forms.Label()
        Me.lbmsg = New System.Windows.Forms.ListBox()
        Me.txtCamArqui = New System.Windows.Forms.TextBox()
        Me.txtNomeArquivo = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btOpen = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btStart
        '
        Me.btStart.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btStart.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btStart.Location = New System.Drawing.Point(17, 10)
        Me.btStart.Name = "btStart"
        Me.btStart.Size = New System.Drawing.Size(174, 45)
        Me.btStart.TabIndex = 1
        Me.btStart.Text = "Iniciar Backup"
        Me.btStart.UseVisualStyleBackColor = True
        '
        'lblWarning
        '
        Me.lblWarning.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWarning.Location = New System.Drawing.Point(211, 4)
        Me.lblWarning.Name = "lblWarning"
        Me.lblWarning.Size = New System.Drawing.Size(330, 43)
        Me.lblWarning.TabIndex = 2
        Me.lblWarning.Text = "Atenção!! Esta operação pode ser demorada."
        Me.lblWarning.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lbmsg
        '
        Me.lbmsg.BackColor = System.Drawing.Color.Black
        Me.lbmsg.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbmsg.ForeColor = System.Drawing.Color.White
        Me.lbmsg.FormattingEnabled = True
        Me.lbmsg.ItemHeight = 15
        Me.lbmsg.Location = New System.Drawing.Point(12, 61)
        Me.lbmsg.Name = "lbmsg"
        Me.lbmsg.Size = New System.Drawing.Size(525, 109)
        Me.lbmsg.TabIndex = 3
        '
        'txtCamArqui
        '
        Me.txtCamArqui.BackColor = System.Drawing.Color.Black
        Me.txtCamArqui.ForeColor = System.Drawing.Color.White
        Me.txtCamArqui.Location = New System.Drawing.Point(17, 237)
        Me.txtCamArqui.Multiline = True
        Me.txtCamArqui.Name = "txtCamArqui"
        Me.txtCamArqui.Size = New System.Drawing.Size(524, 58)
        Me.txtCamArqui.TabIndex = 4
        '
        'txtNomeArquivo
        '
        Me.txtNomeArquivo.BackColor = System.Drawing.Color.Black
        Me.txtNomeArquivo.ForeColor = System.Drawing.Color.White
        Me.txtNomeArquivo.Location = New System.Drawing.Point(17, 184)
        Me.txtNomeArquivo.Name = "txtNomeArquivo"
        Me.txtNomeArquivo.Size = New System.Drawing.Size(524, 20)
        Me.txtNomeArquivo.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(14, 168)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(88, 13)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Nome do arquivo"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(14, 217)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(101, 13)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Caminho do arquivo"
        '
        'btOpen
        '
        Me.btOpen.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btOpen.Location = New System.Drawing.Point(451, 208)
        Me.btOpen.Name = "btOpen"
        Me.btOpen.Size = New System.Drawing.Size(86, 26)
        Me.btOpen.TabIndex = 8
        Me.btOpen.Text = "..."
        Me.btOpen.UseVisualStyleBackColor = True
        '
        'frmBackupDataBase
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(553, 310)
        Me.Controls.Add(Me.btOpen)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtNomeArquivo)
        Me.Controls.Add(Me.txtCamArqui)
        Me.Controls.Add(Me.lbmsg)
        Me.Controls.Add(Me.lblWarning)
        Me.Controls.Add(Me.btStart)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmBackupDataBase"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Backup Total "
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents btStart As System.Windows.Forms.Button
    Friend WithEvents lblWarning As System.Windows.Forms.Label
    Friend WithEvents lbmsg As System.Windows.Forms.ListBox
    Friend WithEvents txtCamArqui As System.Windows.Forms.TextBox
    Friend WithEvents txtNomeArquivo As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btOpen As System.Windows.Forms.Button
End Class
