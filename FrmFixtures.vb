Imports System.Data

Public Class FrmFixtures

    Private selectedId As Integer = 0
    Private loading As Boolean = False

    Private Sub FrmFixtures_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loading = True
        Try
            UiHelper.FillCombo(cmbTournament, Db.Query("SELECT tournament_id AS Id, tournament_name AS Name FROM tournaments ORDER BY start_date DESC"), "Name", "Id")
            UiHelper.FillCombo(cmbVenue, Db.Query("SELECT venue_id AS Id, venue_name AS Name FROM venues ORDER BY venue_name"), "Name", "Id")
            FillTeamCombos()
            LoadFixtures()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        Finally
            loading = False
        End Try
    End Sub

    ''' <summary>Home and away lists contain only the teams registered in the selected tournament.</summary>
    Private Sub FillTeamCombos()
        Dim tid As Integer = If(UiHelper.ComboId(cmbTournament), -1)
        Dim sql As String =
            "SELECT t.team_id AS Id, t.team_name AS Name FROM tournament_teams tt " &
            "JOIN teams t ON t.team_id = tt.team_id WHERE tt.tournament_id = @t ORDER BY t.team_name"
        UiHelper.FillCombo(cmbHomeTeam, Db.Query(sql, ("@t", tid)), "Name", "Id")
        UiHelper.FillCombo(cmbAwayTeam, Db.Query(sql, ("@t", tid)), "Name", "Id")
    End Sub

    Private Sub LoadFixtures()
        Dim tid As Integer = If(UiHelper.ComboId(cmbTournament), 0)
        UiHelper.LoadGrid(dgvFixtures, Db.Query(
            "SELECT f.fixture_id, h.team_name AS HomeTeam, a.team_name AS AwayTeam, " &
            "DATE_FORMAT(f.kickoff, '%d/%m/%Y %H:%i') AS KickoffText, v.venue_name AS VenueName, f.status " &
            "FROM fixtures f " &
            "JOIN teams h ON h.team_id = f.home_team_id " &
            "JOIN teams a ON a.team_id = f.away_team_id " &
            "LEFT JOIN venues v ON v.venue_id = f.venue_id " &
            "WHERE (@t = 0 OR f.tournament_id = @t) ORDER BY f.kickoff DESC",
            ("@t", tid)))
    End Sub

    Private Sub cmbTournament_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTournament.SelectedIndexChanged
        If loading Then Return
        Try
            FillTeamCombos()
            LoadFixtures()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub ResetForm()
        loading = True
        UiHelper.ClearInputs(Me)
        loading = False
        selectedId = 0
        btnCreateFixture.Enabled = True
        btnUpdateFixture.Enabled = False
        Try
            FillTeamCombos()
            LoadFixtures()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Function InputIsValid() As Boolean
        If Not UiHelper.ComboId(cmbTournament).HasValue Then
            UiHelper.Warn("Select a tournament.")
            Return False
        End If
        Dim home As Integer? = UiHelper.ComboId(cmbHomeTeam)
        Dim away As Integer? = UiHelper.ComboId(cmbAwayTeam)
        If Not home.HasValue OrElse Not away.HasValue Then
            UiHelper.Warn("Select both the home team and the away team.")
            Return False
        End If
        If home.Value = away.Value Then
            UiHelper.Warn("A team cannot play itself.")
            Return False
        End If
        If Not UiHelper.ComboId(cmbVenue).HasValue Then
            UiHelper.Warn("Select the match venue.")
            Return False
        End If
        Return True
    End Function

    Private Sub btnCreateFixture_Click(sender As Object, e As EventArgs) Handles btnCreateFixture.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        If Not InputIsValid() Then Return
        Try
            Db.Execute("INSERT INTO fixtures (tournament_id, home_team_id, away_team_id, kickoff, venue_id, status) " &
                       "VALUES (@t, @h, @a, @k, @v, 'Scheduled')",
                       ("@t", UiHelper.ComboId(cmbTournament)), ("@h", UiHelper.ComboId(cmbHomeTeam)),
                       ("@a", UiHelper.ComboId(cmbAwayTeam)), ("@k", dtpKickoff.Value), ("@v", UiHelper.ComboId(cmbVenue)))
            LoadFixtures()
            UiHelper.Info("Fixture created.")
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnUpdateFixture_Click(sender As Object, e As EventArgs) Handles btnUpdateFixture.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        If selectedId = 0 OrElse Not InputIsValid() Then Return
        Try
            Db.Execute("UPDATE fixtures SET tournament_id = @t, home_team_id = @h, away_team_id = @a, kickoff = @k, " &
                       "venue_id = @v WHERE fixture_id = @id AND status <> 'Played'",
                       ("@t", UiHelper.ComboId(cmbTournament)), ("@h", UiHelper.ComboId(cmbHomeTeam)),
                       ("@a", UiHelper.ComboId(cmbAwayTeam)), ("@k", dtpKickoff.Value),
                       ("@v", UiHelper.ComboId(cmbVenue)), ("@id", selectedId))
            ResetForm()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        ResetForm()
    End Sub

    Private Sub dgvFixtures_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvFixtures.CellClick
        If e.RowIndex < 0 OrElse dgvFixtures.Rows(e.RowIndex).Tag Is Nothing Then Return
        Dim id As Integer = Convert.ToInt32(dgvFixtures.Rows(e.RowIndex).Tag)
        loading = True
        Try
            Dim dt As DataTable = Db.Query("SELECT * FROM fixtures WHERE fixture_id = @id", ("@id", id))
            If dt.Rows.Count = 0 Then Return
            Dim r As DataRow = dt.Rows(0)
            selectedId = id
            cmbTournament.SelectedValue = Convert.ToInt32(r("tournament_id"))
            FillTeamCombos()
            cmbHomeTeam.SelectedValue = Convert.ToInt32(r("home_team_id"))
            cmbAwayTeam.SelectedValue = Convert.ToInt32(r("away_team_id"))
            If IsDBNull(r("venue_id")) Then
                cmbVenue.SelectedIndex = -1
            Else
                cmbVenue.SelectedValue = Convert.ToInt32(r("venue_id"))
            End If
            dtpKickoff.Value = Convert.ToDateTime(r("kickoff"))
            btnCreateFixture.Enabled = False
            btnUpdateFixture.Enabled = (UiHelper.Str(r("status")) <> "Played")
            If UiHelper.Str(r("status")) = "Played" Then
                UiHelper.Info("This match has been played, so its fixture can no longer be edited.")
            End If
        Catch ex As Exception
            UiHelper.ShowError(ex)
        Finally
            loading = False
        End Try
    End Sub

End Class
