Partial Class FrmTournaments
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
        Me.lblTournamentName = New System.Windows.Forms.Label()
        Me.txtTournamentName = New System.Windows.Forms.TextBox()
        Me.lblFormat = New System.Windows.Forms.Label()
        Me.cmbFormat = New System.Windows.Forms.ComboBox()
        Me.lblStartDate = New System.Windows.Forms.Label()
        Me.dtpStartDate = New System.Windows.Forms.DateTimePicker()
        Me.lblEndDate = New System.Windows.Forms.Label()
        Me.dtpEndDate = New System.Windows.Forms.DateTimePicker()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.dgvTournaments = New System.Windows.Forms.DataGridView()
        Me.colTournamentsTournament = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTournamentsFormat = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTournamentsStart = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTournamentsEnd = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTournamentsStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SuspendLayout()
        CType(Me.dgvTournaments, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblHeading.Text = "Tournament Setup"
        Me.lblHeading.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeading.Location = New System.Drawing.Point(20, 15)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(111, 15)
        Me.lblHeading.TabIndex = 0
        '
        'lblTournamentName
        '
        Me.lblTournamentName.AutoSize = True
        Me.lblTournamentName.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblTournamentName.Text = "Tournament Name:"
        Me.lblTournamentName.Location = New System.Drawing.Point(20, 63)
        Me.lblTournamentName.Name = "lblTournamentName"
        Me.lblTournamentName.Size = New System.Drawing.Size(111, 15)
        Me.lblTournamentName.TabIndex = 1
        '
        'txtTournamentName
        '
        Me.txtTournamentName.MaxLength = 120
        Me.txtTournamentName.Location = New System.Drawing.Point(150, 60)
        Me.txtTournamentName.Name = "txtTournamentName"
        Me.txtTournamentName.Size = New System.Drawing.Size(240, 23)
        Me.txtTournamentName.TabIndex = 2
        '
        'lblFormat
        '
        Me.lblFormat.AutoSize = True
        Me.lblFormat.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblFormat.Text = "Format:"
        Me.lblFormat.Location = New System.Drawing.Point(20, 99)
        Me.lblFormat.Name = "lblFormat"
        Me.lblFormat.Size = New System.Drawing.Size(52, 15)
        Me.lblFormat.TabIndex = 3
        '
        'cmbFormat
        '
        Me.cmbFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFormat.FormattingEnabled = True
        Me.cmbFormat.Items.AddRange(New Object() {"League", "Knockout", "Group + Knockout"})
        Me.cmbFormat.Location = New System.Drawing.Point(150, 96)
        Me.cmbFormat.Name = "cmbFormat"
        Me.cmbFormat.Size = New System.Drawing.Size(220, 23)
        Me.cmbFormat.TabIndex = 4
        '
        'lblStartDate
        '
        Me.lblStartDate.AutoSize = True
        Me.lblStartDate.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblStartDate.Text = "Start Date:"
        Me.lblStartDate.Location = New System.Drawing.Point(20, 135)
        Me.lblStartDate.Name = "lblStartDate"
        Me.lblStartDate.Size = New System.Drawing.Size(78, 15)
        Me.lblStartDate.TabIndex = 5
        '
        'dtpStartDate
        '
        Me.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpStartDate.Location = New System.Drawing.Point(150, 132)
        Me.dtpStartDate.Name = "dtpStartDate"
        Me.dtpStartDate.Size = New System.Drawing.Size(220, 23)
        Me.dtpStartDate.TabIndex = 6
        '
        'lblEndDate
        '
        Me.lblEndDate.AutoSize = True
        Me.lblEndDate.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblEndDate.Text = "End Date:"
        Me.lblEndDate.Location = New System.Drawing.Point(20, 171)
        Me.lblEndDate.Name = "lblEndDate"
        Me.lblEndDate.Size = New System.Drawing.Size(65, 15)
        Me.lblEndDate.TabIndex = 7
        '
        'dtpEndDate
        '
        Me.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpEndDate.Location = New System.Drawing.Point(150, 168)
        Me.dtpEndDate.Name = "dtpEndDate"
        Me.dtpEndDate.Size = New System.Drawing.Size(220, 23)
        Me.dtpEndDate.TabIndex = 8
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblStatus.Text = "Status:"
        Me.lblStatus.Location = New System.Drawing.Point(20, 207)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(52, 15)
        Me.lblStatus.TabIndex = 9
        '
        'cmbStatus
        '
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Items.AddRange(New Object() {"Planned", "Active", "Completed"})
        Me.cmbStatus.Location = New System.Drawing.Point(150, 204)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(220, 23)
        Me.cmbStatus.TabIndex = 10
        '
        'btnSave
        '
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        Me.btnSave.Location = New System.Drawing.Point(150, 240)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 30)
        Me.btnSave.TabIndex = 11
        '
        'btnUpdate
        '
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        Me.btnUpdate.Enabled = False
        Me.btnUpdate.Location = New System.Drawing.Point(260, 240)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(100, 30)
        Me.btnUpdate.TabIndex = 12
        '
        'btnClear
        '
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        Me.btnClear.Location = New System.Drawing.Point(370, 240)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(100, 30)
        Me.btnClear.TabIndex = 13
        '
        'dgvTournaments
        '
        Me.dgvTournaments.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.dgvTournaments.AllowUserToAddRows = False
        Me.dgvTournaments.AllowUserToDeleteRows = False
        Me.dgvTournaments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTournaments.BackgroundColor = System.Drawing.Color.White
        Me.dgvTournaments.MultiSelect = False
        Me.dgvTournaments.ReadOnly = True
        Me.dgvTournaments.RowHeadersVisible = False
        Me.dgvTournaments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTournaments.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colTournamentsTournament, Me.colTournamentsFormat, Me.colTournamentsStart, Me.colTournamentsEnd, Me.colTournamentsStatus})
        Me.dgvTournaments.Location = New System.Drawing.Point(20, 285)
        Me.dgvTournaments.Name = "dgvTournaments"
        Me.dgvTournaments.Size = New System.Drawing.Size(704, 230)
        Me.dgvTournaments.TabIndex = 14
        '
        'colTournamentsTournament
        '
        Me.colTournamentsTournament.HeaderText = "TOURNAMENT"
        Me.colTournamentsTournament.Name = "colTournamentsTournament"
        Me.colTournamentsTournament.ReadOnly = True
        '
        'colTournamentsFormat
        '
        Me.colTournamentsFormat.HeaderText = "FORMAT"
        Me.colTournamentsFormat.Name = "colTournamentsFormat"
        Me.colTournamentsFormat.ReadOnly = True
        '
        'colTournamentsStart
        '
        Me.colTournamentsStart.HeaderText = "START"
        Me.colTournamentsStart.Name = "colTournamentsStart"
        Me.colTournamentsStart.ReadOnly = True
        '
        'colTournamentsEnd
        '
        Me.colTournamentsEnd.HeaderText = "END"
        Me.colTournamentsEnd.Name = "colTournamentsEnd"
        Me.colTournamentsEnd.ReadOnly = True
        '
        'colTournamentsStatus
        '
        Me.colTournamentsStatus.HeaderText = "STATUS"
        Me.colTournamentsStatus.Name = "colTournamentsStatus"
        Me.colTournamentsStatus.ReadOnly = True
        '
        'FrmTournaments
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(760, 540)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.lblTournamentName)
        Me.Controls.Add(Me.txtTournamentName)
        Me.Controls.Add(Me.lblFormat)
        Me.Controls.Add(Me.cmbFormat)
        Me.Controls.Add(Me.lblStartDate)
        Me.Controls.Add(Me.dtpStartDate)
        Me.Controls.Add(Me.lblEndDate)
        Me.Controls.Add(Me.dtpEndDate)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.cmbStatus)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.dgvTournaments)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "FrmTournaments"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Tournament Setup"
        CType(Me.dgvTournaments, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As System.Windows.Forms.Label
    Friend WithEvents lblTournamentName As System.Windows.Forms.Label
    Friend WithEvents txtTournamentName As System.Windows.Forms.TextBox
    Friend WithEvents lblFormat As System.Windows.Forms.Label
    Friend WithEvents cmbFormat As System.Windows.Forms.ComboBox
    Friend WithEvents lblStartDate As System.Windows.Forms.Label
    Friend WithEvents dtpStartDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblEndDate As System.Windows.Forms.Label
    Friend WithEvents dtpEndDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblStatus As System.Windows.Forms.Label
    Friend WithEvents cmbStatus As System.Windows.Forms.ComboBox
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents dgvTournaments As System.Windows.Forms.DataGridView
    Friend WithEvents colTournamentsTournament As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTournamentsFormat As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTournamentsStart As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTournamentsEnd As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTournamentsStatus As System.Windows.Forms.DataGridViewTextBoxColumn

End Class
