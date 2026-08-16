Imports System.IO
Imports MySql.Data.MySqlClient

Public Class frmPayrollAdminMainMenu

    '========================================================
    ' FORM LOAD
    '========================================================
    Private Sub frmPayrollAdminMainMenu_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        Try

            If conn Is Nothing OrElse conn.State = ConnectionState.Closed Then
                Connect()
            End If

            tmrClock.Start()

            LoadPayroll()

        Catch ex As Exception

            MessageBox.Show(
                ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub


    '========================================================
    ' LOAD PAYROLL
    '========================================================
    Public Sub LoadPayroll()

        Try

            If conn Is Nothing OrElse conn.State = ConnectionState.Closed Then
                Connect()
            End If

            Dim dt As New DataTable()

            Dim sql As String =
                "SELECT " &
                "p.payroll_id, " &
                "p.employee_id, " &
                "e.fullname AS employee_name, " &
                "e.department, " &
                "e.position, " &
                "p.days_worked, " &
                "p.hours_per_day, " &
                "p.ot_hours, " &
                "p.gross_pay, " &
                "p.ot_pay, " &
                "p.total_pay, " &
                "p.payroll_date " &
                "FROM payroll p " &
                "INNER JOIN employees e " &
                "ON p.employee_id = e.employee_id " &
                "ORDER BY p.payroll_id DESC"

            Using da As New MySqlDataAdapter(sql, conn)

                da.Fill(dt)

            End Using

            dgvPayroll.DataSource = dt


            '================================================
            ' FORMAT DATAGRIDVIEW
            '================================================

            If dgvPayroll.Columns.Contains("payroll_id") Then
                dgvPayroll.Columns("payroll_id").HeaderText = "Payroll ID"
            End If

            If dgvPayroll.Columns.Contains("employee_id") Then
                dgvPayroll.Columns("employee_id").HeaderText = "Employee ID"
            End If

            If dgvPayroll.Columns.Contains("employee_name") Then
                dgvPayroll.Columns("employee_name").HeaderText = "Employee Name"
            End If

            If dgvPayroll.Columns.Contains("days_worked") Then
                dgvPayroll.Columns("days_worked").HeaderText = "Days Worked"
            End If

            If dgvPayroll.Columns.Contains("hours_per_day") Then
                dgvPayroll.Columns("hours_per_day").HeaderText = "Hours/Day"
            End If

            If dgvPayroll.Columns.Contains("ot_hours") Then
                dgvPayroll.Columns("ot_hours").HeaderText = "OT Hours"
            End If

            If dgvPayroll.Columns.Contains("gross_pay") Then
                dgvPayroll.Columns("gross_pay").HeaderText = "Gross Pay"
                dgvPayroll.Columns("gross_pay").DefaultCellStyle.Format = "₱#,##0.00"
            End If

            If dgvPayroll.Columns.Contains("ot_pay") Then
                dgvPayroll.Columns("ot_pay").HeaderText = "OT Pay"
                dgvPayroll.Columns("ot_pay").DefaultCellStyle.Format = "₱#,##0.00"
            End If

            If dgvPayroll.Columns.Contains("total_pay") Then
                dgvPayroll.Columns("total_pay").HeaderText = "Total Pay"
                dgvPayroll.Columns("total_pay").DefaultCellStyle.Format = "₱#,##0.00"
            End If

            If dgvPayroll.Columns.Contains("payroll_date") Then
                dgvPayroll.Columns("payroll_date").HeaderText = "Payroll Date"
                dgvPayroll.Columns("payroll_date").DefaultCellStyle.Format = "yyyy-MM-dd"
            End If


            dgvPayroll.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill

            dgvPayroll.AllowUserToAddRows = False

        Catch ex As Exception

            MessageBox.Show(
                ex.Message,
                "Load Payroll Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub


    '========================================================
    ' DELETE PAYROLL
    '========================================================
    Private Sub btnDelete_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDelete.Click

        If dgvPayroll.CurrentRow Is Nothing Then

            MessageBox.Show(
                "Please select a payroll record first.",
                "No Selection",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )

            Exit Sub

        End If


        If dgvPayroll.CurrentRow.IsNewRow Then
            Exit Sub
        End If


        Dim payrollID As Object =
            dgvPayroll.CurrentRow.Cells("payroll_id").Value


        If payrollID Is Nothing OrElse
           IsDBNull(payrollID) Then

            MessageBox.Show(
                "Unable to identify the selected payroll record.",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

            Exit Sub

        End If


        Dim result As DialogResult =
            MessageBox.Show(
                "Are you sure you want to delete this payroll record?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            )


        If result <> DialogResult.Yes Then
            Exit Sub
        End If


        Try

            If conn Is Nothing OrElse
               conn.State = ConnectionState.Closed Then

                Connect()

            End If


            Dim sql As String =
                "DELETE FROM payroll WHERE payroll_id=@id"


            Using cmd As New MySqlCommand(sql, conn)

                cmd.Parameters.AddWithValue(
                    "@id",
                    payrollID
                )

                cmd.ExecuteNonQuery()

            End Using


            MessageBox.Show(
                "Payroll record deleted successfully.",
                "Deleted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )


            LoadPayroll()


        Catch ex As Exception

            MessageBox.Show(
                ex.Message,
                "Delete Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub


    '========================================================
    ' LOGOUT
    '========================================================
    Private Sub btnLogout_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnLogout.Click

        Dim result As DialogResult =
            MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            )


        If result = DialogResult.Yes Then

            tmrClock.Stop()

            Me.Hide()

            frmPayrollLogin.Show()

        End If

    End Sub


    '========================================================
    ' EXIT
    '========================================================
    Private Sub btnExit_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnExit.Click

        Dim result As DialogResult =
            MessageBox.Show(
                "Are you sure you want to exit the program?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            )


        If result = DialogResult.Yes Then

            Application.Exit()

        End If

    End Sub


    '========================================================
    ' EXPORT PAYROLL
    '========================================================
    Private Sub btnDownloadAdmin_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDownloadAdmin.Click

        If dgvPayroll.Rows.Count = 0 Then

            MessageBox.Show(
                "There are no payroll records available to export.",
                "No Data",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Exit Sub

        End If


        Dim sfd As New SaveFileDialog()

        sfd.Filter =
            "Excel File (*.xls)|*.xls|All Files (*.*)|*.*"

        sfd.FileName =
            "Payroll_Report_" &
            DateTime.Now.ToString("yyyyMMdd_HHmmss") &
            ".xls"


        If sfd.ShowDialog() <> DialogResult.OK Then
            Exit Sub
        End If


        Try

            Using writer As New StreamWriter(
                sfd.FileName,
                False,
                System.Text.Encoding.UTF8
            )

                writer.WriteLine("<html>")
                writer.WriteLine("<head>")
                writer.WriteLine("<meta charset='UTF-8'>")

                writer.WriteLine("<style>")

                writer.WriteLine(
                    "table { font-family: Arial; border-collapse: collapse; }"
                )

                writer.WriteLine(
                    "th { background-color: #1F3A5F; color: white; " &
                    "font-weight: bold; border: 1px solid #ccc; " &
                    "padding: 8px; }"
                )

                writer.WriteLine(
                    "td { border: 1px solid #ccc; padding: 8px; }"
                )

                writer.WriteLine(
                    ".title { background-color: #16B3A3; " &
                    "color: white; font-weight: bold; " &
                    "font-size: 16pt; text-align: center; }"
                )

                writer.WriteLine("</style>")
                writer.WriteLine("</head>")
                writer.WriteLine("<body>")
                writer.WriteLine("<table>")


                writer.WriteLine(
                    "<tr>" &
                    "<th colspan='" &
                    dgvPayroll.Columns.Count &
                    "' class='title'>" &
                    "PAYPRO DYNAMICS - PAYROLL REPORT" &
                    "</th></tr>"
                )


                writer.WriteLine(
                    "<tr><td colspan='" &
                    dgvPayroll.Columns.Count &
                    "' style='text-align:center;'>" &
                    "Generated: " &
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") &
                    "</td></tr>"
                )


                writer.WriteLine("<tr>")


                For Each column As DataGridViewColumn In dgvPayroll.Columns

                    If column.Visible Then

                        writer.WriteLine(
                            "<th>" &
                            column.HeaderText &
                            "</th>"
                        )

                    End If

                Next


                writer.WriteLine("</tr>")


                For Each row As DataGridViewRow In dgvPayroll.Rows

                    If row.IsNewRow Then
                        Continue For
                    End If


                    writer.WriteLine("<tr>")


                    For Each column As DataGridViewColumn In dgvPayroll.Columns

                        If column.Visible Then

                            Dim value As String = ""

                            If row.Cells(column.Index).Value IsNot Nothing Then

                                value =
                                    row.Cells(column.Index).Value.ToString()

                            End If


                            writer.WriteLine(
                                "<td>" &
                                value &
                                "</td>"
                            )

                        End If

                    Next


                    writer.WriteLine("</tr>")

                Next


                writer.WriteLine("</table>")
                writer.WriteLine("</body>")
                writer.WriteLine("</html>")

            End Using


            MessageBox.Show(
                "Payroll report exported successfully!",
                "Export Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )


        Catch ex As Exception

            MessageBox.Show(
                "An error occurred while saving the file: " &
                ex.Message,
                "Export Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub


    '========================================================
    ' CLOCK
    '========================================================
    Private Sub tmrClock_Tick(
        sender As Object,
        e As EventArgs
    ) Handles tmrClock.Tick

        lblDate.Text =
            Date.Now.ToLongDateString()

        lblTime.Text =
            Date.Now.ToLongTimeString()

    End Sub


    '========================================================
    ' SEARCH
    '========================================================
    Private Sub btnSearch_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSearch.Click

        Dim searchText As String =
            txtSearch.Text.Trim().ToLower()


        For Each row As DataGridViewRow In dgvPayroll.Rows

            If row.IsNewRow Then
                Continue For
            End If


            If searchText = "" Then

                row.Visible = True

            Else

                Dim found As Boolean = False


                For Each cell As DataGridViewCell In row.Cells

                    If cell.Value IsNot Nothing Then

                        If cell.Value.ToString().
                            ToLower().
                            Contains(searchText) Then

                            found = True
                            Exit For

                        End If

                    End If

                Next


                row.Visible = found

            End If

        Next

    End Sub


    '========================================================
    ' CLEAR SEARCH
    '========================================================
    Private Sub txtSearch_TextChanged(
        sender As Object,
        e As EventArgs
    ) Handles txtSearch.TextChanged

        btnSearch.PerformClick()

    End Sub


    '========================================================
    ' OPEN ADD PAYROLL
    '========================================================
    Private Sub Button1_Click(
        sender As Object,
        e As EventArgs
    ) Handles Button1.Click

        frmAddPayroll.ShowDialog()

        LoadPayroll()

    End Sub


    '========================================================
    ' OPEN EMPLOYEES
    '========================================================
    Private Sub btnEmployees_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnEmployees.Click

        frmEmployee.ShowDialog()

    End Sub


    '========================================================
    ' OPEN DASHBOARD
    '========================================================
    Private Sub btnDashboard_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDashboard.Click

        frmDashboard.ShowDialog()

    End Sub


    '========================================================
    ' PANEL EVENTS
    '========================================================
    Private Sub pnlHeader_Paint(
        sender As Object,
        e As PaintEventArgs
    ) Handles pnlHeader.Paint

    End Sub


    Private Sub pnlRecordHeader_Paint(
        sender As Object,
        e As PaintEventArgs
    ) Handles pnlRecordHeader.Paint

    End Sub

End Class