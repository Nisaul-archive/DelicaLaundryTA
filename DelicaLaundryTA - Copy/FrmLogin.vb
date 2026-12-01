
Imports MySqlConnector
Imports System.Windows.Forms

Public Class FrmLogin

    ' ==========================================
    ' 1. FORM DITAMPILKAN
    ' ==========================================

    Private Sub FrmLogin_Shown(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Shown

        txtUsername.Focus()

        ' Periksa koneksi database
        If Not TestConnection() Then
            txtUsername.Focus()
        End If

    End Sub

    ' ==========================================
    ' 2. TOMBOL LOGIN
    ' ==========================================

    Private Sub btnLogin_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnLogin.Click

        ' --------------------------------------
        ' VALIDASI INPUT
        ' --------------------------------------

        If txtUsername.Text.Trim() = "" Then

            MessageBox.Show(
                "Username harus diisi!",
                "Validasi Login",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            txtUsername.Focus()
            Return

        End If

        If txtPassword.Text = "" Then

            MessageBox.Show(
                "Password harus diisi!",
                "Validasi Login",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            txtPassword.Focus()
            Return

        End If

        btnLogin.Enabled = False

        Try

            ' --------------------------------------
            ' KONEKSI DATABASE
            ' --------------------------------------

            Using conn As MySqlConnection = GetConnection()

                conn.Open()

                Dim sql As String =
                    "SELECT user_id, customer_id, username, password, " &
                    "full_name, role, is_active " &
                    "FROM users " &
                    "WHERE username = @username " &
                    "LIMIT 1"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "@username",
                        txtUsername.Text.Trim()
                    )

                    Using reader = cmd.ExecuteReader()

                        ' ----------------------------------
                        ' CEK USERNAME
                        ' ----------------------------------

                        If Not reader.Read() Then

                            MessageBox.Show(
                                "Username tidak ditemukan!",
                                "Login Gagal",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            )

                            txtUsername.Focus()
                            txtUsername.SelectAll()

                            Return

                        End If

                        ' ----------------------------------
                        ' CEK STATUS AKUN
                        ' ----------------------------------

                        If Not Convert.ToBoolean(
                            reader("is_active")
                        ) Then

                            MessageBox.Show(
                                "Akun kamu sedang tidak aktif. " &
                                "Silakan hubungi Owner.",
                                "Akun Tidak Aktif",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            )

                            Return

                        End If

                        ' ----------------------------------
                        ' CEK PASSWORD BIASA
                        ' ----------------------------------

                        Dim passwordDB As String =
                            reader("password").ToString()

                        If txtPassword.Text <> passwordDB Then

                            MessageBox.Show(
                                "Password yang kamu masukkan salah!",
                                "Login Gagal",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            )

                            txtPassword.Clear()
                            txtPassword.Focus()

                            Return

                        End If

                        ' ----------------------------------
                        ' SIMPAN SESSION PENGGUNA
                        ' ----------------------------------

                        Sesi.UserID =
                            Convert.ToInt32(reader("user_id"))

                        ' SIMPAN CUSTOMER ID
                        If reader("customer_id") Is DBNull.Value Then

                            Sesi.CustomerID = Nothing

                        Else

                            Sesi.CustomerID =
                                Convert.ToInt32(reader("customer_id"))

                        End If

                        Sesi.Username =
                            reader("username").ToString()

                        Sesi.FullName =
                            reader("full_name").ToString()

                        Sesi.UserRole =
                            reader("role").ToString()

                    End Using

                End Using

            End Using

            ' ======================================
            ' LOGIN BERHASIL
            ' ======================================

            MessageBox.Show(
                "Login berhasil!" & vbCrLf &
                "Selamat datang, " & Sesi.FullName & ".",
                "Login Berhasil",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            ' Buka Dashboard
            BukaDashboard()

        Catch ex As MySqlException

            MessageBox.Show(
                "Terjadi kesalahan pada database." &
                vbCrLf & vbCrLf &
                ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        Catch ex As Exception

            MessageBox.Show(
                "Terjadi kesalahan saat login." &
                vbCrLf & vbCrLf &
                ex.Message,
                "Login Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        Finally

            btnLogin.Enabled = True

        End Try

    End Sub

    ' ==========================================
    ' 3. MEMBUKA DASHBOARD
    ' ==========================================

    Private Sub BukaDashboard()

        Try

            Me.Hide()

            Dim dashboard As New FrmDashboardOperasional()

            ' Ketika Dashboard ditutup,
            ' kembali ke halaman Login.

            AddHandler dashboard.FormClosed,
                Sub(sender As Object, e As FormClosedEventArgs)

                    txtUsername.Clear()
                    txtPassword.Clear()

                    Me.Show()
                    txtUsername.Focus()

                End Sub

            dashboard.Show()

        Catch ex As Exception

            Me.Show()

            MessageBox.Show(
                "Gagal membuka Dashboard." &
                vbCrLf & ex.Message,
                "Kesalahan",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub

    ' ==========================================
    ' 4. ENTER PADA USERNAME
    ' ==========================================

    Private Sub txtUsername_KeyDown(
        sender As Object,
        e As KeyEventArgs
    ) Handles txtUsername.KeyDown

        If e.KeyCode = Keys.Enter Then

            e.SuppressKeyPress = True
            txtPassword.Focus()

        End If

    End Sub

    ' ==========================================
    ' 5. ENTER PADA PASSWORD
    ' ==========================================

    Private Sub txtPassword_KeyDown(
        sender As Object,
        e As KeyEventArgs
    ) Handles txtPassword.KeyDown

        If e.KeyCode = Keys.Enter Then

            e.SuppressKeyPress = True
            btnLogin.PerformClick()

        End If

    End Sub

End Class
