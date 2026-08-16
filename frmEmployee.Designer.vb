<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmEmployee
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
        Me.pnlHead = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.txtEmployeeID = New System.Windows.Forms.TextBox()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.txtContact = New System.Windows.Forms.TextBox()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.cboDepartment = New System.Windows.Forms.ComboBox()
        Me.cboPosition = New System.Windows.Forms.ComboBox()
        Me.btnAddEmployee = New System.Windows.Forms.Button()
        Me.btnEditEmployee = New System.Windows.Forms.Button()
        Me.btnDeleteEmployee = New System.Windows.Forms.Button()
        Me.btnClearEmployee = New System.Windows.Forms.Button()
        Me.pnlEmployee = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.lblEmployeeInfo = New System.Windows.Forms.Label()
        Me.pnlRecords = New System.Windows.Forms.Panel()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.pnlRecordsHeader = New System.Windows.Forms.Panel()
        Me.txtSearchEmployee = New System.Windows.Forms.TextBox()
        Me.lblRecords = New System.Windows.Forms.Label()
        Me.pnlHead.SuspendLayout()
        Me.pnlEmployee.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnlRecords.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlRecordsHeader.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHead
        '
        Me.pnlHead.BackColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(59, Byte), Integer))
        Me.pnlHead.Controls.Add(Me.Label1)
        Me.pnlHead.Controls.Add(Me.lblTitle)
        Me.pnlHead.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHead.Location = New System.Drawing.Point(0, 0)
        Me.pnlHead.Name = "pnlHead"
        Me.pnlHead.Size = New System.Drawing.Size(1084, 72)
        Me.pnlHead.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Gainsboro
        Me.Label1.Location = New System.Drawing.Point(22, 42)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(263, 17)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Manage employee information and records"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(20, 12)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(321, 37)
        Me.lblTitle.TabIndex = 13
        Me.lblTitle.Text = "Employee Management"
        '
        'txtEmployeeID
        '
        Me.txtEmployeeID.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtEmployeeID.Location = New System.Drawing.Point(10, 62)
        Me.txtEmployeeID.Name = "txtEmployeeID"
        Me.txtEmployeeID.Size = New System.Drawing.Size(298, 25)
        Me.txtEmployeeID.TabIndex = 7
        Me.txtEmployeeID.Text = "Employee ID"
        '
        'txtFirstName
        '
        Me.txtFirstName.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFirstName.Location = New System.Drawing.Point(10, 93)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(298, 25)
        Me.txtFirstName.TabIndex = 8
        Me.txtFirstName.Text = "First Name" & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'txtLastName
        '
        Me.txtLastName.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLastName.Location = New System.Drawing.Point(10, 124)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.Size = New System.Drawing.Size(298, 25)
        Me.txtLastName.TabIndex = 9
        Me.txtLastName.Text = "Last Name"
        '
        'txtContact
        '
        Me.txtContact.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtContact.Location = New System.Drawing.Point(10, 217)
        Me.txtContact.Name = "txtContact"
        Me.txtContact.Size = New System.Drawing.Size(298, 25)
        Me.txtContact.TabIndex = 10
        Me.txtContact.Text = "Contact Number"
        '
        'txtAddress
        '
        Me.txtAddress.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtAddress.Location = New System.Drawing.Point(10, 248)
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(298, 25)
        Me.txtAddress.TabIndex = 11
        Me.txtAddress.Text = "Contact Number"
        '
        'cboDepartment
        '
        Me.cboDepartment.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboDepartment.FormattingEnabled = True
        Me.cboDepartment.Items.AddRange(New Object() {"Human Resources", "Finance", "Sales", "IT", "Marketing"})
        Me.cboDepartment.Location = New System.Drawing.Point(10, 155)
        Me.cboDepartment.Name = "cboDepartment"
        Me.cboDepartment.Size = New System.Drawing.Size(298, 25)
        Me.cboDepartment.TabIndex = 13
        Me.cboDepartment.Text = "Department"
        '
        'cboPosition
        '
        Me.cboPosition.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPosition.FormattingEnabled = True
        Me.cboPosition.Items.AddRange(New Object() {"Staff", "Clerk", "Cashier", "Supervisor", "Manager"})
        Me.cboPosition.Location = New System.Drawing.Point(10, 186)
        Me.cboPosition.Name = "cboPosition"
        Me.cboPosition.Size = New System.Drawing.Size(298, 25)
        Me.cboPosition.TabIndex = 14
        Me.cboPosition.Text = "Position "
        '
        'btnAddEmployee
        '
        Me.btnAddEmployee.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.btnAddEmployee.FlatAppearance.BorderSize = 0
        Me.btnAddEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAddEmployee.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddEmployee.ForeColor = System.Drawing.Color.White
        Me.btnAddEmployee.Location = New System.Drawing.Point(44, 346)
        Me.btnAddEmployee.Name = "btnAddEmployee"
        Me.btnAddEmployee.Size = New System.Drawing.Size(242, 23)
        Me.btnAddEmployee.TabIndex = 17
        Me.btnAddEmployee.Text = "Add Employee"
        Me.btnAddEmployee.UseVisualStyleBackColor = False
        '
        'btnEditEmployee
        '
        Me.btnEditEmployee.BackColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.btnEditEmployee.FlatAppearance.BorderSize = 0
        Me.btnEditEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnEditEmployee.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnEditEmployee.ForeColor = System.Drawing.Color.White
        Me.btnEditEmployee.Location = New System.Drawing.Point(44, 388)
        Me.btnEditEmployee.Name = "btnEditEmployee"
        Me.btnEditEmployee.Size = New System.Drawing.Size(242, 23)
        Me.btnEditEmployee.TabIndex = 18
        Me.btnEditEmployee.Text = "Edit Employee"
        Me.btnEditEmployee.UseVisualStyleBackColor = False
        '
        'btnDeleteEmployee
        '
        Me.btnDeleteEmployee.BackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(68, Byte), Integer), CType(CType(68, Byte), Integer))
        Me.btnDeleteEmployee.FlatAppearance.BorderSize = 0
        Me.btnDeleteEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDeleteEmployee.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeleteEmployee.ForeColor = System.Drawing.Color.White
        Me.btnDeleteEmployee.Location = New System.Drawing.Point(44, 428)
        Me.btnDeleteEmployee.Name = "btnDeleteEmployee"
        Me.btnDeleteEmployee.Size = New System.Drawing.Size(242, 23)
        Me.btnDeleteEmployee.TabIndex = 19
        Me.btnDeleteEmployee.Text = "Delete Employee"
        Me.btnDeleteEmployee.UseVisualStyleBackColor = False
        '
        'btnClearEmployee
        '
        Me.btnClearEmployee.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(11, Byte), Integer))
        Me.btnClearEmployee.FlatAppearance.BorderSize = 0
        Me.btnClearEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearEmployee.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClearEmployee.ForeColor = System.Drawing.Color.White
        Me.btnClearEmployee.Location = New System.Drawing.Point(44, 469)
        Me.btnClearEmployee.Name = "btnClearEmployee"
        Me.btnClearEmployee.Size = New System.Drawing.Size(242, 23)
        Me.btnClearEmployee.TabIndex = 20
        Me.btnClearEmployee.Text = "Clear Employee"
        Me.btnClearEmployee.UseVisualStyleBackColor = False
        '
        'pnlEmployee
        '
        Me.pnlEmployee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlEmployee.Controls.Add(Me.Panel1)
        Me.pnlEmployee.Controls.Add(Me.txtAddress)
        Me.pnlEmployee.Controls.Add(Me.cboPosition)
        Me.pnlEmployee.Controls.Add(Me.txtContact)
        Me.pnlEmployee.Controls.Add(Me.txtLastName)
        Me.pnlEmployee.Controls.Add(Me.btnClearEmployee)
        Me.pnlEmployee.Controls.Add(Me.btnDeleteEmployee)
        Me.pnlEmployee.Controls.Add(Me.cboDepartment)
        Me.pnlEmployee.Controls.Add(Me.btnAddEmployee)
        Me.pnlEmployee.Controls.Add(Me.btnEditEmployee)
        Me.pnlEmployee.Controls.Add(Me.txtFirstName)
        Me.pnlEmployee.Controls.Add(Me.txtEmployeeID)
        Me.pnlEmployee.Location = New System.Drawing.Point(20, 90)
        Me.pnlEmployee.Name = "pnlEmployee"
        Me.pnlEmployee.Size = New System.Drawing.Size(330, 520)
        Me.pnlEmployee.TabIndex = 22
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(184, Byte), Integer), CType(CType(166, Byte), Integer))
        Me.Panel1.Controls.Add(Me.lblEmployeeInfo)
        Me.Panel1.Location = New System.Drawing.Point(10, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(310, 45)
        Me.Panel1.TabIndex = 21
        '
        'lblEmployeeInfo
        '
        Me.lblEmployeeInfo.AutoSize = True
        Me.lblEmployeeInfo.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEmployeeInfo.Location = New System.Drawing.Point(15, 11)
        Me.lblEmployeeInfo.Name = "lblEmployeeInfo"
        Me.lblEmployeeInfo.Size = New System.Drawing.Size(206, 21)
        Me.lblEmployeeInfo.TabIndex = 1
        Me.lblEmployeeInfo.Text = "👤 Employee Information"
        '
        'pnlRecords
        '
        Me.pnlRecords.Controls.Add(Me.DataGridView1)
        Me.pnlRecords.Location = New System.Drawing.Point(370, 90)
        Me.pnlRecords.Name = "pnlRecords"
        Me.pnlRecords.Size = New System.Drawing.Size(702, 520)
        Me.pnlRecords.TabIndex = 23
        '
        'DataGridView1
        '
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.AllowUserToResizeRows = False
        Me.DataGridView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(3, 94)
        Me.DataGridView1.MultiSelect = False
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        Me.DataGridView1.RowHeadersVisible = False
        Me.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataGridView1.Size = New System.Drawing.Size(696, 423)
        Me.DataGridView1.TabIndex = 0
        '
        'pnlRecordsHeader
        '
        Me.pnlRecordsHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(59, Byte), Integer), CType(CType(130, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.pnlRecordsHeader.Controls.Add(Me.txtSearchEmployee)
        Me.pnlRecordsHeader.Controls.Add(Me.lblRecords)
        Me.pnlRecordsHeader.Location = New System.Drawing.Point(373, 90)
        Me.pnlRecordsHeader.Name = "pnlRecordsHeader"
        Me.pnlRecordsHeader.Size = New System.Drawing.Size(696, 45)
        Me.pnlRecordsHeader.TabIndex = 1
        '
        'txtSearchEmployee
        '
        Me.txtSearchEmployee.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSearchEmployee.Location = New System.Drawing.Point(462, 11)
        Me.txtSearchEmployee.Name = "txtSearchEmployee"
        Me.txtSearchEmployee.Size = New System.Drawing.Size(220, 25)
        Me.txtSearchEmployee.TabIndex = 1
        Me.txtSearchEmployee.Text = "Search:"
        '
        'lblRecords
        '
        Me.lblRecords.AutoSize = True
        Me.lblRecords.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRecords.Location = New System.Drawing.Point(15, 11)
        Me.lblRecords.Name = "lblRecords"
        Me.lblRecords.Size = New System.Drawing.Size(174, 21)
        Me.lblRecords.TabIndex = 0
        Me.lblRecords.Text = "📋 Employee Records"
        '
        'frmEmployee
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1084, 611)
        Me.Controls.Add(Me.pnlRecordsHeader)
        Me.Controls.Add(Me.pnlHead)
        Me.Controls.Add(Me.pnlEmployee)
        Me.Controls.Add(Me.pnlRecords)
        Me.Name = "frmEmployee"
        Me.Text = "frmEmployee"
        Me.pnlHead.ResumeLayout(False)
        Me.pnlHead.PerformLayout()
        Me.pnlEmployee.ResumeLayout(False)
        Me.pnlEmployee.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.pnlRecords.ResumeLayout(False)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlRecordsHeader.ResumeLayout(False)
        Me.pnlRecordsHeader.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHead As Panel
    Friend WithEvents txtEmployeeID As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtContact As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents cboDepartment As ComboBox
    Friend WithEvents cboPosition As ComboBox
    Friend WithEvents btnAddEmployee As Button
    Friend WithEvents btnEditEmployee As Button
    Friend WithEvents btnDeleteEmployee As Button
    Friend WithEvents btnClearEmployee As Button
    Friend WithEvents pnlEmployee As Panel
    Friend WithEvents pnlRecords As Panel
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblEmployeeInfo As Label
    Friend WithEvents pnlRecordsHeader As Panel
    Friend WithEvents lblRecords As Label
    Friend WithEvents txtSearchEmployee As TextBox
End Class
