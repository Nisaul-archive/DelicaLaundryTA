Imports MySql.Data.MySqlClient

Module DbDelica

    Public Function GetConnection() As MySqlConnection

        Dim conn As New MySqlConnection(
            "server=localhost;" &
            "user id=root;" &
            "password=root123;" &
            "database=delica_laundry;")

        conn.Open()

        Return conn

    End Function

End Module