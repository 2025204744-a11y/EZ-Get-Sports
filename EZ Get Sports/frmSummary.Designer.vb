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
        Me.lblTransactionSummary.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTransactionSummary.Location = New System.Drawing.Point(35, 48)
        Me.lblTransactionSummary.Name = "lblTransactionSummary"
        Me.lblTransactionSummary.Size = New System.Drawing.Size(197, 25)
        Me.lblTransactionSummary.TabIndex = 0
        Me.lblTransactionSummary.Text = "Transaction Summary"
        '
        'lblTotal
        '
        Me.lblTotal.AutoSize = True
        Me.lblTotal.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotal.Location = New System.Drawing.Point(333, 90)
        Me.lblTotal.Name = "lblTotal"
        Me.lblTotal.Size = New System.Drawing.Size(113, 23)
        Me.lblTotal.TabIndex = 3
        Me.lblTotal.Text = "Total Amount"
        '
        'lblAverage
        '
        Me.lblAverage.AutoSize = True
        Me.lblAverage.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAverage.Location = New System.Drawing.Point(333, 133)
        Me.lblAverage.Name = "lblAverage"
        Me.lblAverage.Size = New System.Drawing.Size(140, 23)
        Me.lblAverage.TabIndex = 4
        Me.lblAverage.Text = "Average Amount"
        '
        'lblMax
        '
        Me.lblMax.AutoSize = True
        Me.lblMax.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMax.Location = New System.Drawing.Point(333, 175)
        Me.lblMax.Name = "lblMax"
        Me.lblMax.Size = New System.Drawing.Size(120, 23)
        Me.lblMax.TabIndex = 5
        Me.lblMax.Text = "Highest (Max)"
        '
        'lblMin
        '
        Me.lblMin.AutoSize = True
        Me.lblMin.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMin.Location = New System.Drawing.Point(333, 217)
        Me.lblMin.Name = "lblMin"
        Me.lblMin.Size = New System.Drawing.Size(110, 23)
        Me.lblMin.TabIndex = 6
        Me.lblMin.Text = "Lowest (Min)"
        '
        'lblClosing
        '
        Me.lblClosing.AutoSize = True
        Me.lblClosing.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClosing.Location = New System.Drawing.Point(332, 282)
        Me.lblClosing.Name = "lblClosing"
        Me.lblClosing.Size = New System.Drawing.Size(130, 23)
        Me.lblClosing.TabIndex = 7
        Me.lblClosing.Text = "Closing Balance"
        '
        'lblTotalPayment
        '
        Me.lblTotalPayment.AutoSize = True
        Me.lblTotalPayment.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalPayment.Location = New System.Drawing.Point(637, 90)
        Me.lblTotalPayment.Name = "lblTotalPayment"
        Me.lblTotalPayment.Size = New System.Drawing.Size(86, 23)
        Me.lblTotalPayment.TabIndex = 8
        Me.lblTotalPayment.Text = "RMXX.XX"
        Me.lblTotalPayment.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblAveragePayment
        '
        Me.lblAveragePayment.AutoSize = True
        Me.lblAveragePayment.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAveragePayment.Location = New System.Drawing.Point(637, 133)
        Me.lblAveragePayment.Name = "lblAveragePayment"
        Me.lblAveragePayment.Size = New System.Drawing.Size(86, 23)
        Me.lblAveragePayment.TabIndex = 9
        Me.lblAveragePayment.Text = "RMXX.XX"
        Me.lblAveragePayment.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblMaxPayment
        '
        Me.lblMaxPayment.AutoSize = True
        Me.lblMaxPayment.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMaxPayment.Location = New System.Drawing.Point(637, 175)
        Me.lblMaxPayment.Name = "lblMaxPayment"
        Me.lblMaxPayment.Size = New System.Drawing.Size(86, 23)
        Me.lblMaxPayment.TabIndex = 10
        Me.lblMaxPayment.Text = "RMXX.XX"
        Me.lblMaxPayment.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblMinPayment
        '
        Me.lblMinPayment.AutoSize = True
        Me.lblMinPayment.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMinPayment.Location = New System.Drawing.Point(637, 217)
        Me.lblMinPayment.Name = "lblMinPayment"
        Me.lblMinPayment.Size = New System.Drawing.Size(86, 23)
        Me.lblMinPayment.TabIndex = 11
        Me.lblMinPayment.Text = "RMXX.XX"
        Me.lblMinPayment.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblClosingAmount
        '
        Me.lblClosingAmount.AutoSize = True
        Me.lblClosingAmount.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClosingAmount.Location = New System.Drawing.Point(749, 282)
        Me.lblClosingAmount.Name = "lblClosingAmount"
        Me.lblClosingAmount.Size = New System.Drawing.Size(86, 23)
        Me.lblClosingAmount.TabIndex = 12
        Me.lblClosingAmount.Text = "RMXX.XX"
        '
        'btnGenerate
        '
        Me.btnGenerate.BackColor = System.Drawing.Color.MistyRose
        Me.btnGenerate.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGenerate.ForeColor = System.Drawing.Color.Black
        Me.btnGenerate.Location = New System.Drawing.Point(208, 399)
        Me.btnGenerate.Name = "btnGenerate"
        Me.btnGenerate.Size = New System.Drawing.Size(154, 32)
        Me.btnGenerate.TabIndex = 13
        Me.btnGenerate.Text = "Generate Report"
        Me.btnGenerate.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.MistyRose
        Me.btnClear.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClear.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.Black
        Me.btnClear.Location = New System.Drawing.Point(400, 399)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(125, 32)
        Me.btnClear.TabIndex = 14
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnMenu
        '
        Me.btnMenu.BackColor = System.Drawing.Color.MistyRose
        Me.btnMenu.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMenu.ForeColor = System.Drawing.Color.Black
        Me.btnMenu.Location = New System.Drawing.Point(563, 399)
        Me.btnMenu.Name = "btnMenu"
        Me.btnMenu.Size = New System.Drawing.Size(125, 32)
        Me.btnMenu.TabIndex = 15
        Me.btnMenu.Text = "Menu"
        Me.btnMenu.UseVisualStyleBackColor = False
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(331, 341)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(172, 23)
        Me.lblStatus.TabIndex = 16
        Me.lblStatus.Text = "Cash Balance Status: "
        '
        'chkLstTransaction
        '
        Me.chkLstTransaction.FormattingEnabled = True
        Me.chkLstTransaction.Location = New System.Drawing.Point(16, 102)
        Me.chkLstTransaction.Name = "chkLstTransaction"
        Me.chkLstTransaction.Size = New System.Drawing.Size(285, 242)
        Me.chkLstTransaction.TabIndex = 17
        '
        'lblStatusAmount
        '
        Me.lblStatusAmount.AutoSize = True
        Me.lblStatusAmount.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatusAmount.Location = New System.Drawing.Point(598, 341)
        Me.lblStatusAmount.Name = "lblStatusAmount"
        Me.lblStatusAmount.Size = New System.Drawing.Size(182, 23)
        Me.lblStatusAmount.TabIndex = 18
        Me.lblStatusAmount.Text = "GOOD AVERAGE BAD"
        '
        'lblTotalReceipt
        '
        Me.lblTotalReceipt.AutoSize = True
        Me.lblTotalReceipt.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalReceipt.Location = New System.Drawing.Point(509, 90)
        Me.lblTotalReceipt.Name = "lblTotalReceipt"
        Me.lblTotalReceipt.Size = New System.Drawing.Size(86, 23)
        Me.lblTotalReceipt.TabIndex = 19
        Me.lblTotalReceipt.Text = "RMXX.XX"
        Me.lblTotalReceipt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblAverageReceipt
        '
        Me.lblAverageReceipt.AutoSize = True
        Me.lblAverageReceipt.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAverageReceipt.Location = New System.Drawing.Point(509, 133)
        Me.lblAverageReceipt.Name = "lblAverageReceipt"
        Me.lblAverageReceipt.Size = New System.Drawing.Size(86, 23)
        Me.lblAverageReceipt.TabIndex = 20
        Me.lblAverageReceipt.Text = "RMXX.XX"
        Me.lblAverageReceipt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblMaxReceipt
        '
        Me.lblMaxReceipt.AutoSize = True
        Me.lblMaxReceipt.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMaxReceipt.Location = New System.Drawing.Point(509, 175)
        Me.lblMaxReceipt.Name = "lblMaxReceipt"
        Me.lblMaxReceipt.Size = New System.Drawing.Size(86, 23)
        Me.lblMaxReceipt.TabIndex = 21
        Me.lblMaxReceipt.Text = "RMXX.XX"
        Me.lblMaxReceipt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblMinReceipt
        '
        Me.lblMinReceipt.AutoSize = True
        Me.lblMinReceipt.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMinReceipt.Location = New System.Drawing.Point(509, 217)
        Me.lblMinReceipt.Name = "lblMinReceipt"
        Me.lblMinReceipt.Size = New System.Drawing.Size(86, 23)
        Me.lblMinReceipt.TabIndex = 22
        Me.lblMinReceipt.Text = "RMXX.XX"
        Me.lblMinReceipt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblTotalAll
        '
        Me.lblTotalAll.AutoSize = True
        Me.lblTotalAll.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalAll.Location = New System.Drawing.Point(749, 90)
        Me.lblTotalAll.Name = "lblTotalAll"
        Me.lblTotalAll.Size = New System.Drawing.Size(86, 23)
        Me.lblTotalAll.TabIndex = 23
        Me.lblTotalAll.Text = "RMXX.XX"
        Me.lblTotalAll.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblAverageAll
        '
        Me.lblAverageAll.AutoSize = True
        Me.lblAverageAll.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAverageAll.Location = New System.Drawing.Point(749, 133)
        Me.lblAverageAll.Name = "lblAverageAll"
        Me.lblAverageAll.Size = New System.Drawing.Size(86, 23)
        Me.lblAverageAll.TabIndex = 24
        Me.lblAverageAll.Text = "RMXX.XX"
        Me.lblAverageAll.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblMaxAll
        '
        Me.lblMaxAll.AutoSize = True
        Me.lblMaxAll.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMaxAll.Location = New System.Drawing.Point(749, 175)
        Me.lblMaxAll.Name = "lblMaxAll"
        Me.lblMaxAll.Size = New System.Drawing.Size(86, 23)
        Me.lblMaxAll.TabIndex = 25
        Me.lblMaxAll.Text = "RMXX.XX"
        Me.lblMaxAll.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblMinAll
        '
        Me.lblMinAll.AutoSize = True
        Me.lblMinAll.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMinAll.Location = New System.Drawing.Point(749, 217)
        Me.lblMinAll.Name = "lblMinAll"
        Me.lblMinAll.Size = New System.Drawing.Size(86, 23)
        Me.lblMinAll.TabIndex = 26
        Me.lblMinAll.Text = "RMXX.XX"
        Me.lblMinAll.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblPayment
        '
        Me.lblPayment.AutoSize = True
        Me.lblPayment.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPayment.Location = New System.Drawing.Point(638, 50)
        Me.lblPayment.Name = "lblPayment"
        Me.lblPayment.Size = New System.Drawing.Size(80, 23)
        Me.lblPayment.TabIndex = 27
        Me.lblPayment.Text = "Payment"
        '
        'lblReceipt
        '
        Me.lblReceipt.AutoSize = True
        Me.lblReceipt.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblReceipt.Location = New System.Drawing.Point(513, 50)
        Me.lblReceipt.Name = "lblReceipt"
        Me.lblReceipt.Size = New System.Drawing.Size(70, 23)
        Me.lblReceipt.TabIndex = 28
        Me.lblReceipt.Text = "Receipt"
        '
        'lblAll
        '
        Me.lblAll.AutoSize = True
        Me.lblAll.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAll.Location = New System.Drawing.Point(769, 50)
        Me.lblAll.Name = "lblAll"
        Me.lblAll.Size = New System.Drawing.Size(32, 23)
        Me.lblAll.TabIndex = 29
        Me.lblAll.Text = "All"
        '
        'frmSummary
        '
        Me.AcceptButton = Me.btnGenerate
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLight
        Me.CancelButton = Me.btnClear
        Me.ClientSize = New System.Drawing.Size(904, 479)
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
