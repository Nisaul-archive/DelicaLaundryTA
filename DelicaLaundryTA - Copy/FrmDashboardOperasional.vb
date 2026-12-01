Imports MySqlConnector
Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FrmDashboardOperasional

    ' ================================
    ' WARNA TEMA
    ' ================================
    Private ReadOnly CBlueDark As Color = Color.FromArgb(8, 42, 105)
    Private ReadOnly CBlue As Color = Color.FromArgb(20, 86, 190)
    Private ReadOnly CBlueLight As Color = Color.FromArgb(196, 243, 247)
    Private ReadOnly CPage As Color = Color.FromArgb(240, 247, 255)
    Private ReadOnly CWhite As Color = Color.White
    Private ReadOnly CText As Color = Color.FromArgb(26, 41, 75)
    Private ReadOnly CSubText As Color = Color.FromArgb(95, 110, 138)
    Private ReadOnly CBorder As Color = Color.FromArgb(218, 230, 246)

    ' ================================
    ' KOMPONEN UTAMA
    ' ================================
    Private pnlSidebar As Panel
    Private pnlHeader As Panel
    Private pnlBody As Panel
    Private pnlContent As Panel
    Private flpMenu As FlowLayoutPanel

    Private lblAppTitle As Label
    Private lblAppSubtitle As Label
    Private lblPageTitle As Label
    Private lblGreeting As Label
    Private lblGreetingDesc As Label

    Private currentMenu As String = "DASHBOARD"
    Private menuButtons As New List(Of Button)
    Private isLoggingOut As Boolean = False

    ' ================================
    ' FORM LOAD
    ' ================================
    Private Sub FrmMain_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        If Sesi.UserID <= 0 OrElse String.IsNullOrWhiteSpace(Sesi.UserRole) Then
            MessageBox.Show(
                "Silakan login terlebih dahulu.",
                "Akses Ditolak",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
            Me.Close()
            Return
        End If

        If Not TestConnection() Then
            Me.Close()
            Return
        End If

        BuildLayout()
        BuildSidebar()
        BuildHeader()
        ShowDashboard()
        'RapikanSidebarDashboard()

    End Sub

    ' ================================
    ' BUILD LAYOUT UTAMA
    ' ================================
    Private Sub BuildLayout()

        Me.Text = "Delica Laundry Services - Management System"
        Me.WindowState = FormWindowState.Maximized
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.MinimumSize = New Size(1200, 700)
        Me.BackColor = CPage
        Me.Font = New Font("Segoe UI", 9)
        Me.Controls.Clear()

        pnlSidebar = New Panel With {
            .Dock = DockStyle.Left,
            .Width = 230,
            .BackColor = CBlueDark
        }

        pnlHeader = New Panel With {
            .Dock = DockStyle.Top,
            .Height = 110,
            .BackColor = CBlueDark
        }

        pnlBody = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = CPage,
            .Padding = New Padding(15)
        }

        pnlContent = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = CPage,
            .AutoScroll = True
        }

        pnlBody.Controls.Add(pnlContent)

        Me.Controls.Add(pnlBody)
        Me.Controls.Add(pnlHeader)
        Me.Controls.Add(pnlSidebar)

    End Sub

    ' ================================
    ' SIDEBAR
    ' ================================
    Private Sub BuildSidebar()

        pnlSidebar.Controls.Clear()
        menuButtons.Clear()

        Dim pnlBrand As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 95,
            .BackColor = CBlueDark
        }

        Dim picLogo As New PictureBox With {
            .Location = New Point(15, 15),
            .Size = New Size(52, 52),
            .SizeMode = PictureBoxSizeMode.Zoom
        }

        Try
            Dim logoPath As String =
                IO.Path.Combine(
                    Application.StartupPath,
                    "Images",
                    "Delica_Laundry_Logo_with_Blue_Waves-removebg-preview.png"
                )
            If IO.File.Exists(logoPath) Then
                picLogo.Image = Image.FromFile(logoPath)
            End If
        Catch
        End Try

        lblAppTitle = New Label With {
            .Text = "Delica Laundry Services",
            .Location = New Point(78, 14),
            .Size = New Size(140, 28),
            .Font = New Font("Segoe UI", 10.5F, FontStyle.Bold),
            .ForeColor = CWhite
        }

        lblAppSubtitle = New Label With {
            .Text = "Management System",
            .Location = New Point(78, 42),
            .Size = New Size(135, 24),
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Italic),
            .ForeColor = CWhite
        }

        pnlBrand.Controls.Add(picLogo)
        pnlBrand.Controls.Add(lblAppTitle)
        pnlBrand.Controls.Add(lblAppSubtitle)
        pnlSidebar.Controls.Add(pnlBrand)

        If flpMenu Is Nothing Then
            flpMenu = New FlowLayoutPanel()
        End If

        With flpMenu
            .Dock = DockStyle.Fill
            .FlowDirection = FlowDirection.TopDown
            .WrapContents = False
            .AutoScroll = True
            .Margin = New Padding(0)
            .Padding = New Padding(0, 8, 0, 8)
        End With

        pnlSidebar.Controls.Add(flpMenu)

        AddMenu("Dashboard", "DASHBOARD")

        If Sesi.IsOperationalRole() Then

            AddMenu("Pesanan Pelanggan", "CUSTOMER")

            If Sesi.UserRole = "Owner" Then
                AddMenu("Master Layanan", "SERVICES")
                AddMenu("Master Pengguna", "USER")
            End If

            If Sesi.CanAccessPayment() Then
                AddMenu("Pembayaran", "PAYMENT")
            End If

            If Sesi.CanAccessOrder() Then
                AddMenu("Transaksi Pesanan", "ORDER")
            End If

            AddMenu("Antar-Jemput", "DELIVERY")

            If Sesi.UserRole = "Owner" Then
                AddMenu("Laporan", "REPORT")
            End If

        ElseIf Sesi.IsCustomerRole() Then

            AddMenu("Pesanan Saya", "MY_ORDER")
            AddMenu("Pembayaran", "MY_PAYMENT")
            AddMenu("Antar-Jemput", "MY_DELIVERY")
            AddMenu("Profil Saya", "MY_PROFILE")

        End If

        Dim footer As New Panel With {
            .Dock = DockStyle.Bottom,
            .Height = 70,
            .BackColor = CBlueDark,
            .Padding = New Padding(12, 10, 12, 10)
        }

        Dim btnLogout As New Button With {
            .Text = "Logout",
            .Dock = DockStyle.Fill,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = CBlueDark,
            .ForeColor = CWhite,
            .Font = New Font("Segoe UI", 10, FontStyle.Regular),
            .Cursor = Cursors.Hand
        }

        btnLogout.FlatAppearance.BorderColor = Color.FromArgb(70, 104, 166)
        btnLogout.FlatAppearance.BorderSize = 1

        AddHandler btnLogout.Click, AddressOf Logout

        footer.Controls.Add(btnLogout)
        pnlSidebar.Controls.Add(footer)
        footer.BringToFront()
        ' Pastikan panel menu berada di antara header dan footer
        flpMenu.BringToFront()
        footer.BringToFront()

    End Sub

    Private Sub AddMenu(caption As String, menuKey As String)

        Dim btn As New Button With {
            .Text = "   " & caption,
            .Tag = menuKey,
            .Width = 195,
            .Height = 48,
            .Margin = New Padding(0, 5, 0, 5),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = CBlueDark,
            .ForeColor = CWhite,
            .Font = New Font("Segoe UI", 10, FontStyle.Regular),
            .TextAlign = ContentAlignment.MiddleLeft,
            .Cursor = Cursors.Hand
        }

        btn.FlatAppearance.BorderSize = 0

        AddHandler btn.Click, AddressOf MenuClicked

        flpMenu.Controls.Add(btn)
        menuButtons.Add(btn)

        If menuKey = "DASHBOARD" Then
            SetActiveMenu(btn)
        End If

    End Sub

    Private Sub SetActiveMenu(activeButton As Button)

        For Each btn As Button In menuButtons
            btn.BackColor = CBlueDark
            btn.ForeColor = CWhite
            btn.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        Next

        activeButton.BackColor = CBlueLight
        activeButton.ForeColor = CText
        activeButton.Font = New Font("Segoe UI", 10, FontStyle.Bold)

        currentMenu = CStr(activeButton.Tag)

    End Sub

    ' ================================
    ' HEADER
    ' ================================
    Private Sub BuildHeader()

        pnlHeader.Controls.Clear()

        Dim headerTitle As New Label With {
            .Text = "Delica Laundry Services",
            .Location = New Point(24, 18),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 20, FontStyle.Bold),
            .ForeColor = CWhite
        }

        Dim headerSub As New Label With {
            .Text = "Management System",
            .Location = New Point(26, 55),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 12, FontStyle.Italic),
            .ForeColor = CWhite
        }

        Dim lblUser As New Label With {
            .Text = "User : " & Sesi.FullName,
            .AutoSize = True,
            .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .ForeColor = CWhite
        }

        Dim lblRole As New Label With {
            .Text = "Role : " & Sesi.UserRole,
            .AutoSize = True,
            .Font = New Font("Segoe UI", 10, FontStyle.Regular),
            .ForeColor = CWhite
        }

        Dim lblDate As New Label With {
            .Text = DateTime.Now.ToString("dd MMMM yyyy"),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 10, FontStyle.Regular),
            .ForeColor = CWhite
        }

        pnlHeader.Controls.Add(headerTitle)
        pnlHeader.Controls.Add(headerSub)
        pnlHeader.Controls.Add(lblUser)
        pnlHeader.Controls.Add(lblRole)
        pnlHeader.Controls.Add(lblDate)

        AddHandler pnlHeader.Resize,
            Sub()
                lblUser.Location = New Point(pnlHeader.Width - 240, 20)
                lblRole.Location = New Point(pnlHeader.Width - 240, 45)
                lblDate.Location = New Point(pnlHeader.Width - 240, 70)
            End Sub

        lblUser.Location = New Point(pnlHeader.Width - 240, 20)
        lblRole.Location = New Point(pnlHeader.Width - 240, 45)
        lblDate.Location = New Point(pnlHeader.Width - 240, 70)

    End Sub

    ' ================================
    ' MENU CLICK
    ' ================================
    Private Sub MenuClicked(
        sender As Object,
        e As EventArgs
    )

        Dim btn As Button = CType(sender, Button)
        Dim key As String = CStr(btn.Tag)

        SetActiveMenu(btn)

        Select Case key

            Case "DASHBOARD"
                ShowDashboard()

            Case "CUSTOMER"
                OpenFormIfExists(New FrmCustomer())

            Case "SERVICES"
                OpenFormIfExists(New FrmServices())

            Case "USER"
                OpenFormIfExists(New FrmUser())

            Case "PAYMENT"
                OpenFormIfExists(New FrmPayment())

            Case "ORDER"
                OpenFormIfExists(New FrmOrder())

            Case "REPORT"
                OpenFormIfExists(New FrmReportOrder())

            Case "DELIVERY"
                MessageBox.Show(
                    "Form Antar-Jemput akan dibuat/diintegrasikan berikutnya.",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                )

            Case "MY_ORDER"
                MessageBox.Show(
                    "Form Pesanan Customer belum dibuat.",
                    "Coming Soon",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                )

            Case "MY_PAYMENT"
                MessageBox.Show(
                    "Form Pembayaran Customer belum dibuat.",
                    "Coming Soon",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                )

            Case "MY_DELIVERY"
                MessageBox.Show(
                    "Fitur Antar-Jemput Customer belum dibuat.",
                    "Coming Soon",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                )

            Case "MY_PROFILE"
                MessageBox.Show(
                    "Form Profil Customer belum dibuat.",
                    "Coming Soon",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                )

        End Select

    End Sub

    Private Sub OpenFormIfExists(frm As Form)

        Try
            Using f As Form = frm
                f.StartPosition = FormStartPosition.CenterScreen
                f.ShowDialog(Me)
            End Using

            If currentMenu = "DASHBOARD" Then
                ShowDashboard()
            End If

        Catch ex As Exception
            MessageBox.Show(
                "Gagal membuka form: " & ex.Message,
                "Delica Laundry",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )
        End Try

    End Sub

    ' ================================
    ' DASHBOARD
    ' ================================
    Private Sub ShowDashboard()

        pnlContent.Controls.Clear()

        If Sesi.IsOperationalRole() Then
            ShowOperationalDashboard()
        ElseIf Sesi.IsCustomerRole() Then
            ShowCustomerDashboard()
        End If

    End Sub

    ' ================================
    ' DASHBOARD OPERASIONAL
    ' ================================
    Private Sub ShowOperationalDashboard()

        Dim pageTitle As New Label With {
            .Text = "Dashboard Operasional",
            .Location = New Point(15, 10),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 20, FontStyle.Bold),
            .ForeColor = CText
        }

        lblGreeting = New Label With {
            .Text = "Selamat datang, " & Sesi.FullName & "! 👋",
            .Location = New Point(18, 52),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 12, FontStyle.Bold),
            .ForeColor = Color.FromArgb(30, 30, 30)
        }

        lblGreetingDesc = New Label With {
            .Text = "Pantau operasional, transaksi, dan layanan laundry secara real-time.",
            .Location = New Point(18, 78),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 10),
            .ForeColor = CSubText
        }

        pnlContent.Controls.Add(pageTitle)
        pnlContent.Controls.Add(lblGreeting)
        pnlContent.Controls.Add(lblGreetingDesc)

        Dim roleInfo As New Label With {
            .Text = "Role : " & Sesi.UserRole,
            .AutoSize = False,
            .Size = New Size(180, 34),
            .Location = New Point(900, 18),
            .BackColor = CWhite,
            .ForeColor = CText,
            .BorderStyle = BorderStyle.FixedSingle,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
        }

        pnlContent.Controls.Add(roleInfo)

        ' ---- Ambil data operasional ----
        Dim totalPesanan As Integer = ToInt(GetScalarSafe("SELECT COUNT(*) FROM orders"))
        Dim totalDiproses As Integer = ToInt(GetScalarSafe("SELECT COUNT(*) FROM orders WHERE order_status='Diproses'"))
        Dim totalSiap As Integer = ToInt(GetScalarSafe("SELECT COUNT(*) FROM orders WHERE order_status='Siap Diambil'"))
        Dim totalAntar As Integer = ToInt(GetScalarSafe("SELECT COUNT(*) FROM orders WHERE order_status='Dalam Pengantaran'"))
        Dim totalSelesai As Integer = ToInt(GetScalarSafe("SELECT COUNT(*) FROM orders WHERE order_status='Selesai'"))

        AddStatCard("Total Pesanan", totalPesanan.ToString(), 18, 115, Color.FromArgb(225, 240, 255), Color.FromArgb(35, 122, 230))
        AddStatCard("Diproses", totalDiproses.ToString(), 252, 115, Color.FromArgb(255, 248, 223), Color.FromArgb(227, 170, 20))
        AddStatCard("Siap Diambil", totalSiap.ToString(), 486, 115, Color.FromArgb(242, 236, 255), Color.FromArgb(121, 73, 235))
        AddStatCard("Dalam Pengantaran", totalAntar.ToString(), 720, 115, Color.FromArgb(232, 244, 255), Color.FromArgb(31, 127, 255))
        AddStatCard("Selesai", totalSelesai.ToString(), 954, 115, Color.FromArgb(231, 250, 232), Color.FromArgb(39, 180, 67))

        ' panel grafik dummy sederhana
        Dim pnlChart As Panel = BuildBoxPanel("Grafik Pesanan (7 Hari Terakhir)", 18, 255, 650, 260)
        pnlContent.Controls.Add(pnlChart)
        DrawSimpleBarChart(pnlChart)

        ' aktivitas terbaru
        Dim pnlActivity As Panel = BuildBoxPanel("Aktivitas Terbaru", 688, 255, 500, 260)
        pnlContent.Controls.Add(pnlActivity)
        FillOperationalActivity(pnlActivity)

    End Sub

    ' ================================
    ' DASHBOARD CUSTOMER
    ' ================================
    Private Sub ShowCustomerDashboard()

        Dim pageTitle As New Label With {
            .Text = "Dashboard Pelanggan",
            .Location = New Point(15, 10),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 20, FontStyle.Bold),
            .ForeColor = CText
        }

        Dim greet As New Label With {
            .Text = "Selamat datang, " & Sesi.FullName & "! 👋",
            .Location = New Point(18, 52),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 12, FontStyle.Bold),
            .ForeColor = Color.FromArgb(30, 30, 30)
        }

        Dim desc As New Label With {
            .Text = "Kelola pesanan laundry Anda dengan mudah di Delica Laundry.",
            .Location = New Point(18, 78),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 10),
            .ForeColor = CSubText
        }

        pnlContent.Controls.Add(pageTitle)
        pnlContent.Controls.Add(greet)
        pnlContent.Controls.Add(desc)

        Dim customerId As Integer = If(Sesi.CustomerID.HasValue, Sesi.CustomerID.Value, 0)

        Dim totalPesanan As Integer = 0
        Dim diproses As Integer = 0
        Dim selesai As Integer = 0
        Dim antar As Integer = 0

        If customerId > 0 Then
            totalPesanan = ToInt(GetScalarSafe("SELECT COUNT(*) FROM orders WHERE customer_id=@cid",
                New Dictionary(Of String, Object) From {{"@cid", customerId}}))
            diproses = ToInt(GetScalarSafe("SELECT COUNT(*) FROM orders WHERE customer_id=@cid AND order_status='Diproses'",
                New Dictionary(Of String, Object) From {{"@cid", customerId}}))
            selesai = ToInt(GetScalarSafe("SELECT COUNT(*) FROM orders WHERE customer_id=@cid AND order_status='Selesai'",
                New Dictionary(Of String, Object) From {{"@cid", customerId}}))
            antar = ToInt(GetScalarSafe("SELECT COUNT(*) FROM orders WHERE customer_id=@cid AND order_status='Dalam Pengantaran'",
                New Dictionary(Of String, Object) From {{"@cid", customerId}}))
        End If

        AddStatCard("Total Pesanan", totalPesanan.ToString(), 18, 115, Color.FromArgb(225, 240, 255), Color.FromArgb(35, 122, 230))
        AddStatCard("Diproses", diproses.ToString(), 252, 115, Color.FromArgb(255, 248, 223), Color.FromArgb(227, 170, 20))
        AddStatCard("Selesai", selesai.ToString(), 486, 115, Color.FromArgb(231, 250, 232), Color.FromArgb(39, 180, 67))
        AddStatCard("Dalam Pengantaran", antar.ToString(), 720, 115, Color.FromArgb(232, 244, 255), Color.FromArgb(31, 127, 255))

        Dim pnlRecent As Panel = BuildBoxPanel("Pesanan Terakhir", 18, 255, 720, 260)
        pnlContent.Controls.Add(pnlRecent)
        FillCustomerRecentOrders(pnlRecent, customerId)

        Dim pnlInfo As Panel = BuildBoxPanel("Informasi", 755, 255, 433, 260)
        pnlContent.Controls.Add(pnlInfo)
        FillCustomerInfo(pnlInfo)

    End Sub

    ' ================================
    ' KOMPONEN CARD / BOX
    ' ================================
    Private Sub AddStatCard(
        title As String,
        valueText As String,
        x As Integer,
        y As Integer,
        backColor As Color,
        valueColor As Color
    )

        Dim card As New Panel With {
            .Location = New Point(x, y),
            .Size = New Size(215, 92),
            .BackColor = CWhite,
            .BorderStyle = BorderStyle.FixedSingle
        }

        Dim iconPanel As New Panel With {
            .Location = New Point(14, 20),
            .Size = New Size(42, 42),
            .BackColor = backColor
        }

        Dim lblTitle As New Label With {
            .Text = title,
            .Location = New Point(68, 16),
            .Size = New Size(130, 24),
            .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .ForeColor = Color.FromArgb(45, 45, 45)
        }

        Dim lblValue As New Label With {
            .Text = valueText,
            .Location = New Point(68, 42),
            .Size = New Size(120, 30),
            .Font = New Font("Segoe UI", 20, FontStyle.Bold),
            .ForeColor = valueColor
        }

        card.Controls.Add(iconPanel)
        card.Controls.Add(lblTitle)
        card.Controls.Add(lblValue)

        pnlContent.Controls.Add(card)

    End Sub

    Private Function BuildBoxPanel(
        title As String,
        x As Integer,
        y As Integer,
        w As Integer,
        h As Integer
    ) As Panel

        Dim pnl As New Panel With {
            .Location = New Point(x, y),
            .Size = New Size(w, h),
            .BackColor = CWhite,
            .BorderStyle = BorderStyle.FixedSingle
        }

        Dim titleBar As New Panel With {
            .Dock = DockStyle.Top,
            .Height = 42,
            .BackColor = Color.FromArgb(242, 248, 255)
        }

        Dim lblTitle As New Label With {
            .Text = title,
            .Location = New Point(14, 9),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 11, FontStyle.Bold),
            .ForeColor = CText
        }

        titleBar.Controls.Add(lblTitle)
        pnl.Controls.Add(titleBar)

        Return pnl

    End Function

    ' ================================
    ' ISI DASHBOARD OPERASIONAL
    ' ================================
    Private Sub DrawSimpleBarChart(parentPanel As Panel)

        Dim chartArea As New Panel With {
            .Location = New Point(18, 58),
            .Size = New Size(parentPanel.Width - 36, parentPanel.Height - 76),
            .BackColor = CWhite
        }

        parentPanel.Controls.Add(chartArea)

        Dim values() As Integer = {2, 4, 4, 6, 9, 7, 4}
        Dim labels() As String = {"7 Nov", "8 Nov", "9 Nov", "10 Nov", "11 Nov", "12 Nov", "13 Nov"}

        Dim startX As Integer = 25
        Dim barWidth As Integer = 45
        Dim gap As Integer = 22
        Dim bottomY As Integer = 150
        Dim maxVal As Integer = 10

        For i As Integer = 0 To values.Length - 1

            Dim barHeight As Integer = CInt((values(i) / maxVal) * 110)

            Dim bar As New Panel With {
                .Location = New Point(startX + (i * (barWidth + gap)), bottomY - barHeight),
                .Size = New Size(barWidth, barHeight),
                .BackColor = Color.FromArgb(96, 168, 255)
            }

            Dim lbl As New Label With {
                .Text = labels(i),
                .AutoSize = False,
                .TextAlign = ContentAlignment.MiddleCenter,
                .Size = New Size(60, 18),
                .Location = New Point(bar.Left - 8, bottomY + 8),
                .Font = New Font("Segoe UI", 8),
                .ForeColor = CSubText
            }

            chartArea.Controls.Add(bar)
            chartArea.Controls.Add(lbl)
        Next

    End Sub

    Private Sub FillOperationalActivity(parentPanel As Panel)

        Dim activityList As New List(Of String)

        activityList.Add("Pesanan selesai dicatat.")
        activityList.Add("Tugas pengantaran ditugaskan.")
        activityList.Add("Pembayaran berhasil dicatat.")
        activityList.Add("Pesanan baru diterima.")

        Dim topPos As Integer = 60

        For i As Integer = 0 To activityList.Count - 1

            Dim row As New Panel With {
                .Location = New Point(15, topPos),
                .Size = New Size(parentPanel.Width - 30, 40),
                .BackColor = CWhite
            }

            Dim bullet As New Panel With {
                .Location = New Point(0, 10),
                .Size = New Size(18, 18),
                .BackColor = Color.FromArgb(96, 168, 255)
            }

            Dim lbl As New Label With {
                .Text = activityList(i),
                .Location = New Point(28, 9),
                .Size = New Size(row.Width - 40, 22),
                .Font = New Font("Segoe UI", 9.5F, FontStyle.Regular),
                .ForeColor = CText
            }

            row.Controls.Add(bullet)
            row.Controls.Add(lbl)
            parentPanel.Controls.Add(row)

            topPos += 45

        Next

    End Sub

    ' ================================
    ' ISI DASHBOARD CUSTOMER
    ' ================================
    Private Sub FillCustomerRecentOrders(parentPanel As Panel, customerId As Integer)

        Dim dgv As New DataGridView With {
            .Location = New Point(15, 55),
            .Size = New Size(parentPanel.Width - 30, parentPanel.Height - 70),
            .ReadOnly = True,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .BackgroundColor = CWhite,
            .BorderStyle = BorderStyle.None
        }

        Try

            If customerId > 0 Then
                Dim sql As String =
                    "SELECT order_no AS `No. Pesanan`, " &
                    "CASE " &
                    "  WHEN service_id IS NULL THEN '-' " &
                    "  ELSE (SELECT service_name FROM services WHERE services.service_id = orders.service_id LIMIT 1) " &
                    "END AS `Layanan`, " &
                    "DATE_FORMAT(order_date, '%d/%m/%Y') AS `Tanggal`, " &
                    "order_status AS `Status` " &
                    "FROM orders " &
                    "WHERE customer_id=@cid " &
                    "ORDER BY order_id DESC LIMIT 5"

                dgv.DataSource = GetTable(
                    sql,
                    New Dictionary(Of String, Object) From {
                        {"@cid", customerId}
                    }
                )
            End If

        Catch ex As Exception
            MessageBox.Show(
                "Gagal memuat pesanan customer." & vbCrLf & ex.Message,
                "Dashboard",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )
        End Try

        parentPanel.Controls.Add(dgv)

    End Sub

    Private Sub FillCustomerInfo(parentPanel As Panel)

        Dim info1 As New Label With {
            .Text = "Estimasi Pengerjaan" & vbCrLf &
                    "Sesuai jenis layanan (mulai 1 hari)",
            .Location = New Point(20, 65),
            .Size = New Size(parentPanel.Width - 40, 52),
            .Font = New Font("Segoe UI", 10, FontStyle.Regular),
            .ForeColor = CText
        }

        Dim info2 As New Label With {
            .Text = "Layanan Antar-Jemput" & vbCrLf &
                    "Tersedia untuk penjemputan dan pengantaran laundry Anda.",
            .Location = New Point(20, 135),
            .Size = New Size(parentPanel.Width - 40, 60),
            .Font = New Font("Segoe UI", 10, FontStyle.Regular),
            .ForeColor = CText
        }

        parentPanel.Controls.Add(info1)
        parentPanel.Controls.Add(info2)

    End Sub

    ' ================================
    ' DATABASE HELPER
    ' ================================
    Private Function GetScalarSafe(
        sql As String,
        Optional params As Dictionary(Of String, Object) = Nothing
    ) As Object

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()

                Using cmd As New MySqlCommand(sql, conn)

                    If params IsNot Nothing Then
                        For Each p In params
                            cmd.Parameters.AddWithValue(
                                p.Key,
                                If(p.Value Is Nothing, DBNull.Value, p.Value)
                            )
                        Next
                    End If

                    Return cmd.ExecuteScalar()
                End Using
            End Using

        Catch
            Return 0
        End Try

    End Function

    Private Function GetTable(
        sql As String,
        Optional params As Dictionary(Of String, Object) = Nothing
    ) As DataTable

        Dim dt As New DataTable()

        Using conn As MySqlConnection = GetConnection()
            conn.Open()

            Using cmd As New MySqlCommand(sql, conn)

                If params IsNot Nothing Then
                    For Each p In params
                        cmd.Parameters.AddWithValue(
                            p.Key,
                            If(p.Value Is Nothing, DBNull.Value, p.Value)
                        )
                    Next
                End If

                Using da As New MySqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using

            End Using
        End Using

        Return dt

    End Function

    Private Function ToInt(value As Object) As Integer
        If value Is Nothing OrElse value Is DBNull.Value Then Return 0
        Dim n As Integer = 0
        Integer.TryParse(value.ToString(), n)
        Return n
    End Function

    ' ================================
    ' LOGOUT
    ' ================================
    Private Sub Logout(
        sender As Object,
        e As EventArgs
    )

        Dim result As DialogResult =
            MessageBox.Show(
                "Apakah kamu yakin ingin logout?",
                "Konfirmasi Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If result = DialogResult.Yes Then

            isLoggingOut = True
            Sesi.ClearSession()
            Me.Close()

        End If

    End Sub

    ' ================================
    ' FORM CLOSING
    ' ================================
    Private Sub FrmMain_FormClosing(
        sender As Object,
        e As FormClosingEventArgs
    ) Handles MyBase.FormClosing

        If isLoggingOut Then Return

        If e.CloseReason = CloseReason.UserClosing Then

            Dim result As DialogResult =
                MessageBox.Show(
                    "Apakah kamu ingin keluar dari aplikasi?",
                    "Konfirmasi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                )

            If result = DialogResult.No Then
                e.Cancel = True
            Else
                Sesi.ClearSession()
            End If

        End If

    End Sub


    Private Sub RapikanSidebarDashboard()

        ' Cari tombol berdasarkan teks yang tampil
        Dim daftarMenu As String() = {
        "Dashboard",
        "Pesanan Pelanggan",
        "Master Layanan",
        "Master Pengguna",
        "Pembayaran",
        "Transaksi Pesanan",
        "Antar-Jemput",
        "Laporan"
    }

        Dim tombolMenu As New List(Of Control)

        For Each namaMenu As String In daftarMenu

            Dim tombol As Control = CariTombolSidebar(Me, namaMenu)

            If tombol IsNot Nothing Then
                tombolMenu.Add(tombol)
            End If

        Next

        ' Susun tombol dari atas ke bawah
        Dim posisiY As Integer = 125
        Dim tinggiTombol As Integer = 42
        Dim jarak As Integer = 5

        For Each tombol As Control In tombolMenu

            tombol.Anchor = AnchorStyles.Top Or AnchorStyles.Left

            tombol.SetBounds(
            12,
            posisiY,
            250,
            tinggiTombol
        )

            posisiY += tinggiTombol + jarak

        Next

    End Sub


    Private Function CariTombolSidebar(
    induk As Control,
    teksTombol As String
) As Control

        For Each kontrol As Control In induk.Controls

            If TypeOf kontrol Is Button OrElse
           kontrol.GetType().Name.Contains("Guna2Button") Then

                If kontrol.Text.Trim().Equals(
                teksTombol,
                StringComparison.OrdinalIgnoreCase
            ) Then
                    Return kontrol
                End If

            End If

            Dim hasil As Control =
            CariTombolSidebar(kontrol, teksTombol)

            If hasil IsNot Nothing Then Return hasil

        Next

        Return Nothing

    End Function


End Class