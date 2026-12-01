Imports MySql.Data.MySqlClient

Public Class FrmRegister

    Private Sub chkShowPasswordRegis_CheckedChanged(
        sender As Object,
        e As EventArgs
    ) Handles chkPasswordRegis.CheckedChanged

        txtPassword.UseSystemPasswordChar =
            Not chkPasswordRegis.Checked

        txtKonfirmasi.UseSystemPasswordChar =
            Not chkPasswordRegis.Checked

    End Sub

    Private Sub btnRegister_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnRegister.Click

        If txtUsername.Text.Trim() = "" OrElse
           txtNamaLengkap.Text.Trim() = "" OrElse
           txtAlamatLengkap.Text.Trim() = "" OrElse
           txtNomorTelepon.Text.Trim() = "" OrElse
           txtPassword.Text = "" OrElse
           txtKonfirmasi.Text = "" Then

            MessageBox.Show("Semua data wajib diisi!")
            Return

        End If

        If txtPassword.Text <> txtKonfirmasi.Text Then

            MessageBox.Show("Konfirmasi password tidak sesuai!")
            Return

        End If

        If txtPassword.Text.Length < 6 Then

            MessageBox.Show("Password minimal 6 karakter!")
            Return

        End If

        Using conn As MySqlConnection = GetConnection()

            Using trans = conn.BeginTransaction()

                Try

                    Dim userId As Integer

                    Dim sqlUser As String =
                        "INSERT INTO users " &
                        "(username,password_hash,full_name,role,status) " &
                        "VALUES (@u,@p,@n,'customer','Aktif'); " &
                        "SELECT LAST_INSERT_ID();"

                    Using cmd As New MySqlCommand(
                        sqlUser, conn, trans)

                        cmd.Parameters.AddWithValue(
                            "@u", txtUsername.Text.Trim())

                        cmd.Parameters.AddWithValue(
                            "@p", HashSHA256(txtPassword.Text))

                        cmd.Parameters.AddWithValue(
                            "@n", txtNamaLengkap.Text.Trim())

                        userId = Convert.ToInt32(
                            cmd.ExecuteScalar())

                    End Using

                    Dim sqlCustomer As String =
                        "INSERT INTO customers " &
                        "(user_id,phone,address) " &
                        "VALUES (@id,@phone,@address)"

                    Using cmd As New MySqlCommand(
                        sqlCustomer, conn, trans)

                        cmd.Parameters.AddWithValue("@id", userId)

                        cmd.Parameters.AddWithValue(
                            "@phone", txtNomorTelepon.Text.Trim())

                        cmd.Parameters.AddWithValue(
                            "@address", txtAlamatLengkap.Text.Trim())

                        cmd.ExecuteNonQuery()

                    End Using

                    trans.Commit()

                    MessageBox.Show(
                        "Registrasi berhasil! Silakan login.")

                    Me.Close()

                Catch ex As Exception

                    trans.Rollback()

                    MessageBox.Show(
                        "Registrasi gagal: " & ex.Message)

                End Try

            End Using

        End Using

    End Sub

    Private Sub btnReset_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReset.Click

        txtUsername.Clear()
        txtNamaLengkap.Clear()
        txtAlamatLengkap.Clear()
        txtNomorTelepon.Clear()
        txtPassword.Clear()
        txtKonfirmasi.Clear()

    End Sub

End Class