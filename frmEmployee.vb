Imports MySql.Data.MySqlClient

Public Class frmEmployee

    '====================================================
    ' LOAD EMPLOYEES
    '====================================================
    Private Sub LoadEmployees()

        Try

            If conn Is Nothing OrElse conn.State = ConnectionState.Closed Then
                Connect()
            End If

            Dim sql As String =
                "SELECT employee_id, employee_number, fullname, " &
                "department, position, rate_per_hour, contact, address, status " &
                "FROM employees"

            Dim cmd As New MySqlCommand(sql, conn)
            Dim da As New MySqlDataAdapter(cmd)
            Dim dt As New DataTable()

            da.Fill(dt)

            DataGridView1.DataSource = dt

        Catch ex As Exception

            MessageBox.Show(
                "Unable to load employees." & vbCrLf & vbCrLf &
                ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub


    '====================================================
    ' ADD EMPLOYEE
    '====================================================
    Private Sub btnAddEmployee_Click(
        sender As Object,
        e As EventArgs) Handles btnAddEmployee.Click

        'Validate required fields
        If txtEmployeeID.Text.Trim() = "" Or
           txtFirstName.Text.Trim() = "" Or
           txtLastName.Text.Trim() = "" Or
           cboDepartment.Text.Trim() = "" Or
           cboPosition.Text.Trim() = "" Then

            MessageBox.Show(
                "Please complete all required fields.",
                "Missing Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

            Exit Sub

        End If

        Try

            If conn Is Nothing OrElse conn.State = ConnectionState.Closed Then
                Connect()
            End If

            'Combine first and last name
            Dim fullName As String =
                txtFirstName.Text.Trim() & " " &
                txtLastName.Text.Trim()

            Dim sql As String =
                "INSERT INTO employees " &
                "(employee_id, fullname, department, position, rate_per_hour, contact, address, status) " &
                "VALUES " &
                "(@id, @fullname, @department, @position, @rate, @contact, @address, @status)"

            Dim cmd As New MySqlCommand(sql, conn)

            cmd.Parameters.AddWithValue("@id", txtEmployeeID.Text.Trim())
            cmd.Parameters.AddWithValue("@fullname", fullName)
            cmd.Parameters.AddWithValue("@department", cboDepartment.Text.Trim())
            cmd.Parameters.AddWithValue("@position", cboPosition.Text.Trim())

            'Default rate
            cmd.Parameters.AddWithValue("@rate", 0)

            cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim())
            cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim())

            'Default employee status
            cmd.Parameters.AddWithValue("@status", "Active")

            cmd.ExecuteNonQuery()

            MessageBox.Show(
                "Employee added successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            LoadEmployees()
            ClearFields()

        Catch ex As Exception

            MessageBox.Show(
                "Unable to add employee." & vbCrLf & vbCrLf &
                ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub


    '====================================================
    ' EDIT EMPLOYEE
    '====================================================
    Private Sub btnEditEmployee_Click(
        sender As Object,
        e As EventArgs) Handles btnEditEmployee.Click

        If txtEmployeeID.Text.Trim() = "" Then

            MessageBox.Show(
                "Please select an employee first.",
                "No Employee Selected",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

            Exit Sub

        End If

        Try

            If conn Is Nothing OrElse conn.State = ConnectionState.Closed Then
                Connect()
            End If

            Dim fullName As String =
                txtFirstName.Text.Trim() & " " &
                txtLastName.Text.Trim()

            Dim sql As String =
                "UPDATE employees SET " &
                "fullname=@fullname, " &
                "department=@department, " &
                "position=@position, " &
                "contact=@contact, " &
                "address=@address " &
                "WHERE employee_id=@id"

            Dim cmd As New MySqlCommand(sql, conn)

            cmd.Parameters.AddWithValue("@id", txtEmployeeID.Text.Trim())
            cmd.Parameters.AddWithValue("@fullname", fullName)
            cmd.Parameters.AddWithValue("@department", cboDepartment.Text.Trim())
            cmd.Parameters.AddWithValue("@position", cboPosition.Text.Trim())
            cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim())
            cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim())

            cmd.ExecuteNonQuery()

            MessageBox.Show(
                "Employee updated successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            LoadEmployees()
            ClearFields()

        Catch ex As Exception

            MessageBox.Show(
                "Unable to update employee." & vbCrLf & vbCrLf &
                ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub


    '====================================================
    ' DELETE EMPLOYEE
    '====================================================
    Private Sub btnDeleteEmployee_Click(
        sender As Object,
        e As EventArgs) Handles btnDeleteEmployee.Click

        If txtEmployeeID.Text.Trim() = "" Then

            MessageBox.Show(
                "Please select an employee first.",
                "No Employee Selected",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

            Exit Sub

        End If

        Dim result As DialogResult =
            MessageBox.Show(
                "Are you sure you want to delete this employee?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

        If result <> DialogResult.Yes Then
            Exit Sub
        End If

        Try

            If conn Is Nothing OrElse conn.State = ConnectionState.Closed Then
                Connect()
            End If

            Dim sql As String =
                "DELETE FROM employees WHERE employee_id=@id"

            Dim cmd As New MySqlCommand(sql, conn)

            cmd.Parameters.AddWithValue("@id", txtEmployeeID.Text.Trim())

            cmd.ExecuteNonQuery()

            MessageBox.Show(
                "Employee deleted successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information)

            LoadEmployees()
            ClearFields()

        Catch ex As Exception

            MessageBox.Show(
                "Unable to delete employee." & vbCrLf & vbCrLf &
                ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub


    '====================================================
    ' CLEAR EMPLOYEE
    '====================================================
    Private Sub btnClearEmployee_Click(
        sender As Object,
        e As EventArgs) Handles btnClearEmployee.Click

        ClearFields()

    End Sub


    '====================================================
    ' CLEAR FIELDS
    '====================================================
    Private Sub ClearFields()

        txtEmployeeID.Clear()
        txtFirstName.Clear()
        txtLastName.Clear()

        cboDepartment.SelectedIndex = -1
        cboDepartment.Text = ""

        cboPosition.SelectedIndex = -1
        cboPosition.Text = ""

        txtContact.Clear()
        txtAddress.Clear()

        txtEmployeeID.Focus()

    End Sub


    '====================================================
    ' SELECT EMPLOYEE FROM DATAGRIDVIEW
    '====================================================
    Private Sub DataGridView1_CellClick(
        sender As Object,
        e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        If e.RowIndex < 0 Then
            Exit Sub
        End If

        Try

            Dim row As DataGridViewRow =
                DataGridView1.Rows(e.RowIndex)

            'Employee ID
            txtEmployeeID.Text =
                row.Cells("employee_id").Value.ToString()

            'Full name
            Dim fullName As String =
                row.Cells("fullname").Value.ToString()

            'Separate fullname into first and last name
            Dim nameParts() As String =
                fullName.Split(New Char() {" "c},
                StringSplitOptions.RemoveEmptyEntries)

            If nameParts.Length > 0 Then

                txtFirstName.Text = nameParts(0)

            End If

            If nameParts.Length > 1 Then

                txtLastName.Text =
                    String.Join(" ",
                    nameParts,
                    1,
                    nameParts.Length - 1)

            Else

                txtLastName.Clear()

            End If

            'Department
            cboDepartment.Text =
                row.Cells("department").Value.ToString()

            'Position
            cboPosition.Text =
                row.Cells("position").Value.ToString()

            'Contact
            txtContact.Text =
                row.Cells("contact").Value.ToString()

            'Address
            txtAddress.Text =
                row.Cells("address").Value.ToString()

        Catch ex As Exception

            MessageBox.Show(
                "Unable to read employee information." &
                vbCrLf & vbCrLf &
                ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub


    '====================================================
    ' FORM LOAD
    '====================================================
    Private Sub frmEmployee_Load(
        sender As Object,
        e As EventArgs) Handles MyBase.Load

        Try

            If conn Is Nothing OrElse
               conn.State = ConnectionState.Closed Then

                Connect()

            End If

            LoadEmployees()

        Catch ex As Exception

            MessageBox.Show(
                "Database connection failed." &
                vbCrLf & vbCrLf &
                ex.Message,
                "Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try

    End Sub

End Class