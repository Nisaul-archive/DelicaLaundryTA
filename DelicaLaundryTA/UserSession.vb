Module UserSession

    Public UserId As Integer
    Public Username As String
    Public FullName As String
    Public Role As String
    Public LoginForm As FrmLogin

    Public Sub ClearSession()

        UserId = 0
        Username = ""
        FullName = ""
        Role = ""

    End Sub

End Module