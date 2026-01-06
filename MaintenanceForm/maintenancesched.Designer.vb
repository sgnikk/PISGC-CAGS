<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class maintenancesched
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.CheckWednesday = New System.Windows.Forms.CheckBox()
        Me.CheckTuesday = New System.Windows.Forms.CheckBox()
        Me.CheckFriday = New System.Windows.Forms.CheckBox()
        Me.CheckThursday = New System.Windows.Forms.CheckBox()
        Me.CheckMonday = New System.Windows.Forms.CheckBox()
        Me.txtsection = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtgrade = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.endTime = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.startTime = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Guna2HtmlLabel5 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.btnDelete = New Guna.UI2.WinForms.Guna2Button()
        Me.cmbsubject = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnSave = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2HtmlLabel2 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.cmbTeacher = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.Guna2HtmlLabel1 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel4 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.btnUpdate = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2Button1 = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2HtmlLabel3 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        Me.Guna2HtmlLabel6 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Guna2HtmlLabel7 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.txtacademic = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Panel1.SuspendLayout()
        Me.Guna2Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'CheckWednesday
        '
        Me.CheckWednesday.AutoSize = True
        Me.CheckWednesday.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckWednesday.Location = New System.Drawing.Point(271, 12)
        Me.CheckWednesday.Name = "CheckWednesday"
        Me.CheckWednesday.Size = New System.Drawing.Size(110, 24)
        Me.CheckWednesday.TabIndex = 143
        Me.CheckWednesday.Text = "Wednesday"
        Me.CheckWednesday.UseVisualStyleBackColor = True
        '
        'CheckTuesday
        '
        Me.CheckTuesday.AutoSize = True
        Me.CheckTuesday.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckTuesday.Location = New System.Drawing.Point(160, 12)
        Me.CheckTuesday.Name = "CheckTuesday"
        Me.CheckTuesday.Size = New System.Drawing.Size(86, 24)
        Me.CheckTuesday.TabIndex = 142
        Me.CheckTuesday.Text = "Tuesday"
        Me.CheckTuesday.UseVisualStyleBackColor = True
        '
        'CheckFriday
        '
        Me.CheckFriday.AutoSize = True
        Me.CheckFriday.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckFriday.Location = New System.Drawing.Point(159, 47)
        Me.CheckFriday.Name = "CheckFriday"
        Me.CheckFriday.Size = New System.Drawing.Size(74, 24)
        Me.CheckFriday.TabIndex = 141
        Me.CheckFriday.Text = "Friday"
        Me.CheckFriday.UseVisualStyleBackColor = True
        '
        'CheckThursday
        '
        Me.CheckThursday.AutoSize = True
        Me.CheckThursday.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckThursday.Location = New System.Drawing.Point(15, 47)
        Me.CheckThursday.Name = "CheckThursday"
        Me.CheckThursday.Size = New System.Drawing.Size(94, 24)
        Me.CheckThursday.TabIndex = 140
        Me.CheckThursday.Text = "Thursday"
        Me.CheckThursday.UseVisualStyleBackColor = True
        '
        'CheckMonday
        '
        Me.CheckMonday.AutoSize = True
        Me.CheckMonday.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckMonday.Location = New System.Drawing.Point(15, 12)
        Me.CheckMonday.Name = "CheckMonday"
        Me.CheckMonday.Size = New System.Drawing.Size(88, 24)
        Me.CheckMonday.TabIndex = 139
        Me.CheckMonday.Text = "Monday"
        Me.CheckMonday.UseVisualStyleBackColor = True
        '
        'txtsection
        '
        Me.txtsection.BorderRadius = 5
        Me.txtsection.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtsection.DefaultText = ""
        Me.txtsection.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtsection.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtsection.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtsection.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtsection.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtsection.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtsection.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtsection.Location = New System.Drawing.Point(590, 88)
        Me.txtsection.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtsection.Name = "txtsection"
        Me.txtsection.PlaceholderText = ""
        Me.txtsection.SelectedText = ""
        Me.txtsection.ShortcutsEnabled = False
        Me.txtsection.Size = New System.Drawing.Size(269, 37)
        Me.txtsection.TabIndex = 138
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(679, 255)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(39, 20)
        Me.Label7.TabIndex = 133
        Me.Label7.Text = "End:"
        '
        'txtgrade
        '
        Me.txtgrade.BorderRadius = 5
        Me.txtgrade.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtgrade.DefaultText = ""
        Me.txtgrade.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtgrade.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtgrade.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtgrade.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtgrade.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtgrade.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtgrade.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtgrade.Location = New System.Drawing.Point(324, 87)
        Me.txtgrade.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtgrade.Name = "txtgrade"
        Me.txtgrade.PlaceholderText = ""
        Me.txtgrade.SelectedText = ""
        Me.txtgrade.ShortcutsEnabled = False
        Me.txtgrade.Size = New System.Drawing.Size(260, 36)
        Me.txtgrade.TabIndex = 137
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(475, 252)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(45, 20)
        Me.Label5.TabIndex = 132
        Me.Label5.Text = "Start:"
        '
        'endTime
        '
        Me.endTime.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.endTime.BorderRadius = 5
        Me.endTime.BorderThickness = 1
        Me.endTime.Checked = True
        Me.endTime.CustomFormat = "hh:mm tt"
        Me.endTime.FillColor = System.Drawing.Color.White
        Me.endTime.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.endTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.endTime.Location = New System.Drawing.Point(683, 284)
        Me.endTime.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.endTime.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.endTime.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.endTime.Name = "endTime"
        Me.endTime.ShowUpDown = True
        Me.endTime.Size = New System.Drawing.Size(177, 46)
        Me.endTime.TabIndex = 131
        Me.endTime.Value = New Date(2024, 10, 7, 9, 0, 0, 0)
        '
        'startTime
        '
        Me.startTime.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.startTime.BorderRadius = 5
        Me.startTime.BorderThickness = 1
        Me.startTime.Checked = True
        Me.startTime.CustomFormat = "hh:mm tt"
        Me.startTime.FillColor = System.Drawing.Color.White
        Me.startTime.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.startTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.startTime.Location = New System.Drawing.Point(479, 284)
        Me.startTime.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.startTime.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.startTime.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.startTime.Name = "startTime"
        Me.startTime.ShowUpDown = True
        Me.startTime.Size = New System.Drawing.Size(178, 46)
        Me.startTime.TabIndex = 130
        Me.startTime.Value = New Date(2024, 10, 7, 8, 0, 0, 0)
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.Info
        Me.Label1.Location = New System.Drawing.Point(9, 11)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(101, 20)
        Me.Label1.TabIndex = 72
        Me.Label1.Text = "Add schedule"
        '
        'Guna2HtmlLabel5
        '
        Me.Guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel5.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel5.Location = New System.Drawing.Point(37, 271)
        Me.Guna2HtmlLabel5.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2HtmlLabel5.Name = "Guna2HtmlLabel5"
        Me.Guna2HtmlLabel5.Size = New System.Drawing.Size(34, 22)
        Me.Guna2HtmlLabel5.TabIndex = 129
        Me.Guna2HtmlLabel5.Text = "Day:"
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.Animated = True
        Me.btnDelete.BorderRadius = 5
        Me.btnDelete.BorderThickness = 1
        Me.btnDelete.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnDelete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnDelete.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnDelete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnDelete.FillColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDelete.ForeColor = System.Drawing.Color.Black
        Me.btnDelete.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnDelete.ImageOffset = New System.Drawing.Point(20, 1)
        Me.btnDelete.ImageSize = New System.Drawing.Size(10, 10)
        Me.btnDelete.Location = New System.Drawing.Point(556, 389)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(143, 42)
        Me.btnDelete.TabIndex = 136
        Me.btnDelete.Text = "Delete"
        '
        'cmbsubject
        '
        Me.cmbsubject.BackColor = System.Drawing.Color.Transparent
        Me.cmbsubject.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.cmbsubject.BorderRadius = 5
        Me.cmbsubject.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbsubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbsubject.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbsubject.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbsubject.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbsubject.ForeColor = System.Drawing.Color.Black
        Me.cmbsubject.ItemHeight = 30
        Me.cmbsubject.Location = New System.Drawing.Point(37, 175)
        Me.cmbsubject.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbsubject.Name = "cmbsubject"
        Me.cmbsubject.Size = New System.Drawing.Size(393, 36)
        Me.cmbsubject.TabIndex = 127
        '
        'btnSave
        '
        Me.btnSave.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSave.Animated = True
        Me.btnSave.BorderRadius = 5
        Me.btnSave.BorderThickness = 1
        Me.btnSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSave.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnSave.ImageOffset = New System.Drawing.Point(20, 1)
        Me.btnSave.ImageSize = New System.Drawing.Size(10, 10)
        Me.btnSave.Location = New System.Drawing.Point(716, 389)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(143, 42)
        Me.btnSave.TabIndex = 134
        Me.btnSave.Text = "Save"
        '
        'Guna2HtmlLabel2
        '
        Me.Guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel2.Location = New System.Drawing.Point(479, 147)
        Me.Guna2HtmlLabel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2HtmlLabel2.Name = "Guna2HtmlLabel2"
        Me.Guna2HtmlLabel2.Size = New System.Drawing.Size(61, 22)
        Me.Guna2HtmlLabel2.TabIndex = 126
        Me.Guna2HtmlLabel2.Text = "Teacher:"
        '
        'cmbTeacher
        '
        Me.cmbTeacher.BackColor = System.Drawing.Color.Transparent
        Me.cmbTeacher.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.cmbTeacher.BorderRadius = 5
        Me.cmbTeacher.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbTeacher.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTeacher.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbTeacher.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbTeacher.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbTeacher.ForeColor = System.Drawing.Color.Black
        Me.cmbTeacher.ItemHeight = 30
        Me.cmbTeacher.Location = New System.Drawing.Point(479, 175)
        Me.cmbTeacher.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbTeacher.Name = "cmbTeacher"
        Me.cmbTeacher.Size = New System.Drawing.Size(381, 36)
        Me.cmbTeacher.TabIndex = 125
        '
        'Guna2HtmlLabel1
        '
        Me.Guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel1.Location = New System.Drawing.Point(590, 59)
        Me.Guna2HtmlLabel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2HtmlLabel1.Name = "Guna2HtmlLabel1"
        Me.Guna2HtmlLabel1.Size = New System.Drawing.Size(57, 22)
        Me.Guna2HtmlLabel1.TabIndex = 124
        Me.Guna2HtmlLabel1.Text = "Section:"
        '
        'Guna2HtmlLabel4
        '
        Me.Guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel4.Location = New System.Drawing.Point(324, 59)
        Me.Guna2HtmlLabel4.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2HtmlLabel4.Name = "Guna2HtmlLabel4"
        Me.Guna2HtmlLabel4.Size = New System.Drawing.Size(91, 22)
        Me.Guna2HtmlLabel4.TabIndex = 123
        Me.Guna2HtmlLabel4.Text = "Grade Level :"
        '
        'btnUpdate
        '
        Me.btnUpdate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnUpdate.Animated = True
        Me.btnUpdate.BorderRadius = 5
        Me.btnUpdate.BorderThickness = 1
        Me.btnUpdate.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnUpdate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnUpdate.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnUpdate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnUpdate.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.btnUpdate.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.ForeColor = System.Drawing.Color.White
        Me.btnUpdate.ImageAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.btnUpdate.ImageOffset = New System.Drawing.Point(20, 1)
        Me.btnUpdate.ImageSize = New System.Drawing.Size(10, 10)
        Me.btnUpdate.Location = New System.Drawing.Point(716, 389)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(4)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(143, 42)
        Me.btnUpdate.TabIndex = 135
        Me.btnUpdate.Text = "Update"
        '
        'Guna2Button1
        '
        Me.Guna2Button1.Animated = True
        Me.Guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2Button1.FillColor = System.Drawing.Color.Transparent
        Me.Guna2Button1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Guna2Button1.ForeColor = System.Drawing.Color.White
        Me.Guna2Button1.Location = New System.Drawing.Point(813, 1)
        Me.Guna2Button1.Margin = New System.Windows.Forms.Padding(4)
        Me.Guna2Button1.Name = "Guna2Button1"
        Me.Guna2Button1.Size = New System.Drawing.Size(79, 37)
        Me.Guna2Button1.TabIndex = 72
        Me.Guna2Button1.Text = "Close"
        '
        'Guna2HtmlLabel3
        '
        Me.Guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel3.Location = New System.Drawing.Point(37, 147)
        Me.Guna2HtmlLabel3.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2HtmlLabel3.Name = "Guna2HtmlLabel3"
        Me.Guna2HtmlLabel3.Size = New System.Drawing.Size(57, 22)
        Me.Guna2HtmlLabel3.TabIndex = 128
        Me.Guna2HtmlLabel3.Text = "Subject:"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.Panel1.Controls.Add(Me.Guna2Button1)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(898, 39)
        Me.Panel1.TabIndex = 122
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Font = New System.Drawing.Font("Segoe UI Semibold", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox1.Location = New System.Drawing.Point(41, 229)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(135, 23)
        Me.CheckBox1.TabIndex = 144
        Me.CheckBox1.Text = "Add A Breaktime"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'Guna2HtmlLabel6
        '
        Me.Guna2HtmlLabel6.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel6.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel6.Location = New System.Drawing.Point(421, 59)
        Me.Guna2HtmlLabel6.Name = "Guna2HtmlLabel6"
        Me.Guna2HtmlLabel6.Size = New System.Drawing.Size(124, 22)
        Me.Guna2HtmlLabel6.TabIndex = 146
        Me.Guna2HtmlLabel6.Text = "Guna2HtmlLabel6"
        '
        'Guna2Panel1
        '
        Me.Guna2Panel1.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.Guna2Panel1.BorderRadius = 5
        Me.Guna2Panel1.BorderThickness = 1
        Me.Guna2Panel1.Controls.Add(Me.CheckMonday)
        Me.Guna2Panel1.Controls.Add(Me.CheckTuesday)
        Me.Guna2Panel1.Controls.Add(Me.CheckWednesday)
        Me.Guna2Panel1.Controls.Add(Me.CheckFriday)
        Me.Guna2Panel1.Controls.Add(Me.CheckThursday)
        Me.Guna2Panel1.CustomBorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.Guna2Panel1.Location = New System.Drawing.Point(37, 299)
        Me.Guna2Panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.Guna2Panel1.Name = "Guna2Panel1"
        Me.Guna2Panel1.Size = New System.Drawing.Size(393, 84)
        Me.Guna2Panel1.TabIndex = 147
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.Guna2HtmlLabel7)
        Me.Panel2.Controls.Add(Me.txtacademic)
        Me.Panel2.Controls.Add(Me.Guna2HtmlLabel6)
        Me.Panel2.Controls.Add(Me.txtsection)
        Me.Panel2.Controls.Add(Me.btnSave)
        Me.Panel2.Controls.Add(Me.btnUpdate)
        Me.Panel2.Controls.Add(Me.txtgrade)
        Me.Panel2.Controls.Add(Me.btnDelete)
        Me.Panel2.Controls.Add(Me.Guna2HtmlLabel1)
        Me.Panel2.Controls.Add(Me.Guna2HtmlLabel4)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(898, 470)
        Me.Panel2.TabIndex = 148
        '
        'Guna2HtmlLabel7
        '
        Me.Guna2HtmlLabel7.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel7.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel7.Location = New System.Drawing.Point(36, 59)
        Me.Guna2HtmlLabel7.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2HtmlLabel7.Name = "Guna2HtmlLabel7"
        Me.Guna2HtmlLabel7.Size = New System.Drawing.Size(116, 22)
        Me.Guna2HtmlLabel7.TabIndex = 148
        Me.Guna2HtmlLabel7.Text = "Academic Level :"
        '
        'txtacademic
        '
        Me.txtacademic.BorderRadius = 5
        Me.txtacademic.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtacademic.DefaultText = ""
        Me.txtacademic.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtacademic.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtacademic.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtacademic.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtacademic.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtacademic.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtacademic.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtacademic.Location = New System.Drawing.Point(36, 87)
        Me.txtacademic.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtacademic.Name = "txtacademic"
        Me.txtacademic.PlaceholderText = ""
        Me.txtacademic.SelectedText = ""
        Me.txtacademic.ShortcutsEnabled = False
        Me.txtacademic.Size = New System.Drawing.Size(282, 37)
        Me.txtacademic.TabIndex = 147
        '
        'maintenancesched
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(898, 470)
        Me.Controls.Add(Me.CheckBox1)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.endTime)
        Me.Controls.Add(Me.startTime)
        Me.Controls.Add(Me.Guna2HtmlLabel5)
        Me.Controls.Add(Me.cmbsubject)
        Me.Controls.Add(Me.Guna2HtmlLabel2)
        Me.Controls.Add(Me.cmbTeacher)
        Me.Controls.Add(Me.Guna2HtmlLabel3)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Guna2Panel1)
        Me.Controls.Add(Me.Panel2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "maintenancesched"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "maintenancesched"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Guna2Panel1.ResumeLayout(False)
        Me.Guna2Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CheckWednesday As CheckBox
    Friend WithEvents CheckTuesday As CheckBox
    Friend WithEvents CheckFriday As CheckBox
    Friend WithEvents CheckThursday As CheckBox
    Friend WithEvents CheckMonday As CheckBox
    Friend WithEvents txtsection As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtgrade As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents endTime As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents startTime As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents Label1 As Label
    Friend WithEvents Guna2HtmlLabel5 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents btnDelete As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents cmbsubject As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2HtmlLabel2 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents cmbTeacher As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents Guna2HtmlLabel1 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel4 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents btnUpdate As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2Button1 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2HtmlLabel3 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents Guna2HtmlLabel6 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Guna2HtmlLabel7 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents txtacademic As Guna.UI2.WinForms.Guna2TextBox
End Class
