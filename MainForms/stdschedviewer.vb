Imports MySql.Data.MySqlClient
Imports CrystalDecisions.CrystalReports.Engine

Public Class stdschedviewer
    Public student As Integer
    Public section As Integer
    Public levelID As Integer
    Private Sub stdschedviewer_Load(sender As Object, e As EventArgs) Handles Me.Load
        DisplayStudentSched()
    End Sub

    Private Sub DisplayStudentSched()
        Dim query As String = $"
    SELECT 
        a.academic AS 'Academic',
        s.studentID,
        s.studentNumber AS 'Student_number',
        CONCAT(s.firstname,' ',s.middlename, ' ', s.lastname) AS 'Name',
        CONCAT(ts.firstname,' ',ts.middlename, ' ',ts.lastname) AS 'Adviser',
        g.grade AS 'Grade_level',
        g.gradelvlID AS 'lvlID',
        sec.section AS 'Section',
        sub.subjectID,
        CASE 
            WHEN sched.isBreak = 1 THEN 'Break Time'
            ELSE sub.subject 
        END AS 'Subject',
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
            SEPARATOR ', ') AS 'Day',
        CONCAT(DATE_FORMAT(sched.startTime, '%h:%i %p'), ' - ', DATE_FORMAT(sched.endTime, '%h:%i %p')) AS 'Time',
        CONCAT(t.firstname, ' ', t.middlename, ' ', t.lastname) AS 'Teacher'
    FROM tblenrolled e
    LEFT JOIN tbl_students s ON e.studentID = s.studentID
    LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
    LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
    LEFT JOIN tbl_academics a ON g.academicID = a.academicID
    LEFT JOIN tbl_sections sec ON e.sectionID = sec.sectionID
    LEFT JOIN tbl_employee t ON sched.ID = t.ID
    LEFT JOIN tbl_employee ts ON sec.ID = ts.ID
    LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
    LEFT JOIN tbl_subjects sub ON sched.subjectID = sub.subjectID
    WHERE s.studentID = {student} AND sec.sectionID = {section}
    AND g.gradelvlID = {levelID} AND sy.schoolyrID = {GetActiveSchoolYear()}
    GROUP BY s.studentID, sub.subjectID, sched.startTime, sched.endTime, t.ID
    ORDER BY sched.startTime, sched.endTime;"

        Try
            OpenConnection()

            Using cmd As New MySqlCommand(query, connection)
                Using da As New MySqlDataAdapter(cmd)
                    Dim ds As New DataSetsched()

                    da.Fill(ds, "stdschedtbl")

                    If ds.Tables("stdschedtbl").Rows.Count = 0 Then
                        MessageBox.Show("No data found for the given parameters.")
                        Exit Sub
                    End If

                    Dim cryRpt As New ReportDocument()
                    cryRpt.Load("C:\Users\ADMIN\OneDrive\Desktop\PISGC-CAGS\Report\stdschedreport.rpt")

                    cryRpt.SetDataSource(ds.Tables("stdschedtbl"))

                    CrystalReportViewer1.ReportSource = cryRpt
                    CrystalReportViewer1.Refresh()
                End Using
            End Using
        Catch ex As MySqlException
            MessageBox.Show("MySQL Error: " & ex.Message)
        Catch ex As Exception
            MessageBox.Show("General Error: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub


    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub
End Class