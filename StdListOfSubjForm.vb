Imports MySql.Data.MySqlClient
Public Class StdListOfSubjForm
    Public studentID As Integer
    Public lvlID As Integer
    Public sectionID As Integer
    Public syID As Integer = GetActiveSchoolYear()

    Private Sub StdListOfSubjForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2HtmlLabel1.Text = "Name :"
        Guna2HtmlLabel2.Text = "Grade Level :"
        Guna2HtmlLabel3.Text = "Section :"
        Guna2HtmlLabel7.Text = "Adviser :"
        DisplayEnrolledSubjects()
    End Sub

    Public Sub DisplayEnrolledSubjects()
        Dim listofsubject As String = $"
        SELECT 
            s.studentID,
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', s.middlename, ' ', s.lastname) AS 'Student Name',
            g.grade AS 'Grade',
            g.gradelvlID AS 'lvlID',
            sec.section AS 'Section',
            sub.subjectID,
            CASE 
                WHEN sched.isBreak = 1 THEN 'Break Time'  -- assuming isBreak is in tbl_schedules (sched)
                ELSE COALESCE(sub.subject, 'NONE')
            END AS 'Subjects',
            GROUP_CONCAT(DISTINCT 
                CASE 
                    WHEN sched.classday = 'Monday' THEN 'M'
                    WHEN sched.classday = 'Tuesday' THEN 'T'
                    WHEN sched.classday = 'Wednesday' THEN 'W'
                    WHEN sched.classday = 'Thursday' THEN 'Th'
                    WHEN sched.classday = 'Friday' THEN 'F'
                    WHEN sched.classday = 'Saturday' THEN 'S'
                    WHEN sched.classday = 'Sunday' THEN 'Su'
                END
                ORDER BY FIELD(sched.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday') 
                SEPARATOR ', ') AS 'Class Day',
            CONCAT(DATE_FORMAT(sched.startTime, '%h:%i %p'), ' - ', DATE_FORMAT(sched.endTime, '%h:%i %p')) AS 'Time',
            CONCAT(t.firstname, ' ', t.middlename, ' ', t.lastname) AS 'Teacher'
        FROM tblenrolled e
        LEFT JOIN tbl_students s ON e.studentID = s.studentID
        LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_sections sec ON e.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON sched.ID = t.ID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        LEFT JOIN tbl_subjects sub ON sched.subjectID = sub.subjectID
        WHERE s.studentID = {studentID} 
          AND sec.sectionID = {sectionID}
          AND g.gradelvlID = {lvlID} 
          AND sy.schoolyrID = {syID}
        GROUP BY s.studentID, sub.subjectID, sched.startTime, sched.endTime, t.ID
        ORDER BY sched.startTime, sched.endTime;"
        Dim hiddenColumns As String() = {
            "enrolledID", "studentID", "scheduleID", "sectionID", "schoolyrID", "lvlID", "subjectID",
            "Student Number", "Student Name", "Grade", "Section"
        }
        PopulateDataGridView(listofsubject, connection, dgvlistofsubject, hiddenColumns)
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        stdschedviewer.student = studentID
        stdschedviewer.section = sectionID
        stdschedviewer.levelID = lvlID
        stdschedviewer.Show()
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub
End Class