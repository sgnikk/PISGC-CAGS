<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class teacherdashoard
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
        Me.components = New System.ComponentModel.Container()
        Me.MainPanel = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlMenu = New System.Windows.Forms.Panel()
        Me.Guna2Button10 = New Guna.UI2.WinForms.Guna2Button()
        Me.btntools = New Guna.UI2.WinForms.Guna2Button()
        Me.btnassessment = New Guna.UI2.WinForms.Guna2Button()
        Me.btnstdgrade = New Guna.UI2.WinForms.Guna2Button()
        Me.btnstdAttendance = New Guna.UI2.WinForms.Guna2Button()
        Me.btnstdList = New Guna.UI2.WinForms.Guna2Button()
        Me.btnSchedule = New Guna.UI2.WinForms.Guna2Button()
        Me.btnToggle = New Guna.UI2.WinForms.Guna2Button()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2CirclePictureBox1 = New Guna.UI2.WinForms.Guna2CirclePictureBox()
        Me.Guna2ShadowForm1 = New Guna.UI2.WinForms.Guna2ShadowForm(Me.components)
        Me.Guna2HtmlToolTip1 = New Guna.UI2.WinForms.Guna2HtmlToolTip()
        Me.Guna2HtmlToolTip2 = New Guna.UI2.WinForms.Guna2HtmlToolTip()
        Me.pnlMenu.SuspendLayout()
        Me.Guna2Panel1.SuspendLayout()
        CType(Me.Guna2CirclePictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MainPanel
        '
        Me.MainPanel.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.MainPanel.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.MainPanel.Location = New System.Drawing.Point(266, 37)
        Me.MainPanel.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.Size = New System.Drawing.Size(841, 618)
        Me.MainPanel.TabIndex = 6
        '
        'pnlMenu
        '
        Me.pnlMenu.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.pnlMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlMenu.Controls.Add(Me.Guna2Button10)
        Me.pnlMenu.Controls.Add(Me.btntools)
        Me.pnlMenu.Controls.Add(Me.btnassessment)
        Me.pnlMenu.Controls.Add(Me.btnstdgrade)
        Me.pnlMenu.Controls.Add(Me.btnstdAttendance)
        Me.pnlMenu.Controls.Add(Me.btnstdList)
        Me.pnlMenu.Controls.Add(Me.btnSchedule)
        Me.pnlMenu.Controls.Add(Me.btnToggle)
        Me.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlMenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.749999!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlMenu.ForeColor = System.Drawing.Color.Coral
        Me.pnlMenu.Location = New System.Drawing.Point(0, 37)
        Me.pnlMenu.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.pnlMenu.Name = "pnlMenu"
        Me.pnlMenu.Size = New System.Drawing.Size(266, 618)
        Me.pnlMenu.TabIndex = 5
        '
        'Guna2Button10
        '
        Me.Guna2Button10.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Guna2Button10.BorderRadius = 10
        Me.Guna2Button10.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom
        Me.Guna2Button10.CheckedState.Image = Global.PISGC_CAGS.My.Resources.Resources.setting
        Me.Guna2Button10.CustomImages.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2Button10.CustomizableEdges.BottomLeft = False
        Me.Guna2Button10.CustomizableEdges.TopLeft = False
        Me.Guna2Button10.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button10.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.Guna2Button10.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.Guna2Button10.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.Guna2Button10.FillColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.Guna2Button10.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2Button10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.Guna2Button10.Image = Global.PISGC_CAGS.My.Resources.Resources.power1
        Me.Guna2Button10.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2Button10.ImageOffset = New System.Drawing.Point(1, 0)
        Me.Guna2Button10.ImageSize = New System.Drawing.Size(24, 24)
        Me.Guna2Button10.Location = New System.Drawing.Point(0, 558)
        Me.Guna2Button10.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2Button10.Name = "Guna2Button10"
        Me.Guna2Button10.Size = New System.Drawing.Size(257, 46)
        Me.Guna2Button10.TabIndex = 12
        Me.Guna2Button10.Text = "Log Out"
        Me.Guna2Button10.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.Guna2Button10.TextOffset = New System.Drawing.Point(1, 0)
        '
        'btntools
        '
        Me.btntools.BorderRadius = 10
        Me.btntools.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom
        Me.btntools.CustomizableEdges.BottomLeft = False
        Me.btntools.CustomizableEdges.TopLeft = False
        Me.btntools.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btntools.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btntools.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btntools.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btntools.FillColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btntools.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btntools.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.btntools.Image = Global.PISGC_CAGS.My.Resources.Resources.support
        Me.btntools.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btntools.ImageOffset = New System.Drawing.Point(3, 0)
        Me.btntools.Location = New System.Drawing.Point(0, 277)
        Me.btntools.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btntools.Name = "btntools"
        Me.btntools.Size = New System.Drawing.Size(257, 46)
        Me.btntools.TabIndex = 7
        Me.btntools.Text = "Tools"
        Me.btntools.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btntools.TextOffset = New System.Drawing.Point(5, 0)
        '
        'btnassessment
        '
        Me.btnassessment.BorderRadius = 10
        Me.btnassessment.CustomizableEdges.BottomLeft = False
        Me.btnassessment.CustomizableEdges.TopLeft = False
        Me.btnassessment.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnassessment.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnassessment.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnassessment.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnassessment.FillColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnassessment.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnassessment.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.btnassessment.Image = Global.PISGC_CAGS.My.Resources.Resources.bar_chart
        Me.btnassessment.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnassessment.ImageOffset = New System.Drawing.Point(0, -1)
        Me.btnassessment.ImageSize = New System.Drawing.Size(24, 24)
        Me.btnassessment.Location = New System.Drawing.Point(0, 231)
        Me.btnassessment.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnassessment.Name = "btnassessment"
        Me.btnassessment.Size = New System.Drawing.Size(257, 46)
        Me.btnassessment.TabIndex = 6
        Me.btnassessment.Text = "Assessement"
        Me.btnassessment.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnassessment.TextOffset = New System.Drawing.Point(0, 1)
        '
        'btnstdgrade
        '
        Me.btnstdgrade.BorderRadius = 10
        Me.btnstdgrade.CustomizableEdges.BottomLeft = False
        Me.btnstdgrade.CustomizableEdges.TopLeft = False
        Me.btnstdgrade.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnstdgrade.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnstdgrade.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnstdgrade.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnstdgrade.FillColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnstdgrade.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnstdgrade.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.btnstdgrade.Image = Global.PISGC_CAGS.My.Resources.Resources.stdgrade
        Me.btnstdgrade.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnstdgrade.ImageSize = New System.Drawing.Size(26, 25)
        Me.btnstdgrade.Location = New System.Drawing.Point(0, 185)
        Me.btnstdgrade.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnstdgrade.Name = "btnstdgrade"
        Me.btnstdgrade.Size = New System.Drawing.Size(257, 46)
        Me.btnstdgrade.TabIndex = 5
        Me.btnstdgrade.Text = "Student Grade"
        Me.btnstdgrade.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnstdgrade.TextOffset = New System.Drawing.Point(-1, 1)
        '
        'btnstdAttendance
        '
        Me.btnstdAttendance.BorderRadius = 10
        Me.btnstdAttendance.CustomizableEdges.BottomLeft = False
        Me.btnstdAttendance.CustomizableEdges.TopLeft = False
        Me.btnstdAttendance.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnstdAttendance.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnstdAttendance.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnstdAttendance.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnstdAttendance.FillColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnstdAttendance.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnstdAttendance.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.btnstdAttendance.Image = Global.PISGC_CAGS.My.Resources.Resources.attendance
        Me.btnstdAttendance.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnstdAttendance.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnstdAttendance.Location = New System.Drawing.Point(0, 139)
        Me.btnstdAttendance.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnstdAttendance.Name = "btnstdAttendance"
        Me.btnstdAttendance.Size = New System.Drawing.Size(257, 46)
        Me.btnstdAttendance.TabIndex = 4
        Me.btnstdAttendance.Text = "Student Attendance"
        Me.btnstdAttendance.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        '
        'btnstdList
        '
        Me.btnstdList.BorderRadius = 10
        Me.btnstdList.CustomizableEdges.BottomLeft = False
        Me.btnstdList.CustomizableEdges.TopLeft = False
        Me.btnstdList.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnstdList.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnstdList.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnstdList.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnstdList.FillColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnstdList.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnstdList.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.btnstdList.Image = Global.PISGC_CAGS.My.Resources.Resources.group
        Me.btnstdList.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnstdList.ImageOffset = New System.Drawing.Point(0, -1)
        Me.btnstdList.ImageSize = New System.Drawing.Size(24, 24)
        Me.btnstdList.Location = New System.Drawing.Point(0, 93)
        Me.btnstdList.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnstdList.Name = "btnstdList"
        Me.btnstdList.Size = New System.Drawing.Size(257, 46)
        Me.btnstdList.TabIndex = 3
        Me.btnstdList.Text = "Advisory Class"
        Me.btnstdList.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnstdList.TextOffset = New System.Drawing.Point(1, 0)
        '
        'btnSchedule
        '
        Me.btnSchedule.BorderRadius = 10
        Me.btnSchedule.CustomizableEdges.BottomLeft = False
        Me.btnSchedule.CustomizableEdges.TopLeft = False
        Me.btnSchedule.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnSchedule.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnSchedule.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnSchedule.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnSchedule.FillColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnSchedule.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSchedule.ForeColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.btnSchedule.Image = Global.PISGC_CAGS.My.Resources.Resources.calendar__3_
        Me.btnSchedule.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnSchedule.ImageOffset = New System.Drawing.Point(1, -1)
        Me.btnSchedule.ImageSize = New System.Drawing.Size(22, 22)
        Me.btnSchedule.Location = New System.Drawing.Point(0, 47)
        Me.btnSchedule.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSchedule.Name = "btnSchedule"
        Me.btnSchedule.Size = New System.Drawing.Size(257, 46)
        Me.btnSchedule.TabIndex = 2
        Me.btnSchedule.Text = "Schedule"
        Me.btnSchedule.TextAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnSchedule.TextOffset = New System.Drawing.Point(3, 0)
        '
        'btnToggle
        '
        Me.btnToggle.BorderColor = System.Drawing.Color.Empty
        Me.btnToggle.BorderRadius = 10
        Me.btnToggle.CustomizableEdges.BottomLeft = False
        Me.btnToggle.CustomizableEdges.TopLeft = False
        Me.btnToggle.DisabledState.BorderColor = System.Drawing.Color.DarkGray
        Me.btnToggle.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray
        Me.btnToggle.DisabledState.FillColor = System.Drawing.Color.FromArgb(CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.btnToggle.DisabledState.ForeColor = System.Drawing.Color.FromArgb(CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer), CType(CType(141, Byte), Integer))
        Me.btnToggle.FillColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.btnToggle.Font = New System.Drawing.Font("Gadugi", 10.2!)
        Me.btnToggle.ForeColor = System.Drawing.Color.Black
        Me.btnToggle.HoverState.BorderColor = System.Drawing.Color.Black
        Me.btnToggle.Image = Global.PISGC_CAGS.My.Resources.Resources.menu2
        Me.btnToggle.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left
        Me.btnToggle.ImageOffset = New System.Drawing.Point(0, -1)
        Me.btnToggle.ImageSize = New System.Drawing.Size(24, 24)
        Me.btnToggle.Location = New System.Drawing.Point(0, 1)
        Me.btnToggle.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnToggle.Name = "btnToggle"
        Me.btnToggle.Size = New System.Drawing.Size(257, 46)
        Me.btnToggle.TabIndex = 0
        Me.btnToggle.TextOffset = New System.Drawing.Point(10, 0)
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(61, 11)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(336, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "POWELL INTEGRATED SCHOOL OF GLOBAL CITY"
        '
        'Guna2Panel1
        '
        Me.Guna2Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(16, Byte), Integer), CType(CType(16, Byte), Integer), CType(CType(16, Byte), Integer))
        Me.Guna2Panel1.Controls.Add(Me.Guna2CirclePictureBox1)
        Me.Guna2Panel1.Controls.Add(Me.Label1)
        Me.Guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Guna2Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Guna2Panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.Guna2Panel1.Name = "Guna2Panel1"
        Me.Guna2Panel1.Size = New System.Drawing.Size(1107, 37)
        Me.Guna2Panel1.TabIndex = 7
        '
        'Guna2CirclePictureBox1
        '
        Me.Guna2CirclePictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2CirclePictureBox1.Image = Global.PISGC_CAGS.My.Resources.Resources.image_removebg_preview_enhanced
        Me.Guna2CirclePictureBox1.ImageRotate = 0!
        Me.Guna2CirclePictureBox1.Location = New System.Drawing.Point(12, 4)
        Me.Guna2CirclePictureBox1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Guna2CirclePictureBox1.Name = "Guna2CirclePictureBox1"
        Me.Guna2CirclePictureBox1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.Guna2CirclePictureBox1.Size = New System.Drawing.Size(39, 31)
        Me.Guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Guna2CirclePictureBox1.TabIndex = 1
        Me.Guna2CirclePictureBox1.TabStop = False
        Me.Guna2CirclePictureBox1.UseTransparentBackground = True
        '
        'Guna2HtmlToolTip1
        '
        Me.Guna2HtmlToolTip1.AllowLinksHandling = True
        Me.Guna2HtmlToolTip1.MaximumSize = New System.Drawing.Size(0, 0)
        '
        'Guna2HtmlToolTip2
        '
        Me.Guna2HtmlToolTip2.AllowLinksHandling = True
        Me.Guna2HtmlToolTip2.MaximumSize = New System.Drawing.Size(0, 0)
        '
        'teacherdashoard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1107, 655)
        Me.Controls.Add(Me.MainPanel)
        Me.Controls.Add(Me.pnlMenu)
        Me.Controls.Add(Me.Guna2Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "teacherdashoard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "teacherdashoard"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlMenu.ResumeLayout(False)
        Me.Guna2Panel1.ResumeLayout(False)
        Me.Guna2Panel1.PerformLayout()
        CType(Me.Guna2CirclePictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents MainPanel As FlowLayoutPanel
    Friend WithEvents pnlMenu As Panel
    Friend WithEvents btntools As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnassessment As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnstdgrade As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnstdAttendance As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnstdList As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnSchedule As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents btnToggle As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Label1 As Label
    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2CirclePictureBox1 As Guna.UI2.WinForms.Guna2CirclePictureBox
    Friend WithEvents Guna2ShadowForm1 As Guna.UI2.WinForms.Guna2ShadowForm
    Friend WithEvents Guna2Button10 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Guna2HtmlToolTip1 As Guna.UI2.WinForms.Guna2HtmlToolTip
    Friend WithEvents Guna2HtmlToolTip2 As Guna.UI2.WinForms.Guna2HtmlToolTip
End Class
