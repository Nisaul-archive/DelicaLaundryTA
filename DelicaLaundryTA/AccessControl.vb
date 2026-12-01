
Module AccessControl

    Public Function CanAccess(menu As String) As Boolean

        Dim role As String =
            If(UserSession.Role, "").Trim().ToLowerInvariant()

        menu = If(menu, "").Trim().ToLowerInvariant()

        Select Case role

            Case "owner"
                Return True

            Case "staff"
                Return {
                    "dashboard",
                    "transaksi",
                    "pembayaran",
                    "antarjemput"
                }.Contains(menu)

            Case "kurir"
                Return {
                    "dashboard",
                    "antarjemput"
                }.Contains(menu)

            Case "customer"
                Return {
                    "dashboardcustomer",
                    "pemesanan",
                    "pembayarancustomer"
                }.Contains(menu)

        End Select

        Return False

    End Function

    Public Sub CheckAccess(menu As String)

        If Not CanAccess(menu) Then

            MessageBox.Show(
                "Anda tidak memiliki hak akses!",
                "Akses Ditolak",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

            Throw New UnauthorizedAccessException(
                "Akses tidak diizinkan.")

        End If

    End Sub

End Module
