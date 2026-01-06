Imports MySql.Data.MySqlClient
Public Class maintenancesched
    Public schedidentityID As Integer
    Public scheduleID As Integer
    Public GradeID As Integer
    Public sectionsID As Integer
    Public syID As Integer = GetActiveSchoolYear()
    Public break As Boolean

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtgrade.TextChanged, txtsection.TextChanged
        NotAllowed(sender)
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
            LIMIT 1;", connection)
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


    Private Sub maintenancesched_Load(sender As Object, e As EventArgs) Handles Me.Load
        PopulateComboBoxes()
        ValidateTime()
        Dim meridian As String = GetStoredMeridian(GradeID)
        If meridian <> "" Then
            Guna2HtmlLabel6.Text = meridian + " Class"
        End If
        txtgrade.ReadOnly = True
        txtsection.ReadOnly = True
        cmbsubject.SelectedIndex = -1
        cmbTeacher.SelectedIndex = -1
        Guna2HtmlLabel1.Text = "Section :"
        Guna2HtmlLabel2.Text = "Teacher :"
        Guna2HtmlLabel3.Text = "Subject :"
        Guna2HtmlLabel4.Text = "Grade Level :"
        Guna2HtmlLabel5.Text = "Day :"
        Label5.Text = "Start Time :"
        Label7.Text = "End Time :"
        Guna2HtmlLabel7.Text = "Academic Level :"
        txtacademic.ReadOnly = True
        txtacademic.Text = GetAcademicString()
        AutoAdjustTime()
        If break = True Then
            CheckBox1.Checked = True
            CheckBox1.Enabled = False
        End If
    End Sub

    Public Sub AutoAdjustTime()
        If startTime IsNot Nothing AndAlso endTime IsNot Nothing Then
            endTime.Value = startTime.Value.AddHours(1)
        Else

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
        CheckMonday.Checked = False
        CheckTuesday.Checked = False
        CheckWednesday.Checked = False
        CheckThursday.Checked = False
        CheckFriday.Checked = False
    End Sub

    Public Sub PopulateComboBoxes()
        Dim queryteacher As String = "SELECT ID, CONCAT(firstname,' ', middlename,' ', lastname) AS 'Teachers Name' 
                             FROM tbl_employee 
                             WHERE status = 'Active' 
                               AND position = 'Teacher' 
                             ORDER BY CONCAT(firstname,' ', middlename,' ', lastname) ASC"
        BindComboBox(cmbTeacher, queryteacher, "Teachers Name", "ID")

        Dim querysubject As String = $"SELECT subjectID, subject, gradelvlID 
        FROM tbl_subjects WHERE status = 'Active' AND gradelvlID = {GradeID} ORDER BY subject ASC"
        BindComboBox(cmbsubject, querysubject, "subject", "subjectID")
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

        If meridian = "AM" Then
            ' AM: 8:00 AM to 12:00 PM
            Dim minAM As DateTime = Date.Today.AddHours(8) ' 8:00 AM
            Dim maxAM As DateTime = Date.Today.AddHours(12) ' 12:00 PM

            startTime.MinDate = minAM
            startTime.MaxDate = maxAM
            endTime.MinDate = minAM
            endTime.MaxDate = maxAM

            If startTime.Value < minAM OrElse startTime.Value > maxAM Then
                startTime.Value = minAM
            End If

            If endTime.Value < minAM OrElse endTime.Value > maxAM Then
                endTime.Value = startTime.Value.AddHours(1)
            End If

        ElseIf meridian = "PM" Then
            ' PM: 12:00 PM to 5:00 PM
            Dim minPM As DateTime = Date.Today.AddHours(12) ' 12:00 PM
            Dim maxPM As DateTime = Date.Today.AddHours(17) ' 5:00 PM

            startTime.MinDate = minPM
            startTime.MaxDate = maxPM
            endTime.MinDate = minPM
            endTime.MaxDate = maxPM

            If startTime.Value < minPM OrElse startTime.Value > maxPM Then
                startTime.Value = minPM
            End If

            If endTime.Value < minPM OrElse endTime.Value > maxPM Then
                endTime.Value = startTime.Value.AddHours(1)
            End If
        End If

        ' Make sure endTime is always after startTime
        If startTime.Value >= endTime.Value Then
            endTime.Value = startTime.Value.AddHours(1)
        End If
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

        Dim updateQuery As String = $"UPDATE tbl_schedules SET status = @status WHERE schedIdentity = @schedIdentity"
        Dim updateParameters As MySqlParameter() = {
            New MySqlParameter("@status", "Inactive"),
            New MySqlParameter("@schedIdentity", schedidentityID)
        }

        Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

        If rowsAffected > 0 Then
            MessageBox.Show("Schedule deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            If DialogResult.OK Then
                ReloadData()
                ViewListOfSchedules.ViewSchedule()
                Me.Close()
                schedidentityID = 0
            End If
        Else
            MessageBox.Show("No records were deleted. Please check the schedule ID.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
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
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If CheckBox1.Checked = True Then
            AddBreaktime()
            Return
        End If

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


        Dim checkBoxDays() As CheckBox = {CheckMonday, CheckTuesday, CheckWednesday, CheckThursday, CheckFriday}
        Dim days() As String = {"Monday", "Tuesday", "Wednesday", "Thursday", "Friday"}

        If Not checkBoxDays.Any(Function(chk) chk.Checked) Then
            MessageBox.Show("Please select a day before proceeding!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        If cmbTeacher.SelectedValue Is Nothing OrElse cmbsubject.SelectedValue Is Nothing Then
            MessageBox.Show("Please complete all fields before saving.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Validate time values.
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

        Dim subjectTeacherConflictCount As Integer = Convert.ToInt32(ExecuteScalarQuery("
        SELECT COUNT(*) FROM tbl_schedules 
        WHERE sectionID = @sectionID
          AND subjectID = @subjectID
          AND ID <> @teacherID
          AND status = 'Active'
          AND schoolyrID = @sy",
        New MySqlParameter("@sectionID", sectionsID),
        New MySqlParameter("@subjectID", cmbsubject.SelectedValue),
        New MySqlParameter("@teacherID", cmbTeacher.SelectedValue),
        New MySqlParameter("@sy", syID)
    ))
        If subjectTeacherConflictCount > 0 Then
            MessageBox.Show("This subject is already assigned to another teacher for this section!", "Subject Teacher Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            OpenConnection()

            For i As Integer = 0 To checkBoxDays.Length - 1
                If checkBoxDays(i).Checked Then
                    Dim classDay As String = days(i)

                    Dim teacherConflictCount As Integer = Convert.ToInt32(ExecuteScalarQuery("
                    SELECT COUNT(*) FROM tbl_schedules
                    WHERE ID = @teacherID 
                      AND classday = @classday
                      AND @startTime < endTime
                      AND @endTime > startTime
                      AND status = 'Active'
                      AND schoolyrID = @sy",
                    New MySqlParameter("@teacherID", cmbTeacher.SelectedValue),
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

            Dim schedIdentity As Integer = GetNextSchedIdentity()
            Dim inserted As Boolean = False

            For i As Integer = 0 To checkBoxDays.Length - 1
                If checkBoxDays(i).Checked Then
                    Dim classDay As String = days(i)
                    ExecuteInsertQuery("
            INSERT INTO tbl_schedules (schedIdentity, gradelvlID, sectionID, ID, subjectID, startTime, endTime, classday, status, schoolyrID)
            VALUES (@schedIdentity, @gradelvlID, @sectionID, @ID, @subjectID, @startTime, @endTime, @classday, @status, @sy)",
            New MySqlParameter("@schedIdentity", schedIdentity),
            New MySqlParameter("@gradelvlID", GradeID),
            New MySqlParameter("@sectionID", sectionsID),
            New MySqlParameter("@ID", cmbTeacher.SelectedValue),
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

            If inserted = True Then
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

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If CheckBox1.Checked = True Then
            UpdateBreakTime()
            Return
        End If


        If PreventUpdate() Then
            MessageBox.Show("Updating is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim checkBoxDays() As CheckBox = {CheckMonday, CheckTuesday, CheckWednesday, CheckThursday, CheckFriday}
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
        If cmbTeacher.SelectedValue Is Nothing OrElse cmbsubject.SelectedValue Is Nothing Then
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
        If existingTeacher <> Convert.ToInt32(cmbTeacher.SelectedValue) Then changesDetected = True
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
            New MySqlParameter("@teacherID", cmbTeacher.SelectedValue),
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
                New MySqlParameter("@teacherID", cmbTeacher.SelectedValue),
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
                    insertCmd.Parameters.AddWithValue("@ID", cmbTeacher.SelectedValue)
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

    Dim btn As New Button

    Private Function HasRelatedRecords(scheduleID As Integer) As Boolean
        Dim relatedTables As New List(Of String)

        Dim query As String = "
        SELECT TABLE_NAME, COLUMN_NAME 
        FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE 
        WHERE REFERENCED_TABLE_NAME = 'tbl_schedules'
        AND REFERENCED_COLUMN_NAME = 'scheduleID'"

        OpenConnection()
        Dim cmd As New MySqlCommand(query, connection)
        Dim reader As MySqlDataReader = cmd.ExecuteReader()

        While reader.Read()
            relatedTables.Add(reader("TABLE_NAME").ToString())
        End While

        reader.Close()
        CloseConnection()

        For Each tableName In relatedTables
            If ExistsInTable(tableName, scheduleID) Then
                Return True '
            End If
        Next

        Return False
    End Function

    Private Function ExistsInTable(tableName As String, scheduleID As Integer) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM " & tableName & " WHERE scheduleID = @ID"

        OpenConnection()
        Dim cmd As New MySqlCommand(query, connection)
        cmd.Parameters.AddWithValue("@ID", scheduleID)

        Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
        CloseConnection()

        Return count > 0
    End Function

    Private Sub Guna2Button1_Click_1(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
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
            cmbsubject.DataSource = Nothing
            cmbTeacher.DataSource = Nothing
            cmbsubject.Enabled = False
            cmbTeacher.Enabled = False
            startTime.Enabled = False
            endTime.Enabled = False
        Else
            cmbsubject.Enabled = True
            startTime.Enabled = True
            endTime.Enabled = True
            cmbTeacher.Enabled = True
            PopulateComboBoxes()
        End If
    End Sub

    Public Sub AddBreaktime()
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

        Dim checkBoxDays() As CheckBox = {CheckMonday, CheckTuesday, CheckWednesday, CheckThursday, CheckFriday}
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
                    ' Use consistent parameter name @schoolyrID instead of @sy here.
                    Dim ConflictCount As Integer = Convert.ToInt32(ExecuteScalarQuery("
                    SELECT COUNT(*) FROM tbl_schedules
                    WHERE classday = @classday
                      AND status = 'Active'
                      AND schoolyrID = @schoolyrID
                      AND gradelvlID = @gradelvlID
                      AND sectionID = @sectionID
                      AND (
                            (@startTime < endTime AND @endTime > startTime)
                          )",
                    New MySqlParameter("@classday", classDay),
                    New MySqlParameter("@startTime", startTimeStr),
                    New MySqlParameter("@endTime", endTimeStr),
                    New MySqlParameter("@gradelvlID", GradeID),
                    New MySqlParameter("@sectionID", sectionsID),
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

        Dim checkBoxDays() As CheckBox = {CheckMonday, CheckTuesday, CheckWednesday, CheckThursday, CheckFriday}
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

End Class