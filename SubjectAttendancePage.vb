Imports MySql.Data.MySqlClient
Public Class SubjectAttendancePage

    Public TeacherID As Integer = teacherdashoard.TeacherID
    Public syID As Integer = GetActiveSchoolYear()
    Dim Day As String = DateTime.Now.ToString("dddd")
    Private Sub SubjectAttendancePage_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim queryacademic As String = "
        SELECT academicID, academic FROM tbl_academics WHERE status = 'Active' ORDER BY academic ASC;"
        BindComboBox(cmboxacademic, queryacademic, "academic", "academicID")

        SubjectHandles()
        Dim button As New DataGridViewButtonColumn()
        button.HeaderText = "Action"
        button.Name = "View Students"
        button.Text = "View Students"
        button.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        button.Width = 150
        button.UseColumnTextForButtonValue = True
        dgvsubjectlist.Columns.Add(button)
    End Sub

    Public Sub SubjectHandles()
        Dim academicID As Integer = CInt(cmboxacademic.SelectedValue)
        Dim SchedulesQuery As String = $"
        SELECT 
            COALESCE(a.academic, 'Unknown') AS Academic,
            s.scheduleID AS 'ID',
            a.academicID AS 'academicID',
            COALESCE(g.grade, 'NONE') AS Level,
            COALESCE(sec.section, 'NONE') AS Section,
            COALESCE(sub.subject, 'NONE') AS Subject,
            s.classday AS 'Class Day',
            CONCAT(
                 DATE_FORMAT(s.startTime, '%h:%i%p'), ' - ', 
                 DATE_FORMAT(s.endTime, '%h:%i%p')
            ) AS 'Time',
            COALESCE(
              CASE 
                 WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                 WHEN t.gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                 ELSE CONCAT(t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
              END, 'NONE'
            ) AS Teacher,
            DATE_FORMAT(s.startTime, '%h:%i%p') AS 'Start Time',
            DATE_FORMAT(s.endTime, '%h:%i%p') AS 'End Time',
            t.ID AS 'Teacher ID',
            sub.subjectID AS 'Subject ID',
            sec.sectionID AS 'Section ID',
            g.gradelvlID AS 'Level ID',
            DATE_FORMAT(s.startTime, '%h:%i%p') AS 'Start',
            DATE_FORMAT(s.endTime, '%h:%i%p') AS 'End',
            s.schedIdentity
        FROM tbl_schedules s
        LEFT JOIN tbl_gradelvl   g   ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_sections   sec ON s.sectionID = sec.sectionID
        LEFT JOIN tbl_employee   t   ON s.ID = t.ID
        LEFT JOIN tbl_subjects   sub ON s.subjectID = sub.subjectID
        LEFT JOIN tbl_academics  a   ON g.academicID = a.academicID
        LEFT JOIN tbl_schoolyr   sy  ON s.schoolyrID = sy.schoolyrID
        WHERE s.status = 'Active' 
          AND t.ID = {TeacherID}
          AND a.academicID = {academicID}
          AND sy.schoolyrID = {syID}
          AND s.classday = '{Day}'
        ORDER BY 
            s.startTime ASC, 
            FIELD(s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday') ASC;"

        Dim hideSchedulesColumns As String() = {
            "ID", "Teacher", "Start Time", "End Time",
            "Teacher ID", "Subject ID", "Section ID", "Level ID",
            "Start", "End", "academicID", "schedIdentity"
        }

        PopulateDataGridView(SchedulesQuery, connection, dgvsubjectlist, hideSchedulesColumns)

        Dim acadName As String = GetAcademicName(academicID)
        If dgvsubjectlist.Columns.Contains("Level") Then
            If acadName.ToLower.StartsWith("e") Then
                dgvsubjectlist.Columns("Level").HeaderText = "Grade"
            ElseIf acadName.ToLower.StartsWith("p") Then
                dgvsubjectlist.Columns("Level").HeaderText = "Kinder"
            Else
                dgvsubjectlist.Columns("Level").HeaderText = "Level"
            End If
        End If
    End Sub

    Private Sub dgvsubjectlist_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvsubjectlist.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvsubjectlist.Rows.Count OrElse e.ColumnIndex < 0 Then Exit Sub

        Dim selectedRow = dgvsubjectlist.Rows(e.RowIndex)
        Dim columnName As String = dgvsubjectlist.Columns(e.ColumnIndex).Name

        Dim subjectID As Integer = If(IsDBNull(selectedRow.Cells("Subject ID").Value), 0, CInt(selectedRow.Cells("Subject ID").Value))
        Dim LevelID As Integer = If(IsDBNull(selectedRow.Cells("Level ID").Value), 0, CInt(selectedRow.Cells("Level ID").Value))
        Dim SectionID As Integer = If(IsDBNull(selectedRow.Cells("Section ID").Value), 0, CInt(selectedRow.Cells("Section ID").Value))
        Dim subjectNames As String = If(IsDBNull(selectedRow.Cells("Subject").Value), String.Empty, selectedRow.Cells("Subject").Value.ToString())
        Dim Teacher As String = If(IsDBNull(selectedRow.Cells("Teacher").Value), String.Empty, selectedRow.Cells("Teacher").Value.ToString())
        If columnName = "View Students" AndAlso subjectID > 0 Then
            teacherpanelstdattendance.SubjectsID = subjectID
            teacherpanelstdattendance.lvlID = LevelID
            teacherpanelstdattendance.section = SectionID
            teacherpanelstdattendance.SubjectName = subjectNames
            teacherpanelstdattendance.Guna2HtmlLabel1.Text = Teacher
            teacherpanelstdattendance.Guna2HtmlLabel4.Text = subjectNames
            teacherpanelstdattendance.Guna2HtmlLabel3.Text = subjectNames
            teacherpanelstdattendance.DisplayStudent()
            teacherpanelstdattendance.Show()
        End If
    End Sub

    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles Guna2Button3.Click
        attendancelog.Show()
    End Sub

    Private Sub cmboxacademic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmboxacademic.SelectedIndexChanged
        SubjectHandles()
    End Sub

    Public Function GetAcademicName(academicID As Integer) As String
        Dim academicName As String = ""

        Try
            If connection.State = ConnectionState.Closed Then
                connection.Open()
            End If

            Dim query As String = "SELECT academic FROM tbl_academics WHERE academicID = @acadID"
            Dim cmd As New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@acadID", academicID)

            Dim result As Object = cmd.ExecuteScalar()
            If result IsNot Nothing Then
                academicName = result.ToString()
            End If

        Catch ex As Exception
            MessageBox.Show("Error fetching academic name: " & ex.Message)
        Finally
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return academicName
    End Function
End Class