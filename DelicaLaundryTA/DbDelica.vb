
Imports MySqlConnector
Imports System.Data
Imports System.Collections.Generic
Imports System.Windows.Forms

Public Module DbDelica

    Private ReadOnly connectionString As String =
        "Server=localhost;" &
        "Port=3306;" &
        "Database=delica_laundry;" &
        "User ID=root;" &
        "Password=root123;" &
        "SslMode=Disabled;"

    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(connectionString)
    End Function

    Public Function TestConnection() As Boolean

        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                Return True
            End Using

        Catch ex As Exception

            MessageBox.Show(
                "Koneksi database gagal!" & vbCrLf & ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

            Return False

        End Try

    End Function

    Public Function GetTable(
        sql As String,
        Optional parameters As Dictionary(Of String, Object) = Nothing
    ) As DataTable

        Dim dt As New DataTable()

        Using conn As MySqlConnection = GetConnection()

            conn.Open()

            Using cmd As New MySqlCommand(sql, conn)

                If parameters IsNot Nothing Then

                    For Each p In parameters

                        cmd.Parameters.AddWithValue(
                            p.Key,
                            If(p.Value Is Nothing, DBNull.Value, p.Value)
                        )

                    Next

                End If

                Using adapter As New MySqlDataAdapter(cmd)
                    adapter.Fill(dt)
                End Using

            End Using

        End Using

        Return dt

    End Function

End Module
