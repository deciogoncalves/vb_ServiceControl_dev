<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmControleEstoqueView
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmControleEstoqueView))
        Me.pnConsultaOS = New System.Windows.Forms.Panel()
        Me.lvProduct = New System.Windows.Forms.ListView()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.cmbCategoria = New System.Windows.Forms.ComboBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.lblTituloForm = New System.Windows.Forms.Label()
        Me.picFotoPro = New System.Windows.Forms.PictureBox()
        Me.pPrinter = New System.Windows.Forms.PictureBox()
        Me.pClean = New System.Windows.Forms.PictureBox()
        Me.pSearch = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.picFotoCli = New System.Windows.Forms.PictureBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.pnConsultaOS.SuspendLayout()
        CType(Me.picFotoPro, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pPrinter, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pClean, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pSearch, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnConsultaOS
        '
        Me.pnConsultaOS.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pnConsultaOS.BackColor = System.Drawing.Color.White
        Me.pnConsultaOS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnConsultaOS.Controls.Add(Me.lvProduct)
        Me.pnConsultaOS.Location = New System.Drawing.Point(7, 239)
        Me.pnConsultaOS.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnConsultaOS.Name = "pnConsultaOS"
        Me.pnConsultaOS.Size = New System.Drawing.Size(1507, 289)
        Me.pnConsultaOS.TabIndex = 48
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
        Me.lvProduct.LargeImageList = Me.ImageList1
        Me.lvProduct.Location = New System.Drawing.Point(9, 11)
        Me.lvProduct.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.lvProduct.Name = "lvProduct"
        Me.lvProduct.Size = New System.Drawing.Size(1485, 254)
        Me.lvProduct.SmallImageList = Me.ImageList1
        Me.lvProduct.StateImageList = Me.ImageList1
        Me.lvProduct.TabIndex = 113
        Me.lvProduct.UseCompatibleStateImageBehavior = False
        Me.lvProduct.View = System.Windows.Forms.View.Details
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "alert_green.png")
        Me.ImageList1.Images.SetKeyName(1, "alert_orange.png")
        Me.ImageList1.Images.SetKeyName(2, "alert_red.png")
        '
        'cmbCategoria
        '
        Me.cmbCategoria.BackColor = System.Drawing.Color.White
        Me.cmbCategoria.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbCategoria.FormattingEnabled = True
        Me.cmbCategoria.Location = New System.Drawing.Point(12, 52)
        Me.cmbCategoria.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.cmbCategoria.Name = "cmbCategoria"
        Me.cmbCategoria.Size = New System.Drawing.Size(284, 28)
        Me.cmbCategoria.TabIndex = 163
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Enabled = False
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.DimGray
        Me.Label8.Location = New System.Drawing.Point(9, 33)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(81, 20)
        Me.Label8.TabIndex = 162
        Me.Label8.Text = "Categoria"
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(983, 9)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(277, 17)
        Me.Label1.TabIndex = 118
        Me.Label1.Text = "Imprimir Lista de Faltantes e estoque baixo"
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSearch.Location = New System.Drawing.Point(11, 4)
        Me.txtSearch.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(283, 30)
        Me.txtSearch.TabIndex = 0
        '
        'lblTituloForm
        '
        Me.lblTituloForm.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTituloForm.AutoSize = True
        Me.lblTituloForm.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloForm.Location = New System.Drawing.Point(492, 46)
        Me.lblTituloForm.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTituloForm.Name = "lblTituloForm"
        Me.lblTituloForm.Size = New System.Drawing.Size(457, 36)
        Me.lblTituloForm.TabIndex = 83
        Me.lblTituloForm.Text = "Controle de estoque - Consulta"
        '
        'picFotoPro
        '
        Me.picFotoPro.BackColor = System.Drawing.Color.White
        Me.picFotoPro.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picFotoPro.Image = Global.ServiceControl.My.Resources.Resources.ponto_de_interrogacao_318_52837
        Me.picFotoPro.ImageLocation = ""
        Me.picFotoPro.InitialImage = Global.ServiceControl.My.Resources.Resources.UserWoman
        Me.picFotoPro.Location = New System.Drawing.Point(7, 5)
        Me.picFotoPro.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.picFotoPro.Name = "picFotoPro"
        Me.picFotoPro.Size = New System.Drawing.Size(235, 239)
        Me.picFotoPro.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picFotoPro.TabIndex = 85
        Me.picFotoPro.TabStop = False
        Me.picFotoPro.Tag = "Clique aqui para inserir uma foto"
        '
        'pPrinter
        '
        Me.pPrinter.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pPrinter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pPrinter.Image = Global.ServiceControl.My.Resources.Resources.imprimir_os2
        Me.pPrinter.Location = New System.Drawing.Point(1079, 32)
        Me.pPrinter.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pPrinter.Name = "pPrinter"
        Me.pPrinter.Size = New System.Drawing.Size(113, 48)
        Me.pPrinter.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pPrinter.TabIndex = 117
        Me.pPrinter.TabStop = False
        '
        'pClean
        '
        Me.pClean.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pClean.Image = Global.ServiceControl.My.Resources.Resources.logo_e_sic_pequeno_copy_copy_copy_copy_copy
        Me.pClean.Location = New System.Drawing.Point(391, 6)
        Me.pClean.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pClean.Name = "pClean"
        Me.pClean.Size = New System.Drawing.Size(80, 66)
        Me.pClean.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pClean.TabIndex = 116
        Me.pClean.TabStop = False
        '
        'pSearch
        '
        Me.pSearch.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pSearch.Image = Global.ServiceControl.My.Resources.Resources.logo_lupa1
        Me.pSearch.Location = New System.Drawing.Point(303, 6)
        Me.pSearch.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pSearch.Name = "pSearch"
        Me.pSearch.Size = New System.Drawing.Size(80, 66)
        Me.pSearch.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pSearch.TabIndex = 115
        Me.pSearch.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(250, 2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(56, 54)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 116
        Me.PictureBox1.TabStop = False
        '
        'picFotoCli
        '
        Me.picFotoCli.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.picFotoCli.BackColor = System.Drawing.Color.White
        Me.picFotoCli.ImageLocation = ""
        Me.picFotoCli.InitialImage = Global.ServiceControl.My.Resources.Resources.UserWoman
        Me.picFotoCli.Location = New System.Drawing.Point(249, 7)
        Me.picFotoCli.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.picFotoCli.Name = "picFotoCli"
        Me.picFotoCli.Size = New System.Drawing.Size(1253, 126)
        Me.picFotoCli.TabIndex = 167
        Me.picFotoCli.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.cmbCategoria)
        Me.Panel1.Controls.Add(Me.txtSearch)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.pSearch)
        Me.Panel1.Controls.Add(Me.lblTituloForm)
        Me.Panel1.Controls.Add(Me.pClean)
        Me.Panel1.Controls.Add(Me.pPrinter)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Location = New System.Drawing.Point(249, 140)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1265, 91)
        Me.Panel1.TabIndex = 168
        '
        'frmControleEstoqueView
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1519, 574)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.picFotoCli)
        Me.Controls.Add(Me.picFotoPro)
        Me.Controls.Add(Me.pnConsultaOS)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmControleEstoqueView"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmControleEstoqueView"
        Me.pnConsultaOS.ResumeLayout(False)
        CType(Me.picFotoPro, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pPrinter, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pClean, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pSearch, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents pnConsultaOS As System.Windows.Forms.Panel
    Friend WithEvents lvProduct As System.Windows.Forms.ListView
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents lblTituloForm As System.Windows.Forms.Label
    Friend WithEvents pSearch As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents pClean As System.Windows.Forms.PictureBox
    Friend WithEvents pPrinter As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents picFotoPro As System.Windows.Forms.PictureBox
    Friend WithEvents cmbCategoria As System.Windows.Forms.ComboBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents picFotoCli As System.Windows.Forms.PictureBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
End Class
