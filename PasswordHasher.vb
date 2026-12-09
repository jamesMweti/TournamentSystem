Imports System.Security.Cryptography

''' <summary>Salted PBKDF2-SHA256 password hashes stored as "iterations.salt.hash" (Base64).</summary>
Public Module PasswordHasher

    Private Const Iterations As Integer = 210000

    Public Function Hash(password As String) As String
        Dim salt As Byte() = RandomNumberGenerator.GetBytes(16)
        Dim key As Byte() = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32)
        Return Iterations.ToString() & "." & Convert.ToBase64String(salt) & "." & Convert.ToBase64String(key)
    End Function

    Public Function Verify(password As String, stored As String) As Boolean
        If String.IsNullOrEmpty(stored) Then Return False
        Dim parts As String() = stored.Split("."c)
        Dim iterCount As Integer
        If parts.Length <> 3 OrElse Not Integer.TryParse(parts(0), iterCount) Then Return False
        Try
            Dim salt As Byte() = Convert.FromBase64String(parts(1))
            Dim expected As Byte() = Convert.FromBase64String(parts(2))
            Dim actual As Byte() = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterCount, HashAlgorithmName.SHA256, expected.Length)
            Return CryptographicOperations.FixedTimeEquals(actual, expected)
        Catch ex As FormatException
            Return False
        End Try
    End Function

End Module
