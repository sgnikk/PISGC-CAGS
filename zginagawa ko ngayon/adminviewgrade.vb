Imports MySql.Data.MySqlClient
Public Class adminviewgrade

    Public lvlID As Integer
    Public sectionID As Integer

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles Guna2TextBox1.TextChanged
        NotAllowed(sender)
    End Sub
    Private Sub adminviewgrade_Load(sender As Object, e As EventArgs) Handles Me.Load
        Label1.Text = "Grade Level:"
        Label4.Text = "Section :"
        Guna2TextBox1.MaxLength = 6
        PopulateStudents()
        Dim button As New DataGridViewButtonColumn()
        button.HeaderText = "Action"
        button.Name = "View Grade"
        button.Text = "View Grade"
        button.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        button.Width = 150
        button.UseColumnTextForButtonValue = True
        dgvstudent.Columns.Add(button)
    End Sub

    Public Sub PopulateStudents()
        Dim sectionquery As String = $"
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
                    WHEN t.gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                    ELSE CONCAT(t.firstname, ' ', t.middlename, ' ', t.lastname)
                END
            ) AS 'Adviser',
            sched.scheduleID,
            sec.sectionID,
            sy.schoolyrID,
            a.academic AS 'Academic',
            t.ID AS 'ID'
        FROM tblenrolled e
        LEFT JOIN tbl_students s ON e.studentID = s.studentID
        LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_sections sec ON e.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON sec.ID = t.ID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        WHERE g.gradelvlID = {lvlID} AND sec.sectionID = {sectionID} AND sy.schoolyrID = {GetActiveSchoolYear()} AND e.status = 'Assigned'
        GROUP BY s.studentID
        ORDER BY s.lastname ASC"
        Dim hidecolumns As String() = {"ID", "enrolledID", "studentID", "scheduleID", "sectionID", "schoolyrID", "lvlID", "Academic"}
        PopulateDataGridView(sectionquery, connection, dgvstudent, hidecolumns)
    End Sub

    Private Sub dgvstudent_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvstudent.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvstudent.Rows.Count Then Exit Sub
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub

        Dim selectedrow = dgvstudent.Rows(e.RowIndex)
        Dim columnName As String = dgvstudent.Columns(e.ColumnIndex).Name
        Dim studentID As Integer = If(IsDBNull(selectedrow.Cells("studentID").Value), 0, CInt(selectedrow.Cells("studentID").Value))
        Dim StudentName As String = If(IsDBNull(selectedrow.Cells("Student Name").Value), String.Empty, selectedrow.Cells("Student Name").Value.ToString())
        Dim StudentNumber As String = If(IsDBNull(selectedrow.Cells("Student Number").Value), String.Empty, selectedrow.Cells("Student Number").Value.ToString())

        Dim lvlID As Integer = If(IsDBNull(selectedrow.Cells("lvlID").Value), 0, CInt(selectedrow.Cells("lvlID").Value))
        Dim Grade As String = If(IsDBNull(selectedrow.Cells("Grade").Value), String.Empty, selectedrow.Cells("Grade").Value.ToString())
        Dim ID As Integer = If(IsDBNull(selectedrow.Cells("ID").Value), 0, CInt(selectedrow.Cells("ID").Value))

        Dim sectionID As Integer = If(IsDBNull(selectedrow.Cells("sectionID").Value), 0, CInt(selectedrow.Cells("sectionID").Value))
        Dim Section As String = If(IsDBNull(selectedrow.Cells("Section").Value), String.Empty, selectedrow.Cells("Section").Value.ToString())
        Dim Academic As String = If(IsDBNull(selectedrow.Cells("Academic").Value), String.Empty, selectedrow.Cells("Academic").Value.ToString())

        If studentID > 0 Then
            If columnName = "View Grade" Then
                If Academic.StartsWith("E", StringComparison.OrdinalIgnoreCase) Then
                    gradereportviewer.levelID = lvlID
                    gradereportviewer.studentID = studentID
                    gradereportviewer.sectionID = sectionID
                    gradereportviewer.teacherID = ID
                    gradereportviewer.Show()
                Else
                    preschoolgradeviewer.levelID = lvlID
                    preschoolgradeviewer.studentID = studentID
                    preschoolgradeviewer.sectionID = sectionID
                    preschoolgradeviewer.Show()
                End If
            End If
        End If
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Dim search As String = Guna2TextBox1.Text.Trim()
        Dim sectionquery As String = $"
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
        t.ID AS 'ID',
        a.academic AS 'Academic'
    FROM tblenrolled e
    LEFT JOIN tbl_students s ON e.studentID = s.studentID
    LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
    LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
    LEFT JOIN tbl_academics a ON g.academicID = a.academicID
    LEFT JOIN tbl_sections sec ON sched.sectionID = sec.sectionID
    LEFT JOIN tbl_employee t ON sec.ID = t.ID
    LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
    WHERE g.gradelvlID = {lvlID} 
        AND sec.sectionID = {sectionID} 
        AND (
            s.studentNumber LIKE '%{search}%' OR
            CONCAT(s.firstname, ' ', s.middlename, ' ', s.lastname) LIKE '%{search}%' OR
            CONCAT(s.firstname, ' ', s.lastname) LIKE '%{search}%' OR
            s.lastname LIKE '%{search}%'
        )
    GROUP BY s.studentID
    ORDER BY s.lastname ASC"

        Dim hidecolumns As String() = {"enrolledID", "studentID", "scheduleID", "sectionID", "schoolyrID", "lvlID"}
        PopulateDataGridView(sectionquery, connection, dgvstudent, hidecolumns)
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub
End Class