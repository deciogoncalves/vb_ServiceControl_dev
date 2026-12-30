<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPrintCli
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
        Me.pPrintPreview.Location = New System.Drawing.Point(215, 21)
        Me.pPrintPreview.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pPrintPreview.Name = "pPrintPreview"
        Me.pPrintPreview.Size = New System.Drawing.Size(104, 98)
        Me.pPrintPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pPrintPreview.TabIndex = 155
        Me.pPrintPreview.TabStop = False
        '
        'pPrinter
        '
        Me.pPrinter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pPrinter.Image = Global.ServiceControl.My.Resources.Resources.imprimir_os_copy_002
        Me.pPrinter.Location = New System.Drawing.Point(373, 16)
        Me.pPrinter.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pPrinter.Name = "pPrinter"
        Me.pPrinter.Size = New System.Drawing.Size(104, 98)
        Me.pPrinter.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pPrinter.TabIndex = 153
        Me.pPrinter.TabStop = False
        '
        'pClose
        '
        Me.pClose.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pClose.Image = Global.ServiceControl.My.Resources.Resources.logo_User_add_copy_2_copy_copy
        Me.pClose.Location = New System.Drawing.Point(51, 16)
        Me.pClose.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pClose.Name = "pClose"
        Me.pClose.Size = New System.Drawing.Size(109, 103)
        Me.pClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pClose.TabIndex = 154
        Me.pClose.TabStop = False
        '
        'frmPrintCli
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.ClientSize = New System.Drawing.Size(516, 134)
        Me.ControlBox = False
        Me.Controls.Add(Me.pPrintPreview)
        Me.Controls.Add(Me.pPrinter)
        Me.Controls.Add(Me.pClose)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "frmPrintCli"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmPrintCli"
        CType(Me.pPrintPreview, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pPrinter, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pClose, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pPrintPreview As System.Windows.Forms.PictureBox
    Friend WithEvents pPrinter As System.Windows.Forms.PictureBox
    Friend WithEvents pClose As System.Windows.Forms.PictureBox
End Class
