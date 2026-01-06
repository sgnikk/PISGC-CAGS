Imports MySql.Data.MySqlClient
Public Class preschoolschedule
    Public schedidentityID As Integer
    Public syID As Integer = GetActiveSchoolYear()
    Public sectionsID As Integer
    Public GradeID As Integer
    Public scheduleID As Integer
    Public ProffesorID As Integer
    Public break As Boolean


    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub

    Public Function GetAcademicString() As String
        Dim academic As String = "N/A"
        Try
            OpenConnection()
            Using cmd As New MySqlCommand($"
            SELECT 
            a.academic
            FROM tbl_gradelvl g 
            LEFT JOIN tbl_academics a ON g.academicID = a.academicID
            WHERE g.status = 'Active' AND g.gradelvlID = {GradeID}
            LIMIT 1", connection)
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    academic = result.ToString()
                End If
            End Using
        Catch ex As Exception
            'MessageBox.Show("Error fetching school year: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
        Return academic
    End Function

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtgrade.TextChanged, txtsection.TextChanged, txtTeacher.TextChanged
        NotAllowed(sender)
    End Sub

    Private Sub preschoolschedule_Load(sender As Object, e As EventArgs) Handles Me.Load
                Guna2HtmlLabel7.Text = "Academic Level :"
        Dim meridian As String = GetStoredMeridian(GradeID)
        If meridian <> "" Then
            Guna2HtmlLabel6.Text = meridian + " Class"
        End If
        PopulateComboBoxes()
        ValidateTime()
        cmbsubject.SelectedIndex = -1
        Guna2HtmlLabel1.Text = "Section :"
        Guna2HtmlLabel2.Text = "Teacher :"
        Guna2HtmlLabel3.Text = "Subject :"
        Guna2HtmlLabel4.Text = "Grade Level :"
        Label5.Text = "Start Time :"
        Label7.Text = "End Time :"
        txtTeacher.Text = GetTeacherName(sectionsID, GradeID)
        GetSectionName(sectionsID, GradeID)
        txtgrade.ReadOnly = True
        txtTeacher.ReadOnly = True
        txtacademic.ReadOnly = True
        txtsection.ReadOnly = True
        txtacademic.Text = GetAcademicString()
        If break = True Then
            CheckBox1.Checked = True
            CheckBox1.Enabled = False
        End If
    End Sub
    Private Sub ReloadData()
        For Each ctrl As Control In Form1.MainPanel.Controls
            If TypeOf ctrl Is maintenancepanel Then
                Dim panel As maintenancepanel = CType(ctrl, maintenancepanel)
                panel.DisplayData()
                Exit For
            End If
        Next
    End Sub

    Public Function GetStoredMeridian(lvlID As Integer) As String
        Dim result As String = ""
        Dim conn As New MySqlConnection(connectionstring)
        Dim cmd As New MySqlCommand("SELECT meridian FROM tbl_gradelvl WHERE gradelvlID = @gradelvlID", conn)
        cmd.Parameters.AddWithValue("@gradelvlID", lvlID)

        Try
            conn.Open()
            Dim reader As MySqlDataReader = cmd.ExecuteReader()
            If reader.Read() Then
                result = reader("meridian").ToString()
            Else
                'MessageBox.Show("No record found.")
            End If
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try

        Return result
    End Function

    Public Sub PopulateComboBoxes()
        BindComboBox(cmbsubject, $"
        SELECT
            g.grade AS 'Level',
            s.subjectID, 
            s.subject,
            g.gradelvlID,
            a.academicID 
        FROM tbl_subjects s
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID 
        WHERE s.status = 'Active' 
            AND g.gradelvlID = {GradeID}
            AND LOWER(a.academic) NOT LIKE LOWER('e%')
        ORDER BY LEFT(g.grade, 1) DESC, CAST(SUBSTRING_INDEX(g.grade, ' ', -1) AS UNSIGNED) ASC;", "subject", "subjectID")
    End Sub

    Public Function GetTeacherID(sectionsID As Integer, GradeID As Integer) As Integer
        Dim teacherID As Integer = -1
        Dim query As String = "SELECT e.ID FROM tbl_sections s " &
                          "JOIN tbl_employee e ON s.ID = e.ID " &
                          "JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID " &
                          "WHERE s.status = 'Active' AND s.sectionID = @sectionsID AND g.gradelvlID = @GradeID"

        Using conn As New MySqlConnection(connectionstring),
          cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@sectionsID", sectionsID)
            cmd.Parameters.AddWithValue("@GradeID", GradeID)

            Try
                conn.Open()
                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing Then teacherID = Convert.ToInt32(result)
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End Using

        Return teacherID
    End Function

    Public Function GetTeacherName(sectionID As Integer, gradeID As Integer) As String
        Dim teacherName As String = "Not Found"
        Dim query As String = "SELECT CONCAT(e.firstname, ' ', e.lastname) AS Adviser " &
                          "FROM tbl_sections s " &
                          "JOIN tbl_employee e ON s.ID = e.ID " &
                          "JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID " &
                          "WHERE s.status = 'Active' AND s.sectionID = @sectionID AND g.gradelvlID = @gradeID"

        Using conn As New MySqlConnection(connectionstring),
          cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@sectionID", sectionID)
            cmd.Parameters.AddWithValue("@gradeID", gradeID)

            Try
                conn.Open()
                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing Then teacherName = result.ToString()
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End Using

        Return teacherName
    End Function

    Public Sub GetSectionName(sectionID As Integer, gradeID As Integer)
        Dim query As String = "SELECT s.sectionID, s.section AS 'section', s.gradelvlID, g.grade AS 'Grade', CONCAT(e.firstname, ' ', e.lastname) AS Adviser " &
                          "FROM tbl_sections s " &
                          "JOIN tbl_employee e ON s.ID = e.ID " &
                          "JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID " &
                          "WHERE s.status = 'Active' AND s.sectionID = @sectionID AND g.gradelvlID = @gradeID"

        Using connection As New MySqlConnection(connectionstring)
            Try
                Using command As New MySqlCommand(query, connection)
                    command.Parameters.AddWithValue("@sectionID", sectionID)
                    command.Parameters.AddWithValue("@gradeID", gradeID)

                    connection.Open()

                    Using reader As MySqlDataReader = command.ExecuteReader()
                        If reader.HasRows Then
                            reader.Read()
                            txtgrade.Text = reader("Grade").ToString
                            txtsection.Text = reader("section").ToString
                        End If
                    End Using
                End Using
            Catch ex As Exception
                ' Handle any potential errors
                MessageBox.Show("Error: " & ex.Message)
            End Try
        End Using
    End Sub



    Private Function CheckConflict(query As String, params As Object()) As Boolean
        Using cmd As New MySqlCommand(query, connection)
            For i As Integer = 0 To params.Length - 1 Step 2
                cmd.Parameters.AddWithValue(params(i).ToString(), params(i + 1))
            Next
            Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
        End Using
    End Function

    Private Sub starttime_ValueChanged(sender As Object, e As EventArgs) Handles startTime.ValueChanged
        ValidateTime()
    End Sub

    Private Sub endtime_ValueChanged(sender As Object, e As EventArgs) Handles endTime.ValueChanged
        ValidateTime()
    End Sub

    Public Sub ValidateTime()
        Dim meridian As String = GetStoredMeridian(GradeID)

        ' Set format with AM/PM
        startTime.Format = DateTimePickerFormat.Custom
        endTime.Format = DateTimePickerFormat.Custom
        startTime.CustomFormat = "hh:mm tt"
        endTime.CustomFormat = "hh:mm tt"

        ' Use time up/down spinner (no calendar)
        startTime.ShowUpDown = True
        endTime.ShowUpDown = True

        Dim minTime As DateTime
        Dim maxTime As DateTime

        If meridian = "AM" Then
            ' AM: 8:00 AM to 12:00 PM
            minTime = Date.Today.AddHours(8) ' 8:00 AM
            maxTime = Date.Today.AddHours(12) ' 12:00 PM
        ElseIf meridian = "PM" Then
            ' PM: 12:00 PM to 5:00 PM
            minTime = Date.Today.AddHours(12) ' 12:00 PM
            maxTime = Date.Today.AddHours(17) ' 5:00 PM
        Else
            ' Default range in case meridian is not recognized
            minTime = Date.Today.AddHours(8)
            maxTime = Date.Today.AddHours(17)
        End If

        ' Set limits first
        startTime.MinDate = minTime
        startTime.MaxDate = maxTime
        endTime.MinDate = minTime
        endTime.MaxDate = maxTime

        ' Clamp values within range
        If startTime.Value < minTime OrElse startTime.Value > maxTime Then
            startTime.Value = minTime
        End If

        If endTime.Value < minTime OrElse endTime.Value > maxTime Then
            endTime.Value = startTime.Value.AddHours(1)

            ' Prevent exceeding maxTime
            If endTime.Value > maxTime Then
                endTime.Value = maxTime
            End If
        End If

        If startTime.Value >= endTime.Value Then
            Dim proposedEnd = startTime.Value.AddHours(1)
            endTime.Value = If(proposedEnd <= maxTime, proposedEnd, maxTime)
        End If
    End Sub





#Region "Preserve"
    Public Function GetExistingSchedIdentity(gradelvlID As Object, sectionID As Object, teacherID As Object, subjectID As Object, startTimeStr As String, endTimeStr As String) As Integer?
        Dim query As String = "
        SELECT schedIdentity 
        FROM tbl_schedules 
        WHERE gradelvlID = @gradelvlID 
          AND sectionID = @sectionID 
          AND ID = @teacherID 
          AND subjectID = @subjectID 
          AND startTime = @startTime 
          AND endTime = @endTime
        LIMIT 1"
        Dim result As Object = ExecuteScalarQuery(query,
                      New MySqlParameter("@gradelvlID", gradelvlID),
                      New MySqlParameter("@sectionID", sectionID),
                      New MySqlParameter("@teacherID", teacherID),
                      New MySqlParameter("@subjectID", subjectID),
                      New MySqlParameter("@startTime", startTimeStr),
                      New MySqlParameter("@endTime", endTimeStr))
        If result IsNot Nothing AndAlso Not IsDBNull(result) Then
            Return Convert.ToInt32(result)
        Else
            Return Nothing
        End If
    End Function

    Public Function GetNextSchedIdentity() As Integer
        Dim query As String = "SELECT MAX(schedIdentity) + 1 FROM tbl_schedules"
        Dim result As Object = ExecuteScalarQuery(query)
        If result IsNot Nothing AndAlso Not IsDBNull(result) Then
            Return Convert.ToInt32(result)
        Else
            Return 1
        End If
    End Function
    'teacher has 

    Public Sub InsertFunction()
        Dim teacherID As Integer = GetTeacherID(sectionsID, GradeID)

        If PreventUpdate() Then
            If Not IsAllowedToUpdateOrDeactivate() Then
                MessageBox.Show("Adding a new schedule is not allowed because the school year is ongoing.",
                            "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If

        Dim checkBoxDays() As CheckBox = {Monday, Tuesday, Wednesday, Thursday, Friday}
        Dim days() As String = {"Monday", "Tuesday", "Wednesday", "Thursday", "Friday"}

        ' Validate day selection.
        If Not checkBoxDays.Any(Function(chk) chk.Checked) Then
            MessageBox.Show("Please select a day before proceeding!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validate required combo boxes.
        If cmbsubject.SelectedValue Is Nothing Then
            MessageBox.Show("Please complete all fields before saving.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validate time values.
        If startTime.Value >= endTime.Value Then
            MessageBox.Show("Start time must be earlier than end time.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Calculate start, end, and duration.
        Dim start As TimeSpan = TimeSpan.FromMinutes(Math.Floor(startTime.Value.TimeOfDay.TotalMinutes))
        Dim endT As TimeSpan = TimeSpan.FromMinutes(Math.Floor(endTime.Value.TimeOfDay.TotalMinutes))
        Dim duration As TimeSpan = If(endT < start, (TimeSpan.FromHours(24) - start) + endT, endT - start)

        ' Allow only 30 minutes or 1 hour classes.
        If duration <> TimeSpan.FromMinutes(30) AndAlso duration <> TimeSpan.FromHours(1) Then
            MessageBox.Show("Class duration must be either 30 minutes or 1 hour only.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Standardize time format WITHOUT seconds.
        Dim startTimeStr As String = startTime.Value.ToString("HH:mm")
        Dim endTimeStr As String = endTime.Value.ToString("HH:mm")

        Dim minTime As TimeSpan = TimeSpan.Zero
        Dim maxTime As TimeSpan = TimeSpan.Zero
        Try
            OpenConnection()
            Using cmd As New MySqlCommand("SELECT start_time, end_time FROM tbl_classhours LIMIT 1", connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim dbStartTime As DateTime, dbEndTime As DateTime
                        If DateTime.TryParse(reader("start_time").ToString(), dbStartTime) Then
                            minTime = dbStartTime.TimeOfDay
                        End If
                        If DateTime.TryParse(reader("end_time").ToString(), dbEndTime) Then
                            maxTime = dbEndTime.TimeOfDay
                        End If
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error retrieving class hours: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        Finally
            CloseConnection()
        End Try

        ' Validate that selected times are within allowed class hours.
        If start < minTime OrElse endT > maxTime Then
            Dim formattedMinTime As String = DateTime.Today.Add(minTime).ToString("hh:mm tt")
            Dim formattedMaxTime As String = DateTime.Today.Add(maxTime).ToString("hh:mm tt")
            MessageBox.Show($"Class time must be within {formattedMinTime} - {formattedMaxTime}", "Time Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            OpenConnection()

            ' Loop through each selected day and perform conflict checks.
            For i As Integer = 0 To checkBoxDays.Length - 1
                If checkBoxDays(i).Checked Then
                    Dim classDay As String = days(i)

                    ' Check teacher conflict.
                    Dim teacherConflictCount As Integer = Convert.ToInt32(ExecuteScalarQuery("
                    SELECT COUNT(*) FROM tbl_schedules
                    WHERE ID = @teacherID 
                      AND classday = @classday
                      AND @startTime < endTime
                      AND @endTime > startTime
                      AND status = 'Active'
                      AND schoolyrID = @sy",
                    New MySqlParameter("@teacherID", teacherID),
                    New MySqlParameter("@classday", classDay),
                    New MySqlParameter("@startTime", startTimeStr),
                    New MySqlParameter("@endTime", endTimeStr),
                    New MySqlParameter("@sy", syID)
                ))
                    If teacherConflictCount > 0 Then
                        MessageBox.Show($"This teacher already has a schedule that overlaps on {classDay}!", "Scheduling Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If

                    ' Check section conflict.
                    Dim sectionConflictCount As Integer = Convert.ToInt32(ExecuteScalarQuery("
                    SELECT COUNT(*) FROM tbl_schedules 
                    WHERE sectionID = @sectionID 
                      AND classday = @classday
                      AND @startTime < endTime
                      AND @endTime > startTime
                      AND status = 'Active'
                      AND schoolyrID = @sy",
                    New MySqlParameter("@sectionID", sectionsID),
                    New MySqlParameter("@classday", classDay),
                    New MySqlParameter("@startTime", startTimeStr),
                    New MySqlParameter("@endTime", endTimeStr),
                    New MySqlParameter("@sy", syID)
                ))
                    If sectionConflictCount > 0 Then
                        MessageBox.Show($"This section already has a class scheduled on {classDay}!", "Section Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If

                    ' Check subject conflict for the same section on the same day.
                    ' Note: This check now ignores time, so if the subject is already scheduled on the same day, it won't allow another entry.
                    Dim subjectPerDayCount As Integer = Convert.ToInt32(ExecuteScalarQuery("
                    SELECT COUNT(*) FROM tbl_schedules 
                    WHERE sectionID = @sectionID
                      AND classday = @classday
                      AND subjectID = @subjectID
                      AND status = 'Active'
                      AND schoolyrID = @sy",
                    New MySqlParameter("@sectionID", sectionsID),
                    New MySqlParameter("@classday", classDay),
                    New MySqlParameter("@subjectID", cmbsubject.SelectedValue),
                    New MySqlParameter("@sy", syID)
                ))
                    If subjectPerDayCount > 0 Then
                        MessageBox.Show($"This subject is already scheduled for this section on {classDay}!", "Subject Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End If
            Next

            ' Always generate a new schedule identity to avoid duplicate key issues.
            Dim schedIdentity As Integer = GetNextSchedIdentity()

            ' Insert the new schedule record for each selected day.
            Dim inserted As Boolean = False
            For i As Integer = 0 To checkBoxDays.Length - 1
                If checkBoxDays(i).Checked Then
                    Dim classDay As String = days(i)

                    ' Insert the schedule into tbl_schedules
                    ExecuteInsertQuery("
            INSERT INTO tbl_schedules (schedIdentity, gradelvlID, sectionID, ID, subjectID, startTime, endTime, classday, status, schoolyrID)
            VALUES (@schedIdentity, @gradelvlID, @sectionID, @ID, @subjectID, @startTime, @endTime, @classday, @status, @sy)",
                        New MySqlParameter("@schedIdentity", schedIdentity),
                        New MySqlParameter("@gradelvlID", GradeID),
                        New MySqlParameter("@sectionID", sectionsID),
                        New MySqlParameter("@ID", teacherID),
                        New MySqlParameter("@subjectID", cmbsubject.SelectedValue),
                        New MySqlParameter("@startTime", startTimeStr),
                        New MySqlParameter("@endTime", endTimeStr),
                        New MySqlParameter("@classday", classDay),
                        New MySqlParameter("@status", "Active"),
                        New MySqlParameter("@sy", syID)
                    )
                    inserted = True
                End If
            Next

            ' If no class days were selected, show a warning message.
            If inserted = False Then
                MessageBox.Show("Please select at least one class day.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Fetch student statuses filtered by 'Pending' or 'Assigned'
            Dim studentStatus As New Dictionary(Of Integer, String)
            Dim fetchStatusQuery As String = "
            SELECT studentID, status 
            FROM tblenrolled 
            WHERE sectionID = @sectionID 
              AND gradelvlID = @gradelvlID 
              AND schoolyrID = @schoolyrID
              AND status IN ('Pending', 'Assigned')"
            Using fetchCmd As New MySqlCommand(fetchStatusQuery, connection)
                fetchCmd.Parameters.AddWithValue("@sectionID", sectionsID)
                fetchCmd.Parameters.AddWithValue("@gradelvlID", GradeID)
                fetchCmd.Parameters.AddWithValue("@schoolyrID", syID)
                Using reader As MySqlDataReader = fetchCmd.ExecuteReader()
                    While reader.Read()
                        Dim studentID As Integer = Convert.ToInt32(reader("studentID"))
                        Dim status As String = reader("status").ToString()
                        studentStatus(studentID) = status
                    End While
                End Using
            End Using

            For Each student In studentStatus
                Dim studentID As Integer = student.Key
                Dim status As String = student.Value

                Dim insertEnrollQuery As String = "
                INSERT INTO tblenrolled (studentID, scheduleID, sectionID, gradelvlID, schoolyrID, status)
                SELECT @studentID, s.scheduleID, @sectionID, @gradelvlID, @schoolyrID, @status
                FROM tbl_schedules s
                WHERE s.schedIdentity = @schedIdentity
                  AND s.gradelvlID = @gradelvlID 
                  AND s.sectionID = @sectionID 
                  AND s.schoolyrID = @schoolyrID"
                Using insertEnrollCmd As New MySqlCommand(insertEnrollQuery, connection)
                    insertEnrollCmd.Parameters.AddWithValue("@studentID", studentID)
                    insertEnrollCmd.Parameters.AddWithValue("@sectionID", sectionsID)
                    insertEnrollCmd.Parameters.AddWithValue("@gradelvlID", GradeID)
                    insertEnrollCmd.Parameters.AddWithValue("@schoolyrID", syID)
                    insertEnrollCmd.Parameters.AddWithValue("@status", status)
                    insertEnrollCmd.Parameters.AddWithValue("@schedIdentity", schedIdentity)
                    insertEnrollCmd.ExecuteNonQuery()
                End Using
            Next

            MessageBox.Show("Schedule added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadData()
            ViewListOfSchedules.ViewSchedule()
            schedidentityID = 0


        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred while saving: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub




    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If PreventUpdate() Then
            MessageBox.Show("Deleting is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If CheckIfExist(schedidentityID) Then
            MessageBox.Show("Schedule is already enrolled and cannot be deleted.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim updateQuery As String = "UPDATE tbl_schedules SET status = @status WHERE schedIdentity = @schedIdentity AND schoolyrID = @syID"
        Dim updateParameters As MySqlParameter() = {
        New MySqlParameter("@status", "Inactive"),
        New MySqlParameter("@schedIdentity", schedidentityID),
        New MySqlParameter("@syID", GetActiveSchoolYear)
    }

        Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

        If rowsAffected <> -1 Then
            If rowsAffected > 0 Then
                MessageBox.Show("Schedule Deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                If DialogResult.OK Then
                    ReloadData()
                    ViewListOfSchedules.ViewSchedule()
                    schedidentityID = 0
                    Me.Close()
                End If
            Else
                MessageBox.Show("No records were Deleted. Please check the schedule ID.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        End If
    End Sub



    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If CheckBox1.Checked Then
            AddBreakTime()
            Return
        End If
        If GetActiveSchoolYear() = 0 Then
            MessageBox.Show("You cannot add a schedule because there is no active school year.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        ViewListOfSchedules.ViewSchedule()
        InsertFunction()
    End Sub


    Private Function GetScheduleIDs(schedIdentity As String) As List(Of Integer)
        Dim scheduleIDs As New List(Of Integer)()

        Try
            Dim query As String = "SELECT scheduleID FROM tbl_schedules WHERE schedIdentity = @schedidentity AND schoolyrID = @syID"
            Using conn As New MySqlConnection(connectionstring)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@schedidentity", schedIdentity)
                    cmd.Parameters.AddWithValue("@syID", GetActiveSchoolYear)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            scheduleIDs.Add(Convert.ToInt32(reader("scheduleID")))
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try

        Return scheduleIDs
    End Function

    Public Function CheckIfExist(schedIdentity As String) As Boolean
        Dim scheduleIDs As List(Of Integer) = GetScheduleIDs(schedIdentity)

        Try
            Using conn As New MySqlConnection(connectionstring)
                conn.Open()

                For Each scheduleID As Integer In scheduleIDs
                    Dim query As String = "SELECT COUNT(*) FROM tblenrolled WHERE scheduleID = @scheduleID AND schoolyrID = @syID"
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@scheduleID", scheduleID)
                        cmd.Parameters.AddWithValue("@syID", GetActiveSchoolYear())

                        Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                        If count > 0 Then
                            Return True
                        End If
                    End Using
                Next
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try

        Return False
    End Function

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If CheckBox1.Checked Then
            UpdateBreakTime()
            Return
        End If

        Dim teacherID As Integer = GetTeacherID(sectionsID, GradeID)

        If PreventUpdate() Then
            MessageBox.Show("Updating is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim checkBoxDays() As CheckBox = {Monday, Tuesday, Wednesday, Thursday, Friday}
        Dim days() As String = {"Monday", "Tuesday", "Wednesday", "Thursday", "Friday"}
        Dim selectedDays As New List(Of String)

        Dim start As TimeSpan = TimeSpan.FromMinutes(Math.Floor(startTime.Value.TimeOfDay.TotalMinutes))
        Dim endT As TimeSpan = TimeSpan.FromMinutes(Math.Floor(endTime.Value.TimeOfDay.TotalMinutes))
        Dim duration As TimeSpan = If(endT < start, (TimeSpan.FromHours(24) - start) + endT, endT - start)

        ' Allow only 30 minutes or 1 hour classes.
        If duration <> TimeSpan.FromMinutes(30) AndAlso duration <> TimeSpan.FromHours(1) Then
            MessageBox.Show("Class duration must be either 30 minutes or 1 hour only.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Gather selected days
        For i As Integer = 0 To checkBoxDays.Length - 1
            If checkBoxDays(i).Checked Then
                selectedDays.Add(days(i))
            End If
        Next

        If selectedDays.Count = 0 Then
            MessageBox.Show("Please select at least one day!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validate required combo boxes.
        If cmbsubject.SelectedValue Is Nothing Then
            MessageBox.Show("Please complete all fields before saving.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Ensure start time is earlier than end time.
        If startTime.Value >= endTime.Value Then
            MessageBox.Show("Start time must be earlier than end time.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Format new start and end times in HH:mm format (no seconds).
        Dim newStart As String = startTime.Value.ToString("HH:mm")
        Dim newEnd As String = endTime.Value.ToString("HH:mm")

        ' -------------------------
        ' Fetch Existing Schedule
        ' -------------------------
        Dim existingDays As New List(Of String)
        Dim existingStartTime As String = ""
        Dim existingEndTime As String = ""
        Dim existingGradeLvl As Integer = -1
        Dim existingSection As Integer = -1
        Dim existingTeacher As Integer = -1
        Dim existingSubject As Integer = -1

        Try
            OpenConnection()
            Dim checkQuery As String = "
            SELECT classday, startTime, endTime, gradelvlID, sectionID, ID, subjectID
            FROM tbl_schedules
            WHERE schedIdentity = @schedIdentity
        "

            Using cmd As New MySqlCommand(checkQuery, connection)
                cmd.Parameters.AddWithValue("@schedIdentity", schedidentityID)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim dayStr As String = reader("classday").ToString()
                        If Not existingDays.Contains(dayStr) Then
                            existingDays.Add(dayStr)
                        End If

                        existingStartTime = reader("startTime").ToString()
                        existingEndTime = reader("endTime").ToString()
                        existingGradeLvl = Convert.ToInt32(reader("gradelvlID"))
                        existingSection = Convert.ToInt32(reader("sectionID"))
                        existingTeacher = Convert.ToInt32(reader("ID"))
                        existingSubject = Convert.ToInt32(reader("subjectID"))
                    End While
                End Using
            End Using
            CloseConnection()

        Catch ex As Exception
            MessageBox.Show("Error fetching current schedule: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            CloseConnection()
            Return
        End Try

        existingDays.Sort()
        selectedDays.Sort()

        ' Convert existing times to HH:mm to compare with newStart/newEnd
        Dim dt As DateTime
        Dim formattedExistingStart As String = If(DateTime.TryParse(existingStartTime, dt), dt.ToString("HH:mm"), existingStartTime)
        Dim formattedExistingEnd As String = If(DateTime.TryParse(existingEndTime, dt), dt.ToString("HH:mm"), existingEndTime)

        ' Check if anything changed
        Dim changesDetected As Boolean = False
        If Not existingDays.SequenceEqual(selectedDays) Then changesDetected = True
        If formattedExistingStart <> newStart Then changesDetected = True
        If formattedExistingEnd <> newEnd Then changesDetected = True
        If existingGradeLvl <> Convert.ToInt32(GradeID) Then changesDetected = True
        If existingSection <> Convert.ToInt32(sectionsID) Then changesDetected = True
        If existingTeacher <> Convert.ToInt32(teacherID) Then changesDetected = True
        If existingSubject <> Convert.ToInt32(cmbsubject.SelectedValue) Then changesDetected = True

        If Not changesDetected Then
            MessageBox.Show("No changes were made to the schedule.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' -------------------------
        ' NEW GLOBAL VALIDATION: Ensure only one teacher is assigned for the given subject for the section
        ' -------------------------
        Dim subjectTeacherConflictCount As Integer = Convert.ToInt32(ExecuteScalarQuery("
        SELECT COUNT(*) FROM tbl_schedules 
        WHERE sectionID = @sectionID
          AND subjectID = @subjectID
          AND ID <> @teacherID
          AND schedIdentity <> @currentSched
          AND status = 'Active'
          AND schoolyrID = @sy",
            New MySqlParameter("@sectionID", sectionsID),
            New MySqlParameter("@subjectID", cmbsubject.SelectedValue),
            New MySqlParameter("@teacherID", teacherID),
            New MySqlParameter("@currentSched", schedidentityID),
            New MySqlParameter("@sy", syID)
        ))
        If subjectTeacherConflictCount > 0 Then
            MessageBox.Show("This subject is already assigned to another teacher for this section!", "Subject Teacher Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' -------------------------
        ' NEW CONFLICT VALIDATIONS per selected day
        ' -------------------------
        For Each classDay In selectedDays

            ' 1) Teacher conflict (time overlap).
            Dim teacherConflictCount As Integer = Convert.ToInt32(ExecuteScalarQuery("
            SELECT COUNT(*) FROM tbl_schedules
            WHERE ID = @teacherID
              AND classday = @classday
              AND schedIdentity <> @currentSched
              AND @startTime < endTime
              AND @endTime > startTime
              AND status = 'Active'
              AND schoolyrID = @sy",
                New MySqlParameter("@teacherID", teacherID),
                New MySqlParameter("@classday", classDay),
                New MySqlParameter("@currentSched", schedidentityID),
                New MySqlParameter("@startTime", newStart),
                New MySqlParameter("@endTime", newEnd),
                New MySqlParameter("@sy", syID)
            ))
            If teacherConflictCount > 0 Then
                MessageBox.Show($"This teacher already has a schedule that overlaps on {classDay}!", "Scheduling Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' 2) Section conflict (time overlap).
            Dim sectionConflictCount As Integer = Convert.ToInt32(ExecuteScalarQuery("
            SELECT COUNT(*) FROM tbl_schedules
            WHERE sectionID = @sectionID
              AND classday = @classday
              AND schedIdentity <> @currentSched
              AND @startTime < endTime
              AND @endTime > startTime
              AND status = 'Active'
              AND schoolyrID = @sy",
                New MySqlParameter("@sectionID", sectionsID),
                New MySqlParameter("@classday", classDay),
                New MySqlParameter("@currentSched", schedidentityID),
                New MySqlParameter("@startTime", newStart),
                New MySqlParameter("@endTime", newEnd),
                New MySqlParameter("@sy", syID)
            ))
            If sectionConflictCount > 0 Then
                MessageBox.Show($"This section already has a class scheduled on {classDay}!", "Section Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' 3) Subject conflict for the same day (no time overlap needed).
            Dim subjectConflictCount As Integer = Convert.ToInt32(ExecuteScalarQuery("
            SELECT COUNT(*) FROM tbl_schedules
            WHERE sectionID = @sectionID
              AND classday = @classday
              AND subjectID = @subjectID
              AND schedIdentity <> @currentSched
              AND status = 'Active'
              AND schoolyrID = @sy",
                New MySqlParameter("@sectionID", sectionsID),
                New MySqlParameter("@classday", classDay),
                New MySqlParameter("@subjectID", cmbsubject.SelectedValue),
                New MySqlParameter("@currentSched", schedidentityID),
                New MySqlParameter("@sy", syID)
            ))
            If subjectConflictCount > 0 Then
                MessageBox.Show($"This subject is already scheduled for this section on {classDay}!", "Subject Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        Next

        ' Confirm update
        If MessageBox.Show("Are you sure you want to update this schedule?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        ' -------------------------
        ' PERFORM UPDATE
        ' -------------------------
        Try
            OpenConnection()
            Dim transaction As MySqlTransaction = connection.BeginTransaction()

            ' Delete old schedule from tbl_schedules
            Dim deleteQuery As String = "DELETE FROM tbl_schedules WHERE schedIdentity = @schedIdentity"
            Using deleteCmd As New MySqlCommand(deleteQuery, connection, transaction)
                deleteCmd.Parameters.AddWithValue("@schedIdentity", schedidentityID)
                deleteCmd.ExecuteNonQuery()
            End Using

            ' Insert new schedule into tbl_schedules
            Dim insertQuery As String = "
        INSERT INTO tbl_schedules (
            schedIdentity,
            gradelvlID,
            sectionID,
            ID,
            subjectID,
            startTime,
            endTime,
            status,
            classday,
            schoolyrID
        )
        VALUES (
            @schedIdentity,
            @gradelvlID,
            @sectionID,
            @ID,
            @subjectID,
            @startTime,
            @endTime,
            'Active',
            @classday,
            @sy
        )
    "

            ' Insert schedule for each class day
            For Each classDay In selectedDays
                Using insertCmd As New MySqlCommand(insertQuery, connection, transaction)
                    insertCmd.Parameters.AddWithValue("@schedIdentity", schedidentityID)
                    insertCmd.Parameters.AddWithValue("@gradelvlID", GradeID)
                    insertCmd.Parameters.AddWithValue("@sectionID", sectionsID)
                    insertCmd.Parameters.AddWithValue("@ID", teacherID)
                    insertCmd.Parameters.AddWithValue("@subjectID", cmbsubject.SelectedValue)
                    insertCmd.Parameters.AddWithValue("@startTime", newStart)
                    insertCmd.Parameters.AddWithValue("@endTime", newEnd)
                    insertCmd.Parameters.AddWithValue("@classday", classDay)
                    insertCmd.Parameters.AddWithValue("@sy", syID)
                    insertCmd.ExecuteNonQuery()
                End Using
            Next

            ' Fetch studentID and status from tblenrolled
            Dim studentStatus As New Dictionary(Of Integer, String)
            Dim fetchStatusQuery As String = "SELECT studentID, status FROM tblenrolled WHERE sectionID = @sectionID AND gradelvlID = @gradelvlID AND schoolyrID = @schoolyrID"
            Using fetchCmd As New MySqlCommand(fetchStatusQuery, connection, transaction)
                fetchCmd.Parameters.AddWithValue("@sectionID", sectionsID)
                fetchCmd.Parameters.AddWithValue("@gradelvlID", GradeID)
                fetchCmd.Parameters.AddWithValue("@schoolyrID", syID)
                Using reader As MySqlDataReader = fetchCmd.ExecuteReader()
                    While reader.Read()
                        Dim studentID As Integer = Convert.ToInt32(reader("studentID"))
                        Dim status As String = reader("status").ToString()
                        studentStatus(studentID) = status
                    End While
                End Using
            End Using

            ' Insert new scheduleID into tblenrolled while keeping the correct status
            For Each student In studentStatus
                Dim studentID As Integer = student.Key
                Dim status As String = student.Value

                Dim insertEnrollQuery As String = "
            INSERT INTO tblenrolled (studentID, scheduleID, sectionID, gradelvlID, schoolyrID, status)
            SELECT @studentID, s.scheduleID, @sectionID, @gradelvlID, @schoolyrID, @status
            FROM tbl_schedules s
            WHERE s.gradelvlID = @gradelvlID AND s.sectionID = @sectionID AND s.schoolyrID = @schoolyrID
            ON DUPLICATE KEY UPDATE scheduleID = s.scheduleID, status = @status
        "
                Using insertEnrollCmd As New MySqlCommand(insertEnrollQuery, connection, transaction)
                    insertEnrollCmd.Parameters.AddWithValue("@studentID", studentID)
                    insertEnrollCmd.Parameters.AddWithValue("@sectionID", sectionsID)
                    insertEnrollCmd.Parameters.AddWithValue("@gradelvlID", GradeID)
                    insertEnrollCmd.Parameters.AddWithValue("@schoolyrID", syID)
                    insertEnrollCmd.Parameters.AddWithValue("@status", status)
                    insertEnrollCmd.ExecuteNonQuery()
                End Using
            Next

            ' Delete schedules from tblenrolled that no longer exist in tbl_schedules
            Dim deleteMissingSchedulesQuery As String = "
            DELETE FROM tblenrolled 
            WHERE scheduleID NOT IN (SELECT scheduleID FROM tbl_schedules)"
            Using deleteMissingCmd As New MySqlCommand(deleteMissingSchedulesQuery, connection, transaction)
                deleteMissingCmd.ExecuteNonQuery()
            End Using


            Dim deleteNullQuery As String = "
            DELETE FROM tblenrolled 
            WHERE studentID IS NULL OR scheduleID IS NULL OR sectionID IS NULL OR gradelvlID IS NULL OR schoolyrID IS NULL"
            Using deleteNullCmd As New MySqlCommand(deleteNullQuery, connection, transaction)
                deleteNullCmd.ExecuteNonQuery()
            End Using

            ' Commit transaction
            transaction.Commit()
            MessageBox.Show("Schedule updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            If DialogResult.OK Then
                ReloadData()
                ViewListOfSchedules.ViewSchedule()
                Me.Close()
                schedidentityID = 0
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred while updating: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try

    End Sub

    Public Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        ApplyCheckBox1State()
        Dim meridian As String = GetStoredMeridian(GradeID)

        startTime.CustomFormat = "hh:mm tt"
        endTime.CustomFormat = "hh:mm tt"

        startTime.ShowUpDown = True
        endTime.ShowUpDown = True

        If meridian = "AM" Then
            startTime.Value = DateTime.Parse("10:00 AM")
            endTime.Value = DateTime.Parse("10:30 AM")
        ElseIf meridian = "PM" Then
            startTime.Value = DateTime.Parse("02:30 PM")
            endTime.Value = DateTime.Parse("03:00 PM")
        End If
    End Sub


    Public Sub ApplyCheckBox1State()
        If CheckBox1.Checked Then
            startTime.Enabled = False
            endTime.Enabled = False

            cmbsubject.DataSource = Nothing
            cmbsubject.Enabled = False

        Else
            startTime.Enabled = True
            endTime.Enabled = True

            btnUpdate.Visible = True
            btnDelete.Visible = True
            cmbsubject.Enabled = True
            PopulateComboBoxes()
        End If
    End Sub



#Region "BreakTime"

    Public Sub AddBreakTime()
        If GetActiveSchoolYear() = 0 Then
            MessageBox.Show("You cannot add a schedule because there is no active school year.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If PreventUpdate() Then
            If Not IsAllowedToUpdateOrDeactivate() Then
                MessageBox.Show("Adding a new schedule is not allowed because the school year is ongoing.",
                            "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If

        Dim checkBoxDays() As CheckBox = {Monday, Tuesday, Wednesday, Thursday, Friday}
        Dim days() As String = {"Monday", "Tuesday", "Wednesday", "Thursday", "Friday"}

        If Not checkBoxDays.Any(Function(chk) chk.Checked) Then
            MessageBox.Show("Please select a day before proceeding!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If startTime.Value >= endTime.Value Then
            MessageBox.Show("Start time must be earlier than end time.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim start As TimeSpan = TimeSpan.FromMinutes(Math.Floor(startTime.Value.TimeOfDay.TotalMinutes))
        Dim endT As TimeSpan = TimeSpan.FromMinutes(Math.Floor(endTime.Value.TimeOfDay.TotalMinutes))
        Dim duration As TimeSpan = If(endT < start, (TimeSpan.FromHours(24) - start) + endT, endT - start)

        If duration < TimeSpan.FromMinutes(30) OrElse duration > TimeSpan.FromHours(1) Then
            MessageBox.Show("Class duration must be between 30 minutes and 1 hour.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim startTimeStr As String = startTime.Value.ToString("HH:mm")
        Dim endTimeStr As String = endTime.Value.ToString("HH:mm")

        Dim minTime As TimeSpan = TimeSpan.Zero
        Dim maxTime As TimeSpan = TimeSpan.Zero
        Try
            OpenConnection()
            Using cmd As New MySqlCommand("SELECT start_time, end_time FROM tbl_classhours LIMIT 1", connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim dbStartTime As DateTime, dbEndTime As DateTime
                        If DateTime.TryParse(reader("start_time").ToString(), dbStartTime) Then
                            minTime = dbStartTime.TimeOfDay
                        End If
                        If DateTime.TryParse(reader("end_time").ToString(), dbEndTime) Then
                            maxTime = dbEndTime.TimeOfDay
                        End If
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error retrieving class hours: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        Finally
            CloseConnection()
        End Try

        If start < minTime OrElse endT > maxTime Then
            Dim formattedMinTime As String = DateTime.Today.Add(minTime).ToString("hh:mm tt")
            Dim formattedMaxTime As String = DateTime.Today.Add(maxTime).ToString("hh:mm tt")
            MessageBox.Show($"Class time must be within {formattedMinTime} - {formattedMaxTime}", "Time Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            OpenConnection()

            For i As Integer = 0 To checkBoxDays.Length - 1
                If checkBoxDays(i).Checked Then
                    Dim classDay As String = days(i)
                    Dim ConflictCount As Integer = Convert.ToInt32(ExecuteScalarQuery("
                    SELECT COUNT(*) FROM tbl_schedules 
                    WHERE classday = @classday AND status = 'Active' 
                    AND gradelvlID = @gradelvlID AND sectionID = @sectionID
                    AND schoolyrID = @schoolyrID
                    AND ((@startTime < endTime AND @endTime > startTime))",
                    New MySqlParameter("@classday", classDay),
                    New MySqlParameter("@startTime", startTimeStr),
                    New MySqlParameter("@gradelvlID", GradeID),
                    New MySqlParameter("@sectionID", sectionsID),
                    New MySqlParameter("@endTime", endTimeStr),
                    New MySqlParameter("@schoolyrID", syID)
                ))
                    If ConflictCount > 0 Then
                        MessageBox.Show($"There is a conflict schedule that overlaps on {classDay}!", "Scheduling Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End If
            Next

            Dim schedIdentity As Integer = GetNextSchedIdentity()
            Dim inserted As Boolean = False

            For i As Integer = 0 To checkBoxDays.Length - 1
                If checkBoxDays(i).Checked Then
                    Dim classDay As String = days(i)
                    ExecuteInsertQuery("
                    INSERT INTO tbl_schedules (schedIdentity, gradelvlID, sectionID, classday, startTime, endTime, status, schoolyrID, isBreak)
                    VALUES (@schedIdentity, @gradelvlID, @sectionID, @classDay, @startTime, @endTime, @status, @schoolyrID, @isBreak)",
                    New MySqlParameter("@schedIdentity", schedIdentity),
                    New MySqlParameter("@gradelvlID", GradeID),
                    New MySqlParameter("@sectionID", sectionsID),
                    New MySqlParameter("@classDay", classDay),
                    New MySqlParameter("@startTime", startTimeStr),
                    New MySqlParameter("@endTime", endTimeStr),
                    New MySqlParameter("@status", "Active"),
                    New MySqlParameter("@schoolyrID", syID),
                    New MySqlParameter("@isBreak", 1)
                )
                    inserted = True
                End If
            Next

            If inserted = False Then
                MessageBox.Show("Please select at least one class day.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim studentStatus As New Dictionary(Of Integer, String)
            Dim fetchStatusQuery As String = "
            SELECT studentID, status 
            FROM tblenrolled 
            WHERE sectionID = @sectionID 
              AND gradelvlID = @gradelvlID 
              AND schoolyrID = @schoolyrID
              AND status IN ('Pending', 'Assigned')"
            Using fetchCmd As New MySqlCommand(fetchStatusQuery, connection)
                fetchCmd.Parameters.AddWithValue("@sectionID", sectionsID)
                fetchCmd.Parameters.AddWithValue("@gradelvlID", GradeID)
                fetchCmd.Parameters.AddWithValue("@schoolyrID", syID)
                Using reader As MySqlDataReader = fetchCmd.ExecuteReader()
                    While reader.Read()
                        Dim studentID As Integer = Convert.ToInt32(reader("studentID"))
                        Dim status As String = reader("status").ToString()
                        studentStatus(studentID) = status
                    End While
                End Using
            End Using

            For Each student In studentStatus
                Dim studentID As Integer = student.Key
                Dim status As String = student.Value

                Dim insertEnrollQuery As String = "
                INSERT INTO tblenrolled (studentID, scheduleID, sectionID, gradelvlID, schoolyrID, status)
                SELECT @studentID, s.scheduleID, @sectionID, @gradelvlID, @schoolyrID, @status
                FROM tbl_schedules s
                WHERE s.schedIdentity = @schedIdentity
                  AND s.gradelvlID = @gradelvlID 
                  AND s.sectionID = @sectionID 
                  AND s.schoolyrID = @schoolyrID
                ON DUPLICATE KEY UPDATE status = @status"

                Using insertEnrollCmd As New MySqlCommand(insertEnrollQuery, connection)
                    insertEnrollCmd.Parameters.AddWithValue("@studentID", studentID)
                    insertEnrollCmd.Parameters.AddWithValue("@sectionID", sectionsID)
                    insertEnrollCmd.Parameters.AddWithValue("@gradelvlID", GradeID)
                    insertEnrollCmd.Parameters.AddWithValue("@schoolyrID", syID)
                    insertEnrollCmd.Parameters.AddWithValue("@status", status)
                    insertEnrollCmd.Parameters.AddWithValue("@schedIdentity", schedIdentity)
                    insertEnrollCmd.ExecuteNonQuery()
                End Using
            Next

            If inserted Then
                MessageBox.Show("Schedule added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ReloadData()
                ViewListOfSchedules.ViewSchedule()
                schedidentityID = 0
            Else
                MessageBox.Show("Please select at least one class day.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred while saving: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    Public Sub UpdateBreakTime()
        If PreventUpdate() Then
            MessageBox.Show("Updating is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If schedidentityID = 0 Then
            MessageBox.Show("No Schedule to update.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim checkBoxDays() As CheckBox = {Monday, Tuesday, Wednesday, Thursday, Friday}
        Dim days() As String = {"Monday", "Tuesday", "Wednesday", "Thursday", "Friday"}
        Dim selectedDays As New List(Of String)

        Dim start As TimeSpan = TimeSpan.FromMinutes(Math.Floor(startTime.Value.TimeOfDay.TotalMinutes))
        Dim endT As TimeSpan = TimeSpan.FromMinutes(Math.Floor(endTime.Value.TimeOfDay.TotalMinutes))
        Dim duration As TimeSpan = If(endT < start, (TimeSpan.FromHours(24) - start) + endT, endT - start)

        If duration <> TimeSpan.FromMinutes(30) AndAlso duration <> TimeSpan.FromHours(1) Then
            MessageBox.Show("Class duration must be either 30 minutes or 1 hour only.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        For i As Integer = 0 To checkBoxDays.Length - 1
            If checkBoxDays(i).Checked Then
                selectedDays.Add(days(i))
            End If
        Next

        If selectedDays.Count = 0 Then
            MessageBox.Show("Please select at least one day!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If startTime.Value >= endTime.Value Then
            MessageBox.Show("Start time must be earlier than end time.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim newStart As String = startTime.Value.ToString("HH:mm")
        Dim newEnd As String = endTime.Value.ToString("HH:mm")

        ' -------------------------
        ' Fetch Existing Schedule
        ' -------------------------
        Dim existingDays As New List(Of String)
        Dim existingStartTime As String = ""
        Dim existingEndTime As String = ""
        Dim existingGradeLvl As Integer = -1
        Dim existingSection As Integer = -1

        Using conn As New MySqlConnection(connectionstring)
            conn.Open()
            Dim checkQuery As String = "
            SELECT classday, startTime, endTime, gradelvlID, sectionID
            FROM tbl_schedules
            WHERE schedIdentity = @schedIdentity"
            Using cmd As New MySqlCommand(checkQuery, conn)
                cmd.Parameters.AddWithValue("@schedIdentity", schedidentityID)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim dayStr As String = reader("classday").ToString()
                        If Not existingDays.Contains(dayStr) Then
                            existingDays.Add(dayStr)
                        End If
                        existingStartTime = reader("startTime").ToString()
                        existingEndTime = reader("endTime").ToString()
                        existingGradeLvl = Convert.ToInt32(reader("gradelvlID"))
                        existingSection = Convert.ToInt32(reader("sectionID"))
                    End While
                End Using
            End Using
            conn.Close()
        End Using

        existingDays.Sort()
        selectedDays.Sort()

        Dim dt As DateTime
        Dim formattedExistingStart As String = If(DateTime.TryParse(existingStartTime, dt), dt.ToString("HH:mm"), existingStartTime)
        Dim formattedExistingEnd As String = If(DateTime.TryParse(existingEndTime, dt), dt.ToString("HH:mm"), existingEndTime)

        Dim changesDetected As Boolean = False
        If Not existingDays.SequenceEqual(selectedDays) Then changesDetected = True
        If formattedExistingStart <> newStart Then changesDetected = True
        If formattedExistingEnd <> newEnd Then changesDetected = True
        If existingGradeLvl <> Convert.ToInt32(GradeID) Then changesDetected = True
        If existingSection <> Convert.ToInt32(sectionsID) Then changesDetected = True

        If Not changesDetected Then
            MessageBox.Show("No changes were made to the schedule.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        ' -------------------------
        ' Check for time overlap in same grade level and section
        ' -------------------------
        For Each classDay As String In selectedDays
            Dim overlapQuery As String = "
            SELECT COUNT(*) FROM tbl_schedules
            WHERE classday = @classDay
              AND gradelvlID = @gradeID
              AND sectionID = @sectionID
              AND schoolyrID = @schoolyrID
              AND schedIdentity <> @currentSched
              AND status = 'Active'
              AND (
                    (@startTime < endTime AND @endTime > startTime)
                  )"
            Dim conflictCount As Integer = Convert.ToInt32(ExecuteScalarQuery(overlapQuery,
                New MySqlParameter("@classDay", classDay),
                New MySqlParameter("@gradeID", GradeID),
                New MySqlParameter("@sectionID", sectionsID),
                New MySqlParameter("@schoolyrID", syID),
                New MySqlParameter("@startTime", newStart),
                New MySqlParameter("@endTime", newEnd),
                New MySqlParameter("@currentSched", schedidentityID)
            ))

            If conflictCount > 0 Then
                MessageBox.Show($"The selected time overlaps with another schedule in Grade {GradeID} Section {sectionsID} on {classDay}.", "Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        Next

        ' -------------------------
        ' Confirm and perform update
        ' -------------------------
        If MessageBox.Show("Are you sure you want to update this schedule?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If

        Try
            Using conn As New MySqlConnection(connectionstring)
                conn.Open()
                Using transaction = conn.BeginTransaction()

                    ' Delete old schedules
                    Dim deleteQuery As String = "DELETE FROM tbl_schedules WHERE schedIdentity = @schedIdentity"
                    Using deleteCmd As New MySqlCommand(deleteQuery, conn, transaction)
                        deleteCmd.Parameters.AddWithValue("@schedIdentity", schedidentityID)
                        deleteCmd.ExecuteNonQuery()
                    End Using

                    Dim newSchedIdentity As Integer = GetNextSchedIdentity()
                    Dim isBreak As Boolean = CheckBox1.Checked

                    ' Insert new schedules
                    Dim insertQuery As String = "
                    INSERT INTO tbl_schedules (schedIdentity, gradelvlID, sectionID, classday, startTime, endTime, status, schoolyrID, isBreak)
                    VALUES (@schedIdentity, @gradelvlID, @sectionID, @classDay, @startTime, @endTime, @status, @schoolyrID, @isBreak)"
                    For Each classDay As String In selectedDays
                        Using insertCmd As New MySqlCommand(insertQuery, conn, transaction)
                            insertCmd.Parameters.AddWithValue("@schedIdentity", newSchedIdentity)
                            insertCmd.Parameters.AddWithValue("@gradelvlID", GradeID)
                            insertCmd.Parameters.AddWithValue("@sectionID", sectionsID)
                            insertCmd.Parameters.AddWithValue("@classDay", classDay)
                            insertCmd.Parameters.AddWithValue("@startTime", newStart)
                            insertCmd.Parameters.AddWithValue("@endTime", newEnd)
                            insertCmd.Parameters.AddWithValue("@status", "Active")
                            insertCmd.Parameters.AddWithValue("@schoolyrID", syID)
                            insertCmd.Parameters.AddWithValue("@isBreak", isBreak)
                            insertCmd.ExecuteNonQuery()
                        End Using
                    Next

                    Dim studentStatus As New Dictionary(Of Integer, String)
                    Dim fetchStatusQuery As String = "
                    SELECT studentID, status 
                    FROM tblenrolled 
                    WHERE sectionID = @sectionID 
                      AND gradelvlID = @gradelvlID 
                      AND schoolyrID = @schoolyrID"
                    Using fetchCmd As New MySqlCommand(fetchStatusQuery, conn, transaction)
                        fetchCmd.Parameters.AddWithValue("@sectionID", sectionsID)
                        fetchCmd.Parameters.AddWithValue("@gradelvlID", GradeID)
                        fetchCmd.Parameters.AddWithValue("@schoolyrID", syID)
                        Using reader As MySqlDataReader = fetchCmd.ExecuteReader()
                            While reader.Read()
                                Dim studentID As Integer = Convert.ToInt32(reader("studentID"))
                                Dim status As String = reader("status").ToString()
                                studentStatus(studentID) = status
                            End While
                        End Using
                    End Using

                    For Each student In studentStatus
                        Dim insertEnrollQuery As String = "
                        INSERT INTO tblenrolled (studentID, scheduleID, sectionID, gradelvlID, schoolyrID, status)
                        SELECT @studentID, s.scheduleID, @sectionID, @gradelvlID, @schoolyrID, @status
                        FROM tbl_schedules s
                        WHERE s.schedIdentity = @schedIdentity
                          AND s.gradelvlID = @gradelvlID 
                          AND s.sectionID = @sectionID 
                          AND s.schoolyrID = @schoolyrID
                        ON DUPLICATE KEY UPDATE scheduleID = s.scheduleID, status = @status"
                        Using insertEnrollCmd As New MySqlCommand(insertEnrollQuery, conn, transaction)
                            insertEnrollCmd.Parameters.AddWithValue("@studentID", student.Key)
                            insertEnrollCmd.Parameters.AddWithValue("@sectionID", sectionsID)
                            insertEnrollCmd.Parameters.AddWithValue("@gradelvlID", GradeID)
                            insertEnrollCmd.Parameters.AddWithValue("@schoolyrID", syID)
                            insertEnrollCmd.Parameters.AddWithValue("@status", student.Value)
                            insertEnrollCmd.Parameters.AddWithValue("@schedIdentity", newSchedIdentity)
                            insertEnrollCmd.ExecuteNonQuery()
                        End Using
                    Next

                    Dim deleteMissingSchedulesQuery As String = "
                    DELETE FROM tblenrolled 
                    WHERE scheduleID NOT IN (SELECT scheduleID FROM tbl_schedules)"
                    Using deleteMissingCmd As New MySqlCommand(deleteMissingSchedulesQuery, conn, transaction)
                        deleteMissingCmd.ExecuteNonQuery()
                    End Using

                    Dim deleteNullQuery As String = "
                    DELETE FROM tblenrolled 
                    WHERE studentID IS NULL OR scheduleID IS NULL OR sectionID IS NULL OR gradelvlID IS NULL OR schoolyrID IS NULL"
                    Using deleteNullCmd As New MySqlCommand(deleteNullQuery, conn, transaction)
                        deleteNullCmd.ExecuteNonQuery()
                    End Using

                    transaction.Commit()
                End Using
                conn.Close()
            End Using

            MessageBox.Show("Schedule updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadData()
            ViewListOfSchedules.ViewSchedule()
            Me.Close()
            schedidentityID = 0

        Catch ex As Exception
            MessageBox.Show("An error occurred while updating: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub








#End Region








#End Region

End Class