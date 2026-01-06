Imports MySql.Data.MySqlClient
Public Class teacherpanelstdlist

    Public ID As Integer = teacherdashoard.TeacherID
    Public syID As Integer = GetActiveSchoolYear()

    Private contextMenu As ContextMenuStrip

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles Guna2TextBox1.TextChanged
        NotAllowed(sender)
    End Sub

    Private Sub teacherpanelstdlist_Load(sender As Object, e As EventArgs) Handles Me.Load
        cmbGrade_SelectedIndexChanged(cmbGrade, EventArgs.Empty)
        ListOfStudents()
        LoadGradeLevels()
        btnFilter.PerformClick()
        Guna2TextBox1.MaxLength = 6

        Dim button As New DataGridViewButtonColumn()
        button.HeaderText = "Action"
        button.Name = "View Record"
        button.Text = "View Record"
        button.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        button.Width = 150
        button.UseColumnTextForButtonValue = True
        dgvstudent.Columns.Add(button)

        Guna2HtmlLabel3.Text = "Grade Level :"
        Guna2HtmlLabel1.Text = "Section :"
        Guna2HtmlLabel2.Text = "Academic Level :"

        contextMenu = New ContextMenuStrip()
        Dim dropItem As New ToolStripMenuItem("Drop")
        contextMenu.Items.AddRange(New ToolStripItem() {dropItem})
        dgvstudent.ContextMenuStrip = contextMenu

        AddHandler dropItem.Click, AddressOf DropRow

        Dim queryacademic As String = $"
        SELECT DISTINCT 
            a.academicID,
            a.academic AS 'Academic'
        FROM tblenrolled e
        LEFT JOIN tbl_gradelvl g ON e.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        LEFT JOIN tbl_sections sec ON e.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON sec.ID = t.ID
        WHERE sec.status = 'Active'
          AND t.ID = {ID}
          AND sy.schoolyrID = {syID}
        ORDER BY g.grade ASC"
        BindComboBox(cmboxacademic, queryacademic, "Academic", "academicID")
    End Sub

    Public Sub LoadGradeLevels()
        Dim sql As String = "
        SELECT DISTINCT 
            g.gradelvlID,
            g.grade AS Level
        FROM tblenrolled e
        LEFT JOIN tbl_gradelvl g ON e.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        LEFT JOIN tbl_sections sec ON e.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON sec.ID = t.ID
        WHERE sec.status = 'Active'
          AND t.ID = @EmployeeID
          AND sy.schoolyrID = @SchoolYearID 
          AND a.academicID = @AcademicID
        ORDER BY g.grade ASC"

        Try
            Using conn As New MySqlConnection(connectionstring)
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@EmployeeID", ID)
                    cmd.Parameters.AddWithValue("@SchoolYearID", syID)
                    cmd.Parameters.AddWithValue("@AcademicID", cmboxacademic.SelectedValue)
                    conn.Open()
                    Dim dt As New DataTable()
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using

                    cmbGrade.DataSource = dt
                    cmbGrade.DisplayMember = "Level"
                    cmbGrade.ValueMember = "gradelvlID"
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading grade levels: " & ex.Message)
        End Try
    End Sub


    Private Sub cmboxacademic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmboxacademic.SelectedIndexChanged
        LoadGradeLevels()
        ListOfStudents()
    End Sub

    Private Sub cmbGrade_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbGrade.SelectedIndexChanged
        Dim commandS As New MySqlCommand("
        SELECT DISTINCT 
            sec.sectionID,
            sec.section AS Section
        FROM tblenrolled e
        LEFT JOIN tbl_gradelvl g ON e.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        LEFT JOIN tbl_sections sec ON e.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON sec.ID = t.ID
        WHERE sec.status = 'Active'
          AND t.ID = @ID
          AND sy.schoolyrID = @syID
          AND g.gradelvlID = @gradelvlID
        ORDER BY sec.section ASC", connection)

        commandS.Parameters.AddWithValue("@ID", ID)
        commandS.Parameters.AddWithValue("@syID", syID)
        commandS.Parameters.AddWithValue("@gradelvlID", cmbGrade.SelectedValue)

        Dim adapter As New MySqlDataAdapter(commandS)
        Dim dt As New DataTable

        adapter.Fill(dt)
        cmbSection.DataSource = dt
        cmbSection.DisplayMember = "Section"
        cmbSection.ValueMember = "sectionID"
        ListOfStudents()

    End Sub

    Public Sub ListOfStudents()
        Dim selectedGradeLevelID As Integer = If(Integer.TryParse(cmbGrade.SelectedValue?.ToString(), selectedGradeLevelID), selectedGradeLevelID, 0)
        Dim selectedSectionID As Integer = If(Integer.TryParse(cmbSection.SelectedValue?.ToString(), selectedSectionID), selectedSectionID, 0)


        Dim enrolledquery As String = $"
        SELECT 
            e.enrolledID,
            s.studentID,
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', s.middlename, ' ', s.lastname) AS 'Student Name',
            g.grade AS 'Grade',
            g.gradelvlID AS 'lvlID',
            sec.section AS 'Section',
            CONCAT(
                CASE 
                    WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                    WHEN t.gender = 'Female' THEN CONCAT('Mrs. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                    ELSE CONCAT(t.firstname, ' ', t.middlename, ' ', t.lastname)
                END
            ) AS 'Adviser',
            sched.scheduleID,
            sec.sectionID,
            sy.schoolyrID,
            t.ID,
            a.academic AS 'Academic'
        FROM tblenrolled e
        LEFT JOIN tbl_students s ON e.studentID = s.studentID
        LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        LEFT JOIN tbl_sections sec ON e.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON sec.ID = t.ID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        WHERE t.ID = {ID} 
        AND sy.schoolyrID = {syID} 
        AND g.gradelvlID = {selectedGradeLevelID}
        AND sec.sectionID = {selectedSectionID}
        AND e.status IN ('Assigned', 'DROP REQUEST')
        GROUP BY s.studentID
        ORDER BY s.studentNumber, g.grade ASC"

        Dim hiddenColumns As String() = {"enrolledID", "studentID", "scheduleID", "sectionID", "schoolyrID", "lvlID", "ID", "Academic"}
        PopulateDataGridView(enrolledquery, connection, dgvstudent, hiddenColumns)
    End Sub

    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        Dim selectedGradeLevelID As Integer = If(Integer.TryParse(cmbGrade.SelectedValue?.ToString(), selectedGradeLevelID), selectedGradeLevelID, 0)
        Dim selectedSectionID As Integer = If(Integer.TryParse(cmbSection.SelectedValue?.ToString(), selectedSectionID), selectedSectionID, 0)

        Dim searchText As String = Guna2TextBox1.Text.Replace("'", "''").Trim()
        Dim filterID As Integer = ID

        Dim enrolledquery As String = $"
        SELECT 
            e.enrolledID,
            s.studentID,
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', IFNULL(s.middlename, ''), ' ', s.lastname) AS 'Student Name',
            g.grade AS 'Grade',
            g.gradelvlID AS 'lvlID',
            sec.section AS 'Section',
            CONCAT(
                CASE 
                    WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', IFNULL(t.middlename, ''), ' ', t.lastname)
                    WHEN t.gender = 'Female' THEN CONCAT('Mrs. ', t.firstname, ' ', IFNULL(t.middlename, ''), ' ', t.lastname)
                    ELSE CONCAT(t.firstname, ' ', IFNULL(t.middlename, ''), ' ', t.lastname)
                END
            ) AS 'Adviser',
            sched.scheduleID,
            sec.sectionID,
            sy.schoolyrID,
            t.ID,
            a.academic AS 'Academic'
        FROM tblenrolled e
        LEFT JOIN tbl_students s ON e.studentID = s.studentID
        LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        LEFT JOIN tbl_sections sec ON e.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON sec.ID = t.ID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        WHERE sy.schoolyrID = {syID} 
        AND g.gradelvlID = {selectedGradeLevelID}
        AND sec.sectionID = {selectedSectionID}
        AND e.status IN ('Assigned', 'DROP REQUEST') AND t.ID = {filterID} AND (
            CONCAT(s.firstname, ' ', IFNULL(s.middlename, ''), ' ', s.lastname) LIKE '%{searchText}%'
            OR s.studentNumber LIKE '%{searchText}%'
            OR CONCAT(t.firstname, ' ', t.lastname) LIKE '%{searchText}%'
            OR t.firstname LIKE '%{searchText}%'
            OR t.lastname LIKE '%{searchText}%'
        )
        GROUP BY s.studentID
        ORDER BY s.studentNumber, g.grade ASC;"

        Dim hiddenColumns As String() = {"enrolledID", "studentID", "scheduleID", "sectionID", "schoolyrID", "lvlID", "ID", "Academic"}
        PopulateDataGridView(enrolledquery, connection, dgvstudent, hiddenColumns)
    End Sub

    Private Sub dgvstudent_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvstudent.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvstudent.Rows.Count Then Exit Sub

        Dim selectedRow As DataGridViewRow = dgvstudent.Rows(e.RowIndex)
        Dim studentID As Integer = If(IsDBNull(selectedRow.Cells("studentID").Value), 0, CInt(selectedRow.Cells("studentID").Value))
        Dim columnName As String = dgvstudent.Columns(e.ColumnIndex).Name
        If studentID > 0 Then
            If columnName = "View Record" Then
                Dim lvlID As Integer = If(IsDBNull(selectedRow.Cells("lvlID").Value), 0, CInt(selectedRow.Cells("lvlID").Value))
                Dim StudentName As String = If(IsDBNull(selectedRow.Cells("Student Name").Value), String.Empty, selectedRow.Cells("Student Name").Value.ToString())
                Dim StudentNumber As String = If(IsDBNull(selectedRow.Cells("Student Number").Value), String.Empty, selectedRow.Cells("Student Number").Value.ToString())
                Dim Section As String = If(IsDBNull(selectedRow.Cells("Section").Value), String.Empty, selectedRow.Cells("Section").Value.ToString())
                Dim Grade As String = If(IsDBNull(selectedRow.Cells("Grade").Value), String.Empty, selectedRow.Cells("Grade").Value.ToString())
                Dim Academic As String = If(IsDBNull(selectedRow.Cells("Academic").Value), String.Empty, selectedRow.Cells("Academic").Value.ToString())

                If Academic.Trim().Length > 0 AndAlso Academic.Trim().ToLower().StartsWith("e") Then
                    advisorysummary.studentID = studentID
                    advisorysummary.lvlID = lvlID
                    advisorysummary.lblName.Text = StudentName
                    advisorysummary.lbllevel.Text = Grade
                    advisorysummary.lblSection.Text = Section
                    advisorysummary.Guna2HtmlLabel2.Text = StudentNumber
                    advisorysummary.Show()
                Else
                    advisorypreschoolsumarry.studentID = studentID
                    advisorypreschoolsumarry.lvlID = lvlID
                    advisorypreschoolsumarry.lblName.Text = StudentName
                    advisorypreschoolsumarry.lbllevel.Text = Grade
                    advisorypreschoolsumarry.lblSection.Text = Section
                    advisorypreschoolsumarry.Guna2HtmlLabel2.Text = StudentNumber
                    advisorypreschoolsumarry.Show()
                End If
            End If
        End If
    End Sub

    Private Sub dgvstudent_MouseDown(sender As Object, e As MouseEventArgs) Handles dgvstudent.MouseDown
        If e.Button = MouseButtons.Right Then
            Dim hit As DataGridView.HitTestInfo = dgvstudent.HitTest(e.X, e.Y)
            If hit.RowIndex >= 0 Then
                dgvstudent.ClearSelection()
                dgvstudent.Rows(hit.RowIndex).Selected = True
                contextMenu.Show(dgvstudent, e.Location)
            End If
        End If
    End Sub

    Private Sub DropRow(sender As Object, e As EventArgs)
        If dgvstudent.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = dgvstudent.SelectedRows(0)
            Dim studentID As Integer = CInt(selectedRow.Cells("studentID").Value)

            If MessageBox.Show("Are you sure you want to request a drop for this student?",
                           "Confirm Drop Request",
                           MessageBoxButtons.YesNo,
                           MessageBoxIcon.Warning) = DialogResult.Yes Then

                Dim query As String = "
                UPDATE tblenrolled SET status = 'DROP REQUEST' WHERE studentID = @studentID AND status = 'Assigned';"

                Using cmd As New MySqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@studentID", studentID)
                    OpenConnection()
                    If cmd.ExecuteNonQuery() > 0 Then
                        MessageBox.Show("Drop request for this student was successfully submitted.", "Drop Request Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        ListOfStudents()
                    End If
                    CloseConnection()
                End Using

            End If
        Else
            MessageBox.Show("Please select a student first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub cmbSection_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSection.SelectedIndexChanged
        ListOfStudents()
    End Sub
End Class
