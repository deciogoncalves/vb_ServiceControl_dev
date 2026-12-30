<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCadastroDeUsuario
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
        Me.lblNome = New System.Windows.Forms.Label()
        Me.txtNome = New System.Windows.Forms.TextBox()
        Me.picFotoCli = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtCodIdentUser = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtSenha = New System.Windows.Forms.TextBox()
        Me.btSaveCadCli = New System.Windows.Forms.Button()
        Me.chkAdmin = New System.Windows.Forms.CheckBox()
        Me.chkAbriOS = New System.Windows.Forms.CheckBox()
        Me.chkFecharOS = New System.Windows.Forms.CheckBox()
        Me.chkConfigSis = New System.Windows.Forms.CheckBox()
        Me.chkCriaUser = New System.Windows.Forms.CheckBox()
        Me.chkEditaUser = New System.Windows.Forms.CheckBox()
        Me.chkExcluiUser = New System.Windows.Forms.CheckBox()
        Me.chkAcessaFinanc = New System.Windows.Forms.CheckBox()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.ckControleEstoque = New System.Windows.Forms.CheckBox()
        Me.chkConsultarOS = New System.Windows.Forms.CheckBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtSenhaCompara = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.chkUserTecnico = New System.Windows.Forms.CheckBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.lblTituloForm = New System.Windows.Forms.Label()
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblNome
        '
        Me.lblNome.AutoSize = True
        Me.lblNome.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNome.Location = New System.Drawing.Point(164, 25)
        Me.lblNome.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblNome.Name = "lblNome"
        Me.lblNome.Size = New System.Drawing.Size(255, 18)
        Me.lblNome.TabIndex = 26
        Me.lblNome.Text = "Nome Login (max 30 caracteres)"
        '
        'txtNome
        '
        Me.txtNome.Location = New System.Drawing.Point(168, 44)
        Me.txtNome.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtNome.MaxLength = 30
        Me.txtNome.Name = "txtNome"
        Me.txtNome.Size = New System.Drawing.Size(419, 22)
        Me.txtNome.TabIndex = 0
        '
        'picFotoCli
        '
        Me.picFotoCli.BackColor = System.Drawing.Color.White
        Me.picFotoCli.Image = Global.ServiceControl.My.Resources.Resources.ponto_de_interrogacao_318_52837
        Me.picFotoCli.ImageLocation = ""
        Me.picFotoCli.InitialImage = Global.ServiceControl.My.Resources.Resources.UserWoman
        Me.picFotoCli.Location = New System.Drawing.Point(21, 10)
        Me.picFotoCli.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.picFotoCli.Name = "picFotoCli"
        Me.picFotoCli.Size = New System.Drawing.Size(125, 124)
        Me.picFotoCli.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picFotoCli.TabIndex = 27
        Me.picFotoCli.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(609, 25)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(372, 18)
        Me.Label2.TabIndex = 31
        Me.Label2.Text = "Código de Identificação (Ex: RG, funcional,CPF)"
        '
        'txtCodIdentUser
        '
        Me.txtCodIdentUser.Location = New System.Drawing.Point(613, 44)
        Me.txtCodIdentUser.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtCodIdentUser.MaxLength = 15
        Me.txtCodIdentUser.Name = "txtCodIdentUser"
        Me.txtCodIdentUser.Size = New System.Drawing.Size(419, 22)
        Me.txtCodIdentUser.TabIndex = 1
        Me.txtCodIdentUser.Tag = "Digite o código interno, CPF, RG ou outro código de identificação."
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(164, 78)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(211, 18)
        Me.Label3.TabIndex = 33
        Me.Label3.Text = "Senha (max 10 caracteres)"
        '
        'txtSenha
        '
        Me.txtSenha.Location = New System.Drawing.Point(168, 97)
        Me.txtSenha.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtSenha.MaxLength = 10
        Me.txtSenha.Name = "txtSenha"
        Me.txtSenha.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtSenha.Size = New System.Drawing.Size(236, 22)
        Me.txtSenha.TabIndex = 2
        '
        'btSaveCadCli
        '
        Me.btSaveCadCli.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btSaveCadCli.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btSaveCadCli.Location = New System.Drawing.Point(23, 11)
        Me.btSaveCadCli.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btSaveCadCli.Name = "btSaveCadCli"
        Me.btSaveCadCli.Size = New System.Drawing.Size(284, 68)
        Me.btSaveCadCli.TabIndex = 15
        Me.btSaveCadCli.Text = "Salvar"
        Me.btSaveCadCli.UseVisualStyleBackColor = True
        '
        'chkAdmin
        '
        Me.chkAdmin.AutoSize = True
        Me.chkAdmin.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkAdmin.Location = New System.Drawing.Point(28, 26)
        Me.chkAdmin.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkAdmin.Name = "chkAdmin"
        Me.chkAdmin.Size = New System.Drawing.Size(135, 24)
        Me.chkAdmin.TabIndex = 4
        Me.chkAdmin.Text = "Administrador"
        Me.chkAdmin.UseVisualStyleBackColor = True
        '
        'chkAbriOS
        '
        Me.chkAbriOS.AutoSize = True
        Me.chkAbriOS.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkAbriOS.Location = New System.Drawing.Point(28, 53)
        Me.chkAbriOS.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkAbriOS.Name = "chkAbriOS"
        Me.chkAbriOS.Size = New System.Drawing.Size(96, 24)
        Me.chkAbriOS.TabIndex = 5
        Me.chkAbriOS.Text = "Abrir OS"
        Me.chkAbriOS.UseVisualStyleBackColor = True
        '
        'chkFecharOS
        '
        Me.chkFecharOS.AutoSize = True
        Me.chkFecharOS.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkFecharOS.Location = New System.Drawing.Point(28, 81)
        Me.chkFecharOS.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkFecharOS.Name = "chkFecharOS"
        Me.chkFecharOS.Size = New System.Drawing.Size(112, 24)
        Me.chkFecharOS.TabIndex = 6
        Me.chkFecharOS.Text = "Fechar OS"
        Me.chkFecharOS.UseVisualStyleBackColor = True
        '
        'chkConfigSis
        '
        Me.chkConfigSis.AutoSize = True
        Me.chkConfigSis.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkConfigSis.Location = New System.Drawing.Point(280, 139)
        Me.chkConfigSis.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkConfigSis.Name = "chkConfigSis"
        Me.chkConfigSis.Size = New System.Drawing.Size(189, 24)
        Me.chkConfigSis.TabIndex = 13
        Me.chkConfigSis.Text = "Configurar o Sistema"
        Me.chkConfigSis.UseVisualStyleBackColor = True
        '
        'chkCriaUser
        '
        Me.chkCriaUser.AutoSize = True
        Me.chkCriaUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkCriaUser.Location = New System.Drawing.Point(28, 142)
        Me.chkCriaUser.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkCriaUser.Name = "chkCriaUser"
        Me.chkCriaUser.Size = New System.Drawing.Size(206, 24)
        Me.chkCriaUser.TabIndex = 8
        Me.chkCriaUser.Text = "Criar Usuários\Clientes"
        Me.chkCriaUser.UseVisualStyleBackColor = True
        '
        'chkEditaUser
        '
        Me.chkEditaUser.AutoSize = True
        Me.chkEditaUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkEditaUser.Location = New System.Drawing.Point(280, 25)
        Me.chkEditaUser.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkEditaUser.Name = "chkEditaUser"
        Me.chkEditaUser.Size = New System.Drawing.Size(147, 24)
        Me.chkEditaUser.TabIndex = 9
        Me.chkEditaUser.Text = "Editar Usuários"
        Me.chkEditaUser.UseVisualStyleBackColor = True
        '
        'chkExcluiUser
        '
        Me.chkExcluiUser.AutoSize = True
        Me.chkExcluiUser.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkExcluiUser.Location = New System.Drawing.Point(280, 53)
        Me.chkExcluiUser.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkExcluiUser.Name = "chkExcluiUser"
        Me.chkExcluiUser.Size = New System.Drawing.Size(154, 24)
        Me.chkExcluiUser.TabIndex = 10
        Me.chkExcluiUser.Text = "Exclúir Usuários"
        Me.chkExcluiUser.UseVisualStyleBackColor = True
        '
        'chkAcessaFinanc
        '
        Me.chkAcessaFinanc.AutoSize = True
        Me.chkAcessaFinanc.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkAcessaFinanc.Location = New System.Drawing.Point(280, 81)
        Me.chkAcessaFinanc.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkAcessaFinanc.Name = "chkAcessaFinanc"
        Me.chkAcessaFinanc.Size = New System.Drawing.Size(176, 24)
        Me.chkAcessaFinanc.TabIndex = 11
        Me.chkAcessaFinanc.Text = "Acessar Financeiro"
        Me.chkAcessaFinanc.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.DataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.DataGridView1.BackgroundColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(16, 498)
        Me.DataGridView1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.DataGridView1.MultiSelect = False
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(1177, 254)
        Me.DataGridView1.TabIndex = 75
        '
        'ckControleEstoque
        '
        Me.ckControleEstoque.AutoSize = True
        Me.ckControleEstoque.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ckControleEstoque.Location = New System.Drawing.Point(280, 110)
        Me.ckControleEstoque.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.ckControleEstoque.Name = "ckControleEstoque"
        Me.ckControleEstoque.Size = New System.Drawing.Size(184, 24)
        Me.ckControleEstoque.TabIndex = 12
        Me.ckControleEstoque.Text = "Movimentar Estoque"
        Me.ckControleEstoque.UseVisualStyleBackColor = True
        '
        'chkConsultarOS
        '
        Me.chkConsultarOS.AutoSize = True
        Me.chkConsultarOS.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkConsultarOS.Location = New System.Drawing.Point(28, 111)
        Me.chkConsultarOS.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkConsultarOS.Name = "chkConsultarOS"
        Me.chkConsultarOS.Size = New System.Drawing.Size(132, 24)
        Me.chkConsultarOS.TabIndex = 7
        Me.chkConsultarOS.Text = "Consultar OS"
        Me.chkConsultarOS.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.txtSenhaCompara)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.picFotoCli)
        Me.Panel1.Controls.Add(Me.txtSenha)
        Me.Panel1.Controls.Add(Me.txtNome)
        Me.Panel1.Controls.Add(Me.lblNome)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.txtCodIdentUser)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Location = New System.Drawing.Point(17, 43)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1175, 144)
        Me.Panel1.TabIndex = 79
        '
        'txtSenhaCompara
        '
        Me.txtSenhaCompara.Location = New System.Drawing.Point(413, 97)
        Me.txtSenhaCompara.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtSenhaCompara.MaxLength = 10
        Me.txtSenhaCompara.Name = "txtSenhaCompara"
        Me.txtSenhaCompara.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtSenhaCompara.Size = New System.Drawing.Size(236, 22)
        Me.txtSenhaCompara.TabIndex = 3
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(409, 78)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(202, 18)
        Me.Label1.TabIndex = 35
        Me.Label1.Text = "Digite a senha novamente"
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel2.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.chkUserTecnico)
        Me.Panel2.Controls.Add(Me.chkFecharOS)
        Me.Panel2.Controls.Add(Me.chkAdmin)
        Me.Panel2.Controls.Add(Me.ckControleEstoque)
        Me.Panel2.Controls.Add(Me.chkConsultarOS)
        Me.Panel2.Controls.Add(Me.chkAbriOS)
        Me.Panel2.Controls.Add(Me.chkAcessaFinanc)
        Me.Panel2.Controls.Add(Me.chkConfigSis)
        Me.Panel2.Controls.Add(Me.chkExcluiUser)
        Me.Panel2.Controls.Add(Me.chkEditaUser)
        Me.Panel2.Controls.Add(Me.chkCriaUser)
        Me.Panel2.Location = New System.Drawing.Point(17, 196)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(1175, 182)
        Me.Panel2.TabIndex = 80
        '
        'chkUserTecnico
        '
        Me.chkUserTecnico.AutoSize = True
        Me.chkUserTecnico.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkUserTecnico.Location = New System.Drawing.Point(508, 26)
        Me.chkUserTecnico.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.chkUserTecnico.Name = "chkUserTecnico"
        Me.chkUserTecnico.Size = New System.Drawing.Size(90, 24)
        Me.chkUserTecnico.TabIndex = 14
        Me.chkUserTecnico.Text = "Técnico"
        Me.chkUserTecnico.UseVisualStyleBackColor = True
        '
        'Panel3
        '
        Me.Panel3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel3.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.btSaveCadCli)
        Me.Panel3.Location = New System.Drawing.Point(17, 389)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(1175, 94)
        Me.Panel3.TabIndex = 81
        '
        'lblTituloForm
        '
        Me.lblTituloForm.AutoSize = True
        Me.lblTituloForm.Font = New System.Drawing.Font("Microsoft Sans Serif", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTituloForm.Location = New System.Drawing.Point(8, -1)
        Me.lblTituloForm.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTituloForm.Name = "lblTituloForm"
        Me.lblTituloForm.Size = New System.Drawing.Size(394, 42)
        Me.lblTituloForm.TabIndex = 82
        Me.lblTituloForm.Text = "Cadastro de usuários"
        '
        'frmCadastroDeUsuario
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1209, 767)
        Me.Controls.Add(Me.lblTituloForm)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.DataGridView1)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmCadastroDeUsuario"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Cadastro de usuários"
        CType(Me.picFotoCli, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents picFotoCli As System.Windows.Forms.PictureBox
    Friend WithEvents lblNome As System.Windows.Forms.Label
    Friend WithEvents txtNome As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtCodIdentUser As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtSenha As System.Windows.Forms.TextBox
    Friend WithEvents btSaveCadCli As System.Windows.Forms.Button
    Friend WithEvents chkAdmin As System.Windows.Forms.CheckBox
    Friend WithEvents chkAbriOS As System.Windows.Forms.CheckBox
    Friend WithEvents chkFecharOS As System.Windows.Forms.CheckBox
    Friend WithEvents chkConfigSis As System.Windows.Forms.CheckBox
    Friend WithEvents chkCriaUser As System.Windows.Forms.CheckBox
    Friend WithEvents chkEditaUser As System.Windows.Forms.CheckBox
    Friend WithEvents chkExcluiUser As System.Windows.Forms.CheckBox
    Friend WithEvents chkAcessaFinanc As System.Windows.Forms.CheckBox
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents ckControleEstoque As System.Windows.Forms.CheckBox
    Friend WithEvents chkConsultarOS As System.Windows.Forms.CheckBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents chkUserTecnico As System.Windows.Forms.CheckBox
    Friend WithEvents lblTituloForm As System.Windows.Forms.Label
    Friend WithEvents txtSenhaCompara As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
End Class
