Imports System.Data

Public Class FrmTournamentTeams

    Private loading As Boolean = False

    Private Sub FrmTournamentTeams_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loading = True
        Try
            UiHelper.FillCombo(cmbTournament, Db.Query("SELECT tournament_id AS Id, tournament_name AS Name FROM tournaments ORDER BY start_date DESC"), "Name", "Id")
            UiHelper.FillCombo(cmbTeam, Db.Query("SELECT team_id AS Id, team_name AS Name FROM teams ORDER BY team_name"), "Name", "Id")
            LoadRegistrations()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        Finally
            loading = False
        End Try
    End Sub

    ''' <summary>Shows the registrations of the selected tournament, or all of them when none is selected.</summary>
    Private Sub LoadRegistrations()
        Dim tid As Integer = If(UiHelper.ComboId(cmbTournament), 0)
        UiHelper.LoadGrid(dgvTournamentTeams, Db.Query(
            "SELECT tt.id, tn.tournament_name, t.team_name, tt.group_name, DATE_FORMAT(tt.registered_on, '%d/%m/%Y') " &
            "FROM tournament_teams tt " &
            "JOIN tournaments tn ON tn.tournament_id = tt.tournament_id " &
            "JOIN teams t ON t.team_id = tt.team_id " &
            "WHERE (@t = 0 OR tt.tournament_id = @t) ORDER BY tn.tournament_name, tt.group_name, t.team_name",
            ("@t", tid)))
    End Sub

    Private Sub cmbTournament_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTournament.SelectedIndexChanged
        If loading Then Return
        Try
            LoadRegistrations()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnAddTeam_Click(sender As Object, e As EventArgs) Handles btnAddTeam.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        Dim tid As Integer? = UiHelper.ComboId(cmbTournament)
        Dim teamId As Integer? = UiHelper.ComboId(cmbTeam)
        If Not tid.HasValue Then
            UiHelper.Warn("Select a tournament.")
            Return
        End If
        If Not teamId.HasValue Then
            UiHelper.Warn("Select a team.")
            Return
        End If
        Try
            Db.Execute("INSERT INTO tournament_teams (tournament_id, team_id, group_name, registered_on) VALUES (@t, @tm, @g, @d)",
                       ("@t", tid.Value), ("@tm", teamId.Value),
                       ("@g", Db.Blank(txtGroup.Text)), ("@d", Date.Today))
            LoadRegistrations()
            cmbTeam.SelectedIndex = -1
            txtGroup.Clear()
        Catch ex As Exception
            If Db.IsDuplicate(ex) Then
                UiHelper.Warn("That team is already registered in this tournament.")
            Else
                UiHelper.ShowError(ex)
            End If
        End Try
    End Sub

    Private Sub btnRemoveTeam_Click(sender As Object, e As EventArgs) Handles btnRemoveTeam.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        If dgvTournamentTeams.CurrentRow Is Nothing OrElse dgvTournamentTeams.CurrentRow.Tag Is Nothing OrElse
           Not dgvTournamentTeams.CurrentRow.Selected Then
            UiHelper.Warn("Select a registration in the list first.")
            Return
        End If
        Dim id As Integer = Convert.ToInt32(dgvTournamentTeams.CurrentRow.Tag)
        Try
            Dim used As Integer = Convert.ToInt32(Db.Scalar(
                "SELECT COUNT(*) FROM fixtures f JOIN tournament_teams tt ON tt.tournament_id = f.tournament_id " &
                "WHERE tt.id = @id AND (f.home_team_id = tt.team_id OR f.away_team_id = tt.team_id)", ("@id", id)))
            If used > 0 Then
                UiHelper.Warn("This team already has fixtures in the tournament, so it cannot be removed.")
                Return
            End If
            If Not UiHelper.Confirm("Remove the selected team from the tournament?") Then Return
            Db.Execute("DELETE FROM tournament_teams WHERE id = @id", ("@id", id))
            LoadRegistrations()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        loading = True
        UiHelper.ClearInputs(Me)
        loading = False
        Try
            LoadRegistrations()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

End Class
