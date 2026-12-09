Imports System.Data

Public Class FrmTournaments

    Private selectedId As Integer = 0

    Private Sub FrmTournaments_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            LoadTournaments()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub LoadTournaments()
        UiHelper.LoadGrid(dgvTournaments, Db.Query(
            "SELECT tournament_id, tournament_name, tournament_format, " &
            "DATE_FORMAT(start_date, '%d/%m/%Y'), DATE_FORMAT(end_date, '%d/%m/%Y'), status " &
            "FROM tournaments ORDER BY start_date DESC"))
    End Sub

    Private Sub ResetForm()
        UiHelper.ClearInputs(Me)
        selectedId = 0
        btnSave.Enabled = True
        btnUpdate.Enabled = False
    End Sub

    Private Function InputIsValid() As Boolean
        If txtTournamentName.Text.Trim() = "" Then
            UiHelper.Warn("Tournament name is required.")
            txtTournamentName.Focus()
            Return False
        End If
        If cmbFormat.SelectedIndex < 0 Then
            UiHelper.Warn("Select the competition format.")
            Return False
        End If
        If cmbStatus.SelectedIndex < 0 Then
            UiHelper.Warn("Select the tournament status.")
            Return False
        End If
        If dtpStartDate.Value.Date > dtpEndDate.Value.Date Then
            UiHelper.Warn("The start date must be on or before the end date.")
            Return False
        End If
        Return True
    End Function

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        If Not InputIsValid() Then Return
        Try
            Db.Execute("INSERT INTO tournaments (tournament_name, tournament_format, start_date, end_date, status) " &
                       "VALUES (@n, @f, @s, @e, @st)",
                       ("@n", txtTournamentName.Text.Trim()), ("@f", CStr(cmbFormat.SelectedItem)),
                       ("@s", dtpStartDate.Value.Date), ("@e", dtpEndDate.Value.Date), ("@st", CStr(cmbStatus.SelectedItem)))
            LoadTournaments()
            ResetForm()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If Not CurrentUser.Require("Admin", "Organizer") Then Return
        If selectedId = 0 OrElse Not InputIsValid() Then Return
        Try
            Db.Execute("UPDATE tournaments SET tournament_name = @n, tournament_format = @f, start_date = @s, " &
                       "end_date = @e, status = @st WHERE tournament_id = @id",
                       ("@n", txtTournamentName.Text.Trim()), ("@f", CStr(cmbFormat.SelectedItem)),
                       ("@s", dtpStartDate.Value.Date), ("@e", dtpEndDate.Value.Date),
                       ("@st", CStr(cmbStatus.SelectedItem)), ("@id", selectedId))
            LoadTournaments()
            ResetForm()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ResetForm()
    End Sub

    Private Sub dgvTournaments_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTournaments.CellClick
        If e.RowIndex < 0 OrElse dgvTournaments.Rows(e.RowIndex).Tag Is Nothing Then Return
        Dim id As Integer = Convert.ToInt32(dgvTournaments.Rows(e.RowIndex).Tag)
        Try
            Dim dt As DataTable = Db.Query("SELECT * FROM tournaments WHERE tournament_id = @id", ("@id", id))
            If dt.Rows.Count = 0 Then Return
            Dim r As DataRow = dt.Rows(0)
            selectedId = id
            txtTournamentName.Text = UiHelper.Str(r("tournament_name"))
            cmbFormat.SelectedIndex = cmbFormat.FindStringExact(UiHelper.Str(r("tournament_format")))
            dtpStartDate.Value = Convert.ToDateTime(r("start_date"))
            dtpEndDate.Value = Convert.ToDateTime(r("end_date"))
            cmbStatus.SelectedIndex = cmbStatus.FindStringExact(UiHelper.Str(r("status")))
            btnSave.Enabled = False
            btnUpdate.Enabled = True
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

End Class
