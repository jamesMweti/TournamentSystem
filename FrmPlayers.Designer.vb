Partial Class FrmPlayers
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
        Me.lblPlayerName = New System.Windows.Forms.Label()
        Me.txtPlayerName = New System.Windows.Forms.TextBox()
        Me.lblTeam = New System.Windows.Forms.Label()
        Me.cmbTeam = New System.Windows.Forms.ComboBox()
        Me.lblJerseyNo = New System.Windows.Forms.Label()
        Me.nudJerseyNo = New System.Windows.Forms.NumericUpDown()
        Me.lblPosition = New System.Windows.Forms.Label()
        Me.cmbPosition = New System.Windows.Forms.ComboBox()
        Me.lblDOB = New System.Windows.Forms.Label()
        Me.dtpDOB = New System.Windows.Forms.DateTimePicker()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.dgvPlayers = New System.Windows.Forms.DataGridView()
        Me.colPlayersPlayer = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colPlayersTeam = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colPlayersJerseyNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colPlayersPosition = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colPlayersDateOfBirth = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SuspendLayout()
        CType(Me.nudJerseyNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvPlayers, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblHeading.Text = "Player Registration"
        Me.lblHeading.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeading.Location = New System.Drawing.Point(20, 15)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(131, 15)
        Me.lblHeading.TabIndex = 0
        '
        'lblPlayerName
        '
        Me.lblPlayerName.AutoSize = True
        Me.lblPlayerName.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblPlayerName.Text = "Player Name:"
        Me.lblPlayerName.Location = New System.Drawing.Point(20, 63)
        Me.lblPlayerName.Name = "lblPlayerName"
        Me.lblPlayerName.Size = New System.Drawing.Size(85, 15)
        Me.lblPlayerName.TabIndex = 1
        '
        'txtPlayerName
        '
        Me.txtPlayerName.MaxLength = 120
        Me.txtPlayerName.Location = New System.Drawing.Point(150, 60)
        Me.txtPlayerName.Name = "txtPlayerName"
        Me.txtPlayerName.Size = New System.Drawing.Size(220, 23)
        Me.txtPlayerName.TabIndex = 2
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
        Me.cmbTeam.DisplayMember = "TeamName"
        Me.cmbTeam.Location = New System.Drawing.Point(150, 96)
        Me.cmbTeam.Name = "cmbTeam"
        Me.cmbTeam.Size = New System.Drawing.Size(220, 23)
        Me.cmbTeam.TabIndex = 4
        '
        'lblJerseyNo
        '
        Me.lblJerseyNo.AutoSize = True
        Me.lblJerseyNo.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblJerseyNo.Text = "Jersey No.:"
        Me.lblJerseyNo.Location = New System.Drawing.Point(20, 135)
        Me.lblJerseyNo.Name = "lblJerseyNo"
        Me.lblJerseyNo.Size = New System.Drawing.Size(78, 15)
        Me.lblJerseyNo.TabIndex = 5
        '
        'nudJerseyNo
        '
        Me.nudJerseyNo.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudJerseyNo.Maximum = New Decimal(New Integer() {99, 0, 0, 0})
        Me.nudJerseyNo.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudJerseyNo.Location = New System.Drawing.Point(150, 132)
        Me.nudJerseyNo.Name = "nudJerseyNo"
        Me.nudJerseyNo.Size = New System.Drawing.Size(80, 23)
        Me.nudJerseyNo.TabIndex = 6
        '
        'lblPosition
        '
        Me.lblPosition.AutoSize = True
        Me.lblPosition.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblPosition.Text = "Position:"
        Me.lblPosition.Location = New System.Drawing.Point(20, 171)
        Me.lblPosition.Name = "lblPosition"
        Me.lblPosition.Size = New System.Drawing.Size(65, 15)
        Me.lblPosition.TabIndex = 7
        '
        'cmbPosition
        '
        Me.cmbPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPosition.FormattingEnabled = True
        Me.cmbPosition.Items.AddRange(New Object() {"Goalkeeper", "Defender", "Midfielder", "Forward"})
        Me.cmbPosition.Location = New System.Drawing.Point(150, 168)
        Me.cmbPosition.Name = "cmbPosition"
        Me.cmbPosition.Size = New System.Drawing.Size(220, 23)
        Me.cmbPosition.TabIndex = 8
        '
        'lblDOB
        '
        Me.lblDOB.AutoSize = True
        Me.lblDOB.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblDOB.Text = "Date of Birth:"
        Me.lblDOB.Location = New System.Drawing.Point(20, 207)
        Me.lblDOB.Name = "lblDOB"
        Me.lblDOB.Size = New System.Drawing.Size(98, 15)
        Me.lblDOB.TabIndex = 9
        '
        'dtpDOB
        '
        Me.dtpDOB.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpDOB.Location = New System.Drawing.Point(150, 204)
        Me.dtpDOB.Name = "dtpDOB"
        Me.dtpDOB.Size = New System.Drawing.Size(220, 23)
        Me.dtpDOB.TabIndex = 10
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
        'btnDelete
        '
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        Me.btnDelete.Enabled = False
        Me.btnDelete.Location = New System.Drawing.Point(370, 240)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 30)
        Me.btnDelete.TabIndex = 13
        '
        'btnClear
        '
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        Me.btnClear.Location = New System.Drawing.Point(480, 240)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(100, 30)
        Me.btnClear.TabIndex = 14
        '
        'dgvPlayers
        '
        Me.dgvPlayers.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.dgvPlayers.AllowUserToAddRows = False
        Me.dgvPlayers.AllowUserToDeleteRows = False
        Me.dgvPlayers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvPlayers.BackgroundColor = System.Drawing.Color.White
        Me.dgvPlayers.MultiSelect = False
        Me.dgvPlayers.ReadOnly = True
        Me.dgvPlayers.RowHeadersVisible = False
        Me.dgvPlayers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPlayers.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colPlayersPlayer, Me.colPlayersTeam, Me.colPlayersJerseyNo, Me.colPlayersPosition, Me.colPlayersDateOfBirth})
        Me.dgvPlayers.Location = New System.Drawing.Point(20, 285)
        Me.dgvPlayers.Name = "dgvPlayers"
        Me.dgvPlayers.Size = New System.Drawing.Size(704, 230)
        Me.dgvPlayers.TabIndex = 15
        '
        'colPlayersPlayer
        '
        Me.colPlayersPlayer.HeaderText = "PLAYER"
        Me.colPlayersPlayer.Name = "colPlayersPlayer"
        Me.colPlayersPlayer.ReadOnly = True
        '
        'colPlayersTeam
        '
        Me.colPlayersTeam.HeaderText = "TEAM"
        Me.colPlayersTeam.Name = "colPlayersTeam"
        Me.colPlayersTeam.ReadOnly = True
        '
        'colPlayersJerseyNo
        '
        Me.colPlayersJerseyNo.HeaderText = "JERSEY NO."
        Me.colPlayersJerseyNo.Name = "colPlayersJerseyNo"
        Me.colPlayersJerseyNo.ReadOnly = True
        '
        'colPlayersPosition
        '
        Me.colPlayersPosition.HeaderText = "POSITION"
        Me.colPlayersPosition.Name = "colPlayersPosition"
        Me.colPlayersPosition.ReadOnly = True
        '
        'colPlayersDateOfBirth
        '
        Me.colPlayersDateOfBirth.HeaderText = "DATE OF BIRTH"
        Me.colPlayersDateOfBirth.Name = "colPlayersDateOfBirth"
        Me.colPlayersDateOfBirth.ReadOnly = True
        '
        'FrmPlayers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(760, 540)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.lblPlayerName)
        Me.Controls.Add(Me.txtPlayerName)
        Me.Controls.Add(Me.lblTeam)
        Me.Controls.Add(Me.cmbTeam)
        Me.Controls.Add(Me.lblJerseyNo)
        Me.Controls.Add(Me.nudJerseyNo)
        Me.Controls.Add(Me.lblPosition)
        Me.Controls.Add(Me.cmbPosition)
        Me.Controls.Add(Me.lblDOB)
        Me.Controls.Add(Me.dtpDOB)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.dgvPlayers)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "FrmPlayers"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Player Management"
        CType(Me.nudJerseyNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvPlayers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As System.Windows.Forms.Label
    Friend WithEvents lblPlayerName As System.Windows.Forms.Label
    Friend WithEvents txtPlayerName As System.Windows.Forms.TextBox
    Friend WithEvents lblTeam As System.Windows.Forms.Label
    Friend WithEvents cmbTeam As System.Windows.Forms.ComboBox
    Friend WithEvents lblJerseyNo As System.Windows.Forms.Label
    Friend WithEvents nudJerseyNo As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblPosition As System.Windows.Forms.Label
    Friend WithEvents cmbPosition As System.Windows.Forms.ComboBox
    Friend WithEvents lblDOB As System.Windows.Forms.Label
    Friend WithEvents dtpDOB As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents dgvPlayers As System.Windows.Forms.DataGridView
    Friend WithEvents colPlayersPlayer As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colPlayersTeam As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colPlayersJerseyNo As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colPlayersPosition As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colPlayersDateOfBirth As System.Windows.Forms.DataGridViewTextBoxColumn

End Class
