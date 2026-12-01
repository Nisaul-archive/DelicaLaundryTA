
Imports MySql.Data.MySqlClient

Public Class FrmPayment

    Private selectedPaymentId As Integer = 0
    Private selectedOrderId As Integer = 0

    ' =========================================
    ' LOAD FORM
    ' =========================================

    Private Sub FrmPayment_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        CheckAccess("pembayaran")

        txtPaymentMethod.Clear()
        LoadPayments()
        If Not CanAccess("Payment") Then

            MessageBox.Show("Anda tidak memiliki hak akses!")

            Me.Close()
            Return

        End If

    End Sub

    ' =========================================
    ' LOAD DATA PEMBAYARAN
    ' =========================================

    Private Sub LoadPayments()

        Try

            Dim sql As String =
                "SELECT p.payment_id, p.payment_code, " &
                "o.order_id, o.order_no, " &
                "u.full_name AS nama_pelanggan, " &
                "p.total_tagihan, p.total_dibayar, " &
                "(p.total_tagihan-p.total_dibayar) AS sisa_tagihan, " &
                "p.payment_method, p.payment_status, p.payment_date " &
                "FROM payments p " &
                "JOIN orders o ON p.order_id=o.order_id " &
                "JOIN customers c ON o.customer_id=c.customer_id " &
                "JOIN users u ON c.user_id=u.user_id " &
                "ORDER BY o.order_date DESC"

            dgvPayment.DataSource = GetData(sql)

        Catch ex As Exception

            MessageBox.Show(
                "Gagal memuat pembayaran: " & ex.Message)

        End Try

    End Sub

    ' =========================================
    ' PILIH DATA GRID
    ' =========================================

    Private Sub dgvPayment_CellClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    ) Handles dgvPayment.CellClick

        If e.RowIndex < 0 Then Return

        Dim row = dgvPayment.Rows(e.RowIndex)

        selectedPaymentId =
            Convert.ToInt32(row.Cells("payment_id").Value)

        selectedOrderId =
            Convert.ToInt32(row.Cells("order_id").Value)

        txtPaymentID.Text =
            row.Cells("payment_code").Value.ToString()

        txtNoPesanan.Text =
            row.Cells("order_no").Value.ToString()

        txtCustomerName.Text =
            row.Cells("nama_pelanggan").Value.ToString()

        txtGrandTotal.Text =
            Convert.ToDecimal(
                row.Cells("total_tagihan").Value
            ).ToString("N0")

        txtTotalPaid.Text =
            Convert.ToDecimal(
                row.Cells("total_dibayar").Value
            ).ToString("N0")

        txtPaymentMethod.Text =
            row.Cells("payment_method").Value.ToString()

        lblPaymentStatusValue.Text =
            row.Cells("payment_status").Value.ToString()

        numPaymentAmount.Value = 0

    End Sub

    ' =========================================
    ' HITUNG SISA TAGIHAN
    ' =========================================

    Private Sub numPaymentAmount_ValueChanged(
        sender As Object,
        e As EventArgs
    ) Handles numPaymentAmount.ValueChanged

        Dim tagihan As Decimal = 0
        Dim dibayar As Decimal = 0

        Decimal.TryParse(txtGrandTotal.Text, tagihan)
        Decimal.TryParse(txtTotalPaid.Text, dibayar)

        Dim sisa As Decimal =
            Math.Max(0, tagihan - dibayar)

        Dim nominal As Decimal =
            numPaymentAmount.Value
    End Sub

    ' =========================================
    ' SIMPAN PEMBAYARAN
    ' =========================================

    Private Sub btnSaveCustomer_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSaveCustomer.Click

        CheckAccess("pembayaran")

        If selectedPaymentId = 0 Then

            MessageBox.Show(
                "Pilih transaksi pembayaran terlebih dahulu.")

            Return

        End If

        If numPaymentAmount.Value <= 0 Then

            MessageBox.Show(
                "Nominal pembayaran harus lebih dari nol.")

            Return

        End If

        Dim metode As String =
            txtPaymentMethod.Text.Trim()

        If Not {"Tunai", "Transfer", "QRIS"}.Contains(metode) Then

            MessageBox.Show(
                "Metode pembayaran harus Tunai, Transfer, atau QRIS.")

            Return

        End If

        Try

            Using conn As MySqlConnection = GetConnection()

                Using trans = conn.BeginTransaction()

                    Try

                        Dim sql As String =
                            "UPDATE payments SET " &
                            "payment_status = CASE " &
                            "WHEN total_dibayar + @bayar >= total_tagihan " &
                            "THEN 'Lunas' " &
                            "ELSE 'Belum Dibayar' END, " &
                            "total_dibayar = total_dibayar + @bayar, " &
                            "payment_method = @method, " &
                            "payment_date = NOW(), " &
                            "received_by = @staff " &
                            "WHERE payment_id = @id " &
                            "AND @bayar <= (total_tagihan-total_dibayar)"

                        Using cmd As New MySqlCommand(
                            sql, conn, trans)

                            cmd.Parameters.AddWithValue(
                                "@bayar",
                                numPaymentAmount.Value)

                            cmd.Parameters.AddWithValue(
                                "@method",
                                metode)

                            cmd.Parameters.AddWithValue(
                                "@staff",
                                UserSession.UserId)

                            cmd.Parameters.AddWithValue(
                                "@id",
                                selectedPaymentId)

                            If cmd.ExecuteNonQuery() = 0 Then

                                Throw New Exception(
                                    "Nominal pembayaran melebihi sisa tagihan atau transaksi tidak ditemukan.")

                            End If

                        End Using

                        trans.Commit()

                    Catch

                        trans.Rollback()
                        Throw

                    End Try

                End Using

            End Using

            MessageBox.Show(
                "Pembayaran berhasil dicatat.",
                "Informasi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            LoadPayments()
            ResetForm()

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menyimpan pembayaran: " & ex.Message)

        End Try

    End Sub

    ' =========================================
    ' EDIT PEMBAYARAN
    ' =========================================

    Private Sub btnUpdateCustomer_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnUpdateCustomer.Click

        If selectedPaymentId = 0 Then

            MessageBox.Show(
                "Pilih transaksi pembayaran terlebih dahulu.")

            Return

        End If

        MessageBox.Show(
            "Pembayaran yang sudah tercatat tidak dapat diubah melalui tombol Edit. " &
            "Gunakan tombol Simpan untuk mencatat pembayaran berikutnya.")

    End Sub

    ' =========================================
    ' CARI PEMBAYARAN
    ' =========================================

    Private Sub btnCari_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnCari.Click

        Try

            Using conn As MySqlConnection = GetConnection()

                Dim sql As String =
                    "SELECT p.payment_id, p.payment_code, " &
                    "o.order_id, o.order_no, " &
                    "u.full_name AS nama_pelanggan, " &
                    "p.total_tagihan, p.total_dibayar, " &
                    "(p.total_tagihan-p.total_dibayar) AS sisa_tagihan, " &
                    "p.payment_method, p.payment_status, p.payment_date " &
                    "FROM payments p " &
                    "JOIN orders o ON p.order_id=o.order_id " &
                    "JOIN customers c ON o.customer_id=c.customer_id " &
                    "JOIN users u ON c.user_id=u.user_id " &
                    "WHERE p.payment_code LIKE @key " &
                    "OR o.order_no LIKE @key " &
                    "OR u.full_name LIKE @key " &
                    "ORDER BY o.order_date DESC"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "@key",
                        "%" & txtCari.Text.Trim() & "%")

                    Dim dt As New DataTable()

                    Using da As New MySqlDataAdapter(cmd)

                        da.Fill(dt)

                    End Using

                    dgvPayment.DataSource = dt

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show(
                "Gagal mencari pembayaran: " & ex.Message)

        End Try

    End Sub

    ' =========================================
    ' RESET FORM
    ' =========================================

    Private Sub ResetForm()

        selectedPaymentId = 0
        selectedOrderId = 0

        txtPaymentID.Clear()
        txtNoPesanan.Clear()
        txtCustomerName.Clear()

        txtGrandTotal.Clear()
        txtTotalPaid.Clear()

        txtPaymentMethod.Clear()

        numPaymentAmount.Value = 0

        lblPaymentStatusValue.Text =
            "Belum Dibayar"

    End Sub

    Private Sub btnResetCustomer_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnResetCustomer.Click

        ResetForm()
        LoadPayments()

    End Sub

    ' =========================================
    ' LOGOUT
    ' =========================================

    Private Sub btnLogout_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnLogout.Click

        LogoutUser(Me)

    End Sub

End Class
