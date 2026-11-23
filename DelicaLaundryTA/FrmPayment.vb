
Imports MySqlConnector
Imports System.Data
Imports System.Globalization
Imports System.Drawing
Imports System.Collections.Generic
Imports System.Windows.Forms

Public Class FrmPayment

    ' ==========================================
    ' 1. DEKLARASI KOMPONEN
    ' ==========================================

    Private cboOrder As New ComboBox()
    Private txtCustomer As New TextBox()
    Private dtPayment As New DateTimePicker()

    Private cboMethod As New ComboBox()
    Private numAmount As New NumericUpDown()

    Private txtBill As New TextBox()
    Private txtPaid As New TextBox()
    Private lblStatus As New Label()

    Private txtSearch As New TextBox()
    Private dgvPayments As New DataGridView()

    Private btnSave As New Button()
    Private btnEdit As New Button()
    Private btnDelete As New Button()
    Private btnReset As New Button()
    Private btnSearch As New Button()

    Private currentPaymentID As Integer = 0
    Private currentOrderID As Long = 0

    Private ReadOnly idCulture As CultureInfo =
        CultureInfo.GetCultureInfo("id-ID")

    ' ==========================================
    ' 2. FORM LOAD
    ' ==========================================

    Private Sub FrmPayment_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        If Not Sesi.CanAccessPayment() Then

            MessageBox.Show(
                "Form Pembayaran hanya dapat diakses oleh Owner dan Staff Laundry.",
                "Akses Ditolak",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Me.Close()
            Return

        End If

        Try

            BuildUI()
            LoadOrders()
            LoadPayments()
            ResetForm()

        Catch ex As Exception

            MessageBox.Show(
                "Gagal membuka Form Pembayaran: " & ex.Message,
                "Kesalahan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub

    ' ==========================================
    ' 3. MEMBUAT DESAIN FORM
    ' ==========================================

    Private Sub BuildUI()

        Me.Text = "Delica Laundry - Transaksi Pembayaran"
        Me.Size = New Size(1150, 780)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(194, 229, 248)

        Dim header As New Label With {
            .Text = "TRANSAKSI PEMBAYARAN",
            .Dock = DockStyle.Top,
            .Height = 55,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 18, FontStyle.Bold),
            .BackColor = Color.FromArgb(52, 115, 190),
            .ForeColor = Color.White
        }

        Me.Controls.Add(header)

        Dim panel As New Panel With {
            .Location = New Point(15, 70),
            .Size = New Size(1100, 660),
            .BackColor = Color.White,
            .Anchor = AnchorStyles.Top Or
                      AnchorStyles.Bottom Or
                      AnchorStyles.Left Or
                      AnchorStyles.Right
        }

        Me.Controls.Add(panel)

        Dim group As New Label With {
            .Text = "Form Data Pembayaran",
            .Location = New Point(10, 10),
            .Size = New Size(1070, 35),
            .BackColor = Color.FromArgb(215, 222, 228),
            .ForeColor = Color.Gray,
            .Font = New Font("Segoe UI", 11)
        }

        panel.Controls.Add(group)

        ' ID PEMBAYARAN

        AddLabel(panel, "ID Pembayaran", 15, 60)

        txtPaymentID.SetBounds(180, 55, 240, 30)
        txtPaymentID.ReadOnly = True
        panel.Controls.Add(txtPaymentID)

        ' TOTAL TAGIHAN

        AddLabel(panel, "Total Tagihan", 600, 60)

        txtBill.SetBounds(770, 55, 240, 30)
        txtBill.ReadOnly = True
        panel.Controls.Add(txtBill)

        ' NOMOR PESANAN

        AddLabel(panel, "No. Pesanan", 15, 105)

        cboOrder.SetBounds(180, 100, 240, 30)
        cboOrder.DropDownStyle = ComboBoxStyle.DropDownList
        panel.Controls.Add(cboOrder)

        ' TOTAL DIBAYAR

        AddLabel(panel, "Total Dibayar", 600, 105)

        txtPaid.SetBounds(770, 100, 240, 30)
        txtPaid.ReadOnly = True
        panel.Controls.Add(txtPaid)

        ' NAMA PELANGGAN

        AddLabel(panel, "Nama Pelanggan", 15, 150)

        txtCustomer.SetBounds(180, 145, 240, 30)
        txtCustomer.ReadOnly = True
        panel.Controls.Add(txtCustomer)

        ' NOMINAL PEMBAYARAN

        AddLabel(panel, "Nominal Pembayaran", 600, 150)

        numAmount.SetBounds(770, 145, 240, 30)
        numAmount.Maximum = 1000000000D
        numAmount.Minimum = 0D
        numAmount.DecimalPlaces = 2
        numAmount.ThousandsSeparator = True
        panel.Controls.Add(numAmount)

        ' TANGGAL PEMBAYARAN

        AddLabel(panel, "Tanggal Bayar", 15, 195)

        dtPayment.SetBounds(180, 190, 240, 30)
        dtPayment.Format = DateTimePickerFormat.Custom
        dtPayment.CustomFormat = "dd/MM/yyyy HH:mm"
        panel.Controls.Add(dtPayment)

        ' STATUS PEMBAYARAN

        AddLabel(panel, "Status Pembayaran", 600, 195)

        lblStatus.SetBounds(770, 190, 180, 32)
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        lblStatus.BackColor = Color.LightSalmon
        lblStatus.Font = New Font(
            "Segoe UI", 10, FontStyle.Bold
        )

        panel.Controls.Add(lblStatus)

        ' METODE PEMBAYARAN

        AddLabel(panel, "Metode Pembayaran", 15, 240)

        cboMethod.SetBounds(180, 235, 240, 30)
        cboMethod.DropDownStyle = ComboBoxStyle.DropDownList

        cboMethod.Items.AddRange({
            "Cash",
            "Transfer",
            "QRIS"
        })

        panel.Controls.Add(cboMethod)

        ' TOMBOL SIMPAN

        btnSave.Text = "Simpan"
        btnSave.BackColor = Color.Chartreuse
        btnSave.SetBounds(200, 285, 135, 40)

        panel.Controls.Add(btnSave)

        AddHandler btnSave.Click, AddressOf SavePayment

        ' TOMBOL EDIT

        btnEdit.Text = "Edit"
        btnEdit.BackColor = Color.DodgerBlue
        btnEdit.ForeColor = Color.White
        btnEdit.SetBounds(350, 285, 135, 40)

        panel.Controls.Add(btnEdit)

        AddHandler btnEdit.Click, AddressOf EditPayment

        ' TOMBOL HAPUS

        btnDelete.Text = "Hapus"
        btnDelete.BackColor = Color.Red
        btnDelete.ForeColor = Color.White
        btnDelete.SetBounds(500, 285, 135, 40)

        panel.Controls.Add(btnDelete)

        AddHandler btnDelete.Click, AddressOf DeletePayment

        ' TOMBOL RESET

        btnReset.Text = "Reset"
        btnReset.SetBounds(650, 285, 135, 40)

        panel.Controls.Add(btnReset)

        AddHandler btnReset.Click,
            Sub(s, ev)
                ResetForm()
            End Sub

        ' PANEL PENCARIAN

        Dim searchPanel As New Panel With {
            .Location = New Point(10, 340),
            .Size = New Size(1070, 45),
            .BackColor = Color.FromArgb(91, 145, 224)
        }

        panel.Controls.Add(searchPanel)

        AddLabel(searchPanel, "Cari Pelanggan", 10, 5)

        txtSearch.SetBounds(125, 7, 550, 30)
        txtSearch.Font = New Font("Segoe UI", 10)
        txtSearch.ForeColor = Color.Gray

        searchPanel.Controls.Add(txtSearch)

        btnSearch.Text = "Cari"
        btnSearch.SetBounds(690, 7, 100, 30)
        btnSearch.BackColor = Color.Chartreuse

        searchPanel.Controls.Add(btnSearch)

        AddHandler btnSearch.Click, AddressOf SearchPayments

        AddHandler txtSearch.KeyDown,
            Sub(s, ev)

                If ev.KeyCode = Keys.Enter Then

                    SearchPayments(Nothing, EventArgs.Empty)
                    ev.SuppressKeyPress = True

                End If

            End Sub

        ' TABEL RIWAYAT PEMBAYARAN

        dgvPayments.SetBounds(10, 395, 1070, 225)

        dgvPayments.ReadOnly = True
        dgvPayments.AllowUserToAddRows = False
        dgvPayments.AllowUserToDeleteRows = False

        dgvPayments.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect

        dgvPayments.MultiSelect = False

        dgvPayments.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill

        dgvPayments.RowHeadersVisible = False

        panel.Controls.Add(dgvPayments)

        AddHandler dgvPayments.CellClick, AddressOf SelectPayment

        AddHandler cboOrder.SelectedIndexChanged,
            AddressOf OrderChanged

    End Sub

    ' ==========================================
    ' 4. MEMBUAT LABEL
    ' ==========================================

    Private Sub AddLabel(
        parent As Control,
        caption As String,
        x As Integer,
        y As Integer
    )

        parent.Controls.Add(
            New Label With {
                .Text = caption,
                .Location = New Point(x, y + 5),
                .AutoSize = True,
                .Font = New Font("Segoe UI", 9)
            }
        )

    End Sub

    ' ==========================================
    ' 5. MEMUAT DATA PESANAN
    ' ==========================================

    Private Sub LoadOrders()

        Try

            Dim sql As String =
                "SELECT o.order_id, o.order_no, " &
                "c.customer_name, o.final_total " &
                "FROM orders o " &
                "INNER JOIN customers c " &
                "ON c.customer_id = o.customer_id " &
                "WHERE o.order_status <> 'Dibatalkan' " &
                "ORDER BY o.order_id DESC"

            Dim dt As DataTable =
                DbDelica.GetTable(sql)

            cboOrder.DataSource = Nothing
            cboOrder.DataSource = dt

            cboOrder.DisplayMember = "order_no"
            cboOrder.ValueMember = "order_id"

            cboOrder.SelectedIndex = -1

        Catch ex As Exception

            MessageBox.Show(
                "Gagal memuat pesanan: " & ex.Message,
                "Kesalahan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub

    ' ==========================================
    ' 6. PERUBAHAN PESANAN
    ' ==========================================

    Private Sub OrderChanged(
        sender As Object,
        e As EventArgs
    )

        If cboOrder.SelectedItem Is Nothing Then Return

        If Not TypeOf cboOrder.SelectedItem Is DataRowView Then
            Return
        End If

        Try

            Dim row As DataRowView =
                CType(cboOrder.SelectedItem, DataRowView)

            currentOrderID = CLng(row("order_id"))

            txtCustomer.Text =
                row("customer_name").ToString()

            txtBill.Text =
                CDec(row("final_total")).ToString("N0", idCulture)

            LoadPaymentSummary(currentOrderID)

        Catch ex As Exception

            MessageBox.Show(
                "Gagal memilih pesanan: " & ex.Message
            )

        End Try

    End Sub

    ' ==========================================
    ' 7. RINGKASAN PEMBAYARAN
    ' ==========================================

    Private Sub LoadPaymentSummary(orderID As Long)

        Dim sql As String =
            "SELECT o.final_total, " &
            "IFNULL(SUM(p.amount),0) AS total_paid " &
            "FROM orders o " &
            "LEFT JOIN payments p ON p.order_id = o.order_id " &
            "WHERE o.order_id = @id " &
            "GROUP BY o.order_id, o.final_total"

        Dim pars As New Dictionary(Of String, Object) From {
            {"@id", orderID}
        }

        Dim dt As DataTable =
            DbDelica.GetTable(sql, pars)

        If dt.Rows.Count = 0 Then Return

        Dim bill As Decimal =
            CDec(dt.Rows(0)("final_total"))

        Dim paid As Decimal =
            CDec(dt.Rows(0)("total_paid"))

        txtBill.Text = bill.ToString("N0", idCulture)
        txtPaid.Text = paid.ToString("N0", idCulture)

        If paid >= bill Then

            lblStatus.Text = "Lunas"
            lblStatus.BackColor = Color.LightGreen

        Else

            lblStatus.Text = "Belum Dibayar"
            lblStatus.BackColor = Color.LightSalmon

        End If

    End Sub

    ' ==========================================
    ' 8. MEMPERBARUI STATUS PEMBAYARAN
    ' ==========================================

    Private Sub RefreshOrderPaymentStatus(
        conn As MySqlConnection,
        tr As MySqlTransaction,
        orderID As Long
    )

        Dim sql As String =
            "UPDATE orders SET payment_status = " &
            "CASE WHEN IFNULL((" &
            "SELECT SUM(amount) FROM payments " &
            "WHERE order_id = @id),0) >= final_total " &
            "THEN 'Lunas' ELSE 'Belum Dibayar' END " &
            "WHERE order_id = @id"

        Using cmd As New MySqlCommand(sql, conn, tr)

            cmd.Parameters.AddWithValue("@id", orderID)

            cmd.ExecuteNonQuery()

        End Using

    End Sub

    ' ==========================================
    ' 9. SIMPAN PEMBAYARAN
    ' ==========================================

    Private Sub SavePayment(
        sender As Object,
        e As EventArgs
    )

        If Sesi.UserID <= 0 Then

            MessageBox.Show("Silakan login terlebih dahulu.")
            Return

        End If

        If cboOrder.SelectedValue Is Nothing Then

            MessageBox.Show("Pilih nomor pesanan.")
            Return

        End If

        If numAmount.Value <= 0 Then

            MessageBox.Show(
                "Nominal pembayaran harus lebih dari nol."
            )

            Return

        End If

        If cboMethod.SelectedIndex < 0 Then

            MessageBox.Show("Pilih metode pembayaran.")
            Return

        End If

        Try

            Dim orderID As Long =
                Convert.ToInt64(cboOrder.SelectedValue)

            Using conn As MySqlConnection =
                DbDelica.GetConnection()

                conn.Open()

                Using tr As MySqlTransaction =
                    conn.BeginTransaction()

                    Dim bill As Decimal
                    Dim paid As Decimal

                    ' Ambil tagihan dan kunci pesanan
                    Using cmd As New MySqlCommand(
                        "SELECT final_total FROM orders " &
                        "WHERE order_id = @id FOR UPDATE",
                        conn, tr)

                        cmd.Parameters.AddWithValue("@id", orderID)

                        Dim result = cmd.ExecuteScalar()

                        If result Is Nothing OrElse
                           result Is DBNull.Value Then

                            Throw New Exception(
                                "Pesanan tidak ditemukan."
                            )

                        End If

                        bill = CDec(result)

                    End Using

                    ' Hitung pembayaran sebelumnya
                    Using cmd As New MySqlCommand(
                        "SELECT IFNULL(SUM(amount),0) " &
                        "FROM payments WHERE order_id = @id",
                        conn, tr)

                        cmd.Parameters.AddWithValue("@id", orderID)

                        paid = CDec(cmd.ExecuteScalar())

                    End Using

                    Dim remaining As Decimal = bill - paid

                    If remaining <= 0 Then

                        Throw New Exception(
                            "Pesanan sudah lunas."
                        )

                    End If

                    If numAmount.Value > remaining Then

                        Throw New Exception(
                            "Nominal pembayaran melebihi sisa tagihan Rp " &
                            remaining.ToString("N0", idCulture)
                        )

                    End If

                    ' Simpan pembayaran
                    Dim sql As String =
                        "INSERT INTO payments " &
                        "(order_id, recorded_by, payment_date, amount, payment_method) " &
                        "VALUES (@order, @user, @date, @amount, @method)"

                    Using cmd As New MySqlCommand(sql, conn, tr)

                        cmd.Parameters.AddWithValue("@order", orderID)
                        cmd.Parameters.AddWithValue("@user", Sesi.UserID)
                        cmd.Parameters.AddWithValue("@date", dtPayment.Value)
                        cmd.Parameters.AddWithValue("@amount", numAmount.Value)
                        cmd.Parameters.AddWithValue("@method", cboMethod.Text)

                        cmd.ExecuteNonQuery()

                    End Using

                    RefreshOrderPaymentStatus(conn, tr, orderID)

                    tr.Commit()

                End Using

            End Using

            MessageBox.Show(
                "Pembayaran berhasil disimpan.",
                "Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            LoadPayments()
            LoadOrders()
            ResetForm()

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menyimpan pembayaran: " & ex.Message,
                "Kesalahan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub

    ' ==========================================
    ' 10. MEMUAT RIWAYAT PEMBAYARAN
    ' ==========================================

    Private Sub LoadPayments(
        Optional keyword As String = ""
    )

        Try

            Dim sql As String =
                "SELECT p.payment_id, " &
                "CONCAT('PAY-',LPAD(p.payment_id,3,'0')) AS `ID Pembayaran`, " &
                "o.order_no AS `No Pesanan`, " &
                "c.customer_name AS Pelanggan, " &
                "c.phone AS Telepon, " &
                "p.payment_date AS `Tanggal Bayar`, " &
                "p.amount AS Nominal, " &
                "p.payment_method AS Metode, " &
                "u.full_name AS `Dicatat Oleh` " &
                "FROM payments p " &
                "INNER JOIN orders o ON o.order_id = p.order_id " &
                "INNER JOIN customers c ON c.customer_id = o.customer_id " &
                "INNER JOIN users u ON u.user_id = p.recorded_by " &
                "WHERE (@key = '' OR " &
                "o.order_no LIKE @search OR " &
                "c.customer_name LIKE @search OR " &
                "c.phone LIKE @search OR " &
                "CAST(p.payment_id AS CHAR) LIKE @search) " &
                "ORDER BY p.payment_id DESC"

            Dim pars As New Dictionary(Of String, Object) From {
                {"@key", keyword},
                {"@search", "%" & keyword & "%"}
            }

            dgvPayments.DataSource =
                DbDelica.GetTable(sql, pars)

            If dgvPayments.Columns.Contains("payment_id") Then

                dgvPayments.Columns("payment_id").Visible = False

            End If

        Catch ex As Exception

            MessageBox.Show(
                "Gagal memuat pembayaran: " & ex.Message
            )

        End Try

    End Sub

    ' ==========================================
    ' 11. PENCARIAN PEMBAYARAN
    ' ==========================================

    Private Sub SearchPayments(
        sender As Object,
        e As EventArgs
    )

        LoadPayments(txtSearch.Text.Trim())

    End Sub

    ' ==========================================
    ' 12. MEMILIH DATA PEMBAYARAN
    ' ==========================================

    Private Sub SelectPayment(
        sender As Object,
        e As DataGridViewCellEventArgs
    )

        If e.RowIndex < 0 Then Return

        Try

            currentPaymentID =
                CInt(
                    dgvPayments.Rows(e.RowIndex).
                    Cells("payment_id").Value
                )

            Dim pars As New Dictionary(Of String, Object) From {
                {"@id", currentPaymentID}
            }

            Dim sql As String =
                "SELECT p.payment_id, p.order_id, p.payment_date, " &
                "p.amount, p.payment_method, o.order_no, " &
                "c.customer_name " &
                "FROM payments p " &
                "INNER JOIN orders o ON o.order_id = p.order_id " &
                "INNER JOIN customers c ON c.customer_id = o.customer_id " &
                "WHERE p.payment_id = @id"

            Dim dt As DataTable =
                DbDelica.GetTable(sql, pars)

            If dt.Rows.Count = 0 Then Return

            Dim r As DataRow = dt.Rows(0)

            currentOrderID = CLng(r("order_id"))

            cboOrder.SelectedValue = currentOrderID

            dtPayment.Value = CDate(r("payment_date"))

            numAmount.Value = CDec(r("amount"))

            cboMethod.SelectedItem =
                r("payment_method").ToString()

            txtPaymentID.Text =
                "PAY-" & currentPaymentID.ToString("000")

        Catch ex As Exception

            MessageBox.Show(
                "Gagal memilih pembayaran: " & ex.Message
            )

        End Try

    End Sub

    ' ==========================================
    ' 13. EDIT PEMBAYARAN
    ' ==========================================

    Private Sub EditPayment(
        sender As Object,
        e As EventArgs
    )

        If currentPaymentID <= 0 Then

            MessageBox.Show(
                "Pilih data pembayaran yang akan diedit."
            )

            Return

        End If

        If numAmount.Value <= 0 OrElse
           cboMethod.SelectedIndex < 0 Then

            MessageBox.Show(
                "Nominal dan metode pembayaran wajib diisi."
            )

            Return

        End If

        Try

            Using conn As MySqlConnection =
                DbDelica.GetConnection()

                conn.Open()

                Using tr As MySqlTransaction =
                    conn.BeginTransaction()

                    Dim orderID As Long
                    Dim bill As Decimal
                    Dim otherPaid As Decimal

                    ' Ambil pesanan asal
                    Using cmd As New MySqlCommand(
                        "SELECT order_id FROM payments " &
                        "WHERE payment_id = @id",
                        conn, tr)

                        cmd.Parameters.AddWithValue(
                            "@id", currentPaymentID
                        )

                        Dim result = cmd.ExecuteScalar()

                        If result Is Nothing OrElse
                           result Is DBNull.Value Then

                            Throw New Exception(
                                "Data pembayaran tidak ditemukan."
                            )

                        End If

                        orderID = CLng(result)

                    End Using

                    ' Ambil tagihan
                    Using cmd As New MySqlCommand(
                        "SELECT final_total FROM orders " &
                        "WHERE order_id = @id FOR UPDATE",
                        conn, tr)

                        cmd.Parameters.AddWithValue("@id", orderID)

                        bill = CDec(cmd.ExecuteScalar())

                    End Using

                    ' Hitung pembayaran lainnya
                    Using cmd As New MySqlCommand(
                        "SELECT IFNULL(SUM(amount),0) " &
                        "FROM payments " &
                        "WHERE order_id = @id AND payment_id <> @payment",
                        conn, tr)

                        cmd.Parameters.AddWithValue("@id", orderID)

                        cmd.Parameters.AddWithValue(
                            "@payment", currentPaymentID
                        )

                        otherPaid = CDec(cmd.ExecuteScalar())

                    End Using

                    If otherPaid + numAmount.Value > bill Then

                        Throw New Exception(
                            "Nominal melebihi sisa tagihan."
                        )

                    End If

                    ' Update pembayaran
                    Dim sql As String =
                        "UPDATE payments SET " &
                        "amount = @amount, " &
                        "payment_method = @method, " &
                        "payment_date = @date " &
                        "WHERE payment_id = @id"

                    Using cmd As New MySqlCommand(sql, conn, tr)

                        cmd.Parameters.AddWithValue(
                            "@amount", numAmount.Value
                        )

                        cmd.Parameters.AddWithValue(
                            "@method", cboMethod.Text
                        )

                        cmd.Parameters.AddWithValue(
                            "@date", dtPayment.Value
                        )

                        cmd.Parameters.AddWithValue(
                            "@id", currentPaymentID
                        )

                        cmd.ExecuteNonQuery()

                    End Using

                    RefreshOrderPaymentStatus(conn, tr, orderID)

                    tr.Commit()

                End Using

            End Using

            MessageBox.Show(
                "Pembayaran berhasil diperbarui.",
                "Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            LoadPayments()
            LoadOrders()
            ResetForm()

        Catch ex As Exception

            MessageBox.Show(
                "Gagal mengedit pembayaran: " & ex.Message,
                "Kesalahan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub

    ' ==========================================
    ' 14. HAPUS PEMBAYARAN
    ' ==========================================

    Private Sub DeletePayment(
        sender As Object,
        e As EventArgs
    )

        If currentPaymentID <= 0 Then

            MessageBox.Show(
                "Pilih pembayaran yang ingin dihapus."
            )

            Return

        End If

        If MessageBox.Show(
            "Apakah kamu yakin ingin menghapus pembayaran ini?",
            "Konfirmasi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        ) <> DialogResult.Yes Then Return

        Try

            Using conn As MySqlConnection =
                DbDelica.GetConnection()

                conn.Open()

                Using tr As MySqlTransaction =
                    conn.BeginTransaction()

                    Dim orderID As Long

                    ' Ambil pesanan terkait
                    Using cmd As New MySqlCommand(
                        "SELECT order_id FROM payments " &
                        "WHERE payment_id = @id",
                        conn, tr)

                        cmd.Parameters.AddWithValue(
                            "@id", currentPaymentID
                        )

                        Dim result = cmd.ExecuteScalar()

                        If result Is Nothing OrElse
                           result Is DBNull.Value Then

                            Throw New Exception(
                                "Data pembayaran tidak ditemukan."
                            )

                        End If

                        orderID = CLng(result)

                    End Using

                    ' Hapus pembayaran
                    Using cmd As New MySqlCommand(
                        "DELETE FROM payments WHERE payment_id = @id",
                        conn, tr)

                        cmd.Parameters.AddWithValue(
                            "@id", currentPaymentID
                        )

                        cmd.ExecuteNonQuery()

                    End Using

                    ' Perbarui status pesanan
                    RefreshOrderPaymentStatus(conn, tr, orderID)

                    tr.Commit()

                End Using

            End Using

            MessageBox.Show(
                "Data pembayaran berhasil dihapus.",
                "Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            currentPaymentID = 0

            LoadPayments()
            LoadOrders()
            ResetForm()

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menghapus pembayaran: " & ex.Message,
                "Kesalahan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub

    ' ==========================================
    ' 15. RESET FORM
    ' ==========================================

    Private Sub ResetForm()

        currentPaymentID = 0
        currentOrderID = 0

        txtPaymentID.Text = "Otomatis"

        txtCustomer.Clear()
        txtBill.Clear()
        txtPaid.Clear()

        dtPayment.Value = DateTime.Now

        numAmount.Value = 0D

        cboMethod.SelectedIndex = -1

        cboOrder.SelectedIndex = -1

        txtSearch.Clear()

        lblStatus.Text = "Belum Dibayar"
        lblStatus.BackColor = Color.LightSalmon

        dgvPayments.ClearSelection()

    End Sub

End Class
