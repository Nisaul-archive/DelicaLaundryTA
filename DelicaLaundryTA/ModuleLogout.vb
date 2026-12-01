Imports System.Linq

Module ModuleLogout

    Public Sub LogoutUser(currentForm As Form)

        Dim result As DialogResult =
            MessageBox.Show(
                "Apakah Anda yakin ingin logout?",
                "Konfirmasi Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

        If result <> DialogResult.Yes Then Return

        UserSession.ClearSession()

        Dim openedForms As Form() =
            Application.OpenForms.Cast(Of Form)().
            Where(Function(f) f IsNot LoginForm).
            ToArray()

        For Each frm As Form In openedForms
            frm.Close()
        Next

        If LoginForm IsNot Nothing Then
            LoginForm.Show()
            LoginForm.BringToFront()
        End If

    End Sub

End Module