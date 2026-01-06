<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class stdattendancepanel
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
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dgvsections = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.cmboxacademic = New Guna.UI2.WinForms.Guna2ComboBox()
        CType(Me.dgvsections, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvsections
        '
        Me.dgvsections.AllowUserToAddRows = False
        Me.dgvsections.AllowUserToDeleteRows = False
        Me.dgvsections.AllowUserToResizeColumns = False
        Me.dgvsections.AllowUserToResizeRows = False
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.White
        Me.dgvsections.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle7
        Me.dgvsections.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvsections.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvsections.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle8
        Me.dgvsections.ColumnHeadersHeight = 35
        Me.dgvsections.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        DataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvsections.DefaultCellStyle = DataGridViewCellStyle9
        Me.dgvsections.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvsections.Location = New System.Drawing.Point(13, 74)
        Me.dgvsections.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvsections.Name = "dgvsections"
        Me.dgvsections.ReadOnly = True
        Me.dgvsections.RowHeadersVisible = False
        Me.dgvsections.RowHeadersWidth = 51
        Me.dgvsections.Size = New System.Drawing.Size(1355, 523)
        Me.dgvsections.TabIndex = 4
        Me.dgvsections.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvsections.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgvsections.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgvsections.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgvsections.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgvsections.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvsections.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvsections.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvsections.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvsections.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvsections.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgvsections.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgvsections.ThemeStyle.HeaderStyle.Height = 35
        Me.dgvsections.ThemeStyle.ReadOnly = True
        Me.dgvsections.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvsections.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvsections.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvsections.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.dgvsections.ThemeStyle.RowsStyle.Height = 22
        Me.dgvsections.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvsections.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        '
        'cmboxacademic
        '
        Me.cmboxacademic.BackColor = System.Drawing.Color.Transparent
        Me.cmboxacademic.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.cmboxacademic.BorderRadius = 5
        Me.cmboxacademic.DisplayMember = "academic"
        Me.cmboxacademic.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmboxacademic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmboxacademic.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmboxacademic.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmboxacademic.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmboxacademic.ForeColor = System.Drawing.Color.Black
        Me.cmboxacademic.ItemHeight = 30
        Me.cmboxacademic.Location = New System.Drawing.Point(12, 11)
        Me.cmboxacademic.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmboxacademic.Name = "cmboxacademic"
        Me.cmboxacademic.Size = New System.Drawing.Size(240, 36)
        Me.cmboxacademic.TabIndex = 84
        Me.cmboxacademic.ValueMember = "academicID"
        '
        'stdattendancepanel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1387, 610)
        Me.Controls.Add(Me.cmboxacademic)
        Me.Controls.Add(Me.dgvsections)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "stdattendancepanel"
        Me.Text = "stdattendancepanel"
        CType(Me.dgvsections, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dgvsections As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents cmboxacademic As Guna.UI2.WinForms.Guna2ComboBox
End Class
