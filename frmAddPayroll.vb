Imports MySql.Data.MySqlClient

Public Class frmAddPayroll

    Private m_RatePerHour As Double
    Private m_GrossPay As Double
    Private m_OTPay As Double
    Private m_TotalPay As Double

    '========================================
    ' FORM LOAD
    '========================================
    Private Sub frmAddPayroll_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try

            If conn Is Nothing OrElse conn.State = ConnectionState.Closed Then
                Connect()
            End If

            LoadEmployees()

        Catch ex As Exception

            MessageBox.Show(ex.Message,
                            "Database Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

        End Try

    End Sub


    '========================================
    ' LOAD EMPLOYEE IDs
    '========================================
    Private Sub LoadEmployees()

        Try

            cboEmployeeID.Items.Clear()

            Dim sql As String =
                "SELECT employee_id FROM employees ORDER BY employee_id"

            Using cmd As New MySqlCommand(sql, conn)

                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    While reader.Read()

                        cboEmployeeID.Items.Add(
                            reader("employee_id").ToString()
                        )

                    End While

                End Using

            End Using

            cboEmployeeID.SelectedIndex = -1

        Catch ex As Exception

            MessageBox.Show(ex.Message,
                            "Error Loading Employees",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

        End Try

    End Sub


    '========================================
    ' EMPLOYEE ID SELECTED
    '========================================
    Private Sub cboEmployeeID_SelectedIndexChanged(
        sender As Object,
        e As EventArgs
    ) Handles cboEmployeeID.SelectedIndexChanged

        If cboEmployeeID.SelectedIndex = -1 Then
            Exit Sub
        End If

        Try

            If conn Is Nothing OrElse conn.State = ConnectionState.Closed Then
                Connect()
            End If

            Dim sql As String =
                "SELECT fullname, department, position, rate_per_hour " &
                "FROM employees " &
                "WHERE employee_id=@id"

            Using cmd As New MySqlCommand(sql, conn)

                cmd.Parameters.AddWithValue(
                    "@id",
                    cboEmployeeID.Text
                )

                Using reader As MySqlDataReader = cmd.ExecuteReader()

                    If reader.Read() Then

                        txtEmployeeName.Text =
                            reader("fullname").ToString()

                        cboDepartment.Text =
                            reader("department").ToString()

                        cboPosition.Text =
                            reader("position").ToString()

                        If Not IsDBNull(reader("rate_per_hour")) Then

                            m_RatePerHour =
                                Convert.ToDouble(reader("rate_per_hour"))

                        Else

                            m_RatePerHour = 0

                        End If

                    End If

                End Using

            End Using

        Catch ex As Exception

            MessageBox.Show(ex.Message,
                            "Employee Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

        End Try

    End Sub


    '========================================
    ' SAVE PAYROLL
    '========================================
    Private Sub btnSave_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnSave.Click

        '----------------------------------------
        ' VALIDATION
        '----------------------------------------
        If cboEmployeeID.Text.Trim() = "" Then

            MessageBox.Show(
                "Please select an employee.",
                "Missing Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Exit Sub

        End If


        If txtDaysWorked.Text.Trim() = "" OrElse
           txtHoursPerDay.Text.Trim() = "" OrElse
           txtOTHours.Text.Trim() = "" Then

            MessageBox.Show(
                "Please complete all payroll fields.",
                "Missing Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Exit Sub

        End If


        '----------------------------------------
        ' NUMERIC VALIDATION
        '----------------------------------------
        Dim daysWorked As Double
        Dim hoursPerDay As Double
        Dim otHours As Double

        If Not Double.TryParse(
            txtDaysWorked.Text,
            daysWorked
        ) Then

            MessageBox.Show(
                "Days Worked must be a number.",
                "Invalid Input",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Exit Sub

        End If


        If Not Double.TryParse(
            txtHoursPerDay.Text,
            hoursPerDay
        ) Then

            MessageBox.Show(
                "Hours Per Day must be a number.",
                "Invalid Input",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Exit Sub

        End If


        If Not Double.TryParse(
            txtOTHours.Text,
            otHours
        ) Then

            MessageBox.Show(
                "OT Hours must be a number.",
                "Invalid Input",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Exit Sub

        End If


        '----------------------------------------
        ' CHECK RATE
        '----------------------------------------
        If m_RatePerHour <= 0 Then

            MessageBox.Show(
                "The selected employee does not have a valid hourly rate.",
                "Invalid Rate",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            )

            Exit Sub

        End If


        '----------------------------------------
        ' COMPUTE PAYROLL
        '----------------------------------------
        Dim regularHours As Double =
            daysWorked * hoursPerDay

        m_GrossPay =
            regularHours * m_RatePerHour

        m_OTPay =
            otHours * (m_RatePerHour * 1.25)

        m_TotalPay =
            m_GrossPay + m_OTPay


        '----------------------------------------
        ' SAVE TO DATABASE
        '----------------------------------------
        Try

            If conn Is Nothing OrElse
               conn.State = ConnectionState.Closed Then

                Connect()

            End If


            'Check if employee already has payroll record
            Dim checkSQL As String =
                "SELECT COUNT(*) FROM payroll " &
                "WHERE employee_id=@id"

            Using checkCmd As New MySqlCommand(
                checkSQL,
                conn
            )

                checkCmd.Parameters.AddWithValue(
                    "@id",
                    cboEmployeeID.Text.Trim()
                )

                Dim count As Integer =
                    Convert.ToInt32(
                        checkCmd.ExecuteScalar()
                    )

                If count > 0 Then

                    MessageBox.Show(
                        "This employee already has a payroll record.",
                        "Duplicate Payroll",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    )

                    Exit Sub

                End If

            End Using


            '----------------------------------------
            ' INSERT PAYROLL
            '----------------------------------------
            Dim sql As String =
                "INSERT INTO payroll " &
                "(employee_id, days_worked, hours_per_day, " &
                "ot_hours, gross_pay, ot_pay, total_pay, payroll_date) " &
                "VALUES " &
                "(@employee_id, @days, @hours, @ot, " &
                "@gross, @otpay, @total, @date)"


            Using cmd As New MySqlCommand(
                sql,
                conn
            )

                cmd.Parameters.AddWithValue(
                    "@employee_id",
                    cboEmployeeID.Text.Trim()
                )

                cmd.Parameters.AddWithValue(
                    "@days",
                    daysWorked
                )

                cmd.Parameters.AddWithValue(
                    "@hours",
                    hoursPerDay
                )

                cmd.Parameters.AddWithValue(
                    "@ot",
                    otHours
                )

                cmd.Parameters.AddWithValue(
                    "@gross",
                    m_GrossPay
                )

                cmd.Parameters.AddWithValue(
                    "@otpay",
                    m_OTPay
                )

                cmd.Parameters.AddWithValue(
                    "@total",
                    m_TotalPay
                )

                cmd.Parameters.AddWithValue(
                    "@date",
                    DateTime.Now
                )

                cmd.ExecuteNonQuery()

            End Using


            MessageBox.Show(
                "Payroll saved successfully!" &
                vbCrLf & vbCrLf &
                "Employee: " & txtEmployeeName.Text &
                vbCrLf &
                "Gross Pay: ₱" & m_GrossPay.ToString("N2") &
                vbCrLf &
                "OT Pay: ₱" & m_OTPay.ToString("N2") &
                vbCrLf &
                "Total Pay: ₱" & m_TotalPay.ToString("N2"),
                "Payroll Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            )


            ClearFields()


        Catch ex As Exception

            MessageBox.Show(
                ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            )

        End Try

    End Sub


    '========================================
    ' CLEAR BUTTON
    '========================================
    Private Sub btnClear_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnClear.Click

        ClearFields()

    End Sub


    '========================================
    ' CLEAR FIELDS
    '========================================
    Private Sub ClearFields()

        cboEmployeeID.SelectedIndex = -1

        txtEmployeeName.Clear()

        cboDepartment.SelectedIndex = -1
        cboDepartment.Text = ""

        cboPosition.SelectedIndex = -1
        cboPosition.Text = ""

        txtDaysWorked.Clear()
        txtHoursPerDay.Clear()
        txtOTHours.Clear()

        m_RatePerHour = 0
        m_GrossPay = 0
        m_OTPay = 0
        m_TotalPay = 0

        cboEmployeeID.Focus()

    End Sub

End Class