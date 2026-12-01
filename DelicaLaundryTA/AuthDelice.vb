Imports MySql.Data.MySqlClient

Module AuthDelica

    Public Function LoginUser(
        username As String,
        password As String
    ) As Boolean

        Dim sql As String =
            "SELECT user_id, username, full_name, role " &
            "FROM users " &
            "WHERE username=@username " &
            "AND password_hash=@password "

        Using conn As MySqlConnection = GetConnection()

            Using cmd As New MySqlCommand(sql, conn)

                cmd.Parameters.AddWithValue(
                    "@username", username.Trim())

                cmd.Parameters.AddWithValue(
                    "@password", HashSHA256(password))

                Using rd As MySqlDataReader =
                    cmd.ExecuteReader()

                    If rd.Read() Then

                        UserSession.UserId =
                            CInt(rd("user_id"))

                        UserSession.Username =
                            rd("username").ToString()

                        UserSession.FullName =
                            rd("full_name").ToString()

                        UserSession.Role =
                            rd("role").ToString().ToLower()

                        Return True

                    End If

                End Using

            End Using

        End Using

        Return False

    End Function

End Module