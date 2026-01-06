Imports MySql.Data.MySqlClient
Public Class attendancelog
    Public levelID As Integer
    Public sectID As Integer
    Public yrID As Integer = GetActiveSchoolYear()
    Public employeeID As Integer = teacherdashoard.TeacherID

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub

    Private Sub attendancelog_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2DateTimePicker1.Value = DateTime.Now
        Label3.Text = GetEmployeeName(employeeID)
        Dim querysubject As String = $"
        SELECT 
            sub.subjectID AS subjectID,
            COALESCE(sub.subject, 'NONE') AS Subject
        FROM tbl_schedules s
        LEFT JOIN tbl_employee t ON s.ID = t.ID
        LEFT JOIN tbl_subjects sub ON s.subjectID = sub.subjectID
        LEFT JOIN tbl_schoolyr sy ON s.schoolyrID = sy.schoolyrID
        WHERE s.status = 'Active'
            AND t.ID = {employeeID}
            AND sy.schoolyrID = {yrID}
        GROUP BY sub.subjectID, sub.subject
        ORDER BY sub.subject ASC;"
        Using connection As New MySqlConnection(connectionstring)
            connection.Open()
            Using cmd As New MySqlCommand(querysubject, connection)
                Dim dt As New DataTable
                Dim adp As New MySqlDataAdapter(cmd)
                adp.Fill(dt)
                cmbsubject.DataSource = dt
            End Using
            connection.Close()
        End Using
        Attendees()
        FilterByDate()
    End Sub



    Public Sub Attendees()
        Dim attendeeslogsquery As String = $"
        SELECT
            a.attendanceID,
            CONCAT(st.firstname, ' ', st.middlename, ' ', st.lastname) AS 'Full Name',
            g.Grade,
            sec.Section,
            DATE_FORMAT(a.TimeIn, '%h:%i %p') AS TimeIn,   
            DATE_FORMAT(a.TimeOut, '%h:%i %p') AS TimeOut,
            a.status AS 'Remarks',
            a.Date,
            st.studentID,
            sec.sectionID,
            sy.schoolyrID
        FROM tbl_attendance a
        LEFT JOIN tbl_students st ON a.studentID = st.studentID
		LEFT JOIN tbl_gradelvl g ON st.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_sections sec ON a.sectionID = sec.sectionID
        LEFT JOIN tbl_subjects sub ON a.subjectID = sub.subjectID
        LEFT JOIN tbl_schoolyr sy ON a.schoolyrID = sy.schoolyrID
		WHERE sub.subjectID = {cmbsubject.SelectedValue} AND sy.schoolyrID = {yrID}"
        Dim hiddenColumns As String() = {
            "attendanceID", "studentID", "sectionID", "schoolyrID"
        }
        PopulateDataGridView(attendeeslogsquery, connection, dgvattendeeslogs, hiddenColumns)
    End Sub

    Public Sub FilterByDate()
        Dim subjectID As Integer = cmbsubject.SelectedValue
        Dim selectedDate As String = Guna2DateTimePicker1.Value.ToString("yyyy-MM-dd")
        Dim startTimeStr As String = startTime.Value.ToString("HH:mm:ss")
        Dim endTimeStr As String = endTime.Value.ToString("HH:mm:ss")

        Dim attendeeslogsquery As String = $"
        SELECT
            a.attendanceID,
            a.status AS 'Remarks',
            a.Date,
            CASE 
                WHEN a.TimeIn = '00:00:00' THEN '00:00:00' 
                ELSE DATE_FORMAT(a.TimeIn, '%h:%i %p') 
            END AS TimeIn,
            CASE 
                WHEN a.TimeOut = '00:00:00' THEN '00:00:00' 
                ELSE DATE_FORMAT(a.TimeOut, '%h:%i %p') 
            END AS TimeOut,
            st.studentID,
            CONCAT(st.firstname, ' ', st.middlename, ' ', st.lastname) AS 'Full Name',
            sec.sectionID,
            sec.Section,
            sy.schoolyrID
        FROM tbl_attendance a
        LEFT JOIN tbl_students st ON a.studentID = st.studentID
        LEFT JOIN tbl_gradelvl g ON st.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_sections sec ON a.sectionID = sec.sectionID
        LEFT JOIN tbl_subjects sub ON a.subjectID = sub.subjectID
        LEFT JOIN tbl_schoolyr sy ON a.schoolyrID = sy.schoolyrID
        WHERE sub.subjectID = {cmbsubject.SelectedValue}
      AND sy.schoolyrID = {yrID}
      AND a.Date = '{selectedDate}'
      AND a.status IN ('Absent', 'Present', 'Late')
      AND (
          a.status = 'Absent'
          OR (
              TIME(a.TimeIn) BETWEEN '{startTimeStr}' AND '{endTimeStr}'
              AND TIME(a.TimeOut) BETWEEN '{startTimeStr}' AND '{endTimeStr}'
          )
      )"

        Dim hiddenColumns As String() = {
        "attendanceID", "studentID", "sectionID", "schoolyrID"
    }

        ' Call the method using original expected parameters
        PopulateDataGridView(attendeeslogsquery, connection, dgvattendeeslogs, hiddenColumns)
    End Sub




    Private Sub dgvattendeeslogs_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvattendeeslogs.CellFormatting
        If e.ColumnIndex = dgvattendeeslogs.Columns("TimeIn").Index Or e.ColumnIndex = dgvattendeeslogs.Columns("TimeOut").Index Then
            If e.Value IsNot Nothing AndAlso e.Value.ToString() = "12:00 AM" Then
                e.Value = "00:00"
            End If
        End If
    End Sub

    Private Sub cmbsubject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbsubject.SelectedIndexChanged
        If cmbsubject.SelectedIndex <> -1 Then
            Attendees()
            FilterByDate()
        End If
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        FilterByDate()
    End Sub

    Public Function GetEmployeeName(empID As Integer) As String
        Dim EmployeeName As String = "N/A"
        Try
            OpenConnection()
            Using cmd As New MySqlCommand("
            SELECT CONCAT(firstname, ' ', middlename, ' ', lastname) AS EmployeeName
            FROM tbl_employee
            WHERE ID = @id AND status = 'Active'
            LIMIT 1;", connection)

                cmd.Parameters.AddWithValue("@id", empID)

                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    EmployeeName = result.ToString()
                End If
            End Using
        Catch ex As Exception
            ' You can log or display the error message if needed
        Finally
            CloseConnection()
        End Try
        Return EmployeeName
    End Function

End Class