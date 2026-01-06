<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class schedulepanel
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
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dgvschedulelist = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.cmboxacademic = New Guna.UI2.WinForms.Guna2ComboBox()
        CType(Me.dgvschedulelist, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvschedulelist
        '
        Me.dgvschedulelist.AllowUserToAddRows = False
        Me.dgvschedulelist.AllowUserToDeleteRows = False
        Me.dgvschedulelist.AllowUserToResizeColumns = False
        Me.dgvschedulelist.AllowUserToResizeRows = False
        DataGridViewCellStyle10.BackColor = System.Drawing.Color.White
        Me.dgvschedulelist.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle10
        Me.dgvschedulelist.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvschedulelist.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle11.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvschedulelist.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle11
        Me.dgvschedulelist.ColumnHeadersHeight = 35
        Me.dgvschedulelist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle12.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle12.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvschedulelist.DefaultCellStyle = DataGridViewCellStyle12
        Me.dgvschedulelist.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvschedulelist.Location = New System.Drawing.Point(13, 65)
        Me.dgvschedulelist.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvschedulelist.Name = "dgvschedulelist"
        Me.dgvschedulelist.ReadOnly = True
        Me.dgvschedulelist.RowHeadersVisible = False
        Me.dgvschedulelist.RowHeadersWidth = 51
        Me.dgvschedulelist.Size = New System.Drawing.Size(1339, 484)
        Me.dgvschedulelist.TabIndex = 4
        Me.dgvschedulelist.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvschedulelist.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgvschedulelist.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgvschedulelist.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgvschedulelist.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgvschedulelist.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvschedulelist.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvschedulelist.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvschedulelist.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvschedulelist.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvschedulelist.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgvschedulelist.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgvschedulelist.ThemeStyle.HeaderStyle.Height = 35
        Me.dgvschedulelist.ThemeStyle.ReadOnly = True
        Me.dgvschedulelist.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvschedulelist.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvschedulelist.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvschedulelist.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.dgvschedulelist.ThemeStyle.RowsStyle.Height = 22
        Me.dgvschedulelist.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvschedulelist.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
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
        Me.cmboxacademic.Location = New System.Drawing.Point(13, 11)
        Me.cmboxacademic.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmboxacademic.Name = "cmboxacademic"
        Me.cmboxacademic.Size = New System.Drawing.Size(240, 36)
        Me.cmboxacademic.TabIndex = 84
        Me.cmboxacademic.ValueMember = "academicID"
        '
        'schedulepanel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1365, 562)
        Me.Controls.Add(Me.cmboxacademic)
        Me.Controls.Add(Me.dgvschedulelist)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "schedulepanel"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "schedulepanel"
        CType(Me.dgvschedulelist, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dgvschedulelist As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents cmboxacademic As Guna.UI2.WinForms.Guna2ComboBox
End Class
