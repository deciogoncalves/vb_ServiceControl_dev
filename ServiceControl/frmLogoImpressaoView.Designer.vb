<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogoImpressaoView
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
        Me.picFotoCli = New System.Windows.Forms.PictureBox()
        Me.lblRes = New System.Windows.Forms.Label()
        Me.lblResIdeal = New System.Windows.Forms.Label()
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picFotoCli
        '
        Me.picFotoCli.BackColor = System.Drawing.Color.White
        Me.picFotoCli.ImageLocation = ""
        Me.picFotoCli.InitialImage = Global.ServiceControl.My.Resources.Resources.Logo_Modelo
        Me.picFotoCli.Location = New System.Drawing.Point(12, 12)
        Me.picFotoCli.Name = "picFotoCli"
        Me.picFotoCli.Size = New System.Drawing.Size(839, 133)
        Me.picFotoCli.TabIndex = 97
        Me.picFotoCli.TabStop = False
        '
        'lblRes
        '
        Me.lblRes.AutoSize = True
        Me.lblRes.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRes.Location = New System.Drawing.Point(25, 148)
        Me.lblRes.Name = "lblRes"
        Me.lblRes.Size = New System.Drawing.Size(25, 24)
        Me.lblRes.TabIndex = 98
        Me.lblRes.Text = "..."
        '
        'lblResIdeal
        '
        Me.lblResIdeal.AutoSize = True
        Me.lblResIdeal.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblResIdeal.ForeColor = System.Drawing.Color.Red
        Me.lblResIdeal.Location = New System.Drawing.Point(149, 177)
        Me.lblResIdeal.Name = "lblResIdeal"
        Me.lblResIdeal.Size = New System.Drawing.Size(0, 18)
        Me.lblResIdeal.TabIndex = 99
        '
        'frmLogoImpressaoView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.BackColor = System.Drawing.Color.SkyBlue
        Me.ClientSize = New System.Drawing.Size(860, 201)
        Me.Controls.Add(Me.lblResIdeal)
        Me.Controls.Add(Me.lblRes)
        Me.Controls.Add(Me.picFotoCli)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmLogoImpressaoView"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmLogoImpressaoView"
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents picFotoCli As System.Windows.Forms.PictureBox
    Friend WithEvents lblRes As System.Windows.Forms.Label
    Friend WithEvents lblResIdeal As System.Windows.Forms.Label
End Class
