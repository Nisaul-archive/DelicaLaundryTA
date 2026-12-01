Imports MySql.Data.MySqlClient

Public Class FrmDashboardCustomer

    Private Sub FrmDashboardCustomer_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        If UserSession.Role <> "customer" Then

            MessageBox.Show("Akses customer ditolak.")
            Me.Close()
            Return

        End If


        lblCustomerName.Text = UserSession.FullName
        lblWelcome.Text =
            "Selamat Datang, " & UserSession.FullName & "!"

        LoadCustomerDashboard()

    End Sub

    Private Sub LoadCustomerDashboard()

        Try

            Using conn As MySqlConnection = GetConnection()

                Dim sql As String =
                    "SELECT " &
                    "COUNT(*) AS total, " &
                    "SUM(CASE WHEN order_status='Diproses' " &
                    "THEN 1 ELSE 0 END) AS proses, " &
                    "SUM(CASE WHEN order_status='Selesai' " &
                    "THEN 1 ELSE 0 END) AS selesai " &
                    "FROM orders o " &
                    "JOIN customers c ON o.customer_id=c.customer_id " &
                    "WHERE c.user_id=@uid"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "@uid", UserSession.UserId)

                    Using rd = cmd.ExecuteReader()

                        If rd.Read() Then

                            lblTotalPesananCust.Text =
                                rd("total").ToString()

                            lblProsesCust.Text =
                                rd("proses").ToString()

                            lblSelesaiCust.Text =
                                rd("selesai").ToString()

                        End If

                    End Using

                End Using

                Dim sqlPayment As String =
                    "SELECT IFNULL(SUM(p.total_tagihan-" &
                    "p.total_dibayar),0) " &
                    "FROM payments p " &
                    "JOIN orders o ON p.order_id=o.order_id " &
                    "JOIN customers c ON o.customer_id=c.customer_id " &
                    "WHERE c.user_id=@uid " &
                    "AND p.payment_status <> 'Lunas'"

                Using cmd As New MySqlCommand(sqlPayment, conn)

                    cmd.Parameters.AddWithValue(
                        "@uid", UserSession.UserId)

                    lblBelumDibayarCust.Text =
                        "Rp " & Convert.ToDecimal(
                        cmd.ExecuteScalar()).ToString("N0")

                End Using

            End Using

            LoadHistory()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub LoadHistory()

        Dim sql As String =
            "SELECT order_no, order_date, service_name, " &
            "weight_qty, total, order_status, payment_status " &
            "FROM v_order_customer " &
            "WHERE customer_id=(" &
            "SELECT customer_id FROM customers WHERE user_id=" &
            UserSession.UserId.ToString() & ") " &
            "ORDER BY order_date DESC"

        dgvRiwayatPesanan.DataSource = GetData(sql)

    End Sub

    Private Sub btnPemesanan_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnPemesanan.Click

        CheckAccess("pemesanan")

        Dim f As New FrmCustomer()
        f.ShowDialog()

        LoadCustomerDashboard()

    End Sub

    Private Sub btnPembayaran_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnPembayaran.Click

        CheckAccess("pembayarancustomer")

        'Dim f As New FrmPaymentCustomer()
        'f.ShowDialog()

        LoadCustomerDashboard()

    End Sub

    Private Sub btnLogout_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnLogout.Click

        LogoutUser(Me)

    End Sub

End Class