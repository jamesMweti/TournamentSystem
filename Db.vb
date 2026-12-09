Imports System.Data
Imports System.IO
Imports MySql.Data.MySqlClient

''' <summary>Shared database access. Every statement uses parameters, never string concatenation of user input.</summary>
Public Module Db

    Private _connectionString As String

    Public ReadOnly Property ConnectionString As String
        Get
            If _connectionString Is Nothing Then
                Dim cfgPath As String = System.IO.Path.Combine(AppContext.BaseDirectory, "connection.txt")
                If Not File.Exists(cfgPath) Then
                    Throw New FileNotFoundException("connection.txt was not found next to the application.", cfgPath)
                End If
                For Each line As String In File.ReadAllLines(cfgPath)
                    Dim t As String = line.Trim()
                    If t <> "" AndAlso Not t.StartsWith("#") Then
                        _connectionString = t
                        Exit For
                    End If
                Next
                If _connectionString Is Nothing Then
                    Throw New InvalidOperationException("connection.txt is empty.")
                End If
            End If
            Return _connectionString
        End Get
    End Property

    Private Function OpenConnection() As MySqlConnection
        Dim cn As New MySqlConnection(ConnectionString)
        cn.Open()
        Return cn
    End Function

    Private Sub AddParams(cmd As MySqlCommand, args() As (String, Object))
        For Each a As (String, Object) In args
            cmd.Parameters.AddWithValue(a.Item1, If(a.Item2, DBNull.Value))
        Next
    End Sub

    Public Function Query(sql As String, ParamArray args() As (String, Object)) As DataTable
        Using cn As MySqlConnection = OpenConnection()
            Using cmd As New MySqlCommand(sql, cn)
                AddParams(cmd, args)
                Using da As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    Return dt
                End Using
            End Using
        End Using
    End Function

    Public Function Execute(sql As String, ParamArray args() As (String, Object)) As Integer
        Using cn As MySqlConnection = OpenConnection()
            Using cmd As New MySqlCommand(sql, cn)
                AddParams(cmd, args)
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Function Scalar(sql As String, ParamArray args() As (String, Object)) As Object
        Using cn As MySqlConnection = OpenConnection()
            Using cmd As New MySqlCommand(sql, cn)
                AddParams(cmd, args)
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    ''' <summary>Trimmed text, or Nothing (stored as NULL) when blank.</summary>
    Public Function Blank(text As String) As Object
        Dim t As String = If(text, "").Trim()
        If t = "" Then Return Nothing
        Return t
    End Function

    Public Function IsDuplicate(ex As Exception) As Boolean
        Dim mex As MySqlException = TryCast(ex, MySqlException)
        Return mex IsNot Nothing AndAlso mex.Number = 1062
    End Function

    Public Function Describe(ex As Exception) As String
        Dim mex As MySqlException = TryCast(ex, MySqlException)
        If mex IsNot Nothing Then
            Select Case mex.Number
                Case 1062
                    Return "That record already exists (duplicate value)."
                Case 1451
                    Return "This record is used elsewhere and cannot be deleted."
                Case 1452
                    Return "A related record (team, venue, tournament...) no longer exists."
                Case 3819, 4025
                    Return "A value breaks a data rule (for example a team playing itself)."
                Case 0, 1042, 1045, 1049
                    Return "Cannot connect to the database. Check connection.txt and that MySQL is running. (" & ex.Message & ")"
            End Select
        End If
        If TypeOf ex Is FileNotFoundException OrElse TypeOf ex Is InvalidOperationException Then
            Return ex.Message
        End If
        Return "Database error: " & ex.Message
    End Function

    ''' <summary>League table calculated from played fixtures (points, then goal difference, then goals scored).</summary>
    Public Function Standings(tournamentId As Integer, groupName As String) As DataTable
        Dim sql As String =
            "SELECT t.team_name AS Team, " &
            "COUNT(m.fixture_id) AS P, " &
            "CAST(COALESCE(SUM(m.gf > m.ga), 0) AS SIGNED) AS W, " &
            "CAST(COALESCE(SUM(m.gf = m.ga), 0) AS SIGNED) AS D, " &
            "CAST(COALESCE(SUM(m.gf < m.ga), 0) AS SIGNED) AS L, " &
            "CAST(COALESCE(SUM(m.gf), 0) AS SIGNED) AS GF, " &
            "CAST(COALESCE(SUM(m.ga), 0) AS SIGNED) AS GA, " &
            "CAST(COALESCE(SUM(m.gf), 0) - COALESCE(SUM(m.ga), 0) AS SIGNED) AS GD, " &
            "CAST(COALESCE(SUM(m.gf > m.ga), 0) * 3 + COALESCE(SUM(m.gf = m.ga), 0) AS SIGNED) AS Pts " &
            "FROM tournament_teams tt " &
            "JOIN teams t ON t.team_id = tt.team_id " &
            "LEFT JOIN (" &
            "  SELECT tournament_id, home_team_id AS team_id, fixture_id, home_score AS gf, away_score AS ga " &
            "  FROM fixtures WHERE status = 'Played' AND home_score IS NOT NULL AND away_score IS NOT NULL " &
            "  UNION ALL " &
            "  SELECT tournament_id, away_team_id, fixture_id, away_score, home_score " &
            "  FROM fixtures WHERE status = 'Played' AND home_score IS NOT NULL AND away_score IS NOT NULL" &
            ") m ON m.team_id = tt.team_id AND m.tournament_id = tt.tournament_id " &
            "WHERE tt.tournament_id = @t AND (@g IS NULL OR tt.group_name = @g) " &
            "GROUP BY t.team_id, t.team_name " &
            "ORDER BY Pts DESC, GD DESC, GF DESC, Team"
        Dim dt As DataTable = Query(sql, ("@t", tournamentId), ("@g", groupName))
        Dim pos As DataColumn = dt.Columns.Add("Pos", GetType(Integer))
        pos.SetOrdinal(0)
        For i As Integer = 0 To dt.Rows.Count - 1
            dt.Rows(i)("Pos") = i + 1
        Next
        Return dt
    End Function

End Module
