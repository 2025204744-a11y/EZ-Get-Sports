Imports System.Diagnostics.Eventing.Reader

Public Class frmTransaction

    Dim decTotalReceipts As Decimal
    Dim decTotalPayments As Decimal
    Dim intTransactionCount As Integer
    Dim strType As String = ""
    Private Sub frmTransaction_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Application.Exit()
    End Sub

    Private Sub frmTransaction_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblAmountReceipt.Text = decTotalReceipts.ToString("c")
        lblAmountPayment.Text = decTotalPayments.ToString("c")
        lblAmountTotalTransaction.Text = intTransactionCount.ToString()
        txtDescription.Focus()
        radReceipt.Checked = True

    End Sub

    Private Sub btnEnter_Click(sender As Object, e As EventArgs) Handles btnEnter.Click
        Dim strDescription As String
        Dim strAmount As String
        Dim decAmount As Decimal


        strDescription = txtDescription.Text
        strAmount = txtAmount.Text

        If strDescription = "" Or strAmount = "" Then
            MsgBox("Please Enter Transaction Description and Amount", MsgBoxStyle.Exclamation, "Input Error")
            txtDescription.Clear()
            txtAmount.Clear()
            txtDescription.Focus()


        ElseIf IsNumeric(strAmount) Then
            decAmount = Convert.ToDecimal(strAmount)

                If decAmount > 0 Then
                    If radReceipt.Checked = True Then
                    decTotalReceipts = decTotalReceipts + decAmount
                    strType = "Receipt"

                ElseIf radPayment.Checked = True Then
                    decTotalPayments = decTotalPayments + decAmount
                    strType = "Payment"


                Else
                    MsgBox("Please Choose a Button", , "Input Error")
                    Exit Sub

                End If

                intTransactionCount = intTransactionCount + 1
                    lblAmountReceipt.Text = decTotalReceipts.ToString("c")
                    lblAmountPayment.Text = decTotalPayments.ToString("c")
                lblAmountTotalTransaction.Text = intTransactionCount.ToString()

                Dim strEntry As String = strDescription & " - RM" & decAmount.ToString("N2") & " (" & strType & ")"
                frmSummary.chkLstTransaction.Items.Add(strEntry)


                txtDescription.Clear()
                    txtAmount.Clear()
                    txtDescription.Focus()

                Else
                    MsgBox("Please Enter a Positive Number", MsgBoxStyle.Exclamation, "Input Error")
                    txtAmount.Clear()
                    txtAmount.Focus()

                End If

            Else

                MsgBox("Please Enter a Numeric Number", MsgBoxStyle.Critical, "Input Error")
                txtAmount.Clear()
                txtAmount.Focus()

            End If





    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click, btnClear.Click
        txtDescription.Clear()
        txtAmount.Clear()
        txtDescription.Focus()
        radReceipt.Checked = False
        radPayment.Checked = False
    End Sub

    Private Sub btnMenu_Click(sender As Object, e As EventArgs) Handles btnMenu.Click
        frmMenu.Show()
        Hide()

    End Sub

    Private Sub btnSummary_Click(sender As Object, e As EventArgs) Handles btnSummary.Click
        frmSummary.Show()
        Hide()

    End Sub


End Class