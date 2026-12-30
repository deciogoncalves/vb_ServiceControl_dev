<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUpdateUser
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUpdateUser))
        Me.tvwDados = New System.Windows.Forms.TreeView()
        Me.imgl = New System.Windows.Forms.ImageList(Me.components)
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.txtSenha = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblWait = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtUserID = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.chkVerSenha = New System.Windows.Forms.CheckBox()
        Me.txtNome = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtCodIdentUser = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.chkFecharOS = New System.Windows.Forms.CheckBox()
        Me.chkUserTecnico = New System.Windows.Forms.CheckBox()
        Me.chkAdmin = New System.Windows.Forms.CheckBox()
        Me.ckControleEstoque = New System.Windows.Forms.CheckBox()
        Me.chkAbriOS = New System.Windows.Forms.CheckBox()
        Me.chkConsultarOS = New System.Windows.Forms.CheckBox()
        Me.chkAcessaFinanc = New System.Windows.Forms.CheckBox()
        Me.chkConfigSis = New System.Windows.Forms.CheckBox()
        Me.chkExcluiUser = New System.Windows.Forms.CheckBox()
        Me.chkEditaUser = New System.Windows.Forms.CheckBox()
        Me.chkCriaUser = New System.Windows.Forms.CheckBox()
        Me.picDrop = New System.Windows.Forms.PictureBox()
        Me.pSave = New System.Windows.Forms.PictureBox()
        Me.picFotoCli = New System.Windows.Forms.PictureBox()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.picDrop, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pSave, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'tvwDados
        '
        Me.tvwDados.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.tvwDados.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.tvwDados.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tvwDados.ImageIndex = 0
        Me.tvwDados.ImageList = Me.imgl
        Me.tvwDados.Location = New System.Drawing.Point(12, 12)
        Me.tvwDados.Name = "tvwDados"
        Me.tvwDados.SelectedImageIndex = 0
        Me.tvwDados.Size = New System.Drawing.Size(379, 410)
        Me.tvwDados.TabIndex = 0
        '
        'imgl
        '
        Me.imgl.ImageStream = CType(resources.GetObject("imgl.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.imgl.TransparentColor = System.Drawing.Color.Transparent
        Me.imgl.Images.SetKeyName(0, "UserMan.jpg")
        Me.imgl.Images.SetKeyName(1, "UserWoman.jpg")
        Me.imgl.Images.SetKeyName(2, "botao-editar-documento_318-25415.jpg")
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(23, 423)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(90, 23)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "Expandir"
        Me.Button1.UseVisualStyleBackColor = True
        Me.Button1.Visible = False
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(119, 423)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(90, 23)
        Me.Button2.TabIndex = 2
        Me.Button2.Text = "Retrair"
        Me.Button2.UseVisualStyleBackColor = True
        Me.Button2.Visible = False
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(215, 423)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(90, 23)
        Me.Button3.TabIndex = 3
        Me.Button3.Text = "Popular"
        Me.Button3.UseVisualStyleBackColor = True
        Me.Button3.Visible = False
        '
        'txtSenha
        '
        Me.txtSenha.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSenha.Location = New System.Drawing.Point(122, 114)
        Me.txtSenha.MaxLength = 10
        Me.txtSenha.Name = "txtSenha"
        Me.txtSenha.Size = New System.Drawing.Size(177, 22)
        Me.txtSenha.TabIndex = 3
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.lblWait)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.picDrop)
        Me.Panel1.Controls.Add(Me.pSave)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.txtUserID)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.chkVerSenha)
        Me.Panel1.Controls.Add(Me.picFotoCli)
        Me.Panel1.Controls.Add(Me.txtSenha)
        Me.Panel1.Controls.Add(Me.txtNome)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.txtCodIdentUser)
        Me.Panel1.Location = New System.Drawing.Point(397, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(652, 151)
        Me.Panel1.TabIndex = 80
        '
        'lblWait
        '
        Me.lblWait.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblWait.AutoSize = True
        Me.lblWait.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWait.Location = New System.Drawing.Point(551, 125)
        Me.lblWait.Name = "lblWait"
        Me.lblWait.Size = New System.Drawing.Size(72, 15)
        Me.lblWait.TabIndex = 145
        Me.lblWait.Text = "Aguarde..."
        Me.lblWait.Visible = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(123, 96)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(180, 15)
        Me.Label4.TabIndex = 49
        Me.Label4.Text = "Senha (max 10 caracteres)"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(238, 1)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(158, 15)
        Me.Label5.TabIndex = 48
        Me.Label5.Text = "Código de Identificação"
        '
        'txtUserID
        '
        Me.txtUserID.Enabled = False
        Me.txtUserID.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUserID.Location = New System.Drawing.Point(122, 19)
        Me.txtUserID.MaxLength = 15
        Me.txtUserID.Name = "txtUserID"
        Me.txtUserID.Size = New System.Drawing.Size(102, 22)
        Me.txtUserID.TabIndex = 36
        Me.txtUserID.Tag = "Digite o código interno, CPF, RG ou outro código de identificação."
        Me.txtUserID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(119, 1)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(105, 15)
        Me.Label1.TabIndex = 35
        Me.Label1.Text = "Código Interno "
        '
        'chkVerSenha
        '
        Me.chkVerSenha.AutoSize = True
        Me.chkVerSenha.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkVerSenha.Location = New System.Drawing.Point(306, 116)
        Me.chkVerSenha.Name = "chkVerSenha"
        Me.chkVerSenha.Size = New System.Drawing.Size(90, 20)
        Me.chkVerSenha.TabIndex = 34
        Me.chkVerSenha.Text = "Ver Senha"
        Me.chkVerSenha.UseVisualStyleBackColor = True
        Me.chkVerSenha.Visible = False
        '
        'txtNome
        '
        Me.txtNome.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNome.Location = New System.Drawing.Point(122, 65)
        Me.txtNome.MaxLength = 30
        Me.txtNome.Name = "txtNome"
        Me.txtNome.Size = New System.Drawing.Size(214, 22)
        Me.txtNome.TabIndex = 2
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(125, 47)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(217, 15)
        Me.Label7.TabIndex = 47
        Me.Label7.Text = "Nome Login (max 30 caracteres)"
        '
        'txtCodIdentUser
        '
        Me.txtCodIdentUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCodIdentUser.Location = New System.Drawing.Point(241, 19)
        Me.txtCodIdentUser.MaxLength = 15
        Me.txtCodIdentUser.Name = "txtCodIdentUser"
        Me.txtCodIdentUser.Size = New System.Drawing.Size(166, 22)
        Me.txtCodIdentUser.TabIndex = 1
        Me.txtCodIdentUser.Tag = "Digite o código interno, CPF, RG ou outro código de identificação."
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.chkFecharOS)
        Me.Panel2.Controls.Add(Me.chkUserTecnico)
        Me.Panel2.Controls.Add(Me.chkAdmin)
        Me.Panel2.Controls.Add(Me.ckControleEstoque)
        Me.Panel2.Controls.Add(Me.chkAbriOS)
        Me.Panel2.Controls.Add(Me.chkConsultarOS)
        Me.Panel2.Controls.Add(Me.chkAcessaFinanc)
        Me.Panel2.Controls.Add(Me.chkConfigSis)
        Me.Panel2.Controls.Add(Me.chkExcluiUser)
        Me.Panel2.Controls.Add(Me.chkEditaUser)
        Me.Panel2.Controls.Add(Me.chkCriaUser)
        Me.Panel2.Location = New System.Drawing.Point(397, 172)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(652, 250)
        Me.Panel2.TabIndex = 81
        '
        'chkFecharOS
        '
        Me.chkFecharOS.AutoSize = True
        Me.chkFecharOS.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkFecharOS.Location = New System.Drawing.Point(23, 67)
        Me.chkFecharOS.Name = "chkFecharOS"
        Me.chkFecharOS.Size = New System.Drawing.Size(99, 22)
        Me.chkFecharOS.TabIndex = 39
        Me.chkFecharOS.Text = "Fechar OS"
        Me.chkFecharOS.UseVisualStyleBackColor = True
        '
        'chkUserTecnico
        '
        Me.chkUserTecnico.AutoSize = True
        Me.chkUserTecnico.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkUserTecnico.Location = New System.Drawing.Point(212, 124)
        Me.chkUserTecnico.Name = "chkUserTecnico"
        Me.chkUserTecnico.Size = New System.Drawing.Size(80, 22)
        Me.chkUserTecnico.TabIndex = 46
        Me.chkUserTecnico.Text = "Técnico"
        Me.chkUserTecnico.UseVisualStyleBackColor = True
        '
        'chkAdmin
        '
        Me.chkAdmin.AutoSize = True
        Me.chkAdmin.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkAdmin.Location = New System.Drawing.Point(23, 22)
        Me.chkAdmin.Name = "chkAdmin"
        Me.chkAdmin.Size = New System.Drawing.Size(118, 22)
        Me.chkAdmin.TabIndex = 36
        Me.chkAdmin.Text = "Administrador"
        Me.chkAdmin.UseVisualStyleBackColor = True
        '
        'ckControleEstoque
        '
        Me.ckControleEstoque.AutoSize = True
        Me.ckControleEstoque.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ckControleEstoque.Location = New System.Drawing.Point(212, 72)
        Me.ckControleEstoque.Name = "ckControleEstoque"
        Me.ckControleEstoque.Size = New System.Drawing.Size(164, 22)
        Me.ckControleEstoque.TabIndex = 45
        Me.ckControleEstoque.Text = "Movimentar Estoque"
        Me.ckControleEstoque.UseVisualStyleBackColor = True
        '
        'chkAbriOS
        '
        Me.chkAbriOS.AutoSize = True
        Me.chkAbriOS.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkAbriOS.Location = New System.Drawing.Point(23, 44)
        Me.chkAbriOS.Name = "chkAbriOS"
        Me.chkAbriOS.Size = New System.Drawing.Size(83, 22)
        Me.chkAbriOS.TabIndex = 37
        Me.chkAbriOS.Text = "Abrir OS"
        Me.chkAbriOS.UseVisualStyleBackColor = True
        '
        'chkConsultarOS
        '
        Me.chkConsultarOS.AutoSize = True
        Me.chkConsultarOS.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkConsultarOS.Location = New System.Drawing.Point(23, 91)
        Me.chkConsultarOS.Name = "chkConsultarOS"
        Me.chkConsultarOS.Size = New System.Drawing.Size(117, 22)
        Me.chkConsultarOS.TabIndex = 38
        Me.chkConsultarOS.Text = "Consultar OS"
        Me.chkConsultarOS.UseVisualStyleBackColor = True
        '
        'chkAcessaFinanc
        '
        Me.chkAcessaFinanc.AutoSize = True
        Me.chkAcessaFinanc.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkAcessaFinanc.Location = New System.Drawing.Point(212, 49)
        Me.chkAcessaFinanc.Name = "chkAcessaFinanc"
        Me.chkAcessaFinanc.Size = New System.Drawing.Size(154, 22)
        Me.chkAcessaFinanc.TabIndex = 44
        Me.chkAcessaFinanc.Text = "Acessar Financeiro"
        Me.chkAcessaFinanc.UseVisualStyleBackColor = True
        '
        'chkConfigSis
        '
        Me.chkConfigSis.AutoSize = True
        Me.chkConfigSis.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkConfigSis.Location = New System.Drawing.Point(212, 96)
        Me.chkConfigSis.Name = "chkConfigSis"
        Me.chkConfigSis.Size = New System.Drawing.Size(167, 22)
        Me.chkConfigSis.TabIndex = 40
        Me.chkConfigSis.Text = "Configurar o Sistema"
        Me.chkConfigSis.UseVisualStyleBackColor = True
        '
        'chkExcluiUser
        '
        Me.chkExcluiUser.AutoSize = True
        Me.chkExcluiUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkExcluiUser.Location = New System.Drawing.Point(212, 26)
        Me.chkExcluiUser.Name = "chkExcluiUser"
        Me.chkExcluiUser.Size = New System.Drawing.Size(135, 22)
        Me.chkExcluiUser.TabIndex = 43
        Me.chkExcluiUser.Text = "Exclúir Usuários"
        Me.chkExcluiUser.UseVisualStyleBackColor = True
        '
        'chkEditaUser
        '
        Me.chkEditaUser.AutoSize = True
        Me.chkEditaUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkEditaUser.Location = New System.Drawing.Point(23, 144)
        Me.chkEditaUser.Name = "chkEditaUser"
        Me.chkEditaUser.Size = New System.Drawing.Size(129, 22)
        Me.chkEditaUser.TabIndex = 42
        Me.chkEditaUser.Text = "Editar Usuários"
        Me.chkEditaUser.UseVisualStyleBackColor = True
        '
        'chkCriaUser
        '
        Me.chkCriaUser.AutoSize = True
        Me.chkCriaUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkCriaUser.Location = New System.Drawing.Point(23, 116)
        Me.chkCriaUser.Name = "chkCriaUser"
        Me.chkCriaUser.Size = New System.Drawing.Size(123, 22)
        Me.chkCriaUser.TabIndex = 41
        Me.chkCriaUser.Text = "Criar Usuários"
        Me.chkCriaUser.UseVisualStyleBackColor = True
        '
        'picDrop
        '
        Me.picDrop.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.picDrop.Cursor = System.Windows.Forms.Cursors.Hand
        Me.picDrop.Image = Global.ServiceControl.My.Resources.Resources.logo_User_add_copy_2_copy_copy
        Me.picDrop.Location = New System.Drawing.Point(425, 19)
        Me.picDrop.Name = "picDrop"
        Me.picDrop.Size = New System.Drawing.Size(96, 103)
        Me.picDrop.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picDrop.TabIndex = 144
        Me.picDrop.TabStop = False
        '
        'pSave
        '
        Me.pSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.pSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pSave.Image = Global.ServiceControl.My.Resources.Resources.logo_Save_copy_copy
        Me.pSave.Location = New System.Drawing.Point(537, 19)
        Me.pSave.Name = "pSave"
        Me.pSave.Size = New System.Drawing.Size(96, 103)
        Me.pSave.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pSave.TabIndex = 143
        Me.pSave.TabStop = False
        '
        'picFotoCli
        '
        Me.picFotoCli.BackColor = System.Drawing.Color.White
        Me.picFotoCli.Image = Global.ServiceControl.My.Resources.Resources.ponto_de_interrogacao_318_52837
        Me.picFotoCli.ImageLocation = ""
        Me.picFotoCli.InitialImage = Global.ServiceControl.My.Resources.Resources.UserWoman
        Me.picFotoCli.Location = New System.Drawing.Point(7, 8)
        Me.picFotoCli.Name = "picFotoCli"
        Me.picFotoCli.Size = New System.Drawing.Size(94, 101)
        Me.picFotoCli.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picFotoCli.TabIndex = 27
        Me.picFotoCli.TabStop = False
        '
        'frmUpdateUser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1061, 458)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.tvwDados)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmUpdateUser"
        Me.Text = "Editar Cadastro de Usuários"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.picDrop, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pSave, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents tvwDados As System.Windows.Forms.TreeView
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents imgl As System.Windows.Forms.ImageList
    Friend WithEvents picFotoCli As System.Windows.Forms.PictureBox
    Friend WithEvents txtSenha As System.Windows.Forms.TextBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents txtNome As System.Windows.Forms.TextBox
    Friend WithEvents txtCodIdentUser As System.Windows.Forms.TextBox
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents chkVerSenha As System.Windows.Forms.CheckBox
    Friend WithEvents txtUserID As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents pSave As System.Windows.Forms.PictureBox
    Friend WithEvents picDrop As System.Windows.Forms.PictureBox
    Friend WithEvents lblWait As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents chkFecharOS As System.Windows.Forms.CheckBox
    Friend WithEvents chkUserTecnico As System.Windows.Forms.CheckBox
    Friend WithEvents chkAdmin As System.Windows.Forms.CheckBox
    Friend WithEvents ckControleEstoque As System.Windows.Forms.CheckBox
    Friend WithEvents chkAbriOS As System.Windows.Forms.CheckBox
    Friend WithEvents chkConsultarOS As System.Windows.Forms.CheckBox
    Friend WithEvents chkAcessaFinanc As System.Windows.Forms.CheckBox
    Friend WithEvents chkConfigSis As System.Windows.Forms.CheckBox
    Friend WithEvents chkExcluiUser As System.Windows.Forms.CheckBox
    Friend WithEvents chkEditaUser As System.Windows.Forms.CheckBox
    Friend WithEvents chkCriaUser As System.Windows.Forms.CheckBox
End Class
