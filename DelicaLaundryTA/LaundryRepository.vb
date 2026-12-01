Imports MySql.Data.MySqlClient
Imports System.Data

Module LaundryRepository

    Public Function GetData(sql As String) As DataTable

        Dim dt As New DataTable()

        Using conn As MySqlConnection = GetConnection()

            Using da As New MySqlDataAdapter(sql, conn)

                da.Fill(dt)

            End Using

        End Using

        Return dt

    End Function

    Public Function GetDataByUser(
        sql As String,
        userId As Integer
    ) As DataTable

        Dim dt As New DataTable()

        Using conn As MySqlConnection = GetConnection()

            Using cmd As New MySqlCommand(sql, conn)

                cmd.Parameters.AddWithValue("@uid", userId)

                Using da As New MySqlDataAdapter(cmd)

                    da.Fill(dt)

                End Using

            End Using

        End Using

        Return dt

    End Function

End Module