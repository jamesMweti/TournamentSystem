Partial Class FrmDashboard
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlMain = New System.Windows.Forms.Panel()
        Me.pnlNavigation = New System.Windows.Forms.Panel()
        Me.lblWelcome = New System.Windows.Forms.Label()
        Me.lblSummary = New System.Windows.Forms.Label()
        Me.pnlCardTeams = New System.Windows.Forms.Panel()
        Me.lblTeamsCount = New System.Windows.Forms.Label()
        Me.lblTeamsCaption = New System.Windows.Forms.Label()
        Me.pnlCardTournaments = New System.Windows.Forms.Panel()
        Me.lblTournamentsCount = New System.Windows.Forms.Label()
        Me.lblTournamentsCaption = New System.Windows.Forms.Label()
        Me.pnlCardMatches = New System.Windows.Forms.Panel()
        Me.lblMatchesCount = New System.Windows.Forms.Label()
        Me.lblMatchesCaption = New System.Windows.Forms.Label()
        Me.lblUpcoming = New System.Windows.Forms.Label()
        Me.dgvUpcoming = New System.Windows.Forms.DataGridView()
        Me.btnUsers = New System.Windows.Forms.Button()
        Me.btnReports = New System.Windows.Forms.Button()
        Me.btnStandings = New System.Windows.Forms.Button()
        Me.btnEvents = New System.Windows.Forms.Button()
        Me.btnResults = New System.Windows.Forms.Button()
        Me.btnFixtures = New System.Windows.Forms.Button()
        Me.btnTournamentTeams = New System.Windows.Forms.Button()
        Me.btnTournaments = New System.Windows.Forms.Button()
        Me.btnVenues = New System.Windows.Forms.Button()
        Me.btnPlayers = New System.Windows.Forms.Button()
        Me.btnTeams = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.lblAppTitle = New System.Windows.Forms.Label()
        Me.colUpcomingTournament = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colUpcomingMatch = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colUpcomingKickOff = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colUpcomingVenue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colUpcomingStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SuspendLayout()
        Me.pnlMain.SuspendLayout()
        Me.pnlNavigation.SuspendLayout()
        Me.pnlCardTeams.SuspendLayout()
        Me.pnlCardTournaments.SuspendLayout()
        Me.pnlCardMatches.SuspendLayout()
        CType(Me.dgvUpcoming, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'pnlMain
        '
        Me.pnlMain.BackColor = System.Drawing.Color.White
        Me.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMain.Location = New System.Drawing.Point(190, 0)
        Me.pnlMain.Name = "pnlMain"
        Me.pnlMain.Size = New System.Drawing.Size(810, 620)
        Me.pnlMain.TabIndex = 0
        Me.pnlMain.Controls.Add(Me.lblWelcome)
        Me.pnlMain.Controls.Add(Me.lblSummary)
        Me.pnlMain.Controls.Add(Me.pnlCardTeams)
        Me.pnlMain.Controls.Add(Me.pnlCardTournaments)
        Me.pnlMain.Controls.Add(Me.pnlCardMatches)
        Me.pnlMain.Controls.Add(Me.lblUpcoming)
        Me.pnlMain.Controls.Add(Me.dgvUpcoming)
        '
        'pnlNavigation
        '
        Me.pnlNavigation.BackColor = System.Drawing.Color.MidnightBlue
        Me.pnlNavigation.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlNavigation.Location = New System.Drawing.Point(0, 0)
        Me.pnlNavigation.Name = "pnlNavigation"
        Me.pnlNavigation.Size = New System.Drawing.Size(190, 620)
        Me.pnlNavigation.TabIndex = 1
        Me.pnlNavigation.Controls.Add(Me.btnUsers)
        Me.pnlNavigation.Controls.Add(Me.btnReports)
        Me.pnlNavigation.Controls.Add(Me.btnStandings)
        Me.pnlNavigation.Controls.Add(Me.btnEvents)
        Me.pnlNavigation.Controls.Add(Me.btnResults)
        Me.pnlNavigation.Controls.Add(Me.btnFixtures)
        Me.pnlNavigation.Controls.Add(Me.btnTournamentTeams)
        Me.pnlNavigation.Controls.Add(Me.btnTournaments)
        Me.pnlNavigation.Controls.Add(Me.btnVenues)
        Me.pnlNavigation.Controls.Add(Me.btnPlayers)
        Me.pnlNavigation.Controls.Add(Me.btnTeams)
        Me.pnlNavigation.Controls.Add(Me.btnLogout)
        Me.pnlNavigation.Controls.Add(Me.lblAppTitle)
        '
        'lblWelcome
        '
        Me.lblWelcome.AutoSize = True
        Me.lblWelcome.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblWelcome.Text = "Dashboard"
        Me.lblWelcome.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblWelcome.Location = New System.Drawing.Point(20, 15)
        Me.lblWelcome.Name = "lblWelcome"
        Me.lblWelcome.Size = New System.Drawing.Size(65, 15)
        Me.lblWelcome.TabIndex = 0
        '
        'lblSummary
        '
        Me.lblSummary.AutoSize = True
        Me.lblSummary.ForeColor = System.Drawing.Color.DimGray
        Me.lblSummary.Text = "Summary of registered teams, active tournaments and matches played."
        Me.lblSummary.Location = New System.Drawing.Point(20, 48)
        Me.lblSummary.Name = "lblSummary"
        Me.lblSummary.Size = New System.Drawing.Size(448, 15)
        Me.lblSummary.TabIndex = 1
        '
        'pnlCardTeams
        '
        Me.pnlCardTeams.BackColor = System.Drawing.Color.WhiteSmoke
        Me.pnlCardTeams.Location = New System.Drawing.Point(20, 80)
        Me.pnlCardTeams.Name = "pnlCardTeams"
        Me.pnlCardTeams.Size = New System.Drawing.Size(220, 90)
        Me.pnlCardTeams.TabIndex = 2
        Me.pnlCardTeams.Controls.Add(Me.lblTeamsCount)
        Me.pnlCardTeams.Controls.Add(Me.lblTeamsCaption)
        '
        'lblTeamsCount
        '
        Me.lblTeamsCount.AutoSize = True
        Me.lblTeamsCount.ForeColor = System.Drawing.Color.SteelBlue
        Me.lblTeamsCount.Text = "0"
        Me.lblTeamsCount.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblTeamsCount.Location = New System.Drawing.Point(15, 10)
        Me.lblTeamsCount.Name = "lblTeamsCount"
        Me.lblTeamsCount.Size = New System.Drawing.Size(12, 15)
        Me.lblTeamsCount.TabIndex = 0
        '
        'lblTeamsCaption
        '
        Me.lblTeamsCaption.AutoSize = True
        Me.lblTeamsCaption.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblTeamsCaption.Text = "Registered teams"
        Me.lblTeamsCaption.Location = New System.Drawing.Point(17, 58)
        Me.lblTeamsCaption.Name = "lblTeamsCaption"
        Me.lblTeamsCaption.Size = New System.Drawing.Size(111, 15)
        Me.lblTeamsCaption.TabIndex = 1
        '
        'pnlCardTournaments
        '
        Me.pnlCardTournaments.BackColor = System.Drawing.Color.WhiteSmoke
        Me.pnlCardTournaments.Location = New System.Drawing.Point(255, 80)
        Me.pnlCardTournaments.Name = "pnlCardTournaments"
        Me.pnlCardTournaments.Size = New System.Drawing.Size(220, 90)
        Me.pnlCardTournaments.TabIndex = 3
        Me.pnlCardTournaments.Controls.Add(Me.lblTournamentsCount)
        Me.pnlCardTournaments.Controls.Add(Me.lblTournamentsCaption)
        '
        'lblTournamentsCount
        '
        Me.lblTournamentsCount.AutoSize = True
        Me.lblTournamentsCount.ForeColor = System.Drawing.Color.SteelBlue
        Me.lblTournamentsCount.Text = "0"
        Me.lblTournamentsCount.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblTournamentsCount.Location = New System.Drawing.Point(15, 10)
        Me.lblTournamentsCount.Name = "lblTournamentsCount"
        Me.lblTournamentsCount.Size = New System.Drawing.Size(12, 15)
        Me.lblTournamentsCount.TabIndex = 0
        '
        'lblTournamentsCaption
        '
        Me.lblTournamentsCaption.AutoSize = True
        Me.lblTournamentsCaption.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblTournamentsCaption.Text = "Active tournaments"
        Me.lblTournamentsCaption.Location = New System.Drawing.Point(17, 58)
        Me.lblTournamentsCaption.Name = "lblTournamentsCaption"
        Me.lblTournamentsCaption.Size = New System.Drawing.Size(124, 15)
        Me.lblTournamentsCaption.TabIndex = 1
        '
        'pnlCardMatches
        '
        Me.pnlCardMatches.BackColor = System.Drawing.Color.WhiteSmoke
        Me.pnlCardMatches.Location = New System.Drawing.Point(490, 80)
        Me.pnlCardMatches.Name = "pnlCardMatches"
        Me.pnlCardMatches.Size = New System.Drawing.Size(220, 90)
        Me.pnlCardMatches.TabIndex = 4
        Me.pnlCardMatches.Controls.Add(Me.lblMatchesCount)
        Me.pnlCardMatches.Controls.Add(Me.lblMatchesCaption)
        '
        'lblMatchesCount
        '
        Me.lblMatchesCount.AutoSize = True
        Me.lblMatchesCount.ForeColor = System.Drawing.Color.SteelBlue
        Me.lblMatchesCount.Text = "0"
        Me.lblMatchesCount.Font = New System.Drawing.Font("Segoe UI", 22.0!, System.Drawing.FontStyle.Bold)
        Me.lblMatchesCount.Location = New System.Drawing.Point(15, 10)
        Me.lblMatchesCount.Name = "lblMatchesCount"
        Me.lblMatchesCount.Size = New System.Drawing.Size(12, 15)
        Me.lblMatchesCount.TabIndex = 0
        '
        'lblMatchesCaption
        '
        Me.lblMatchesCaption.AutoSize = True
        Me.lblMatchesCaption.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblMatchesCaption.Text = "Matches played"
        Me.lblMatchesCaption.Location = New System.Drawing.Point(17, 58)
        Me.lblMatchesCaption.Name = "lblMatchesCaption"
        Me.lblMatchesCaption.Size = New System.Drawing.Size(98, 15)
        Me.lblMatchesCaption.TabIndex = 1
        '
        'lblUpcoming
        '
        Me.lblUpcoming.AutoSize = True
        Me.lblUpcoming.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblUpcoming.Text = "UPCOMING FIXTURES"
        Me.lblUpcoming.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblUpcoming.Location = New System.Drawing.Point(20, 190)
        Me.lblUpcoming.Name = "lblUpcoming"
        Me.lblUpcoming.Size = New System.Drawing.Size(118, 15)
        Me.lblUpcoming.TabIndex = 5
        '
        'dgvUpcoming
        '
        Me.dgvUpcoming.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.dgvUpcoming.AllowUserToAddRows = False
        Me.dgvUpcoming.AllowUserToDeleteRows = False
        Me.dgvUpcoming.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvUpcoming.BackgroundColor = System.Drawing.Color.White
        Me.dgvUpcoming.MultiSelect = False
        Me.dgvUpcoming.ReadOnly = True
        Me.dgvUpcoming.RowHeadersVisible = False
        Me.dgvUpcoming.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvUpcoming.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colUpcomingTournament, Me.colUpcomingMatch, Me.colUpcomingKickOff, Me.colUpcomingVenue, Me.colUpcomingStatus})
        Me.dgvUpcoming.Location = New System.Drawing.Point(20, 215)
        Me.dgvUpcoming.Name = "dgvUpcoming"
        Me.dgvUpcoming.Size = New System.Drawing.Size(770, 370)
        Me.dgvUpcoming.TabIndex = 6
        '
        'btnUsers
        '
        Me.btnUsers.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnUsers.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnUsers.FlatAppearance.BorderSize = 0
        Me.btnUsers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue
        Me.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUsers.ForeColor = System.Drawing.Color.White
        Me.btnUsers.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.btnUsers.Text = "Users"
        Me.btnUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUsers.UseVisualStyleBackColor = False
        Me.btnUsers.Location = New System.Drawing.Point(0, 440)
        Me.btnUsers.Name = "btnUsers"
        Me.btnUsers.Size = New System.Drawing.Size(190, 38)
        Me.btnUsers.TabIndex = 0
        '
        'btnReports
        '
        Me.btnReports.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnReports.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnReports.FlatAppearance.BorderSize = 0
        Me.btnReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue
        Me.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnReports.ForeColor = System.Drawing.Color.White
        Me.btnReports.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.btnReports.Text = "Reports"
        Me.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnReports.UseVisualStyleBackColor = False
        Me.btnReports.Location = New System.Drawing.Point(0, 402)
        Me.btnReports.Name = "btnReports"
        Me.btnReports.Size = New System.Drawing.Size(190, 38)
        Me.btnReports.TabIndex = 1
        '
        'btnStandings
        '
        Me.btnStandings.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnStandings.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnStandings.FlatAppearance.BorderSize = 0
        Me.btnStandings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue
        Me.btnStandings.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStandings.ForeColor = System.Drawing.Color.White
        Me.btnStandings.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.btnStandings.Text = "Standings"
        Me.btnStandings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnStandings.UseVisualStyleBackColor = False
        Me.btnStandings.Location = New System.Drawing.Point(0, 364)
        Me.btnStandings.Name = "btnStandings"
        Me.btnStandings.Size = New System.Drawing.Size(190, 38)
        Me.btnStandings.TabIndex = 2
        '
        'btnEvents
        '
        Me.btnEvents.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnEvents.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnEvents.FlatAppearance.BorderSize = 0
        Me.btnEvents.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue
        Me.btnEvents.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEvents.ForeColor = System.Drawing.Color.White
        Me.btnEvents.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.btnEvents.Text = "Match Events"
        Me.btnEvents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnEvents.UseVisualStyleBackColor = False
        Me.btnEvents.Location = New System.Drawing.Point(0, 326)
        Me.btnEvents.Name = "btnEvents"
        Me.btnEvents.Size = New System.Drawing.Size(190, 38)
        Me.btnEvents.TabIndex = 3
        '
        'btnResults
        '
        Me.btnResults.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnResults.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnResults.FlatAppearance.BorderSize = 0
        Me.btnResults.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue
        Me.btnResults.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnResults.ForeColor = System.Drawing.Color.White
        Me.btnResults.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.btnResults.Text = "Results"
        Me.btnResults.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnResults.UseVisualStyleBackColor = False
        Me.btnResults.Location = New System.Drawing.Point(0, 288)
        Me.btnResults.Name = "btnResults"
        Me.btnResults.Size = New System.Drawing.Size(190, 38)
        Me.btnResults.TabIndex = 4
        '
        'btnFixtures
        '
        Me.btnFixtures.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnFixtures.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnFixtures.FlatAppearance.BorderSize = 0
        Me.btnFixtures.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue
        Me.btnFixtures.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFixtures.ForeColor = System.Drawing.Color.White
        Me.btnFixtures.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.btnFixtures.Text = "Fixtures"
        Me.btnFixtures.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnFixtures.UseVisualStyleBackColor = False
        Me.btnFixtures.Location = New System.Drawing.Point(0, 250)
        Me.btnFixtures.Name = "btnFixtures"
        Me.btnFixtures.Size = New System.Drawing.Size(190, 38)
        Me.btnFixtures.TabIndex = 5
        '
        'btnTournamentTeams
        '
        Me.btnTournamentTeams.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnTournamentTeams.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnTournamentTeams.FlatAppearance.BorderSize = 0
        Me.btnTournamentTeams.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue
        Me.btnTournamentTeams.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTournamentTeams.ForeColor = System.Drawing.Color.White
        Me.btnTournamentTeams.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.btnTournamentTeams.Text = "Registrations"
        Me.btnTournamentTeams.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTournamentTeams.UseVisualStyleBackColor = False
        Me.btnTournamentTeams.Location = New System.Drawing.Point(0, 212)
        Me.btnTournamentTeams.Name = "btnTournamentTeams"
        Me.btnTournamentTeams.Size = New System.Drawing.Size(190, 38)
        Me.btnTournamentTeams.TabIndex = 6
        '
        'btnTournaments
        '
        Me.btnTournaments.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnTournaments.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnTournaments.FlatAppearance.BorderSize = 0
        Me.btnTournaments.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue
        Me.btnTournaments.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTournaments.ForeColor = System.Drawing.Color.White
        Me.btnTournaments.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.btnTournaments.Text = "Tournaments"
        Me.btnTournaments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTournaments.UseVisualStyleBackColor = False
        Me.btnTournaments.Location = New System.Drawing.Point(0, 174)
        Me.btnTournaments.Name = "btnTournaments"
        Me.btnTournaments.Size = New System.Drawing.Size(190, 38)
        Me.btnTournaments.TabIndex = 7
        '
        'btnVenues
        '
        Me.btnVenues.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnVenues.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnVenues.FlatAppearance.BorderSize = 0
        Me.btnVenues.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue
        Me.btnVenues.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnVenues.ForeColor = System.Drawing.Color.White
        Me.btnVenues.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.btnVenues.Text = "Venues"
        Me.btnVenues.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnVenues.UseVisualStyleBackColor = False
        Me.btnVenues.Location = New System.Drawing.Point(0, 136)
        Me.btnVenues.Name = "btnVenues"
        Me.btnVenues.Size = New System.Drawing.Size(190, 38)
        Me.btnVenues.TabIndex = 8
        '
        'btnPlayers
        '
        Me.btnPlayers.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnPlayers.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnPlayers.FlatAppearance.BorderSize = 0
        Me.btnPlayers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue
        Me.btnPlayers.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPlayers.ForeColor = System.Drawing.Color.White
        Me.btnPlayers.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.btnPlayers.Text = "Players"
        Me.btnPlayers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPlayers.UseVisualStyleBackColor = False
        Me.btnPlayers.Location = New System.Drawing.Point(0, 98)
        Me.btnPlayers.Name = "btnPlayers"
        Me.btnPlayers.Size = New System.Drawing.Size(190, 38)
        Me.btnPlayers.TabIndex = 9
        '
        'btnTeams
        '
        Me.btnTeams.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnTeams.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnTeams.FlatAppearance.BorderSize = 0
        Me.btnTeams.FlatAppearance.MouseOverBackColor = System.Drawing.Color.RoyalBlue
        Me.btnTeams.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTeams.ForeColor = System.Drawing.Color.White
        Me.btnTeams.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.btnTeams.Text = "Teams"
        Me.btnTeams.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnTeams.UseVisualStyleBackColor = False
        Me.btnTeams.Location = New System.Drawing.Point(0, 60)
        Me.btnTeams.Name = "btnTeams"
        Me.btnTeams.Size = New System.Drawing.Size(190, 38)
        Me.btnTeams.TabIndex = 10
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.MidnightBlue
        Me.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Firebrick
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.ForeColor = System.Drawing.Color.White
        Me.btnLogout.Padding = New System.Windows.Forms.Padding(15, 0, 0, 0)
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLogout.UseVisualStyleBackColor = False
        Me.btnLogout.Location = New System.Drawing.Point(0, 0)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(190, 38)
        Me.btnLogout.TabIndex = 11
        '
        'lblAppTitle
        '
        Me.lblAppTitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblAppTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblAppTitle.ForeColor = System.Drawing.Color.White
        Me.lblAppTitle.AutoSize = False
        Me.lblAppTitle.Text = "TOURNAMENT MANAGER"
        Me.lblAppTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblAppTitle.Location = New System.Drawing.Point(0, 0)
        Me.lblAppTitle.Name = "lblAppTitle"
        Me.lblAppTitle.Size = New System.Drawing.Size(190, 60)
        Me.lblAppTitle.TabIndex = 12
        '
        'colUpcomingTournament
        '
        Me.colUpcomingTournament.HeaderText = "TOURNAMENT"
        Me.colUpcomingTournament.Name = "colUpcomingTournament"
        Me.colUpcomingTournament.ReadOnly = True
        '
        'colUpcomingMatch
        '
        Me.colUpcomingMatch.HeaderText = "MATCH"
        Me.colUpcomingMatch.Name = "colUpcomingMatch"
        Me.colUpcomingMatch.ReadOnly = True
        '
        'colUpcomingKickOff
        '
        Me.colUpcomingKickOff.HeaderText = "KICK-OFF"
        Me.colUpcomingKickOff.Name = "colUpcomingKickOff"
        Me.colUpcomingKickOff.ReadOnly = True
        '
        'colUpcomingVenue
        '
        Me.colUpcomingVenue.HeaderText = "VENUE"
        Me.colUpcomingVenue.Name = "colUpcomingVenue"
        Me.colUpcomingVenue.ReadOnly = True
        '
        'colUpcomingStatus
        '
        Me.colUpcomingStatus.HeaderText = "STATUS"
        Me.colUpcomingStatus.Name = "colUpcomingStatus"
        Me.colUpcomingStatus.ReadOnly = True
        '
        'FrmDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1000, 620)
        Me.Controls.Add(Me.pnlMain)
        Me.Controls.Add(Me.pnlNavigation)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "FrmDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tournament Manager - Dashboard"
        Me.MinimumSize = New System.Drawing.Size(800, 500)
        Me.pnlMain.ResumeLayout(False)
        Me.pnlMain.PerformLayout()
        Me.pnlNavigation.ResumeLayout(False)
        Me.pnlNavigation.PerformLayout()
        Me.pnlCardTeams.ResumeLayout(False)
        Me.pnlCardTeams.PerformLayout()
        Me.pnlCardTournaments.ResumeLayout(False)
        Me.pnlCardTournaments.PerformLayout()
        Me.pnlCardMatches.ResumeLayout(False)
        Me.pnlCardMatches.PerformLayout()
        CType(Me.dgvUpcoming, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlMain As System.Windows.Forms.Panel
    Friend WithEvents pnlNavigation As System.Windows.Forms.Panel
    Friend WithEvents lblWelcome As System.Windows.Forms.Label
    Friend WithEvents lblSummary As System.Windows.Forms.Label
    Friend WithEvents pnlCardTeams As System.Windows.Forms.Panel
    Friend WithEvents lblTeamsCount As System.Windows.Forms.Label
    Friend WithEvents lblTeamsCaption As System.Windows.Forms.Label
    Friend WithEvents pnlCardTournaments As System.Windows.Forms.Panel
    Friend WithEvents lblTournamentsCount As System.Windows.Forms.Label
    Friend WithEvents lblTournamentsCaption As System.Windows.Forms.Label
    Friend WithEvents pnlCardMatches As System.Windows.Forms.Panel
    Friend WithEvents lblMatchesCount As System.Windows.Forms.Label
    Friend WithEvents lblMatchesCaption As System.Windows.Forms.Label
    Friend WithEvents lblUpcoming As System.Windows.Forms.Label
    Friend WithEvents dgvUpcoming As System.Windows.Forms.DataGridView
    Friend WithEvents btnUsers As System.Windows.Forms.Button
    Friend WithEvents btnReports As System.Windows.Forms.Button
    Friend WithEvents btnStandings As System.Windows.Forms.Button
    Friend WithEvents btnEvents As System.Windows.Forms.Button
    Friend WithEvents btnResults As System.Windows.Forms.Button
    Friend WithEvents btnFixtures As System.Windows.Forms.Button
    Friend WithEvents btnTournamentTeams As System.Windows.Forms.Button
    Friend WithEvents btnTournaments As System.Windows.Forms.Button
    Friend WithEvents btnVenues As System.Windows.Forms.Button
    Friend WithEvents btnPlayers As System.Windows.Forms.Button
    Friend WithEvents btnTeams As System.Windows.Forms.Button
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents lblAppTitle As System.Windows.Forms.Label
    Friend WithEvents colUpcomingTournament As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colUpcomingMatch As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colUpcomingKickOff As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colUpcomingVenue As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colUpcomingStatus As System.Windows.Forms.DataGridViewTextBoxColumn

End Class
