Imports MySql.Data.MySqlClient
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared

Public Class masterlistviewer

    Public teacherID As Integer
    Public sectionID As Integer
    Public lvlID As Integer
    Public syID As Integer = GetActiveSchoolYear()

    Private Sub masterlistviewer_Load(sender As Object, e As EventArgs) Handles Me.Load
        DisplayMasterlist()
    End Sub

    Private Sub DisplayMasterlist()
        Dim query As String = $"
        SELECT 
            a.academic AS 'Academic',
            MIN(e.enrolledID) AS enrolledID,
            st.studentID,
            t.ID AS teacherID,
            st.studentNumber AS Student_number,
            CONCAT(st.firstname,' ',st.lastname) AS Student_Name,
            CONCAT(t.firstname,' ',t.lastname) AS Adviser,
            sec.sectionID,
            sec.Section,
            g.grade AS Grade_Level
        FROM tblenrolled e
        LEFT JOIN tbl_students st ON e.studentID = st.studentID
        LEFT JOIN tbl_sections sec ON e.sectionID = sec.sectionID
        LEFT JOIN tbl_gradelvl g ON sec.gradelvlID = g.gradelvlID 
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        LEFT JOIN tbl_employee t ON sec.ID = t.ID
        WHERE sec.sectionID = {sectionID} AND g.gradelvlID = {lvlID}
        AND t.ID = {teacherID} AND sy.schoolyrID = {syID} GROUP BY st.studentID;"
        Try
            OpenConnection()

            Using cmd As New MySqlCommand(query, connection)
                Using da As New MySqlDataAdapter(cmd)
                    Dim ds As New DataSetmasterlist()

                    da.Fill(ds, "masterlisttbl")

                    If ds.Tables("masterlisttbl").Rows.Count = 0 Then
                        'MessageBox.Show("No data found for the given parameters.")
                        Me.Close()
                        Return
                    End If

                    Dim cryRpt As New ReportDocument()
                    cryRpt.Load("C:\Users\ADMIN\OneDrive\Desktop\PISGC-CAGS\Report\masterlistreport.rpt")

                    cryRpt.SetDataSource(ds.Tables("masterlisttbl"))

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