Partial Class FrmFixtures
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
        Me.lblHomeTeam = New System.Windows.Forms.Label()
        Me.cmbHomeTeam = New System.Windows.Forms.ComboBox()
        Me.lblAwayTeam = New System.Windows.Forms.Label()
        Me.cmbAwayTeam = New System.Windows.Forms.ComboBox()
        Me.lblKickoff = New System.Windows.Forms.Label()
        Me.dtpKickoff = New System.Windows.Forms.DateTimePicker()
        Me.lblVenue = New System.Windows.Forms.Label()
        Me.cmbVenue = New System.Windows.Forms.ComboBox()
        Me.btnCreateFixture = New System.Windows.Forms.Button()
        Me.btnUpdateFixture = New System.Windows.Forms.Button()
        Me.btnCancel = New System.Windows.Forms.Button()
        Me.dgvFixtures = New System.Windows.Forms.DataGridView()
        Me.colFixturesHomeTeam = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFixturesAwayTeam = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFixturesDate = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFixturesVenue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colFixturesStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SuspendLayout()
        CType(Me.dgvFixtures, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblHeading.Text = "Fixture Management"
        Me.lblHeading.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeading.Location = New System.Drawing.Point(20, 15)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(124, 15)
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
        Me.cmbTournament.Size = New System.Drawing.Size(220, 23)
        Me.cmbTournament.TabIndex = 2
        '
        'lblHomeTeam
        '
        Me.lblHomeTeam.AutoSize = True
        Me.lblHomeTeam.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblHomeTeam.Text = "Home Team:"
        Me.lblHomeTeam.Location = New System.Drawing.Point(20, 99)
        Me.lblHomeTeam.Name = "lblHomeTeam"
        Me.lblHomeTeam.Size = New System.Drawing.Size(72, 15)
        Me.lblHomeTeam.TabIndex = 3
        '
        'cmbHomeTeam
        '
        Me.cmbHomeTeam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbHomeTeam.FormattingEnabled = True
        Me.cmbHomeTeam.Location = New System.Drawing.Point(150, 96)
        Me.cmbHomeTeam.Name = "cmbHomeTeam"
        Me.cmbHomeTeam.Size = New System.Drawing.Size(220, 23)
        Me.cmbHomeTeam.TabIndex = 4
        '
        'lblAwayTeam
        '
        Me.lblAwayTeam.AutoSize = True
        Me.lblAwayTeam.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblAwayTeam.Text = "Away Team:"
        Me.lblAwayTeam.Location = New System.Drawing.Point(20, 135)
        Me.lblAwayTeam.Name = "lblAwayTeam"
        Me.lblAwayTeam.Size = New System.Drawing.Size(72, 15)
        Me.lblAwayTeam.TabIndex = 5
        '
        'cmbAwayTeam
        '
        Me.cmbAwayTeam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbAwayTeam.FormattingEnabled = True
        Me.cmbAwayTeam.Location = New System.Drawing.Point(150, 132)
        Me.cmbAwayTeam.Name = "cmbAwayTeam"
        Me.cmbAwayTeam.Size = New System.Drawing.Size(220, 23)
        Me.cmbAwayTeam.TabIndex = 6
        '
        'lblKickoff
        '
        Me.lblKickoff.AutoSize = True
        Me.lblKickoff.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblKickoff.Text = "Kick-off:"
        Me.lblKickoff.Location = New System.Drawing.Point(20, 171)
        Me.lblKickoff.Name = "lblKickoff"
        Me.lblKickoff.Size = New System.Drawing.Size(65, 15)
        Me.lblKickoff.TabIndex = 7
        '
        'dtpKickoff
        '
        Me.dtpKickoff.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpKickoff.CustomFormat = "dd/MM/yyyy HH:mm"
        Me.dtpKickoff.ShowUpDown = True
        Me.dtpKickoff.Location = New System.Drawing.Point(150, 168)
        Me.dtpKickoff.Name = "dtpKickoff"
        Me.dtpKickoff.Size = New System.Drawing.Size(160, 23)
        Me.dtpKickoff.TabIndex = 8
        '
        'lblVenue
        '
        Me.lblVenue.AutoSize = True
        Me.lblVenue.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblVenue.Text = "Venue:"
        Me.lblVenue.Location = New System.Drawing.Point(20, 207)
        Me.lblVenue.Name = "lblVenue"
        Me.lblVenue.Size = New System.Drawing.Size(45, 15)
        Me.lblVenue.TabIndex = 9
        '
        'cmbVenue
        '
        Me.cmbVenue.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbVenue.FormattingEnabled = True
        Me.cmbVenue.Location = New System.Drawing.Point(150, 204)
        Me.cmbVenue.Name = "cmbVenue"
        Me.cmbVenue.Size = New System.Drawing.Size(220, 23)
        Me.cmbVenue.TabIndex = 10
        '
        'btnCreateFixture
        '
        Me.btnCreateFixture.Text = "Create Fixture"
        Me.btnCreateFixture.UseVisualStyleBackColor = True
        Me.btnCreateFixture.Location = New System.Drawing.Point(150, 240)
        Me.btnCreateFixture.Name = "btnCreateFixture"
        Me.btnCreateFixture.Size = New System.Drawing.Size(120, 30)
        Me.btnCreateFixture.TabIndex = 11
        '
        'btnUpdateFixture
        '
        Me.btnUpdateFixture.Text = "Update"
        Me.btnUpdateFixture.UseVisualStyleBackColor = True
        Me.btnUpdateFixture.Enabled = False
        Me.btnUpdateFixture.Location = New System.Drawing.Point(280, 240)
        Me.btnUpdateFixture.Name = "btnUpdateFixture"
        Me.btnUpdateFixture.Size = New System.Drawing.Size(100, 30)
        Me.btnUpdateFixture.TabIndex = 12
        '
        'btnCancel
        '
        Me.btnCancel.Text = "Cancel"
        Me.btnCancel.UseVisualStyleBackColor = True
        Me.btnCancel.Location = New System.Drawing.Point(390, 240)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(100, 30)
        Me.btnCancel.TabIndex = 13
        '
        'dgvFixtures
        '
        Me.dgvFixtures.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.dgvFixtures.AllowUserToAddRows = False
        Me.dgvFixtures.AllowUserToDeleteRows = False
        Me.dgvFixtures.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvFixtures.BackgroundColor = System.Drawing.Color.White
        Me.dgvFixtures.MultiSelect = False
        Me.dgvFixtures.ReadOnly = True
        Me.dgvFixtures.RowHeadersVisible = False
        Me.dgvFixtures.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvFixtures.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colFixturesHomeTeam, Me.colFixturesAwayTeam, Me.colFixturesDate, Me.colFixturesVenue, Me.colFixturesStatus})
        Me.dgvFixtures.Location = New System.Drawing.Point(20, 285)
        Me.dgvFixtures.Name = "dgvFixtures"
        Me.dgvFixtures.Size = New System.Drawing.Size(764, 230)
        Me.dgvFixtures.TabIndex = 14
        '
        'colFixturesHomeTeam
        '
        Me.colFixturesHomeTeam.HeaderText = "HOME TEAM"
        Me.colFixturesHomeTeam.Name = "colFixturesHomeTeam"
        Me.colFixturesHomeTeam.ReadOnly = True
        '
        'colFixturesAwayTeam
        '
        Me.colFixturesAwayTeam.HeaderText = "AWAY TEAM"
        Me.colFixturesAwayTeam.Name = "colFixturesAwayTeam"
        Me.colFixturesAwayTeam.ReadOnly = True
        '
        'colFixturesDate
        '
        Me.colFixturesDate.HeaderText = "DATE"
        Me.colFixturesDate.Name = "colFixturesDate"
        Me.colFixturesDate.ReadOnly = True
        '
        'colFixturesVenue
        '
        Me.colFixturesVenue.HeaderText = "VENUE"
        Me.colFixturesVenue.Name = "colFixturesVenue"
        Me.colFixturesVenue.ReadOnly = True
        '
        'colFixturesStatus
        '
        Me.colFixturesStatus.HeaderText = "STATUS"
        Me.colFixturesStatus.Name = "colFixturesStatus"
        Me.colFixturesStatus.ReadOnly = True
        '
        'FrmFixtures
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(820, 540)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.lblTournament)
        Me.Controls.Add(Me.cmbTournament)
        Me.Controls.Add(Me.lblHomeTeam)
        Me.Controls.Add(Me.cmbHomeTeam)
        Me.Controls.Add(Me.lblAwayTeam)
        Me.Controls.Add(Me.cmbAwayTeam)
        Me.Controls.Add(Me.lblKickoff)
        Me.Controls.Add(Me.dtpKickoff)
        Me.Controls.Add(Me.lblVenue)
        Me.Controls.Add(Me.cmbVenue)
        Me.Controls.Add(Me.btnCreateFixture)
        Me.Controls.Add(Me.btnUpdateFixture)
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.dgvFixtures)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "FrmFixtures"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Fixture Management"
        CType(Me.dgvFixtures, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As System.Windows.Forms.Label
    Friend WithEvents lblTournament As System.Windows.Forms.Label
    Friend WithEvents cmbTournament As System.Windows.Forms.ComboBox
    Friend WithEvents lblHomeTeam As System.Windows.Forms.Label
    Friend WithEvents cmbHomeTeam As System.Windows.Forms.ComboBox
    Friend WithEvents lblAwayTeam As System.Windows.Forms.Label
    Friend WithEvents cmbAwayTeam As System.Windows.Forms.ComboBox
    Friend WithEvents lblKickoff As System.Windows.Forms.Label
    Friend WithEvents dtpKickoff As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblVenue As System.Windows.Forms.Label
    Friend WithEvents cmbVenue As System.Windows.Forms.ComboBox
    Friend WithEvents btnCreateFixture As System.Windows.Forms.Button
    Friend WithEvents btnUpdateFixture As System.Windows.Forms.Button
    Friend WithEvents btnCancel As System.Windows.Forms.Button
    Friend WithEvents dgvFixtures As System.Windows.Forms.DataGridView
    Friend WithEvents colFixturesHomeTeam As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colFixturesAwayTeam As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colFixturesDate As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colFixturesVenue As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colFixturesStatus As System.Windows.Forms.DataGridViewTextBoxColumn

End Class
