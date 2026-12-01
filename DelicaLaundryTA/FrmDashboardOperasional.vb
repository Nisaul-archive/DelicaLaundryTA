
Imports MySql.Data.MySqlClient
Imports System.Globalization
Imports System.Windows.Forms.DataVisualization.Charting

Public Class FrmDashboardOperasional

    Private Sub FrmDashboardOperasional_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        If Not {"owner", "staff", "kurir"}.
            Contains(UserSession.Role) Then

            MessageBox.Show("Akses dashboard ditolak.")
            Me.Close()
            Return

        End If

        Dim roleTampil As String = ""

        Select Case UserSession.Role.ToLower()
            Case "owner"
                roleTampil = "Owner"

            Case "staff"
                roleTampil = "Staff"

            Case "kurir"
                roleTampil = "Kurir"

            Case Else
                roleTampil = "Tidak Diketahui"
        End Select

        lblUser.Text = "User : " & roleTampil

        lblTanggal.Text =
            DateTime.Now.ToString(
                "dddd, dd MMMM yyyy",
                New CultureInfo("id-ID"))

        ApplyRoleAccess()

        SetupDashboard()

        LoadDashboard()

    End Sub

    Private Sub ApplyRoleAccess()

        btnDashboard.Visible = CanAccess("dashboard")
        btnMasterCustomer.Visible = CanAccess("pelanggan")
        btnMasterService.Visible = CanAccess("layanan")
        btnMasterUser.Visible = CanAccess("pengguna")
        btnTransaksi.Visible = CanAccess("transaksi")
        btnPayment.Visible = CanAccess("pembayaran")
        btnAntarJemput.Visible = CanAccess("antarjemput")
        btnLaporan.Visible = CanAccess("laporan")

    End Sub

    Private Sub SetupDashboard()

        ' Pengaturan grafik status pesanan
        chrStatusPesanan.Dock = DockStyle.Fill
        chrStatusPesanan.Series.Clear()
        chrStatusPesanan.Titles.Clear()

        chrStatusPesanan.Titles.Add(
            "Status Pesanan")

        chrStatusPesanan.Legends.Clear()

        Dim legend As New Legend("Legend1")
        chrStatusPesanan.Legends.Add(legend)

        Dim series As New Series("Status")
        series.ChartType = SeriesChartType.Doughnut
        series.IsValueShownAsLabel = True
        series.Label = "#VALX (#VALY)"
        series.Legend = "Legend1"

        chrStatusPesanan.Series.Add(series)

        ' Pengaturan daftar aktivitas
        lvAktivitas.Dock = DockStyle.Fill
        lvAktivitas.View = View.Details
        lvAktivitas.FullRowSelect = True
        lvAktivitas.GridLines = True
        lvAktivitas.Columns.Clear()
        lvAktivitas.Items.Clear()

        lvAktivitas.Columns.Add("No. Pesanan", 105)
        lvAktivitas.Columns.Add("Pelanggan", 110)
        lvAktivitas.Columns.Add("Status", 100)
        lvAktivitas.Columns.Add("Tanggal", 130)

    End Sub

    Private Sub LoadDashboard()

        Try

            Using conn As MySqlConnection = GetConnection()

                Dim awalBulan As New Date(
                    Date.Today.Year,
                    Date.Today.Month,
                    1)

                Dim akhirBulan As Date =
                    awalBulan.AddMonths(1)

                Dim sql As String =
                    "SELECT " &
                    "COUNT(*) AS total_order, " &
                    "SUM(CASE WHEN order_status='Selesai' " &
                    "THEN 1 ELSE 0 END) AS selesai, " &
                    "(SELECT IFNULL(SUM(total_dibayar),0) " &
                    "FROM payments " &
                    "WHERE payment_date >= @awal " &
                    "AND payment_date < @akhir) AS revenue " &
                    "FROM orders"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "@awal", awalBulan)

                    cmd.Parameters.AddWithValue(
                        "@akhir", akhirBulan)

                    Using rd = cmd.ExecuteReader()

                        If rd.Read() Then

                            lblTotalPesanan.Text =
                                rd("total_order").ToString()

                            lblPesananSelesai.Text =
                                If(IsDBNull(rd("selesai")),
                                   0, rd("selesai")).ToString()

                            lblPendapatan.Text =
                                "Rp " &
                                Convert.ToDecimal(
                                    If(IsDBNull(rd("revenue")),
                                       0, rd("revenue"))
                                ).ToString("N0")

                        End If

                    End Using

                End Using

                ' Menghitung tugas antar-jemput aktif
                Dim sqlDelivery As String =
                    "SELECT COUNT(*) FROM deliveries " &
                    "WHERE delivery_status IN " &
                    "('Menunggu','Ditugaskan'," &
                    "'Dalam Perjalanan')"

                Using cmd As New MySqlCommand(
                    sqlDelivery, conn)

                    lblAntarJemput.Text =
                        cmd.ExecuteScalar().ToString()

                End Using

                ' Memuat grafik dan aktivitas
                LoadStatusChart(conn)
                LoadRecentActivity(conn)

            End Using

        Catch ex As Exception

            MessageBox.Show(
                "Gagal memuat dashboard: " & ex.Message)

        End Try

    End Sub

    Private Sub LoadStatusChart(
        conn As MySqlConnection
    )

        Dim sql As String =
            "SELECT order_status, COUNT(*) AS jumlah " &
            "FROM orders " &
            "GROUP BY order_status"

        chrStatusPesanan.Series(0).Points.Clear()

        Using cmd As New MySqlCommand(sql, conn)

            Using rd = cmd.ExecuteReader()

                While rd.Read()

                    chrStatusPesanan.Series(0).
                        Points.AddXY(
                            rd("order_status").ToString(),
                            Convert.ToInt32(rd("jumlah")))

                End While

            End Using

        End Using

    End Sub

    Private Sub LoadRecentActivity(
        conn As MySqlConnection
    )

        lvAktivitas.Items.Clear()

        Dim sql As String =
            "SELECT o.order_no, " &
            "u.full_name AS nama_pelanggan, " &
            "o.order_status, o.order_date " &
            "FROM orders o " &
            "JOIN customers c ON o.customer_id=c.customer_id " &
            "JOIN users u ON c.user_id=u.user_id " &
            "ORDER BY o.order_date DESC " &
            "LIMIT 10"

        Using cmd As New MySqlCommand(sql, conn)

            Using rd = cmd.ExecuteReader()

                While rd.Read()

                    Dim item As New ListViewItem(
                        rd("order_no").ToString())

                    item.SubItems.Add(
                        rd("nama_pelanggan").ToString())

                    item.SubItems.Add(
                        rd("order_status").ToString())

                    item.SubItems.Add(
                        Convert.ToDateTime(
                            rd("order_date")
                        ).ToString("dd/MM/yyyy HH:mm"))

                    lvAktivitas.Items.Add(item)

                End While

            End Using

        End Using

    End Sub

    Private Sub btnMasterCustomer_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnMasterCustomer.Click

        CheckAccess("pelanggan")

        Dim f As New FrmCustomer()
        f.ShowDialog()

        LoadDashboard()

    End Sub

    Private Sub btnMasterService_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnMasterService.Click

        CheckAccess("layanan")

        Dim f As New FrmServices()
        f.ShowDialog()

        LoadDashboard()

    End Sub

    Private Sub btnMasterUser_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnMasterUser.Click

        CheckAccess("pengguna")

        Dim f As New FrmUser()
        f.ShowDialog()

        LoadDashboard()

    End Sub

    Private Sub btnTransaksi_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnTransaksi.Click

        CheckAccess("transaksi")

        Dim f As New FrmOrder()
        f.ShowDialog()

        LoadDashboard()

    End Sub

    Private Sub btnPayment_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnPayment.Click

        CheckAccess("pembayaran")

        Dim f As New FrmPayment()
        f.ShowDialog()

        LoadDashboard()

    End Sub

    Private Sub btnAntarJemput_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnAntarJemput.Click

        CheckAccess("antarjemput")

        MessageBox.Show(
            "Menu antar-jemput sedang disiapkan.")

    End Sub

    Private Sub btnLaporan_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnLaporan.Click

        CheckAccess("laporan")

        Dim f As New FrmReportOrder()
        f.ShowDialog()

    End Sub

    Private Sub btnLogout_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnLogout.Click

        LogoutUser(Me)

    End Sub


End Class
