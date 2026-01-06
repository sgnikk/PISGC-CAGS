<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SubjectGradingPage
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.dgvelemsubjectlist = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.cmbacademic = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.dgvpreskol = New Guna.UI2.WinForms.Guna2DataGridView()
        CType(Me.dgvelemsubjectlist, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvpreskol, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgvelemsubjectlist
        '
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.White
        Me.dgvelemsubjectlist.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvelemsubjectlist.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvelemsubjectlist.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvelemsubjectlist.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvelemsubjectlist.ColumnHeadersHeight = 35
        Me.dgvelemsubjectlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvelemsubjectlist.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvelemsubjectlist.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvelemsubjectlist.Location = New System.Drawing.Point(13, 63)
        Me.dgvelemsubjectlist.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvelemsubjectlist.Name = "dgvelemsubjectlist"
        Me.dgvelemsubjectlist.ReadOnly = True
        Me.dgvelemsubjectlist.RowHeadersVisible = False
        Me.dgvelemsubjectlist.RowHeadersWidth = 51
        Me.dgvelemsubjectlist.Size = New System.Drawing.Size(1339, 486)
        Me.dgvelemsubjectlist.TabIndex = 7
        Me.dgvelemsubjectlist.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvelemsubjectlist.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgvelemsubjectlist.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgvelemsubjectlist.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgvelemsubjectlist.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgvelemsubjectlist.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvelemsubjectlist.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvelemsubjectlist.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvelemsubjectlist.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvelemsubjectlist.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvelemsubjectlist.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgvelemsubjectlist.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgvelemsubjectlist.ThemeStyle.HeaderStyle.Height = 35
        Me.dgvelemsubjectlist.ThemeStyle.ReadOnly = True
        Me.dgvelemsubjectlist.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvelemsubjectlist.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvelemsubjectlist.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvelemsubjectlist.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.dgvelemsubjectlist.ThemeStyle.RowsStyle.Height = 22
        Me.dgvelemsubjectlist.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvelemsubjectlist.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        '
        'cmbacademic
        '
        Me.cmbacademic.BackColor = System.Drawing.Color.Transparent
        Me.cmbacademic.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.cmbacademic.BorderRadius = 5
        Me.cmbacademic.DisplayMember = "academic"
        Me.cmbacademic.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbacademic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbacademic.FocusedColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbacademic.FocusedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(94, Byte), Integer), CType(CType(148, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.cmbacademic.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbacademic.ForeColor = System.Drawing.Color.Black
        Me.cmbacademic.ItemHeight = 30
        Me.cmbacademic.Location = New System.Drawing.Point(13, 11)
        Me.cmbacademic.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbacademic.Name = "cmbacademic"
        Me.cmbacademic.Size = New System.Drawing.Size(254, 36)
        Me.cmbacademic.TabIndex = 141
        Me.cmbacademic.ValueMember = "academicID"
        '
        'dgvpreskol
        '
        Me.dgvpreskol.AllowUserToAddRows = False
        Me.dgvpreskol.AllowUserToDeleteRows = False
        Me.dgvpreskol.AllowUserToResizeColumns = False
        Me.dgvpreskol.AllowUserToResizeRows = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.White
        Me.dgvpreskol.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvpreskol.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvpreskol.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer))
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Segoe UI Semibold", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.Black
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvpreskol.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.dgvpreskol.ColumnHeadersHeight = 35
        Me.dgvpreskol.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(233, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvpreskol.DefaultCellStyle = DataGridViewCellStyle6
        Me.dgvpreskol.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvpreskol.Location = New System.Drawing.Point(13, 63)
        Me.dgvpreskol.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvpreskol.Name = "dgvpreskol"
        Me.dgvpreskol.ReadOnly = True
        Me.dgvpreskol.RowHeadersVisible = False
        Me.dgvpreskol.RowHeadersWidth = 51
        Me.dgvpreskol.Size = New System.Drawing.Size(1339, 486)
        Me.dgvpreskol.TabIndex = 142
        Me.dgvpreskol.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvpreskol.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgvpreskol.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgvpreskol.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgvpreskol.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgvpreskol.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvpreskol.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvpreskol.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvpreskol.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvpreskol.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvpreskol.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgvpreskol.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgvpreskol.ThemeStyle.HeaderStyle.Height = 35
        Me.dgvpreskol.ThemeStyle.ReadOnly = True
        Me.dgvpreskol.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White
        Me.dgvpreskol.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvpreskol.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvpreskol.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        Me.dgvpreskol.ThemeStyle.RowsStyle.Height = 22
        Me.dgvpreskol.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvpreskol.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(71, Byte), Integer), CType(CType(69, Byte), Integer), CType(CType(94, Byte), Integer))
        '
        'SubjectGradingPage
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1365, 562)
        Me.Controls.Add(Me.dgvpreskol)
        Me.Controls.Add(Me.cmbacademic)
        Me.Controls.Add(Me.dgvelemsubjectlist)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "SubjectGradingPage"
        Me.Text = "SubjectGradingPage"
        CType(Me.dgvelemsubjectlist, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvpreskol, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents dgvelemsubjectlist As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents cmbacademic As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents dgvpreskol As Guna.UI2.WinForms.Guna2DataGridView
End Class
