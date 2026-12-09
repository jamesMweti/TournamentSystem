Imports System.Data

Public Class FrmDashboard

    Private Sub FrmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblWelcome.Text = "Welcome, " & CurrentUser.FullName
        btnUsers.Visible = CurrentUser.IsInRole("Admin")
        RefreshDashboard()
    End Sub

    Private Sub RefreshDashboard()
        Try
            lblTeamsCount.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM teams"))
            lblTournamentsCount.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM tournaments WHERE status = 'Active'"))
            lblMatchesCount.Text = Convert.ToString(Db.Scalar("SELECT COUNT(*) FROM fixtures WHERE status = 'Played'"))

            UiHelper.LoadGrid(dgvUpcoming, Db.Query(
                "SELECT tn.tournament_name, CONCAT(h.team_name, ' vs ', a.team_name), " &
                "DATE_FORMAT(f.kickoff, '%d/%m/%Y %H:%i'), v.venue_name, f.status " &
                "FROM fixtures f " &
                "JOIN tournaments tn ON tn.tournament_id = f.tournament_id " &
                "JOIN teams h ON h.team_id = f.home_team_id " &
                "JOIN teams a ON a.team_id = f.away_team_id " &
                "LEFT JOIN venues v ON v.venue_id = f.venue_id " &
                "WHERE f.status = 'Scheduled' AND f.kickoff >= NOW() " &
                "ORDER BY f.kickoff LIMIT 15"))
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub OpenForm(frm As Form)
        Using frm
            frm.ShowDialog(Me)
        End Using
        RefreshDashboard()
    End Sub

    Private Sub btnTeams_Click(sender As Object, e As EventArgs) Handles btnTeams.Click
        OpenForm(New FrmTeams())
    End Sub

    Private Sub btnPlayers_Click(sender As Object, e As EventArgs) Handles btnPlayers.Click
        OpenForm(New FrmPlayers())
    End Sub

    Private Sub btnVenues_Click(sender As Object, e As EventArgs) Handles btnVenues.Click
        OpenForm(New FrmVenues())
    End Sub

    Private Sub btnTournaments_Click(sender As Object, e As EventArgs) Handles btnTournaments.Click
        OpenForm(New FrmTournaments())
    End Sub

    Private Sub btnTournamentTeams_Click(sender As Object, e As EventArgs) Handles btnTournamentTeams.Click
        OpenForm(New FrmTournamentTeams())
    End Sub

    Private Sub btnFixtures_Click(sender As Object, e As EventArgs) Handles btnFixtures.Click
        OpenForm(New FrmFixtures())
    End Sub

    Private Sub btnResults_Click(sender As Object, e As EventArgs) Handles btnResults.Click
        OpenForm(New FrmResults())
    End Sub

    Private Sub btnEvents_Click(sender As Object, e As EventArgs) Handles btnEvents.Click
        OpenForm(New FrmMatchEvents())
    End Sub

    Private Sub btnStandings_Click(sender As Object, e As EventArgs) Handles btnStandings.Click
        OpenForm(New FrmStandings())
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        OpenForm(New FrmReports())
    End Sub

    Private Sub btnUsers_Click(sender As Object, e As EventArgs) Handles btnUsers.Click
        OpenForm(New FrmUsers())
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Me.Close()
    End Sub

End Class
