Partial Class FrmTeams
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
        Me.lblTeamName = New System.Windows.Forms.Label()
        Me.txtTeamName = New System.Windows.Forms.TextBox()
        Me.lblCoach = New System.Windows.Forms.Label()
        Me.txtCoach = New System.Windows.Forms.TextBox()
        Me.lblContact = New System.Windows.Forms.Label()
        Me.txtContact = New System.Windows.Forms.TextBox()
        Me.lblVenue = New System.Windows.Forms.Label()
        Me.cmbVenue = New System.Windows.Forms.ComboBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.dgvTeams = New System.Windows.Forms.DataGridView()
        Me.colTeamsTeamName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTeamsCoach = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTeamsContact = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTeamsHomeGround = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SuspendLayout()
        CType(Me.dgvTeams, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblHeading.Text = "Team Registration"
        Me.lblHeading.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeading.Location = New System.Drawing.Point(20, 15)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(118, 15)
        Me.lblHeading.TabIndex = 0
        '
        'lblTeamName
        '
        Me.lblTeamName.AutoSize = True
        Me.lblTeamName.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblTeamName.Text = "Team Name:"
        Me.lblTeamName.Location = New System.Drawing.Point(20, 63)
        Me.lblTeamName.Name = "lblTeamName"
        Me.lblTeamName.Size = New System.Drawing.Size(72, 15)
        Me.lblTeamName.TabIndex = 1
        '
        'txtTeamName
        '
        Me.txtTeamName.MaxLength = 100
        Me.txtTeamName.Location = New System.Drawing.Point(150, 60)
        Me.txtTeamName.Name = "txtTeamName"
        Me.txtTeamName.Size = New System.Drawing.Size(220, 23)
        Me.txtTeamName.TabIndex = 2
        '
        'lblCoach
        '
        Me.lblCoach.AutoSize = True
        Me.lblCoach.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblCoach.Text = "Coach Name:"
        Me.lblCoach.Location = New System.Drawing.Point(20, 99)
        Me.lblCoach.Name = "lblCoach"
        Me.lblCoach.Size = New System.Drawing.Size(78, 15)
        Me.lblCoach.TabIndex = 3
        '
        'txtCoach
        '
        Me.txtCoach.MaxLength = 100
        Me.txtCoach.Location = New System.Drawing.Point(150, 96)
        Me.txtCoach.Name = "txtCoach"
        Me.txtCoach.Size = New System.Drawing.Size(220, 23)
        Me.txtCoach.TabIndex = 4
        '
        'lblContact
        '
        Me.lblContact.AutoSize = True
        Me.lblContact.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblContact.Text = "Contact:"
        Me.lblContact.Location = New System.Drawing.Point(20, 135)
        Me.lblContact.Name = "lblContact"
        Me.lblContact.Size = New System.Drawing.Size(58, 15)
        Me.lblContact.TabIndex = 5
        '
        'txtContact
        '
        Me.txtContact.MaxLength = 30
        Me.txtContact.Location = New System.Drawing.Point(150, 132)
        Me.txtContact.Name = "txtContact"
        Me.txtContact.Size = New System.Drawing.Size(220, 23)
        Me.txtContact.TabIndex = 6
        '
        'lblVenue
        '
        Me.lblVenue.AutoSize = True
        Me.lblVenue.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblVenue.Text = "Home Ground:"
        Me.lblVenue.Location = New System.Drawing.Point(20, 171)
        Me.lblVenue.Name = "lblVenue"
        Me.lblVenue.Size = New System.Drawing.Size(85, 15)
        Me.lblVenue.TabIndex = 7
        '
        'cmbVenue
        '
        Me.cmbVenue.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbVenue.FormattingEnabled = True
        Me.cmbVenue.Location = New System.Drawing.Point(150, 168)
        Me.cmbVenue.Name = "cmbVenue"
        Me.cmbVenue.Size = New System.Drawing.Size(220, 23)
        Me.cmbVenue.TabIndex = 8
        '
        'btnSave
        '
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        Me.btnSave.Location = New System.Drawing.Point(150, 204)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 30)
        Me.btnSave.TabIndex = 9
        '
        'btnUpdate
        '
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        Me.btnUpdate.Enabled = False
        Me.btnUpdate.Location = New System.Drawing.Point(260, 204)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(100, 30)
        Me.btnUpdate.TabIndex = 10
        '
        'btnDelete
        '
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        Me.btnDelete.Enabled = False
        Me.btnDelete.Location = New System.Drawing.Point(370, 204)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 30)
        Me.btnDelete.TabIndex = 11
        '
        'btnClear
        '
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        Me.btnClear.Location = New System.Drawing.Point(480, 204)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(100, 30)
        Me.btnClear.TabIndex = 12
        '
        'dgvTeams
        '
        Me.dgvTeams.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.dgvTeams.AllowUserToAddRows = False
        Me.dgvTeams.AllowUserToDeleteRows = False
        Me.dgvTeams.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTeams.BackgroundColor = System.Drawing.Color.White
        Me.dgvTeams.MultiSelect = False
        Me.dgvTeams.ReadOnly = True
        Me.dgvTeams.RowHeadersVisible = False
        Me.dgvTeams.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTeams.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colTeamsTeamName, Me.colTeamsCoach, Me.colTeamsContact, Me.colTeamsHomeGround})
        Me.dgvTeams.Location = New System.Drawing.Point(20, 249)
        Me.dgvTeams.Name = "dgvTeams"
        Me.dgvTeams.Size = New System.Drawing.Size(704, 230)
        Me.dgvTeams.TabIndex = 13
        '
        'colTeamsTeamName
        '
        Me.colTeamsTeamName.HeaderText = "TEAM NAME"
        Me.colTeamsTeamName.Name = "colTeamsTeamName"
        Me.colTeamsTeamName.ReadOnly = True
        '
        'colTeamsCoach
        '
        Me.colTeamsCoach.HeaderText = "COACH"
        Me.colTeamsCoach.Name = "colTeamsCoach"
        Me.colTeamsCoach.ReadOnly = True
        '
        'colTeamsContact
        '
        Me.colTeamsContact.HeaderText = "CONTACT"
        Me.colTeamsContact.Name = "colTeamsContact"
        Me.colTeamsContact.ReadOnly = True
        '
        'colTeamsHomeGround
        '
        Me.colTeamsHomeGround.HeaderText = "HOME GROUND"
        Me.colTeamsHomeGround.Name = "colTeamsHomeGround"
        Me.colTeamsHomeGround.ReadOnly = True
        '
        'FrmTeams
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(760, 504)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.lblTeamName)
        Me.Controls.Add(Me.txtTeamName)
        Me.Controls.Add(Me.lblCoach)
        Me.Controls.Add(Me.txtCoach)
        Me.Controls.Add(Me.lblContact)
        Me.Controls.Add(Me.txtContact)
        Me.Controls.Add(Me.lblVenue)
        Me.Controls.Add(Me.cmbVenue)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.dgvTeams)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "FrmTeams"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Team Management"
        CType(Me.dgvTeams, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As System.Windows.Forms.Label
    Friend WithEvents lblTeamName As System.Windows.Forms.Label
    Friend WithEvents txtTeamName As System.Windows.Forms.TextBox
    Friend WithEvents lblCoach As System.Windows.Forms.Label
    Friend WithEvents txtCoach As System.Windows.Forms.TextBox
    Friend WithEvents lblContact As System.Windows.Forms.Label
    Friend WithEvents txtContact As System.Windows.Forms.TextBox
    Friend WithEvents lblVenue As System.Windows.Forms.Label
    Friend WithEvents cmbVenue As System.Windows.Forms.ComboBox
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents dgvTeams As System.Windows.Forms.DataGridView
    Friend WithEvents colTeamsTeamName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTeamsCoach As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTeamsContact As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colTeamsHomeGround As System.Windows.Forms.DataGridViewTextBoxColumn

End Class
