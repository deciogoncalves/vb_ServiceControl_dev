<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPrintEstoque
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
        Me.pPrintPreview = New System.Windows.Forms.PictureBox()
        Me.pPrinter = New System.Windows.Forms.PictureBox()
        Me.pClose = New System.Windows.Forms.PictureBox()
        CType(Me.pPrintPreview, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pPrinter, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pClose, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pPrintPreview
        '
        Me.pPrintPreview.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pPrintPreview.Image = Global.ServiceControl.My.Resources.Resources.imprimir_os_Transp_Preview
        Me.pPrintPreview.Location = New System.Drawing.Point(129, 12)
        Me.pPrintPreview.Name = "pPrintPreview"
        Me.pPrintPreview.Size = New System.Drawing.Size(78, 80)
        Me.pPrintPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pPrintPreview.TabIndex = 155
        Me.pPrintPreview.TabStop = False
        '
        'pPrinter
        '
        Me.pPrinter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pPrinter.Image = Global.ServiceControl.My.Resources.Resources.imprimir_os_copy_002
        Me.pPrinter.Location = New System.Drawing.Point(334, 16)
        Me.pPrinter.Name = "pPrinter"
        Me.pPrinter.Size = New System.Drawing.Size(78, 80)
        Me.pPrinter.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pPrinter.TabIndex = 153
        Me.pPrinter.TabStop = False
        Me.pPrinter.Visible = False
        '
        'pClose
        '
        Me.pClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pClose.Image = Global.ServiceControl.My.Resources.Resources.logo_User_add_copy_2_copy_copy
        Me.pClose.Location = New System.Drawing.Point(22, 12)
        Me.pClose.Name = "pClose"
        Me.pClose.Size = New System.Drawing.Size(82, 84)
        Me.pClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pClose.TabIndex = 154
        Me.pClose.TabStop = False
        '
        'frmPrintEstoque
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(225, 104)
        Me.ControlBox = False
        Me.Controls.Add(Me.pPrintPreview)
        Me.Controls.Add(Me.pPrinter)
        Me.Controls.Add(Me.pClose)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmPrintEstoque"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "frmImpEstoque"
        CType(Me.pPrintPreview, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pPrinter, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pClose, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pPrintPreview As System.Windows.Forms.PictureBox
    Friend WithEvents pPrinter As System.Windows.Forms.PictureBox
    Friend WithEvents pClose As System.Windows.Forms.PictureBox
End Class
