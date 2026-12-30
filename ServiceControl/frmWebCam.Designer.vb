<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmWebCam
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
        Me.btnParar = New System.Windows.Forms.Button()
        Me.btnSalvar = New System.Windows.Forms.Button()
        Me.btnIniciar = New System.Windows.Forms.Button()
        Me.lblDevice = New System.Windows.Forms.Label()
        Me.lstDispositivos = New System.Windows.Forms.ListBox()
        Me.picCaptura = New System.Windows.Forms.PictureBox()
        Me.sfdImage = New System.Windows.Forms.SaveFileDialog()
        CType(Me.picCaptura, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnParar
        '
        Me.btnParar.Location = New System.Drawing.Point(613, 183)
        Me.btnParar.Name = "btnParar"
        Me.btnParar.Size = New System.Drawing.Size(242, 39)
        Me.btnParar.TabIndex = 11
        Me.btnParar.Text = "Parar Visualização"
        '
        'btnSalvar
        '
        Me.btnSalvar.Location = New System.Drawing.Point(3, 289)
        Me.btnSalvar.Name = "btnSalvar"
        Me.btnSalvar.Size = New System.Drawing.Size(302, 41)
        Me.btnSalvar.TabIndex = 10
        Me.btnSalvar.Text = "Capturar Foto"
        '
        'btnIniciar
        '
        Me.btnIniciar.Location = New System.Drawing.Point(3, 249)
        Me.btnIniciar.Name = "btnIniciar"
        Me.btnIniciar.Size = New System.Drawing.Size(302, 39)
        Me.btnIniciar.TabIndex = 9
        Me.btnIniciar.Text = "Iniciar Câmera"
        '
        'lblDevice
        '
        Me.lblDevice.Location = New System.Drawing.Point(632, 9)
        Me.lblDevice.Name = "lblDevice"
        Me.lblDevice.Size = New System.Drawing.Size(167, 18)
        Me.lblDevice.TabIndex = 8
        Me.lblDevice.Text = "Dispositivos encontrados"
        Me.lblDevice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblDevice.Visible = False
        '
        'lstDispositivos
        '
        Me.lstDispositivos.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lstDispositivos.Location = New System.Drawing.Point(610, 30)
        Me.lstDispositivos.Name = "lstDispositivos"
        Me.lstDispositivos.Size = New System.Drawing.Size(245, 147)
        Me.lstDispositivos.TabIndex = 7
        '
        'picCaptura
        '
        Me.picCaptura.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.picCaptura.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.picCaptura.InitialImage = Nothing
        Me.picCaptura.Location = New System.Drawing.Point(2, -1)
        Me.picCaptura.Name = "picCaptura"
        Me.picCaptura.Size = New System.Drawing.Size(305, 254)
        Me.picCaptura.TabIndex = 6
        Me.picCaptura.TabStop = False
        '
        'sfdImage
        '
        Me.sfdImage.FileName = "Webcam1"
        Me.sfdImage.Filter = "Bitmap|*.bmp"
        '
        'frmWebCam
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(308, 333)
        Me.Controls.Add(Me.btnParar)
        Me.Controls.Add(Me.btnSalvar)
        Me.Controls.Add(Me.btnIniciar)
        Me.Controls.Add(Me.lblDevice)
        Me.Controls.Add(Me.lstDispositivos)
        Me.Controls.Add(Me.picCaptura)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmWebCam"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmWebCam"
        CType(Me.picCaptura, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnParar As System.Windows.Forms.Button
    Friend WithEvents btnSalvar As System.Windows.Forms.Button
    Friend WithEvents btnIniciar As System.Windows.Forms.Button
    Friend WithEvents lblDevice As System.Windows.Forms.Label
    Friend WithEvents lstDispositivos As System.Windows.Forms.ListBox
    Friend WithEvents picCaptura As System.Windows.Forms.PictureBox
    Friend WithEvents sfdImage As System.Windows.Forms.SaveFileDialog
End Class
