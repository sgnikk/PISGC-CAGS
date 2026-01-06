Imports System.IO
Imports MySql.Data.MySqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Public Class AttendanceViewer
    Public syID As Integer = GetActiveSchoolYear()
    Public studentID As Integer
    Dim dsReport As New DataSetattendancesummary()
    Private Sub AttendanceViewer_Load(sender As Object, e As EventArgs) Handles Me.Load
        DisplayStudentAttendanceSummary()
    End Sub
    Public Sub DisplayStudentAttendanceSummary()
        Dim query As String = "
        SELECT
            ad.academic AS 'Academic',
            st.studentID AS 'StudentID',
            st.studentNumber AS 'Student_Number',
            CONCAT(st.lastname, ', ', st.firstname) AS 'Name',
            CONCAT(YEAR(sy.startyr), ' - ', YEAR(sy.endyr)) AS 'Year',
            g.grade AS 'Grade_level',
            sec.section AS 'Section',
            DATE_FORMAT(a.Date, '%M') AS 'Month',
            SUM(CASE WHEN a.status = 'Present' THEN 1 ELSE 0 END) AS 'Days_Present',
            SUM(CASE WHEN a.status = 'Absent' THEN 1 ELSE 0 END) AS 'Days_Absent',
            COUNT(DISTINCT a.Date) AS 'School_Days'
        FROM tbl_attendancesummary a
        LEFT JOIN tbl_students st ON a.studentID = st.studentID
        LEFT JOIN tbl_gradelvl g ON st.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_academics ad ON g.academicID = ad.academicID
        LEFT JOIN tbl_sections sec ON a.sectionID = sec.sectionID
        LEFT JOIN tbl_schoolyr sy ON a.schoolyrID = sy.schoolyrID
        WHERE a.studentID = @studentID 
          AND a.schoolyrID = @schoolyrID 
        GROUP BY st.studentID, MONTH(a.Date)
        ORDER BY st.lastname,
            MONTH(a.Date);"

        Try
            OpenConnection()
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@studentID", studentID)
                cmd.Parameters.AddWithValue("@schoolyrID", GetActiveSchoolYear)
                Using da As New MySqlDataAdapter(cmd)
                    dsReport.Tables("dtattendance").Clear()
                    da.Fill(dsReport, "dtattendance")
                End Using
            End Using

            Dim cryRpt As New ReportDocument()
            Dim reportPath As String = "C:\Users\ADMIN\OneDrive\Desktop\PISGC-CAGS\Report\attendancesummary.rpt"

            If Not File.Exists(reportPath) Then
                MessageBox.Show("Report file not found: " & reportPath)
                Exit Sub
            End If

            cryRpt.Load(reportPath)
            cryRpt.SetDataSource(dsReport)

            CrystalReportViewer1.ReportSource = cryRpt
            CrystalReportViewer1.Refresh()

        Catch ex As Exception
            'MessageBox.Show("Error: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub

End Class