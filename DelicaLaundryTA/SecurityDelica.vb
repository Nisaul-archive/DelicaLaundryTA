Imports System.Security.Cryptography
Imports System.Text

Module SecurityDelica

    Public Function HashSHA256(rawText As String) As String

        Using sha As SHA256 = SHA256.Create()

            Dim bytes As Byte() =
                Encoding.UTF8.GetBytes(rawText)

            Dim hash As Byte() =
                sha.ComputeHash(bytes)

            Dim result As New StringBuilder()

            For Each b As Byte In hash
                result.Append(b.ToString("x2"))
            Next

            Return result.ToString()

        End Using

    End Function

End Module