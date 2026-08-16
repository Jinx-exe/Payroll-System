<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddPayroll
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lblEmployeeName = New System.Windows.Forms.Label()
        Me.lblEmployeeID = New System.Windows.Forms.Label()
        Me.lblDepartment = New System.Windows.Forms.Label()
        Me.txtEmployeeName = New System.Windows.Forms.TextBox()
        Me.lblPosition = New System.Windows.Forms.Label()
        Me.cboPosition = New System.Windows.Forms.ComboBox()
        Me.lblDaysWorked = New System.Windows.Forms.Label()
        Me.txtDaysWorked = New System.Windows.Forms.TextBox()
        Me.txtHoursPerDay = New System.Windows.Forms.TextBox()
        Me.txtOTHours = New System.Windows.Forms.TextBox()
        Me.lblOTHours = New System.Windows.Forms.Label()
        Me.lblHoursperDay = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnCompute = New System.Windows.Forms.Button()
        Me.cboEmployeeID = New System.Windows.Forms.ComboBox()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.cboDepartment = New System.Windows.Forms.ComboBox()
        Me.pnlEmployee = New System.Windows.Forms.Panel()
        Me.lbl = New System.Windows.Forms.Label()
        Me.pnlPayroll = New System.Windows.Forms.Panel()
        Me.Panel1.SuspendLayout()
        Me.pnlEmployee.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblEmployeeName
        '
        Me.lblEmployeeName.AutoSize = True
        Me.lblEmployeeName.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmployeeName.Location = New System.Drawing.Point(3, 145)
        Me.lblEmployeeName.Name = "lblEmployeeName"
        Me.lblEmployeeName.Size = New System.Drawing.Size(120, 21)
        Me.lblEmployeeName.TabIndex = 0
        Me.lblEmployeeName.Text = "EmployeeName"
        '
        'lblEmployeeID
        '
        Me.lblEmployeeID.AutoSize = True
        Me.lblEmployeeID.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmployeeID.Location = New System.Drawing.Point(13, 102)
        Me.lblEmployeeID.Name = "lblEmployeeID"
        Me.lblEmployeeID.Size = New System.Drawing.Size(97, 21)
        Me.lblEmployeeID.TabIndex = 1
        Me.lblEmployeeID.Text = "Employee ID"
        '
        'lblDepartment
        '
        Me.lblDepartment.AutoSize = True
        Me.lblDepartment.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDepartment.Location = New System.Drawing.Point(17, 182)
        Me.lblDepartment.Name = "lblDepartment"
        Me.lblDepartment.Size = New System.Drawing.Size(93, 21)
        Me.lblDepartment.TabIndex = 2
        Me.lblDepartment.Text = "Department"
        '
        'txtEmployeeName
        '
        Me.txtEmployeeName.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtEmployeeName.Location = New System.Drawing.Point(143, 145)
        Me.txtEmployeeName.Name = "txtEmployeeName"
        Me.txtEmployeeName.ReadOnly = True
        Me.txtEmployeeName.Size = New System.Drawing.Size(158, 20)
        Me.txtEmployeeName.TabIndex = 4
        '
        'lblPosition
        '
        Me.lblPosition.AutoSize = True
        Me.lblPosition.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPosition.Location = New System.Drawing.Point(31, 222)
        Me.lblPosition.Name = "lblPosition"
        Me.lblPosition.Size = New System.Drawing.Size(65, 21)
        Me.lblPosition.TabIndex = 6
        Me.lblPosition.Text = "Position"
        '
        'cboPosition
        '
        Me.cboPosition.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboPosition.FormattingEnabled = True
        Me.cboPosition.Items.AddRange(New Object() {"Staff", "Clerk", "Cashier", "Supervisor", "Manager"})
        Me.cboPosition.Location = New System.Drawing.Point(143, 225)
        Me.cboPosition.Name = "cboPosition"
        Me.cboPosition.Size = New System.Drawing.Size(171, 21)
        Me.cboPosition.TabIndex = 7
        '
        'lblDaysWorked
        '
        Me.lblDaysWorked.AutoSize = True
        Me.lblDaysWorked.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDaysWorked.Location = New System.Drawing.Point(452, 203)
        Me.lblDaysWorked.Name = "lblDaysWorked"
        Me.lblDaysWorked.Size = New System.Drawing.Size(102, 21)
        Me.lblDaysWorked.TabIndex = 8
        Me.lblDaysWorked.Text = "Days Worked"
        '
        'txtDaysWorked
        '
        Me.txtDaysWorked.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDaysWorked.Location = New System.Drawing.Point(595, 206)
        Me.txtDaysWorked.Name = "txtDaysWorked"
        Me.txtDaysWorked.Size = New System.Drawing.Size(171, 25)
        Me.txtDaysWorked.TabIndex = 9
        '
        'txtHoursPerDay
        '
        Me.txtHoursPerDay.Location = New System.Drawing.Point(595, 238)
        Me.txtHoursPerDay.Name = "txtHoursPerDay"
        Me.txtHoursPerDay.Size = New System.Drawing.Size(171, 20)
        Me.txtHoursPerDay.TabIndex = 10
        '
        'txtOTHours
        '
        Me.txtOTHours.Location = New System.Drawing.Point(595, 275)
        Me.txtOTHours.Name = "txtOTHours"
        Me.txtOTHours.Size = New System.Drawing.Size(171, 20)
        Me.txtOTHours.TabIndex = 11
        '
        'lblOTHours
        '
        Me.lblOTHours.AutoSize = True
        Me.lblOTHours.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOTHours.Location = New System.Drawing.Point(456, 274)
        Me.lblOTHours.Name = "lblOTHours"
        Me.lblOTHours.Size = New System.Drawing.Size(75, 21)
        Me.lblOTHours.TabIndex = 12
        Me.lblOTHours.Text = "OT Hours"
        '
        'lblHoursperDay
        '
        Me.lblHoursperDay.AutoSize = True
        Me.lblHoursperDay.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblHoursperDay.Location = New System.Drawing.Point(451, 235)
        Me.lblHoursperDay.Name = "lblHoursperDay"
        Me.lblHoursperDay.Size = New System.Drawing.Size(109, 21)
        Me.lblHoursperDay.TabIndex = 13
        Me.lblHoursperDay.Text = "Hours Per Day"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(884, 70)
        Me.Panel1.TabIndex = 14
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(70, 18)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(176, 32)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "ADD PAYROLL"
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(180, Byte), Integer), CType(CType(90, Byte), Integer))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(376, 554)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(123, 33)
        Me.btnSave.TabIndex = 15
        Me.btnSave.Text = "Save Payroll"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnCompute
        '
        Me.btnCompute.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(204, Byte), Integer))
        Me.btnCompute.FlatAppearance.BorderSize = 0
        Me.btnCompute.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCompute.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCompute.ForeColor = System.Drawing.Color.White
        Me.btnCompute.Location = New System.Drawing.Point(136, 554)
        Me.btnCompute.Name = "btnCompute"
        Me.btnCompute.Size = New System.Drawing.Size(120, 33)
        Me.btnCompute.TabIndex = 16
        Me.btnCompute.Text = "Compute Payroll"
        Me.btnCompute.UseVisualStyleBackColor = False
        '
        'cboEmployeeID
        '
        Me.cboEmployeeID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboEmployeeID.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboEmployeeID.FormattingEnabled = True
        Me.cboEmployeeID.Location = New System.Drawing.Point(116, 102)
        Me.cboEmployeeID.Name = "cboEmployeeID"
        Me.cboEmployeeID.Size = New System.Drawing.Size(230, 21)
        Me.cboEmployeeID.TabIndex = 17
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(53, Byte), Integer), CType(CType(69, Byte), Integer))
        Me.btnClear.ForeColor = System.Drawing.Color.White
        Me.btnClear.Location = New System.Drawing.Point(581, 554)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(120, 33)
        Me.btnClear.TabIndex = 19
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'cboDepartment
        '
        Me.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboDepartment.FormattingEnabled = True
        Me.cboDepartment.Location = New System.Drawing.Point(143, 182)
        Me.cboDepartment.Name = "cboDepartment"
        Me.cboDepartment.Size = New System.Drawing.Size(158, 21)
        Me.cboDepartment.TabIndex = 20
        '
        'pnlEmployee
        '
        Me.pnlEmployee.BackColor = System.Drawing.Color.White
        Me.pnlEmployee.Controls.Add(Me.lbl)
        Me.pnlEmployee.Controls.Add(Me.cboDepartment)
        Me.pnlEmployee.Controls.Add(Me.cboEmployeeID)
        Me.pnlEmployee.Controls.Add(Me.lblEmployeeID)
        Me.pnlEmployee.Controls.Add(Me.lblEmployeeName)
        Me.pnlEmployee.Controls.Add(Me.lblDepartment)
        Me.pnlEmployee.Controls.Add(Me.txtEmployeeName)
        Me.pnlEmployee.Controls.Add(Me.lblPosition)
        Me.pnlEmployee.Controls.Add(Me.cboPosition)
        Me.pnlEmployee.Location = New System.Drawing.Point(20, 90)
        Me.pnlEmployee.Name = "pnlEmployee"
        Me.pnlEmployee.Size = New System.Drawing.Size(390, 430)
        Me.pnlEmployee.TabIndex = 21
        '
        'lbl
        '
        Me.lbl.AutoSize = True
        Me.lbl.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl.Location = New System.Drawing.Point(90, 16)
        Me.lbl.Name = "lbl"
        Me.lbl.Size = New System.Drawing.Size(211, 25)
        Me.lbl.TabIndex = 21
        Me.lbl.Text = "Employee Information"
        '
        'pnlPayroll
        '
        Me.pnlPayroll.BackColor = System.Drawing.Color.White
        Me.pnlPayroll.Location = New System.Drawing.Point(430, 90)
        Me.pnlPayroll.Name = "pnlPayroll"
        Me.pnlPayroll.Size = New System.Drawing.Size(390, 430)
        Me.pnlPayroll.TabIndex = 22
        '
        'frmAddPayroll
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(884, 611)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnCompute)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.lblHoursperDay)
        Me.Controls.Add(Me.lblOTHours)
        Me.Controls.Add(Me.txtOTHours)
        Me.Controls.Add(Me.txtHoursPerDay)
        Me.Controls.Add(Me.txtDaysWorked)
        Me.Controls.Add(Me.lblDaysWorked)
        Me.Controls.Add(Me.pnlEmployee)
        Me.Controls.Add(Me.pnlPayroll)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Location = New System.Drawing.Point(430, 90)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmAddPayroll"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmAddPayroll"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.pnlEmployee.ResumeLayout(False)
        Me.pnlEmployee.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblEmployeeName As Label
    Friend WithEvents lblEmployeeID As Label
    Friend WithEvents lblDepartment As Label
    Friend WithEvents txtEmployeeName As TextBox
    Friend WithEvents lblPosition As Label
    Friend WithEvents cboPosition As ComboBox
    Friend WithEvents lblDaysWorked As Label
    Friend WithEvents txtDaysWorked As TextBox
    Friend WithEvents txtHoursPerDay As TextBox
    Friend WithEvents txtOTHours As TextBox
    Friend WithEvents lblOTHours As Label
    Friend WithEvents lblHoursperDay As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCompute As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents cboEmployeeID As ComboBox
    Friend WithEvents btnClear As Button
    Friend WithEvents cboDepartment As ComboBox
    Friend WithEvents pnlEmployee As Panel
    Friend WithEvents lbl As Label
    Friend WithEvents pnlPayroll As Panel
End Class
