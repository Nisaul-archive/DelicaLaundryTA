Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Asn1.Cmp

Public Class FrmUser

    Private selectedId As Integer = 0

    Private Sub FrmUser_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        CheckAccess("pengguna")

        cmbRole.Items.Clear()
        cmbRole.Items.AddRange(
            New Object() {"owner", "staff", "kurir"})

        cmbUserStatus.Items.Clear()
        cmbUserStatus.Items.AddRange(
            New Object() {"Aktif", "Nonaktif"})

        LoadUsers()
        If Not CanAccess("Pengguna") Then

            MessageBox.Show("Anda tidak memiliki hak akses!")

            Me.Close()
            Return

        End If
    End Sub

    Private Sub LoadUsers()

        Dim sql As String =
            "SELECT user_id,username,full_name,role,status " &
            "FROM users ORDER BY user_id DESC"

        dgvUser.DataSource = GetData(sql)

    End Sub

    Private Sub dgvUser_CellClick(
        sender As Object,
        e As DataGridViewCellEventArgs
    ) Handles dgvUser.CellClick

        If e.RowIndex < 0 Then Return

        Dim row = dgvUser.Rows(e.RowIndex)

        selectedId =
            Convert.ToInt32(row.Cells("user_id").Value)

        txtUserID.Text = selectedId.ToString()

        txtFullName.Text =
            row.Cells("full_name").Value.ToString()

        txtUsername.Text =
            row.Cells("username").Value.ToString()

        cmbRole.Text =
            row.Cells("role").Value.ToString()

        cmbUserStatus.Text =
            row.Cells("status").Value.ToString()

        txtPassword.Clear()

    End Sub

    Private Sub btnSaveUser_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSaveUser.Click

        CheckAccess("pengguna")

        If txtUsername.Text.Trim() = "" OrElse
           txtFullName.Text.Trim() = "" OrElse
           txtPassword.Text = "" OrElse
           cmbRole.SelectedIndex = -1 Then

            MessageBox.Show("Lengkapi data pengguna.")
            Return

        End If

        Try

            Using conn As MySqlConnection = GetConnection()

                Dim sql As String =
                    "INSERT INTO users " &
                    "(username,password_hash,full_name,role,status) " &
                    "VALUES (@u,@p,@n,@r,@s)"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "@u", txtUsername.Text.Trim())

                    cmd.Parameters.AddWithValue(
                        "@p", HashSHA256(txtPassword.Text))

                    cmd.Parameters.AddWithValue(
                        "@n", txtFullName.Text.Trim())

                    cmd.Parameters.AddWithValue(
                        "@r", cmbRole.Text)

                    cmd.Parameters.AddWithValue(
                        "@s", cmbUserStatus.Text)

                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Pengguna berhasil ditambahkan.")

            LoadUsers()
            ResetForm()

        Catch ex As Exception

            MessageBox.Show(
                "Gagal menambah pengguna: " & ex.Message)

        End Try

    End Sub

    Private Sub btnUpdateUser_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnUpdateUser.Click

        CheckAccess("pengguna")

        If selectedId = 0 Then Return

        If selectedId = UserSession.UserId AndAlso
            cmbUserStatus.Text = "Nonaktif" Then

            MessageBox.Show(
                "Anda tidak dapat menonaktifkan akun sendiri.")

            Return

        End If

        Try

            Using conn As MySqlConnection = GetConnection()

                Dim sql As String =
                    "UPDATE users SET " &
                    "username=@u,full_name=@n,role=@r,status=@s " &
                    "WHERE user_id=@id"

                If txtPassword.Text.Trim() <> "" Then

                    sql =
                        "UPDATE users SET " &
                        "username=@u,full_name=@n,role=@r,status=@s," &
                        "password_hash=@p WHERE user_id=@id"

                End If

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "@u", txtUsername.Text.Trim())

                    cmd.Parameters.AddWithValue(
                        "@n", txtFullName.Text.Trim())

                    cmd.Parameters.AddWithValue(
                        "@r", cmbRole.Text)

                    cmd.Parameters.AddWithValue(
                        "@s", cmbUserStatus.Text)

                    cmd.Parameters.AddWithValue(
                        "@id", selectedId)

                    If txtPassword.Text.Trim() <> "" Then

                        cmd.Parameters.AddWithValue(
                            "@p", HashSHA256(txtPassword.Text))

                    End If

                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Data pengguna berhasil diperbarui.")

            LoadUsers()
            ResetForm()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub btnDeleteUser_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDeleteUser.Click

        If selectedId = 0 Then Return

        If selectedId = UserSession.UserId Then

            MessageBox.Show("Akun yang sedang digunakan tidak dapat dihapus.")
            Return

        End If

        If MessageBox.Show(
            "Nonaktifkan akun ini?",
            "Konfirmasi",
            MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return

        Try

            Using conn As MySqlConnection = GetConnection()

                Dim sql As String =
                    "UPDATE users SET status='Nonaktif' " &
                    "WHERE user_id=@id"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue("@id", selectedId)
                    cmd.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Pengguna berhasil dinonaktifkan.")

            LoadUsers()
            ResetForm()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub btnCari_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnCari.Click

        Try

            Using conn As MySqlConnection = GetConnection()

                Dim sql As String =
                    "SELECT user_id,username,full_name,role,status " &
                    "FROM users " &
                    "WHERE username LIKE @key " &
                    "OR full_name LIKE @key " &
                    "OR role LIKE @key"

                Using cmd As New MySqlCommand(sql, conn)

                    cmd.Parameters.AddWithValue(
                        "@key", "%" & txtCari.Text & "%")

                    Dim dt As New DataTable()

                    Using da As New MySqlDataAdapter(cmd)
                        da.Fill(dt)
                    End Using

                    dgvUser.DataSource = dt

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub

    Private Sub ResetForm()

        selectedId = 0

        txtUserID.Clear()
        txtFullName.Clear()
        txtUsername.Clear()
        txtPassword.Clear()

        cmbRole.SelectedIndex = -1
        cmbUserStatus.SelectedIndex = -1

    End Sub

    Private Sub btnResetUser_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnResetUser.Click

        ResetForm()
        LoadUsers()

    End Sub

    Private Sub btnLogout_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnLogout.Click

        LogoutUser(Me)

    End Sub

End Class