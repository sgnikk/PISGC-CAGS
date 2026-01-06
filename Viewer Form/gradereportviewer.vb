Imports System.IO
Imports MySql.Data.MySqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Public Class gradereportviewer
    Public levelID As Integer
    Public studentID As Integer
    Public sectionID As Integer
    Public teacherID As Integer
    Public syID As Integer = GetActiveSchoolYear()

    Dim dsReport As New DataSetReportGrade() ' Global dataset for Crystal Report

    Private Sub gradereportviewer_Load(sender As Object, e As EventArgs) Handles Me.Load
        DisplayStudentName()
    End Sub

    Public Sub DisplayStudentName()
        Dim query As String = "
        SELECT 
            e.enrolledID, s.StudentID, s.studentNumber AS 'Student_No',
            CONCAT(s.firstname, ' ', COALESCE(s.middlename, ''), ' ', s.lastname) AS 'Student_Name',
            g.grade AS 'Level', g.gradelvlID AS 'lvlID', sec.section AS 'Section',
            CONCAT(
                CASE 
                    WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', COALESCE(t.middlename, ''), ' ', t.lastname)
                    WHEN t.gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', COALESCE(t.middlename, ''), ' ', t.lastname)
                    ELSE CONCAT(t.firstname, ' ', COALESCE(t.middlename, ''), ' ', t.lastname)
                END
            ) AS 'Adviser',
            sched.scheduleID, sec.sectionID, sy.schoolyrID, a.academic AS 'Academic'
        FROM tblenrolled e
        LEFT JOIN tbl_students s ON e.studentID = s.studentID
        LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_sections sec ON e.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON sec.ID = t.ID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        WHERE s.studentID = @studentID AND sy.schoolyrID = @schoolyrID
        GROUP BY s.studentID
        ORDER BY s.lastname ASC"

        Try
            OpenConnection()
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@studentID", studentID)
                cmd.Parameters.AddWithValue("@schoolyrID", GetActiveSchoolYear)
                Using da As New MySqlDataAdapter(cmd)
                    da.Fill(dsReport, "StdInfo")
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching student info: " & ex.Message)
        Finally
            CloseConnection()
            DisplayStudentGrade()
        End Try
    End Sub

    Public Sub DisplayStudentGrade()
        Dim query As String = "
        SELECT 
            s.studentID, 
            CONCAT(s.firstName, ' ', s.lastName) AS `Student Name`,
            sub.Subject,
            MAX(CASE WHEN q.quarter = '1st Quarter' THEN fg.finalGrade END) AS `First`,
            MAX(CASE WHEN q.quarter = '2nd Quarter' THEN fg.finalGrade END) AS `Second`,
            MAX(CASE WHEN q.quarter = '3rd Quarter' THEN fg.finalGrade END) AS `Third`,
            MAX(CASE WHEN q.quarter = '4th Quarter' THEN fg.finalGrade END) AS `Fourth`,
            CASE 
                WHEN COUNT(fg.finalGrade) = 4 THEN ROUND(AVG(fg.finalGrade), 2)
                ELSE NULL
            END AS `Final`,
            CASE 
                WHEN COUNT(fg.finalGrade) = 4 THEN 
                    CASE WHEN AVG(fg.finalGrade) >= 75 THEN 'Passed' ELSE 'Failed' END
                ELSE NULL
            END AS `Remarks`
        FROM tbl_finalGrades fg
        JOIN tbl_students s ON fg.studentID = s.studentID
        JOIN tbl_subjects sub ON fg.subjectID = sub.subjectID
        JOIN tbl_quarter q ON fg.quarterID = q.quarterID
        WHERE s.studentID = @studentID 
            AND fg.status = 'Submitted' 
            AND fg.schoolyrID = @schoolyrID
        GROUP BY s.studentID, s.firstName, s.lastName, sub.Subject
        ORDER BY `Student Name`, `Subject`;"

        Try
            OpenConnection()
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@studentID", studentID)
                cmd.Parameters.AddWithValue("@schoolyrID", GetActiveSchoolYear)
                Using da As New MySqlDataAdapter(cmd)
                    da.Fill(dsReport, "StdGrade")
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching grades: " & ex.Message)
        Finally
            CloseConnection()
            DisplayStudentGwa()
        End Try
    End Sub

    Public Sub DisplayStudentGwa()
        Dim query As String = "
        SELECT 
            gw.gwaID,
            gw.gwa AS 'GWA',
            sy.schoolyrID,
            st.studentID,
            g.gradelvlID,
            g.grade AS 'Grade_level',
            CONCAT(st.firstname, ' ', st.middlename, ' ', st.lastname) AS 'Student_name',
            st.studentNumber AS 'Student_number',
            CONCAT(YEAR(sy.startyr), ' - ', YEAR(sy.endyr)) AS 'School_year',
            gw.Remarks
        FROM tbl_studentgwa gw
        JOIN tbl_schoolyr sy ON gw.schoolyrID = sy.schoolyrID
        JOIN tbl_students st ON gw.studentID = st.studentID
        JOIN tbl_gradelvl g ON gw.gradelvlID = g.gradelvlID
        WHERE sy.schoolyrID = @schoolyrID AND st.studentID = @studentID"

        Try
            OpenConnection()
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@studentID", studentID)
                cmd.Parameters.AddWithValue("@schoolyrID", GetActiveSchoolYear)
                Using da As New MySqlDataAdapter(cmd)
                    da.Fill(dsReport, "StdGWA")
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching GWA: " & ex.Message)
        Finally
            CloseConnection()
            GenerateReport()
        End Try
    End Sub

    Private Sub GenerateReport()
        Dim cryRpt As New ReportDocument()
        Dim reportPath As String = "C:\Users\ADMIN\OneDrive\Desktop\PISGC-CAGS\Report\gradereportcard.rpt"

        If Not File.Exists(reportPath) Then
            MessageBox.Show("Report file not found: " & reportPath)
            Exit Sub
        End If

        cryRpt.Load(reportPath)
        cryRpt.SetDataSource(dsReport)

        CrystalReportViewer1.ReportSource = cryRpt
        CrystalReportViewer1.Refresh()
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub
End Class
