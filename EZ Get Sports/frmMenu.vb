Public Class frmMenu

    Dim decOpeningBalance As Decimal = 5000D
    Dim decSafetyReserve As Decimal = 1000D
    Private Sub btnTransaction_Click(sender As Object, e As EventArgs) Handles btnTransaction.Click
        frmTransaction.Show()
        Hide()
    End Sub

    Private Sub btnSummary_Click(sender As Object, e As EventArgs) Handles btnSummary.Click
        frmSummary.Show()
        Hide()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        frmLogin.Show()
        Hide()
    End Sub

    Private Sub frmMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblOpening.Text = "Opening Balance " & decOpeningBalance.ToString("c")
        lblSafety.Text = "Safety Reserve Threshold " & decSafetyReserve.ToString("c")
        lblWelcome.Text = "Welcome, admin"
    End Sub

    Private Sub frmMenu_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        Application.Exit()
    End Sub
End Class