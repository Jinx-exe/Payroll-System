Imports System.Data

Module GlobalData
    Public PayrollTable As New DataTable()

    Public Sub InitializePayrollTable()
        If PayrollTable.Columns.Count = 0 Then
            PayrollTable.Columns.Add("EmployeeID", GetType(String))
            PayrollTable.Columns.Add("EmployeeName", GetType(String))
            PayrollTable.Columns.Add("Department", GetType(String))
            PayrollTable.Columns.Add("Position", GetType(String))
            PayrollTable.Columns.Add("RatePerHour", GetType(String))
            PayrollTable.Columns.Add("GrossPay", GetType(String))
            PayrollTable.Columns.Add("OTPay", GetType(String))
            PayrollTable.Columns.Add("TotalPay", GetType(String))
        End If
    End Sub
End Module