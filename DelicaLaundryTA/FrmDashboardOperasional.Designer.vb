<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDashboardOperasional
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDashboardOperasional))
        Dim ChartArea16 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend16 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series16 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.pnlSidebarDashboardOperasional = New Guna.UI2.WinForms.Guna2CustomGradientPanel()
        Me.btnLogout = New Guna.UI2.WinForms.Guna2TileButton()
        Me.btnAntarJemput = New Guna.UI2.WinForms.Guna2Button()
        Me.btnLaporan = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2ImageButton1 = New Guna.UI2.WinForms.Guna2ImageButton()
        Me.btnPayment = New Guna.UI2.WinForms.Guna2Button()
        Me.btnTransaksi = New Guna.UI2.WinForms.Guna2Button()
        Me.btnMasterUser = New Guna.UI2.WinForms.Guna2Button()
        Me.btnMasterService = New Guna.UI2.WinForms.Guna2Button()
        Me.btnMasterCustomer = New Guna.UI2.WinForms.Guna2Button()
        Me.btnDashboard = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2CustomGradientPanel1 = New Guna.UI2.WinForms.Guna2CustomGradientPanel()
        Me.Guna2HtmlLabel1 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel8 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.pnlWorkspace = New System.Windows.Forms.Panel()
        Me.pnlPageHeading = New System.Windows.Forms.Panel()
        Me.lblPageHeading = New System.Windows.Forms.Label()
        Me.Guna2CustomGradientPanel2 = New Guna.UI2.WinForms.Guna2CustomGradientPanel()
        Me.Guna2HtmlLabel2 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.pnlFooter = New System.Windows.Forms.Panel()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.lblTanggal = New System.Windows.Forms.Label()
        Me.pnlAktivitas = New System.Windows.Forms.Panel()
        Me.lvAktivitas = New System.Windows.Forms.ListView()
        Me.pnlStatusPesanan = New System.Windows.Forms.Panel()
        Me.chrStatusPesanan = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.pnlCardPendapatan = New System.Windows.Forms.Panel()
        Me.lblPendapatan = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.pnlCardDelivery = New System.Windows.Forms.Panel()
        Me.lblAntarJemput = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.pnlCardSelesai = New System.Windows.Forms.Panel()
        Me.lblPesananSelesai = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.pnlCardPesanan = New System.Windows.Forms.Panel()
        Me.lblTotalPesanan = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Guna2HtmlLabel3 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.pnlSidebarDashboardOperasional.SuspendLayout()
        Me.Guna2CustomGradientPanel1.SuspendLayout()
        Me.pnlWorkspace.SuspendLayout()
        Me.pnlPageHeading.SuspendLayout()
        Me.Guna2CustomGradientPanel2.SuspendLayout()
        Me.pnlFooter.SuspendLayout()
        Me.pnlAktivitas.SuspendLayout()
        Me.pnlStatusPesanan.SuspendLayout()
        CType(Me.chrStatusPesanan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlCardPendapatan.SuspendLayout()
        Me.pnlCardDelivery.SuspendLayout()
        Me.pnlCardSelesai.SuspendLayout()
        Me.pnlCardPesanan.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlSidebarDashboardOperasional
        '
        Me.pnlSidebarDashboardOperasional.Controls.Add(Me.btnLogout)
        Me.pnlSidebarDashboardOperasional.Controls.Add(Me.btnAntarJemput)
        Me.pnlSidebarDashboardOperasional.Controls.Add(Me.btnLaporan)
        Me.pnlSidebarDashboardOperasional.Controls.Add(Me.Guna2ImageButton1)
        Me.pnlSidebarDashboardOperasional.Controls.Add(Me.btnPayment)
        Me.pnlSidebarDashboardOperasional.Controls.Add(Me.btnTransaksi)
        Me.pnlSidebarDashboardOperasional.Controls.Add(Me.btnMasterUser)
        Me.pnlSidebarDashboardOperasional.Controls.Add(Me.btnMasterService)
        Me.pnlSidebarDashboardOperasional.Controls.Add(Me.btnMasterCustomer)
        Me.pnlSidebarDashboardOperasional.Controls.Add(Me.btnDashboard)
        Me.pnlSidebarDashboardOperasional.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebarDashboardOperasional.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.pnlSidebarDashboardOperasional.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(92, Byte), Integer), CType(CType(203, Byte), Integer))
        Me.pnlSidebarDashboardOperasional.FillColor3 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlSidebarDashboardOperasional.FillColor4 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlSidebarDashboardOperasional.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebarDashboardOperasional.Name = "pnlSidebarDashboardOperasional"
        Me.pnlSidebarDashboardOperasional.Size = New System.Drawing.Size(200, 789)
        Me.pnlSidebarDashboardOperasional.TabIndex = 2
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
        Me.btnLogout.Location = New System.Drawing.Point(0, 744)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(200, 45)
        Me.btnLogout.TabIndex = 11
        Me.btnLogout.Text = "Logout"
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
        Me.btnAntarJemput.Location = New System.Drawing.Point(0, 445)
        Me.btnAntarJemput.Name = "btnAntarJemput"
        Me.btnAntarJemput.PressedColor = System.Drawing.Color.LightSkyBlue
        Me.btnAntarJemput.Size = New System.Drawing.Size(200, 45)
        Me.btnAntarJemput.TabIndex = 10
        Me.btnAntarJemput.Text = "Antar-Jemput"
        Me.btnAntarJemput.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'btnLaporan
        '
        Me.btnLaporan.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btnLaporan.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnLaporan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnLaporan.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnLaporan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnLaporan.FillColor = System.Drawing.Color.Transparent
        Me.btnLaporan.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnLaporan.ForeColor = System.Drawing.Color.White
        Me.btnLaporan.Location = New System.Drawing.Point(0, 495)
        Me.btnLaporan.Name = "btnLaporan"
        Me.btnLaporan.PressedColor = System.Drawing.Color.LightSkyBlue
        Me.btnLaporan.Size = New System.Drawing.Size(200, 45)
        Me.btnLaporan.TabIndex = 9
        Me.btnLaporan.Text = "Laporan"
        Me.btnLaporan.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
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
        Me.Guna2ImageButton1.Location = New System.Drawing.Point(26, 8)
        Me.Guna2ImageButton1.Name = "Guna2ImageButton1"
        Me.Guna2ImageButton1.PressedState.ImageSize = New System.Drawing.Size(64, 64)
        Me.Guna2ImageButton1.Size = New System.Drawing.Size(144, 111)
        Me.Guna2ImageButton1.TabIndex = 7
        '
        'btnPayment
        '
        Me.btnPayment.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btnPayment.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnPayment.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnPayment.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnPayment.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnPayment.FillColor = System.Drawing.Color.Transparent
        Me.btnPayment.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPayment.ForeColor = System.Drawing.Color.White
        Me.btnPayment.Location = New System.Drawing.Point(0, 393)
        Me.btnPayment.Name = "btnPayment"
        Me.btnPayment.PressedColor = System.Drawing.Color.LightSkyBlue
        Me.btnPayment.Size = New System.Drawing.Size(200, 45)
        Me.btnPayment.TabIndex = 5
        Me.btnPayment.Text = "Pembayaran"
        Me.btnPayment.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'btnTransaksi
        '
        Me.btnTransaksi.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btnTransaksi.BorderColor = System.Drawing.Color.Transparent
        Me.btnTransaksi.BorderRadius = 30
        Me.btnTransaksi.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnTransaksi.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnTransaksi.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnTransaksi.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnTransaksi.FillColor = System.Drawing.Color.Transparent
        Me.btnTransaksi.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnTransaksi.ForeColor = System.Drawing.Color.White
        Me.btnTransaksi.Location = New System.Drawing.Point(1, 341)
        Me.btnTransaksi.Name = "btnTransaksi"
        Me.btnTransaksi.PressedColor = System.Drawing.Color.LightSkyBlue
        Me.btnTransaksi.Size = New System.Drawing.Size(200, 45)
        Me.btnTransaksi.TabIndex = 4
        Me.btnTransaksi.Text = "Transaksi Pesanan"
        Me.btnTransaksi.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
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
        'btnDashboard
        '
        Me.btnDashboard.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btnDashboard.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnDashboard.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnDashboard.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnDashboard.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnDashboard.FillColor = System.Drawing.Color.Transparent
        Me.btnDashboard.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDashboard.ForeColor = System.Drawing.Color.White
        Me.btnDashboard.Location = New System.Drawing.Point(0, 136)
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.PressedColor = System.Drawing.Color.LightSkyBlue
        Me.btnDashboard.Size = New System.Drawing.Size(200, 45)
        Me.btnDashboard.TabIndex = 0
        Me.btnDashboard.Text = "Dashboard"
        Me.btnDashboard.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'Guna2CustomGradientPanel1
        '
        Me.Guna2CustomGradientPanel1.Controls.Add(Me.Guna2HtmlLabel1)
        Me.Guna2CustomGradientPanel1.Controls.Add(Me.Guna2HtmlLabel8)
        Me.Guna2CustomGradientPanel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2CustomGradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Guna2CustomGradientPanel1.FillColor3 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2CustomGradientPanel1.FillColor4 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Guna2CustomGradientPanel1.Location = New System.Drawing.Point(200, 0)
        Me.Guna2CustomGradientPanel1.Name = "Guna2CustomGradientPanel1"
        Me.Guna2CustomGradientPanel1.Size = New System.Drawing.Size(901, 78)
        Me.Guna2CustomGradientPanel1.TabIndex = 13
        '
        'Guna2HtmlLabel1
        '
        Me.Guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Guna2HtmlLabel1.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.Guna2HtmlLabel1.ForeColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel1.Location = New System.Drawing.Point(0, 0)
        Me.Guna2HtmlLabel1.Name = "Guna2HtmlLabel1"
        Me.Guna2HtmlLabel1.Size = New System.Drawing.Size(901, 38)
        Me.Guna2HtmlLabel1.TabIndex = 0
        Me.Guna2HtmlLabel1.Text = "DELICA LAUNDRY SERVICES"
        '
        'Guna2HtmlLabel8
        '
        Me.Guna2HtmlLabel8.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel8.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel8.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Guna2HtmlLabel8.Location = New System.Drawing.Point(15, 39)
        Me.Guna2HtmlLabel8.Name = "Guna2HtmlLabel8"
        Me.Guna2HtmlLabel8.Size = New System.Drawing.Size(170, 27)
        Me.Guna2HtmlLabel8.TabIndex = 1
        Me.Guna2HtmlLabel8.Text = "Management System"
        '
        'pnlWorkspace
        '
        Me.pnlWorkspace.Controls.Add(Me.pnlPageHeading)
        Me.pnlWorkspace.Controls.Add(Me.Guna2CustomGradientPanel2)
        Me.pnlWorkspace.Controls.Add(Me.pnlFooter)
        Me.pnlWorkspace.Controls.Add(Me.pnlAktivitas)
        Me.pnlWorkspace.Controls.Add(Me.pnlStatusPesanan)
        Me.pnlWorkspace.Controls.Add(Me.pnlCardPendapatan)
        Me.pnlWorkspace.Controls.Add(Me.pnlCardDelivery)
        Me.pnlWorkspace.Controls.Add(Me.pnlCardSelesai)
        Me.pnlWorkspace.Controls.Add(Me.pnlCardPesanan)
        Me.pnlWorkspace.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlWorkspace.Location = New System.Drawing.Point(200, 0)
        Me.pnlWorkspace.Name = "pnlWorkspace"
        Me.pnlWorkspace.Padding = New System.Windows.Forms.Padding(15, 10, 15, 10)
        Me.pnlWorkspace.Size = New System.Drawing.Size(901, 789)
        Me.pnlWorkspace.TabIndex = 14
        '
        'pnlPageHeading
        '
        Me.pnlPageHeading.BackColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlPageHeading.Controls.Add(Me.lblPageHeading)
        Me.pnlPageHeading.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlPageHeading.Location = New System.Drawing.Point(15, 97)
        Me.pnlPageHeading.Name = "pnlPageHeading"
        Me.pnlPageHeading.Size = New System.Drawing.Size(871, 67)
        Me.pnlPageHeading.TabIndex = 21
        '
        'lblPageHeading
        '
        Me.lblPageHeading.AutoSize = True
        Me.lblPageHeading.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPageHeading.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblPageHeading.Location = New System.Drawing.Point(3, 4)
        Me.lblPageHeading.Name = "lblPageHeading"
        Me.lblPageHeading.Size = New System.Drawing.Size(413, 48)
        Me.lblPageHeading.TabIndex = 2
        Me.lblPageHeading.Text = "Dashboard Operasional"
        Me.lblPageHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Guna2CustomGradientPanel2
        '
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.Guna2HtmlLabel3)
        Me.Guna2CustomGradientPanel2.Controls.Add(Me.Guna2HtmlLabel2)
        Me.Guna2CustomGradientPanel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Guna2CustomGradientPanel2.FillColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2CustomGradientPanel2.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Guna2CustomGradientPanel2.FillColor3 = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2CustomGradientPanel2.FillColor4 = System.Drawing.Color.FromArgb(CType(CType(99, Byte), Integer), CType(CType(179, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Guna2CustomGradientPanel2.Location = New System.Drawing.Point(15, 10)
        Me.Guna2CustomGradientPanel2.Name = "Guna2CustomGradientPanel2"
        Me.Guna2CustomGradientPanel2.Size = New System.Drawing.Size(871, 87)
        Me.Guna2CustomGradientPanel2.TabIndex = 20
        '
        'Guna2HtmlLabel2
        '
        Me.Guna2HtmlLabel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2HtmlLabel2.AutoSize = False
        Me.Guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel2.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.Guna2HtmlLabel2.ForeColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel2.Location = New System.Drawing.Point(7, 2)
        Me.Guna2HtmlLabel2.Name = "Guna2HtmlLabel2"
        Me.Guna2HtmlLabel2.Size = New System.Drawing.Size(830, 70)
        Me.Guna2HtmlLabel2.TabIndex = 0
        Me.Guna2HtmlLabel2.Text = "DELICA LAUNDRY SERVICES"
        Me.Guna2HtmlLabel2.UseGdiPlusTextRendering = True
        '
        'pnlFooter
        '
        Me.pnlFooter.BackColor = System.Drawing.Color.FromArgb(CType(CType(217, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.pnlFooter.Controls.Add(Me.lblUser)
        Me.pnlFooter.Controls.Add(Me.lblTanggal)
        Me.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlFooter.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlFooter.Location = New System.Drawing.Point(15, 747)
        Me.pnlFooter.Name = "pnlFooter"
        Me.pnlFooter.Size = New System.Drawing.Size(871, 32)
        Me.pnlFooter.TabIndex = 9
        '
        'lblUser
        '
        Me.lblUser.AutoSize = True
        Me.lblUser.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUser.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblUser.Location = New System.Drawing.Point(639, 6)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(107, 21)
        Me.lblUser.TabIndex = 1
        Me.lblUser.Text = "User : Admin"
        '
        'lblTanggal
        '
        Me.lblTanggal.AutoSize = True
        Me.lblTanggal.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTanggal.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblTanggal.Location = New System.Drawing.Point(3, 6)
        Me.lblTanggal.Name = "lblTanggal"
        Me.lblTanggal.Size = New System.Drawing.Size(211, 21)
        Me.lblTanggal.TabIndex = 0
        Me.lblTanggal.Text = "jum'at, 29 November 2026"
        '
        'pnlAktivitas
        '
        Me.pnlAktivitas.Controls.Add(Me.lvAktivitas)
        Me.pnlAktivitas.Location = New System.Drawing.Point(472, 409)
        Me.pnlAktivitas.Name = "pnlAktivitas"
        Me.pnlAktivitas.Size = New System.Drawing.Size(400, 303)
        Me.pnlAktivitas.TabIndex = 8
        '
        'lvAktivitas
        '
        Me.lvAktivitas.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lvAktivitas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lvAktivitas.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lvAktivitas.FullRowSelect = True
        Me.lvAktivitas.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None
        Me.lvAktivitas.HideSelection = False
        Me.lvAktivitas.Location = New System.Drawing.Point(0, 0)
        Me.lvAktivitas.MultiSelect = False
        Me.lvAktivitas.Name = "lvAktivitas"
        Me.lvAktivitas.Size = New System.Drawing.Size(400, 303)
        Me.lvAktivitas.TabIndex = 0
        Me.lvAktivitas.UseCompatibleStateImageBehavior = False
        Me.lvAktivitas.View = System.Windows.Forms.View.Details
        '
        'pnlStatusPesanan
        '
        Me.pnlStatusPesanan.BackColor = System.Drawing.Color.Transparent
        Me.pnlStatusPesanan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlStatusPesanan.Controls.Add(Me.chrStatusPesanan)
        Me.pnlStatusPesanan.Location = New System.Drawing.Point(18, 408)
        Me.pnlStatusPesanan.Name = "pnlStatusPesanan"
        Me.pnlStatusPesanan.Size = New System.Drawing.Size(416, 307)
        Me.pnlStatusPesanan.TabIndex = 7
        '
        'chrStatusPesanan
        '
        ChartArea16.Name = "ChartArea1"
        Me.chrStatusPesanan.ChartAreas.Add(ChartArea16)
        Me.chrStatusPesanan.Dock = System.Windows.Forms.DockStyle.Fill
        Legend16.Name = "Legend1"
        Me.chrStatusPesanan.Legends.Add(Legend16)
        Me.chrStatusPesanan.Location = New System.Drawing.Point(0, 0)
        Me.chrStatusPesanan.Name = "chrStatusPesanan"
        Series16.ChartArea = "ChartArea1"
        Series16.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut
        Series16.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Series16.IsValueShownAsLabel = True
        Series16.Legend = "Legend1"
        Series16.Name = "Series1"
        Series16.XValueMember = "Status"
        Series16.YValueMembers = "Jumlah"
        Series16.YValuesPerPoint = 4
        Me.chrStatusPesanan.Series.Add(Series16)
        Me.chrStatusPesanan.Size = New System.Drawing.Size(414, 305)
        Me.chrStatusPesanan.TabIndex = 0
        Me.chrStatusPesanan.Text = "Chart1"
        '
        'pnlCardPendapatan
        '
        Me.pnlCardPendapatan.BackColor = System.Drawing.Color.Transparent
        Me.pnlCardPendapatan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlCardPendapatan.Controls.Add(Me.lblPendapatan)
        Me.pnlCardPendapatan.Controls.Add(Me.Label4)
        Me.pnlCardPendapatan.Location = New System.Drawing.Point(495, 290)
        Me.pnlCardPendapatan.Name = "pnlCardPendapatan"
        Me.pnlCardPendapatan.Size = New System.Drawing.Size(331, 105)
        Me.pnlCardPendapatan.TabIndex = 6
        '
        'lblPendapatan
        '
        Me.lblPendapatan.AutoSize = True
        Me.lblPendapatan.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPendapatan.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblPendapatan.Location = New System.Drawing.Point(1, 33)
        Me.lblPendapatan.Name = "lblPendapatan"
        Me.lblPendapatan.Size = New System.Drawing.Size(107, 48)
        Me.lblPendapatan.TabIndex = 4
        Me.lblPendapatan.Text = "Rp. 0"
        Me.lblPendapatan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(4, -1)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(172, 25)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Pendapatan Bulanan"
        '
        'pnlCardDelivery
        '
        Me.pnlCardDelivery.BackColor = System.Drawing.Color.Transparent
        Me.pnlCardDelivery.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlCardDelivery.Controls.Add(Me.lblAntarJemput)
        Me.pnlCardDelivery.Controls.Add(Me.Label3)
        Me.pnlCardDelivery.Location = New System.Drawing.Point(98, 290)
        Me.pnlCardDelivery.Name = "pnlCardDelivery"
        Me.pnlCardDelivery.Padding = New System.Windows.Forms.Padding(10, 8, 10, 8)
        Me.pnlCardDelivery.Size = New System.Drawing.Size(307, 105)
        Me.pnlCardDelivery.TabIndex = 5
        '
        'lblAntarJemput
        '
        Me.lblAntarJemput.AutoSize = True
        Me.lblAntarJemput.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAntarJemput.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblAntarJemput.Location = New System.Drawing.Point(1, 36)
        Me.lblAntarJemput.Name = "lblAntarJemput"
        Me.lblAntarJemput.Size = New System.Drawing.Size(41, 48)
        Me.lblAntarJemput.TabIndex = 3
        Me.lblAntarJemput.Text = "0"
        Me.lblAntarJemput.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(4, -1)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(172, 25)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Tugas Antar-Jemput"
        '
        'pnlCardSelesai
        '
        Me.pnlCardSelesai.BackColor = System.Drawing.Color.Transparent
        Me.pnlCardSelesai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlCardSelesai.Controls.Add(Me.lblPesananSelesai)
        Me.pnlCardSelesai.Controls.Add(Me.Label2)
        Me.pnlCardSelesai.Location = New System.Drawing.Point(495, 179)
        Me.pnlCardSelesai.Name = "pnlCardSelesai"
        Me.pnlCardSelesai.Padding = New System.Windows.Forms.Padding(10, 8, 10, 8)
        Me.pnlCardSelesai.Size = New System.Drawing.Size(331, 105)
        Me.pnlCardSelesai.TabIndex = 4
        '
        'lblPesananSelesai
        '
        Me.lblPesananSelesai.AutoSize = True
        Me.lblPesananSelesai.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPesananSelesai.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblPesananSelesai.Location = New System.Drawing.Point(1, 34)
        Me.lblPesananSelesai.Name = "lblPesananSelesai"
        Me.lblPesananSelesai.Size = New System.Drawing.Size(41, 48)
        Me.lblPesananSelesai.TabIndex = 2
        Me.lblPesananSelesai.Text = "0"
        Me.lblPesananSelesai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(4, -1)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(134, 25)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Pesanan Selesai"
        '
        'pnlCardPesanan
        '
        Me.pnlCardPesanan.BackColor = System.Drawing.Color.Transparent
        Me.pnlCardPesanan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlCardPesanan.Controls.Add(Me.lblTotalPesanan)
        Me.pnlCardPesanan.Controls.Add(Me.Label1)
        Me.pnlCardPesanan.Location = New System.Drawing.Point(98, 179)
        Me.pnlCardPesanan.Name = "pnlCardPesanan"
        Me.pnlCardPesanan.Padding = New System.Windows.Forms.Padding(10, 8, 10, 8)
        Me.pnlCardPesanan.Size = New System.Drawing.Size(307, 105)
        Me.pnlCardPesanan.TabIndex = 3
        '
        'lblTotalPesanan
        '
        Me.lblTotalPesanan.AutoSize = True
        Me.lblTotalPesanan.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalPesanan.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblTotalPesanan.Location = New System.Drawing.Point(1, 34)
        Me.lblTotalPesanan.Name = "lblTotalPesanan"
        Me.lblTotalPesanan.Size = New System.Drawing.Size(41, 48)
        Me.lblTotalPesanan.TabIndex = 1
        Me.lblTotalPesanan.Text = "0"
        Me.lblTotalPesanan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(4, -1)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(118, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Total Pesanan"
        '
        'Guna2HtmlLabel3
        '
        Me.Guna2HtmlLabel3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2HtmlLabel3.AutoSize = False
        Me.Guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel3.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Guna2HtmlLabel3.Location = New System.Drawing.Point(10, 46)
        Me.Guna2HtmlLabel3.Name = "Guna2HtmlLabel3"
        Me.Guna2HtmlLabel3.Size = New System.Drawing.Size(813, 62)
        Me.Guna2HtmlLabel3.TabIndex = 2
        Me.Guna2HtmlLabel3.Text = "Management System"
        Me.Guna2HtmlLabel3.UseGdiPlusTextRendering = True
        '
        'FrmDashboardOperasional
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.ClientSize = New System.Drawing.Size(1101, 789)
        Me.Controls.Add(Me.pnlWorkspace)
        Me.Controls.Add(Me.Guna2CustomGradientPanel1)
        Me.Controls.Add(Me.pnlSidebarDashboardOperasional)
        Me.Name = "FrmDashboardOperasional"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form Dashboard Operasional"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlSidebarDashboardOperasional.ResumeLayout(False)
        Me.Guna2CustomGradientPanel1.ResumeLayout(False)
        Me.Guna2CustomGradientPanel1.PerformLayout()
        Me.pnlWorkspace.ResumeLayout(False)
        Me.pnlPageHeading.ResumeLayout(False)
        Me.pnlPageHeading.PerformLayout()
        Me.Guna2CustomGradientPanel2.ResumeLayout(False)
        Me.pnlFooter.ResumeLayout(False)
        Me.pnlFooter.PerformLayout()
        Me.pnlAktivitas.ResumeLayout(False)
        Me.pnlStatusPesanan.ResumeLayout(False)
        CType(Me.chrStatusPesanan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlCardPendapatan.ResumeLayout(False)
        Me.pnlCardPendapatan.PerformLayout()
        Me.pnlCardDelivery.ResumeLayout(False)
        Me.pnlCardDelivery.PerformLayout()
        Me.pnlCardSelesai.ResumeLayout(False)
        Me.pnlCardSelesai.PerformLayout()
        Me.pnlCardPesanan.ResumeLayout(False)
        Me.pnlCardPesanan.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlSidebarDashboardOperasional As Guna.UI2.WinForms.Guna2CustomGradientPanel
    Friend WithEvents btnAntarJemput As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnLaporan As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2ImageButton1 As Guna.UI2.WinForms.Guna2ImageButton
    Friend WithEvents btnPayment As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnTransaksi As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnMasterUser As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnMasterService As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnMasterCustomer As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnDashboard As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2CustomGradientPanel1 As Guna.UI2.WinForms.Guna2CustomGradientPanel
    Friend WithEvents Guna2HtmlLabel1 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel8 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents pnlWorkspace As Panel
    Friend WithEvents pnlCardPendapatan As Panel
    Friend WithEvents pnlCardDelivery As Panel
    Friend WithEvents pnlCardSelesai As Panel
    Friend WithEvents pnlCardPesanan As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblPendapatan As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblAntarJemput As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblPesananSelesai As Label
    Friend WithEvents lblTotalPesanan As Label
    Friend WithEvents pnlStatusPesanan As Panel
    Friend WithEvents chrStatusPesanan As DataVisualization.Charting.Chart
    Friend WithEvents pnlAktivitas As Panel
    Friend WithEvents lvAktivitas As ListView
    Friend WithEvents pnlFooter As Panel
    Friend WithEvents lblTanggal As Label
    Friend WithEvents lblUser As Label
    Friend WithEvents btnLogout As Guna.UI2.WinForms.Guna2TileButton
    Friend WithEvents Guna2CustomGradientPanel2 As Guna.UI2.WinForms.Guna2CustomGradientPanel
    Friend WithEvents Guna2HtmlLabel2 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents pnlPageHeading As Panel
    Friend WithEvents lblPageHeading As Label
    Friend WithEvents Guna2HtmlLabel3 As Guna.UI2.WinForms.Guna2HtmlLabel
End Class
