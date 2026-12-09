Imports System.Data

Public Class FrmPlayers

    Private selectedId As Integer = 0

    Private Sub FrmPlayers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpDOB.MaxDate = Date.Today.AddDays(1).AddSeconds(-1)
        Try
            UiHelper.FillCombo(cmbTeam, Db.Query("SELECT team_id AS Id, team_name AS TeamName FROM teams ORDER BY team_name"), "TeamName", "Id")
            LoadPlayers()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub LoadPlayers()
        UiHelper.LoadGrid(dgvPlayers, Db.Query(
            "SELECT p.player_id, p.player_name, t.team_name, p.jersey_no, p.playing_position, " &
            "DATE_FORMAT(p.date_of_birth, '%d/%m/%Y') " &
            "FROM players p JOIN teams t ON t.team_id = p.team_id ORDER BY t.team_name, p.jersey_no"))
    End Sub

    Private Sub ResetForm()
        UiHelper.ClearInputs(Me)
        nudJerseyNo.Value = 1
        selectedId = 0
        btnSave.Enabled = True
        btnUpdate.Enabled = False
        btnDelete.Enabled = False
    End Sub

    Private Function InputIsValid() As Boolean
        If txtPlayerName.Text.Trim() = "" Then
            UiHelper.Warn("Player name is required.")
            txtPlayerName.Focus()
            Return False
        End If
        If Not UiHelper.ComboId(cmbTeam).HasValue Then
            UiHelper.Warn("Select the player's team.")
            Return False
        End If
        If cmbPosition.SelectedIndex < 0 Then
            UiHelper.Warn("Select the playing position.")
            Return False
        End If
        If dtpDOB.Value.Date > Date.Today Then
            UiHelper.Warn("Date of birth cannot be in the future.")
            Return False
        End If
        Return True
    End Function

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        If Not InputIsValid() Then Return
        Try
            Db.Execute("INSERT INTO players (player_name, team_id, jersey_no, playing_position, date_of_birth) " &
                       "VALUES (@n, @t, @j, @p, @d)",
                       ("@n", txtPlayerName.Text.Trim()), ("@t", UiHelper.ComboId(cmbTeam)),
                       ("@j", CInt(nudJerseyNo.Value)), ("@p", CStr(cmbPosition.SelectedItem)),
                       ("@d", dtpDOB.Value.Date))
            LoadPlayers()
            ResetForm()
        Catch ex As Exception
            ShowPlayerError(ex)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        If selectedId = 0 OrElse Not InputIsValid() Then Return
        Try
            Db.Execute("UPDATE players SET player_name = @n, team_id = @t, jersey_no = @j, playing_position = @p, " &
                       "date_of_birth = @d WHERE player_id = @id",
                       ("@n", txtPlayerName.Text.Trim()), ("@t", UiHelper.ComboId(cmbTeam)),
                       ("@j", CInt(nudJerseyNo.Value)), ("@p", CStr(cmbPosition.SelectedItem)),
                       ("@d", dtpDOB.Value.Date), ("@id", selectedId))
            LoadPlayers()
            ResetForm()
        Catch ex As Exception
            ShowPlayerError(ex)
        End Try
    End Sub

    Private Sub ShowPlayerError(ex As Exception)
        If Db.IsDuplicate(ex) Then
            UiHelper.Warn("That jersey number is already used by another player in this team.")
        Else
            UiHelper.ShowError(ex)
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        If selectedId = 0 Then Return
        If Not UiHelper.Confirm("Delete the selected player?") Then Return
        Try
            Db.Execute("DELETE FROM players WHERE player_id = @id", ("@id", selectedId))
            LoadPlayers()
            ResetForm()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ResetForm()
    End Sub

    Private Sub dgvPlayers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPlayers.CellClick
        If e.RowIndex < 0 OrElse dgvPlayers.Rows(e.RowIndex).Tag Is Nothing Then Return
        Dim id As Integer = Convert.ToInt32(dgvPlayers.Rows(e.RowIndex).Tag)
        Try
            Dim dt As DataTable = Db.Query("SELECT * FROM players WHERE player_id = @id", ("@id", id))
            If dt.Rows.Count = 0 Then Return
            Dim r As DataRow = dt.Rows(0)
            selectedId = id
            txtPlayerName.Text = UiHelper.Str(r("player_name"))
            cmbTeam.SelectedValue = Convert.ToInt32(r("team_id"))
            nudJerseyNo.Value = Convert.ToDecimal(r("jersey_no"))
            cmbPosition.SelectedIndex = cmbPosition.FindStringExact(UiHelper.Str(r("playing_position")))
            dtpDOB.Value = Convert.ToDateTime(r("date_of_birth"))
            btnSave.Enabled = False
            btnUpdate.Enabled = True
            btnDelete.Enabled = True
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

End Class
