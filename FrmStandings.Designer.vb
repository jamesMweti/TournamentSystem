Partial Class FrmStandings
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
        Me.lblGroup = New System.Windows.Forms.Label()
        Me.cmbGroup = New System.Windows.Forms.ComboBox()
        Me.btnLoad = New System.Windows.Forms.Button()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.btnPrintPreview = New System.Windows.Forms.Button()
        Me.lblRankingNote = New System.Windows.Forms.Label()
        Me.dgvStandings = New System.Windows.Forms.DataGridView()
        Me.colStandingsPos = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStandingsTeam = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStandingsP = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStandingsW = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStandingsD = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStandingsL = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStandingsGf = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStandingsGa = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStandingsGd = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStandingsPts = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.printDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.printPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.SuspendLayout()
        CType(Me.dgvStandings, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblHeading.Text = "Standings"
        Me.lblHeading.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeading.Location = New System.Drawing.Point(20, 15)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(65, 15)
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
        'lblGroup
        '
        Me.lblGroup.AutoSize = True
        Me.lblGroup.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblGroup.Text = "Group:"
        Me.lblGroup.Location = New System.Drawing.Point(20, 99)
        Me.lblGroup.Name = "lblGroup"
        Me.lblGroup.Size = New System.Drawing.Size(45, 15)
        Me.lblGroup.TabIndex = 3
        '
        'cmbGroup
        '
        Me.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbGroup.FormattingEnabled = True
        Me.cmbGroup.Items.AddRange(New Object() {"All groups", "Group A", "Group B"})
        Me.cmbGroup.Location = New System.Drawing.Point(150, 96)
        Me.cmbGroup.Name = "cmbGroup"
        Me.cmbGroup.Size = New System.Drawing.Size(160, 23)
        Me.cmbGroup.TabIndex = 4
        '
        'btnLoad
        '
        Me.btnLoad.Text = "Load Table"
        Me.btnLoad.UseVisualStyleBackColor = True
        Me.btnLoad.Location = New System.Drawing.Point(150, 132)
        Me.btnLoad.Name = "btnLoad"
        Me.btnLoad.Size = New System.Drawing.Size(110, 30)
        Me.btnLoad.TabIndex = 5
        '
        'btnExport
        '
        Me.btnExport.Text = "Export"
        Me.btnExport.UseVisualStyleBackColor = True
        Me.btnExport.Location = New System.Drawing.Point(270, 132)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Size = New System.Drawing.Size(100, 30)
        Me.btnExport.TabIndex = 6
        '
        'btnPrintPreview
        '
        Me.btnPrintPreview.Text = "Print Preview"
        Me.btnPrintPreview.UseVisualStyleBackColor = True
        Me.btnPrintPreview.Location = New System.Drawing.Point(380, 132)
        Me.btnPrintPreview.Name = "btnPrintPreview"
        Me.btnPrintPreview.Size = New System.Drawing.Size(110, 30)
        Me.btnPrintPreview.TabIndex = 7
        '
        'lblRankingNote
        '
        Me.lblRankingNote.AutoSize = True
        Me.lblRankingNote.ForeColor = System.Drawing.Color.DimGray
        Me.lblRankingNote.Text = "Ranking: points, then goal difference, then goals scored (according to competition rules)."
        Me.lblRankingNote.Location = New System.Drawing.Point(20, 177)
        Me.lblRankingNote.Name = "lblRankingNote"
        Me.lblRankingNote.Size = New System.Drawing.Size(600, 15)
        Me.lblRankingNote.TabIndex = 8
        '
        'dgvStandings
        '
        Me.dgvStandings.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.dgvStandings.AllowUserToAddRows = False
        Me.dgvStandings.AllowUserToDeleteRows = False
        Me.dgvStandings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvStandings.BackgroundColor = System.Drawing.Color.White
        Me.dgvStandings.MultiSelect = False
        Me.dgvStandings.ReadOnly = True
        Me.dgvStandings.RowHeadersVisible = False
        Me.dgvStandings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvStandings.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colStandingsPos, Me.colStandingsTeam, Me.colStandingsP, Me.colStandingsW, Me.colStandingsD, Me.colStandingsL, Me.colStandingsGf, Me.colStandingsGa, Me.colStandingsGd, Me.colStandingsPts})
        Me.dgvStandings.Location = New System.Drawing.Point(20, 202)
        Me.dgvStandings.Name = "dgvStandings"
        Me.dgvStandings.Size = New System.Drawing.Size(804, 230)
        Me.dgvStandings.TabIndex = 9
        '
        'colStandingsPos
        '
        Me.colStandingsPos.HeaderText = "POS"
        Me.colStandingsPos.Name = "colStandingsPos"
        Me.colStandingsPos.ReadOnly = True
        '
        'colStandingsTeam
        '
        Me.colStandingsTeam.HeaderText = "TEAM"
        Me.colStandingsTeam.Name = "colStandingsTeam"
        Me.colStandingsTeam.ReadOnly = True
        '
        'colStandingsP
        '
        Me.colStandingsP.HeaderText = "P"
        Me.colStandingsP.Name = "colStandingsP"
        Me.colStandingsP.ReadOnly = True
        '
        'colStandingsW
        '
        Me.colStandingsW.HeaderText = "W"
        Me.colStandingsW.Name = "colStandingsW"
        Me.colStandingsW.ReadOnly = True
        '
        'colStandingsD
        '
        Me.colStandingsD.HeaderText = "D"
        Me.colStandingsD.Name = "colStandingsD"
        Me.colStandingsD.ReadOnly = True
        '
        'colStandingsL
        '
        Me.colStandingsL.HeaderText = "L"
        Me.colStandingsL.Name = "colStandingsL"
        Me.colStandingsL.ReadOnly = True
        '
        'colStandingsGf
        '
        Me.colStandingsGf.HeaderText = "GF"
        Me.colStandingsGf.Name = "colStandingsGf"
        Me.colStandingsGf.ReadOnly = True
        '
        'colStandingsGa
        '
        Me.colStandingsGa.HeaderText = "GA"
        Me.colStandingsGa.Name = "colStandingsGa"
        Me.colStandingsGa.ReadOnly = True
        '
        'colStandingsGd
        '
        Me.colStandingsGd.HeaderText = "GD"
        Me.colStandingsGd.Name = "colStandingsGd"
        Me.colStandingsGd.ReadOnly = True
        '
        'colStandingsPts
        '
        Me.colStandingsPts.HeaderText = "PTS"
        Me.colStandingsPts.Name = "colStandingsPts"
        Me.colStandingsPts.ReadOnly = True
        '
        'printDocument1
        '
        Me.printDocument1.DocumentName = "Tournament Standings"
        '
        'printPreviewDialog1
        '
        Me.printPreviewDialog1.Name = "printPreviewDialog1"
        Me.printPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.printPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.printPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.printPreviewDialog1.Document = Me.printDocument1
        Me.printPreviewDialog1.Enabled = True
        Me.printPreviewDialog1.Visible = False
        Me.printPreviewDialog1.UseAntiAlias = True
        '
        'FrmStandings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(860, 457)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.lblTournament)
        Me.Controls.Add(Me.cmbTournament)
        Me.Controls.Add(Me.lblGroup)
        Me.Controls.Add(Me.cmbGroup)
        Me.Controls.Add(Me.btnLoad)
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.btnPrintPreview)
        Me.Controls.Add(Me.lblRankingNote)
        Me.Controls.Add(Me.dgvStandings)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "FrmStandings"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Standings"
        CType(Me.dgvStandings, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As System.Windows.Forms.Label
    Friend WithEvents lblTournament As System.Windows.Forms.Label
    Friend WithEvents cmbTournament As System.Windows.Forms.ComboBox
    Friend WithEvents lblGroup As System.Windows.Forms.Label
    Friend WithEvents cmbGroup As System.Windows.Forms.ComboBox
    Friend WithEvents btnLoad As System.Windows.Forms.Button
    Friend WithEvents btnExport As System.Windows.Forms.Button
    Friend WithEvents btnPrintPreview As System.Windows.Forms.Button
    Friend WithEvents lblRankingNote As System.Windows.Forms.Label
    Friend WithEvents dgvStandings As System.Windows.Forms.DataGridView
    Friend WithEvents colStandingsPos As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStandingsTeam As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStandingsP As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStandingsW As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStandingsD As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStandingsL As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStandingsGf As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStandingsGa As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStandingsGd As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents colStandingsPts As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents printDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents printPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog

End Class
