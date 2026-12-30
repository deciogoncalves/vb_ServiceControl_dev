<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLogin))
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.pLogin = New System.Windows.Forms.PictureBox()
        Me.pAvancada = New System.Windows.Forms.PictureBox()
        Me.txtUsuario = New System.Windows.Forms.TextBox()
        Me.txtPws = New System.Windows.Forms.TextBox()
        CType(Me.pLogin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pAvancada, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Timer1
        '
        Me.Timer1.Interval = 5000
        '
        'pLogin
        '
        Me.pLogin.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pLogin.Image = Global.ServiceControl.My.Resources.Resources.botao_001
        Me.pLogin.Location = New System.Drawing.Point(108, 492)
        Me.pLogin.Name = "pLogin"
        Me.pLogin.Size = New System.Drawing.Size(247, 53)
        Me.pLogin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pLogin.TabIndex = 152
        Me.pLogin.TabStop = False
        '
        'pAvancada
        '
        Me.pAvancada.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pAvancada.Cursor = System.Windows.Forms.Cursors.No
        Me.pAvancada.Image = Global.ServiceControl.My.Resources.Resources.login_006
        Me.pAvancada.Location = New System.Drawing.Point(7, 0)
        Me.pAvancada.Margin = New System.Windows.Forms.Padding(4)
        Me.pAvancada.Name = "pAvancada"
        Me.pAvancada.Size = New System.Drawing.Size(462, 608)
        Me.pAvancada.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pAvancada.TabIndex = 151
        Me.pAvancada.TabStop = False
        '
        'txtUsuario
        '
        Me.txtUsuario.BackColor = System.Drawing.Color.White
        Me.txtUsuario.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtUsuario.Cursor = System.Windows.Forms.Cursors.Hand
        Me.txtUsuario.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsuario.ForeColor = System.Drawing.Color.Black
        Me.txtUsuario.Location = New System.Drawing.Point(111, 356)
        Me.txtUsuario.Margin = New System.Windows.Forms.Padding(4)
        Me.txtUsuario.MaxLength = 30
        Me.txtUsuario.Name = "txtUsuario"
        Me.txtUsuario.Size = New System.Drawing.Size(249, 27)
        Me.txtUsuario.TabIndex = 1
        '
        'txtPws
        '
        Me.txtPws.BackColor = System.Drawing.Color.White
        Me.txtPws.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtPws.Cursor = System.Windows.Forms.Cursors.Hand
        Me.txtPws.Font = New System.Drawing.Font("Microsoft Sans Serif", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPws.ForeColor = System.Drawing.Color.Black
        Me.txtPws.Location = New System.Drawing.Point(110, 446)
        Me.txtPws.Margin = New System.Windows.Forms.Padding(4)
        Me.txtPws.MaxLength = 10
        Me.txtPws.Name = "txtPws"
        Me.txtPws.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPws.Size = New System.Drawing.Size(251, 27)
        Me.txtPws.TabIndex = 0
        '
        'frmLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.ClientSize = New System.Drawing.Size(482, 611)
        Me.ControlBox = False
        Me.Controls.Add(Me.pLogin)
        Me.Controls.Add(Me.txtPws)
        Me.Controls.Add(Me.txtUsuario)
        Me.Controls.Add(Me.pAvancada)
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmLogin"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Login Usuário"
        CType(Me.pLogin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pAvancada, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents pAvancada As System.Windows.Forms.PictureBox
    Friend WithEvents pLogin As System.Windows.Forms.PictureBox
    Friend WithEvents txtUsuario As System.Windows.Forms.TextBox
    Friend WithEvents txtPws As System.Windows.Forms.TextBox
End Class
