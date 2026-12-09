Imports System.Data

Public Class FrmReports

    Private printer As GridPrinter

    Private Sub FrmReports_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        printer = New GridPrinter(dgvReport, "Tournament Report")
        printer.Attach(printDocument1)
        Try
            UiHelper.FillCombo(cmbTournament, Db.Query("SELECT tournament_id AS Id, tournament_name AS Name FROM tournaments ORDER BY start_date DESC"), "Name", "Id")
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click
        If cmbReportType.SelectedIndex < 0 Then
            UiHelper.Warn("Select a report.")
            Return
        End If
        Dim tid As Integer = If(UiHelper.ComboId(cmbTournament), 0)
        Dim report As String = CStr(cmbReportType.SelectedItem)
        Dim dt As DataTable = Nothing
        Try
            Select Case report
                Case "Team list"
                    dt = Db.Query(
                        "SELECT t.team_name AS Team, t.coach_name AS Coach, t.contact AS Contact, v.venue_name AS `Home Ground` " &
                        "FROM teams t LEFT JOIN venues v ON v.venue_id = t.venue_id " &
                        "WHERE (@t = 0 OR t.team_id IN (SELECT team_id FROM tournament_teams WHERE tournament_id = @t)) " &
                        "ORDER BY t.team_name", ("@t", tid))
                Case "Player list"
                    dt = Db.Query(
                        "SELECT p.player_name AS Player, t.team_name AS Team, p.jersey_no AS `Jersey No`, " &
                        "p.playing_position AS Position, DATE_FORMAT(p.date_of_birth, '%d/%m/%Y') AS `Date of Birth` " &
                        "FROM players p JOIN teams t ON t.team_id = p.team_id " &
                        "WHERE (@t = 0 OR p.team_id IN (SELECT team_id FROM tournament_teams WHERE tournament_id = @t)) " &
                        "ORDER BY t.team_name, p.jersey_no", ("@t", tid))
                Case "Fixtures"
                    dt = Db.Query(
                        "SELECT tn.tournament_name AS Tournament, h.team_name AS `Home Team`, a.team_name AS `Away Team`, " &
                        "DATE_FORMAT(f.kickoff, '%d/%m/%Y %H:%i') AS `Kick-off`, v.venue_name AS Venue, f.status AS Status " &
                        "FROM fixtures f " &
                        "JOIN tournaments tn ON tn.tournament_id = f.tournament_id " &
                        "JOIN teams h ON h.team_id = f.home_team_id JOIN teams a ON a.team_id = f.away_team_id " &
                        "LEFT JOIN venues v ON v.venue_id = f.venue_id " &
                        "WHERE (@t = 0 OR f.tournament_id = @t) ORDER BY f.kickoff", ("@t", tid))
                Case "Match results"
                    dt = Db.Query(
                        "SELECT tn.tournament_name AS Tournament, h.team_name AS `Home Team`, f.home_score AS `Home`, " &
                        "f.away_score AS `Away`, a.team_name AS `Away Team`, DATE_FORMAT(f.kickoff, '%d/%m/%Y') AS `Date` " &
                        "FROM fixtures f " &
                        "JOIN tournaments tn ON tn.tournament_id = f.tournament_id " &
                        "JOIN teams h ON h.team_id = f.home_team_id JOIN teams a ON a.team_id = f.away_team_id " &
                        "WHERE f.status = 'Played' AND (@t = 0 OR f.tournament_id = @t) ORDER BY f.kickoff", ("@t", tid))
                Case "Standings"
                    If tid = 0 Then
                        UiHelper.Warn("Select a tournament for the standings report.")
                        Return
                    End If
                    dt = Db.Standings(tid, Nothing)
            End Select
            dgvReport.DataSource = dt
            dgvReport.ClearSelection()
            printer.Title = report & If(tid = 0, "", " - " & cmbTournament.Text)
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        UiHelper.ExportCsv(dgvReport, "report")
    End Sub

    Private Sub btnPrintPreview_Click(sender As Object, e As EventArgs) Handles btnPrintPreview.Click
        If dgvReport.Rows.Count = 0 Then
            UiHelper.Warn("Generate a report first.")
            Return
        End If
        printPreviewDialog1.WindowState = FormWindowState.Maximized
        printPreviewDialog1.ShowDialog(Me)
    End Sub

End Class
