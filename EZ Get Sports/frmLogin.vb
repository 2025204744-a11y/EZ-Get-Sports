Public Class frmLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim strUsername As String
        Dim strPassword As String

        strUsername = txtUsername.Text
        strPassword = txtPassword.Text

        If strUsername = "" Or strPassword = "" Then

            MsgBox("Please enter your Username and Password", MsgBoxStyle.Exclamation, "Login Error")
            txtUsername.Text = ""
            txtPassword.Text = ""
            txtUsername.Focus()

        ElseIf txtUsername.Text = "admin" And txtPassword.Text = "02600" Then
            frmMenu.Show()
            Hide()

        Else
            MsgBox("Invalid Username and Password. Please try again", , "Login Error")
            txtUsername.Clear()
            txtPassword.Clear()
            txtUsername.Focus()

        End If
    End Sub


End Class