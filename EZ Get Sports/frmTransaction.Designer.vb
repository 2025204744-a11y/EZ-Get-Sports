<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTransaction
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
        Me.lblDescription = New System.Windows.Forms.Label()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.grpType = New System.Windows.Forms.GroupBox()
        Me.radPayment = New System.Windows.Forms.RadioButton()
        Me.radReceipt = New System.Windows.Forms.RadioButton()
        Me.lblAmount = New System.Windows.Forms.Label()
        Me.txtAmount = New System.Windows.Forms.TextBox()
        Me.btnEnter = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnMenu = New System.Windows.Forms.Button()
        Me.lblHeadingTotalReceipt = New System.Windows.Forms.Label()
        Me.lblHeadingTotalPayment = New System.Windows.Forms.Label()
        Me.lblHeadingTotalTransaction = New System.Windows.Forms.Label()
        Me.lblAmountReceipt = New System.Windows.Forms.Label()
        Me.lblAmountPayment = New System.Windows.Forms.Label()
        Me.lblAmountTotalTransaction = New System.Windows.Forms.Label()
        Me.btnSummary = New System.Windows.Forms.Button()
        Me.lblHeading = New System.Windows.Forms.Label()
        Me.grpType.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.BackColor = System.Drawing.Color.Transparent
        Me.lblDescription.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDescription.Location = New System.Drawing.Point(48, 81)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(188, 23)
        Me.lblDescription.TabIndex = 0
        Me.lblDescription.Text = "Transaction Description"
        '
        'txtDescription
        '
        Me.txtDescription.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtDescription.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDescription.Location = New System.Drawing.Point(52, 124)
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(230, 30)
        Me.txtDescription.TabIndex = 1
        '
        'grpType
        '
        Me.grpType.BackColor = System.Drawing.Color.LightGray
        Me.grpType.Controls.Add(Me.radPayment)
        Me.grpType.Controls.Add(Me.radReceipt)
        Me.grpType.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpType.Location = New System.Drawing.Point(53, 285)
        Me.grpType.Name = "grpType"
        Me.grpType.Size = New System.Drawing.Size(340, 79)
        Me.grpType.TabIndex = 2
        Me.grpType.TabStop = False
        Me.grpType.Text = "Transaction Type"
        '
        'radPayment
        '
        Me.radPayment.AutoSize = True
        Me.radPayment.BackColor = System.Drawing.Color.Transparent
        Me.radPayment.Location = New System.Drawing.Point(170, 29)
        Me.radPayment.Name = "radPayment"
        Me.radPayment.Size = New System.Drawing.Size(141, 27)
        Me.radPayment.TabIndex = 1
        Me.radPayment.TabStop = True
        Me.radPayment.Text = "Cash Payment"
        Me.radPayment.UseVisualStyleBackColor = False
        '
        'radReceipt
        '
        Me.radReceipt.AutoSize = True
        Me.radReceipt.BackColor = System.Drawing.Color.Transparent
        Me.radReceipt.Location = New System.Drawing.Point(18, 29)
        Me.radReceipt.Name = "radReceipt"
        Me.radReceipt.Size = New System.Drawing.Size(130, 27)
        Me.radReceipt.TabIndex = 0
        Me.radReceipt.TabStop = True
        Me.radReceipt.Text = "Cash Receipt"
        Me.radReceipt.UseVisualStyleBackColor = False
        '
        'lblAmount
        '
        Me.lblAmount.AutoSize = True
        Me.lblAmount.BackColor = System.Drawing.Color.Transparent
        Me.lblAmount.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAmount.Location = New System.Drawing.Point(48, 164)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Size = New System.Drawing.Size(164, 23)
        Me.lblAmount.TabIndex = 3
        Me.lblAmount.Text = "Transaction Amount"
        '
        'txtAmount
        '
        Me.txtAmount.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtAmount.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAmount.Location = New System.Drawing.Point(52, 217)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(159, 30)
        Me.txtAmount.TabIndex = 4
        '
        'btnEnter
        '
        Me.btnEnter.BackColor = System.Drawing.Color.MistyRose
        Me.btnEnter.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEnter.Location = New System.Drawing.Point(128, 395)
        Me.btnEnter.Name = "btnEnter"
        Me.btnEnter.Size = New System.Drawing.Size(125, 32)
        Me.btnEnter.TabIndex = 5
        Me.btnEnter.Text = "Enter"
        Me.btnEnter.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.MistyRose
        Me.btnClear.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.Location = New System.Drawing.Point(280, 395)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(125, 32)
        Me.btnClear.TabIndex = 6
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnMenu
        '
        Me.btnMenu.BackColor = System.Drawing.Color.MistyRose
        Me.btnMenu.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMenu.Location = New System.Drawing.Point(584, 395)
        Me.btnMenu.Name = "btnMenu"
        Me.btnMenu.Size = New System.Drawing.Size(125, 32)
        Me.btnMenu.TabIndex = 7
        Me.btnMenu.Text = "Menu"
        Me.btnMenu.UseVisualStyleBackColor = False
        '
        'lblHeadingTotalReceipt
        '
        Me.lblHeadingTotalReceipt.AutoSize = True
        Me.lblHeadingTotalReceipt.BackColor = System.Drawing.Color.Transparent
        Me.lblHeadingTotalReceipt.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeadingTotalReceipt.Location = New System.Drawing.Point(397, 124)
        Me.lblHeadingTotalReceipt.Name = "lblHeadingTotalReceipt"
        Me.lblHeadingTotalReceipt.Size = New System.Drawing.Size(150, 23)
        Me.lblHeadingTotalReceipt.TabIndex = 8
        Me.lblHeadingTotalReceipt.Text = "Total Cash Receipt"
        '
        'lblHeadingTotalPayment
        '
        Me.lblHeadingTotalPayment.AutoSize = True
        Me.lblHeadingTotalPayment.BackColor = System.Drawing.Color.Transparent
        Me.lblHeadingTotalPayment.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeadingTotalPayment.Location = New System.Drawing.Point(397, 173)
        Me.lblHeadingTotalPayment.Name = "lblHeadingTotalPayment"
        Me.lblHeadingTotalPayment.Size = New System.Drawing.Size(161, 23)
        Me.lblHeadingTotalPayment.TabIndex = 9
        Me.lblHeadingTotalPayment.Text = "Total Cash Payment"
        '
        'lblHeadingTotalTransaction
        '
        Me.lblHeadingTotalTransaction.AutoSize = True
        Me.lblHeadingTotalTransaction.BackColor = System.Drawing.Color.Transparent
        Me.lblHeadingTotalTransaction.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeadingTotalTransaction.Location = New System.Drawing.Point(397, 222)
        Me.lblHeadingTotalTransaction.Name = "lblHeadingTotalTransaction"
        Me.lblHeadingTotalTransaction.Size = New System.Drawing.Size(216, 23)
        Me.lblHeadingTotalTransaction.TabIndex = 10
        Me.lblHeadingTotalTransaction.Text = "Total Transaction Recorded"
        '
        'lblAmountReceipt
        '
        Me.lblAmountReceipt.AutoSize = True
        Me.lblAmountReceipt.BackColor = System.Drawing.Color.Transparent
        Me.lblAmountReceipt.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblAmountReceipt.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAmountReceipt.Location = New System.Drawing.Point(676, 124)
        Me.lblAmountReceipt.Name = "lblAmountReceipt"
        Me.lblAmountReceipt.Size = New System.Drawing.Size(88, 25)
        Me.lblAmountReceipt.TabIndex = 11
        Me.lblAmountReceipt.Text = "RMXX.XX"
        '
        'lblAmountPayment
        '
        Me.lblAmountPayment.AutoSize = True
        Me.lblAmountPayment.BackColor = System.Drawing.Color.Transparent
        Me.lblAmountPayment.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblAmountPayment.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAmountPayment.Location = New System.Drawing.Point(676, 171)
        Me.lblAmountPayment.Name = "lblAmountPayment"
        Me.lblAmountPayment.Size = New System.Drawing.Size(88, 25)
        Me.lblAmountPayment.TabIndex = 12
        Me.lblAmountPayment.Text = "RMXX.XX"
        '
        'lblAmountTotalTransaction
        '
        Me.lblAmountTotalTransaction.AutoSize = True
        Me.lblAmountTotalTransaction.BackColor = System.Drawing.Color.Transparent
        Me.lblAmountTotalTransaction.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblAmountTotalTransaction.Font = New System.Drawing.Font("Segoe UI", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAmountTotalTransaction.Location = New System.Drawing.Point(706, 222)
        Me.lblAmountTotalTransaction.Name = "lblAmountTotalTransaction"
        Me.lblAmountTotalTransaction.Size = New System.Drawing.Size(34, 25)
        Me.lblAmountTotalTransaction.TabIndex = 13
        Me.lblAmountTotalTransaction.Text = "XX"
        '
        'btnSummary
        '
        Me.btnSummary.BackColor = System.Drawing.Color.MistyRose
        Me.btnSummary.Font = New System.Drawing.Font("Segoe UI Semibold", 10.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSummary.Location = New System.Drawing.Point(432, 395)
        Me.btnSummary.Name = "btnSummary"
        Me.btnSummary.Size = New System.Drawing.Size(125, 32)
        Me.btnSummary.TabIndex = 14
        Me.btnSummary.Text = "Summary"
        Me.btnSummary.UseVisualStyleBackColor = False
        '
        'lblHeading
        '
        Me.lblHeading.AutoSize = True
        Me.lblHeading.Font = New System.Drawing.Font("Segoe UI", 10.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHeading.Location = New System.Drawing.Point(49, 20)
        Me.lblHeading.Name = "lblHeading"
        Me.lblHeading.Size = New System.Drawing.Size(111, 25)
        Me.lblHeading.TabIndex = 15
        Me.lblHeading.Text = "Transaction"
        '
        'frmTransaction
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlLight
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblHeading)
        Me.Controls.Add(Me.btnSummary)
        Me.Controls.Add(Me.lblAmountTotalTransaction)
        Me.Controls.Add(Me.lblAmountPayment)
        Me.Controls.Add(Me.lblAmountReceipt)
        Me.Controls.Add(Me.lblHeadingTotalTransaction)
        Me.Controls.Add(Me.lblHeadingTotalPayment)
        Me.Controls.Add(Me.lblHeadingTotalReceipt)
        Me.Controls.Add(Me.btnMenu)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnEnter)
        Me.Controls.Add(Me.txtAmount)
        Me.Controls.Add(Me.lblAmount)
        Me.Controls.Add(Me.grpType)
        Me.Controls.Add(Me.txtDescription)
        Me.Controls.Add(Me.lblDescription)
        Me.Name = "frmTransaction"
        Me.Text = "Transaction"
        Me.grpType.ResumeLayout(False)
        Me.grpType.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblDescription As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents grpType As GroupBox
    Friend WithEvents radPayment As RadioButton
    Friend WithEvents radReceipt As RadioButton
    Friend WithEvents lblAmount As Label
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents btnEnter As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnMenu As Button
    Friend WithEvents lblHeadingTotalReceipt As Label
    Friend WithEvents lblHeadingTotalPayment As Label
    Friend WithEvents lblHeadingTotalTransaction As Label
    Friend WithEvents lblAmountReceipt As Label
    Friend WithEvents lblAmountPayment As Label
    Friend WithEvents lblAmountTotalTransaction As Label
    Friend WithEvents btnSummary As Button
    Friend WithEvents lblHeading As Label
End Class
