Imports MySql.Data.MySqlClient

Public Class FrmServices

    Private selectedId As Integer = 0

    Private Sub FrmServices_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        CheckAccess("layanan")

        cmbPricingType.Items.AddRange(
            New Object() {"Kg", "Pcs"})

        cmbIsActive.Items.AddRange(
            New Object() {"Aktif", "Nonaktif"})

        LoadServices()
        If Not CanAccess("Layanan") Then

            MessageBox.Show("Anda tidak memiliki hak akses!")

            Me.Close()
            Return

        End If
    End Sub

    Private Sub LoadServices()

        dgvServices.DataSource =
            GetData(
                "SELECT service_id,service_code,service_name," &
                "calculation_type,price,estimated_days," &
                "express_fee,service_status FROM services")

    End Sub

    Private Sub btnSaveService_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSaveService.Click

        CheckAccess("layanan")

        If txtServiceName.Text.Trim() = "" OrElse
           cmbPricingType.SelectedIndex = -1 Then

            MessageBox.Show("Lengkapi data layanan.")
            Return

        End If

        Try

            Using conn As MySqlConnection = GetConnection()

                Dim sql As String =
                    "INSERT INTO services " &
                    "(service_code,service_name,calculation_type," &
                    "price,estimated_days,express_fee,service_status) " &
                    "VALUES (@code,@name,@type,@price,@days,@express,@status)"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "@code",
                        "LYN" & DateTime.Now.ToString("yyyyMMddHHmmssfff"))

                    cmd.Parameters.AddWithValue(
                        "@name", txtServiceName.Text.Trim())

                    cmd.Parameters.AddWithValue(
                        "@type", cmbPricingType.Text)

                    cmd.Parameters.AddWithValue(
                        "@price", numUnitPrice.Value)

                    cmd.Parameters.AddWithValue(
                        "@days", numEstimatedDays.Value)

                    cmd.Parameters.AddWithValue(
                        "@express", numExpressFee.Value)

                    cmd.Parameters.AddWithValue(
                        "@status", cmbIsActive.Text)

                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Layanan berhasil ditambahkan.")

            LoadServices()
            ResetForm()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub dgvServices_CellClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    ) Handles dgvServices.CellClick

        If e.RowIndex < 0 Then Return

        Dim row = dgvServices.Rows(e.RowIndex)

        selectedId =
            Convert.ToInt32(row.Cells("service_id").Value)

        txtServiceID.Text =
            row.Cells("service_code").Value.ToString()

        txtServiceName.Text =
            row.Cells("service_name").Value.ToString()

        cmbPricingType.Text =
            row.Cells("calculation_type").Value.ToString()

        numUnitPrice.Value =
            Convert.ToDecimal(row.Cells("price").Value)

        numEstimatedDays.Value =
            Convert.ToDecimal(row.Cells("estimated_days").Value)

        numExpressFee.Value =
            Convert.ToDecimal(row.Cells("express_fee").Value)

        cmbIsActive.Text =
            row.Cells("service_status").Value.ToString()

    End Sub

    Private Sub btnUpdateService_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnUpdateService.Click

        If selectedId = 0 Then Return

        Try

            Using conn As MySqlConnection = GetConnection()

                Dim sql As String =
                    "UPDATE services SET " &
                    "service_name=@name," &
                    "calculation_type=@type," &
                    "price=@price," &
                    "estimated_days=@days," &
                    "express_fee=@express," &
                    "service_status=@status " &
                    "WHERE service_id=@id"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "@name", txtServiceName.Text)

                    cmd.Parameters.AddWithValue(
                        "@type", cmbPricingType.Text)

                    cmd.Parameters.AddWithValue(
                        "@price", numUnitPrice.Value)

                    cmd.Parameters.AddWithValue(
                        "@days", numEstimatedDays.Value)

                    cmd.Parameters.AddWithValue(
                        "@express", numExpressFee.Value)

                    cmd.Parameters.AddWithValue(
                        "@status", cmbIsActive.Text)

                    cmd.Parameters.AddWithValue("@id", selectedId)

                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Layanan berhasil diperbarui.")

            LoadServices()
            ResetForm()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub btnDeleteService_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDeleteService.Click

        If selectedId = 0 Then Return

        If MessageBox.Show(
            "Hapus layanan ini?",
            "Konfirmasi",
            MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return

        Try

            Using conn As MySqlConnection = GetConnection()

                Dim sql As String =
                    "DELETE FROM services WHERE service_id=@id"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@id", selectedId)
                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Layanan berhasil dihapus.")

            LoadServices()
            ResetForm()

        Catch ex As Exception

            MessageBox.Show(
                "Layanan tidak dapat dihapus jika sudah digunakan dalam transaksi. " &
                ex.Message)

        End Try

    End Sub

    Private Sub btnCari_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnCari.Click

        Using conn As MySqlConnection = GetConnection()

            Dim sql As String =
                "SELECT * FROM services " &
                "WHERE service_name LIKE @key " &
                "OR service_code LIKE @key"

            Using cmd As New MySqlCommand(sql, conn)

                cmd.Parameters.AddWithValue(
                    "@key", "%" & txtCari.Text & "%")

                Dim dt As New DataTable()

                Using da As New MySqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using

                dgvServices.DataSource = dt

            End Using

        End Using

    End Sub

    Private Sub ResetForm()

        selectedId = 0

        txtServiceID.Clear()
        txtServiceName.Clear()

        cmbPricingType.SelectedIndex = -1
        cmbIsActive.SelectedIndex = -1

        numUnitPrice.Value = 0
        numEstimatedDays.Value = 1
        numExpressFee.Value = 0

    End Sub

    Private Sub btnResetService_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnResetService.Click

        ResetForm()
        LoadServices()

    End Sub

    Private Sub btnLogout_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnLogout.Click

        LogoutUser(Me)

    End Sub

End Class