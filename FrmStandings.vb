Imports System.Data

Public Class FrmStandings

    Private loading As Boolean = False
    Private printer As GridPrinter

    Private Sub FrmStandings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        printer = New GridPrinter(dgvStandings, "Tournament Standings")
        printer.Attach(printDocument1)
        loading = True
        Try
            UiHelper.FillCombo(cmbTournament, Db.Query("SELECT tournament_id AS Id, tournament_name AS Name FROM tournaments ORDER BY start_date DESC"), "Name", "Id")
            FillGroups()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        Finally
            loading = False
        End Try
    End Sub

    ''' <summary>The group list shows the groups used by the selected tournament's registrations.</summary>
    Private Sub FillGroups()
        cmbGroup.Items.Clear()
        cmbGroup.Items.Add("All groups")
        Dim tid As Integer? = UiHelper.ComboId(cmbTournament)
        If tid.HasValue Then
            Dim dt As DataTable = Db.Query(
                "SELECT DISTINCT group_name FROM tournament_teams " &
                "WHERE tournament_id = @t AND group_name IS NOT NULL AND group_name <> '' ORDER BY group_name",
                ("@t", tid.Value))
            For Each r As DataRow In dt.Rows
                cmbGroup.Items.Add(CStr(r("group_name")))
            Next
        End If
        cmbGroup.SelectedIndex = 0
    End Sub

    Private Sub cmbTournament_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbTournament.SelectedIndexChanged
        If loading Then Return
        Try
            FillGroups()
            dgvStandings.Rows.Clear()
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        Dim tid As Integer? = UiHelper.ComboId(cmbTournament)
        If Not tid.HasValue Then
            UiHelper.Warn("Select a tournament.")
            Return
        End If
        Dim grp As String = Nothing
        If cmbGroup.SelectedIndex > 0 Then grp = CStr(cmbGroup.SelectedItem)
        Try
            Dim dt As DataTable = Db.Standings(tid.Value, grp)
            dgvStandings.Rows.Clear()
            For Each r As DataRow In dt.Rows
                dgvStandings.Rows.Add(r("Pos"), r("Team"), r("P"), r("W"), r("D"), r("L"), r("GF"), r("GA"), r("GD"), r("Pts"))
            Next
            dgvStandings.ClearSelection()
            printer.Title = "Standings - " & cmbTournament.Text & If(grp Is Nothing, "", " (" & grp & ")")
        Catch ex As Exception
            UiHelper.ShowError(ex)
        End Try
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        UiHelper.ExportCsv(dgvStandings, "standings")
    End Sub

    Private Sub btnPrintPreview_Click(sender As Object, e As EventArgs) Handles btnPrintPreview.Click
        If dgvStandings.Rows.Count = 0 Then
            UiHelper.Warn("Load a table first.")
            Return
        End If
        printPreviewDialog1.WindowState = FormWindowState.Maximized
        printPreviewDialog1.ShowDialog(Me)
    End Sub

End Class
