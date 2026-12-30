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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTransaction))
        Me.lblDescription = New System.Windows.Forms.Label()
        Me.txtDescription = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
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
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblDescription
        '
        Me.lblDescription.AutoSize = True
        Me.lblDescription.BackColor = System.Drawing.Color.Orange
        Me.lblDescription.Location = New System.Drawing.Point(66, 51)
        Me.lblDescription.Name = "lblDescription"
        Me.lblDescription.Size = New System.Drawing.Size(149, 16)
        Me.lblDescription.TabIndex = 0
        Me.lblDescription.Text = "Transaction Description"
        '
        'txtDescription
        '
        Me.txtDescription.BackColor = System.Drawing.Color.SandyBrown
        Me.txtDescription.Location = New System.Drawing.Point(288, 48)
        Me.txtDescription.Name = "txtDescription"
        Me.txtDescription.Size = New System.Drawing.Size(100, 22)
        Me.txtDescription.TabIndex = 1
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Coral
        Me.GroupBox1.Controls.Add(Me.radPayment)
        Me.GroupBox1.Controls.Add(Me.radReceipt)
        Me.GroupBox1.Location = New System.Drawing.Point(69, 169)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(200, 100)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Transaction Type"
        '
        'radPayment
        '
        Me.radPayment.AutoSize = True
        Me.radPayment.BackColor = System.Drawing.Color.OrangeRed
        Me.radPayment.Location = New System.Drawing.Point(0, 74)
        Me.radPayment.Name = "radPayment"
        Me.radPayment.Size = New System.Drawing.Size(115, 20)
        Me.radPayment.TabIndex = 1
        Me.radPayment.TabStop = True
        Me.radPayment.Text = "Cash Payment"
        Me.radPayment.UseVisualStyleBackColor = False
        '
        'radReceipt
        '
        Me.radReceipt.AutoSize = True
        Me.radReceipt.BackColor = System.Drawing.Color.OrangeRed
        Me.radReceipt.Location = New System.Drawing.Point(0, 31)
        Me.radReceipt.Name = "radReceipt"
        Me.radReceipt.Size = New System.Drawing.Size(109, 20)
        Me.radReceipt.TabIndex = 0
        Me.radReceipt.TabStop = True
        Me.radReceipt.Text = "Cash Receipt"
        Me.radReceipt.UseVisualStyleBackColor = False
        '
        'lblAmount
        '
        Me.lblAmount.AutoSize = True
        Me.lblAmount.BackColor = System.Drawing.Color.Orange
        Me.lblAmount.Location = New System.Drawing.Point(66, 95)
        Me.lblAmount.Name = "lblAmount"
        Me.lblAmount.Size = New System.Drawing.Size(126, 16)
        Me.lblAmount.TabIndex = 3
        Me.lblAmount.Text = "Transaction Amount"
        '
        'txtAmount
        '
        Me.txtAmount.BackColor = System.Drawing.Color.SandyBrown
        Me.txtAmount.Location = New System.Drawing.Point(288, 92)
        Me.txtAmount.Name = "txtAmount"
        Me.txtAmount.Size = New System.Drawing.Size(100, 22)
        Me.txtAmount.TabIndex = 4
        '
        'btnEnter
        '
        Me.btnEnter.BackColor = System.Drawing.Color.SandyBrown
        Me.btnEnter.Location = New System.Drawing.Point(423, 169)
        Me.btnEnter.Name = "btnEnter"
        Me.btnEnter.Size = New System.Drawing.Size(106, 24)
        Me.btnEnter.TabIndex = 5
        Me.btnEnter.Text = "Enter"
        Me.btnEnter.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.SandyBrown
        Me.btnClear.Location = New System.Drawing.Point(423, 245)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(106, 24)
        Me.btnClear.TabIndex = 6
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnMenu
        '
        Me.btnMenu.BackColor = System.Drawing.Color.SandyBrown
        Me.btnMenu.Location = New System.Drawing.Point(423, 285)
        Me.btnMenu.Name = "btnMenu"
        Me.btnMenu.Size = New System.Drawing.Size(106, 24)
        Me.btnMenu.TabIndex = 7
        Me.btnMenu.Text = "Menu"
        Me.btnMenu.UseVisualStyleBackColor = False
        '
        'lblHeadingTotalReceipt
        '
        Me.lblHeadingTotalReceipt.AutoSize = True
        Me.lblHeadingTotalReceipt.BackColor = System.Drawing.Color.OrangeRed
        Me.lblHeadingTotalReceipt.Location = New System.Drawing.Point(66, 320)
        Me.lblHeadingTotalReceipt.Name = "lblHeadingTotalReceipt"
        Me.lblHeadingTotalReceipt.Size = New System.Drawing.Size(122, 16)
        Me.lblHeadingTotalReceipt.TabIndex = 8
        Me.lblHeadingTotalReceipt.Text = "Total Cash Receipt"
        '
        'lblHeadingTotalPayment
        '
        Me.lblHeadingTotalPayment.AutoSize = True
        Me.lblHeadingTotalPayment.BackColor = System.Drawing.Color.OrangeRed
        Me.lblHeadingTotalPayment.Location = New System.Drawing.Point(66, 356)
        Me.lblHeadingTotalPayment.Name = "lblHeadingTotalPayment"
        Me.lblHeadingTotalPayment.Size = New System.Drawing.Size(128, 16)
        Me.lblHeadingTotalPayment.TabIndex = 9
        Me.lblHeadingTotalPayment.Text = "Total Cash Payment"
        '
        'lblHeadingTotalTransaction
        '
        Me.lblHeadingTotalTransaction.AutoSize = True
        Me.lblHeadingTotalTransaction.BackColor = System.Drawing.Color.OrangeRed
        Me.lblHeadingTotalTransaction.Location = New System.Drawing.Point(66, 392)
        Me.lblHeadingTotalTransaction.Name = "lblHeadingTotalTransaction"
        Me.lblHeadingTotalTransaction.Size = New System.Drawing.Size(176, 16)
        Me.lblHeadingTotalTransaction.TabIndex = 10
        Me.lblHeadingTotalTransaction.Text = "Total Transaction Recorded"
        '
        'lblAmountReceipt
        '
        Me.lblAmountReceipt.AutoSize = True
        Me.lblAmountReceipt.BackColor = System.Drawing.Color.SandyBrown
        Me.lblAmountReceipt.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblAmountReceipt.Location = New System.Drawing.Point(329, 320)
        Me.lblAmountReceipt.Name = "lblAmountReceipt"
        Me.lblAmountReceipt.Size = New System.Drawing.Size(65, 18)
        Me.lblAmountReceipt.TabIndex = 11
        Me.lblAmountReceipt.Text = "RMXX.XX"
        '
        'lblAmountPayment
        '
        Me.lblAmountPayment.AutoSize = True
        Me.lblAmountPayment.BackColor = System.Drawing.Color.SandyBrown
        Me.lblAmountPayment.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblAmountPayment.Location = New System.Drawing.Point(329, 356)
        Me.lblAmountPayment.Name = "lblAmountPayment"
        Me.lblAmountPayment.Size = New System.Drawing.Size(65, 18)
        Me.lblAmountPayment.TabIndex = 12
        Me.lblAmountPayment.Text = "RMXX.XX"
        '
        'lblAmountTotalTransaction
        '
        Me.lblAmountTotalTransaction.AutoSize = True
        Me.lblAmountTotalTransaction.BackColor = System.Drawing.Color.SandyBrown
        Me.lblAmountTotalTransaction.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblAmountTotalTransaction.Location = New System.Drawing.Point(329, 392)
        Me.lblAmountTotalTransaction.Name = "lblAmountTotalTransaction"
        Me.lblAmountTotalTransaction.Size = New System.Drawing.Size(25, 18)
        Me.lblAmountTotalTransaction.TabIndex = 13
        Me.lblAmountTotalTransaction.Text = "XX"
        '
        'btnSummary
        '
        Me.btnSummary.BackColor = System.Drawing.Color.SandyBrown
        Me.btnSummary.Location = New System.Drawing.Point(423, 215)
        Me.btnSummary.Name = "btnSummary"
        Me.btnSummary.Size = New System.Drawing.Size(106, 24)
        Me.btnSummary.TabIndex = 14
        Me.btnSummary.Text = "Summary"
        Me.btnSummary.UseVisualStyleBackColor = False
        '
        'frmTransaction
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.ForestGreen
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(800, 450)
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
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txtDescription)
        Me.Controls.Add(Me.lblDescription)
        Me.Name = "frmTransaction"
        Me.Text = "Transaction"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblDescription As Label
    Friend WithEvents txtDescription As TextBox
    Friend WithEvents GroupBox1 As GroupBox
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
End Class
