Partial Class FrmTournamentTeams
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
        Me.lblHeading = New System.Windows.Forms.Label()
        Me.lblTournament = New System.Windows.Forms.Label()
        Me.cmbTournament = New System.Windows.Forms.ComboBox()
        Me.lblTeam = New System.Windows.Forms.Label()
        Me.cmbTeam = New System.Windows.Forms.ComboBox()
        Me.lblGroup = New System.Windows.Forms.Label()
        Me.txtGroup = New System.Windows.Forms.TextBox()
        Me.btnAddTeam = New System.Windows.Forms.Button()
        Me.btnRemoveTeam = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.dgvTournamentTeams = New System.Windows.Forms.DataGridView()
        Me.colTournamentTeamsTournament = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTournamentTeamsTeam = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTournamentTeamsGroup = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTournamentTeamsRegDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SuspendLayout()
        CType(Me.dgvTournamentTeams, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblHeading.Text = "Tournament Team Registration"
        Me.lblHeading.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeading.Location = New System.Drawing.Point(20, 15)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(190, 15)
        Me.lblHeading.TabIndex = 0
        '
        'lblTournament
        '
        Me.lblTournament.AutoSize = True
        Me.lblTournament.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblTournament.Text = "Tournament:"
        Me.lblTournament.Location = New System.Drawing.Point(20, 63)
        Me.lblTournament.Name = "lblTournament"
        Me.lblTournament.Size = New System.Drawing.Size(78, 15)
        Me.lblTournament.TabIndex = 1
        '
        'cmbTournament
        '
        Me.cmbTournament.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTournament.FormattingEnabled = True
        Me.cmbTournament.Location = New System.Drawing.Point(150, 60)
        Me.cmbTournament.Name = "cmbTournament"
        Me.cmbTournament.Size = New System.Drawing.Size(240, 23)
        Me.cmbTournament.TabIndex = 2
        '
        'lblTeam
        '
        Me.lblTeam.AutoSize = True
        Me.lblTeam.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblTeam.Text = "Team:"
        Me.lblTeam.Location = New System.Drawing.Point(20, 99)
        Me.lblTeam.Name = "lblTeam"
        Me.lblTeam.Size = New System.Drawing.Size(39, 15)
        Me.lblTeam.TabIndex = 3
        '
        'cmbTeam
        '
        Me.cmbTeam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTeam.FormattingEnabled = True
        Me.cmbTeam.Location = New System.Drawing.Point(150, 96)
        Me.cmbTeam.Name = "cmbTeam"
        Me.cmbTeam.Size = New System.Drawing.Size(240, 23)
        Me.cmbTeam.TabIndex = 4
        '
        'lblGroup
        '
        Me.lblGroup.AutoSize = True
        Me.lblGroup.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblGroup.Text = "Group:"
        Me.lblGroup.Location = New System.Drawing.Point(20, 135)
        Me.lblGroup.Name = "lblGroup"
        Me.lblGroup.Size = New System.Drawing.Size(45, 15)
        Me.lblGroup.TabIndex = 5
        '
        'txtGroup
        '
        Me.txtGroup.MaxLength = 20
        Me.txtGroup.Location = New System.Drawing.Point(150, 132)
        Me.txtGroup.Name = "txtGroup"
        Me.txtGroup.Size = New System.Drawing.Size(120, 23)
        Me.txtGroup.TabIndex = 6
        '
        'btnAddTeam
        '
        Me.btnAddTeam.Text = "Add Team"
        Me.btnAddTeam.UseVisualStyleBackColor = True
        Me.btnAddTeam.Location = New System.Drawing.Point(150, 168)
        Me.btnAddTeam.Name = "btnAddTeam"
        Me.btnAddTeam.Size = New System.Drawing.Size(110, 30)
        Me.btnAddTeam.TabIndex = 7
        '
        'btnRemoveTeam
        '
        Me.btnRemoveTeam.Text = "Remove Team"
        Me.btnRemoveTeam.UseVisualStyleBackColor = True
        Me.btnRemoveTeam.Location = New System.Drawing.Point(270, 168)
        Me.btnRemoveTeam.Name = "btnRemoveTeam"
        Me.btnRemoveTeam.Size = New System.Drawing.Size(110, 30)
        Me.btnRemoveTeam.TabIndex = 8
        '
        'btnClear
        '
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        Me.btnClear.Location = New System.Drawing.Point(390, 168)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(100, 30)
        Me.btnClear.TabIndex = 9
        '
        'dgvTournamentTeams
        '
        Me.dgvTournamentTeams.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.dgvTournamentTeams.AllowUserToAddRows = False
        Me.dgvTournamentTeams.AllowUserToDeleteRows = False
        Me.dgvTournamentTeams.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTournamentTeams.BackgroundColor = System.Drawing.Color.White
        Me.dgvTournamentTeams.MultiSelect = False
        Me.dgvTournamentTeams.ReadOnly = True
        Me.dgvTournamentTeams.RowHeadersVisible = False
        Me.dgvTournamentTeams.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTournamentTeams.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colTournamentTeamsTournament, Me.colTournamentTeamsTeam, Me.colTournamentTeamsGroup, Me.colTournamentTeamsRegDate})
        Me.dgvTournamentTeams.Location = New System.Drawing.Point(20, 213)
        Me.dgvTournamentTeams.Name = "dgvTournamentTeams"
        Me.dgvTournamentTeams.Size = New System.Drawing.Size(704, 230)
        Me.dgvTournamentTeams.TabIndex = 10
        '
        'colTournamentTeamsTournament
        '
        Me.colTournamentTeamsTournament.HeaderText = "TOURNAMENT"
        Me.colTournamentTeamsTournament.Name = "colTournamentTeamsTournament"
        Me.colTournamentTeamsTournament.ReadOnly = True
        '
        'colTournamentTeamsTeam
        '
        Me.colTournamentTeamsTeam.HeaderText = "TEAM"
        Me.colTournamentTeamsTeam.Name = "colTournamentTeamsTeam"
        Me.colTournamentTeamsTeam.ReadOnly = True
        '
        'colTournamentTeamsGroup
        '
        Me.colTournamentTeamsGroup.HeaderText = "GROUP"
        Me.colTournamentTeamsGroup.Name = "colTournamentTeamsGroup"
        Me.colTournamentTeamsGroup.ReadOnly = True
        '
        'colTournamentTeamsRegDate
        '
        Me.colTournamentTeamsRegDate.HeaderText = "REG. DATE"
        Me.colTournamentTeamsRegDate.Name = "colTournamentTeamsRegDate"
        Me.colTournamentTeamsRegDate.ReadOnly = True
        '
        'FrmTournamentTeams
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(760, 468)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.lblTournament)
        Me.Controls.Add(Me.cmbTournament)
        Me.Controls.Add(Me.lblTeam)
        Me.Controls.Add(Me.cmbTeam)
        Me.Controls.Add(Me.lblGroup)
        Me.Controls.Add(Me.txtGroup)
        Me.Controls.Add(Me.btnAddTeam)
        Me.Controls.Add(Me.btnRemoveTeam)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.dgvTournamentTeams)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "FrmTournamentTeams"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tournament Team Registration"
        CType(Me.dgvTournamentTeams, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As System.Windows.Forms.Label
    Friend WithEvents lblTournament As System.Windows.Forms.Label
    Friend WithEvents cmbTournament As System.Windows.Forms.ComboBox
    Friend WithEvents lblTeam As System.Windows.Forms.Label
    Friend WithEvents cmbTeam As System.Windows.Forms.ComboBox
    Friend WithEvents lblGroup As System.Windows.Forms.Label
    Friend WithEvents txtGroup As System.Windows.Forms.TextBox
    Friend WithEvents btnAddTeam As System.Windows.Forms.Button
    Friend WithEvents btnRemoveTeam As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents dgvTournamentTeams As System.Windows.Forms.DataGridView
    Friend WithEvents colTournamentTeamsTournament As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTournamentTeamsTeam As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTournamentTeamsGroup As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTournamentTeamsRegDate As System.Windows.Forms.DataGridViewTextBoxColumn

End Class
