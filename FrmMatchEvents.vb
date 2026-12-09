Imports System.Data

Public Class FrmMatchEvents

    Private loading As Boolean = False

    Private Sub FrmMatchEvents_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loading = True
        Try
            UiHelper.FillCombo(cmbFixture, Db.Query(
                "SELECT f.fixture_id AS Id, " &
                "CONCAT(h.team_name, ' vs ', a.team_name, '  -  ', DATE_FORMAT(f.kickoff, '%d/%m/%Y %H:%i')) AS Label " &
                "FROM fixtures f " &
                "JOIN teams h ON h.team_id = f.home_team_id " &
                "JOIN teams a ON a.team_id = f.away_team_id " &
                "WHERE f.status <> 'Postponed' ORDER BY f.kickoff DESC"), "Label", "Id")
            FillTeams()
            FillPlayers()
            LoadEvents()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        Finally
            loading = False
        End Try
    End Sub

    ''' <summary>Only the two teams of the selected match can be chosen.</summary>
    Private Sub FillTeams()
        Dim fid As Integer = If(UiHelper.ComboId(cmbFixture), -1)
        UiHelper.FillCombo(cmbTeam, Db.Query(
            "SELECT team_id AS Id, team_name AS Name FROM teams WHERE team_id IN " &
            "(SELECT home_team_id FROM fixtures WHERE fixture_id = @f UNION SELECT away_team_id FROM fixtures WHERE fixture_id = @f) " &
            "ORDER BY team_name", ("@f", fid)), "Name", "Id")
    End Sub

    Private Sub FillPlayers()
        Dim tid As Integer = If(UiHelper.ComboId(cmbTeam), -1)
        UiHelper.FillCombo(cmbPlayer, Db.Query(
            "SELECT player_id AS Id, CONCAT(jersey_no, ' - ', player_name) AS Name FROM players " &
            "WHERE team_id = @t ORDER BY jersey_no", ("@t", tid)), "Name", "Id")
    End Sub

    Private Sub LoadEvents()
        Dim fid As Integer = If(UiHelper.ComboId(cmbFixture), -1)
        UiHelper.LoadGrid(dgvEvents, Db.Query(
            "SELECT e.event_id, e.event_minute, p.player_name, t.team_name, e.event_type " &
            "FROM match_events e " &
            "JOIN players p ON p.player_id = e.player_id " &
            "JOIN teams t ON t.team_id = e.team_id " &
            "WHERE e.fixture_id = @f ORDER BY e.event_minute, e.event_id", ("@f", fid)))
    End Sub

    Private Sub cmbFixture_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFixture.SelectedIndexChanged
        If loading Then Return
        Try
            loading = True
            FillTeams()
            FillPlayers()
            LoadEvents()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        Finally
            loading = False
        End Try
    End Sub

    Private Sub cmbTeam_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTeam.SelectedIndexChanged
        If loading Then Return
        Try
            FillPlayers()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnAddEvent_Click(sender As Object, e As EventArgs) Handles btnAddEvent.Click
        If Not CurrentUser.Require("Admin", "Organizer", "Referee") Then Return
        Dim fid As Integer? = UiHelper.ComboId(cmbFixture)
        Dim tid As Integer? = UiHelper.ComboId(cmbTeam)
        Dim pid As Integer? = UiHelper.ComboId(cmbPlayer)
        If Not fid.HasValue OrElse Not tid.HasValue OrElse Not pid.HasValue OrElse cmbEventType.SelectedIndex < 0 Then
            UiHelper.Warn("Select the match, team, player and event type.")
            Return
        End If
        Try
            Db.Execute("INSERT INTO match_events (fixture_id, team_id, player_id, event_type, event_minute) VALUES (@f, @t, @p, @ty, @m)",
                       ("@f", fid.Value), ("@t", tid.Value), ("@p", pid.Value),
                       ("@ty", CStr(cmbEventType.SelectedItem)), ("@m", CInt(nudMinute.Value)))
            LoadEvents()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnRemoveEvent_Click(sender As Object, e As EventArgs) Handles btnRemoveEvent.Click
        If Not CurrentUser.Require("Admin", "Organizer", "Referee") Then Return
        If dgvEvents.CurrentRow Is Nothing OrElse dgvEvents.CurrentRow.Tag Is Nothing OrElse Not dgvEvents.CurrentRow.Selected Then
            UiHelper.Warn("Select an event in the list first.")
            Return
        End If
        If Not UiHelper.Confirm("Remove the selected event?") Then Return
        Try
            Db.Execute("DELETE FROM match_events WHERE event_id = @id", ("@id", Convert.ToInt32(dgvEvents.CurrentRow.Tag)))
            LoadEvents()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        loading = True
        UiHelper.ClearInputs(Me)
        nudMinute.Value = 1
        loading = False
        Try
            FillTeams()
            FillPlayers()
            LoadEvents()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

End Class
