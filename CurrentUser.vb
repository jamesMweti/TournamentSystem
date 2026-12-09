Imports System.Windows.Forms

''' <summary>The signed-in user and role checks (Admin, Organizer, Referee, Viewer).</summary>
Public Module CurrentUser

    Public Property UserId As Integer
    Public Property FullName As String = ""
    Public Property Role As String = ""

    Public Sub SignIn(id As Integer, name As String, roleName As String)
        UserId = id
        FullName = name
        Role = roleName
    End Sub

    Public Function IsInRole(ParamArray roles() As String) As Boolean
        For Each r As String In roles
            If String.Equals(r, Role, StringComparison.OrdinalIgnoreCase) Then
                Return True
            End If
        Next
        Return False
    End Function

    ''' <summary>True when allowed; otherwise tells the user and returns False.</summary>
    Public Function Require(ParamArray roles() As String) As Boolean
        If IsInRole(roles) Then Return True
        MessageBox.Show("Your role (" & Role & ") is not allowed to do this.", "Access denied",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Return False
    End Function

End Module
