Partial Class FrmReports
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
        Me.lblReportType = New System.Windows.Forms.Label()
        Me.cmbReportType = New System.Windows.Forms.ComboBox()
        Me.lblTournament = New System.Windows.Forms.Label()
        Me.cmbTournament = New System.Windows.Forms.ComboBox()
        Me.btnGenerate = New System.Windows.Forms.Button()
        Me.btnExport = New System.Windows.Forms.Button()
        Me.btnPrintPreview = New System.Windows.Forms.Button()
        Me.dgvReport = New System.Windows.Forms.DataGridView()
        Me.printDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.printPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.SuspendLayout()
        CType(Me.dgvReport, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.ForeColor = System.Drawing.Color.MidnightBlue
        Me.lblHeading.Text = "Reports"
        Me.lblHeading.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeading.Location = New System.Drawing.Point(20, 15)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(52, 15)
        Me.lblHeading.TabIndex = 0
        '
        'lblReportType
        '
        Me.lblReportType.AutoSize = True
        Me.lblReportType.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblReportType.Text = "Report:"
        Me.lblReportType.Location = New System.Drawing.Point(20, 63)
        Me.lblReportType.Name = "lblReportType"
        Me.lblReportType.Size = New System.Drawing.Size(52, 15)
        Me.lblReportType.TabIndex = 1
        '
        'cmbReportType
        '
        Me.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbReportType.FormattingEnabled = True
        Me.cmbReportType.Items.AddRange(New Object() {"Team list", "Player list", "Fixtures", "Match results", "Standings"})
        Me.cmbReportType.Location = New System.Drawing.Point(150, 60)
        Me.cmbReportType.Name = "cmbReportType"
        Me.cmbReportType.Size = New System.Drawing.Size(240, 23)
        Me.cmbReportType.TabIndex = 2
        '
        'lblTournament
        '
        Me.lblTournament.AutoSize = True
        Me.lblTournament.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblTournament.Text = "Tournament:"
        Me.lblTournament.Location = New System.Drawing.Point(20, 99)
        Me.lblTournament.Name = "lblTournament"
        Me.lblTournament.Size = New System.Drawing.Size(78, 15)
        Me.lblTournament.TabIndex = 3
        '
        'cmbTournament
        '
        Me.cmbTournament.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTournament.FormattingEnabled = True
        Me.cmbTournament.Location = New System.Drawing.Point(150, 96)
        Me.cmbTournament.Name = "cmbTournament"
        Me.cmbTournament.Size = New System.Drawing.Size(240, 23)
        Me.cmbTournament.TabIndex = 4
        '
        'btnGenerate
        '
        Me.btnGenerate.Text = "Generate"
        Me.btnGenerate.UseVisualStyleBackColor = True
        Me.btnGenerate.Location = New System.Drawing.Point(150, 132)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(110, 30)
        Me.btnGenerate.TabIndex = 5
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
        'dgvReport
        '
        Me.dgvReport.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
        Me.dgvReport.AllowUserToAddRows = False
        Me.dgvReport.AllowUserToDeleteRows = False
        Me.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvReport.BackgroundColor = System.Drawing.Color.White
        Me.dgvReport.MultiSelect = False
        Me.dgvReport.ReadOnly = True
        Me.dgvReport.RowHeadersVisible = False
        Me.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvReport.Location = New System.Drawing.Point(20, 177)
        Me.dgvReport.Name = "dgvReport"
        Me.dgvReport.Size = New System.Drawing.Size(804, 230)
        Me.dgvReport.TabIndex = 8
        '
        'printDocument1
        '
       
        Me.printDocument1.DocumentName = "Tournament Report"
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
        'FrmReports
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(860, 432)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.lblReportType)
        Me.Controls.Add(Me.cmbReportType)
        Me.Controls.Add(Me.lblTournament)
        Me.Controls.Add(Me.cmbTournament)
        Me.Controls.Add(Me.btnGenerate)
        Me.Controls.Add(Me.btnExport)
        Me.Controls.Add(Me.btnPrintPreview)
        Me.Controls.Add(Me.dgvReport)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Name = "FrmReports"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Reports"
        CType(Me.dgvReport, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblHeading As System.Windows.Forms.Label
    Friend WithEvents lblReportType As System.Windows.Forms.Label
    Friend WithEvents cmbReportType As System.Windows.Forms.ComboBox
    Friend WithEvents lblTournament As System.Windows.Forms.Label
    Friend WithEvents cmbTournament As System.Windows.Forms.ComboBox
    Friend WithEvents btnGenerate As System.Windows.Forms.Button
    Friend WithEvents btnExport As System.Windows.Forms.Button
    Friend WithEvents btnPrintPreview As System.Windows.Forms.Button
    Friend WithEvents dgvReport As System.Windows.Forms.DataGridView
    Friend WithEvents printDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents printPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog

End Class
