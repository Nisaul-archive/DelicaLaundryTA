
Public Module Sesi

    Public UserID As Integer = 0
    Public CustomerID As Integer? = Nothing

    Public Username As String = ""
    Public FullName As String = ""
    Public UserRole As String = ""

    Public Function CanAccessOrder() As Boolean

        Return UserRole = "Owner" OrElse
               UserRole = "Staff Laundry"

    End Function

    Public Function CanAccessPayment() As Boolean

        Return UserRole = "Owner" OrElse
               UserRole = "Staff Laundry"

    End Function

    Public Function IsCustomerRole() As Boolean

        Return UserRole = "Customer"

    End Function

    Public Function IsDeliveryStaff() As Boolean

        Return UserRole = "Staff Antar-Jemput"

    End Function

    Public Sub ClearSession()

        UserID = 0
        CustomerID = Nothing
        Username = ""
        FullName = ""
        UserRole = ""

    End Sub

    Public Function IsOperationalRole() As Boolean

        Return UserRole = "Owner" OrElse
               UserRole = "Staff Laundry" OrElse
               UserRole = "Staff Antar-Jemput"

    End Function

End Module
