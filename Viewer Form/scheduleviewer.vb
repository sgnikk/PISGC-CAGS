Imports CrystalDecisions.CrystalReports.Engine
Imports MySql.Data.MySqlClient


Public Class scheduleviewer

    Public teacherID As Integer
    Public lvlID As Integer
    Public sectionID As Integer

    Private Sub scheduleviewer_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadScheduleReport()
    End Sub

    Private Sub LoadScheduleReport()
        Dim query As String = $"
            SELECT 
                a.academic AS 'Academic',
                CONCAT(t.firstname, ' ', t.lastname, t.middlename) AS 'Adviser',
                t.ID AS 'Teacher ID',
                COALESCE(
                    CASE 
                        WHEN te.gender = 'Male' THEN CONCAT('Mr. ', te.lastname, ' ', te.firstname)
                        WHEN te.gender = 'Female' THEN CONCAT('Mrs. ', te.lastname, ' ', te.firstname)
                        ELSE CONCAT(te.lastname,' ', te.firstname) 
                    END, 'NONE'
                ) AS 'Teacher',
                GROUP_CONCAT(
                    DISTINCT CASE 
                        WHEN s.classday = 'Monday' THEN 'Mon'
                        WHEN s.classday = 'Tuesday' THEN 'Tu'
                        WHEN s.classday = 'Wednesday' THEN 'Wed'
                        WHEN s.classday = 'Thursday' THEN 'Th'
                        WHEN s.classday = 'Friday' THEN 'Fri'
                        ELSE s.classday
                    END 
                    ORDER BY FIELD(s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday')
                    SEPARATOR ', '
                ) AS 'Class_day',
                COALESCE(sub.subject, 'NONE') AS 'Subject',
                CONCAT(DATE_FORMAT(s.startTime, '%h:%i %p'), ' - ', DATE_FORMAT(s.endTime, '%h:%i %p')) AS 'Time',
                COALESCE(sec.section, 'NONE') AS 'Section',
                COALESCE(g.grade, 'NONE') AS 'Grade_level'
            FROM tbl_sections sec
            JOIN tbl_gradelvl g ON sec.gradelvlID = g.gradelvlID
            LEFT JOIN tbl_schedules s ON s.sectionID = sec.sectionID
            JOIN tbl_employee t ON sec.ID = t.ID
            JOIN tbl_employee te ON s.ID = te.ID
            LEFT JOIN tbl_subjects sub ON s.subjectID = sub.subjectID
            LEFT JOIN tbl_academics a ON g.academicID = a.academicID
            LEFT JOIN tbl_schoolyr sy ON s.schoolyrID  = sy.schoolyrID
            WHERE g.gradelvlID = @lvlID AND sec.sectionID = @sectionID AND sy.schoolyrID = @schoolyrID
            GROUP BY t.ID, t.lastname, t.firstname, sub.subject, sub.subjectID, sec.section, g.grade, s.startTime, s.endTime
            ORDER BY FIELD(s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday'), s.startTime;"
        Try
            OpenConnection()

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@lvlID", lvlID)
                cmd.Parameters.AddWithValue("@sectionID", sectionID)
                cmd.Parameters.AddWithValue("@schoolyrID", GetActiveSchoolYear)

                Using da As New MySqlDataAdapter(cmd)
                    Dim ds As New DataSetsched()
                    da.Fill(ds, "scheduletbl")

                    Dim cryRpt As New ReportDocument()
                    cryRpt.Load("C:\Users\ADMIN\OneDrive\Desktop\PISGC-CAGS\Report\schedulereport.rpt")
                    cryRpt.SetDataSource(ds.Tables("scheduletbl"))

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