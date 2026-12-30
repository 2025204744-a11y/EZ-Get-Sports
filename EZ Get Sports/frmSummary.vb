Imports System.Runtime.InteropServices
Imports System.Security.Cryptography

Public Class frmSummary

    Const decOpeningbalance = 5000D


    Private Sub frmSummary_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Application.Exit()
    End Sub

    Private Sub frmSummary_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lblTotalPayment.Text = " RM0.00 "
        lblAveragePayment.Text = " RM0.00 "
        lblMaxPayment.Text = " RM0.00 "
        lblMinPayment.Text = " RM0.00 "
        lblClosingAmount.Text = " RM0.00 "
        lblStatusAmount.Text = ""
        lblTotalReceipt.Text = " RM0.00 "
        lblAverageReceipt.Text = " RM0.00 "
        lblMaxReceipt.Text = " RM0.00 "
        lblMinReceipt.Text = " RM0.00 "
        lblTotalAll.Text = " RM0.00 "
        lblAverageAll.Text = " RM0.00 "
        lblMaxAll.Text = " RM0.00 "
        lblMinAll.Text = " RM0.00 "

    End Sub


    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        lblTotalPayment.Text = " RM0.00 "
        lblAveragePayment.Text = " RM0.00 "
        lblMaxPayment.Text = " RM0.00 "
        lblMinPayment.Text = " RM0.00 "
        lblClosingAmount.Text = " RM0.00 "
        lblStatusAmount.Text = ""
        lblTotalReceipt.Text = " RM0.00 "
        lblAverageReceipt.Text = " RM0.00 "
        lblMaxReceipt.Text = " RM0.00 "
        lblMinReceipt.Text = " RM0.00 "
        lblTotalAll.Text = " RM0.00 "
        lblAverageAll.Text = " RM0.00 "
        lblMaxAll.Text = " RM0.00 "
        lblMinAll.Text = " RM0.00 "

    End Sub


    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click

        If chkLstTransaction.CheckedItems.Count = 0 Then
            MsgBox("Please tick at least one transaction in the list to calculate.", MsgBoxStyle.Information, "No Selection")
            Exit Sub

        End If

        Dim decTotalPayment As Decimal
        Dim decTotalReceipt As Decimal
        Dim decTotalAll As Decimal

        Dim intReceiptCount As Integer
        Dim intPaymentCount As Integer
        Dim intTotalCount As Integer = chkLstTransaction.CheckedItems.Count

        Dim decMaxReceipt As Decimal = Decimal.MinValue
        Dim decMinReceipt As Decimal = Decimal.MaxValue
        Dim decMaxPayment As Decimal = Decimal.MinValue
        Dim decMinPayment As Decimal = Decimal.MaxValue
        Dim decMaxAll As Decimal = Decimal.MinValue
        Dim decMinAll As Decimal = Decimal.MaxValue

        Dim intIndex As Integer = 0

        Do Until intIndex >= chkLstTransaction.CheckedItems.Count

            Dim strItem As String = chkLstTransaction.CheckedItems(intIndex).ToString()

            Dim decAmount As Decimal = 0D


            If strItem.Contains("RM") Then
                Dim intRmIndex As Integer = strItem.IndexOf("RM")
                Dim intSpaceIndex As Integer = strItem.IndexOf(" ", intRmIndex)
                Dim strAmountText As String = ""

                If intSpaceIndex > -1 Then
                    strAmountText = strItem.Substring(intRmIndex + 2, intSpaceIndex - (intRmIndex + 2)).Trim()

                Else
                    strAmountText = strItem.Substring(intRmIndex + 2).Trim()
                End If

                Decimal.TryParse(strAmountText, decAmount)
            End If

            decTotalAll += decAmount
            If decAmount > decMaxAll Then decMaxAll = decAmount
            If decAmount < decMinAll Then decMinAll = decAmount

            If strItem.Contains("Receipt") Then
                decTotalReceipt += decAmount
                intReceiptCount += 1

                If decAmount > decMaxReceipt Then decMaxReceipt = decAmount
                If decAmount < decMinReceipt Then decMinReceipt = decAmount

            ElseIf strItem.Contains("Payment") Then
                decTotalPayment += decAmount
                intPaymentCount += 1

                If decAmount > decMaxPayment Then decMaxPayment = decAmount
                If decAmount < decMinPayment Then decMinPayment = decAmount

            End If
            intIndex += 1

        Loop

        Dim decAvgReceipt As Decimal = If(intReceiptCount > 0, decTotalReceipt / intReceiptCount, 0D)
        Dim decAvgPayment As Decimal = If(intPaymentCount > 0, decTotalPayment / intPaymentCount, 0D)
        Dim decAvgAll As Decimal = If(intTotalCount > 0, decTotalAll / intTotalCount, 0D)

        Dim decClosingBalance As Decimal = decOpeningbalance + decTotalReceipt - decTotalPayment

        lblTotalPayment.Text = "RM" & decTotalPayment.ToString("C")
        lblTotalReceipt.Text = "RM" & decTotalReceipt.ToString("C")
        lblTotalAll.Text = "RM" & decTotalAll.ToString("C")

        lblAveragePayment.Text = "RM" & decAvgPayment.ToString("C")
        lblAverageReceipt.Text = "RM" & decAvgReceipt.ToString("C")
        lblAverageAll.Text = "RM" & decAvgAll.ToString("C")

        lblMaxPayment.Text = If(intPaymentCount > 0, "RM" & decMaxPayment.ToString("C"), "RM0.00")
        lblMaxReceipt.Text = If(intReceiptCount > 0, "RM" & decMaxReceipt.ToString("C"), "RM0.00")

        lblMinPayment.Text = If(intPaymentCount > 0, "RM" & decMinPayment.ToString("C"), "RM0.00")
        lblMinReceipt.Text = If(intReceiptCount > 0, "RM" & decMinReceipt.ToString("C"), "RM0.00")
        lblMinAll.Text = "RM" & decMinAll.ToString("N2")
        lblMaxAll.Text = "RM" & decMaxAll.ToString("C")

        lblClosingAmount.Text = "RM" & decClosingBalance.ToString("C")

        If decClosingBalance > decOpeningbalance Then
            lblStatusAmount.Text = "GOOD (Surplus)"
            lblStatusAmount.ForeColor = Color.Green
        ElseIf decClosingBalance <= 1000D Then
            lblStatusAmount.Text = "BAD (Deficit)"
            lblStatusAmount.ForeColor = Color.Red
        Else
            lblStatusAmount.Text = "AVERAGE (Balance)"
            lblStatusAmount.ForeColor = Color.Blue
        End If

    End Sub

    Private Sub btnMenu_Click(sender As Object, e As EventArgs) Handles btnMenu.Click
        frmMenu.Show()
        Me.Hide()
    End Sub

    Private Sub lblReceipt_Click(sender As Object, e As EventArgs) Handles lblReceipt.Click

    End Sub

    Private Sub lblPayment_Click(sender As Object, e As EventArgs) Handles lblPayment.Click

    End Sub

    Private Sub lblAll_Click(sender As Object, e As EventArgs) Handles lblAll.Click

    End Sub

    Private Sub lblTotalAll_Click(sender As Object, e As EventArgs) Handles lblTotalAll.Click

    End Sub

    Private Sub lblAverageAll_Click(sender As Object, e As EventArgs) Handles lblAverageAll.Click

    End Sub

    Private Sub lblMaxAll_Click(sender As Object, e As EventArgs) Handles lblMaxAll.Click

    End Sub

    Private Sub lblMinAll_Click(sender As Object, e As EventArgs) Handles lblMinAll.Click

    End Sub

    Private Sub lblMinPayment_Click(sender As Object, e As EventArgs) Handles lblMinPayment.Click

    End Sub

    Private Sub lblMaxPayment_Click(sender As Object, e As EventArgs) Handles lblMaxPayment.Click

    End Sub

    Private Sub lblAverage_Click(sender As Object, e As EventArgs) Handles lblAverage.Click

    End Sub

    Private Sub lblAverageReceipt_Click(sender As Object, e As EventArgs) Handles lblAverageReceipt.Click

    End Sub
End Class