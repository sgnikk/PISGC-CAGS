Imports MySql.Data.MySqlClient
Public Class adminattendanceview

    Public lvlID As Integer
    Public sectionID As Integer

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles Guna2TextBox1.TextChanged
        NotAllowed(sender)
    End Sub
    Private Sub adminattendanceview_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2TextBox1.MaxLength = 6
        Label1.Text = "Grade Level:"
        Label4.Text = "Section :"
        PopulateStudents()
        Dim button As New DataGridViewButtonColumn()
        button.HeaderText = "Action"
        button.Name = "View Attendance"
        button.Text = "View Attendance"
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
            sy.schoolyrID
        FROM tblenrolled e
        LEFT JOIN tbl_students s ON e.studentID = s.studentID
        LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_sections sec ON sched.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON sec.ID = t.ID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        WHERE g.gradelvlID = {lvlID} AND sec.sectionID = {sectionID} AND sy.schoolyrID = {GetActiveSchoolYear()} AND e.status = 'Assigned'
        GROUP BY s.studentID
        ORDER BY s.lastname ASC"
        Dim hidecolumns As String() = {"enrolledID", "studentID", "scheduleID", "sectionID", "schoolyrID", "lvlID"}
        PopulateDataGridView(sectionquery, connection, dgvstudent, hidecolumns)
    End Sub

    Private Sub dgvstudent_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvstudent.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvstudent.Rows.Count Then Exit Sub
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub

        Dim selectedrow = dgvstudent.Rows(e.RowIndex)
        Dim columnName As String = dgvstudent.Columns(e.ColumnIndex).Name
        Dim studentID As Integer = If(IsDBNull(selectedrow.Cells("studentID").Value), 0, CInt(selectedrow.Cells("studentID").Value))

        If sectionID > 0 Then
            If columnName = "View Attendance" Then
                Using form As New AttendanceViewer
                    form.studentID = studentID
                    form.ShowDialog()
                End Using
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
        sy.schoolyrID
    FROM tblenrolled e
    LEFT JOIN tbl_students s ON e.studentID = s.studentID
    LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
    LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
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