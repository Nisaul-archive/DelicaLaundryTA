
Imports MySql.Data.MySqlClient
Imports System.Data

Public Class FrmCustomer

    Private selectedCustomerId As Integer = 0

    ' =========================================
    ' FORM LOAD
    ' =========================================
    Private Sub FrmCustomer_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        Try
            CheckAccess("customer")

            txtCustomerID.ReadOnly = True
            txtCustomerID.TabStop = False

            dgvCustomer.AutoGenerateColumns = True
            dgvCustomer.ReadOnly = True
            dgvCustomer.AllowUserToAddRows = False
            dgvCustomer.AllowUserToDeleteRows = False
            dgvCustomer.MultiSelect = False
            dgvCustomer.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect
            dgvCustomer.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill
            dgvCustomer.RowHeadersVisible = False

            ApplyRoleAccess()
            LoadCustomers()
            ResetCustomer()

        Catch ex As Exception
            TampilkanError("Gagal membuka Form Customer", ex)
        End Try

    End Sub

    ' =========================================
    ' HAK AKSES ROLE
    ' =========================================
    Private Sub ApplyRoleAccess()

        btnMasterUser.Visible =
            (Sesi.UserRole = "Owner")

        btnMasterUser.Enabled =
            (Sesi.UserRole = "Owner")

    End Sub

    ' =========================================
    ' PREVIEW ID CUSTOMER
    ' =========================================
    Private Function AmbilIdCustomerBerikutnya() As String

        Using conn As MySqlConnection = GetConnection()

            Dim sql As String =
                "SELECT COALESCE(MAX(customer_id),0)+1 " &
                "FROM customers"

            Using cmd As New MySqlCommand(sql, conn)

                Dim hasil As Object = cmd.ExecuteScalar()

                Return "CUST-" &
                    Convert.ToInt64(hasil).ToString("D3")

            End Using

        End Using

    End Function

    Private Sub TampilkanIdCustomerBerikutnya()

        Try
            txtCustomerID.Text =
                AmbilIdCustomerBerikutnya()

        Catch ex As Exception
            txtCustomerID.Clear()
            TampilkanError("Gagal mengambil ID Customer", ex)
        End Try

    End Sub

    ' =========================================
    ' LOAD DATA CUSTOMER
    ' =========================================
    Private Sub LoadCustomers(
        Optional keyword As String = ""
    )

        Try

            Dim sql As String =
    "SELECT " &
    "c.customer_id AS ID, " &
    "CONCAT('CUST-',LPAD(c.customer_id,3,'0')) AS `ID Customer`, " &
    "u.full_name AS `Nama Customer`, " &
    "c.phone AS `Nomor Telepon`, " &
    "c.address AS `Alamat` " &
    "FROM customers c " &
    "INNER JOIN users u ON c.user_id = u.user_id " &
    "WHERE u.full_name LIKE @key " &
    "OR u.username LIKE @key " &
    "OR c.phone LIKE @key " &
    "OR c.address LIKE @key " &
    "OR CAST(c.customer_id AS CHAR) LIKE @key " &
    "ORDER BY c.customer_id DESC"

            Using conn As MySqlConnection = GetConnection()

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "@key",
                        "%" & keyword.Trim() & "%"
                    )

                    Using da As New MySqlDataAdapter(cmd)

                        Dim dt As New DataTable()
                        da.Fill(dt)

                        dgvCustomer.DataSource = dt

                    End Using

                End Using

            End Using

            If dgvCustomer.Columns.Contains("ID") Then
                dgvCustomer.Columns("ID").Visible = False
            End If

            dgvCustomer.ClearSelection()

        Catch ex As Exception
            TampilkanError("Gagal memuat data Customer", ex)
        End Try

    End Sub

    ' =========================================
    ' VALIDASI INPUT
    ' =========================================
    Private Function ValidasiCustomer() As Boolean

        If String.IsNullOrWhiteSpace(txtCustomerName.Text) Then

            MessageBox.Show("Nama Customer wajib diisi.")
            txtCustomerName.Focus()
            Return False

        End If

        If String.IsNullOrWhiteSpace(txtPhone.Text) Then

            MessageBox.Show("Nomor telepon wajib diisi.")
            txtPhone.Focus()
            Return False

        End If

        If String.IsNullOrWhiteSpace(txtAddress.Text) Then

            MessageBox.Show("Alamat Customer wajib diisi.")
            txtAddress.Focus()
            Return False

        End If

        If txtPhone.Text.Trim().Length > 20 Then

            MessageBox.Show("Nomor telepon maksimal 20 karakter.")
            txtPhone.Focus()
            Return False

        End If

        Return True

    End Function

    ' =========================================
    ' SIMPAN CUSTOMER
    ' =========================================
    Private Sub btnSaveCustomer_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSaveCustomer.Click

        CheckAccess("customer")

        If selectedCustomerId <> 0 Then

            MessageBox.Show(
                "Data Customer sedang dipilih. " &
                "Gunakan tombol Edit atau Reset."
            )

            Return

        End If

        If Not ValidasiCustomer() Then Return

        Try

            Dim sql As String =
                "INSERT INTO customers " &
                "(customer_name, phone, address) " &
                "VALUES (@name, @phone, @address)"

            Using conn As MySqlConnection = GetConnection()

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "@name",
                        txtCustomerName.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@phone",
                        txtPhone.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@address",
                        txtAddress.Text.Trim()
                    )

                    cmd.ExecuteNonQuery()

                    Dim idBaru As Long = cmd.LastInsertedId

                    MessageBox.Show(
                        "Customer berhasil ditambahkan." &
                        vbCrLf &
                        "ID Customer: CUST-" &
                        idBaru.ToString("D3"),
                        "Berhasil",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    )

                End Using

            End Using

            LoadCustomers(txtSearchCustomer.Text)
            ResetCustomer()

        Catch ex As MySqlException When ex.Number = 1062

            TampilkanError("Data Customer terduplikasi", ex)

        Catch ex As Exception

            TampilkanError("Gagal menyimpan Customer", ex)

        End Try

    End Sub

    ' =========================================
    ' EDIT CUSTOMER
    ' =========================================
    Private Sub btnUpdateCustomer_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnUpdateCustomer.Click

        CheckAccess("customer")

        If selectedCustomerId = 0 Then

            MessageBox.Show(
                "Pilih data Customer dari tabel terlebih dahulu."
            )

            Return

        End If

        If Not ValidasiCustomer() Then Return

        Try

            Dim sql As String =
                "UPDATE customers SET " &
                "customer_name=@name, " &
                "phone=@phone, " &
                "address=@address " &
                "WHERE customer_id=@id"

            Using conn As MySqlConnection = GetConnection()

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "@name",
                        txtCustomerName.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@phone",
                        txtPhone.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@address",
                        txtAddress.Text.Trim()
                    )

                    cmd.Parameters.AddWithValue(
                        "@id",
                        selectedCustomerId
                    )

                    Dim hasil As Integer = cmd.ExecuteNonQuery()

                    If hasil > 0 Then

                        MessageBox.Show(
                            "Data Customer berhasil diperbarui."
                        )

                    Else

                        MessageBox.Show(
                            "Tidak ada perubahan data Customer."
                        )

                    End If

                End Using

            End Using

            LoadCustomers(txtSearchCustomer.Text)
            ResetCustomer()

        Catch ex As Exception

            TampilkanError("Gagal mengubah data Customer", ex)

        End Try

    End Sub

    ' =========================================
    ' HAPUS CUSTOMER
    ' =========================================
    Private Sub btnDeleteCustomer_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDeleteCustomer.Click

        CheckAccess("customer")

        If selectedCustomerId = 0 Then

            MessageBox.Show(
                "Pilih Customer yang akan dihapus."
            )

            Return

        End If

        Dim konfirmasi As DialogResult =
            MessageBox.Show(
                "Apakah Anda yakin ingin menghapus Customer ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If konfirmasi <> DialogResult.Yes Then Return

        Try

            Dim sql As String =
                "DELETE FROM customers WHERE customer_id=@id"

            Using conn As MySqlConnection = GetConnection()

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "@id",
                        selectedCustomerId
                    )

                    Dim hasil As Integer = cmd.ExecuteNonQuery()

                    If hasil > 0 Then

                        MessageBox.Show(
                            "Data Customer berhasil dihapus."
                        )

                    Else

                        MessageBox.Show(
                            "Data Customer tidak ditemukan."
                        )

                    End If

                End Using

            End Using

            LoadCustomers(txtSearchCustomer.Text)
            ResetCustomer()

        Catch ex As MySqlException When ex.Number = 1451

            MessageBox.Show(
                "Customer tidak dapat dihapus karena masih " &
                "terhubung dengan transaksi atau data lainnya.",
                "Tidak Dapat Menghapus",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

        Catch ex As Exception

            TampilkanError("Gagal menghapus Customer", ex)

        End Try

    End Sub

    ' =========================================
    ' RESET CUSTOMER
    ' =========================================
    Private Sub ResetCustomer()

        selectedCustomerId = 0

        txtCustomerID.Clear()
        txtCustomerName.Clear()
        txtPhone.Clear()
        txtAddress.Clear()

        btnSaveCustomer.Enabled = True
        btnUpdateCustomer.Enabled = False
        btnDeleteCustomer.Enabled = False

        dgvCustomer.ClearSelection()

        TampilkanIdCustomerBerikutnya()

        txtCustomerName.Focus()

    End Sub

    Private Sub btnResetCustomer_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnResetCustomer.Click

        ResetCustomer()

    End Sub

    ' =========================================
    ' PENCARIAN CUSTOMER
    ' =========================================
    Private Sub btnSearchCustomer_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSearchCustomer.Click

        LoadCustomers(txtSearchCustomer.Text)

    End Sub

    Private Sub txtSearchCustomer_TextChanged(
        sender As Object,
        e As EventArgs
    ) Handles txtSearchCustomer.TextChanged

        LoadCustomers(txtSearchCustomer.Text)

    End Sub

    ' =========================================
    ' PILIH DATA DARI DATAGRIDVIEW
    ' =========================================
    Private Sub dgvCustomer_CellClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    ) Handles dgvCustomer.CellClick

        If e.RowIndex < 0 Then Return

        Try

            Dim row As DataGridViewRow =
                dgvCustomer.Rows(e.RowIndex)

            selectedCustomerId =
                Convert.ToInt32(row.Cells("ID").Value)

            txtCustomerID.Text =
                row.Cells("ID Customer").Value.ToString()

            txtCustomerName.Text =
                row.Cells("Nama Customer").Value.ToString()

            txtPhone.Text =
                row.Cells("Nomor Telepon").Value.ToString()

            txtAddress.Text =
                row.Cells("Alamat").Value.ToString()

            btnSaveCustomer.Enabled = False
            btnUpdateCustomer.Enabled = True
            btnDeleteCustomer.Enabled = True

        Catch ex As Exception

            TampilkanError(
                "Gagal mengambil data Customer",
                ex
            )

        End Try

    End Sub
    Private Sub TampilkanError(pesan As String, ex As Exception)

        MessageBox.Show(
        pesan & vbCrLf & vbCrLf &
        "Detail Error: " & ex.Message,
        "Terjadi Kesalahan",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error
    )

    End Sub
End Class
