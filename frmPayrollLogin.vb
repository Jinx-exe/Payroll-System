Public Class frmPayrollLogin

    Private Sub frmPayrollLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.AcceptButton = btnLogin
        Me.CancelButton = btnExit

    End Sub
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "admin" And txtPassword.Text = "admin" Then
            MessageBox.Show("Welcome, Admin!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
            frmPayrollAdminMainMenu.Show()
            Me.Hide()

        ElseIf txtUsername.Text = "employee" And txtPassword.Text = "employee" Then
            MessageBox.Show("Welcome, Employee!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
            frmPayrollEmployeeMainMenu.Show()
            Me.Hide()


        Else


            MessageBox.Show("Wrong username or password!", "Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error)

            txtPassword.Clear()
            txtPassword.Focus()
        End If

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to exit the program?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)


        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub


    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub
    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub txtUsername_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged

    End Sub
End Class