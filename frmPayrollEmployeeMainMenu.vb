Imports System.IO

Public Class frmPayrollEmployeeMainMenu

    Private Sub frmPayrollEmployeeMainMenu_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializePayrollTable()
        ConfigureSearchAutoComplete()
    End Sub

    Private Sub ConfigureSearchAutoComplete()
        Dim autoSource As New AutoCompleteStringCollection()


        For Each row As DataRow In PayrollTable.Rows
            If row("EmployeeID") IsNot DBNull.Value Then
                autoSource.Add(row("EmployeeID").ToString())
            End If
        Next


        txtSearch.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        txtSearch.AutoCompleteSource = AutoCompleteSource.CustomSource
        txtSearch.AutoCompleteCustomSource = autoSource
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click

        If String.IsNullOrWhiteSpace(txtSearch.Text) Then
            MessageBox.Show("Please enter an Employee ID to search.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim searchID As String = txtSearch.Text.Trim()
        Dim recordFound As Boolean = False

        InitializePayrollTable()

        For Each row As DataRow In PayrollTable.Rows
            If row("EmployeeID").ToString().Equals(searchID, StringComparison.OrdinalIgnoreCase) Then

                lblEmployeeIDDisplay.Text = row("EmployeeID").ToString()
                lblEmployeeNameDisplay.Text = row("EmployeeName").ToString()
                lblDepartmentDisplay.Text = row("Department").ToString()
                lblPositionDisplay.Text = row("Position").ToString()

                lblRatePerHourDisplay.Text = row("RatePerHour").ToString()
                lblGrossPayDisplay.Text = row("GrossPay").ToString()
                lblOTPayDisplay.Text = row("OTPay").ToString()
                lblTotalPayDisplay.Text = row("TotalPay").ToString()

                recordFound = True
                Exit For
            End If
        Next

        If Not recordFound Then
            MessageBox.Show("Employee record not found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ResetDisplayLabels()
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtSearch.Clear()
        ResetDisplayLabels()
    End Sub

    Private Sub ResetDisplayLabels()
        lblEmployeeIDDisplay.Text = "-"
        lblEmployeeNameDisplay.Text = "-"
        lblDepartmentDisplay.Text = "-"
        lblPositionDisplay.Text = "-"
        lblRatePerHourDisplay.Text = "-"
        lblGrossPayDisplay.Text = "-"
        lblOTPayDisplay.Text = "-"
        lblTotalPayDisplay.Text = "-"
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to logout?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then

            Me.Close()
            frmPayrollLogin.Show()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to exit the program?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub btnDownloadEmployee_Click(sender As Object, e As EventArgs) Handles btnDownloadEmployee.Click

        If lblEmployeeIDDisplay.Text = "-" OrElse String.IsNullOrWhiteSpace(lblEmployeeIDDisplay.Text) Then
            MessageBox.Show("Please search for an employee record before exporting.", "No Record Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim sfd As New SaveFileDialog()
        sfd.Filter = "Excel Workbook (*.xls)|*.xls|All Files (*.*)|*.*"
        sfd.FileName = "Employee_Payroll_Summary_" & lblEmployeeIDDisplay.Text.Trim() & ".xls"

        If sfd.ShowDialog() = DialogResult.OK Then
            Try
                Using writer As New StreamWriter(sfd.FileName, False, System.Text.Encoding.UTF8)

                    writer.WriteLine("<html>")
                    writer.WriteLine("<head>")
                    writer.WriteLine("<meta http-equiv=""Content-Type"" content=""text/html; charset=utf-8"">")
                    writer.WriteLine("<style>")
                    writer.WriteLine("  .title-header { background-color: #2e7d32; color: #ffffff; font-weight: bold; font-size: 14pt; text-align: center; }")
                    writer.WriteLine("  .section-green { background-color: #4caf50; color: #ffffff; font-weight: bold; text-align: center; }")
                    writer.WriteLine("  .section-orange { background-color: #ff9800; color: #ffffff; font-weight: bold; text-align: center; }")
                    writer.WriteLine("  .field-label { background-color: #f1f8e9; font-weight: bold; }")
                    writer.WriteLine("  .field-value { mso-number-format:'\@'; text-align: left; }")
                    writer.WriteLine("  table { border-collapse: collapse; font-family: Arial, sans-serif; table-layout: fixed; width: 550px; }")
                    writer.WriteLine("  td, th { border: 1px solid #cccccc; padding: 8px; }")
                    writer.WriteLine("</style>")
                    writer.WriteLine("</head>")
                    writer.WriteLine("<body>")

                    writer.WriteLine("<table>")

                    writer.WriteLine("  <colgroup>")
                    writer.WriteLine("    <col style=""width: 250px;"" />")
                    writer.WriteLine("    <col style=""width: 300px;"" />")
                    writer.WriteLine("  </colgroup>")

                    writer.WriteLine("  <tr><th colspan=""2"" class=""title-header"">EMPLOYEE PAYROLL SUMMARY STATEMENT</th></tr>")
                    writer.WriteLine("  <tr><td colspan=""2"" style=""text-align:center; font-size: 9pt; color: #555555;"">Generated on: " & DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") & "</td></tr>")
                    writer.WriteLine("  <tr><td colspan=""2"" style=""border: none;""></td></tr>")

                    writer.WriteLine("  <tr><th colspan=""2"" class=""section-green"">EMPLOYEE GENERAL DETAILS</th></tr>")
                    writer.WriteLine("  <tr><td class=""field-label"">Employee ID</td><td class=""field-value"">" & lblEmployeeIDDisplay.Text & "</td></tr>")
                    writer.WriteLine("  <tr><td class=""field-label"">Employee Name</td><td class=""field-value"">" & lblEmployeeNameDisplay.Text & "</td></tr>")
                    writer.WriteLine("  <tr><td class=""field-label"">Department</td><td class=""field-value"">" & lblDepartmentDisplay.Text & "</td></tr>")
                    writer.WriteLine("  <tr><td class=""field-label"">Position</td><td class=""field-value"">" & lblPositionDisplay.Text & "</td></tr>")
                    writer.WriteLine("  <tr><td colspan=""2"" style=""border: none;""></td></tr>")

                    writer.WriteLine("  <tr><th colspan=""2"" class=""section-orange"">COMPENSATION & EARNINGS BREAKDOWN</th></tr>")
                    writer.WriteLine("  <tr><td class=""field-label"">Rate Per Hour</td><td class=""field-value"">" & EnsureDollarSign(lblRatePerHourDisplay.Text) & "</td></tr>")
                    writer.WriteLine("  <tr><td class=""field-label"">Gross Pay</td><td class=""field-value"">" & EnsureDollarSign(lblGrossPayDisplay.Text) & "</td></tr>")
                    writer.WriteLine("  <tr><td class=""field-label"">OT Pay</td><td class=""field-value"">" & EnsureDollarSign(lblOTPayDisplay.Text) & "</td></tr>")
                    writer.WriteLine("  <tr><td class=""field-label"">Total Pay</td><td class=""field-value"">" & EnsureDollarSign(lblTotalPayDisplay.Text) & "</td></tr>")

                    writer.WriteLine("</table>")
                    writer.WriteLine("</body>")
                    writer.WriteLine("</html>")
                End Using

                MessageBox.Show("Employee payroll record successfully exported to Excel!", "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Catch ex As Exception
                MessageBox.Show("An error occurred while saving the file: " & ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Function EnsureDollarSign(val As String) As String
        If String.IsNullOrWhiteSpace(val) OrElse val = "-" Then Return val
        If Not val.StartsWith("$") Then
            Return "$" & val
        End If
        Return val
    End Function

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged

    End Sub

End Class