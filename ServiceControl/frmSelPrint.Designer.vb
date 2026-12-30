<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSelPrint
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
        Me.pPrint = New System.Windows.Forms.Panel()
        Me.pPrintPreview = New System.Windows.Forms.PictureBox()
        Me.rbFull = New System.Windows.Forms.RadioButton()
        Me.pClose = New System.Windows.Forms.PictureBox()
        Me.pPrinter = New System.Windows.Forms.PictureBox()
        Me.rbSingle = New System.Windows.Forms.RadioButton()
        Me.lblOS = New System.Windows.Forms.Label()
        Me.pPrint.SuspendLayout()
        CType(Me.pPrintPreview, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pClose, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pPrinter, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pPrint
        '
        Me.pPrint.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.pPrint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pPrint.Controls.Add(Me.pPrintPreview)
        Me.pPrint.Controls.Add(Me.rbFull)
        Me.pPrint.Controls.Add(Me.pClose)
        Me.pPrint.Controls.Add(Me.pPrinter)
        Me.pPrint.Controls.Add(Me.rbSingle)
        Me.pPrint.Cursor = System.Windows.Forms.Cursors.NoMove2D
        Me.pPrint.Location = New System.Drawing.Point(11, 10)
        Me.pPrint.Margin = New System.Windows.Forms.Padding(4)
        Me.pPrint.Name = "pPrint"
        Me.pPrint.Size = New System.Drawing.Size(386, 157)
        Me.pPrint.TabIndex = 164
        '
        'pPrintPreview
        '
        Me.pPrintPreview.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pPrintPreview.Image = Global.ServiceControl.My.Resources.Resources.imprimir_os_Transp_Preview
        Me.pPrintPreview.Location = New System.Drawing.Point(137, 42)
        Me.pPrintPreview.Margin = New System.Windows.Forms.Padding(4)
        Me.pPrintPreview.Name = "pPrintPreview"
        Me.pPrintPreview.Size = New System.Drawing.Size(104, 98)
        Me.pPrintPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pPrintPreview.TabIndex = 153
        Me.pPrintPreview.TabStop = False
        '
        'rbFull
        '
        Me.rbFull.AutoSize = True
        Me.rbFull.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbFull.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbFull.Location = New System.Drawing.Point(212, 10)
        Me.rbFull.Margin = New System.Windows.Forms.Padding(4)
        Me.rbFull.Name = "rbFull"
        Me.rbFull.Size = New System.Drawing.Size(167, 24)
        Me.rbFull.TabIndex = 113
        Me.rbFull.Text = "Imprimir Completo"
        Me.rbFull.UseVisualStyleBackColor = True
        '
        'pClose
        '
        Me.pClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pClose.Image = Global.ServiceControl.My.Resources.Resources.logo_User_add_copy_2_copy_copy
        Me.pClose.Location = New System.Drawing.Point(259, 42)
        Me.pClose.Margin = New System.Windows.Forms.Padding(4)
        Me.pClose.Name = "pClose"
        Me.pClose.Size = New System.Drawing.Size(109, 103)
        Me.pClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pClose.TabIndex = 149
        Me.pClose.TabStop = False
        '
        'pPrinter
        '
        Me.pPrinter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pPrinter.Image = Global.ServiceControl.My.Resources.Resources.imprimir_os_copy_002
        Me.pPrinter.Location = New System.Drawing.Point(8, 42)
        Me.pPrinter.Margin = New System.Windows.Forms.Padding(4)
        Me.pPrinter.Name = "pPrinter"
        Me.pPrinter.Size = New System.Drawing.Size(104, 98)
        Me.pPrinter.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pPrinter.TabIndex = 144
        Me.pPrinter.TabStop = False
        '
        'rbSingle
        '
        Me.rbSingle.AutoSize = True
        Me.rbSingle.Checked = True
        Me.rbSingle.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rbSingle.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbSingle.Location = New System.Drawing.Point(8, 10)
        Me.rbSingle.Margin = New System.Windows.Forms.Padding(4)
        Me.rbSingle.Name = "rbSingle"
        Me.rbSingle.Size = New System.Drawing.Size(187, 24)
        Me.rbSingle.TabIndex = 112
        Me.rbSingle.TabStop = True
        Me.rbSingle.Text = "Imprimir Simplificado"
        Me.rbSingle.UseVisualStyleBackColor = True
        '
        'lblOS
        '
        Me.lblOS.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOS.ForeColor = System.Drawing.Color.Gray
        Me.lblOS.Location = New System.Drawing.Point(149, 188)
        Me.lblOS.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblOS.Name = "lblOS"
        Me.lblOS.Size = New System.Drawing.Size(129, 41)
        Me.lblOS.TabIndex = 165
        Me.lblOS.Text = "00000000"
        '
        'frmSelPrint
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.ClientSize = New System.Drawing.Size(406, 175)
        Me.ControlBox = False
        Me.Controls.Add(Me.lblOS)
        Me.Controls.Add(Me.pPrint)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmSelPrint"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.pPrint.ResumeLayout(False)
        Me.pPrint.PerformLayout()
        CType(Me.pPrintPreview, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pClose, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pPrinter, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

End Sub
    Friend WithEvents pPrint As System.Windows.Forms.Panel
    Friend WithEvents rbFull As System.Windows.Forms.RadioButton
    Friend WithEvents rbSingle As System.Windows.Forms.RadioButton
    Friend WithEvents pPrinter As System.Windows.Forms.PictureBox
    Friend WithEvents pClose As System.Windows.Forms.PictureBox
    Friend WithEvents pPrintPreview As System.Windows.Forms.PictureBox
    Friend WithEvents lblOS As System.Windows.Forms.Label
End Class
