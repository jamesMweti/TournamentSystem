Partial Class FrmMatchEvents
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
        Me.lblFixture = New System.Windows.Forms.Label()
        Me.cmbFixture = New System.Windows.Forms.ComboBox()
        Me.lblTeam = New System.Windows.Forms.Label()
        Me.cmbTeam = New System.Windows.Forms.ComboBox()
        Me.lblPlayer = New System.Windows.Forms.Label()
        Me.cmbPlayer = New System.Windows.Forms.ComboBox()
        Me.lblEventType = New System.Windows.Forms.Label()
        Me.cmbEventType = New System.Windows.Forms.ComboBox()
        Me.lblMinute = New System.Windows.Forms.Label()
        Me.nudMinute = New System.Windows.Forms.NumericUpDown()
        Me.btnAddEvent = New System.Windows.Forms.Button()
        Me.btnRemoveEvent = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.dgvEvents = New System.Windows.Forms.DataGridView()
        Me.colEventsMinute = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colEventsPlayer = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colEventsTeam = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colEventsEvent = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SuspendLayout()
        CType(Me.nudMinute, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvEvents, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblHeading.Text = "Match Events"
        Me.lblHeading.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeading.Location = New System.Drawing.Point(20, 15)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(85, 15)
        Me.lblHeading.TabIndex = 0
        '
        'lblFixture
        '
        Me.lblFixture.AutoSize = True
        Me.lblFixture.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblFixture.Text = "Match:"
        Me.lblFixture.Location = New System.Drawing.Point(20, 63)
        Me.lblFixture.Name = "lblFixture"
        Me.lblFixture.Size = New System.Drawing.Size(45, 15)
        Me.lblFixture.TabIndex = 1
        '
        'cmbFixture
        '
        Me.cmbFixture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFixture.FormattingEnabled = True
        Me.cmbFixture.Location = New System.Drawing.Point(150, 60)
        Me.cmbFixture.Name = "cmbFixture"
        Me.cmbFixture.Size = New System.Drawing.Size(350, 23)
        Me.cmbFixture.TabIndex = 2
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
        Me.cmbTeam.Size = New System.Drawing.Size(220, 23)
        Me.cmbTeam.TabIndex = 4
        '
        'lblPlayer
        '
        Me.lblPlayer.AutoSize = True
        Me.lblPlayer.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblPlayer.Text = "Player:"
        Me.lblPlayer.Location = New System.Drawing.Point(20, 135)
        Me.lblPlayer.Name = "lblPlayer"
        Me.lblPlayer.Size = New System.Drawing.Size(52, 15)
        Me.lblPlayer.TabIndex = 5
        '
        'cmbPlayer
        '
        Me.cmbPlayer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPlayer.FormattingEnabled = True
        Me.cmbPlayer.Location = New System.Drawing.Point(150, 132)
        Me.cmbPlayer.Name = "cmbPlayer"
        Me.cmbPlayer.Size = New System.Drawing.Size(220, 23)
        Me.cmbPlayer.TabIndex = 6
        '
        'lblEventType
        '
        Me.lblEventType.AutoSize = True
        Me.lblEventType.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblEventType.Text = "Event Type:"
        Me.lblEventType.Location = New System.Drawing.Point(20, 171)
        Me.lblEventType.Name = "lblEventType"
        Me.lblEventType.Size = New System.Drawing.Size(78, 15)
        Me.lblEventType.TabIndex = 7
        '
        'cmbEventType
        '
        Me.cmbEventType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbEventType.FormattingEnabled = True
        Me.cmbEventType.Items.AddRange(New Object() {"Goal", "Yellow Card", "Red Card", "Own Goal"})
        Me.cmbEventType.Location = New System.Drawing.Point(150, 168)
        Me.cmbEventType.Name = "cmbEventType"
        Me.cmbEventType.Size = New System.Drawing.Size(220, 23)
        Me.cmbEventType.TabIndex = 8
        '
        'lblMinute
        '
        Me.lblMinute.AutoSize = True
        Me.lblMinute.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblMinute.Text = "Minute:"
        Me.lblMinute.Location = New System.Drawing.Point(20, 207)
        Me.lblMinute.Name = "lblMinute"
        Me.lblMinute.Size = New System.Drawing.Size(52, 15)
        Me.lblMinute.TabIndex = 9
        '
        'nudMinute
        '
        Me.nudMinute.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudMinute.Maximum = New Decimal(New Integer() {130, 0, 0, 0})
        Me.nudMinute.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudMinute.Location = New System.Drawing.Point(150, 204)
        Me.nudMinute.Name = "nudMinute"
        Me.nudMinute.Size = New System.Drawing.Size(80, 23)
        Me.nudMinute.TabIndex = 10
        '
        'btnAddEvent
        '
        Me.btnAddEvent.Text = "Add Event"
        Me.btnAddEvent.UseVisualStyleBackColor = True
        Me.btnAddEvent.Location = New System.Drawing.Point(150, 240)
        Me.btnAddEvent.Name = "btnAddEvent"
        Me.btnAddEvent.Size = New System.Drawing.Size(100, 30)
        Me.btnAddEvent.TabIndex = 11
        '
        'btnRemoveEvent
        '
        Me.btnRemoveEvent.Text = "Remove Event"
        Me.btnRemoveEvent.UseVisualStyleBackColor = True
        Me.btnRemoveEvent.Location = New System.Drawing.Point(260, 240)
        Me.btnRemoveEvent.Name = "btnRemoveEvent"
        Me.btnRemoveEvent.Size = New System.Drawing.Size(110, 30)
        Me.btnRemoveEvent.TabIndex = 12
        '
        'btnClear
        '
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        Me.btnClear.Location = New System.Drawing.Point(380, 240)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(100, 30)
        Me.btnClear.TabIndex = 13
        '
        'dgvEvents
        '
        Me.dgvEvents.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.dgvEvents.AllowUserToAddRows = False
        Me.dgvEvents.AllowUserToDeleteRows = False
        Me.dgvEvents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvEvents.BackgroundColor = System.Drawing.Color.White
        Me.dgvEvents.MultiSelect = False
        Me.dgvEvents.ReadOnly = True
        Me.dgvEvents.RowHeadersVisible = False
        Me.dgvEvents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvEvents.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colEventsMinute, Me.colEventsPlayer, Me.colEventsTeam, Me.colEventsEvent})
        Me.dgvEvents.Location = New System.Drawing.Point(20, 285)
        Me.dgvEvents.Name = "dgvEvents"
        Me.dgvEvents.Size = New System.Drawing.Size(704, 230)
        Me.dgvEvents.TabIndex = 14
        '
        'colEventsMinute
        '
        Me.colEventsMinute.HeaderText = "MINUTE"
        Me.colEventsMinute.Name = "colEventsMinute"
        Me.colEventsMinute.ReadOnly = True
        '
        'colEventsPlayer
        '
        Me.colEventsPlayer.HeaderText = "PLAYER"
        Me.colEventsPlayer.Name = "colEventsPlayer"
        Me.colEventsPlayer.ReadOnly = True
        '
        'colEventsTeam
        '
        Me.colEventsTeam.HeaderText = "TEAM"
        Me.colEventsTeam.Name = "colEventsTeam"
        Me.colEventsTeam.ReadOnly = True
        '
        'colEventsEvent
        '
        Me.colEventsEvent.HeaderText = "EVENT"
        Me.colEventsEvent.Name = "colEventsEvent"
        Me.colEventsEvent.ReadOnly = True
        '
        'FrmMatchEvents
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(760, 540)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.lblFixture)
        Me.Controls.Add(Me.cmbFixture)
        Me.Controls.Add(Me.lblTeam)
        Me.Controls.Add(Me.cmbTeam)
        Me.Controls.Add(Me.lblPlayer)
        Me.Controls.Add(Me.cmbPlayer)
        Me.Controls.Add(Me.lblEventType)
        Me.Controls.Add(Me.cmbEventType)
        Me.Controls.Add(Me.lblMinute)
        Me.Controls.Add(Me.nudMinute)
        Me.Controls.Add(Me.btnAddEvent)
        Me.Controls.Add(Me.btnRemoveEvent)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.dgvEvents)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "FrmMatchEvents"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Match Events"
        CType(Me.nudMinute, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvEvents, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As System.Windows.Forms.Label
    Friend WithEvents lblFixture As System.Windows.Forms.Label
    Friend WithEvents cmbFixture As System.Windows.Forms.ComboBox
    Friend WithEvents lblTeam As System.Windows.Forms.Label
    Friend WithEvents cmbTeam As System.Windows.Forms.ComboBox
    Friend WithEvents lblPlayer As System.Windows.Forms.Label
    Friend WithEvents cmbPlayer As System.Windows.Forms.ComboBox
    Friend WithEvents lblEventType As System.Windows.Forms.Label
    Friend WithEvents cmbEventType As System.Windows.Forms.ComboBox
    Friend WithEvents lblMinute As System.Windows.Forms.Label
    Friend WithEvents nudMinute As System.Windows.Forms.NumericUpDown
    Friend WithEvents btnAddEvent As System.Windows.Forms.Button
    Friend WithEvents btnRemoveEvent As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents dgvEvents As System.Windows.Forms.DataGridView
    Friend WithEvents colEventsMinute As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colEventsPlayer As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colEventsTeam As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colEventsEvent As System.Windows.Forms.DataGridViewTextBoxColumn

End Class
