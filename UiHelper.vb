Imports System.Data
Imports System.IO
Imports System.Linq
Imports System.Text
Imports System.Windows.Forms

Module UiHelper

    ''' <summary>Resets text boxes, combo boxes, numeric boxes and date pickers on a form.</summary>
    Public Sub ClearInputs(parent As Control)
        For Each c As Control In parent.Controls
            If TypeOf c Is TextBox Then
                DirectCast(c, TextBox).Clear()
            ElseIf TypeOf c Is ComboBox Then
                DirectCast(c, ComboBox).SelectedIndex = -1
            ElseIf TypeOf c Is NumericUpDown Then
                Dim n As NumericUpDown = DirectCast(c, NumericUpDown)
                n.Value = n.Minimum
            ElseIf TypeOf c Is DateTimePicker Then
                DirectCast(c, DateTimePicker).Value = DateTime.Now
            ElseIf TypeOf c Is DataGridView Then
                ' leave grids alone
            ElseIf c.HasChildren Then
                ClearInputs(c)
            End If
        Next
    End Sub

    ' ---- messages ------------------------------------------------------
    Public Sub Warn(text As String)
        MessageBox.Show(text, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Public Sub Info(text As String)
        MessageBox.Show(text, "Football Tournament Manager", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Public Sub ShowError(ex As Exception)
        MessageBox.Show(Db.Describe(ex), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Public Function Confirm(text As String) As Boolean
        Return MessageBox.Show(text, "Please confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes
    End Function

    ' ---- data helpers --------------------------------------------------
    ''' <summary>Fills the grid's designer-defined columns. If the table has one extra leading column it is stored as the row Tag (the record id).</summary>
    Public Sub LoadGrid(dgv As DataGridView, dt As DataTable)
        dgv.Rows.Clear()
        Dim offset As Integer = Math.Max(0, dt.Columns.Count - dgv.Columns.Count)
        For Each r As DataRow In dt.Rows
            Dim items As Object() = r.ItemArray
            Dim values(dgv.Columns.Count - 1) As Object
            For i As Integer = 0 To dgv.Columns.Count - 1
                values(i) = items(i + offset)
            Next
            Dim idx As Integer = dgv.Rows.Add(values)
            If offset = 1 Then dgv.Rows(idx).Tag = items(0)
        Next
        dgv.ClearSelection()
    End Sub

    Public Sub FillCombo(cmb As ComboBox, dt As DataTable, displayMember As String, valueMember As String)
        cmb.DataSource = Nothing
        cmb.DisplayMember = displayMember
        cmb.ValueMember = valueMember
        cmb.DataSource = dt
        cmb.SelectedIndex = -1
    End Sub

    ''' <summary>The selected value of a bound combo box, or Nothing when nothing is selected.</summary>
    Public Function ComboId(cmb As ComboBox) As Integer?
        If cmb.SelectedIndex < 0 OrElse cmb.SelectedValue Is Nothing Then Return Nothing
        Return Convert.ToInt32(cmb.SelectedValue)
    End Function

    Public Function Str(value As Object) As String
        If value Is Nothing OrElse IsDBNull(value) Then Return ""
        Return value.ToString()
    End Function

    ' ---- export --------------------------------------------------------
    Private Function CsvCell(value As Object) As String
        Dim text As String = Str(value)
        If text.Length > 0 AndAlso (text(0) = "="c OrElse text(0) = "@"c) Then text = "'" & text
        Return """" & text.Replace("""", """""") & """"
    End Function

    Public Sub ExportCsv(dgv As DataGridView, defaultName As String)
        If dgv.Rows.Count = 0 Then
            Warn("There is nothing to export.")
            Return
        End If
        Using dlg As New SaveFileDialog()
            dlg.Filter = "CSV file (*.csv)|*.csv"
            dlg.FileName = defaultName & ".csv"
            If dlg.ShowDialog() <> DialogResult.OK Then Return
            Dim sb As New StringBuilder()
            sb.AppendLine(String.Join(",", dgv.Columns.Cast(Of DataGridViewColumn)().Select(Function(c) CsvCell(c.HeaderText))))
            For Each row As DataGridViewRow In dgv.Rows
                sb.AppendLine(String.Join(",", row.Cells.Cast(Of DataGridViewCell)().Select(Function(c) CsvCell(c.Value))))
            Next
            File.WriteAllText(dlg.FileName, sb.ToString(), New UTF8Encoding(True))
        End Using
        Info("Report exported.")
    End Sub

End Module
