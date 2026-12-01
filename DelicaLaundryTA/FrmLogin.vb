Public Class FrmLogin

    Private Sub FrmLogin_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        txtPassword.UseSystemPasswordChar = True
        LoginForm = Me

    End Sub

    Private Sub chkPassLogin_CheckedChanged(
        sender As Object,
        e As EventArgs
    ) Handles chkPassLogin.CheckedChanged

        txtPassword.UseSystemPasswordChar =
            Not chkPassLogin.Checked

    End Sub

    Private Sub btnLogin_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnLogin.Click

        If txtUsername.Text.Trim() = "" OrElse
           txtPassword.Text = "" Then

            MessageBox.Show("Username dan password wajib diisi!")
            Return

        End If

        Try

            If LoginUser(
                txtUsername.Text,
                txtPassword.Text) Then

                Dim role As String = UserSession.Role

                If role = "customer" Then

                    Dim frm As New FrmDashboardCustomer()
                    frm.Show()

                ElseIf {
                    "owner",
                    "staff",
                    "kurir"
                }.Contains(role) Then

                    Dim frm As New FrmDashboardOperasional()
                    frm.Show()

                Else

                    UserSession.ClearSession()
                    MessageBox.Show("Role tidak dikenali.")
                    Return

                End If

                txtPassword.Clear()
                Me.Hide()

            Else

                MessageBox.Show(
                    "Username atau password salah!",
                    "Login Gagal",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                txtPassword.Clear()
                txtPassword.Focus()

            End If

        Catch ex As Exception

            MessageBox.Show(
                "Kesalahan login: " & ex.Message)

        End Try

    End Sub

    Private Sub btnExit_Click(
      sender As Object,
      e As EventArgs
  ) Handles btnExit.Click

        Dim konfirmasi As DialogResult =
            MessageBox.Show(
                "Apakah Anda yakin ingin keluar dari aplikasi?",
                "Konfirmasi Keluar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

        If konfirmasi = DialogResult.Yes Then
            Application.Exit()
        End If

    End Sub

    Private Sub llbDaftar_LinkClicked(
    sender As Object,
    e As LinkLabelLinkClickedEventArgs
) Handles llbDaftar.LinkClicked

        Dim frm As New FrmRegister()
        frm.ShowDialog()

    End Sub

End Class