<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmInfoServicosOS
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmInfoServicosOS))
        Me.lvProduct = New System.Windows.Forms.ListView()
        Me.ImgListView = New System.Windows.Forms.ImageList(Me.components)
        Me.SuspendLayout()
        '
        'lvProduct
        '
        Me.lvProduct.AccessibleRole = System.Windows.Forms.AccessibleRole.None
        Me.lvProduct.Alignment = System.Windows.Forms.ListViewAlignment.Left
        Me.lvProduct.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lvProduct.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.lvProduct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lvProduct.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lvProduct.GridLines = True
        Me.lvProduct.Location = New System.Drawing.Point(16, 15)
        Me.lvProduct.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.lvProduct.Name = "lvProduct"
        Me.lvProduct.Size = New System.Drawing.Size(1281, 436)
        Me.lvProduct.TabIndex = 114
        Me.lvProduct.UseCompatibleStateImageBehavior = False
        Me.lvProduct.View = System.Windows.Forms.View.Details
        '
        'ImgListView
        '
        Me.ImgListView.ImageStream = CType(resources.GetObject("ImgListView.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImgListView.TransparentColor = System.Drawing.Color.Transparent
        Me.ImgListView.Images.SetKeyName(0, "alert_green.png")
        Me.ImgListView.Images.SetKeyName(1, "alert_orange.png")
        Me.ImgListView.Images.SetKeyName(2, "alert_red.png")
        Me.ImgListView.Images.SetKeyName(3, "grey_dot_legend.png")
        Me.ImgListView.Images.SetKeyName(4, "Certo.bmp")
        Me.ImgListView.Images.SetKeyName(5, "warning.png")
        '
        'frmInfoServicosOS
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1313, 466)
        Me.Controls.Add(Me.lvProduct)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmInfoServicosOS"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents lvProduct As System.Windows.Forms.ListView
    Friend WithEvents ImgListView As System.Windows.Forms.ImageList
End Class
