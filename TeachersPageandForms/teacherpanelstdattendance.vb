Imports MySql.Data.MySqlClient
Public Class teacherpanelstdattendance

    Public lvlID As Integer
    Public section As Integer
    Public SubjectsID As Integer
    Public SubjectName As String
    Public syID As Integer = GetActiveSchoolYear()
    Public teacherID As Integer = teacherdashoard.TeacherID

    Private Sub teacherpanelstdattendance_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2DateTimePicker1.Value = DateTime.Now
        Attendees()
        DisplayStudent()
        Dim button As New DataGridViewButtonColumn()
        button.HeaderText = "Action"
        button.Name = "View Attendance"
        button.Text = "View Attendance"
        button.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        button.Width = 150
        button.UseColumnTextForButtonValue = True
        dgvliststudent.Columns.Add(button)
        Guna2HtmlLabel6.Text = "Teacher :"
        Guna2HtmlLabel2.Text = "Subject :"
        Guna2HtmlLabel8.Text = "Teacher :"
        Guna2HtmlLabel5.Text = "Subject :"
        Guna2HtmlLabel1.Text = TeacherName()
        Guna2HtmlLabel7.Text = TeacherName()
    End Sub

    Public Function TeacherName() As String
        Dim teacherNames As String = ""

        Try
            OpenConnection()
            Dim cmdgetname As New MySqlCommand("SELECT CONCAT(firstname, ' ', middlename, ' ', lastname) AS Teacher FROM tbl_employee WHERE ID = @teacherID", connection)
            cmdgetname.Parameters.AddWithValue("@teacherID", teacherID)

            Dim reader As MySqlDataReader = cmdgetname.ExecuteReader()

            If reader.Read() Then
                teacherNames = reader("Teacher").ToString()
            End If

            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error fetching teacher name: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try

        Return teacherNames
    End Function





    Public Sub DisplayStudent()
        Dim enrolledquery As String = $"
        SELECT 
            e.enrolledID,
            s.studentID,
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', s.middlename, ' ', s.lastname) AS 'Student Name',
            g.grade AS 'Grade',
            g.gradelvlID AS 'lvlID',
            sec.section AS 'Section',
            CONCAT(
                CASE 
                    WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                    WHEN t.gender = 'Female' THEN CONCAT('Mrs. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                    ELSE CONCAT(t.firstname, ' ', t.middlename, ' ', t.lastname)
                END
            ) AS 'Teacher',
            sched.scheduleID,
            sec.sectionID,
            sub.subjectID,
            sy.schoolyrID
        FROM tblenrolled e
        LEFT JOIN tbl_students s ON e.studentID = s.studentID
        LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
        LEFT JOIN tbl_subjects sub ON sched.subjectID = sub.subjectID
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_sections sec ON sched.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON sec.ID = t.ID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        WHERE g.gradelvlID = {lvlID} AND sec.sectionID = {section} AND sub.subjectID = {SubjectsID}
        AND sy.schoolyrID = {syID} AND e.status = 'Assigned'
        GROUP BY s.studentID
        ORDER BY s.lastname ASC"
        Dim hiddenColumns As String() = {
            "enrolledID", "studentID", "scheduleID", "sectionID", "schoolyrID", "lvlID", "subjectID", "Teacher"
        }
        PopulateDataGridView(enrolledquery, connection, dgvliststudent, hiddenColumns)
    End Sub

    Private Sub dgvliststudent_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvliststudent.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvliststudent.Rows.Count OrElse e.ColumnIndex < 0 Then Exit Sub
        Dim columnName As String = dgvliststudent.Columns(e.ColumnIndex).Name
        Dim selectedrow = dgvliststudent.Rows(e.RowIndex)

        Dim studentID As Integer = If(IsDBNull(selectedrow.Cells("studentID").Value), 0, CInt(selectedrow.Cells("studentID").Value))
        Dim lvelID As Integer = If(IsDBNull(selectedrow.Cells("lvlID").Value), 0, CInt(selectedrow.Cells("lvlID").Value))
        If columnName = "View Attendance" Then
            Dim StudentName As String = If(IsDBNull(selectedrow.Cells("Student Name").Value), String.Empty, selectedrow.Cells("Student Name").Value.ToString())
            If studentID > 0 Then
                StdAttdnceSummary.subjectID = SubjectsID
                StdAttdnceSummary.Guna2HtmlLabel4.Text = StudentName
                StdAttdnceSummary.StudentID = studentID
                StdAttdnceSummary.levelID = lvelID
                StdAttdnceSummary.Show()
            End If
        End If
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Me.Close()
    End Sub



    Private Sub Guna2Button4_Click(sender As Object, e As EventArgs) Handles Guna2Button4.Click
        MarkAbsent()
    End Sub
    Public Sub MarkAbsent()
        Dim currentDate As Date = Date.Today
        Dim currentTimeLine As String = DateTime.Now.ToString("HH:mm:ss")
        Dim currentDay As String = DateTime.Now.DayOfWeek.ToString()
        Dim hasInserted As Boolean = False

        If syID = 0 Then
            MessageBox.Show("Invalid school year ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Try
            If connection.State = ConnectionState.Closed Then
                OpenConnection()
            End If

            Using cmd As New MySqlCommand("SELECT COUNT(*) FROM (" &
                      "SELECT s.studentID FROM tblenrolled e " &
                      "LEFT JOIN tbl_students s ON e.studentID = s.studentID " &
                      "LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID " &
                      "LEFT JOIN tbl_subjects sub ON sched.subjectID = sub.subjectID " &
                      "LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID " &
                      "LEFT JOIN tbl_sections sec ON sched.sectionID = sec.sectionID " &
                      "LEFT JOIN tbl_employee t ON sec.ID = t.ID " &
                      "LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID " &
                      "WHERE g.gradelvlID = @lvlID " &
                      "AND sec.sectionID = @section " &
                      "AND sub.subjectID = @SubjectsID " &
                      "AND sy.schoolyrID = @syID " &
                      "AND e.status = 'Assigned'" &
                      "GROUP BY s.studentID) AS Count;", connection)
                cmd.Parameters.AddWithValue("@lvlID", lvlID)
                cmd.Parameters.AddWithValue("@section", section)
                cmd.Parameters.AddWithValue("@SubjectsID", SubjectsID)
                cmd.Parameters.AddWithValue("@syID", syID)

                Dim studentCount As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                If studentCount = 0 Then
                    MessageBox.Show("There are no students enrolled in this subject.")
                    Return
                End If
            End Using


            ' Check if there is a schedule for today
            Dim scheduleExists As Integer = 0
            Using checkScheduleCmd As New MySqlCommand("SELECT COUNT(*) FROM tbl_schedules 
            WHERE subjectID = @subjectID AND sectionID = @sectionID AND classDay = @currentDay AND schoolyrID = @syID", connection)
                checkScheduleCmd.Parameters.AddWithValue("@subjectID", SubjectsID)
                checkScheduleCmd.Parameters.AddWithValue("@sectionID", section)
                checkScheduleCmd.Parameters.AddWithValue("@currentDay", currentDay)
                checkScheduleCmd.Parameters.AddWithValue("@syID", syID)
                scheduleExists = Convert.ToInt32(checkScheduleCmd.ExecuteScalar())
            End Using

            If scheduleExists = 0 Then
                MessageBox.Show("No schedule found for today. Attendance cannot be recorded.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Retrieve the end time of the subject
            Dim endTime As String = ""
            Using cmd As New MySqlCommand("SELECT endTime FROM tbl_schedules WHERE subjectID = @subjectID AND sectionID = @sectionID AND schoolyrID = @syID", connection)
                cmd.Parameters.AddWithValue("@subjectID", SubjectsID)
                cmd.Parameters.AddWithValue("@sectionID", section)
                cmd.Parameters.AddWithValue("@syID", syID)
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing Then
                    endTime = result.ToString()
                End If
            End Using

            ' Ensure absences can only be recorded after the subject's end time
            If String.IsNullOrEmpty(endTime) OrElse TimeSpan.Parse(currentTimeLine) < TimeSpan.Parse(endTime) Then
                MessageBox.Show("Absences can only be recorded after the subject's end time.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Get student list
            Dim studentList As New List(Of Integer)
            Using cmd As New MySqlCommand("SELECT studentID FROM tblenrolled WHERE sectionID = @sectionID AND schoolyrID = @syID", connection)
                cmd.Parameters.AddWithValue("@sectionID", section)
                cmd.Parameters.AddWithValue("@syID", syID)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        studentList.Add(reader("studentID"))
                    End While
                End Using
            End Using

            ' Mark absences
            Dim allMarked As Boolean = True
            For Each studentID In studentList
                Dim attendanceExists As Integer = 0
                Using checkCmd As New MySqlCommand("SELECT COUNT(*) FROM tbl_attendance 
                WHERE studentID = @studentID AND subjectID = @subjectID 
                AND sectionID = @sectionID AND Date = @date", connection)
                    checkCmd.Parameters.AddWithValue("@studentID", studentID)
                    checkCmd.Parameters.AddWithValue("@subjectID", SubjectsID)
                    checkCmd.Parameters.AddWithValue("@sectionID", section)
                    checkCmd.Parameters.AddWithValue("@date", currentDate)
                    attendanceExists = Convert.ToInt32(checkCmd.ExecuteScalar())
                End Using

                If attendanceExists = 0 Then
                    allMarked = False
                    Using insertCmd As New MySqlCommand("INSERT INTO tbl_attendance 
                    (studentID, subjectID, sectionID, Date, TimeIn, TimeOut, status, schoolyrID)
                    VALUES (@studentID, @subjectID, @sectionID, @date, '00:00:00', '00:00:00', 'Absent', @schoolyrID)", connection)
                        insertCmd.Parameters.AddWithValue("@studentID", studentID)
                        insertCmd.Parameters.AddWithValue("@subjectID", SubjectsID)
                        insertCmd.Parameters.AddWithValue("@sectionID", section)
                        insertCmd.Parameters.AddWithValue("@date", currentDate)
                        insertCmd.Parameters.AddWithValue("@schoolyrID", syID)
                        insertCmd.ExecuteNonQuery()
                        hasInserted = True
                    End Using
                End If
            Next

            If allMarked Then
                MessageBox.Show("All students have already been marked as absent for today.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Attendees()
            ElseIf hasInserted Then
                MessageBox.Show("Absent students have been successfully recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                RecordAbsent()
                Attendees()
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    Public Sub RecordAbsent()
        Dim currentDate As Date = Date.Today

        If connection.State = ConnectionState.Closed Then
            connection.Open()
        End If

        Dim cmdGetStudents As New MySqlCommand("SELECT s.studentID FROM tblenrolled e
        LEFT JOIN tbl_students s ON e.studentID = s.studentID
        LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
        LEFT JOIN tbl_sections sec ON sched.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON sec.ID = t.ID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        WHERE t.ID = @teacherID AND sec.sectionID = @sectionID AND sy.schoolyrID = @syID AND e.status = 'Assigned'
        GROUP BY s.studentID", connection)
        cmdGetStudents.Parameters.AddWithValue("@teacherID", teacherID)
        cmdGetStudents.Parameters.AddWithValue("@sectionID", section)
        cmdGetStudents.Parameters.AddWithValue("@syID", syID)
        Dim studentList As New List(Of Integer)
        Using reader As MySqlDataReader = cmdGetStudents.ExecuteReader()
            While reader.Read()
                studentList.Add(Convert.ToInt32(reader("studentID")))
            End While
        End Using
        connection.Close()

        For Each studentID As Integer In studentList
            If connection.State = ConnectionState.Closed Then
                connection.Open()
            End If

            Dim cmdCheckAttendance As New MySqlCommand("SELECT COUNT(*) FROM tbl_attendanceSummary 
                                                    WHERE studentID = @studentID AND Date = @Date", connection)
            cmdCheckAttendance.Parameters.AddWithValue("@studentID", studentID)
            cmdCheckAttendance.Parameters.AddWithValue("@Date", currentDate)

            Dim count As Integer = Convert.ToInt32(cmdCheckAttendance.ExecuteScalar())
            connection.Close()

            If count = 0 Then
                Dim insertParams As MySqlParameter() = {
                New MySqlParameter("@status", "Absent"),
                New MySqlParameter("@Date", currentDate),
                New MySqlParameter("@studentID", studentID),
                New MySqlParameter("@schoolyrID", syID),
                New MySqlParameter("@sectionID", section)
            }
                ExecuteInsertQuery("INSERT INTO tbl_attendanceSummary (status, Date, studentID, schoolyrID, sectionID) 
                                VALUES (@status, @Date, @studentID, @schoolyrID, @sectionID)", insertParams)
            End If
        Next
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        recordattendanceform.subjID = SubjectsID
        recordattendanceform.levelID = lvlID
        recordattendanceform.sectionID = section
        recordattendanceform.subjName = SubjectName
        recordattendanceform.Show()
    End Sub
    Public Sub Attendees()
        Dim selectedDate As String = Guna2DateTimePicker1.Value.ToString("yyyy-MM-dd")

        Dim attendeeslogsquery As String = $"
        SELECT
            a.attendanceID,
            CONCAT(st.firstname, ' ', st.middlename, ' ', st.lastname) AS 'Full Name',
            DATE_FORMAT(a.TimeIn, '%h:%i %p') AS TimeIn,   
            DATE_FORMAT(a.TimeOut, '%h:%i %p') AS TimeOut,
            a.Date,
            a.status AS 'Remarks',
            st.studentID,
            sec.sectionID,
            sec.section,
            sy.schoolyrID
        FROM tbl_attendance a
        LEFT JOIN tbl_students st ON a.studentID = st.studentID
		LEFT JOIN tbl_gradelvl g ON st.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_sections sec ON a.sectionID = sec.sectionID
        LEFT JOIN tbl_subjects sub ON a.subjectID = sub.subjectID
        LEFT JOIN tbl_schoolyr sy ON a.schoolyrID = sy.schoolyrID
		WHERE sec.sectionID = {section} AND sub.subjectID = {SubjectsID} AND g.gradelvlID = {lvlID} AND sy.schoolyrID = {syID} AND a.Date = '{selectedDate}'"
        Dim hiddenColumns As String() = {
            "attendanceID", "studentID", "sectionID", "section", "schoolyrID"
        }
        PopulateDataGridView(attendeeslogsquery, connection, dgvattendancerecord, hiddenColumns)
    End Sub
    Private Sub dgvattendancerecord_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvattendancerecord.CellFormatting
        If e.ColumnIndex = dgvattendancerecord.Columns("TimeIn").Index Or e.ColumnIndex = dgvattendancerecord.Columns("TimeOut").Index Then
            If e.Value IsNot Nothing AndAlso e.Value.ToString() = "12:00 AM" Then
                e.Value = "00:00"
            End If
        End If
    End Sub

    Private Sub Guna2DateTimePicker1_ValueChanged(sender As Object, e As EventArgs) Handles Guna2DateTimePicker1.ValueChanged
        Attendees()
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        Attendees()
        DisplayStudent()
    End Sub
End Class