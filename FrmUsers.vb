Imports System.Data
Imports System.Text.RegularExpressions

Public Class FrmUsers

    Private selectedId As Integer = 0

    Private Sub FrmUsers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            LoadUsers()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub LoadUsers()
        UiHelper.LoadGrid(dgvUsers, Db.Query(
            "SELECT user_id, full_name, username, role, IF(is_active = 1, 'Active', 'Inactive') " &
            "FROM users ORDER BY full_name"))
    End Sub

    Private Sub ResetForm()
        UiHelper.ClearInputs(Me)
        selectedId = 0
        btnCreateUser.Enabled = True
        btnUpdateRole.Enabled = False
        btnResetPassword.Enabled = False
        btnDeactivate.Enabled = False
        btnDeactivate.Text = "Deactivate"
    End Sub

    Private Function PasswordIsStrong(pw As String) As Boolean
        Return pw.Length >= 8 AndAlso Regex.IsMatch(pw, "[A-Za-z]") AndAlso Regex.IsMatch(pw, "\d")
    End Function

    ''' <summary>True when the selected user is the only active administrator.</summary>
    Private Function IsLastActiveAdmin() As Boolean
        Dim isAdmin As Boolean = Convert.ToInt32(Db.Scalar(
            "SELECT COUNT(*) FROM users WHERE user_id = @id AND role = 'Admin' AND is_active = 1", ("@id", selectedId))) > 0
        Dim others As Integer = Convert.ToInt32(Db.Scalar(
            "SELECT COUNT(*) FROM users WHERE role = 'Admin' AND is_active = 1 AND user_id <> @id", ("@id", selectedId)))
        Return isAdmin AndAlso others = 0
    End Function

    Private Sub btnCreateUser_Click(sender As Object, e As EventArgs) Handles btnCreateUser.Click
        If Not CurrentUser.Require("Admin") Then Return
        Dim username As String = txtUsername.Text.Trim()
        If txtFullName.Text.Trim() = "" Then
            UiHelper.Warn("Full name is required.")
            Return
        End If
        If Not Regex.IsMatch(username, "^[A-Za-z0-9._-]{3,50}$") Then
            UiHelper.Warn("Username must be 3-50 characters: letters, digits, dot, dash or underscore.")
            Return
        End If
        If Not PasswordIsStrong(txtPassword.Text) Then
            UiHelper.Warn("Password must be at least 8 characters and contain letters and digits.")
            Return
        End If
        If cmbRole.SelectedIndex < 0 Then
            UiHelper.Warn("Select a role.")
            Return
        End If
        Try
            Db.Execute("INSERT INTO users (full_name, username, password_hash, role) VALUES (@n, @u, @p, @r)",
                       ("@n", txtFullName.Text.Trim()), ("@u", username),
                       ("@p", PasswordHasher.Hash(txtPassword.Text)), ("@r", CStr(cmbRole.SelectedItem)))
            LoadUsers()
            ResetForm()
        Catch ex As Exception
            If Db.IsDuplicate(ex) Then
                UiHelper.Warn("That username is already taken.")
            Else
                UiHelper.ShowError(ex)
            End If
        End Try
    End Sub

    Private Sub btnUpdateRole_Click(sender As Object, e As EventArgs) Handles btnUpdateRole.Click
        If Not CurrentUser.Require("Admin") Then Return
        If selectedId = 0 Then Return
        If cmbRole.SelectedIndex < 0 Then
            UiHelper.Warn("Select the new role.")
            Return
        End If
        Try
            If CStr(cmbRole.SelectedItem) <> "Admin" AndAlso IsLastActiveAdmin() Then
                UiHelper.Warn("This is the only active administrator, so its role cannot be changed.")
                Return
            End If
            Db.Execute("UPDATE users SET role = @r WHERE user_id = @id", ("@r", CStr(cmbRole.SelectedItem)), ("@id", selectedId))
            LoadUsers()
            ResetForm()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnResetPassword_Click(sender As Object, e As EventArgs) Handles btnResetPassword.Click
        If Not CurrentUser.Require("Admin") Then Return
        If selectedId = 0 Then Return
        If Not PasswordIsStrong(txtPassword.Text) Then
            UiHelper.Warn("Type the new password in the Password box (at least 8 characters, letters and digits).")
            txtPassword.Focus()
            Return
        End If
        Try
            Db.Execute("UPDATE users SET password_hash = @p WHERE user_id = @id",
                       ("@p", PasswordHasher.Hash(txtPassword.Text)), ("@id", selectedId))
            txtPassword.Clear()
            UiHelper.Info("Password updated.")
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnDeactivate_Click(sender As Object, e As EventArgs) Handles btnDeactivate.Click
        If Not CurrentUser.Require("Admin") Then Return
        If selectedId = 0 Then Return
        Dim activate As Boolean = (btnDeactivate.Text = "Activate")
        Try
            If Not activate Then
                If selectedId = CurrentUser.UserId Then
                    UiHelper.Warn("You cannot deactivate your own account.")
                    Return
                End If
                If IsLastActiveAdmin() Then
                    UiHelper.Warn("This is the only active administrator and cannot be deactivated.")
                    Return
                End If
            End If
            Db.Execute("UPDATE users SET is_active = @a WHERE user_id = @id", ("@a", If(activate, 1, 0)), ("@id", selectedId))
            LoadUsers()
            ResetForm()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ResetForm()
    End Sub

    Private Sub dgvUsers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellClick
        If e.RowIndex < 0 OrElse dgvUsers.Rows(e.RowIndex).Tag Is Nothing Then Return
        Dim row As DataGridViewRow = dgvUsers.Rows(e.RowIndex)
        selectedId = Convert.ToInt32(row.Tag)
        txtFullName.Text = UiHelper.Str(row.Cells(0).Value)
        txtUsername.Text = UiHelper.Str(row.Cells(1).Value)
        txtPassword.Clear()
        cmbRole.SelectedIndex = cmbRole.FindStringExact(UiHelper.Str(row.Cells(2).Value))
        btnCreateUser.Enabled = False
        btnUpdateRole.Enabled = True
        btnResetPassword.Enabled = True
        btnDeactivate.Enabled = True
        btnDeactivate.Text = If(UiHelper.Str(row.Cells(3).Value) = "Active", "Deactivate", "Activate")
    End Sub

End Class
