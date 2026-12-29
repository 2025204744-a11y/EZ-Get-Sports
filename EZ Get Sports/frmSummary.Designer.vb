<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSummary
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblTransactionSummary = New System.Windows.Forms.Label()
        Me.lblTotal = New System.Windows.Forms.Label()
        Me.lblAverage = New System.Windows.Forms.Label()
        Me.lblMax = New System.Windows.Forms.Label()
        Me.lblMin = New System.Windows.Forms.Label()
        Me.lblClosing = New System.Windows.Forms.Label()
        Me.lblTotalPayment = New System.Windows.Forms.Label()
        Me.lblAveragePayment = New System.Windows.Forms.Label()
        Me.lblMaxPayment = New System.Windows.Forms.Label()
        Me.lblMinPayment = New System.Windows.Forms.Label()
        Me.lblClosingAmount = New System.Windows.Forms.Label()
        Me.btnGenerate = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnMenu = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.chkLstTransaction = New System.Windows.Forms.CheckedListBox()
        Me.lblStatusAmount = New System.Windows.Forms.Label()
        Me.lblTotalReceipt = New System.Windows.Forms.Label()
        Me.lblAverageReceipt = New System.Windows.Forms.Label()
        Me.lblMaxReceipt = New System.Windows.Forms.Label()
        Me.lblMinReceipt = New System.Windows.Forms.Label()
        Me.lblTotalAll = New System.Windows.Forms.Label()
        Me.lblAverageAll = New System.Windows.Forms.Label()
        Me.lblMaxAll = New System.Windows.Forms.Label()
        Me.lblMinAll = New System.Windows.Forms.Label()
        Me.lblPayment = New System.Windows.Forms.Label()
        Me.lblReceipt = New System.Windows.Forms.Label()
        Me.lblAll = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblTransactionSummary
        '
        Me.lblTransactionSummary.AutoSize = True
        Me.lblTransactionSummary.Location = New System.Drawing.Point(56, 53)
        Me.lblTransactionSummary.Name = "lblTransactionSummary"
        Me.lblTransactionSummary.Size = New System.Drawing.Size(138, 16)
        Me.lblTransactionSummary.TabIndex = 0
        Me.lblTransactionSummary.Text = "Transaction Summary"
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Location = New System.Drawing.Point(272, 93)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(86, 16)
        Me.lblTotal.TabIndex = 3
        Me.lblTotal.Text = "Total Amount"
        '
        'lblAverage
        '
        Me.lblAverage.AutoSize = True
        Me.lblAverage.Location = New System.Drawing.Point(272, 136)
        Me.lblAverage.Name = "lblAverage"
        Me.lblAverage.Size = New System.Drawing.Size(107, 16)
        Me.lblAverage.TabIndex = 4
        Me.lblAverage.Text = "Average Amount"
        '
        'lblMax
        '
        Me.lblMax.AutoSize = True
        Me.lblMax.Location = New System.Drawing.Point(272, 178)
        Me.lblMax.Name = "lblMax"
        Me.lblMax.Size = New System.Drawing.Size(89, 16)
        Me.lblMax.TabIndex = 5
        Me.lblMax.Text = "Highest (Max)"
        '
        'lblMin
        '
        Me.lblMin.AutoSize = True
        Me.lblMin.Location = New System.Drawing.Point(272, 220)
        Me.lblMin.Name = "lblMin"
        Me.lblMin.Size = New System.Drawing.Size(81, 16)
        Me.lblMin.TabIndex = 6
        Me.lblMin.Text = "Lowest (Min)"
        '
        'lblClosing
        '
        Me.lblClosing.AutoSize = True
        Me.lblClosing.Location = New System.Drawing.Point(272, 258)
        Me.lblClosing.Name = "lblClosing"
        Me.lblClosing.Size = New System.Drawing.Size(105, 16)
        Me.lblClosing.TabIndex = 7
        Me.lblClosing.Text = "Closing Balance"
        '
        'lblTotalPayment
        '
        Me.lblTotalPayment.AutoSize = True
        Me.lblTotalPayment.Location = New System.Drawing.Point(467, 93)
        Me.lblTotalPayment.Name = "lblTotalPayment"
        Me.lblTotalPayment.Size = New System.Drawing.Size(63, 16)
        Me.lblTotalPayment.TabIndex = 8
        Me.lblTotalPayment.Text = "RMXX.XX"
        '
        'lblAveragePayment
        '
        Me.lblAveragePayment.AutoSize = True
        Me.lblAveragePayment.Location = New System.Drawing.Point(467, 136)
        Me.lblAveragePayment.Name = "lblAveragePayment"
        Me.lblAveragePayment.Size = New System.Drawing.Size(63, 16)
        Me.lblAveragePayment.TabIndex = 9
        Me.lblAveragePayment.Text = "RMXX.XX"
        '
        'lblMaxPayment
        '
        Me.lblMaxPayment.AutoSize = True
        Me.lblMaxPayment.Location = New System.Drawing.Point(467, 178)
        Me.lblMaxPayment.Name = "lblMaxPayment"
        Me.lblMaxPayment.Size = New System.Drawing.Size(63, 16)
        Me.lblMaxPayment.TabIndex = 10
        Me.lblMaxPayment.Text = "RMXX.XX"
        '
        'lblMinPayment
        '
        Me.lblMinPayment.AutoSize = True
        Me.lblMinPayment.Location = New System.Drawing.Point(467, 220)
        Me.lblMinPayment.Name = "lblMinPayment"
        Me.lblMinPayment.Size = New System.Drawing.Size(63, 16)
        Me.lblMinPayment.TabIndex = 11
        Me.lblMinPayment.Text = "RMXX.XX"
        '
        'lblClosingAmount
        '
        Me.lblClosingAmount.AutoSize = True
        Me.lblClosingAmount.Location = New System.Drawing.Point(467, 258)
        Me.lblClosingAmount.Name = "lblClosingAmount"
        Me.lblClosingAmount.Size = New System.Drawing.Size(63, 16)
        Me.lblClosingAmount.TabIndex = 12
        Me.lblClosingAmount.Text = "RMXX.XX"
        '
        'btnGenerate
        '
        Me.btnGenerate.Location = New System.Drawing.Point(333, 365)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(120, 25)
        Me.btnGenerate.TabIndex = 13
        Me.btnGenerate.Text = "Generate Report"
        Me.btnGenerate.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClear.Location = New System.Drawing.Point(470, 365)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(120, 25)
        Me.btnClear.TabIndex = 14
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnMenu
        '
        Me.btnMenu.Location = New System.Drawing.Point(606, 365)
        Me.btnMenu.Name = "btnMenu"
        Me.btnMenu.Size = New System.Drawing.Size(120, 25)
        Me.btnMenu.TabIndex = 15
        Me.btnMenu.Text = "Menu"
        Me.btnMenu.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(272, 310)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(137, 16)
        Me.lblStatus.TabIndex = 16
        Me.lblStatus.Text = "Cash Balance Status: "
        '
        'chkLstTransaction
        '
        Me.chkLstTransaction.FormattingEnabled = True
        Me.chkLstTransaction.Location = New System.Drawing.Point(59, 93)
        Me.chkLstTransaction.Name = "chkLstTransaction"
        Me.chkLstTransaction.Size = New System.Drawing.Size(148, 208)
        Me.chkLstTransaction.TabIndex = 17
        '
        'lblStatusAmount
        '
        Me.lblStatusAmount.AutoSize = True
        Me.lblStatusAmount.Location = New System.Drawing.Point(467, 310)
        Me.lblStatusAmount.Name = "lblStatusAmount"
        Me.lblStatusAmount.Size = New System.Drawing.Size(146, 16)
        Me.lblStatusAmount.TabIndex = 18
        Me.lblStatusAmount.Text = "GOOD AVERAGE BAD"
        '
        'lblTotalReceipt
        '
        Me.lblTotalReceipt.AutoSize = True
        Me.lblTotalReceipt.Location = New System.Drawing.Point(588, 93)
        Me.lblTotalReceipt.Name = "lblTotalReceipt"
        Me.lblTotalReceipt.Size = New System.Drawing.Size(63, 16)
        Me.lblTotalReceipt.TabIndex = 19
        Me.lblTotalReceipt.Text = "RMXX.XX"
        '
        'lblAverageReceipt
        '
        Me.lblAverageReceipt.AutoSize = True
        Me.lblAverageReceipt.Location = New System.Drawing.Point(588, 136)
        Me.lblAverageReceipt.Name = "lblAverageReceipt"
        Me.lblAverageReceipt.Size = New System.Drawing.Size(63, 16)
        Me.lblAverageReceipt.TabIndex = 20
        Me.lblAverageReceipt.Text = "RMXX.XX"
        '
        'lblMaxReceipt
        '
        Me.lblMaxReceipt.AutoSize = True
        Me.lblMaxReceipt.Location = New System.Drawing.Point(588, 178)
        Me.lblMaxReceipt.Name = "lblMaxReceipt"
        Me.lblMaxReceipt.Size = New System.Drawing.Size(63, 16)
        Me.lblMaxReceipt.TabIndex = 21
        Me.lblMaxReceipt.Text = "RMXX.XX"
        '
        'lblMinReceipt
        '
        Me.lblMinReceipt.AutoSize = True
        Me.lblMinReceipt.Location = New System.Drawing.Point(588, 220)
        Me.lblMinReceipt.Name = "lblMinReceipt"
        Me.lblMinReceipt.Size = New System.Drawing.Size(63, 16)
        Me.lblMinReceipt.TabIndex = 22
        Me.lblMinReceipt.Text = "RMXX.XX"
        '
        'lblTotalAll
        '
        Me.lblTotalAll.AutoSize = True
        Me.lblTotalAll.Location = New System.Drawing.Point(703, 93)
        Me.lblTotalAll.Name = "lblTotalAll"
        Me.lblTotalAll.Size = New System.Drawing.Size(63, 16)
        Me.lblTotalAll.TabIndex = 23
        Me.lblTotalAll.Text = "RMXX.XX"
        '
        'lblAverageAll
        '
        Me.lblAverageAll.AutoSize = True
        Me.lblAverageAll.Location = New System.Drawing.Point(703, 136)
        Me.lblAverageAll.Name = "lblAverageAll"
        Me.lblAverageAll.Size = New System.Drawing.Size(63, 16)
        Me.lblAverageAll.TabIndex = 24
        Me.lblAverageAll.Text = "RMXX.XX"
        '
        'lblMaxAll
        '
        Me.lblMaxAll.AutoSize = True
        Me.lblMaxAll.Location = New System.Drawing.Point(703, 178)
        Me.lblMaxAll.Name = "lblMaxAll"
        Me.lblMaxAll.Size = New System.Drawing.Size(63, 16)
        Me.lblMaxAll.TabIndex = 25
        Me.lblMaxAll.Text = "RMXX.XX"
        '
        'lblMinAll
        '
        Me.lblMinAll.AutoSize = True
        Me.lblMinAll.Location = New System.Drawing.Point(703, 220)
        Me.lblMinAll.Name = "lblMinAll"
        Me.lblMinAll.Size = New System.Drawing.Size(63, 16)
        Me.lblMinAll.TabIndex = 26
        Me.lblMinAll.Text = "RMXX.XX"
        '
        'lblPayment
        '
        Me.lblPayment.AutoSize = True
        Me.lblPayment.Location = New System.Drawing.Point(468, 52)
        Me.lblPayment.Name = "lblPayment"
        Me.lblPayment.Size = New System.Drawing.Size(60, 16)
        Me.lblPayment.TabIndex = 27
        Me.lblPayment.Text = "Payment"
        '
        'lblReceipt
        '
        Me.lblReceipt.AutoSize = True
        Me.lblReceipt.Location = New System.Drawing.Point(592, 53)
        Me.lblReceipt.Name = "lblReceipt"
        Me.lblReceipt.Size = New System.Drawing.Size(54, 16)
        Me.lblReceipt.TabIndex = 28
        Me.lblReceipt.Text = "Receipt"
        '
        'lblAll
        '
        Me.lblAll.AutoSize = True
        Me.lblAll.Location = New System.Drawing.Point(723, 53)
        Me.lblAll.Name = "lblAll"
        Me.lblAll.Size = New System.Drawing.Size(22, 16)
        Me.lblAll.TabIndex = 29
        Me.lblAll.Text = "All"
        '
        'frmSummary
        '
        Me.AcceptButton = Me.btnGenerate
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.CancelButton = Me.btnClear
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblAll)
        Me.Controls.Add(Me.lblReceipt)
        Me.Controls.Add(Me.lblPayment)
        Me.Controls.Add(Me.lblMinAll)
        Me.Controls.Add(Me.lblMaxAll)
        Me.Controls.Add(Me.lblAverageAll)
        Me.Controls.Add(Me.lblTotalAll)
        Me.Controls.Add(Me.lblMinReceipt)
        Me.Controls.Add(Me.lblMaxReceipt)
        Me.Controls.Add(Me.lblAverageReceipt)
        Me.Controls.Add(Me.lblTotalReceipt)
        Me.Controls.Add(Me.lblStatusAmount)
        Me.Controls.Add(Me.chkLstTransaction)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.btnMenu)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnGenerate)
        Me.Controls.Add(Me.lblClosingAmount)
        Me.Controls.Add(Me.lblMinPayment)
        Me.Controls.Add(Me.lblMaxPayment)
        Me.Controls.Add(Me.lblAveragePayment)
        Me.Controls.Add(Me.lblTotalPayment)
        Me.Controls.Add(Me.lblClosing)
        Me.Controls.Add(Me.lblMin)
        Me.Controls.Add(Me.lblMax)
        Me.Controls.Add(Me.lblAverage)
        Me.Controls.Add(Me.lblTotal)
        Me.Controls.Add(Me.lblTransactionSummary)
        Me.Name = "frmSummary"
        Me.Text = "Petty Cash"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblTransactionSummary As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents lblAverage As Label
    Friend WithEvents lblMax As Label
    Friend WithEvents lblMin As Label
    Friend WithEvents lblClosing As Label
    Friend WithEvents lblTotalPayment As Label
    Friend WithEvents lblAveragePayment As Label
    Friend WithEvents lblMaxPayment As Label
    Friend WithEvents lblMinPayment As Label
    Friend WithEvents lblClosingAmount As Label
    Friend WithEvents btnGenerate As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnMenu As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents chkLstTransaction As CheckedListBox
    Friend WithEvents lblStatusAmount As Label
    Friend WithEvents lblTotalReceipt As Label
    Friend WithEvents lblAverageReceipt As Label
    Friend WithEvents lblMaxReceipt As Label
    Friend WithEvents lblMinReceipt As Label
    Friend WithEvents lblTotalAll As Label
    Friend WithEvents lblAverageAll As Label
    Friend WithEvents lblMaxAll As Label
    Friend WithEvents lblMinAll As Label
    Friend WithEvents lblPayment As Label
    Friend WithEvents lblReceipt As Label
    Friend WithEvents lblAll As Label
End Class
