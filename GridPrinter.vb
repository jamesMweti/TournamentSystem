Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Windows.Forms

''' <summary>Prints the contents of a DataGridView through a PrintDocument (used by Standings and Reports).</summary>
Public Class GridPrinter

    Private ReadOnly _grid As DataGridView
    Private _row As Integer

    Public Property Title As String

    Public Sub New(grid As DataGridView, title As String)
        _grid = grid
        Me.Title = title
    End Sub

    Public Sub Attach(doc As PrintDocument)
        AddHandler doc.BeginPrint, AddressOf OnBeginPrint
        AddHandler doc.PrintPage, AddressOf OnPrintPage
    End Sub

    Private Sub OnBeginPrint(sender As Object, e As PrintEventArgs)
        _row = 0
    End Sub

    Private Sub OnPrintPage(sender As Object, e As PrintPageEventArgs)
        Dim g As Graphics = e.Graphics
        Dim left As Single = e.MarginBounds.Left
        Dim y As Single = e.MarginBounds.Top
        Dim colCount As Integer = Math.Max(1, _grid.Columns.Count)
        Dim colWidth As Single = e.MarginBounds.Width / colCount

        Using titleFont As New Font("Segoe UI", 14, FontStyle.Bold),
              headFont As New Font("Segoe UI", 9, FontStyle.Bold),
              bodyFont As New Font("Segoe UI", 9)

            If _row = 0 Then
                g.DrawString(Title, titleFont, Brushes.Black, left, y)
                y += titleFont.GetHeight(g) + 10
            End If

            Dim rowH As Single = bodyFont.GetHeight(g) + 6
            For c As Integer = 0 To _grid.Columns.Count - 1
                g.DrawString(_grid.Columns(c).HeaderText, headFont, Brushes.Black,
                             New RectangleF(left + c * colWidth, y, colWidth - 4, rowH))
            Next
            y += rowH
            g.DrawLine(Pens.Black, left, y - 2, left + e.MarginBounds.Width, y - 2)

            While _row < _grid.Rows.Count
                If y + rowH > e.MarginBounds.Bottom Then
                    e.HasMorePages = True
                    Return
                End If
                For c As Integer = 0 To _grid.Columns.Count - 1
                    Dim v As Object = _grid.Rows(_row).Cells(c).Value
                    g.DrawString(UiHelper.Str(v), bodyFont, Brushes.Black,
                                 New RectangleF(left + c * colWidth, y, colWidth - 4, rowH))
                Next
                y += rowH
                _row += 1
            End While
            e.HasMorePages = False
        End Using
    End Sub

End Class
