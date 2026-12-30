<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmImprimeEtiquetaOS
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
        Me.btViewPDF = New System.Windows.Forms.Button()
        Me.btPrint = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btViewPDF
        '
        Me.btViewPDF.Location = New System.Drawing.Point(42, 25)
        Me.btViewPDF.Name = "btViewPDF"
        Me.btViewPDF.Size = New System.Drawing.Size(147, 42)
        Me.btViewPDF.TabIndex = 0
        Me.btViewPDF.Text = "Preview"
        Me.btViewPDF.UseVisualStyleBackColor = True
        '
        'btPrint
        '
        Me.btPrint.BackColor = System.Drawing.Color.Gainsboro
        Me.btPrint.Font = New System.Drawing.Font("Courier New", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btPrint.Location = New System.Drawing.Point(216, 25)
        Me.btPrint.Name = "btPrint"
        Me.btPrint.Size = New System.Drawing.Size(147, 42)
        Me.btPrint.TabIndex = 2
        Me.btPrint.Text = "Imprime Lista OS"
        Me.btPrint.UseVisualStyleBackColor = False
        '
        'frmImprimeEtiquetaOS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(413, 95)
        Me.Controls.Add(Me.btPrint)
        Me.Controls.Add(Me.btViewPDF)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "frmImprimeEtiquetaOS"
        Me.Text = "Report DLL (Sample) IMmprime Lista de OS"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btViewPDF As System.Windows.Forms.Button
    Friend WithEvents btPrint As System.Windows.Forms.Button
End Class
