Imports System.Data

Public Class FrmResults

    Private loading As Boolean = False

    Private Sub FrmResults_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            LoadFixtures()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub LoadFixtures()
        loading = True
        Try
            UiHelper.FillCombo(cmbFixture, Db.Query(
                "SELECT f.fixture_id AS Id, " &
                "CONCAT(h.team_name, ' vs ', a.team_name, '  -  ', DATE_FORMAT(f.kickoff, '%d/%m/%Y %H:%i'), '  (', tn.tournament_name, ')') AS Label, " &
                "f.kickoff, f.status, f.home_score, f.away_score, f.notes " &
                "FROM fixtures f " &
                "JOIN teams h ON h.team_id = f.home_team_id " &
                "JOIN teams a ON a.team_id = f.away_team_id " &
                "JOIN tournaments tn ON tn.tournament_id = f.tournament_id " &
                "ORDER BY f.kickoff DESC"), "Label", "Id")
        Finally
            loading = False
        End Try
    End Sub

    Private Sub SetLocked(locked As Boolean)
        nudHomeScore.Enabled = Not locked
        nudAwayScore.Enabled = Not locked
        cmbMatchStatus.Enabled = Not locked
        txtNotes.Enabled = Not locked
        btnSaveResult.Enabled = Not locked
        btnEdit.Enabled = locked
    End Sub

    Private Sub cmbFixture_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFixture.SelectedIndexChanged
        If loading Then Return
        Dim drv As DataRowView = TryCast(cmbFixture.SelectedItem, DataRowView)
        If drv Is Nothing Then Return

        Dim status As String = UiHelper.Str(drv("status"))
        nudHomeScore.Value = If(IsDBNull(drv("home_score")), 0D, Convert.ToDecimal(drv("home_score")))
        nudAwayScore.Value = If(IsDBNull(drv("away_score")), 0D, Convert.ToDecimal(drv("away_score")))
        cmbMatchStatus.SelectedIndex = cmbMatchStatus.FindStringExact(status)
        txtNotes.Text = UiHelper.Str(drv("notes"))
        ' A finalised result is locked until an authorised user presses Edit.
        SetLocked(status = "Played")
    End Sub

    Private Sub btnSaveResult_Click(sender As Object, e As EventArgs) Handles btnSaveResult.Click
        If Not CurrentUser.Require("Admin", "Organizer", "Referee") Then Return
        Dim fixtureId As Integer? = UiHelper.ComboId(cmbFixture)
        If Not fixtureId.HasValue Then
            UiHelper.Warn("Choose the match first.")
            Return
        End If
        If cmbMatchStatus.SelectedIndex < 0 Then
            UiHelper.Warn("Select the match status.")
            Return
        End If

        Dim status As String = CStr(cmbMatchStatus.SelectedItem)
        Dim drv As DataRowView = DirectCast(cmbFixture.SelectedItem, DataRowView)
        If status = "Played" AndAlso Convert.ToDateTime(drv("kickoff")) > DateTime.Now Then
            UiHelper.Warn("This match has not kicked off yet, so it cannot be marked as played.")
            Return
        End If

        Dim homeScore As Object = Nothing
        Dim awayScore As Object = Nothing
        If status = "Played" Then
            homeScore = CInt(nudHomeScore.Value)
            awayScore = CInt(nudAwayScore.Value)
        End If

        Try
            Db.Execute("UPDATE fixtures SET status = @s, home_score = @h, away_score = @a, notes = @n WHERE fixture_id = @id",
                       ("@s", status), ("@h", homeScore), ("@a", awayScore),
                       ("@n", Db.Blank(txtNotes.Text)), ("@id", fixtureId.Value))
            LoadFixtures()
            cmbFixture.SelectedValue = fixtureId.Value
            UiHelper.Info("Result saved.")
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        SetLocked(False)
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        loading = True
        UiHelper.ClearInputs(Me)
        loading = False
        SetLocked(False)
        btnEdit.Enabled = False
    End Sub

End Class
