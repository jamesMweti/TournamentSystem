Partial Class FrmUsers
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
        Me.lblFullName = New System.Windows.Forms.Label()
        Me.txtFullName = New System.Windows.Forms.TextBox()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.lblRole = New System.Windows.Forms.Label()
        Me.cmbRole = New System.Windows.Forms.ComboBox()
        Me.btnCreateUser = New System.Windows.Forms.Button()
        Me.btnUpdateRole = New System.Windows.Forms.Button()
        Me.btnResetPassword = New System.Windows.Forms.Button()
        Me.btnDeactivate = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.dgvUsers = New System.Windows.Forms.DataGridView()
        Me.colUsersFullName = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colUsersUsername = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colUsersRole = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colUsersStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SuspendLayout()
        CType(Me.dgvUsers, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblHeading.Text = "User Management"
        Me.lblHeading.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeading.Location = New System.Drawing.Point(20, 15)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(105, 15)
        Me.lblHeading.TabIndex = 0
        '
        'lblFullName
        '
        Me.lblFullName.AutoSize = True
        Me.lblFullName.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblFullName.Text = "Full Name:"
        Me.lblFullName.Location = New System.Drawing.Point(20, 63)
        Me.lblFullName.Name = "lblFullName"
        Me.lblFullName.Size = New System.Drawing.Size(72, 15)
        Me.lblFullName.TabIndex = 1
        '
        'txtFullName
        '
        Me.txtFullName.MaxLength = 120
        Me.txtFullName.Location = New System.Drawing.Point(150, 60)
        Me.txtFullName.Name = "txtFullName"
        Me.txtFullName.Size = New System.Drawing.Size(220, 23)
        Me.txtFullName.TabIndex = 2
        '
        'lblUsername
        '
        Me.lblUsername.AutoSize = True
        Me.lblUsername.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblUsername.Text = "Username:"
        Me.lblUsername.Location = New System.Drawing.Point(20, 99)
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Size = New System.Drawing.Size(65, 15)
        Me.lblUsername.TabIndex = 3
        '
        'txtUsername
        '
        Me.txtUsername.MaxLength = 50
        Me.txtUsername.Location = New System.Drawing.Point(150, 96)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(220, 23)
        Me.txtUsername.TabIndex = 4
        '
        'lblPassword
        '
        Me.lblPassword.AutoSize = True
        Me.lblPassword.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblPassword.Text = "Password:"
        Me.lblPassword.Location = New System.Drawing.Point(20, 135)
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Size = New System.Drawing.Size(65, 15)
        Me.lblPassword.TabIndex = 5
        '
        'txtPassword
        '
        Me.txtPassword.MaxLength = 255
        Me.txtPassword.UseSystemPasswordChar = True
        Me.txtPassword.Location = New System.Drawing.Point(150, 132)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Size = New System.Drawing.Size(220, 23)
        Me.txtPassword.TabIndex = 6
        '
        'lblRole
        '
        Me.lblRole.AutoSize = True
        Me.lblRole.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblRole.Text = "Role:"
        Me.lblRole.Location = New System.Drawing.Point(20, 171)
        Me.lblRole.Name = "lblRole"
        Me.lblRole.Size = New System.Drawing.Size(39, 15)
        Me.lblRole.TabIndex = 7
        '
        'cmbRole
        '
        Me.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbRole.FormattingEnabled = True
        Me.cmbRole.Items.AddRange(New Object() {"Admin", "Organizer", "Referee", "Viewer"})
        Me.cmbRole.Location = New System.Drawing.Point(150, 168)
        Me.cmbRole.Name = "cmbRole"
        Me.cmbRole.Size = New System.Drawing.Size(220, 23)
        Me.cmbRole.TabIndex = 8
        '
        'btnCreateUser
        '
        Me.btnCreateUser.Text = "Create User"
        Me.btnCreateUser.UseVisualStyleBackColor = True
        Me.btnCreateUser.Location = New System.Drawing.Point(150, 204)
        Me.btnCreateUser.Name = "btnCreateUser"
        Me.btnCreateUser.Size = New System.Drawing.Size(110, 30)
        Me.btnCreateUser.TabIndex = 9
        '
        'btnUpdateRole
        '
        Me.btnUpdateRole.Text = "Update Role"
        Me.btnUpdateRole.UseVisualStyleBackColor = True
        Me.btnUpdateRole.Enabled = False
        Me.btnUpdateRole.Location = New System.Drawing.Point(270, 204)
        Me.btnUpdateRole.Name = "btnUpdateRole"
        Me.btnUpdateRole.Size = New System.Drawing.Size(110, 30)
        Me.btnUpdateRole.TabIndex = 10
        '
        'btnResetPassword
        '
        Me.btnResetPassword.Text = "Reset Password"
        Me.btnResetPassword.UseVisualStyleBackColor = True
        Me.btnResetPassword.Enabled = False
        Me.btnResetPassword.Location = New System.Drawing.Point(390, 204)
        Me.btnResetPassword.Name = "btnResetPassword"
        Me.btnResetPassword.Size = New System.Drawing.Size(120, 30)
        Me.btnResetPassword.TabIndex = 11
        '
        'btnDeactivate
        '
        Me.btnDeactivate.Text = "Deactivate"
        Me.btnDeactivate.UseVisualStyleBackColor = True
        Me.btnDeactivate.Enabled = False
        Me.btnDeactivate.Location = New System.Drawing.Point(520, 204)
        Me.btnDeactivate.Name = "btnDeactivate"
        Me.btnDeactivate.Size = New System.Drawing.Size(110, 30)
        Me.btnDeactivate.TabIndex = 12
        '
        'btnClear
        '
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        Me.btnClear.Location = New System.Drawing.Point(640, 204)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(80, 30)
        Me.btnClear.TabIndex = 13
        '
        'dgvUsers
        '
        Me.dgvUsers.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.dgvUsers.AllowUserToAddRows = False
        Me.dgvUsers.AllowUserToDeleteRows = False
        Me.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvUsers.BackgroundColor = System.Drawing.Color.White
        Me.dgvUsers.MultiSelect = False
        Me.dgvUsers.ReadOnly = True
        Me.dgvUsers.RowHeadersVisible = False
        Me.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvUsers.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colUsersFullName, Me.colUsersUsername, Me.colUsersRole, Me.colUsersStatus})
        Me.dgvUsers.Location = New System.Drawing.Point(20, 249)
        Me.dgvUsers.Name = "dgvUsers"
        Me.dgvUsers.Size = New System.Drawing.Size(704, 230)
        Me.dgvUsers.TabIndex = 14
        '
        'colUsersFullName
        '
        Me.colUsersFullName.HeaderText = "FULL NAME"
        Me.colUsersFullName.Name = "colUsersFullName"
        Me.colUsersFullName.ReadOnly = True
        '
        'colUsersUsername
        '
        Me.colUsersUsername.HeaderText = "USERNAME"
        Me.colUsersUsername.Name = "colUsersUsername"
        Me.colUsersUsername.ReadOnly = True
        '
        'colUsersRole
        '
        Me.colUsersRole.HeaderText = "ROLE"
        Me.colUsersRole.Name = "colUsersRole"
        Me.colUsersRole.ReadOnly = True
        '
        'colUsersStatus
        '
        Me.colUsersStatus.HeaderText = "STATUS"
        Me.colUsersStatus.Name = "colUsersStatus"
        Me.colUsersStatus.ReadOnly = True
        '
        'FrmUsers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(760, 504)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.lblFullName)
        Me.Controls.Add(Me.txtFullName)
        Me.Controls.Add(Me.lblUsername)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.lblPassword)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.lblRole)
        Me.Controls.Add(Me.cmbRole)
        Me.Controls.Add(Me.btnCreateUser)
        Me.Controls.Add(Me.btnUpdateRole)
        Me.Controls.Add(Me.btnResetPassword)
        Me.Controls.Add(Me.btnDeactivate)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.dgvUsers)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "FrmUsers"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "User Management"
        CType(Me.dgvUsers, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As System.Windows.Forms.Label
    Friend WithEvents lblFullName As System.Windows.Forms.Label
    Friend WithEvents txtFullName As System.Windows.Forms.TextBox
    Friend WithEvents lblUsername As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents lblRole As System.Windows.Forms.Label
    Friend WithEvents cmbRole As System.Windows.Forms.ComboBox
    Friend WithEvents btnCreateUser As System.Windows.Forms.Button
    Friend WithEvents btnUpdateRole As System.Windows.Forms.Button
    Friend WithEvents btnResetPassword As System.Windows.Forms.Button
    Friend WithEvents btnDeactivate As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents dgvUsers As System.Windows.Forms.DataGridView
    Friend WithEvents colUsersFullName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colUsersUsername As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colUsersRole As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colUsersStatus As System.Windows.Forms.DataGridViewTextBoxColumn

End Class
