<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class quarterform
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Guna2Button1 = New Guna.UI2.WinForms.Guna2Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.checkboxisActive = New Guna.UI2.WinForms.Guna2CheckBox()
        Me.btnSave = New Guna.UI2.WinForms.Guna2Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.btnUpdate = New Guna.UI2.WinForms.Guna2Button()
        Me.Guna2Panel1 = New Guna.UI2.WinForms.Guna2Panel()
        Me.Guna2Panel2 = New Guna.UI2.WinForms.Guna2Panel()
        Me.QuarterChecked3 = New Guna.UI2.WinForms.Guna2RadioButton()
        Me.QuarterChecked4 = New Guna.UI2.WinForms.Guna2RadioButton()
        Me.QuarterChecked2 = New Guna.UI2.WinForms.Guna2RadioButton()
        Me.QuarterChecked1 = New Guna.UI2.WinForms.Guna2RadioButton()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Guna2Panel1.SuspendLayout()
        Me.Guna2Panel2.SuspendLayout()
        Me.SuspendLayout()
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
        Me.Panel1.Size = New System.Drawing.Size(453, 39)
        Me.Panel1.TabIndex = 2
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
        Me.Guna2Button1.Location = New System.Drawing.Point(368, 1)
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
        'checkboxisActive
        '
        Me.checkboxisActive.AutoSize = True
        Me.checkboxisActive.CheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.checkboxisActive.CheckedState.BorderRadius = 0
        Me.checkboxisActive.CheckedState.BorderThickness = 0
        Me.checkboxisActive.CheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.checkboxisActive.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.checkboxisActive.ForeColor = System.Drawing.Color.FromArgb(CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer), CType(CType(32, Byte), Integer))
        Me.checkboxisActive.Location = New System.Drawing.Point(36, 69)
        Me.checkboxisActive.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.checkboxisActive.Name = "checkboxisActive"
        Me.checkboxisActive.Size = New System.Drawing.Size(193, 27)
        Me.checkboxisActive.TabIndex = 56
        Me.checkboxisActive.Text = "Set as Active Quarter"
        Me.checkboxisActive.UncheckedState.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.checkboxisActive.UncheckedState.BorderRadius = 2
        Me.checkboxisActive.UncheckedState.BorderThickness = 1
        Me.checkboxisActive.UncheckedState.FillColor = System.Drawing.Color.LightGray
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
        Me.btnSave.Location = New System.Drawing.Point(36, 274)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(4)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(372, 42)
        Me.btnSave.TabIndex = 73
        Me.btnSave.Text = "Save"
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.btnUpdate)
        Me.Panel2.Controls.Add(Me.checkboxisActive)
        Me.Panel2.Controls.Add(Me.Guna2Panel1)
        Me.Panel2.Controls.Add(Me.btnSave)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(4)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(453, 335)
        Me.Panel2.TabIndex = 74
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
        Me.btnUpdate.Location = New System.Drawing.Point(36, 274)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(4)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(372, 42)
        Me.btnUpdate.TabIndex = 75
        Me.btnUpdate.Text = "Update"
        '
        'Guna2Panel1
        '
        Me.Guna2Panel1.Controls.Add(Me.Guna2Panel2)
        Me.Guna2Panel1.Location = New System.Drawing.Point(36, 103)
        Me.Guna2Panel1.Margin = New System.Windows.Forms.Padding(4)
        Me.Guna2Panel1.Name = "Guna2Panel1"
        Me.Guna2Panel1.ShadowDecoration.Depth = 35
        Me.Guna2Panel1.ShadowDecoration.Enabled = True
        Me.Guna2Panel1.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(0, 0, 0, 5)
        Me.Guna2Panel1.Size = New System.Drawing.Size(372, 150)
        Me.Guna2Panel1.TabIndex = 74
        '
        'Guna2Panel2
        '
        Me.Guna2Panel2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2Panel2.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.Guna2Panel2.BorderRadius = 10
        Me.Guna2Panel2.BorderThickness = 1
        Me.Guna2Panel2.Controls.Add(Me.QuarterChecked3)
        Me.Guna2Panel2.Controls.Add(Me.QuarterChecked4)
        Me.Guna2Panel2.Controls.Add(Me.QuarterChecked2)
        Me.Guna2Panel2.Controls.Add(Me.QuarterChecked1)
        Me.Guna2Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Guna2Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Guna2Panel2.Margin = New System.Windows.Forms.Padding(4)
        Me.Guna2Panel2.Name = "Guna2Panel2"
        Me.Guna2Panel2.ShadowDecoration.BorderRadius = 10
        Me.Guna2Panel2.ShadowDecoration.Color = System.Drawing.Color.White
        Me.Guna2Panel2.ShadowDecoration.Depth = 90
        Me.Guna2Panel2.ShadowDecoration.Enabled = True
        Me.Guna2Panel2.ShadowDecoration.Shadow = New System.Windows.Forms.Padding(5, 5, 15, 15)
        Me.Guna2Panel2.Size = New System.Drawing.Size(372, 150)
        Me.Guna2Panel2.TabIndex = 62
        '
        'QuarterChecked3
        '
        Me.QuarterChecked3.AutoSize = True
        Me.QuarterChecked3.CheckedState.BorderColor = System.Drawing.Color.Black
        Me.QuarterChecked3.CheckedState.BorderThickness = 0
        Me.QuarterChecked3.CheckedState.FillColor = System.Drawing.Color.Black
        Me.QuarterChecked3.CheckedState.InnerColor = System.Drawing.Color.White
        Me.QuarterChecked3.CheckedState.InnerOffset = -2
        Me.QuarterChecked3.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuarterChecked3.Location = New System.Drawing.Point(212, 38)
        Me.QuarterChecked3.Margin = New System.Windows.Forms.Padding(4)
        Me.QuarterChecked3.Name = "QuarterChecked3"
        Me.QuarterChecked3.Size = New System.Drawing.Size(110, 24)
        Me.QuarterChecked3.TabIndex = 59
        Me.QuarterChecked3.Text = "3rd Quarter"
        Me.QuarterChecked3.UncheckedState.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.QuarterChecked3.UncheckedState.BorderThickness = 2
        Me.QuarterChecked3.UncheckedState.FillColor = System.Drawing.Color.Transparent
        Me.QuarterChecked3.UncheckedState.InnerColor = System.Drawing.Color.Transparent
        '
        'QuarterChecked4
        '
        Me.QuarterChecked4.AutoSize = True
        Me.QuarterChecked4.CheckedState.BorderColor = System.Drawing.Color.Black
        Me.QuarterChecked4.CheckedState.BorderThickness = 0
        Me.QuarterChecked4.CheckedState.FillColor = System.Drawing.Color.Black
        Me.QuarterChecked4.CheckedState.InnerColor = System.Drawing.Color.White
        Me.QuarterChecked4.CheckedState.InnerOffset = -2
        Me.QuarterChecked4.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuarterChecked4.Location = New System.Drawing.Point(212, 92)
        Me.QuarterChecked4.Margin = New System.Windows.Forms.Padding(4)
        Me.QuarterChecked4.Name = "QuarterChecked4"
        Me.QuarterChecked4.Size = New System.Drawing.Size(110, 24)
        Me.QuarterChecked4.TabIndex = 60
        Me.QuarterChecked4.Text = "4th Quarter"
        Me.QuarterChecked4.UncheckedState.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.QuarterChecked4.UncheckedState.BorderThickness = 2
        Me.QuarterChecked4.UncheckedState.FillColor = System.Drawing.Color.Transparent
        Me.QuarterChecked4.UncheckedState.InnerColor = System.Drawing.Color.Transparent
        '
        'QuarterChecked2
        '
        Me.QuarterChecked2.AutoSize = True
        Me.QuarterChecked2.CheckedState.BorderColor = System.Drawing.Color.Black
        Me.QuarterChecked2.CheckedState.BorderThickness = 0
        Me.QuarterChecked2.CheckedState.FillColor = System.Drawing.Color.Black
        Me.QuarterChecked2.CheckedState.InnerColor = System.Drawing.Color.White
        Me.QuarterChecked2.CheckedState.InnerOffset = -2
        Me.QuarterChecked2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuarterChecked2.Location = New System.Drawing.Point(36, 92)
        Me.QuarterChecked2.Margin = New System.Windows.Forms.Padding(4)
        Me.QuarterChecked2.Name = "QuarterChecked2"
        Me.QuarterChecked2.Size = New System.Drawing.Size(113, 24)
        Me.QuarterChecked2.TabIndex = 58
        Me.QuarterChecked2.Text = "2nd Quarter"
        Me.QuarterChecked2.UncheckedState.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.QuarterChecked2.UncheckedState.BorderThickness = 2
        Me.QuarterChecked2.UncheckedState.FillColor = System.Drawing.Color.Transparent
        Me.QuarterChecked2.UncheckedState.InnerColor = System.Drawing.Color.Transparent
        '
        'QuarterChecked1
        '
        Me.QuarterChecked1.AutoSize = True
        Me.QuarterChecked1.CheckedState.BorderColor = System.Drawing.Color.Black
        Me.QuarterChecked1.CheckedState.BorderThickness = 0
        Me.QuarterChecked1.CheckedState.FillColor = System.Drawing.Color.Black
        Me.QuarterChecked1.CheckedState.InnerColor = System.Drawing.Color.White
        Me.QuarterChecked1.CheckedState.InnerOffset = -2
        Me.QuarterChecked1.Font = New System.Drawing.Font("Segoe UI Semibold", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.QuarterChecked1.Location = New System.Drawing.Point(36, 38)
        Me.QuarterChecked1.Margin = New System.Windows.Forms.Padding(4)
        Me.QuarterChecked1.Name = "QuarterChecked1"
        Me.QuarterChecked1.Size = New System.Drawing.Size(104, 24)
        Me.QuarterChecked1.TabIndex = 57
        Me.QuarterChecked1.Text = "1st Quarter"
        Me.QuarterChecked1.UncheckedState.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.QuarterChecked1.UncheckedState.BorderThickness = 2
        Me.QuarterChecked1.UncheckedState.FillColor = System.Drawing.Color.Transparent
        Me.QuarterChecked1.UncheckedState.InnerColor = System.Drawing.Color.Transparent
        '
        'quarterform
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(453, 335)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "quarterform"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "quarterform"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Guna2Panel1.ResumeLayout(False)
        Me.Guna2Panel2.ResumeLayout(False)
        Me.Guna2Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Guna2Button1 As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Label1 As Label
    Friend WithEvents checkboxisActive As Guna.UI2.WinForms.Guna2CheckBox
    Friend WithEvents btnSave As Guna.UI2.WinForms.Guna2Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Guna2Panel1 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents Guna2Panel2 As Guna.UI2.WinForms.Guna2Panel
    Friend WithEvents QuarterChecked3 As Guna.UI2.WinForms.Guna2RadioButton
    Friend WithEvents QuarterChecked4 As Guna.UI2.WinForms.Guna2RadioButton
    Friend WithEvents QuarterChecked2 As Guna.UI2.WinForms.Guna2RadioButton
    Friend WithEvents QuarterChecked1 As Guna.UI2.WinForms.Guna2RadioButton
    Friend WithEvents btnUpdate As Guna.UI2.WinForms.Guna2Button
End Class
