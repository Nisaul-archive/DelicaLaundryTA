<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReportOrder
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmReportOrder))
        Me.pnlSidebar = New Guna.UI2.WinForms.Guna2CustomGradientPanel()
        Me.btnAntarJemput = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2Button7 = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2ImageButton1 = New Guna.UI2.WinForms.Guna2ImageButton()
        Me.btnLogout = New Guna.UI2.WinForms.Guna2TileButton()
        Me.Guna2Button6 = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2Button5 = New Guna.UI2.WinForms.Guna2Button()
        Me.btnMasterUser = New Guna.UI2.WinForms.Guna2Button()
        Me.btnMasterService = New Guna.UI2.WinForms.Guna2Button()
        Me.btnMasterCustomer = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2Button1 = New Guna.UI2.WinForms.Guna2Button()
        Me.pnlContent = New Guna.UI2.WinForms.Guna2CustomGradientPanel()
        Me.TabLaporan = New System.Windows.Forms.TabControl()
        Me.tabPesanan = New System.Windows.Forms.TabPage()
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblTotalPendapatan = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.lblTotalPendapatanText = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel14 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.btnCetakLaporan = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.dgvLaporanPesanan = New System.Windows.Forms.DataGridView()
        Me.Guna2Panel2 = New Guna.UI2.WinForms.Guna2Panel()
        Me.cboStatusPesanan = New System.Windows.Forms.ComboBox()
        Me.Guna2HtmlLabel5 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.dtpTanggalAkhir = New System.Windows.Forms.DateTimePicker()
        Me.btnResetFilter = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.cboPeriode = New System.Windows.Forms.ComboBox()
        Me.dtpTanggalMulai = New System.Windows.Forms.DateTimePicker()
        Me.Guna2HtmlLabel4 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel1 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel10 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.btnTampilkanLaporan = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.tabPembayaran = New System.Windows.Forms.TabPage()
        Me.Guna2Panel7 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblLaporanPembayaran = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel22 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel23 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2GradientButton5 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.dgvLaporanPembayaran = New System.Windows.Forms.DataGridView()
        Me.Guna2Panel6 = New Guna.UI2.WinForms.Guna2Panel()
        Me.ComboBox3 = New System.Windows.Forms.ComboBox()
        Me.Guna2HtmlLabel17 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.DateTimePicker3 = New System.Windows.Forms.DateTimePicker()
        Me.Guna2GradientButton3 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.ComboBox4 = New System.Windows.Forms.ComboBox()
        Me.DateTimePicker4 = New System.Windows.Forms.DateTimePicker()
        Me.Guna2HtmlLabel18 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel19 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel20 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2GradientButton4 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.tabAntarJemput = New System.Windows.Forms.TabPage()
        Me.Guna2Panel9 = New Guna.UI2.WinForms.Guna2Panel()
        Me.lblTotalAntarJemput = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel28 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel29 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2GradientButton8 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.dgvLaporanAntarJemput = New System.Windows.Forms.DataGridView()
        Me.Guna2Panel8 = New Guna.UI2.WinForms.Guna2Panel()
        Me.ComboBox5 = New System.Windows.Forms.ComboBox()
        Me.Guna2HtmlLabel21 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.DateTimePicker5 = New System.Windows.Forms.DateTimePicker()
        Me.Guna2GradientButton6 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.ComboBox6 = New System.Windows.Forms.ComboBox()
        Me.DateTimePicker6 = New System.Windows.Forms.DateTimePicker()
        Me.Guna2HtmlLabel24 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel25 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel26 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2GradientButton7 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.tabLayanan = New System.Windows.Forms.TabPage()
        Me.lblTotalLayanan = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2HtmlLabel33 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel34 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel35 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2GradientButton11 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.dgvLaporanLayanan = New System.Windows.Forms.DataGridView()
        Me.Guna2Panel10 = New Guna.UI2.WinForms.Guna2Panel()
        Me.ComboBox7 = New System.Windows.Forms.ComboBox()
        Me.Guna2HtmlLabel27 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.DateTimePicker7 = New System.Windows.Forms.DateTimePicker()
        Me.Guna2GradientButton9 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.ComboBox8 = New System.Windows.Forms.ComboBox()
        Me.DateTimePicker8 = New System.Windows.Forms.DateTimePicker()
        Me.Guna2HtmlLabel30 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel31 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel32 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2GradientButton10 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.Guna2CustomGradientPanel1 = New Guna.UI2.WinForms.Guna2CustomGradientPanel()
        Me.Guna2HtmlLabel2 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel3 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.lblTitleOrder = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2Panel3 = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2HtmlLabel6 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel7 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel8 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2GradientButton1 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Guna2Panel4 = New Guna.UI2.WinForms.Guna2Panel()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.Guna2HtmlLabel9 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Guna2GradientButton2 = New Guna.UI2.WinForms.Guna2GradientButton()
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        Me.DateTimePicker2 = New System.Windows.Forms.DateTimePicker()
        Me.Guna2HtmlLabel11 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel12 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel13 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.Guna2Panel5 = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2HtmlLabel15 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel16 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.pnlSidebar.SuspendLayout()
        Me.pnlContent.SuspendLayout()
        Me.TabLaporan.SuspendLayout()
        Me.tabPesanan.SuspendLayout()
        Me.Guna2Panel1.SuspendLayout()
        CType(Me.dgvLaporanPesanan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2Panel2.SuspendLayout()
        Me.tabPembayaran.SuspendLayout()
        Me.Guna2Panel7.SuspendLayout()
        CType(Me.dgvLaporanPembayaran, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2Panel6.SuspendLayout()
        Me.tabAntarJemput.SuspendLayout()
        Me.Guna2Panel9.SuspendLayout()
        CType(Me.dgvLaporanAntarJemput, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2Panel8.SuspendLayout()
        Me.tabLayanan.SuspendLayout()
        Me.lblTotalLayanan.SuspendLayout()
        CType(Me.dgvLaporanLayanan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2Panel10.SuspendLayout()
        Me.Guna2CustomGradientPanel1.SuspendLayout()
        Me.Guna2Panel3.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2Panel4.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.Guna2Panel5.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlSidebar
        '
        Me.pnlSidebar.Controls.Add(Me.btnAntarJemput)
        Me.pnlSidebar.Controls.Add(Me.Guna2Button7)
        Me.pnlSidebar.Controls.Add(Me.Guna2ImageButton1)
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlSidebar.Controls.Add(Me.Guna2Button6)
        Me.pnlSidebar.Controls.Add(Me.Guna2Button5)
        Me.pnlSidebar.Controls.Add(Me.btnMasterUser)
        Me.pnlSidebar.Controls.Add(Me.btnMasterService)
        Me.pnlSidebar.Controls.Add(Me.btnMasterCustomer)
        Me.pnlSidebar.Controls.Add(Me.Guna2Button1)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.pnlSidebar.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(203, Byte), Integer))
        Me.pnlSidebar.FillColor3 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlSidebar.FillColor4 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(200, 694)
        Me.pnlSidebar.TabIndex = 1
        '
        'btnAntarJemput
        '
        Me.btnAntarJemput.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btnAntarJemput.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnAntarJemput.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnAntarJemput.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnAntarJemput.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnAntarJemput.FillColor = System.Drawing.Color.Transparent
        Me.btnAntarJemput.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAntarJemput.ForeColor = System.Drawing.Color.White
        Me.btnAntarJemput.Location = New System.Drawing.Point(0, 443)
        Me.btnAntarJemput.Name = "btnAntarJemput"
        Me.btnAntarJemput.PressedColor = System.Drawing.Color.LightSkyBlue
        Me.btnAntarJemput.Size = New System.Drawing.Size(200, 45)
        Me.btnAntarJemput.TabIndex = 10
        Me.btnAntarJemput.Text = "Antar-Jemput"
        Me.btnAntarJemput.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'Guna2Button7
        '
        Me.Guna2Button7.BackColor = System.Drawing.Color.CornflowerBlue
        Me.Guna2Button7.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button7.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button7.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2Button7.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2Button7.FillColor = System.Drawing.Color.Transparent
        Me.Guna2Button7.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2Button7.ForeColor = System.Drawing.Color.White
        Me.Guna2Button7.Location = New System.Drawing.Point(1, 494)
        Me.Guna2Button7.Name = "Guna2Button7"
        Me.Guna2Button7.PressedColor = System.Drawing.Color.LightSkyBlue
        Me.Guna2Button7.Size = New System.Drawing.Size(200, 45)
        Me.Guna2Button7.TabIndex = 9
        Me.Guna2Button7.Text = "Laporan"
        Me.Guna2Button7.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'Guna2ImageButton1
        '
        Me.Guna2ImageButton1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ImageButton1.CheckedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.Guna2ImageButton1.HoverState.ImageSize = New System.Drawing.Size(64, 64)
        Me.Guna2ImageButton1.Image = CType(resources.GetObject("Guna2ImageButton1.Image"), System.Drawing.Image)
        Me.Guna2ImageButton1.ImageOffset = New System.Drawing.Point(0, 0)
        Me.Guna2ImageButton1.ImageRotate = 0!
        Me.Guna2ImageButton1.ImageSize = New System.Drawing.Size(120, 120)
        Me.Guna2ImageButton1.Location = New System.Drawing.Point(19, 0)
        Me.Guna2ImageButton1.Name = "Guna2ImageButton1"
        Me.Guna2ImageButton1.PressedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.Guna2ImageButton1.Size = New System.Drawing.Size(166, 122)
        Me.Guna2ImageButton1.TabIndex = 7
        '
        'btnLogout
        '
        Me.btnLogout.AutoRoundedCorners = True
        Me.btnLogout.BackColor = System.Drawing.Color.Red
        Me.btnLogout.BorderColor = System.Drawing.Color.Transparent
        Me.btnLogout.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnLogout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnLogout.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnLogout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btnLogout.FillColor = System.Drawing.Color.Transparent
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLogout.ForeColor = System.Drawing.Color.Black
        Me.btnLogout.Location = New System.Drawing.Point(0, 649)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(200, 45)
        Me.btnLogout.TabIndex = 6
        Me.btnLogout.Text = "Logout"
        '
        'Guna2Button6
        '
        Me.Guna2Button6.BackColor = System.Drawing.Color.CornflowerBlue
        Me.Guna2Button6.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button6.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button6.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2Button6.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2Button6.FillColor = System.Drawing.Color.Transparent
        Me.Guna2Button6.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2Button6.ForeColor = System.Drawing.Color.White
        Me.Guna2Button6.Location = New System.Drawing.Point(0, 393)
        Me.Guna2Button6.Name = "Guna2Button6"
        Me.Guna2Button6.PressedColor = System.Drawing.Color.LightSkyBlue
        Me.Guna2Button6.Size = New System.Drawing.Size(200, 45)
        Me.Guna2Button6.TabIndex = 5
        Me.Guna2Button6.Text = "Pembayaran"
        Me.Guna2Button6.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'Guna2Button5
        '
        Me.Guna2Button5.BackColor = System.Drawing.Color.CornflowerBlue
        Me.Guna2Button5.BorderColor = System.Drawing.Color.Transparent
        Me.Guna2Button5.BorderRadius = 30
        Me.Guna2Button5.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button5.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button5.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2Button5.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2Button5.FillColor = System.Drawing.Color.Transparent
        Me.Guna2Button5.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Guna2Button5.ForeColor = System.Drawing.Color.White
        Me.Guna2Button5.Location = New System.Drawing.Point(1, 341)
        Me.Guna2Button5.Name = "Guna2Button5"
        Me.Guna2Button5.PressedColor = System.Drawing.Color.LightSkyBlue
        Me.Guna2Button5.Size = New System.Drawing.Size(200, 45)
        Me.Guna2Button5.TabIndex = 4
        Me.Guna2Button5.Text = "Transaksi Pesanan"
        Me.Guna2Button5.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'btnMasterUser
        '
        Me.btnMasterUser.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btnMasterUser.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnMasterUser.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnMasterUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnMasterUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnMasterUser.FillColor = System.Drawing.Color.Transparent
        Me.btnMasterUser.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMasterUser.ForeColor = System.Drawing.Color.White
        Me.btnMasterUser.Location = New System.Drawing.Point(1, 290)
        Me.btnMasterUser.Name = "btnMasterUser"
        Me.btnMasterUser.PressedColor = System.Drawing.Color.LightSkyBlue
        Me.btnMasterUser.Size = New System.Drawing.Size(200, 45)
        Me.btnMasterUser.TabIndex = 3
        Me.btnMasterUser.Text = "Master Pengguna"
        Me.btnMasterUser.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'btnMasterService
        '
        Me.btnMasterService.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btnMasterService.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnMasterService.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnMasterService.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnMasterService.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnMasterService.FillColor = System.Drawing.Color.Transparent
        Me.btnMasterService.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMasterService.ForeColor = System.Drawing.Color.White
        Me.btnMasterService.Location = New System.Drawing.Point(1, 239)
        Me.btnMasterService.Name = "btnMasterService"
        Me.btnMasterService.PressedColor = System.Drawing.Color.LightSkyBlue
        Me.btnMasterService.Size = New System.Drawing.Size(200, 45)
        Me.btnMasterService.TabIndex = 2
        Me.btnMasterService.Text = "Master Layanan"
        Me.btnMasterService.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'btnMasterCustomer
        '
        Me.btnMasterCustomer.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btnMasterCustomer.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnMasterCustomer.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnMasterCustomer.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnMasterCustomer.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnMasterCustomer.FillColor = System.Drawing.Color.Transparent
        Me.btnMasterCustomer.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMasterCustomer.ForeColor = System.Drawing.Color.White
        Me.btnMasterCustomer.Location = New System.Drawing.Point(1, 187)
        Me.btnMasterCustomer.Name = "btnMasterCustomer"
        Me.btnMasterCustomer.PressedColor = System.Drawing.Color.LightSkyBlue
        Me.btnMasterCustomer.Size = New System.Drawing.Size(200, 45)
        Me.btnMasterCustomer.TabIndex = 1
        Me.btnMasterCustomer.Text = "Master Pelanggan"
        Me.btnMasterCustomer.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'Guna2Button1
        '
        Me.Guna2Button1.BackColor = System.Drawing.Color.CornflowerBlue
        Me.Guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2Button1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2Button1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2Button1.ForeColor = System.Drawing.Color.White
        Me.Guna2Button1.Location = New System.Drawing.Point(0, 136)
        Me.Guna2Button1.Name = "Guna2Button1"
        Me.Guna2Button1.PressedColor = System.Drawing.Color.LightSkyBlue
        Me.Guna2Button1.Size = New System.Drawing.Size(200, 45)
        Me.Guna2Button1.TabIndex = 0
        Me.Guna2Button1.Text = "Dashboard"
        Me.Guna2Button1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'pnlContent
        '
        Me.pnlContent.Controls.Add(Me.TabLaporan)
        Me.pnlContent.Controls.Add(Me.Guna2CustomGradientPanel1)
        Me.pnlContent.Controls.Add(Me.lblTitleOrder)
        Me.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlContent.FillColor = System.Drawing.Color.LightSkyBlue
        Me.pnlContent.FillColor4 = System.Drawing.Color.LightSkyBlue
        Me.pnlContent.Location = New System.Drawing.Point(200, 0)
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Size = New System.Drawing.Size(978, 694)
        Me.pnlContent.TabIndex = 16
        '
        'TabLaporan
        '
        Me.TabLaporan.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TabLaporan.Controls.Add(Me.tabPesanan)
        Me.TabLaporan.Controls.Add(Me.tabPembayaran)
        Me.TabLaporan.Controls.Add(Me.tabAntarJemput)
        Me.TabLaporan.Controls.Add(Me.tabLayanan)
        Me.TabLaporan.Location = New System.Drawing.Point(7, 124)
        Me.TabLaporan.Name = "TabLaporan"
        Me.TabLaporan.SelectedIndex = 0
        Me.TabLaporan.Size = New System.Drawing.Size(968, 567)
        Me.TabLaporan.TabIndex = 0
        '
        'tabPesanan
        '
        Me.tabPesanan.Controls.Add(Me.Guna2Panel1)
        Me.tabPesanan.Controls.Add(Me.dgvLaporanPesanan)
        Me.tabPesanan.Controls.Add(Me.Guna2Panel2)
        Me.tabPesanan.Location = New System.Drawing.Point(4, 29)
        Me.tabPesanan.Name = "tabPesanan"
        Me.tabPesanan.Padding = New System.Windows.Forms.Padding(3)
        Me.tabPesanan.Size = New System.Drawing.Size(960, 534)
        Me.tabPesanan.TabIndex = 0
        Me.tabPesanan.Text = "Laporan Pesanan"
        Me.tabPesanan.UseVisualStyleBackColor = True
        '
        'Guna2Panel1
        '
        Me.Guna2Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2Panel1.Controls.Add(Me.lblTotalPendapatan)
        Me.Guna2Panel1.Controls.Add(Me.lblTotalPendapatanText)
        Me.Guna2Panel1.Controls.Add(Me.Guna2HtmlLabel14)
        Me.Guna2Panel1.Controls.Add(Me.btnCetakLaporan)
        Me.Guna2Panel1.Location = New System.Drawing.Point(3, 464)
        Me.Guna2Panel1.Name = "Guna2Panel1"
        Me.Guna2Panel1.Size = New System.Drawing.Size(954, 64)
        Me.Guna2Panel1.TabIndex = 31
        '
        'lblTotalPendapatan
        '
        Me.lblTotalPendapatan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTotalPendapatan.AutoSize = False
        Me.lblTotalPendapatan.BackColor = System.Drawing.Color.Transparent
        Me.lblTotalPendapatan.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalPendapatan.ForeColor = System.Drawing.Color.Black
        Me.lblTotalPendapatan.Location = New System.Drawing.Point(690, 8)
        Me.lblTotalPendapatan.Name = "lblTotalPendapatan"
        Me.lblTotalPendapatan.Size = New System.Drawing.Size(160, 40)
        Me.lblTotalPendapatan.TabIndex = 34
        Me.lblTotalPendapatan.Text = "Rp. 0,00"
        Me.lblTotalPendapatan.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblTotalPendapatanText
        '
        Me.lblTotalPendapatanText.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTotalPendapatanText.AutoSize = False
        Me.lblTotalPendapatanText.BackColor = System.Drawing.Color.Transparent
        Me.lblTotalPendapatanText.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalPendapatanText.ForeColor = System.Drawing.Color.Black
        Me.lblTotalPendapatanText.Location = New System.Drawing.Point(440, 8)
        Me.lblTotalPendapatanText.Name = "lblTotalPendapatanText"
        Me.lblTotalPendapatanText.Size = New System.Drawing.Size(240, 40)
        Me.lblTotalPendapatanText.TabIndex = 33
        Me.lblTotalPendapatanText.Text = "Total Pendapatan"
        Me.lblTotalPendapatanText.TextAlignment = System.Drawing.ContentAlignment.MiddleRight
        '
        'Guna2HtmlLabel14
        '
        Me.Guna2HtmlLabel14.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel14.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel14.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel14.Location = New System.Drawing.Point(133, 24)
        Me.Guna2HtmlLabel14.Name = "Guna2HtmlLabel14"
        Me.Guna2HtmlLabel14.Size = New System.Drawing.Size(3, 2)
        Me.Guna2HtmlLabel14.TabIndex = 32
        Me.Guna2HtmlLabel14.Text = Nothing
        '
        'btnCetakLaporan
        '
        Me.btnCetakLaporan.BorderRadius = 8
        Me.btnCetakLaporan.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnCetakLaporan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnCetakLaporan.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCetakLaporan.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnCetakLaporan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnCetakLaporan.FillColor = System.Drawing.Color.Chartreuse
        Me.btnCetakLaporan.FillColor2 = System.Drawing.Color.Chartreuse
        Me.btnCetakLaporan.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCetakLaporan.ForeColor = System.Drawing.Color.Black
        Me.btnCetakLaporan.Image = CType(resources.GetObject("btnCetakLaporan.Image"), System.Drawing.Image)
        Me.btnCetakLaporan.Location = New System.Drawing.Point(10, 5)
        Me.btnCetakLaporan.Name = "btnCetakLaporan"
        Me.btnCetakLaporan.Size = New System.Drawing.Size(272, 47)
        Me.btnCetakLaporan.TabIndex = 17
        Me.btnCetakLaporan.Text = "Cetak Laporan"
        Me.btnCetakLaporan.TextOffset = New System.Drawing.Point(2, -2)
        '
        'dgvLaporanPesanan
        '
        Me.dgvLaporanPesanan.AllowUserToAddRows = False
        Me.dgvLaporanPesanan.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvLaporanPesanan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLaporanPesanan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLaporanPesanan.Location = New System.Drawing.Point(3, 121)
        Me.dgvLaporanPesanan.MultiSelect = False
        Me.dgvLaporanPesanan.Name = "dgvLaporanPesanan"
        Me.dgvLaporanPesanan.ReadOnly = True
        Me.dgvLaporanPesanan.RowHeadersWidth = 62
        Me.dgvLaporanPesanan.RowTemplate.Height = 28
        Me.dgvLaporanPesanan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLaporanPesanan.Size = New System.Drawing.Size(954, 340)
        Me.dgvLaporanPesanan.TabIndex = 13
        '
        'Guna2Panel2
        '
        Me.Guna2Panel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2Panel2.AutoSize = True
        Me.Guna2Panel2.BackColor = System.Drawing.Color.CornflowerBlue
        Me.Guna2Panel2.Controls.Add(Me.cboStatusPesanan)
        Me.Guna2Panel2.Controls.Add(Me.Guna2HtmlLabel5)
        Me.Guna2Panel2.Controls.Add(Me.dtpTanggalAkhir)
        Me.Guna2Panel2.Controls.Add(Me.btnResetFilter)
        Me.Guna2Panel2.Controls.Add(Me.cboPeriode)
        Me.Guna2Panel2.Controls.Add(Me.dtpTanggalMulai)
        Me.Guna2Panel2.Controls.Add(Me.Guna2HtmlLabel4)
        Me.Guna2Panel2.Controls.Add(Me.Guna2HtmlLabel1)
        Me.Guna2Panel2.Controls.Add(Me.Guna2HtmlLabel10)
        Me.Guna2Panel2.Controls.Add(Me.btnTampilkanLaporan)
        Me.Guna2Panel2.Location = New System.Drawing.Point(5, 6)
        Me.Guna2Panel2.Name = "Guna2Panel2"
        Me.Guna2Panel2.Size = New System.Drawing.Size(955, 109)
        Me.Guna2Panel2.TabIndex = 12
        '
        'cboStatusPesanan
        '
        Me.cboStatusPesanan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStatusPesanan.FormattingEnabled = True
        Me.cboStatusPesanan.Location = New System.Drawing.Point(724, 19)
        Me.cboStatusPesanan.Name = "cboStatusPesanan"
        Me.cboStatusPesanan.Size = New System.Drawing.Size(121, 28)
        Me.cboStatusPesanan.TabIndex = 29
        '
        'Guna2HtmlLabel5
        '
        Me.Guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel5.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel5.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel5.Location = New System.Drawing.Point(607, 19)
        Me.Guna2HtmlLabel5.Name = "Guna2HtmlLabel5"
        Me.Guna2HtmlLabel5.Size = New System.Drawing.Size(111, 23)
        Me.Guna2HtmlLabel5.TabIndex = 28
        Me.Guna2HtmlLabel5.Text = "Status Pesanan"
        '
        'dtpTanggalAkhir
        '
        Me.dtpTanggalAkhir.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTanggalAkhir.Location = New System.Drawing.Point(459, 19)
        Me.dtpTanggalAkhir.Name = "dtpTanggalAkhir"
        Me.dtpTanggalAkhir.Size = New System.Drawing.Size(138, 26)
        Me.dtpTanggalAkhir.TabIndex = 27
        Me.dtpTanggalAkhir.Value = New Date(2026, 11, 1, 0, 0, 0, 0)
        '
        'btnResetFilter
        '
        Me.btnResetFilter.BorderRadius = 8
        Me.btnResetFilter.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnResetFilter.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnResetFilter.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnResetFilter.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnResetFilter.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnResetFilter.FillColor = System.Drawing.Color.LightGray
        Me.btnResetFilter.FillColor2 = System.Drawing.Color.LightGray
        Me.btnResetFilter.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnResetFilter.ForeColor = System.Drawing.Color.Black
        Me.btnResetFilter.Image = CType(resources.GetObject("btnResetFilter.Image"), System.Drawing.Image)
        Me.btnResetFilter.Location = New System.Drawing.Point(281, 60)
        Me.btnResetFilter.Name = "btnResetFilter"
        Me.btnResetFilter.Size = New System.Drawing.Size(135, 37)
        Me.btnResetFilter.TabIndex = 20
        Me.btnResetFilter.Text = "Reset"
        Me.btnResetFilter.TextOffset = New System.Drawing.Point(2, -2)
        '
        'cboPeriode
        '
        Me.cboPeriode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPeriode.FormattingEnabled = True
        Me.cboPeriode.Location = New System.Drawing.Point(80, 18)
        Me.cboPeriode.Name = "cboPeriode"
        Me.cboPeriode.Size = New System.Drawing.Size(121, 28)
        Me.cboPeriode.TabIndex = 26
        '
        'dtpTanggalMulai
        '
        Me.dtpTanggalMulai.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTanggalMulai.Location = New System.Drawing.Point(251, 19)
        Me.dtpTanggalMulai.Name = "dtpTanggalMulai"
        Me.dtpTanggalMulai.Size = New System.Drawing.Size(138, 26)
        Me.dtpTanggalMulai.TabIndex = 25
        Me.dtpTanggalMulai.Value = New Date(2026, 11, 1, 0, 0, 0, 0)
        '
        'Guna2HtmlLabel4
        '
        Me.Guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel4.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel4.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel4.Location = New System.Drawing.Point(397, 20)
        Me.Guna2HtmlLabel4.Name = "Guna2HtmlLabel4"
        Me.Guna2HtmlLabel4.Size = New System.Drawing.Size(56, 23)
        Me.Guna2HtmlLabel4.TabIndex = 24
        Me.Guna2HtmlLabel4.Text = "Sampai"
        '
        'Guna2HtmlLabel1
        '
        Me.Guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel1.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel1.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel1.Location = New System.Drawing.Point(213, 19)
        Me.Guna2HtmlLabel1.Name = "Guna2HtmlLabel1"
        Me.Guna2HtmlLabel1.Size = New System.Drawing.Size(32, 23)
        Me.Guna2HtmlLabel1.TabIndex = 23
        Me.Guna2HtmlLabel1.Text = "Dari"
        '
        'Guna2HtmlLabel10
        '
        Me.Guna2HtmlLabel10.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel10.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel10.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel10.Location = New System.Drawing.Point(14, 19)
        Me.Guna2HtmlLabel10.Name = "Guna2HtmlLabel10"
        Me.Guna2HtmlLabel10.Size = New System.Drawing.Size(60, 23)
        Me.Guna2HtmlLabel10.TabIndex = 21
        Me.Guna2HtmlLabel10.Text = "Periode"
        '
        'btnTampilkanLaporan
        '
        Me.btnTampilkanLaporan.BorderRadius = 10
        Me.btnTampilkanLaporan.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnTampilkanLaporan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnTampilkanLaporan.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnTampilkanLaporan.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnTampilkanLaporan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnTampilkanLaporan.FillColor = System.Drawing.Color.Chartreuse
        Me.btnTampilkanLaporan.FillColor2 = System.Drawing.Color.Chartreuse
        Me.btnTampilkanLaporan.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTampilkanLaporan.ForeColor = System.Drawing.Color.Black
        Me.btnTampilkanLaporan.Location = New System.Drawing.Point(80, 60)
        Me.btnTampilkanLaporan.Name = "btnTampilkanLaporan"
        Me.btnTampilkanLaporan.Size = New System.Drawing.Size(188, 37)
        Me.btnTampilkanLaporan.TabIndex = 21
        Me.btnTampilkanLaporan.Text = "Tampilkan laporan"
        Me.btnTampilkanLaporan.TextOffset = New System.Drawing.Point(0, -2)
        '
        'tabPembayaran
        '
        Me.tabPembayaran.Controls.Add(Me.Guna2Panel7)
        Me.tabPembayaran.Controls.Add(Me.dgvLaporanPembayaran)
        Me.tabPembayaran.Controls.Add(Me.Guna2Panel6)
        Me.tabPembayaran.Location = New System.Drawing.Point(4, 29)
        Me.tabPembayaran.Name = "tabPembayaran"
        Me.tabPembayaran.Padding = New System.Windows.Forms.Padding(3)
        Me.tabPembayaran.Size = New System.Drawing.Size(960, 534)
        Me.tabPembayaran.TabIndex = 1
        Me.tabPembayaran.Text = "Laporan Pembayaran"
        Me.tabPembayaran.UseVisualStyleBackColor = True
        '
        'Guna2Panel7
        '
        Me.Guna2Panel7.Controls.Add(Me.lblLaporanPembayaran)
        Me.Guna2Panel7.Controls.Add(Me.Guna2HtmlLabel22)
        Me.Guna2Panel7.Controls.Add(Me.Guna2HtmlLabel23)
        Me.Guna2Panel7.Controls.Add(Me.Guna2GradientButton5)
        Me.Guna2Panel7.Location = New System.Drawing.Point(6, 416)
        Me.Guna2Panel7.Name = "Guna2Panel7"
        Me.Guna2Panel7.Size = New System.Drawing.Size(865, 56)
        Me.Guna2Panel7.TabIndex = 32
        '
        'lblLaporanPembayaran
        '
        Me.lblLaporanPembayaran.BackColor = System.Drawing.Color.Transparent
        Me.lblLaporanPembayaran.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLaporanPembayaran.ForeColor = System.Drawing.Color.Black
        Me.lblLaporanPembayaran.Location = New System.Drawing.Point(659, 3)
        Me.lblLaporanPembayaran.Name = "lblLaporanPembayaran"
        Me.lblLaporanPembayaran.Size = New System.Drawing.Size(97, 34)
        Me.lblLaporanPembayaran.TabIndex = 34
        Me.lblLaporanPembayaran.Text = "Rp. 0,00"
        '
        'Guna2HtmlLabel22
        '
        Me.Guna2HtmlLabel22.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel22.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel22.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel22.Location = New System.Drawing.Point(447, 3)
        Me.Guna2HtmlLabel22.Name = "Guna2HtmlLabel22"
        Me.Guna2HtmlLabel22.Size = New System.Drawing.Size(196, 34)
        Me.Guna2HtmlLabel22.TabIndex = 33
        Me.Guna2HtmlLabel22.Text = "Total Pendapatan"
        '
        'Guna2HtmlLabel23
        '
        Me.Guna2HtmlLabel23.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel23.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel23.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel23.Location = New System.Drawing.Point(133, 24)
        Me.Guna2HtmlLabel23.Name = "Guna2HtmlLabel23"
        Me.Guna2HtmlLabel23.Size = New System.Drawing.Size(3, 2)
        Me.Guna2HtmlLabel23.TabIndex = 32
        Me.Guna2HtmlLabel23.Text = Nothing
        '
        'Guna2GradientButton5
        '
        Me.Guna2GradientButton5.BorderRadius = 8
        Me.Guna2GradientButton5.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton5.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton5.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton5.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton5.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2GradientButton5.FillColor = System.Drawing.Color.Chartreuse
        Me.Guna2GradientButton5.FillColor2 = System.Drawing.Color.Chartreuse
        Me.Guna2GradientButton5.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton5.ForeColor = System.Drawing.Color.Black
        Me.Guna2GradientButton5.Image = CType(resources.GetObject("Guna2GradientButton5.Image"), System.Drawing.Image)
        Me.Guna2GradientButton5.Location = New System.Drawing.Point(10, 5)
        Me.Guna2GradientButton5.Name = "Guna2GradientButton5"
        Me.Guna2GradientButton5.Size = New System.Drawing.Size(272, 47)
        Me.Guna2GradientButton5.TabIndex = 17
        Me.Guna2GradientButton5.Text = "Cetak Laporan"
        Me.Guna2GradientButton5.TextOffset = New System.Drawing.Point(2, -2)
        '
        'dgvLaporanPembayaran
        '
        Me.dgvLaporanPembayaran.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLaporanPembayaran.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLaporanPembayaran.Location = New System.Drawing.Point(3, 121)
        Me.dgvLaporanPembayaran.MultiSelect = False
        Me.dgvLaporanPembayaran.Name = "dgvLaporanPembayaran"
        Me.dgvLaporanPembayaran.ReadOnly = True
        Me.dgvLaporanPembayaran.RowHeadersWidth = 62
        Me.dgvLaporanPembayaran.RowTemplate.Height = 28
        Me.dgvLaporanPembayaran.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLaporanPembayaran.Size = New System.Drawing.Size(868, 290)
        Me.dgvLaporanPembayaran.TabIndex = 14
        '
        'Guna2Panel6
        '
        Me.Guna2Panel6.BackColor = System.Drawing.Color.CornflowerBlue
        Me.Guna2Panel6.Controls.Add(Me.ComboBox3)
        Me.Guna2Panel6.Controls.Add(Me.Guna2HtmlLabel17)
        Me.Guna2Panel6.Controls.Add(Me.DateTimePicker3)
        Me.Guna2Panel6.Controls.Add(Me.Guna2GradientButton3)
        Me.Guna2Panel6.Controls.Add(Me.ComboBox4)
        Me.Guna2Panel6.Controls.Add(Me.DateTimePicker4)
        Me.Guna2Panel6.Controls.Add(Me.Guna2HtmlLabel18)
        Me.Guna2Panel6.Controls.Add(Me.Guna2HtmlLabel19)
        Me.Guna2Panel6.Controls.Add(Me.Guna2HtmlLabel20)
        Me.Guna2Panel6.Controls.Add(Me.Guna2GradientButton4)
        Me.Guna2Panel6.Location = New System.Drawing.Point(5, 6)
        Me.Guna2Panel6.Name = "Guna2Panel6"
        Me.Guna2Panel6.Size = New System.Drawing.Size(866, 109)
        Me.Guna2Panel6.TabIndex = 13
        '
        'ComboBox3
        '
        Me.ComboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox3.FormattingEnabled = True
        Me.ComboBox3.Location = New System.Drawing.Point(724, 19)
        Me.ComboBox3.Name = "ComboBox3"
        Me.ComboBox3.Size = New System.Drawing.Size(121, 28)
        Me.ComboBox3.TabIndex = 29
        '
        'Guna2HtmlLabel17
        '
        Me.Guna2HtmlLabel17.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel17.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel17.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel17.Location = New System.Drawing.Point(656, 22)
        Me.Guna2HtmlLabel17.Name = "Guna2HtmlLabel17"
        Me.Guna2HtmlLabel17.Size = New System.Drawing.Size(62, 23)
        Me.Guna2HtmlLabel17.TabIndex = 28
        Me.Guna2HtmlLabel17.Text = "Metode"
        '
        'DateTimePicker3
        '
        Me.DateTimePicker3.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker3.Location = New System.Drawing.Point(459, 19)
        Me.DateTimePicker3.Name = "DateTimePicker3"
        Me.DateTimePicker3.Size = New System.Drawing.Size(138, 26)
        Me.DateTimePicker3.TabIndex = 27
        Me.DateTimePicker3.Value = New Date(2026, 11, 1, 0, 0, 0, 0)
        '
        'Guna2GradientButton3
        '
        Me.Guna2GradientButton3.BorderRadius = 8
        Me.Guna2GradientButton3.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton3.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton3.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton3.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton3.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2GradientButton3.FillColor = System.Drawing.Color.LightGray
        Me.Guna2GradientButton3.FillColor2 = System.Drawing.Color.LightGray
        Me.Guna2GradientButton3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton3.ForeColor = System.Drawing.Color.Black
        Me.Guna2GradientButton3.Image = CType(resources.GetObject("Guna2GradientButton3.Image"), System.Drawing.Image)
        Me.Guna2GradientButton3.Location = New System.Drawing.Point(281, 60)
        Me.Guna2GradientButton3.Name = "Guna2GradientButton3"
        Me.Guna2GradientButton3.Size = New System.Drawing.Size(135, 37)
        Me.Guna2GradientButton3.TabIndex = 20
        Me.Guna2GradientButton3.Text = "Reset"
        Me.Guna2GradientButton3.TextOffset = New System.Drawing.Point(2, -2)
        '
        'ComboBox4
        '
        Me.ComboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox4.FormattingEnabled = True
        Me.ComboBox4.Location = New System.Drawing.Point(80, 18)
        Me.ComboBox4.Name = "ComboBox4"
        Me.ComboBox4.Size = New System.Drawing.Size(121, 28)
        Me.ComboBox4.TabIndex = 26
        '
        'DateTimePicker4
        '
        Me.DateTimePicker4.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker4.Location = New System.Drawing.Point(251, 19)
        Me.DateTimePicker4.Name = "DateTimePicker4"
        Me.DateTimePicker4.Size = New System.Drawing.Size(138, 26)
        Me.DateTimePicker4.TabIndex = 25
        Me.DateTimePicker4.Value = New Date(2026, 11, 1, 0, 0, 0, 0)
        '
        'Guna2HtmlLabel18
        '
        Me.Guna2HtmlLabel18.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel18.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel18.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel18.Location = New System.Drawing.Point(397, 20)
        Me.Guna2HtmlLabel18.Name = "Guna2HtmlLabel18"
        Me.Guna2HtmlLabel18.Size = New System.Drawing.Size(56, 23)
        Me.Guna2HtmlLabel18.TabIndex = 24
        Me.Guna2HtmlLabel18.Text = "Sampai"
        '
        'Guna2HtmlLabel19
        '
        Me.Guna2HtmlLabel19.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel19.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel19.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel19.Location = New System.Drawing.Point(213, 19)
        Me.Guna2HtmlLabel19.Name = "Guna2HtmlLabel19"
        Me.Guna2HtmlLabel19.Size = New System.Drawing.Size(32, 23)
        Me.Guna2HtmlLabel19.TabIndex = 23
        Me.Guna2HtmlLabel19.Text = "Dari"
        '
        'Guna2HtmlLabel20
        '
        Me.Guna2HtmlLabel20.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel20.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel20.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel20.Location = New System.Drawing.Point(14, 19)
        Me.Guna2HtmlLabel20.Name = "Guna2HtmlLabel20"
        Me.Guna2HtmlLabel20.Size = New System.Drawing.Size(60, 23)
        Me.Guna2HtmlLabel20.TabIndex = 21
        Me.Guna2HtmlLabel20.Text = "Periode"
        '
        'Guna2GradientButton4
        '
        Me.Guna2GradientButton4.BorderRadius = 10
        Me.Guna2GradientButton4.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton4.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton4.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton4.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton4.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2GradientButton4.FillColor = System.Drawing.Color.Chartreuse
        Me.Guna2GradientButton4.FillColor2 = System.Drawing.Color.Chartreuse
        Me.Guna2GradientButton4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton4.ForeColor = System.Drawing.Color.Black
        Me.Guna2GradientButton4.Location = New System.Drawing.Point(80, 60)
        Me.Guna2GradientButton4.Name = "Guna2GradientButton4"
        Me.Guna2GradientButton4.Size = New System.Drawing.Size(188, 37)
        Me.Guna2GradientButton4.TabIndex = 21
        Me.Guna2GradientButton4.Text = "Tampilkan laporan"
        Me.Guna2GradientButton4.TextOffset = New System.Drawing.Point(0, -2)
        '
        'tabAntarJemput
        '
        Me.tabAntarJemput.Controls.Add(Me.Guna2Panel9)
        Me.tabAntarJemput.Controls.Add(Me.dgvLaporanAntarJemput)
        Me.tabAntarJemput.Controls.Add(Me.Guna2Panel8)
        Me.tabAntarJemput.Location = New System.Drawing.Point(4, 29)
        Me.tabAntarJemput.Name = "tabAntarJemput"
        Me.tabAntarJemput.Size = New System.Drawing.Size(960, 534)
        Me.tabAntarJemput.TabIndex = 2
        Me.tabAntarJemput.Text = "Laporan Delivery"
        Me.tabAntarJemput.UseVisualStyleBackColor = True
        '
        'Guna2Panel9
        '
        Me.Guna2Panel9.Controls.Add(Me.lblTotalAntarJemput)
        Me.Guna2Panel9.Controls.Add(Me.Guna2HtmlLabel28)
        Me.Guna2Panel9.Controls.Add(Me.Guna2HtmlLabel29)
        Me.Guna2Panel9.Controls.Add(Me.Guna2GradientButton8)
        Me.Guna2Panel9.Location = New System.Drawing.Point(5, 420)
        Me.Guna2Panel9.Name = "Guna2Panel9"
        Me.Guna2Panel9.Size = New System.Drawing.Size(865, 56)
        Me.Guna2Panel9.TabIndex = 33
        '
        'lblTotalAntarJemput
        '
        Me.lblTotalAntarJemput.BackColor = System.Drawing.Color.Transparent
        Me.lblTotalAntarJemput.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalAntarJemput.ForeColor = System.Drawing.Color.Black
        Me.lblTotalAntarJemput.Location = New System.Drawing.Point(659, 3)
        Me.lblTotalAntarJemput.Name = "lblTotalAntarJemput"
        Me.lblTotalAntarJemput.Size = New System.Drawing.Size(97, 34)
        Me.lblTotalAntarJemput.TabIndex = 34
        Me.lblTotalAntarJemput.Text = "Rp. 0,00"
        '
        'Guna2HtmlLabel28
        '
        Me.Guna2HtmlLabel28.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel28.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel28.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel28.Location = New System.Drawing.Point(447, 3)
        Me.Guna2HtmlLabel28.Name = "Guna2HtmlLabel28"
        Me.Guna2HtmlLabel28.Size = New System.Drawing.Size(196, 34)
        Me.Guna2HtmlLabel28.TabIndex = 33
        Me.Guna2HtmlLabel28.Text = "Total Pendapatan"
        '
        'Guna2HtmlLabel29
        '
        Me.Guna2HtmlLabel29.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel29.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel29.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel29.Location = New System.Drawing.Point(133, 24)
        Me.Guna2HtmlLabel29.Name = "Guna2HtmlLabel29"
        Me.Guna2HtmlLabel29.Size = New System.Drawing.Size(3, 2)
        Me.Guna2HtmlLabel29.TabIndex = 32
        Me.Guna2HtmlLabel29.Text = Nothing
        '
        'Guna2GradientButton8
        '
        Me.Guna2GradientButton8.BorderRadius = 8
        Me.Guna2GradientButton8.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton8.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton8.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton8.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton8.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2GradientButton8.FillColor = System.Drawing.Color.Chartreuse
        Me.Guna2GradientButton8.FillColor2 = System.Drawing.Color.Chartreuse
        Me.Guna2GradientButton8.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton8.ForeColor = System.Drawing.Color.Black
        Me.Guna2GradientButton8.Image = CType(resources.GetObject("Guna2GradientButton8.Image"), System.Drawing.Image)
        Me.Guna2GradientButton8.Location = New System.Drawing.Point(10, 5)
        Me.Guna2GradientButton8.Name = "Guna2GradientButton8"
        Me.Guna2GradientButton8.Size = New System.Drawing.Size(272, 47)
        Me.Guna2GradientButton8.TabIndex = 17
        Me.Guna2GradientButton8.Text = "Cetak Laporan"
        Me.Guna2GradientButton8.TextOffset = New System.Drawing.Point(2, -2)
        '
        'dgvLaporanAntarJemput
        '
        Me.dgvLaporanAntarJemput.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLaporanAntarJemput.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLaporanAntarJemput.Location = New System.Drawing.Point(4, 123)
        Me.dgvLaporanAntarJemput.MultiSelect = False
        Me.dgvLaporanAntarJemput.Name = "dgvLaporanAntarJemput"
        Me.dgvLaporanAntarJemput.ReadOnly = True
        Me.dgvLaporanAntarJemput.RowHeadersWidth = 62
        Me.dgvLaporanAntarJemput.RowTemplate.Height = 28
        Me.dgvLaporanAntarJemput.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLaporanAntarJemput.Size = New System.Drawing.Size(868, 290)
        Me.dgvLaporanAntarJemput.TabIndex = 15
        '
        'Guna2Panel8
        '
        Me.Guna2Panel8.BackColor = System.Drawing.Color.CornflowerBlue
        Me.Guna2Panel8.Controls.Add(Me.ComboBox5)
        Me.Guna2Panel8.Controls.Add(Me.Guna2HtmlLabel21)
        Me.Guna2Panel8.Controls.Add(Me.DateTimePicker5)
        Me.Guna2Panel8.Controls.Add(Me.Guna2GradientButton6)
        Me.Guna2Panel8.Controls.Add(Me.ComboBox6)
        Me.Guna2Panel8.Controls.Add(Me.DateTimePicker6)
        Me.Guna2Panel8.Controls.Add(Me.Guna2HtmlLabel24)
        Me.Guna2Panel8.Controls.Add(Me.Guna2HtmlLabel25)
        Me.Guna2Panel8.Controls.Add(Me.Guna2HtmlLabel26)
        Me.Guna2Panel8.Controls.Add(Me.Guna2GradientButton7)
        Me.Guna2Panel8.Location = New System.Drawing.Point(5, 8)
        Me.Guna2Panel8.Name = "Guna2Panel8"
        Me.Guna2Panel8.Size = New System.Drawing.Size(866, 109)
        Me.Guna2Panel8.TabIndex = 14
        '
        'ComboBox5
        '
        Me.ComboBox5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox5.FormattingEnabled = True
        Me.ComboBox5.Location = New System.Drawing.Point(724, 19)
        Me.ComboBox5.Name = "ComboBox5"
        Me.ComboBox5.Size = New System.Drawing.Size(121, 28)
        Me.ComboBox5.TabIndex = 29
        '
        'Guna2HtmlLabel21
        '
        Me.Guna2HtmlLabel21.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel21.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel21.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel21.Location = New System.Drawing.Point(680, 22)
        Me.Guna2HtmlLabel21.Name = "Guna2HtmlLabel21"
        Me.Guna2HtmlLabel21.Size = New System.Drawing.Size(38, 23)
        Me.Guna2HtmlLabel21.TabIndex = 28
        Me.Guna2HtmlLabel21.Text = "Jenis"
        '
        'DateTimePicker5
        '
        Me.DateTimePicker5.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker5.Location = New System.Drawing.Point(459, 19)
        Me.DateTimePicker5.Name = "DateTimePicker5"
        Me.DateTimePicker5.Size = New System.Drawing.Size(138, 26)
        Me.DateTimePicker5.TabIndex = 27
        Me.DateTimePicker5.Value = New Date(2026, 11, 1, 0, 0, 0, 0)
        '
        'Guna2GradientButton6
        '
        Me.Guna2GradientButton6.BorderRadius = 8
        Me.Guna2GradientButton6.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton6.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton6.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton6.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton6.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2GradientButton6.FillColor = System.Drawing.Color.LightGray
        Me.Guna2GradientButton6.FillColor2 = System.Drawing.Color.LightGray
        Me.Guna2GradientButton6.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton6.ForeColor = System.Drawing.Color.Black
        Me.Guna2GradientButton6.Image = CType(resources.GetObject("Guna2GradientButton6.Image"), System.Drawing.Image)
        Me.Guna2GradientButton6.Location = New System.Drawing.Point(281, 60)
        Me.Guna2GradientButton6.Name = "Guna2GradientButton6"
        Me.Guna2GradientButton6.Size = New System.Drawing.Size(135, 37)
        Me.Guna2GradientButton6.TabIndex = 20
        Me.Guna2GradientButton6.Text = "Reset"
        Me.Guna2GradientButton6.TextOffset = New System.Drawing.Point(2, -2)
        '
        'ComboBox6
        '
        Me.ComboBox6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox6.FormattingEnabled = True
        Me.ComboBox6.Location = New System.Drawing.Point(80, 18)
        Me.ComboBox6.Name = "ComboBox6"
        Me.ComboBox6.Size = New System.Drawing.Size(121, 28)
        Me.ComboBox6.TabIndex = 26
        '
        'DateTimePicker6
        '
        Me.DateTimePicker6.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker6.Location = New System.Drawing.Point(251, 19)
        Me.DateTimePicker6.Name = "DateTimePicker6"
        Me.DateTimePicker6.Size = New System.Drawing.Size(138, 26)
        Me.DateTimePicker6.TabIndex = 25
        Me.DateTimePicker6.Value = New Date(2026, 11, 1, 0, 0, 0, 0)
        '
        'Guna2HtmlLabel24
        '
        Me.Guna2HtmlLabel24.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel24.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel24.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel24.Location = New System.Drawing.Point(397, 20)
        Me.Guna2HtmlLabel24.Name = "Guna2HtmlLabel24"
        Me.Guna2HtmlLabel24.Size = New System.Drawing.Size(56, 23)
        Me.Guna2HtmlLabel24.TabIndex = 24
        Me.Guna2HtmlLabel24.Text = "Sampai"
        '
        'Guna2HtmlLabel25
        '
        Me.Guna2HtmlLabel25.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel25.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel25.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel25.Location = New System.Drawing.Point(213, 19)
        Me.Guna2HtmlLabel25.Name = "Guna2HtmlLabel25"
        Me.Guna2HtmlLabel25.Size = New System.Drawing.Size(32, 23)
        Me.Guna2HtmlLabel25.TabIndex = 23
        Me.Guna2HtmlLabel25.Text = "Dari"
        '
        'Guna2HtmlLabel26
        '
        Me.Guna2HtmlLabel26.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel26.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel26.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel26.Location = New System.Drawing.Point(14, 19)
        Me.Guna2HtmlLabel26.Name = "Guna2HtmlLabel26"
        Me.Guna2HtmlLabel26.Size = New System.Drawing.Size(60, 23)
        Me.Guna2HtmlLabel26.TabIndex = 21
        Me.Guna2HtmlLabel26.Text = "Periode"
        '
        'Guna2GradientButton7
        '
        Me.Guna2GradientButton7.BorderRadius = 10
        Me.Guna2GradientButton7.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton7.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton7.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton7.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton7.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2GradientButton7.FillColor = System.Drawing.Color.Chartreuse
        Me.Guna2GradientButton7.FillColor2 = System.Drawing.Color.Chartreuse
        Me.Guna2GradientButton7.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton7.ForeColor = System.Drawing.Color.Black
        Me.Guna2GradientButton7.Location = New System.Drawing.Point(80, 60)
        Me.Guna2GradientButton7.Name = "Guna2GradientButton7"
        Me.Guna2GradientButton7.Size = New System.Drawing.Size(188, 37)
        Me.Guna2GradientButton7.TabIndex = 21
        Me.Guna2GradientButton7.Text = "Tampilkan laporan"
        Me.Guna2GradientButton7.TextOffset = New System.Drawing.Point(0, -2)
        '
        'tabLayanan
        '
        Me.tabLayanan.Controls.Add(Me.lblTotalLayanan)
        Me.tabLayanan.Controls.Add(Me.dgvLaporanLayanan)
        Me.tabLayanan.Controls.Add(Me.Guna2Panel10)
        Me.tabLayanan.Location = New System.Drawing.Point(4, 29)
        Me.tabLayanan.Name = "tabLayanan"
        Me.tabLayanan.Size = New System.Drawing.Size(960, 534)
        Me.tabLayanan.TabIndex = 3
        Me.tabLayanan.Text = "Laporan Layanan"
        Me.tabLayanan.UseVisualStyleBackColor = True
        '
        'lblTotalLayanan
        '
        Me.lblTotalLayanan.Controls.Add(Me.Guna2HtmlLabel33)
        Me.lblTotalLayanan.Controls.Add(Me.Guna2HtmlLabel34)
        Me.lblTotalLayanan.Controls.Add(Me.Guna2HtmlLabel35)
        Me.lblTotalLayanan.Controls.Add(Me.Guna2GradientButton11)
        Me.lblTotalLayanan.Location = New System.Drawing.Point(7, 413)
        Me.lblTotalLayanan.Name = "lblTotalLayanan"
        Me.lblTotalLayanan.Size = New System.Drawing.Size(865, 56)
        Me.lblTotalLayanan.TabIndex = 34
        '
        'Guna2HtmlLabel33
        '
        Me.Guna2HtmlLabel33.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel33.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel33.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel33.Location = New System.Drawing.Point(659, 3)
        Me.Guna2HtmlLabel33.Name = "Guna2HtmlLabel33"
        Me.Guna2HtmlLabel33.Size = New System.Drawing.Size(97, 34)
        Me.Guna2HtmlLabel33.TabIndex = 34
        Me.Guna2HtmlLabel33.Text = "Rp. 0,00"
        '
        'Guna2HtmlLabel34
        '
        Me.Guna2HtmlLabel34.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel34.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel34.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel34.Location = New System.Drawing.Point(447, 3)
        Me.Guna2HtmlLabel34.Name = "Guna2HtmlLabel34"
        Me.Guna2HtmlLabel34.Size = New System.Drawing.Size(196, 34)
        Me.Guna2HtmlLabel34.TabIndex = 33
        Me.Guna2HtmlLabel34.Text = "Total Pendapatan"
        '
        'Guna2HtmlLabel35
        '
        Me.Guna2HtmlLabel35.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel35.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel35.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel35.Location = New System.Drawing.Point(133, 24)
        Me.Guna2HtmlLabel35.Name = "Guna2HtmlLabel35"
        Me.Guna2HtmlLabel35.Size = New System.Drawing.Size(3, 2)
        Me.Guna2HtmlLabel35.TabIndex = 32
        Me.Guna2HtmlLabel35.Text = Nothing
        '
        'Guna2GradientButton11
        '
        Me.Guna2GradientButton11.BorderRadius = 8
        Me.Guna2GradientButton11.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton11.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton11.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton11.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton11.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2GradientButton11.FillColor = System.Drawing.Color.Chartreuse
        Me.Guna2GradientButton11.FillColor2 = System.Drawing.Color.Chartreuse
        Me.Guna2GradientButton11.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton11.ForeColor = System.Drawing.Color.Black
        Me.Guna2GradientButton11.Image = CType(resources.GetObject("Guna2GradientButton11.Image"), System.Drawing.Image)
        Me.Guna2GradientButton11.Location = New System.Drawing.Point(10, 5)
        Me.Guna2GradientButton11.Name = "Guna2GradientButton11"
        Me.Guna2GradientButton11.Size = New System.Drawing.Size(272, 47)
        Me.Guna2GradientButton11.TabIndex = 17
        Me.Guna2GradientButton11.Text = "Cetak Laporan"
        Me.Guna2GradientButton11.TextOffset = New System.Drawing.Point(2, -2)
        '
        'dgvLaporanLayanan
        '
        Me.dgvLaporanLayanan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLaporanLayanan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvLaporanLayanan.Location = New System.Drawing.Point(6, 118)
        Me.dgvLaporanLayanan.MultiSelect = False
        Me.dgvLaporanLayanan.Name = "dgvLaporanLayanan"
        Me.dgvLaporanLayanan.ReadOnly = True
        Me.dgvLaporanLayanan.RowHeadersWidth = 62
        Me.dgvLaporanLayanan.RowTemplate.Height = 28
        Me.dgvLaporanLayanan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLaporanLayanan.Size = New System.Drawing.Size(868, 290)
        Me.dgvLaporanLayanan.TabIndex = 16
        '
        'Guna2Panel10
        '
        Me.Guna2Panel10.BackColor = System.Drawing.Color.CornflowerBlue
        Me.Guna2Panel10.Controls.Add(Me.ComboBox7)
        Me.Guna2Panel10.Controls.Add(Me.Guna2HtmlLabel27)
        Me.Guna2Panel10.Controls.Add(Me.DateTimePicker7)
        Me.Guna2Panel10.Controls.Add(Me.Guna2GradientButton9)
        Me.Guna2Panel10.Controls.Add(Me.ComboBox8)
        Me.Guna2Panel10.Controls.Add(Me.DateTimePicker8)
        Me.Guna2Panel10.Controls.Add(Me.Guna2HtmlLabel30)
        Me.Guna2Panel10.Controls.Add(Me.Guna2HtmlLabel31)
        Me.Guna2Panel10.Controls.Add(Me.Guna2HtmlLabel32)
        Me.Guna2Panel10.Controls.Add(Me.Guna2GradientButton10)
        Me.Guna2Panel10.Location = New System.Drawing.Point(6, 6)
        Me.Guna2Panel10.Name = "Guna2Panel10"
        Me.Guna2Panel10.Size = New System.Drawing.Size(866, 109)
        Me.Guna2Panel10.TabIndex = 15
        '
        'ComboBox7
        '
        Me.ComboBox7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox7.FormattingEnabled = True
        Me.ComboBox7.Location = New System.Drawing.Point(724, 19)
        Me.ComboBox7.Name = "ComboBox7"
        Me.ComboBox7.Size = New System.Drawing.Size(121, 28)
        Me.ComboBox7.TabIndex = 29
        '
        'Guna2HtmlLabel27
        '
        Me.Guna2HtmlLabel27.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel27.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel27.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel27.Location = New System.Drawing.Point(607, 19)
        Me.Guna2HtmlLabel27.Name = "Guna2HtmlLabel27"
        Me.Guna2HtmlLabel27.Size = New System.Drawing.Size(111, 23)
        Me.Guna2HtmlLabel27.TabIndex = 28
        Me.Guna2HtmlLabel27.Text = "Status Pesanan"
        '
        'DateTimePicker7
        '
        Me.DateTimePicker7.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker7.Location = New System.Drawing.Point(459, 19)
        Me.DateTimePicker7.Name = "DateTimePicker7"
        Me.DateTimePicker7.Size = New System.Drawing.Size(138, 26)
        Me.DateTimePicker7.TabIndex = 27
        Me.DateTimePicker7.Value = New Date(2026, 11, 1, 0, 0, 0, 0)
        '
        'Guna2GradientButton9
        '
        Me.Guna2GradientButton9.BorderRadius = 8
        Me.Guna2GradientButton9.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton9.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton9.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton9.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton9.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2GradientButton9.FillColor = System.Drawing.Color.LightGray
        Me.Guna2GradientButton9.FillColor2 = System.Drawing.Color.LightGray
        Me.Guna2GradientButton9.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton9.ForeColor = System.Drawing.Color.Black
        Me.Guna2GradientButton9.Image = CType(resources.GetObject("Guna2GradientButton9.Image"), System.Drawing.Image)
        Me.Guna2GradientButton9.Location = New System.Drawing.Point(281, 60)
        Me.Guna2GradientButton9.Name = "Guna2GradientButton9"
        Me.Guna2GradientButton9.Size = New System.Drawing.Size(135, 37)
        Me.Guna2GradientButton9.TabIndex = 20
        Me.Guna2GradientButton9.Text = "Reset"
        Me.Guna2GradientButton9.TextOffset = New System.Drawing.Point(2, -2)
        '
        'ComboBox8
        '
        Me.ComboBox8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox8.FormattingEnabled = True
        Me.ComboBox8.Location = New System.Drawing.Point(80, 18)
        Me.ComboBox8.Name = "ComboBox8"
        Me.ComboBox8.Size = New System.Drawing.Size(121, 28)
        Me.ComboBox8.TabIndex = 26
        '
        'DateTimePicker8
        '
        Me.DateTimePicker8.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker8.Location = New System.Drawing.Point(251, 19)
        Me.DateTimePicker8.Name = "DateTimePicker8"
        Me.DateTimePicker8.Size = New System.Drawing.Size(138, 26)
        Me.DateTimePicker8.TabIndex = 25
        Me.DateTimePicker8.Value = New Date(2026, 11, 1, 0, 0, 0, 0)
        '
        'Guna2HtmlLabel30
        '
        Me.Guna2HtmlLabel30.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel30.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel30.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel30.Location = New System.Drawing.Point(397, 20)
        Me.Guna2HtmlLabel30.Name = "Guna2HtmlLabel30"
        Me.Guna2HtmlLabel30.Size = New System.Drawing.Size(56, 23)
        Me.Guna2HtmlLabel30.TabIndex = 24
        Me.Guna2HtmlLabel30.Text = "Sampai"
        '
        'Guna2HtmlLabel31
        '
        Me.Guna2HtmlLabel31.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel31.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel31.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel31.Location = New System.Drawing.Point(213, 19)
        Me.Guna2HtmlLabel31.Name = "Guna2HtmlLabel31"
        Me.Guna2HtmlLabel31.Size = New System.Drawing.Size(32, 23)
        Me.Guna2HtmlLabel31.TabIndex = 23
        Me.Guna2HtmlLabel31.Text = "Dari"
        '
        'Guna2HtmlLabel32
        '
        Me.Guna2HtmlLabel32.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel32.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel32.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel32.Location = New System.Drawing.Point(14, 19)
        Me.Guna2HtmlLabel32.Name = "Guna2HtmlLabel32"
        Me.Guna2HtmlLabel32.Size = New System.Drawing.Size(60, 23)
        Me.Guna2HtmlLabel32.TabIndex = 21
        Me.Guna2HtmlLabel32.Text = "Periode"
        '
        'Guna2GradientButton10
        '
        Me.Guna2GradientButton10.BorderRadius = 10
        Me.Guna2GradientButton10.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton10.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton10.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton10.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton10.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2GradientButton10.FillColor = System.Drawing.Color.Chartreuse
        Me.Guna2GradientButton10.FillColor2 = System.Drawing.Color.Chartreuse
        Me.Guna2GradientButton10.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton10.ForeColor = System.Drawing.Color.Black
        Me.Guna2GradientButton10.Location = New System.Drawing.Point(80, 60)
        Me.Guna2GradientButton10.Name = "Guna2GradientButton10"
        Me.Guna2GradientButton10.Size = New System.Drawing.Size(188, 37)
        Me.Guna2GradientButton10.TabIndex = 21
        Me.Guna2GradientButton10.Text = "Tampilkan laporan"
        Me.Guna2GradientButton10.TextOffset = New System.Drawing.Point(0, -2)
        '
        'Guna2CustomGradientPanel1
        '
        Me.Guna2CustomGradientPanel1.Controls.Add(Me.Guna2HtmlLabel2)
        Me.Guna2CustomGradientPanel1.Controls.Add(Me.Guna2HtmlLabel3)
        Me.Guna2CustomGradientPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Guna2CustomGradientPanel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2CustomGradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Guna2CustomGradientPanel1.FillColor3 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2CustomGradientPanel1.FillColor4 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Guna2CustomGradientPanel1.Location = New System.Drawing.Point(0, 0)
        Me.Guna2CustomGradientPanel1.Name = "Guna2CustomGradientPanel1"
        Me.Guna2CustomGradientPanel1.Size = New System.Drawing.Size(978, 78)
        Me.Guna2CustomGradientPanel1.TabIndex = 12
        '
        'Guna2HtmlLabel2
        '
        Me.Guna2HtmlLabel2.AutoSize = False
        Me.Guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel2.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.Guna2HtmlLabel2.ForeColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel2.Location = New System.Drawing.Point(15, 8)
        Me.Guna2HtmlLabel2.Name = "Guna2HtmlLabel2"
        Me.Guna2HtmlLabel2.Size = New System.Drawing.Size(380, 38)
        Me.Guna2HtmlLabel2.TabIndex = 0
        Me.Guna2HtmlLabel2.Text = "DELICA LAUNDRY SERVICES"
        Me.Guna2HtmlLabel2.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Guna2HtmlLabel3
        '
        Me.Guna2HtmlLabel3.AutoSize = False
        Me.Guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Guna2HtmlLabel3.Location = New System.Drawing.Point(15, 46)
        Me.Guna2HtmlLabel3.Name = "Guna2HtmlLabel3"
        Me.Guna2HtmlLabel3.Size = New System.Drawing.Size(280, 25)
        Me.Guna2HtmlLabel3.TabIndex = 1
        Me.Guna2HtmlLabel3.Text = "Management System"
        Me.Guna2HtmlLabel3.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblTitleOrder
        '
        Me.lblTitleOrder.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTitleOrder.AutoSize = False
        Me.lblTitleOrder.BackColor = System.Drawing.Color.Transparent
        Me.lblTitleOrder.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitleOrder.Location = New System.Drawing.Point(0, 80)
        Me.lblTitleOrder.Name = "lblTitleOrder"
        Me.lblTitleOrder.Size = New System.Drawing.Size(978, 42)
        Me.lblTitleOrder.TabIndex = 2
        Me.lblTitleOrder.Text = "Laporan Delica Laundry"
        Me.lblTitleOrder.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Guna2Panel3
        '
        Me.Guna2Panel3.Controls.Add(Me.Guna2HtmlLabel6)
        Me.Guna2Panel3.Controls.Add(Me.Guna2HtmlLabel7)
        Me.Guna2Panel3.Controls.Add(Me.Guna2HtmlLabel8)
        Me.Guna2Panel3.Controls.Add(Me.Guna2GradientButton1)
        Me.Guna2Panel3.Location = New System.Drawing.Point(6, 417)
        Me.Guna2Panel3.Name = "Guna2Panel3"
        Me.Guna2Panel3.Size = New System.Drawing.Size(865, 56)
        Me.Guna2Panel3.TabIndex = 31
        '
        'Guna2HtmlLabel6
        '
        Me.Guna2HtmlLabel6.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel6.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel6.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel6.Location = New System.Drawing.Point(659, 3)
        Me.Guna2HtmlLabel6.Name = "Guna2HtmlLabel6"
        Me.Guna2HtmlLabel6.Size = New System.Drawing.Size(97, 34)
        Me.Guna2HtmlLabel6.TabIndex = 34
        Me.Guna2HtmlLabel6.Text = "Rp. 0,00"
        '
        'Guna2HtmlLabel7
        '
        Me.Guna2HtmlLabel7.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel7.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel7.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel7.Location = New System.Drawing.Point(447, 3)
        Me.Guna2HtmlLabel7.Name = "Guna2HtmlLabel7"
        Me.Guna2HtmlLabel7.Size = New System.Drawing.Size(196, 34)
        Me.Guna2HtmlLabel7.TabIndex = 33
        Me.Guna2HtmlLabel7.Text = "Total Pendapatan"
        '
        'Guna2HtmlLabel8
        '
        Me.Guna2HtmlLabel8.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel8.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel8.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel8.Location = New System.Drawing.Point(133, 24)
        Me.Guna2HtmlLabel8.Name = "Guna2HtmlLabel8"
        Me.Guna2HtmlLabel8.Size = New System.Drawing.Size(3, 2)
        Me.Guna2HtmlLabel8.TabIndex = 32
        Me.Guna2HtmlLabel8.Text = Nothing
        '
        'Guna2GradientButton1
        '
        Me.Guna2GradientButton1.BorderRadius = 8
        Me.Guna2GradientButton1.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton1.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton1.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2GradientButton1.FillColor = System.Drawing.Color.Chartreuse
        Me.Guna2GradientButton1.FillColor2 = System.Drawing.Color.Chartreuse
        Me.Guna2GradientButton1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton1.ForeColor = System.Drawing.Color.Black
        Me.Guna2GradientButton1.Image = CType(resources.GetObject("Guna2GradientButton1.Image"), System.Drawing.Image)
        Me.Guna2GradientButton1.Location = New System.Drawing.Point(10, 5)
        Me.Guna2GradientButton1.Name = "Guna2GradientButton1"
        Me.Guna2GradientButton1.Size = New System.Drawing.Size(272, 47)
        Me.Guna2GradientButton1.TabIndex = 17
        Me.Guna2GradientButton1.Text = "Cetak Laporan"
        Me.Guna2GradientButton1.TextOffset = New System.Drawing.Point(2, -2)
        '
        'DataGridView1
        '
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(3, 121)
        Me.DataGridView1.MultiSelect = False
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        Me.DataGridView1.RowHeadersWidth = 62
        Me.DataGridView1.RowTemplate.Height = 28
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(868, 290)
        Me.DataGridView1.TabIndex = 13
        '
        'Guna2Panel4
        '
        Me.Guna2Panel4.BackColor = System.Drawing.Color.CornflowerBlue
        Me.Guna2Panel4.Controls.Add(Me.ComboBox1)
        Me.Guna2Panel4.Controls.Add(Me.Guna2HtmlLabel9)
        Me.Guna2Panel4.Controls.Add(Me.DateTimePicker1)
        Me.Guna2Panel4.Controls.Add(Me.Guna2GradientButton2)
        Me.Guna2Panel4.Controls.Add(Me.ComboBox2)
        Me.Guna2Panel4.Controls.Add(Me.DateTimePicker2)
        Me.Guna2Panel4.Controls.Add(Me.Guna2HtmlLabel11)
        Me.Guna2Panel4.Controls.Add(Me.Guna2HtmlLabel12)
        Me.Guna2Panel4.Controls.Add(Me.Guna2HtmlLabel13)
        Me.Guna2Panel4.Location = New System.Drawing.Point(0, 0)
        Me.Guna2Panel4.Name = "Guna2Panel4"
        Me.Guna2Panel4.Size = New System.Drawing.Size(200, 100)
        Me.Guna2Panel4.TabIndex = 0
        '
        'ComboBox1
        '
        Me.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Location = New System.Drawing.Point(724, 19)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(121, 28)
        Me.ComboBox1.TabIndex = 29
        '
        'Guna2HtmlLabel9
        '
        Me.Guna2HtmlLabel9.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel9.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel9.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel9.Location = New System.Drawing.Point(607, 19)
        Me.Guna2HtmlLabel9.Name = "Guna2HtmlLabel9"
        Me.Guna2HtmlLabel9.Size = New System.Drawing.Size(111, 23)
        Me.Guna2HtmlLabel9.TabIndex = 28
        Me.Guna2HtmlLabel9.Text = "Status Pesanan"
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker1.Location = New System.Drawing.Point(459, 19)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(138, 26)
        Me.DateTimePicker1.TabIndex = 27
        Me.DateTimePicker1.Value = New Date(2026, 11, 1, 0, 0, 0, 0)
        '
        'Guna2GradientButton2
        '
        Me.Guna2GradientButton2.BorderRadius = 8
        Me.Guna2GradientButton2.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GradientButton2.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton2.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2GradientButton2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2GradientButton2.FillColor = System.Drawing.Color.LightGray
        Me.Guna2GradientButton2.FillColor2 = System.Drawing.Color.LightGray
        Me.Guna2GradientButton2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GradientButton2.ForeColor = System.Drawing.Color.Black
        Me.Guna2GradientButton2.Image = CType(resources.GetObject("Guna2GradientButton2.Image"), System.Drawing.Image)
        Me.Guna2GradientButton2.Location = New System.Drawing.Point(281, 60)
        Me.Guna2GradientButton2.Name = "Guna2GradientButton2"
        Me.Guna2GradientButton2.Size = New System.Drawing.Size(135, 37)
        Me.Guna2GradientButton2.TabIndex = 20
        Me.Guna2GradientButton2.Text = "Reset"
        Me.Guna2GradientButton2.TextOffset = New System.Drawing.Point(2, -2)
        '
        'ComboBox2
        '
        Me.ComboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Location = New System.Drawing.Point(80, 18)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(121, 28)
        Me.ComboBox2.TabIndex = 26
        '
        'DateTimePicker2
        '
        Me.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePicker2.Location = New System.Drawing.Point(251, 19)
        Me.DateTimePicker2.Name = "DateTimePicker2"
        Me.DateTimePicker2.Size = New System.Drawing.Size(138, 26)
        Me.DateTimePicker2.TabIndex = 25
        Me.DateTimePicker2.Value = New Date(2026, 11, 1, 0, 0, 0, 0)
        '
        'Guna2HtmlLabel11
        '
        Me.Guna2HtmlLabel11.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel11.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel11.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel11.Location = New System.Drawing.Point(397, 20)
        Me.Guna2HtmlLabel11.Name = "Guna2HtmlLabel11"
        Me.Guna2HtmlLabel11.Size = New System.Drawing.Size(56, 23)
        Me.Guna2HtmlLabel11.TabIndex = 24
        Me.Guna2HtmlLabel11.Text = "Sampai"
        '
        'Guna2HtmlLabel12
        '
        Me.Guna2HtmlLabel12.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel12.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel12.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel12.Location = New System.Drawing.Point(213, 19)
        Me.Guna2HtmlLabel12.Name = "Guna2HtmlLabel12"
        Me.Guna2HtmlLabel12.Size = New System.Drawing.Size(32, 23)
        Me.Guna2HtmlLabel12.TabIndex = 23
        Me.Guna2HtmlLabel12.Text = "Dari"
        '
        'Guna2HtmlLabel13
        '
        Me.Guna2HtmlLabel13.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel13.Font = New System.Drawing.Font("Segoe UI Semibold", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel13.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel13.Location = New System.Drawing.Point(14, 19)
        Me.Guna2HtmlLabel13.Name = "Guna2HtmlLabel13"
        Me.Guna2HtmlLabel13.Size = New System.Drawing.Size(60, 23)
        Me.Guna2HtmlLabel13.TabIndex = 21
        Me.Guna2HtmlLabel13.Text = "Periode"
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.Guna2Panel3)
        Me.TabPage1.Controls.Add(Me.DataGridView1)
        Me.TabPage1.Location = New System.Drawing.Point(0, 0)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Size = New System.Drawing.Size(200, 100)
        Me.TabPage1.TabIndex = 0
        '
        'Guna2Panel5
        '
        Me.Guna2Panel5.Controls.Add(Me.Guna2HtmlLabel15)
        Me.Guna2Panel5.Controls.Add(Me.Guna2HtmlLabel16)
        Me.Guna2Panel5.Location = New System.Drawing.Point(0, 0)
        Me.Guna2Panel5.Name = "Guna2Panel5"
        Me.Guna2Panel5.Size = New System.Drawing.Size(200, 100)
        Me.Guna2Panel5.TabIndex = 0
        '
        'Guna2HtmlLabel15
        '
        Me.Guna2HtmlLabel15.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel15.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel15.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel15.Location = New System.Drawing.Point(659, 3)
        Me.Guna2HtmlLabel15.Name = "Guna2HtmlLabel15"
        Me.Guna2HtmlLabel15.Size = New System.Drawing.Size(97, 34)
        Me.Guna2HtmlLabel15.TabIndex = 34
        Me.Guna2HtmlLabel15.Text = "Rp. 0,00"
        '
        'Guna2HtmlLabel16
        '
        Me.Guna2HtmlLabel16.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel16.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel16.ForeColor = System.Drawing.Color.Black
        Me.Guna2HtmlLabel16.Location = New System.Drawing.Point(447, 3)
        Me.Guna2HtmlLabel16.Name = "Guna2HtmlLabel16"
        Me.Guna2HtmlLabel16.Size = New System.Drawing.Size(196, 34)
        Me.Guna2HtmlLabel16.TabIndex = 33
        Me.Guna2HtmlLabel16.Text = "Total Pendapatan"
        '
        'TabPage2
        '
        Me.TabPage2.Location = New System.Drawing.Point(0, 0)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Size = New System.Drawing.Size(200, 100)
        Me.TabPage2.TabIndex = 0
        '
        'FrmReportOrder
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1178, 694)
        Me.Controls.Add(Me.pnlContent)
        Me.Controls.Add(Me.pnlSidebar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MinimumSize = New System.Drawing.Size(1100, 700)
        Me.Name = "FrmReportOrder"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmReportOrder"
        Me.pnlSidebar.ResumeLayout(False)
        Me.pnlContent.ResumeLayout(False)
        Me.TabLaporan.ResumeLayout(False)
        Me.tabPesanan.ResumeLayout(False)
        Me.tabPesanan.PerformLayout()
        Me.Guna2Panel1.ResumeLayout(False)
        Me.Guna2Panel1.PerformLayout()
        CType(Me.dgvLaporanPesanan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2Panel2.ResumeLayout(False)
        Me.Guna2Panel2.PerformLayout()
        Me.tabPembayaran.ResumeLayout(False)
        Me.Guna2Panel7.ResumeLayout(False)
        Me.Guna2Panel7.PerformLayout()
        CType(Me.dgvLaporanPembayaran, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2Panel6.ResumeLayout(False)
        Me.Guna2Panel6.PerformLayout()
        Me.tabAntarJemput.ResumeLayout(False)
        Me.Guna2Panel9.ResumeLayout(False)
        Me.Guna2Panel9.PerformLayout()
        CType(Me.dgvLaporanAntarJemput, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2Panel8.ResumeLayout(False)
        Me.Guna2Panel8.PerformLayout()
        Me.tabLayanan.ResumeLayout(False)
        Me.lblTotalLayanan.ResumeLayout(False)
        Me.lblTotalLayanan.PerformLayout()
        CType(Me.dgvLaporanLayanan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2Panel10.ResumeLayout(False)
        Me.Guna2Panel10.PerformLayout()
        Me.Guna2CustomGradientPanel1.ResumeLayout(False)
        Me.Guna2Panel3.ResumeLayout(False)
        Me.Guna2Panel3.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2Panel4.ResumeLayout(False)
        Me.Guna2Panel4.PerformLayout()
        Me.TabPage1.ResumeLayout(False)
        Me.Guna2Panel5.ResumeLayout(False)
        Me.Guna2Panel5.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlSidebar As Guna.UI2.WinForms.Guna2CustomGradientPanel
    Friend WithEvents btnAntarJemput As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2Button7 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2ImageButton1 As Guna.UI2.WinForms.Guna2ImageButton
    Friend WithEvents btnLogout As Guna.UI2.WinForms.Guna2TileButton
    Friend WithEvents Guna2Button6 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2Button5 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnMasterUser As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnMasterService As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnMasterCustomer As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2Button1 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents pnlContent As Guna.UI2.WinForms.Guna2CustomGradientPanel
    Friend WithEvents Guna2CustomGradientPanel1 As Guna.UI2.WinForms.Guna2CustomGradientPanel
    Friend WithEvents Guna2HtmlLabel2 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel3 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents lblTitleOrder As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents btnCetakLaporan As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents btnResetFilter As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents TabLaporan As TabControl
    Friend WithEvents tabPesanan As TabPage
    Friend WithEvents tabPembayaran As TabPage
    Friend WithEvents tabAntarJemput As TabPage
    Friend WithEvents tabLayanan As TabPage
    Friend WithEvents Guna2Panel2 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2HtmlLabel10 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents btnTampilkanLaporan As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2HtmlLabel1 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents cboPeriode As ComboBox
    Friend WithEvents dtpTanggalMulai As DateTimePicker
    Friend WithEvents Guna2HtmlLabel4 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents dtpTanggalAkhir As DateTimePicker
    Friend WithEvents cboStatusPesanan As ComboBox
    Friend WithEvents Guna2HtmlLabel5 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents dgvLaporanPesanan As DataGridView
    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblTotalPendapatan As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents lblTotalPendapatanText As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel14 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2Panel6 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents ComboBox3 As ComboBox
    Friend WithEvents Guna2HtmlLabel17 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents DateTimePicker3 As DateTimePicker
    Friend WithEvents Guna2GradientButton3 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents ComboBox4 As ComboBox
    Friend WithEvents DateTimePicker4 As DateTimePicker
    Friend WithEvents Guna2HtmlLabel18 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel19 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel20 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2GradientButton4 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents Guna2Panel3 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2HtmlLabel6 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel7 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel8 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2GradientButton1 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Guna2Panel4 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Guna2HtmlLabel9 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents Guna2GradientButton2 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents DateTimePicker2 As DateTimePicker
    Friend WithEvents Guna2HtmlLabel11 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel12 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel13 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents Guna2Panel5 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2HtmlLabel15 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel16 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents Guna2Panel7 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblLaporanPembayaran As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel22 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel23 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2GradientButton5 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents dgvLaporanPembayaran As DataGridView
    Friend WithEvents Guna2Panel9 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents lblTotalAntarJemput As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel28 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel29 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2GradientButton8 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents dgvLaporanAntarJemput As DataGridView
    Friend WithEvents Guna2Panel8 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents ComboBox5 As ComboBox
    Friend WithEvents Guna2HtmlLabel21 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents DateTimePicker5 As DateTimePicker
    Friend WithEvents Guna2GradientButton6 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents ComboBox6 As ComboBox
    Friend WithEvents DateTimePicker6 As DateTimePicker
    Friend WithEvents Guna2HtmlLabel24 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel25 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel26 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2GradientButton7 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents lblTotalLayanan As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2HtmlLabel33 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel34 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel35 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2GradientButton11 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents dgvLaporanLayanan As DataGridView
    Friend WithEvents Guna2Panel10 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents ComboBox7 As ComboBox
    Friend WithEvents Guna2HtmlLabel27 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents DateTimePicker7 As DateTimePicker
    Friend WithEvents Guna2GradientButton9 As Guna.UI2.WinForms.Guna2GradientButton
    Friend WithEvents ComboBox8 As ComboBox
    Friend WithEvents DateTimePicker8 As DateTimePicker
    Friend WithEvents Guna2HtmlLabel30 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel31 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel32 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2GradientButton10 As Guna.UI2.WinForms.Guna2GradientButton


    ' ==============================================
    ' SISTEM CETAK LAPORAN DELICA LAUNDRY
    ' Berlaku untuk semua halaman laporan
    ' ==============================================

    Private judulCetak As String = ""
    Private headerCetak As New List(Of String)
    Private lebarKolomCetak As New List(Of Integer)
    Private dataCetak As New List(Of List(Of String))

    Private indeksBarisCetak As Integer = 0
    Private nomorHalamanCetak As Integer = 1


    ' ==============================================
    ' FUNGSI UTAMA CETAK LAPORAN
    ' ==============================================


    Private Sub CetakDataLaporan(
    dgv As DataGridView,
    judul As String
)

        If dgv Is Nothing Then Return

        headerCetak.Clear()
        lebarKolomCetak.Clear()
        dataCetak.Clear()

        judulCetak = judul

        ' Mengambil semua kolom yang terlihat
        Dim daftarKolom As New List(Of DataGridViewColumn)

        For Each kolom As DataGridViewColumn In dgv.Columns
            If kolom.Visible Then
                daftarKolom.Add(kolom)
            End If
        Next

        ' Urutkan kolom sesuai tampilan DataGridView
        daftarKolom.Sort(
        Function(a, b) a.DisplayIndex.CompareTo(b.DisplayIndex)
    )

        If daftarKolom.Count = 0 Then
            MessageBox.Show(
            "Tidak ada kolom laporan untuk dicetak.",
            "Informasi",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
            Return
        End If

        ' Simpan nama dan lebar kolom
        For Each kolom As DataGridViewColumn In daftarKolom
            headerCetak.Add(kolom.HeaderText)
            lebarKolomCetak.Add(Math.Max(40, kolom.Width))
        Next

        ' Mengambil baris yang ditampilkan
        For Each baris As DataGridViewRow In dgv.Rows

            If baris.IsNewRow OrElse Not baris.Visible Then
                Continue For
            End If

            Dim isiBaris As New List(Of String)

            For Each kolom As DataGridViewColumn In daftarKolom

                Dim nilai As Object =
                baris.Cells(kolom.Index).FormattedValue

                Dim teksNilai As String = ""

                If nilai IsNot Nothing Then
                    teksNilai = nilai.ToString()
                End If

                isiBaris.Add(teksNilai)

            Next

            dataCetak.Add(isiBaris)

        Next

        If dataCetak.Count = 0 Then
            MessageBox.Show(
            "Tidak ada data laporan untuk dicetak.",
            "Informasi",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
            Return
        End If

        ' Reset halaman sebelum mencetak
        indeksBarisCetak = 0
        nomorHalamanCetak = 1

        Try
            Using dokumen As New System.Drawing.Printing.PrintDocument()

                dokumen.DocumentName = "Delica Laundry - " & judulCetak
                dokumen.DefaultPageSettings.Landscape = True

                dokumen.DefaultPageSettings.PaperSize =
                New System.Drawing.Printing.PaperSize(
                    "A4", 1169, 827
                )

                dokumen.DefaultPageSettings.Margins =
                New System.Drawing.Printing.Margins(
                    40, 40, 40, 40
                )

                ' Menghubungkan proses cetak
                AddHandler dokumen.PrintPage,
                AddressOf CetakHalamanLaporan

                ' Reset setiap kali dokumen dicetak/preview
                AddHandler dokumen.BeginPrint,
                Sub(s, args)
                    indeksBarisCetak = 0
                    nomorHalamanCetak = 1
                End Sub

                Using preview As New PrintPreviewDialog()

                    preview.Document = dokumen
                    preview.Text = "Print Preview - " & judulCetak
                    preview.WindowState = FormWindowState.Maximized
                    preview.UseAntiAlias = True

                    preview.ShowDialog(Me)

                End Using

                RemoveHandler dokumen.PrintPage,
                AddressOf CetakHalamanLaporan

            End Using

        Catch ex As Exception

            MessageBox.Show(
            "Gagal membuka Print Preview: " & ex.Message,
            "Kesalahan Cetak",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        )

        End Try

    End Sub



    ' ==============================================
    ' MENGGAMBAR HALAMAN CETAK
    ' ==============================================

    Private Sub CetakHalamanLaporan(
    sender As Object,
    e As System.Drawing.Printing.PrintPageEventArgs
)

        Dim g As Graphics = e.Graphics
        Dim area As Rectangle = e.MarginBounds

        Using fontJudul As New Font(
        "Arial", 15, FontStyle.Bold
    ),
    fontSubjudul As New Font(
        "Arial", 11, FontStyle.Bold
    ),
    fontIsi As New Font(
        "Arial", 8, FontStyle.Regular
    ),
    fontHeader As New Font(
        "Arial", 8, FontStyle.Bold
    ),
    pena As New Pen(Color.Gray)

            Dim y As Integer = area.Top

            ' HEADER PERUSAHAAN
            Dim formatTengah As New StringFormat()
            formatTengah.Alignment = StringAlignment.Center

            g.DrawString(
            "DELICA LAUNDRY SERVICES",
            fontJudul,
            Brushes.Black,
            New RectangleF(
                area.Left, y,
                area.Width, 30
            ),
            formatTengah
        )

            y += 32

            ' JUDUL LAPORAN
            g.DrawString(
            judulCetak.ToUpper(),
            fontSubjudul,
            Brushes.Black,
            New RectangleF(
                area.Left, y,
                area.Width, 25
            ),
            formatTengah
        )

            y += 30

            ' INFORMASI LAPORAN
            g.DrawString(
            "Tanggal Cetak: " &
            DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
            fontIsi,
            Brushes.Black,
            area.Left,
            y
        )

            y += 18

            g.DrawString(
            "Jumlah Data: " & dataCetak.Count.ToString(),
            fontIsi,
            Brushes.Black,
            area.Left,
            y
        )

            y += 25

            g.DrawLine(
            Pens.Black,
            area.Left, y,
            area.Right, y
        )

            y += 12

            ' HITUNG PROPORSI LEBAR KOLOM
            Dim totalLebar As Integer = 0

            For Each w As Integer In lebarKolomCetak
                totalLebar += w
            Next

            If totalLebar <= 0 Then Return

            Dim lebarCetak As New List(Of Integer)
            Dim sisaLebar As Integer = area.Width

            For i As Integer = 0 To lebarKolomCetak.Count - 1

                Dim w As Integer

                If i = lebarKolomCetak.Count - 1 Then

                    w = sisaLebar

                Else

                    w = CInt(
                    Math.Floor(
                        CDbl(lebarKolomCetak(i)) /
                        totalLebar * area.Width
                    )
                )

                    sisaLebar -= w

                End If

                lebarCetak.Add(w)

            Next

            ' FORMAT TEKS DALAM SEL
            Dim formatSel As New StringFormat()
            formatSel.Alignment = StringAlignment.Near
            formatSel.LineAlignment = StringAlignment.Center
            formatSel.Trimming = StringTrimming.EllipsisCharacter

            ' HEADER TABEL
            Dim x As Integer = area.Left
            Dim tinggiHeader As Integer = 32

            For i As Integer = 0 To headerCetak.Count - 1

                Dim kotak As New Rectangle(
                x, y,
                lebarCetak(i),
                tinggiHeader
            )

                g.FillRectangle(
                Brushes.LightGray,
                kotak
            )

                g.DrawRectangle(pena, kotak)

                Dim kotakTeks As New RectangleF(
                x + 4, y + 2,
                Math.Max(1, lebarCetak(i) - 8),
                tinggiHeader - 4
            )

                g.DrawString(
                headerCetak(i),
                fontHeader,
                Brushes.Black,
                kotakTeks,
                formatSel
            )

                x += lebarCetak(i)

            Next

            y += tinggiHeader

            ' ISI TABEL
            Dim batasBawah As Integer = area.Bottom - 35

            While indeksBarisCetak < dataCetak.Count

                Dim baris = dataCetak(indeksBarisCetak)
                Dim tinggiBaris As Integer = 26

                ' Sesuaikan tinggi dengan teks
                For i As Integer = 0 To baris.Count - 1

                    Dim ukuran As SizeF =
                    g.MeasureString(
                        baris(i),
                        fontIsi,
                        Math.Max(1, lebarCetak(i) - 8)
                    )

                    tinggiBaris = Math.Max(
                    tinggiBaris,
                    CInt(Math.Ceiling(ukuran.Height)) + 8
                )

                Next

                tinggiBaris = Math.Min(tinggiBaris, 120)

                ' Jika penuh, lanjut halaman berikutnya
                If y + tinggiBaris > batasBawah Then
                    Exit While
                End If

                x = area.Left

                For i As Integer = 0 To baris.Count - 1

                    Dim kotak As New Rectangle(
                    x, y,
                    lebarCetak(i),
                    tinggiBaris
                )

                    g.DrawRectangle(pena, kotak)

                    Dim kotakTeks As New RectangleF(
                    x + 4, y + 2,
                    Math.Max(1, lebarCetak(i) - 8),
                    tinggiBaris - 4
                )

                    g.DrawString(
                    baris(i),
                    fontIsi,
                    Brushes.Black,
                    kotakTeks,
                    formatSel
                )

                    x += lebarCetak(i)

                Next

                y += tinggiBaris
                indeksBarisCetak += 1

            End While

            ' FOOTER NOMOR HALAMAN
            g.DrawString(
            "Halaman " & nomorHalamanCetak.ToString(),
            fontIsi,
            Brushes.Black,
            area.Left,
            area.Bottom - 20
        )

            ' PAGINATION
            If indeksBarisCetak < dataCetak.Count Then

                e.HasMorePages = True
                nomorHalamanCetak += 1

            Else

                e.HasMorePages = False

            End If

        End Using

    End Sub

End Class
