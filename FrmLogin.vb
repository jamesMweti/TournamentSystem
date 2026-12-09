Imports System.Data

Public Class FrmLogin

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        lblMessage.Text = ""
        Dim username As String = txtUsername.Text.Trim()
        If username = "" OrElse txtPassword.Text = "" Then
            lblMessage.Text = "Enter your username and password."
            Return
        End If

        Try
            Dim dt As DataTable = Db.Query(
                "SELECT user_id, full_name, password_hash, role FROM users WHERE username = @u AND is_active = 1",
                ("@u", username))

            If dt.Rows.Count = 0 OrElse Not PasswordHasher.Verify(txtPassword.Text, CStr(dt.Rows(0)("password_hash"))) Then
                lblMessage.Text = "Invalid username or password."
                txtPassword.Clear()
                txtPassword.Focus()
                Return
            End If

            CurrentUser.SignIn(Convert.ToInt32(dt.Rows(0)("user_id")), CStr(dt.Rows(0)("full_name")), CStr(dt.Rows(0)("role")))
            Me.DialogResult = DialogResult.OK
        Catch ex As Exception
            lblMessage.Text = Db.Describe(ex)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        UiHelper.ClearInputs(Me)
        lblMessage.Text = ""
        txtUsername.Focus()
    End Sub

End Class
