Partial Class FrmVenues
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
        Me.lblVenueName = New System.Windows.Forms.Label()
        Me.txtVenueName = New System.Windows.Forms.TextBox()
        Me.lblLocation = New System.Windows.Forms.Label()
        Me.txtLocation = New System.Windows.Forms.TextBox()
        Me.lblCapacity = New System.Windows.Forms.Label()
        Me.nudCapacity = New System.Windows.Forms.NumericUpDown()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.dgvVenues = New System.Windows.Forms.DataGridView()
        Me.colVenuesVenue = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colVenuesLocation = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colVenuesCapacity = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SuspendLayout()
        CType(Me.nudCapacity, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvVenues, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblHeading.Text = "Venue Management"
        Me.lblHeading.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeading.Location = New System.Drawing.Point(20, 15)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(111, 15)
        Me.lblHeading.TabIndex = 0
        '
        'lblVenueName
        '
        Me.lblVenueName.AutoSize = True
        Me.lblVenueName.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblVenueName.Text = "Venue Name:"
        Me.lblVenueName.Location = New System.Drawing.Point(20, 63)
        Me.lblVenueName.Name = "lblVenueName"
        Me.lblVenueName.Size = New System.Drawing.Size(78, 15)
        Me.lblVenueName.TabIndex = 1
        '
        'txtVenueName
        '
        Me.txtVenueName.MaxLength = 120
        Me.txtVenueName.Location = New System.Drawing.Point(150, 60)
        Me.txtVenueName.Name = "txtVenueName"
        Me.txtVenueName.Size = New System.Drawing.Size(240, 23)
        Me.txtVenueName.TabIndex = 2
        '
        'lblLocation
        '
        Me.lblLocation.AutoSize = True
        Me.lblLocation.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblLocation.Text = "Location:"
        Me.lblLocation.Location = New System.Drawing.Point(20, 99)
        Me.lblLocation.Name = "lblLocation"
        Me.lblLocation.Size = New System.Drawing.Size(65, 15)
        Me.lblLocation.TabIndex = 3
        '
        'txtLocation
        '
        Me.txtLocation.MaxLength = 120
        Me.txtLocation.Location = New System.Drawing.Point(150, 96)
        Me.txtLocation.Name = "txtLocation"
        Me.txtLocation.Size = New System.Drawing.Size(240, 23)
        Me.txtLocation.TabIndex = 4
        '
        'lblCapacity
        '
        Me.lblCapacity.AutoSize = True
        Me.lblCapacity.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblCapacity.Text = "Capacity:"
        Me.lblCapacity.Location = New System.Drawing.Point(20, 135)
        Me.lblCapacity.Name = "lblCapacity"
        Me.lblCapacity.Size = New System.Drawing.Size(65, 15)
        Me.lblCapacity.TabIndex = 5
        '
        'nudCapacity
        '
        Me.nudCapacity.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudCapacity.Maximum = New Decimal(New Integer() {200000, 0, 0, 0})
        Me.nudCapacity.ThousandsSeparator = True
        Me.nudCapacity.Location = New System.Drawing.Point(150, 132)
        Me.nudCapacity.Name = "nudCapacity"
        Me.nudCapacity.Size = New System.Drawing.Size(120, 23)
        Me.nudCapacity.TabIndex = 6
        '
        'btnSave
        '
        Me.btnSave.Text = "Save"
        Me.btnSave.UseVisualStyleBackColor = True
        Me.btnSave.Location = New System.Drawing.Point(150, 168)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(100, 30)
        Me.btnSave.TabIndex = 7
        '
        'btnUpdate
        '
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        Me.btnUpdate.Enabled = False
        Me.btnUpdate.Location = New System.Drawing.Point(260, 168)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(100, 30)
        Me.btnUpdate.TabIndex = 8
        '
        'btnDelete
        '
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        Me.btnDelete.Enabled = False
        Me.btnDelete.Location = New System.Drawing.Point(370, 168)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(100, 30)
        Me.btnDelete.TabIndex = 9
        '
        'btnClear
        '
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        Me.btnClear.Location = New System.Drawing.Point(480, 168)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(100, 30)
        Me.btnClear.TabIndex = 10
        '
        'dgvVenues
        '
        Me.dgvVenues.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.dgvVenues.AllowUserToAddRows = False
        Me.dgvVenues.AllowUserToDeleteRows = False
        Me.dgvVenues.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvVenues.BackgroundColor = System.Drawing.Color.White
        Me.dgvVenues.MultiSelect = False
        Me.dgvVenues.ReadOnly = True
        Me.dgvVenues.RowHeadersVisible = False
        Me.dgvVenues.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvVenues.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colVenuesVenue, Me.colVenuesLocation, Me.colVenuesCapacity})
        Me.dgvVenues.Location = New System.Drawing.Point(20, 213)
        Me.dgvVenues.Name = "dgvVenues"
        Me.dgvVenues.Size = New System.Drawing.Size(704, 230)
        Me.dgvVenues.TabIndex = 11
        '
        'colVenuesVenue
        '
        Me.colVenuesVenue.HeaderText = "VENUE"
        Me.colVenuesVenue.Name = "colVenuesVenue"
        Me.colVenuesVenue.ReadOnly = True
        '
        'colVenuesLocation
        '
        Me.colVenuesLocation.HeaderText = "LOCATION"
        Me.colVenuesLocation.Name = "colVenuesLocation"
        Me.colVenuesLocation.ReadOnly = True
        '
        'colVenuesCapacity
        '
        Me.colVenuesCapacity.HeaderText = "CAPACITY"
        Me.colVenuesCapacity.Name = "colVenuesCapacity"
        Me.colVenuesCapacity.ReadOnly = True
        '
        'FrmVenues
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(760, 468)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.lblVenueName)
        Me.Controls.Add(Me.txtVenueName)
        Me.Controls.Add(Me.lblLocation)
        Me.Controls.Add(Me.txtLocation)
        Me.Controls.Add(Me.lblCapacity)
        Me.Controls.Add(Me.nudCapacity)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.dgvVenues)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "FrmVenues"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Venue Management"
        CType(Me.nudCapacity, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvVenues, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As System.Windows.Forms.Label
    Friend WithEvents lblVenueName As System.Windows.Forms.Label
    Friend WithEvents txtVenueName As System.Windows.Forms.TextBox
    Friend WithEvents lblLocation As System.Windows.Forms.Label
    Friend WithEvents txtLocation As System.Windows.Forms.TextBox
    Friend WithEvents lblCapacity As System.Windows.Forms.Label
    Friend WithEvents nudCapacity As System.Windows.Forms.NumericUpDown
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnUpdate As System.Windows.Forms.Button
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents dgvVenues As System.Windows.Forms.DataGridView
    Friend WithEvents colVenuesVenue As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colVenuesLocation As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colVenuesCapacity As System.Windows.Forms.DataGridViewTextBoxColumn

End Class
