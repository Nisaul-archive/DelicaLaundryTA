Imports MySql.Data.MySqlClient

Public Class FrmOrder

    Private selectedOrderId As Integer = 0


    Private Sub FrmOrder_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        CheckAccess("transaksi")

        cmbOrderStatus.Items.Clear()

        cmbOrderStatus.Items.AddRange(
            New Object() {
                "Diterima",
                "Diproses",
                "Siap Diambil",
                "Dalam Pengantaran",
                "Selesai",
                "Dibatalkan"
            })

        LoadOrders()
        LoadStaff()
        If Not CanAccess("order") Then

            MessageBox.Show("Anda tidak memiliki hak akses!")

            Me.Close()
            Return

        End If

    End Sub

    Private Sub LoadOrders()

        Try

            Dim sql As String =
                "SELECT order_id,order_no,order_date," &
                "nama_pelanggan,phone,service_name," &
                "weight_qty,unit_price,total," &
                "order_status,payment_status " &
                "FROM v_order_staff " &
                "ORDER BY order_date DESC"

            dgvOrderDetail.DataSource = GetData(sql)

        Catch ex As Exception
            MessageBox.Show(
                "Gagal memuat pesanan: " & ex.Message)

        End Try

    End Sub

    Private Sub LoadStaff()

        Try

            Dim sql As String =
                "SELECT user_id,full_name FROM users " &
                "WHERE role='staff' AND status='Aktif'"

            Dim dt As DataTable = GetData(sql)

            cmbStaff.DataSource = dt
            cmbStaff.DisplayMember = "full_name"
            cmbStaff.ValueMember = "user_id"

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub dgvOrderDetail_CellClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    ) Handles dgvOrderDetail.CellClick

        If e.RowIndex < 0 Then Return

        Dim row = dgvOrderDetail.Rows(e.RowIndex)

        selectedOrderId =
            Convert.ToInt32(row.Cells("order_id").Value)

        txtOrderNo.Text =
            row.Cells("order_no").Value.ToString()

        dtpOrderDate.Value =
            Convert.ToDateTime(row.Cells("order_date").Value)

        txtNamaCustomer.Text =
            row.Cells("nama_pelanggan").Value.ToString()

        cmbService.Text =
            row.Cells("service_name").Value.ToString()

        nudQuantity.Value =
            Convert.ToDecimal(row.Cells("weight_qty").Value)

        txtUnitPrice.Text =
            Convert.ToDecimal(
            row.Cells("unit_price").Value).ToString("N0")

        lblTotalOrder.Text =
            Convert.ToDecimal(
            row.Cells("total").Value).ToString("N0")

        cmbOrderStatus.Text =
            row.Cells("order_status").Value.ToString()

    End Sub

    Private Sub btnUpdateOrder_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnUpdateOrder.Click

        CheckAccess("transaksi")

        If selectedOrderId = 0 Then
            MessageBox.Show("Pilih pesanan terlebih dahulu.")
            Return
        End If

        If cmbOrderStatus.SelectedIndex = -1 Then
            MessageBox.Show("Pilih status pesanan.")
            Return
        End If

        Try

            Dim sql As String =
                "UPDATE orders SET " &
                "order_status=@status,staff_id=@staff " &
                "WHERE order_id=@id"

            Using conn As MySqlConnection = GetConnection()

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "@status", cmbOrderStatus.Text)

                    cmd.Parameters.AddWithValue(
                        "@staff", UserSession.UserId)

                    cmd.Parameters.AddWithValue(
                        "@id", selectedOrderId)

                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show(
                "Status pesanan berhasil diperbarui.")

            LoadOrders()
            ResetForm()

        Catch ex As Exception

            MessageBox.Show(
                "Gagal memperbarui pesanan: " & ex.Message)

        End Try

    End Sub

    Private Sub btnCari_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnCari.Click

        Dim keyword As String =
            "%" & txtCari.Text.Trim() & "%"

        Try

            Using conn As MySqlConnection = GetConnection()

                Dim sql As String =
                    "SELECT order_id,order_no,order_date," &
                    "nama_pelanggan,phone,service_name," &
                    "weight_qty,unit_price,total," &
                    "order_status,payment_status " &
                    "FROM v_order_staff " &
                    "WHERE order_no LIKE @key " &
                    "OR nama_pelanggan LIKE @key " &
                    "OR phone LIKE @key " &
                    "ORDER BY order_date DESC"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@key", keyword)

                    Dim dt As New DataTable()

                    Using da As New MySqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using
                    dgvOrderDetail.DataSource = dt

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub ResetForm()

        selectedOrderId = 0

        txtOrderNo.Clear()
        txtNamaCustomer.Clear()
        txtUnitPrice.Clear()
        lblTotalOrder.Text = "Rp 0"

        nudQuantity.Value = 1

        cmbOrderStatus.SelectedIndex = -1

    End Sub

    Private Sub btnResetOrder_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnResetOrder.Click

        ResetForm()
        LoadOrders()

    End Sub

    Private Sub btnLogout_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnLogout.Click

        LogoutUser(Me)

    End Sub

End Class