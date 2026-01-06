Imports System.IO
Imports MySql.Data.MySqlClient
Imports CrystalDecisions.CrystalReports.Engine

Public Class pastrecordviewer

    Public studentID As Integer
    Public SchoolYearID As Integer
    Dim dsReport As New DataSetpastrecord
    Private Sub pastrecordviewer_Load(sender As Object, e As EventArgs) Handles Me.Load
        DisplayStudentGrade()
    End Sub

    Public Sub DisplaySchoolInfo()
        Dim query As String = "
        SELECT
            a.academic AS 'Academic',
            gw.gwaID,
            gw.gwa AS 'GWA',
            sy.schoolyrID,
            st.studentID,
            g.gradelvlID,
            g.grade AS 'Grade_level',
            CONCAT(st.firstname,' ',st.middlename,' ',st.lastname) AS 'Student_name',
            st.studentNumber AS 'Student_number',
            CONCAT(YEAR(sy.startyr), ' - ', YEAR(sy.endyr)) AS 'School_year',
            gw.Remarks
            FROM tbl_studentgwa gw
            JOIN tbl_schoolyr sy ON gw.schoolyrID = sy.schoolyrID
            JOIN tbl_students st ON gw.studentID = st.studentID
            JOIN tbl_gradelvl g ON gw.gradelvlID = g.gradelvlID
            JOIN tbl_academics a ON g.academicID = a.academicID
        WHERE sy.schoolyrID = @schoolyrID AND st.studentID = @studentID"

        Try
            OpenConnection()
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@schoolyrID", SchoolYearID)
                cmd.Parameters.AddWithValue("@studentID", studentID)
                Using da As New MySqlDataAdapter(cmd)
                    dsReport.Tables("pastrecordtbl").Clear()
                    da.Fill(dsReport, "pastrecordtbl")
                End Using
            End Using

            Dim cryRpt As New ReportDocument()
            Dim reportPath As String = "C:\Users\ADMIN\OneDrive\Desktop\PISGC-CAGS\Report\pastrecord.rpt"

            If Not File.Exists(reportPath) Then
                MessageBox.Show("Report file not found: " & reportPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            cryRpt.Load(reportPath)
            cryRpt.SetDataSource(dsReport)
            CrystalReportViewer1.ReportSource = cryRpt
            CrystalReportViewer1.Refresh()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message & vbCrLf & "Stack Trace: " & ex.StackTrace, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub


    Public Sub DisplayStudentGrade()
        Dim query As String = "
        SELECT
            sub.subjectID AS 'subjectID',
            s.studentID AS studentID,
            CONCAT(s.firstName, ' ', s.lastName) AS `Student Name`,
            sub.Subject,
            ROUND(MAX(CASE WHEN q.quarter = '1st Quarter' THEN fg.finalGrade END), 0) AS 'First',
            ROUND(MAX(CASE WHEN q.quarter = '2nd Quarter' THEN fg.finalGrade END), 0) AS 'Second',
            ROUND(MAX(CASE WHEN q.quarter = '3rd Quarter' THEN fg.finalGrade END), 0) AS 'Third',
            ROUND(MAX(CASE WHEN q.quarter = '4th Quarter' THEN fg.finalGrade END), 0) AS 'Fourth',
            CASE 
                WHEN COUNT(fg.finalGrade) = 4 THEN ROUND(AVG(fg.finalGrade), 0)
                ELSE NULL
            END AS 'Final',
            CASE 
                WHEN COUNT(fg.finalGrade) = 4 THEN 
                    CASE
                        WHEN AVG(fg.finalGrade) >= 75 THEN 'Passed' 
                        ELSE 'Failed' 
                    END
                ELSE NULL
            END AS `Remark`
        FROM
            tbl_finalGrades fg
        JOIN tbl_students s ON fg.studentID = s.studentID
        JOIN tbl_subjects sub ON fg.subjectID = sub.subjectID
        JOIN tbl_quarter q ON fg.quarterID = q.quarterID
        WHERE s.studentID = @studentID
            AND fg.schoolyrID = @schoolyrID
        GROUP BY
            s.studentID, s.firstName, s.lastName, sub.Subject;"

        Try
            OpenConnection()
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@studentID", studentID)
                cmd.Parameters.AddWithValue("@schoolyrID", SchoolYearID)
                Using da As New MySqlDataAdapter(cmd)
                    da.Fill(dsReport, "dtgwa")
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            DisplaySchoolInfo()
            CloseConnection()
        End Try
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub

End Class