Partial Class FrmResults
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
        Me.lblHomeScore = New System.Windows.Forms.Label()
        Me.nudHomeScore = New System.Windows.Forms.NumericUpDown()
        Me.lblAwayScore = New System.Windows.Forms.Label()
        Me.nudAwayScore = New System.Windows.Forms.NumericUpDown()
        Me.lblMatchStatus = New System.Windows.Forms.Label()
        Me.cmbMatchStatus = New System.Windows.Forms.ComboBox()
        Me.lblNotes = New System.Windows.Forms.Label()
        Me.txtNotes = New System.Windows.Forms.TextBox()
        Me.btnSaveResult = New System.Windows.Forms.Button()
        Me.btnEdit = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.lblPermissionNote = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        CType(Me.nudHomeScore, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudAwayScore, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblHeading.Text = "Record Match Result"
        Me.lblHeading.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeading.Location = New System.Drawing.Point(20, 15)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(131, 15)
        Me.lblHeading.TabIndex = 0
        '
        'lblFixture
        '
        Me.lblFixture.AutoSize = True
        Me.lblFixture.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblFixture.Text = "Fixture:"
        Me.lblFixture.Location = New System.Drawing.Point(20, 63)
        Me.lblFixture.Name = "lblFixture"
        Me.lblFixture.Size = New System.Drawing.Size(58, 15)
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
        'lblHomeScore
        '
        Me.lblHomeScore.AutoSize = True
        Me.lblHomeScore.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblHomeScore.Text = "Home Score:"
        Me.lblHomeScore.Location = New System.Drawing.Point(20, 99)
        Me.lblHomeScore.Name = "lblHomeScore"
        Me.lblHomeScore.Size = New System.Drawing.Size(78, 15)
        Me.lblHomeScore.TabIndex = 3
        '
        'nudHomeScore
        '
        Me.nudHomeScore.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudHomeScore.Maximum = New Decimal(New Integer() {99, 0, 0, 0})
        Me.nudHomeScore.Location = New System.Drawing.Point(150, 96)
        Me.nudHomeScore.Name = "nudHomeScore"
        Me.nudHomeScore.Size = New System.Drawing.Size(80, 23)
        Me.nudHomeScore.TabIndex = 4
        '
        'lblAwayScore
        '
        Me.lblAwayScore.AutoSize = True
        Me.lblAwayScore.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblAwayScore.Text = "Away Score:"
        Me.lblAwayScore.Location = New System.Drawing.Point(20, 135)
        Me.lblAwayScore.Name = "lblAwayScore"
        Me.lblAwayScore.Size = New System.Drawing.Size(78, 15)
        Me.lblAwayScore.TabIndex = 5
        '
        'nudAwayScore
        '
        Me.nudAwayScore.Minimum = New Decimal(New Integer() {0, 0, 0, 0})
        Me.nudAwayScore.Maximum = New Decimal(New Integer() {99, 0, 0, 0})
        Me.nudAwayScore.Location = New System.Drawing.Point(150, 132)
        Me.nudAwayScore.Name = "nudAwayScore"
        Me.nudAwayScore.Size = New System.Drawing.Size(80, 23)
        Me.nudAwayScore.TabIndex = 6
        '
        'lblMatchStatus
        '
        Me.lblMatchStatus.AutoSize = True
        Me.lblMatchStatus.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblMatchStatus.Text = "Match Status:"
        Me.lblMatchStatus.Location = New System.Drawing.Point(20, 171)
        Me.lblMatchStatus.Name = "lblMatchStatus"
        Me.lblMatchStatus.Size = New System.Drawing.Size(91, 15)
        Me.lblMatchStatus.TabIndex = 7
        '
        'cmbMatchStatus
        '
        Me.cmbMatchStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMatchStatus.FormattingEnabled = True
        Me.cmbMatchStatus.Items.AddRange(New Object() {"Played", "Postponed", "Abandoned"})
        Me.cmbMatchStatus.Location = New System.Drawing.Point(150, 168)
        Me.cmbMatchStatus.Name = "cmbMatchStatus"
        Me.cmbMatchStatus.Size = New System.Drawing.Size(220, 23)
        Me.cmbMatchStatus.TabIndex = 8
        '
        'lblNotes
        '
        Me.lblNotes.AutoSize = True
        Me.lblNotes.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblNotes.Text = "Notes:"
        Me.lblNotes.Location = New System.Drawing.Point(20, 207)
        Me.lblNotes.Name = "lblNotes"
        Me.lblNotes.Size = New System.Drawing.Size(45, 15)
        Me.lblNotes.TabIndex = 9
        '
        'txtNotes
        '
        Me.txtNotes.Multiline = True
        Me.txtNotes.MaxLength = 500
        Me.txtNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtNotes.Location = New System.Drawing.Point(150, 204)
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Size = New System.Drawing.Size(350, 70)
        Me.txtNotes.TabIndex = 10
        '
        'btnSaveResult
        '
        Me.btnSaveResult.Text = "Save Result"
        Me.btnSaveResult.UseVisualStyleBackColor = True
        Me.btnSaveResult.Location = New System.Drawing.Point(150, 287)
        Me.btnSaveResult.Name = "btnSaveResult"
        Me.btnSaveResult.Size = New System.Drawing.Size(110, 30)
        Me.btnSaveResult.TabIndex = 11
        '
        'btnEdit
        '
        Me.btnEdit.Text = "Edit"
        Me.btnEdit.UseVisualStyleBackColor = True
        Me.btnEdit.Enabled = False
        Me.btnEdit.Location = New System.Drawing.Point(270, 287)
        Me.btnEdit.Name = "btnEdit"
        Me.btnEdit.Size = New System.Drawing.Size(100, 30)
        Me.btnEdit.TabIndex = 12
        '
        'btnClear
        '
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        Me.btnClear.Location = New System.Drawing.Point(380, 287)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(100, 30)
        Me.btnClear.TabIndex = 13
        '
        'lblPermissionNote
        '
        Me.lblPermissionNote.AutoSize = True
        Me.lblPermissionNote.ForeColor = System.Drawing.Color.DimGray
        Me.lblPermissionNote.Text = "Only authorised users are allowed to submit final results."
        Me.lblPermissionNote.Location = New System.Drawing.Point(20, 332)
        Me.lblPermissionNote.Name = "lblPermissionNote"
        Me.lblPermissionNote.Size = New System.Drawing.Size(388, 15)
        Me.lblPermissionNote.TabIndex = 14
        '
        'FrmResults
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(560, 377)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.lblFixture)
        Me.Controls.Add(Me.cmbFixture)
        Me.Controls.Add(Me.lblHomeScore)
        Me.Controls.Add(Me.nudHomeScore)
        Me.Controls.Add(Me.lblAwayScore)
        Me.Controls.Add(Me.nudAwayScore)
        Me.Controls.Add(Me.lblMatchStatus)
        Me.Controls.Add(Me.cmbMatchStatus)
        Me.Controls.Add(Me.lblNotes)
        Me.Controls.Add(Me.txtNotes)
        Me.Controls.Add(Me.btnSaveResult)
        Me.Controls.Add(Me.btnEdit)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.lblPermissionNote)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "FrmResults"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Record Match Result"
        CType(Me.nudHomeScore, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudAwayScore, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As System.Windows.Forms.Label
    Friend WithEvents lblFixture As System.Windows.Forms.Label
    Friend WithEvents cmbFixture As System.Windows.Forms.ComboBox
    Friend WithEvents lblHomeScore As System.Windows.Forms.Label
    Friend WithEvents nudHomeScore As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblAwayScore As System.Windows.Forms.Label
    Friend WithEvents nudAwayScore As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblMatchStatus As System.Windows.Forms.Label
    Friend WithEvents cmbMatchStatus As System.Windows.Forms.ComboBox
    Friend WithEvents lblNotes As System.Windows.Forms.Label
    Friend WithEvents txtNotes As System.Windows.Forms.TextBox
    Friend WithEvents btnSaveResult As System.Windows.Forms.Button
    Friend WithEvents btnEdit As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents lblPermissionNote As System.Windows.Forms.Label

End Class
