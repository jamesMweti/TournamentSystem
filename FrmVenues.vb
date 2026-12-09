Imports System.Data

Public Class FrmVenues

    Private selectedId As Integer = 0

    Private Sub FrmVenues_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            LoadVenues()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub LoadVenues()
        UiHelper.LoadGrid(dgvVenues, Db.Query(
            "SELECT venue_id, venue_name, location, capacity FROM venues ORDER BY venue_name"))
    End Sub

    Private Sub ResetForm()
        UiHelper.ClearInputs(Me)
        selectedId = 0
        btnSave.Enabled = True
        btnUpdate.Enabled = False
        btnDelete.Enabled = False
    End Sub

    Private Function InputIsValid() As Boolean
        If txtVenueName.Text.Trim() = "" Then
            UiHelper.Warn("Venue name is required.")
            txtVenueName.Focus()
            Return False
        End If
        If nudCapacity.Value <= 0 Then
            UiHelper.Warn("Enter the seating capacity (greater than 0).")
            nudCapacity.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        If Not InputIsValid() Then Return
        Try
            Db.Execute("INSERT INTO venues (venue_name, location, capacity) VALUES (@n, @l, @c)",
                       ("@n", txtVenueName.Text.Trim()), ("@l", Db.Blank(txtLocation.Text)), ("@c", CInt(nudCapacity.Value)))
            LoadVenues()
            ResetForm()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        If selectedId = 0 OrElse Not InputIsValid() Then Return
        Try
            Db.Execute("UPDATE venues SET venue_name = @n, location = @l, capacity = @c WHERE venue_id = @id",
                       ("@n", txtVenueName.Text.Trim()), ("@l", Db.Blank(txtLocation.Text)),
                       ("@c", CInt(nudCapacity.Value)), ("@id", selectedId))
            LoadVenues()
            ResetForm()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        If selectedId = 0 Then Return
        If Not UiHelper.Confirm("Delete the selected venue?") Then Return
        Try
            Db.Execute("DELETE FROM venues WHERE venue_id = @id", ("@id", selectedId))
            LoadVenues()
            ResetForm()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ResetForm()
    End Sub

    Private Sub dgvVenues_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvVenues.CellClick
        If e.RowIndex < 0 OrElse dgvVenues.Rows(e.RowIndex).Tag Is Nothing Then Return
        Dim row As DataGridViewRow = dgvVenues.Rows(e.RowIndex)
        selectedId = Convert.ToInt32(row.Tag)
        txtVenueName.Text = UiHelper.Str(row.Cells(0).Value)
        txtLocation.Text = UiHelper.Str(row.Cells(1).Value)
        nudCapacity.Value = Math.Min(nudCapacity.Maximum, Convert.ToDecimal(row.Cells(2).Value))
        btnSave.Enabled = False
        btnUpdate.Enabled = True
        btnDelete.Enabled = True
    End Sub

End Class
