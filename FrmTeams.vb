Imports System.Data

Public Class FrmTeams

    Private selectedId As Integer = 0

    Private Sub FrmTeams_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            UiHelper.FillCombo(cmbVenue, Db.Query("SELECT venue_id AS Id, venue_name AS Name FROM venues ORDER BY venue_name"), "Name", "Id")
            LoadTeams()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub LoadTeams()
        UiHelper.LoadGrid(dgvTeams, Db.Query(
            "SELECT t.team_id, t.team_name, t.coach_name, t.contact, v.venue_name " &
            "FROM teams t LEFT JOIN venues v ON v.venue_id = t.venue_id ORDER BY t.team_name"))
    End Sub

    Private Sub ResetForm()
        UiHelper.ClearInputs(Me)
        selectedId = 0
        btnSave.Enabled = True
        btnUpdate.Enabled = False
        btnDelete.Enabled = False
    End Sub

    Private Function InputIsValid() As Boolean
        If txtTeamName.Text.Trim() = "" Then
            UiHelper.Warn("Team name is required.")
            txtTeamName.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        If Not InputIsValid() Then Return
        Try
            Db.Execute("INSERT INTO teams (team_name, coach_name, contact, venue_id) VALUES (@n, @c, @ct, @v)",
                       ("@n", txtTeamName.Text.Trim()), ("@c", Db.Blank(txtCoach.Text)),
                       ("@ct", Db.Blank(txtContact.Text)), ("@v", UiHelper.ComboId(cmbVenue)))
            LoadTeams()
            ResetForm()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        If selectedId = 0 OrElse Not InputIsValid() Then Return
        Try
            Db.Execute("UPDATE teams SET team_name = @n, coach_name = @c, contact = @ct, venue_id = @v WHERE team_id = @id",
                       ("@n", txtTeamName.Text.Trim()), ("@c", Db.Blank(txtCoach.Text)),
                       ("@ct", Db.Blank(txtContact.Text)), ("@v", UiHelper.ComboId(cmbVenue)), ("@id", selectedId))
            LoadTeams()
            ResetForm()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        If selectedId = 0 Then Return
        If Not UiHelper.Confirm("Delete the selected team?") Then Return
        Try
            Db.Execute("DELETE FROM teams WHERE team_id = @id", ("@id", selectedId))
            LoadTeams()
            ResetForm()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ResetForm()
    End Sub

    Private Sub dgvTeams_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTeams.CellClick
        If e.RowIndex < 0 OrElse dgvTeams.Rows(e.RowIndex).Tag Is Nothing Then Return
        Dim id As Integer = Convert.ToInt32(dgvTeams.Rows(e.RowIndex).Tag)
        Try
            Dim dt As DataTable = Db.Query("SELECT * FROM teams WHERE team_id = @id", ("@id", id))
            If dt.Rows.Count = 0 Then Return
            Dim r As DataRow = dt.Rows(0)
            selectedId = id
            txtTeamName.Text = UiHelper.Str(r("team_name"))
            txtCoach.Text = UiHelper.Str(r("coach_name"))
            txtContact.Text = UiHelper.Str(r("contact"))
            If IsDBNull(r("venue_id")) Then
                cmbVenue.SelectedIndex = -1
            Else
                cmbVenue.SelectedValue = Convert.ToInt32(r("venue_id"))
            End If
            btnSave.Enabled = False
            btnUpdate.Enabled = True
            btnDelete.Enabled = True
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

End Class
