Imports CrystalDecisions.CrystalReports.Engine
Imports MySql.Data.MySqlClient
Public Class preschoolgradeviewer
    Public levelID As Integer
    Public studentID As Integer
    Public sectionID As Integer
    Public syID As Integer = GetActiveSchoolYear()

    Private Sub preschoolgradeviewer_Load(sender As Object, e As EventArgs) Handles Me.Load
        DisplayGradeReport()
    End Sub

    Public Sub DisplayGradeReport()
        Dim preschoolgradereport As String = $"
        SELECT 
            a.academic AS 'Academic',
            CONCAT(YEAR(sy.startyr), ' - ', YEAR(sy.endyr)) AS Year,
            r.studentID,
            r.subjectID,
            CONCAT(s.firstname,' ',s.middlename,' ',s.lastname) AS 'Name',
            s.studentNumber AS 'Student_number',
            g.grade AS 'Grade_level',
            sub.subject AS 'Subject',
            e.Evaluation,
            sec.section AS 'Section',
            MAX(CASE WHEN q.quarter = '1st Quarter' THEN r.rating END) AS 'First',
            MAX(CASE WHEN q.quarter = '2nd Quarter' THEN r.rating END) AS 'Second',
            MAX(CASE WHEN q.quarter = '3rd Quarter' THEN r.rating END) AS 'Third',
            MAX(CASE WHEN q.quarter = '4th Quarter' THEN r.rating END) AS 'Fourth'
        FROM tblratings r
        JOIN tbl_students s ON r.studentID = s.studentID
        JOIN tbl_subjects sub ON r.subjectID = sub.subjectID
        JOIN tbl_evaluation e ON r.evaluationID = e.evaluationID
        JOIN tbl_quarter q ON r.quarterID = q.quarterID
        JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        JOIN tbl_academics a ON g.academicID = a.academicID
        JOIN tbl_schoolyr sy ON r.schoolyrID = sy.schoolyrID
        JOIN tbl_sections sec ON r.sectionID = sec.sectionID
        WHERE s.studentID = {studentID}
          AND g.gradelvlID = {levelID}
          AND sy.schoolyrID = {GetActiveSchoolYear()}
        GROUP BY r.studentID, r.subjectID, sub.subject, e.Evaluation
        ORDER BY r.studentID, r.subjectID;"
        Try
            OpenConnection()

            Using cmd As New MySqlCommand(preschoolgradereport, connection)

                Using da As New MySqlDataAdapter(cmd)
                    Dim ds As New DataSetpreschoolgrade()
                    da.Fill(ds, "preschoolgradetbl")

                    Dim cryRpt As New ReportDocument()
                    cryRpt.Load("C:\Users\ADMIN\OneDrive\Desktop\PISGC-CAGS\Report\preschoolgradereport.rpt")
                    cryRpt.SetDataSource(ds.Tables("preschoolgradetbl"))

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