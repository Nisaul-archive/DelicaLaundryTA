<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRegister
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRegister))
        Me.pnlRegister = New System.Windows.Forms.Panel()
        Me.chkPasswordRegis = New System.Windows.Forms.CheckBox()
        Me.txtKonfirmasi = New System.Windows.Forms.TextBox()
        Me.txtNomorTelepon = New System.Windows.Forms.TextBox()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.txtAlamatLengkap = New System.Windows.Forms.TextBox()
        Me.txtNamaLengkap = New System.Windows.Forms.TextBox()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblKonfirmasi = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblNamaLengkap = New System.Windows.Forms.Label()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.pnlTitle = New Guna.UI2.WinForms.Guna2CustomGradientPanel()
        Me.lblTitle = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.lblReadyAkun = New System.Windows.Forms.Label()
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel()
        Me.Guna2CustomGradientPanel1 = New Guna.UI2.WinForms.Guna2CustomGradientPanel()
        Me.Guna2HtmlLabel1 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel8 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnRegister = New System.Windows.Forms.Button()
        Me.pnlRegister.SuspendLayout()
        Me.pnlTitle.SuspendLayout()
        Me.Guna2CustomGradientPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlRegister
        '
        Me.pnlRegister.BackColor = System.Drawing.Color.White
        Me.pnlRegister.Controls.Add(Me.btnReset)
        Me.pnlRegister.Controls.Add(Me.btnRegister)
        Me.pnlRegister.Controls.Add(Me.chkPasswordRegis)
        Me.pnlRegister.Controls.Add(Me.txtKonfirmasi)
        Me.pnlRegister.Controls.Add(Me.txtNomorTelepon)
        Me.pnlRegister.Controls.Add(Me.txtPassword)
        Me.pnlRegister.Controls.Add(Me.txtAlamatLengkap)
        Me.pnlRegister.Controls.Add(Me.txtNamaLengkap)
        Me.pnlRegister.Controls.Add(Me.txtUsername)
        Me.pnlRegister.Controls.Add(Me.lblKonfirmasi)
        Me.pnlRegister.Controls.Add(Me.Label5)
        Me.pnlRegister.Controls.Add(Me.Label4)
        Me.pnlRegister.Controls.Add(Me.Label3)
        Me.pnlRegister.Controls.Add(Me.lblNamaLengkap)
        Me.pnlRegister.Controls.Add(Me.lblUsername)
        Me.pnlRegister.Location = New System.Drawing.Point(156, 135)
        Me.pnlRegister.Name = "pnlRegister"
        Me.pnlRegister.Size = New System.Drawing.Size(461, 470)
        Me.pnlRegister.TabIndex = 15
        '
        'chkPasswordRegis
        '
        Me.chkPasswordRegis.AutoSize = True
        Me.chkPasswordRegis.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkPasswordRegis.Location = New System.Drawing.Point(7, 374)
        Me.chkPasswordRegis.Name = "chkPasswordRegis"
        Me.chkPasswordRegis.Size = New System.Drawing.Size(148, 25)
        Me.chkPasswordRegis.TabIndex = 12
        Me.chkPasswordRegis.Text = "Check Password"
        Me.chkPasswordRegis.UseVisualStyleBackColor = True
        '
        'txtKonfirmasi
        '
        Me.txtKonfirmasi.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtKonfirmasi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtKonfirmasi.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtKonfirmasi.Location = New System.Drawing.Point(199, 328)
        Me.txtKonfirmasi.Name = "txtKonfirmasi"
        Me.txtKonfirmasi.Size = New System.Drawing.Size(240, 34)
        Me.txtKonfirmasi.TabIndex = 11
        Me.txtKonfirmasi.UseSystemPasswordChar = True
        '
        'txtNomorTelepon
        '
        Me.txtNomorTelepon.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtNomorTelepon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNomorTelepon.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNomorTelepon.Location = New System.Drawing.Point(199, 231)
        Me.txtNomorTelepon.Name = "txtNomorTelepon"
        Me.txtNomorTelepon.Size = New System.Drawing.Size(240, 34)
        Me.txtNomorTelepon.TabIndex = 10
        '
        'txtPassword
        '
        Me.txtPassword.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPassword.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassword.Location = New System.Drawing.Point(199, 281)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(240, 34)
        Me.txtPassword.TabIndex = 9
        Me.txtPassword.UseSystemPasswordChar = True
        '
        'txtAlamatLengkap
        '
        Me.txtAlamatLengkap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAlamatLengkap.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAlamatLengkap.Location = New System.Drawing.Point(199, 113)
        Me.txtAlamatLengkap.Multiline = True
        Me.txtAlamatLengkap.Name = "txtAlamatLengkap"
        Me.txtAlamatLengkap.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtAlamatLengkap.Size = New System.Drawing.Size(240, 99)
        Me.txtAlamatLengkap.TabIndex = 8
        '
        'txtNamaLengkap
        '
        Me.txtNamaLengkap.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtNamaLengkap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNamaLengkap.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtNamaLengkap.Location = New System.Drawing.Point(199, 67)
        Me.txtNamaLengkap.Name = "txtNamaLengkap"
        Me.txtNamaLengkap.Size = New System.Drawing.Size(240, 34)
        Me.txtNamaLengkap.TabIndex = 7
        '
        'txtUsername
        '
        Me.txtUsername.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUsername.Location = New System.Drawing.Point(199, 18)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(240, 34)
        Me.txtUsername.TabIndex = 6
        '
        'lblKonfirmasi
        '
        Me.lblKonfirmasi.AutoSize = True
        Me.lblKonfirmasi.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblKonfirmasi.Location = New System.Drawing.Point(2, 330)
        Me.lblKonfirmasi.Name = "lblKonfirmasi"
        Me.lblKonfirmasi.Size = New System.Drawing.Size(191, 28)
        Me.lblKonfirmasi.TabIndex = 5
        Me.lblKonfirmasi.Text = "Konfirmasi Password"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(2, 283)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(93, 28)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Password"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(2, 231)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(148, 28)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Nomor Telepon"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(2, 115)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(153, 28)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Alamat Lengkap"
        '
        'lblNamaLengkap
        '
        Me.lblNamaLengkap.AutoSize = True
        Me.lblNamaLengkap.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNamaLengkap.Location = New System.Drawing.Point(2, 67)
        Me.lblNamaLengkap.Name = "lblNamaLengkap"
        Me.lblNamaLengkap.Size = New System.Drawing.Size(143, 28)
        Me.lblNamaLengkap.TabIndex = 1
        Me.lblNamaLengkap.Text = "Nama Lengkap"
        '
        'lblUsername
        '
        Me.lblUsername.AutoSize = True
        Me.lblUsername.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUsername.Location = New System.Drawing.Point(2, 18)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(99, 28)
        Me.lblUsername.TabIndex = 0
        Me.lblUsername.Text = "Username"
        '
        'pnlTitle
        '
        Me.pnlTitle.Controls.Add(Me.lblTitle)
        Me.pnlTitle.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.pnlTitle.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlTitle.FillColor3 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.pnlTitle.FillColor4 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlTitle.Location = New System.Drawing.Point(156, 84)
        Me.pnlTitle.Name = "pnlTitle"
        Me.pnlTitle.Size = New System.Drawing.Size(461, 51)
        Me.pnlTitle.TabIndex = 16
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = False
        Me.lblTitle.BackColor = System.Drawing.Color.Transparent
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.Color.Transparent
        Me.lblTitle.Location = New System.Drawing.Point(7, 1)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(438, 45)
        Me.lblTitle.TabIndex = 2
        Me.lblTitle.Text = "AKUN REGISTRASI"
        Me.lblTitle.UseGdiPlusTextRendering = True
        '
        'lblReadyAkun
        '
        Me.lblReadyAkun.AutoSize = True
        Me.lblReadyAkun.BackColor = System.Drawing.Color.Transparent
        Me.lblReadyAkun.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblReadyAkun.Location = New System.Drawing.Point(227, 607)
        Me.lblReadyAkun.Name = "lblReadyAkun"
        Me.lblReadyAkun.Size = New System.Drawing.Size(189, 25)
        Me.lblReadyAkun.TabIndex = 17
        Me.lblReadyAkun.Text = "Sudah memiliki akun? "
        '
        'LinkLabel1
        '
        Me.LinkLabel1.ActiveLinkColor = System.Drawing.Color.DarkBlue
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.BackColor = System.Drawing.Color.Transparent
        Me.LinkLabel1.LinkColor = System.Drawing.Color.RoyalBlue
        Me.LinkLabel1.Location = New System.Drawing.Point(413, 612)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(121, 20)
        Me.LinkLabel1.TabIndex = 18
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "Login Sekarang"
        '
        'Guna2CustomGradientPanel1
        '
        Me.Guna2CustomGradientPanel1.Controls.Add(Me.Guna2HtmlLabel1)
        Me.Guna2CustomGradientPanel1.Controls.Add(Me.Guna2HtmlLabel8)
        Me.Guna2CustomGradientPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Guna2CustomGradientPanel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2CustomGradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Guna2CustomGradientPanel1.FillColor3 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2CustomGradientPanel1.FillColor4 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Guna2CustomGradientPanel1.Location = New System.Drawing.Point(0, 0)
        Me.Guna2CustomGradientPanel1.Name = "Guna2CustomGradientPanel1"
        Me.Guna2CustomGradientPanel1.Size = New System.Drawing.Size(828, 78)
        Me.Guna2CustomGradientPanel1.TabIndex = 19
        '
        'Guna2HtmlLabel1
        '
        Me.Guna2HtmlLabel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2HtmlLabel1.AutoSize = False
        Me.Guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel1.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.Guna2HtmlLabel1.ForeColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel1.Location = New System.Drawing.Point(0, 0)
        Me.Guna2HtmlLabel1.Name = "Guna2HtmlLabel1"
        Me.Guna2HtmlLabel1.Size = New System.Drawing.Size(816, 45)
        Me.Guna2HtmlLabel1.TabIndex = 0
        Me.Guna2HtmlLabel1.Text = "DELICA LAUNDRY SERVICES"
        Me.Guna2HtmlLabel1.UseGdiPlusTextRendering = True
        '
        'Guna2HtmlLabel8
        '
        Me.Guna2HtmlLabel8.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2HtmlLabel8.AutoSize = False
        Me.Guna2HtmlLabel8.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel8.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel8.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Guna2HtmlLabel8.Location = New System.Drawing.Point(12, 44)
        Me.Guna2HtmlLabel8.Name = "Guna2HtmlLabel8"
        Me.Guna2HtmlLabel8.Size = New System.Drawing.Size(813, 35)
        Me.Guna2HtmlLabel8.TabIndex = 1
        Me.Guna2HtmlLabel8.Text = "Management System"
        Me.Guna2HtmlLabel8.UseGdiPlusTextRendering = True
        '
        'btnReset
        '
        Me.btnReset.BackColor = System.Drawing.Color.Gainsboro
        Me.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReset.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReset.Image = CType(resources.GetObject("btnReset.Image"), System.Drawing.Image)
        Me.btnReset.Location = New System.Drawing.Point(251, 410)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(145, 46)
        Me.btnReset.TabIndex = 14
        Me.btnReset.Text = "Reset"
        Me.btnReset.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnReset.UseVisualStyleBackColor = False
        '
        'btnRegister
        '
        Me.btnRegister.BackColor = System.Drawing.Color.ForestGreen
        Me.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRegister.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRegister.ForeColor = System.Drawing.Color.White
        Me.btnRegister.Image = CType(resources.GetObject("btnRegister.Image"), System.Drawing.Image)
        Me.btnRegister.Location = New System.Drawing.Point(95, 410)
        Me.btnRegister.Name = "btnRegister"
        Me.btnRegister.Size = New System.Drawing.Size(145, 46)
        Me.btnRegister.TabIndex = 13
        Me.btnRegister.Text = "Register"
        Me.btnRegister.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnRegister.UseVisualStyleBackColor = False
        '
        'FrmRegister
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.ClientSize = New System.Drawing.Size(828, 645)
        Me.Controls.Add(Me.Guna2CustomGradientPanel1)
        Me.Controls.Add(Me.LinkLabel1)
        Me.Controls.Add(Me.lblReadyAkun)
        Me.Controls.Add(Me.pnlTitle)
        Me.Controls.Add(Me.pnlRegister)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "FrmRegister"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmRegister"
        Me.pnlRegister.ResumeLayout(False)
        Me.pnlRegister.PerformLayout()
        Me.pnlTitle.ResumeLayout(False)
        Me.Guna2CustomGradientPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pnlRegister As Panel
    Friend WithEvents pnlTitle As Guna.UI2.WinForms.Guna2CustomGradientPanel
    Friend WithEvents lblTitle As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblNamaLengkap As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblKonfirmasi As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtAlamatLengkap As TextBox
    Friend WithEvents txtNamaLengkap As TextBox
    Friend WithEvents chkPasswordRegis As CheckBox
    Friend WithEvents txtKonfirmasi As TextBox
    Friend WithEvents btnRegister As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents lblReadyAkun As Label
    Friend WithEvents LinkLabel1 As LinkLabel
    Friend WithEvents txtNomorTelepon As TextBox
    Friend WithEvents Guna2CustomGradientPanel1 As Guna.UI2.WinForms.Guna2CustomGradientPanel
    Friend WithEvents Guna2HtmlLabel1 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel8 As Guna.UI2.WinForms.Guna2HtmlLabel
End Class
