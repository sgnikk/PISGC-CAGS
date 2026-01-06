<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class preschoolschedule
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
        Me.startTime = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.Friday = New Guna.UI2.WinForms.Guna2CheckBox()
        Me.Thursday = New Guna.UI2.WinForms.Guna2CheckBox()
        Me.Wednesday = New Guna.UI2.WinForms.Guna2CheckBox()
        Me.Tuesday = New Guna.UI2.WinForms.Guna2CheckBox()
        Me.Monday = New Guna.UI2.WinForms.Guna2CheckBox()
        Me.btnDelete = New Guna.UI2.WinForms.Guna2Button()
        Me.btnUpdate = New Guna.UI2.WinForms.Guna2Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.endTime = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.Guna2HtmlLabel5 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel3 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel2 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel1 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2HtmlLabel4 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.Guna2Button1 = New Guna.UI2.WinForms.Guna2Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbsubject = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Guna2HtmlLabel7 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.txtacademic = New Guna.UI2.WinForms.Guna2TextBox()
        Me.Guna2HtmlLabel6 = New Guna.UI2.WinForms.Guna2HtmlLabel()
        Me.CheckBox1 = New System.Windows.Forms.CheckBox()
        Me.txtTeacher = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtsection = New Guna.UI2.WinForms.Guna2TextBox()
        Me.txtgrade = New Guna.UI2.WinForms.Guna2TextBox()
        Me.btnSave = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Guna2Panel1.SuspendLayout()
        Me.SuspendLayout()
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
        Me.startTime.Size = New System.Drawing.Size(183, 44)
        Me.startTime.TabIndex = 92
        Me.startTime.Value = New Date(2024, 10, 7, 8, 0, 0, 0)
        '
        'Friday
        '
        Me.Friday.AutoSize = True
        Me.Friday.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Friday.CheckedState.BorderRadius = 0
        Me.Friday.CheckedState.BorderThickness = 0
        Me.Friday.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Friday.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Friday.Location = New System.Drawing.Point(147, 50)
        Me.Friday.Name = "Friday"
        Me.Friday.Size = New System.Drawing.Size(74, 24)
        Me.Friday.TabIndex = 87
        Me.Friday.Text = "Friday"
        Me.Friday.UncheckedState.BorderColor = System.Drawing.Color.Black
        Me.Friday.UncheckedState.BorderRadius = 0
        Me.Friday.UncheckedState.BorderThickness = 1
        Me.Friday.UncheckedState.FillColor = System.Drawing.Color.White
        '
        'Thursday
        '
        Me.Thursday.AutoSize = True
        Me.Thursday.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Thursday.CheckedState.BorderRadius = 0
        Me.Thursday.CheckedState.BorderThickness = 0
        Me.Thursday.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Thursday.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Thursday.Location = New System.Drawing.Point(12, 50)
        Me.Thursday.Name = "Thursday"
        Me.Thursday.Size = New System.Drawing.Size(94, 24)
        Me.Thursday.TabIndex = 86
        Me.Thursday.Text = "Thursday"
        Me.Thursday.UncheckedState.BorderColor = System.Drawing.Color.Black
        Me.Thursday.UncheckedState.BorderRadius = 0
        Me.Thursday.UncheckedState.BorderThickness = 1
        Me.Thursday.UncheckedState.FillColor = System.Drawing.Color.White
        '
        'Wednesday
        '
        Me.Wednesday.AutoSize = True
        Me.Wednesday.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Wednesday.CheckedState.BorderRadius = 0
        Me.Wednesday.CheckedState.BorderThickness = 0
        Me.Wednesday.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Wednesday.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Wednesday.Location = New System.Drawing.Point(280, 10)
        Me.Wednesday.Name = "Wednesday"
        Me.Wednesday.Size = New System.Drawing.Size(110, 24)
        Me.Wednesday.TabIndex = 85
        Me.Wednesday.Text = "Wednesday"
        Me.Wednesday.UncheckedState.BorderColor = System.Drawing.Color.Black
        Me.Wednesday.UncheckedState.BorderRadius = 0
        Me.Wednesday.UncheckedState.BorderThickness = 1
        Me.Wednesday.UncheckedState.FillColor = System.Drawing.Color.White
        '
        'Tuesday
        '
        Me.Tuesday.AutoSize = True
        Me.Tuesday.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Tuesday.CheckedState.BorderRadius = 0
        Me.Tuesday.CheckedState.BorderThickness = 0
        Me.Tuesday.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Tuesday.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Tuesday.Location = New System.Drawing.Point(147, 10)
        Me.Tuesday.Name = "Tuesday"
        Me.Tuesday.Size = New System.Drawing.Size(86, 24)
        Me.Tuesday.TabIndex = 84
        Me.Tuesday.Text = "Tuesday"
        Me.Tuesday.UncheckedState.BorderColor = System.Drawing.Color.Black
        Me.Tuesday.UncheckedState.BorderRadius = 0
        Me.Tuesday.UncheckedState.BorderThickness = 1
        Me.Tuesday.UncheckedState.FillColor = System.Drawing.Color.White
        '
        'Monday
        '
        Me.Monday.AutoSize = True
        Me.Monday.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Monday.CheckedState.BorderRadius = 0
        Me.Monday.CheckedState.BorderThickness = 0
        Me.Monday.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Monday.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Monday.Location = New System.Drawing.Point(12, 10)
        Me.Monday.Name = "Monday"
        Me.Monday.Size = New System.Drawing.Size(88, 24)
        Me.Monday.TabIndex = 83
        Me.Monday.Text = "Monday"
        Me.Monday.UncheckedState.BorderColor = System.Drawing.Color.Black
        Me.Monday.UncheckedState.BorderRadius = 0
        Me.Monday.UncheckedState.BorderThickness = 1
        Me.Monday.UncheckedState.FillColor = System.Drawing.Color.White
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
        Me.btnDelete.Location = New System.Drawing.Point(557, 387)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(4)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(143, 42)
        Me.btnDelete.TabIndex = 82
        Me.btnDelete.Text = "Delete"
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
        Me.btnUpdate.Location = New System.Drawing.Point(721, 387)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(4)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(143, 42)
        Me.btnUpdate.TabIndex = 81
        Me.btnUpdate.Text = "Update"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.Label7.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(678, 252)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(39, 20)
        Me.Label7.TabIndex = 95
        Me.Label7.Text = "End:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.Label5.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(475, 252)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(45, 20)
        Me.Label5.TabIndex = 94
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
        Me.endTime.Location = New System.Drawing.Point(682, 284)
        Me.endTime.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.endTime.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.endTime.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.endTime.Name = "endTime"
        Me.endTime.ShowUpDown = True
        Me.endTime.Size = New System.Drawing.Size(182, 44)
        Me.endTime.TabIndex = 93
        Me.endTime.Value = New Date(2024, 10, 7, 9, 0, 0, 0)
        '
        'Guna2HtmlLabel5
        '
        Me.Guna2HtmlLabel5.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.Guna2HtmlLabel5.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel5.Location = New System.Drawing.Point(37, 256)
        Me.Guna2HtmlLabel5.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2HtmlLabel5.Name = "Guna2HtmlLabel5"
        Me.Guna2HtmlLabel5.Size = New System.Drawing.Size(34, 22)
        Me.Guna2HtmlLabel5.TabIndex = 91
        Me.Guna2HtmlLabel5.Text = "Day:"
        '
        'Guna2HtmlLabel3
        '
        Me.Guna2HtmlLabel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.Guna2HtmlLabel3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel3.Location = New System.Drawing.Point(37, 147)
        Me.Guna2HtmlLabel3.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2HtmlLabel3.Name = "Guna2HtmlLabel3"
        Me.Guna2HtmlLabel3.Size = New System.Drawing.Size(57, 22)
        Me.Guna2HtmlLabel3.TabIndex = 90
        Me.Guna2HtmlLabel3.Text = "Subject:"
        '
        'Guna2HtmlLabel2
        '
        Me.Guna2HtmlLabel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.Guna2HtmlLabel2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel2.Location = New System.Drawing.Point(479, 147)
        Me.Guna2HtmlLabel2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2HtmlLabel2.Name = "Guna2HtmlLabel2"
        Me.Guna2HtmlLabel2.Size = New System.Drawing.Size(61, 22)
        Me.Guna2HtmlLabel2.TabIndex = 88
        Me.Guna2HtmlLabel2.Text = "Teacher:"
        '
        'Guna2HtmlLabel1
        '
        Me.Guna2HtmlLabel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.Guna2HtmlLabel1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel1.Location = New System.Drawing.Point(616, 60)
        Me.Guna2HtmlLabel1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2HtmlLabel1.Name = "Guna2HtmlLabel1"
        Me.Guna2HtmlLabel1.Size = New System.Drawing.Size(57, 22)
        Me.Guna2HtmlLabel1.TabIndex = 86
        Me.Guna2HtmlLabel1.Text = "Section:"
        '
        'Guna2HtmlLabel4
        '
        Me.Guna2HtmlLabel4.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.Guna2HtmlLabel4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel4.Location = New System.Drawing.Point(317, 59)
        Me.Guna2HtmlLabel4.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2HtmlLabel4.Name = "Guna2HtmlLabel4"
        Me.Guna2HtmlLabel4.Size = New System.Drawing.Size(91, 22)
        Me.Guna2HtmlLabel4.TabIndex = 84
        Me.Guna2HtmlLabel4.Text = "Grade Level :"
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
        Me.Guna2Button1.Location = New System.Drawing.Point(819, 0)
        Me.Guna2Button1.Margin = New System.Windows.Forms.Padding(4)
        Me.Guna2Button1.Name = "Guna2Button1"
        Me.Guna2Button1.Size = New System.Drawing.Size(79, 37)
        Me.Guna2Button1.TabIndex = 72
        Me.Guna2Button1.Text = "Close"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.Info
        Me.Label1.Location = New System.Drawing.Point(9, 11)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(98, 20)
        Me.Label1.TabIndex = 72
        Me.Label1.Text = "Maintenance"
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
        Me.cmbsubject.Location = New System.Drawing.Point(37, 173)
        Me.cmbsubject.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbsubject.Name = "cmbsubject"
        Me.cmbsubject.Size = New System.Drawing.Size(393, 36)
        Me.cmbsubject.TabIndex = 89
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
        Me.Panel1.TabIndex = 82
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.Guna2HtmlLabel7)
        Me.Panel2.Controls.Add(Me.txtacademic)
        Me.Panel2.Controls.Add(Me.Guna2HtmlLabel4)
        Me.Panel2.Controls.Add(Me.Guna2HtmlLabel6)
        Me.Panel2.Controls.Add(Me.CheckBox1)
        Me.Panel2.Controls.Add(Me.Guna2HtmlLabel5)
        Me.Panel2.Controls.Add(Me.startTime)
        Me.Panel2.Controls.Add(Me.txtTeacher)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.Label7)
        Me.Panel2.Controls.Add(Me.txtsection)
        Me.Panel2.Controls.Add(Me.txtgrade)
        Me.Panel2.Controls.Add(Me.endTime)
        Me.Panel2.Controls.Add(Me.Guna2HtmlLabel3)
        Me.Panel2.Controls.Add(Me.Guna2HtmlLabel2)
        Me.Panel2.Controls.Add(Me.cmbsubject)
        Me.Panel2.Controls.Add(Me.Guna2HtmlLabel1)
        Me.Panel2.Controls.Add(Me.btnSave)
        Me.Panel2.Controls.Add(Me.btnDelete)
        Me.Panel2.Controls.Add(Me.btnUpdate)
        Me.Panel2.Controls.Add(Me.Guna2Panel1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(898, 470)
        Me.Panel2.TabIndex = 96
        '
        'Guna2HtmlLabel7
        '
        Me.Guna2HtmlLabel7.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.Guna2HtmlLabel7.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel7.Location = New System.Drawing.Point(37, 59)
        Me.Guna2HtmlLabel7.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2HtmlLabel7.Name = "Guna2HtmlLabel7"
        Me.Guna2HtmlLabel7.Size = New System.Drawing.Size(116, 22)
        Me.Guna2HtmlLabel7.TabIndex = 152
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
        Me.txtacademic.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.txtacademic.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtacademic.Location = New System.Drawing.Point(37, 87)
        Me.txtacademic.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtacademic.Name = "txtacademic"
        Me.txtacademic.PlaceholderText = ""
        Me.txtacademic.SelectedText = ""
        Me.txtacademic.ShortcutsEnabled = False
        Me.txtacademic.Size = New System.Drawing.Size(274, 36)
        Me.txtacademic.TabIndex = 151
        '
        'Guna2HtmlLabel6
        '
        Me.Guna2HtmlLabel6.BackColor = System.Drawing.Color.Transparent
        Me.Guna2HtmlLabel6.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2HtmlLabel6.Location = New System.Drawing.Point(414, 59)
        Me.Guna2HtmlLabel6.Name = "Guna2HtmlLabel6"
        Me.Guna2HtmlLabel6.Size = New System.Drawing.Size(124, 22)
        Me.Guna2HtmlLabel6.TabIndex = 150
        Me.Guna2HtmlLabel6.Text = "Guna2HtmlLabel6"
        '
        'CheckBox1
        '
        Me.CheckBox1.AutoSize = True
        Me.CheckBox1.Font = New System.Drawing.Font("Segoe UI Semibold", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CheckBox1.Location = New System.Drawing.Point(37, 218)
        Me.CheckBox1.Name = "CheckBox1"
        Me.CheckBox1.Size = New System.Drawing.Size(135, 23)
        Me.CheckBox1.TabIndex = 149
        Me.CheckBox1.Text = "Add A Breaktime"
        Me.CheckBox1.UseVisualStyleBackColor = True
        '
        'txtTeacher
        '
        Me.txtTeacher.BorderRadius = 5
        Me.txtTeacher.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtTeacher.DefaultText = ""
        Me.txtTeacher.DisabledState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer), CType(CType(208, Byte), Integer))
        Me.txtTeacher.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.txtTeacher.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtTeacher.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer), CType(CType(138, Byte), Integer))
        Me.txtTeacher.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtTeacher.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtTeacher.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.txtTeacher.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtTeacher.Location = New System.Drawing.Point(479, 175)
        Me.txtTeacher.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtTeacher.Name = "txtTeacher"
        Me.txtTeacher.PlaceholderText = ""
        Me.txtTeacher.SelectedText = ""
        Me.txtTeacher.ShortcutsEnabled = False
        Me.txtTeacher.Size = New System.Drawing.Size(393, 36)
        Me.txtTeacher.TabIndex = 92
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
        Me.txtsection.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.txtsection.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtsection.Location = New System.Drawing.Point(616, 88)
        Me.txtsection.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtsection.Name = "txtsection"
        Me.txtsection.PlaceholderText = ""
        Me.txtsection.SelectedText = ""
        Me.txtsection.ShortcutsEnabled = False
        Me.txtsection.Size = New System.Drawing.Size(256, 36)
        Me.txtsection.TabIndex = 91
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
        Me.txtgrade.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.txtgrade.HoverState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtgrade.Location = New System.Drawing.Point(317, 88)
        Me.txtgrade.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtgrade.Name = "txtgrade"
        Me.txtgrade.PlaceholderText = ""
        Me.txtgrade.SelectedText = ""
        Me.txtgrade.ShortcutsEnabled = False
        Me.txtgrade.Size = New System.Drawing.Size(293, 36)
        Me.txtgrade.TabIndex = 90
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
        Me.btnSave.Location = New System.Drawing.Point(721, 387)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(143, 42)
        Me.btnSave.TabIndex = 80
        Me.btnSave.Text = "Save"
        '
        'Guna2Panel1
        '
        Me.Guna2Panel1.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.Guna2Panel1.BorderRadius = 5
        Me.Guna2Panel1.BorderThickness = 1
        Me.Guna2Panel1.Controls.Add(Me.Thursday)
        Me.Guna2Panel1.Controls.Add(Me.Monday)
        Me.Guna2Panel1.Controls.Add(Me.Wednesday)
        Me.Guna2Panel1.Controls.Add(Me.Tuesday)
        Me.Guna2Panel1.Controls.Add(Me.Friday)
        Me.Guna2Panel1.CustomBorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.Guna2Panel1.Location = New System.Drawing.Point(37, 284)
        Me.Guna2Panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.Guna2Panel1.Name = "Guna2Panel1"
        Me.Guna2Panel1.Size = New System.Drawing.Size(393, 84)
        Me.Guna2Panel1.TabIndex = 148
        '
        'preschoolschedule
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(898, 470)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "preschoolschedule"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "preschoolschedule"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Guna2Panel1.ResumeLayout(False)
        Me.Guna2Panel1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents startTime As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents Friday As Guna.UI2.WinForms.Guna2CheckBox
    Friend WithEvents Thursday As Guna.UI2.WinForms.Guna2CheckBox
    Friend WithEvents Wednesday As Guna.UI2.WinForms.Guna2CheckBox
    Friend WithEvents Tuesday As Guna.UI2.WinForms.Guna2CheckBox
    Friend WithEvents Monday As Guna.UI2.WinForms.Guna2CheckBox
    Friend WithEvents btnDelete As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnUpdate As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Label7 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents endTime As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents Guna2HtmlLabel5 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel3 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel2 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel1 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel4 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2Button1 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbsubject As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents txtsection As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents txtgrade As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents txtTeacher As Guna.UI2.WinForms.Guna2TextBox
    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents Guna2HtmlLabel6 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents Guna2HtmlLabel7 As Guna.UI2.WinForms.Guna2HtmlLabel
    Friend WithEvents txtacademic As Guna.UI2.WinForms.Guna2TextBox
End Class
