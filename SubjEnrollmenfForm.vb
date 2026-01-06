Imports MySql.Data.MySqlClient
Public Class SubjEnrollmenfForm
    Public lvlID As Integer
    Public sectionID As Integer
    Public schoolyr As String = GetActiveSchoolYearString()
    Public schoolyrID As Integer = GetActiveSchoolYear()

    Private Sub SchedulesForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Guna2HtmlLabel2.Text = "Grade Level :"
        Label4.Text = "Section :"
        ListOfSubjects()
    End Sub


    Public Sub PopulateDataGridView(data As DataTable, dataGridView As Guna.UI2.WinForms.Guna2DataGridView, hiddenColumns As String())
        dataGridView.DataSource = data
        For Each column As String In hiddenColumns
            If dataGridView.Columns.Contains(column) Then
                dataGridView.Columns(column).Visible = False
            End If
        Next
    End Sub

    Public Sub ListOfSubjects()
        Try
            Dim SchedulesQuery As String = "
            SELECT 
                    MIN(s.scheduleID) AS 'ID',
                    a.academicID AS 'academicID',
                    COALESCE(
                        CASE 
                            WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                            WHEN t.gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                            ELSE CONCAT(t.firstname,' ', LEFT(t.middlename, 1),' ', t.lastname) 
                        END, 'NONE'
                    ) AS Teacher,
                    GROUP_CONCAT(DISTINCT 
                        CASE 
                            WHEN s.classday = 'Monday' THEN 'M'
                            WHEN s.classday = 'Tuesday' THEN 'T'
                            WHEN s.classday = 'Wednesday' THEN 'W'
                            WHEN s.classday = 'Thursday' THEN 'Th'
                            WHEN s.classday = 'Friday' THEN 'F'
                        END ORDER BY FIELD(s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday') 
                        SEPARATOR ', '
                    ) AS 'Class Days',
                    COALESCE(sub.subject, 'NONE') AS Subject,
                    CONCAT(
                        DATE_FORMAT(s.startTime, '%h:%i %p'), ' - ', 
                        DATE_FORMAT(s.endTime, '%h:%i %p')
                    ) AS 'Time',
                    s.startTime AS 'Start Time',
                    s.endTime AS 'End Time',
                    COALESCE(sec.section, 'NONE') AS Section,
                    COALESCE(g.grade, 'NONE') AS Level,
                    COALESCE(a.academic, 'Unknown') AS Academic,
                    t.ID AS 'Teacher ID',
                    sub.subjectID AS 'Subject ID',
                    sec.sectionID AS 'Section ID',
                    g.gradelvlID AS 'Level ID',
                    s.startTime AS 'Start',
                    s.endTime AS 'End',
                    s.schedIdentity
                FROM 
                    tbl_schedules s
                LEFT JOIN 
                    tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
                LEFT JOIN 
                    tbl_sections sec ON s.sectionID = sec.sectionID
                LEFT JOIN 
                    tbl_employee t ON s.ID = t.ID
                LEFT JOIN 
                    tbl_subjects sub ON s.subjectID = sub.subjectID
                LEFT JOIN 
                    tbl_academics a ON g.academicID = a.academicID
                LEFT JOIN 
                    tbl_schoolyr sy ON s.schoolyrID = sy.schoolyrID
                WHERE 
                    s.status = 'Active' 
                    AND sec.sectionID = @sectionID 
                    AND g.gradelvlID = @lvlID
                    AND sy.schoolyrID = @syID
                GROUP BY 
                    s.gradelvlID, s.sectionID, s.subjectID, s.ID, s.startTime, s.endTime, 
                    a.academicID, t.ID, sub.subjectID, sec.sectionID, g.gradelvlID
                ORDER BY 
                    MIN(s.scheduleID), Time"

            Dim checkCmd As New MySqlCommand(SchedulesQuery, connection)
            checkCmd.Parameters.AddWithValue("@lvlID", lvlID)
            checkCmd.Parameters.AddWithValue("@sectionID", sectionID)
            checkCmd.Parameters.AddWithValue("@syID", GetActiveSchoolYear)

            If connection.State = ConnectionState.Closed Then
                connection.Open()
            End If

            Dim dataAdapter As New MySqlDataAdapter(checkCmd)
            Dim dataTable As New DataTable()
            dataAdapter.Fill(dataTable)

            Dim hideSchedulesColumns As String() = {"schedIdentity", "ID", "Teacher ID", "Subject ID", "Section", "Section ID", "Level ID", "Start", "Level", "End", "academicID", "Academic", "Start Time", "End Time"}

            PopulateDataGridView(dataTable, dgvlistofsubject, hideSchedulesColumns)

        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub

End Class