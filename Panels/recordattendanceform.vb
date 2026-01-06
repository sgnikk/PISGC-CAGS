Imports DPUruNet
Imports DPUruNet.Constants
Imports MySql.Data.MySqlClient
Imports System.Net


Public Class recordattendanceform
    Public levelID As Integer = teacherpanelstdattendance.lvlID
    Public subjID As Integer = teacherpanelstdattendance.SubjectsID
    Public sectionID As Integer = teacherpanelstdattendance.section

    Private Const DPFJ_PROBABILITY_ONE As Integer = &H7FFFFFFF
    Public teacherID As Integer = teacherdashoard.TeacherID
    Dim studentId As Integer
    Dim fullname As String
    Dim GradeLevel As String
    Dim studentNumber As String
    Dim Section As String

    Dim ip As String = GetActiveIPAddress()
    Public subjName As String
    Public syID As Integer = GetActiveSchoolYear()

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtlog.TextChanged, txtstudentnumber.TextChanged
        NotAllowed(sender)
    End Sub

    Public Function IsAllowToRecordAttendance() As Boolean
        Dim currentDate As Date = Date.Now.Date
        Try
            If connection.State = ConnectionState.Closed Then OpenConnection()

            Dim query As String = "SELECT COUNT(*) FROM tbl_schoolyr WHERE startyr <= @currentDate AND endyr >= @currentDate AND status = 'Active'"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.Add("@currentDate", MySqlDbType.Date).Value = currentDate
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                Return count > 0
            End Using

        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return False
    End Function

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Me.Close()
    End Sub
    Private Sub txtstudentnumber_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtstudentnumber.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub txtstudentnumber_Leave(sender As Object, e As EventArgs) Handles txtstudentnumber.Leave
        ValidatesInputNumber(txtstudentnumber)
    End Sub

    Private Sub recordattendanceform_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2HtmlLabel1.Text = "Student Number:"
        Guna2HtmlLabel2.Text = "Student Name:"
        Guna2HtmlLabel3.Text = "Grade Level:"
        Guna2HtmlLabel4.Text = "Section:"
        Guna2HtmlLabel5.Text = "Subject:"
        Guna2HtmlLabel6.Text = "Time In:"
        lblsubject.Text = subjName
        txtlog.ReadOnly = True
        txtlog.Multiline = True
        txtstudentnumber.MaxLength = 6

        Try
            AssignSelectedToCurrentReader()
            If selectedreader Is Nothing Then
                SendMessage(Action.SendMessage, "No reader selected")
                Return
            End If

            GetStoredEnrollmentsFromDatabase()
            SendMessage(Action.SendMessage, "Place the finger on the reader")

            If Not OpenReader() OrElse Not StartCaptureAsync(AddressOf OnCaptured) Then
                SendMessage(Action.SendMessage, "Error initializing reader")
            End If
        Catch ex As Exception
            SendMessage(Action.SendMessage, "Error: " & ex.Message)
        End Try

    End Sub

    Private Sub SendMessage(action As Action, payload As String)
        If txtlog.InvokeRequired Then
            txtlog.Invoke(New Action(Of String)(AddressOf AppendLogMessage), payload)
        Else
            AppendLogMessage(payload)
        End If
    End Sub

    Private Sub AppendLogMessage(payload As String)
        txtlog.AppendText(payload & vbCrLf & vbCrLf)
        txtlog.SelectionStart = txtlog.TextLength
        txtlog.ScrollToCaret()
    End Sub

    Private Sub SendMessage1(action As Action, payload As Object)
        If PictureBoxFingerprint.InvokeRequired Then
            Invoke(New Action(Of Action, Object)(AddressOf SendMessage1), action, payload)
        ElseIf action = Action.SendBitmap Then
            PictureBoxFingerprint.Image = DirectCast(payload, Bitmap)
            PictureBoxFingerprint.Refresh()
        End If
    End Sub

    Private Sub recordattendanceform_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        CancelCaptureAndCloseReader(AddressOf OnCaptured)
    End Sub

    Private Function GetStoredEnrollmentsFromDatabase() As Dictionary(Of String, String)
        Dim storedEnrollments As New Dictionary(Of String, String)()
        Try
            OpenConnection()
            Dim selectCommand As New MySqlCommand("SELECT studentID, firstname, fingerprint FROM tbl_students WHERE fingerprint IS NOT NULL;", connection)
            Using reader As MySqlDataReader = selectCommand.ExecuteReader()
                While reader.Read()
                    storedEnrollments(reader("firstname").ToString()) = reader("fingerprint").ToString()
                End While
            End Using
            Return storedEnrollments
        Catch ex As Exception
            SendMessage(Action.SendMessage, "Error retrieving enrollments: " & ex.Message)
            Return Nothing
        Finally
            CloseConnection()
        End Try
    End Function

    Private Enum Action
        SendMessage
        SendBitmap
    End Enum

    Private Sub OnCaptured(captureResult As CaptureResult)
        ' Suriin muna kung valid ang capture result
        If Not CheckCaptureResult(captureResult) Then Return

        ' I-send ang bawat fingerprint image (optional)
        For Each fiv As Fid.Fiv In captureResult.Data.Views
            SendMessage1(Action.SendBitmap, CreateBitmap(fiv.RawImage, fiv.Width, fiv.Height))
        Next

        ' I-convert ang captured data sa FMD
        Dim resultConversion As DataResult(Of Fmd) = FeatureExtraction.CreateFmdFromFid(captureResult.Data, Formats.Fmd.ANSI)
        If resultConversion.ResultCode <> Constants.ResultCode.DP_SUCCESS Then
            SendMessage(Action.SendMessage, "FMD creation failed: " & resultConversion.ResultCode)
            Return
        End If

        Dim capturedFMD As Fmd = resultConversion.Data
        Dim thresholdScore As Integer = DPFJ_PROBABILITY_ONE / 100000
        Dim matchFound As Boolean = False

        Try
            ' Gumamit ng bagong connection para sa operation na ito
            Using conn As New MySqlConnection(connectionstring)
                conn.Open()

                Dim selectQuery As String = "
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
                    ) AS 'Adviser',
                    sched.scheduleID,
                    sec.sectionID,
                    sec.section,
                    s.fingerprint,
                    s.imageData,
                    sy.schoolyrID
                FROM tblenrolled e
                LEFT JOIN tbl_students s ON e.studentID = s.studentID
                LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
                LEFT JOIN tbl_subjects sub ON sched.subjectID = sub.subjectID
                LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
                LEFT JOIN tbl_sections sec ON sched.sectionID = sec.sectionID
                LEFT JOIN tbl_employee t ON sched.ID = t.ID
                LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
                WHERE s.fingerprint IS NOT NULL 
                  AND t.ID = " & teacherID & " 
                  AND sec.sectionID = " & sectionID & " 
                  AND g.gradelvlID = " & levelID & " 
                  AND sub.subjectID = " & subjID & " 
                  AND sy.schoolyrID = " & syID & " 
                  AND e.status = 'Assigned'
                GROUP BY s.studentID
                ORDER BY s.lastname ASC"

                Using selectCommand As New MySqlCommand(selectQuery, conn)
                    Using reader As MySqlDataReader = selectCommand.ExecuteReader()
                        While reader.Read()
                            Dim fpxml As String = reader("fingerprint").ToString()
                            Dim toCompareFMD As Fmd = Fmd.DeserializeXml(fpxml)
                            Dim identifyResult = Comparison.Compare(capturedFMD, 0, toCompareFMD, 0)

                            ' Kapag may match na at score ay pasok sa threshold
                            If identifyResult.ResultCode = Constants.ResultCode.DP_SUCCESS AndAlso identifyResult.Score <= thresholdScore Then
                                matchFound = True

                                ' Kunin ang mga detalye ng estudyante
                                Dim studentId As Integer = CInt(reader("studentID"))
                                Dim fullname As String = reader("Student Name").ToString().ToUpper()
                                Dim studentNumber As String = reader("Student Number").ToString()
                                Dim gradeLevel As String = reader("Grade").ToString()
                                Dim section As String = reader("section").ToString()

                                ' I-update ang UI
                                lblName.Text = fullname
                                lblstudentnumber.Text = studentNumber
                                lblgrade.Text = gradeLevel
                                lblsection.Text = section

                                ' Ipakita ang image kung available
                                If Not IsDBNull(reader("imageData")) Then
                                    Dim imagePath As String = reader("imageData").ToString().Trim()
                                    If Not String.IsNullOrEmpty(imagePath) AndAlso IO.File.Exists(imagePath) Then
                                        Using imgStream As New IO.FileStream(imagePath, IO.FileMode.Open, IO.FileAccess.Read)
                                            studentPic.Image = Image.FromStream(imgStream)
                                        End Using
                                    Else
                                        studentPic.Image = Nothing
                                    End If
                                Else
                                    studentPic.Image = Nothing
                                End If

                                ChangeLabel(fullname, studentNumber, gradeLevel, section)
                                RecordAttendance(studentId, CInt(reader("sectionID")))
                                IsStudentHandledByAdviser(studentId, CInt(reader("sectionID")))
                                SendMessage(Action.SendMessage, "Fingerprint identified successfully!.")
                                Exit While
                            End If
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            SendMessage(Action.SendMessage, "Error during fingerprint identification: " & ex.Message)
        End Try

        If Not matchFound Then
            lblName.Text = ""
            lblstudentnumber.Text = ""
            lblgrade.Text = ""
            lblsection.Text = ""
            studentPic.Image = Nothing
            SendMessage(Action.SendMessage, "No matching student found.")
        End If
    End Sub




#Region "Function To Change the Label"
    Public Sub ChangeLabel(fullname As String, studentNumber As String, GradeLevel As String, Section As String)
        If lblName.InvokeRequired Then
            lblName.Invoke(New Action(Of String, String, String, String)(AddressOf ChangeLabel), fullname, studentNumber, GradeLevel, Section)
        Else
            lbltime.Text = DateTime.Now.ToString("hh:mm tt")
            lblName.Text = fullname
            lblstudentnumber.Text = studentNumber
            lblgrade.Text = GradeLevel
            lblsection.Text = Section
        End If
    End Sub

#End Region

#Region "Record Log In Attendance"
    Public Sub RecordAttendance(studentID As Integer, sectionID As Integer)
        If Not IsAllowToRecordAttendance() Then
            MessageBox.Show("Attendance cannot be recorded at this time, because the class is not started.", "Attendance Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim status As String
        Dim currentDate As Date = Date.Today
        Dim currentTime As DateTime = DateTime.Now
        Dim currentTimeLine As TimeSpan = currentTime.TimeOfDay

        Dim currentDay As String = currentDate.DayOfWeek.ToString() ' Get the current day locally
        MsgBox(currentDay)
        Dim startTime As TimeSpan
        Dim endTime As TimeSpan
        Dim subjectName As String = ""

        Try
            OpenConnection()

            ' Check if attendance already exists for the student for today
            Dim checkQuery As String = "SELECT COUNT(*) FROM tbl_attendance WHERE studentID = @studentID AND Date = @currentDate AND subjectID = @subjectID AND schoolyrID = @schoolyrID"
            Using cmdCheck As New MySqlCommand(checkQuery, connection)
                cmdCheck.Parameters.AddWithValue("@studentID", studentID)
                cmdCheck.Parameters.AddWithValue("@currentDate", currentDate)
                cmdCheck.Parameters.AddWithValue("@subjectID", subjID)
                cmdCheck.Parameters.AddWithValue("@schoolyrID", syID)

                Dim attendanceCount As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())

                If attendanceCount > 0 Then
                    RecordLogOutAttendance(studentID)
                    Exit Sub
                End If
            End Using

            ' Retrieve schedule details for the student for today
            Using cmdSelect As New MySqlCommand($"
            SELECT 
                s.scheduleID, 
                sub.subjectID,
                sub.subject,
                s.startTime,
                s.endTime,
                s.classday,
                sec.sectionID,
                st.gradelvlID,
                CONCAT(st.lastname, ' ', st.firstname, ' ', st.middlename) AS 'Student Name'
            FROM tblenrolled e
            LEFT JOIN tbl_schedules s ON e.scheduleID = s.scheduleID
            LEFT JOIN tbl_subjects sub ON s.subjectID = sub.subjectID
            LEFT JOIN tbl_sections sec ON e.sectionID = sec.sectionID
            LEFT JOIN tbl_students st ON e.studentID = st.studentID
            LEFT JOIN tbl_gradelvl g ON st.gradelvlID = g.gradelvlID
            LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
            WHERE e.studentID = {studentID} AND s.classday = '{currentDay}' 
              AND sub.subjectID = {subjID} AND sec.sectionID = {sectionID} AND g.gradelvlID = {levelID}
              AND sy.schoolyrID = {syID}
            ORDER BY s.startTime ASC", connection)

                Using reader As MySqlDataReader = cmdSelect.ExecuteReader()
                    If reader.Read() Then
                        subjectName = reader("subject").ToString()
                        startTime = TimeSpan.Parse(reader("startTime").ToString())
                        endTime = TimeSpan.Parse(reader("endTime").ToString())

                        Dim formattedStartTime As String = (New DateTime().Add(startTime)).ToString("hh:mm tt")

                        If currentTimeLine < startTime Then
                            MessageBox.Show($"The class has not started yet. You can log in at exactly {formattedStartTime}.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Exit Sub
                        End If

                        If currentTimeLine > endTime Then
                            MessageBox.Show("The class has already ended. Login is not allowed.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Exit Sub
                        End If

                        ' Determine attendance status based on the time difference
                        If currentTimeLine <= startTime.Add(TimeSpan.FromMinutes(30)) Then
                            status = "Present"
                        ElseIf currentTimeLine > startTime.Add(TimeSpan.FromMinutes(30)) AndAlso currentTimeLine < endTime Then
                            status = "Late"
                        Else
                            status = "Absent"
                        End If
                    Else
                        MessageBox.Show("No schedule found for today.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    End If
                End Using
            End Using

            ' Insert the attendance record
            Dim insertParams As MySqlParameter() = {
            New MySqlParameter("@status", status),
            New MySqlParameter("@Date", currentDate),
            New MySqlParameter("@TimeIn", currentTimeLine),
            New MySqlParameter("@studentID", studentID),
            New MySqlParameter("@subjectID", subjID),
            New MySqlParameter("@schoolyrID", syID),
            New MySqlParameter("@sectionID", sectionID)
        }

            If ExecuteInsertQuery("INSERT INTO tbl_attendance (status, Date, TimeIn, studentID, subjectID, schoolyrID, sectionID)
                               VALUES (@status, @Date, @TimeIn, @studentID, @subjectID, @schoolyrID, @sectionID)", insertParams) Then
                MessageBox.Show("Successfully Logged In", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                SendLogInMessage(studentID)
                IsStudentHandledByAdviser(studentID, sectionID)
                teacherpanelstdattendance.Attendees()
                teacherpanelstdattendance.DisplayStudent()
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

#End Region

#Region "Record Log Out Attendance"
    Public Sub RecordLogOutAttendance(studentID As Integer)
        If Not IsAllowToRecordAttendance() Then
            MessageBox.Show("Attendance cannot be recorded at this time, because the class is not started.", "Attendance Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim endTime As TimeSpan
        Dim subjectID As Integer = subjID
        Dim currentTime As DateTime = DateTime.Now
        Dim currentTimeLine As TimeSpan = currentTime.TimeOfDay
        Dim currentDate As Date = Date.Today
        Dim currentDay As String = currentDate.DayOfWeek.ToString()

        Try
            OpenConnection()
            Using cmdSelect As New MySqlCommand($"        
                SELECT 
                    s.scheduleID, 
                    sub.subjectID,
                    sub.subject,
                    s.startTime,
                    s.endTime,
                    s.classday,
                    sec.sectionID,
                    st.gradelvlID,
                    CONCAT(st.lastname, ' ', st.firstname, ' ', st.middlename) AS 'Student Name'
                FROM tblenrolled e
                LEFT JOIN tbl_schedules s ON e.scheduleID = s.scheduleID
                LEFT JOIN tbl_subjects sub ON s.subjectID = sub.subjectID
                LEFT JOIN tbl_sections sec ON e.sectionID = sec.sectionID
                LEFT JOIN tbl_students st ON e.studentID = st.studentID
                LEFT JOIN tbl_gradelvl g ON st.gradelvlID = g.gradelvlID
                LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
                WHERE e.studentID = {studentID} AND s.classday = '{currentDay}'
                AND sub.subjectID = {subjID} AND sec.sectionID = {sectionID} AND g.gradelvlID = {levelID} 
                AND sy.schoolyrID = {syID}
                ORDER BY s.startTime ASC", connection)

                Using reader As MySqlDataReader = cmdSelect.ExecuteReader()
                    If reader.Read() Then
                        endTime = TimeSpan.Parse(reader("endTime").ToString())
                        subjectID = Convert.ToInt32(reader("subjectID"))
                    Else
                        MessageBox.Show("No schedule found for today.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Exit Sub
                    End If
                End Using
            End Using

            Dim formattedStartTime As String = (New DateTime().Add(endTime)).ToString("hh:mm tt")

            If currentTimeLine < endTime Then
                MessageBox.Show($"You can only log out after the class end {formattedStartTime}.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If


            Dim checkQuery As String = "SELECT COUNT(*) FROM tbl_attendance WHERE subjectID = @subjectID AND studentID = @studentID AND Date = @currentDate AND schoolyrID = @schoolyrID AND TimeOut IS NULL"
            Dim attendanceCount As Integer

            Using cmdCheck As New MySqlCommand(checkQuery, connection)
                cmdCheck.Parameters.AddWithValue("@studentID", studentID)
                cmdCheck.Parameters.AddWithValue("@currentDate", currentDate)
                cmdCheck.Parameters.AddWithValue("@subjectID", subjID)
                cmdCheck.Parameters.AddWithValue("@schoolyrID", syID)
                attendanceCount = Convert.ToInt32(cmdCheck.ExecuteScalar())
            End Using
            If attendanceCount > 0 Then
                Dim updateQuery As String = "
        UPDATE tbl_attendance
        SET TimeOut = @currentTime
        WHERE studentID = @studentID 
          AND Date = @currentDate 
          AND subjectID = @subjectID
          AND schoolyrID = @schoolyrID
          AND TimeOut IS NULL"

                Dim parameters As MySqlParameter() = {
                    New MySqlParameter("@currentTime", currentTimeLine),
                    New MySqlParameter("@studentID", studentID),
                    New MySqlParameter("@currentDate", currentDate),
                    New MySqlParameter("@subjectID", subjID),
                    New MySqlParameter("@schoolyrID", syID)
                }

                Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, parameters)

                If rowsAffected > 0 Then
                    MessageBox.Show("Successfully Logged Out", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    SendLogOutMessage(studentID)
                    IsStudentHandledByAdviser(studentID, sectionID)
                    teacherpanelstdattendance.Attendees()
                    teacherpanelstdattendance.DisplayStudent()
                Else
                    MessageBox.Show("No attendance record found to log out.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Else
                MessageBox.Show("No attendance record found for today.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub
#End Region

#Region "Send Log In Message"
    Public Sub SendLogInMessage(studentID As Integer)
        Dim phoneNumber As String
        Dim messageTemplate As String
        Dim formattedMessage As String
        Dim guardianName As String
        Dim currentTime As DateTime = DateTime.Now
        Dim formattedTime As String = currentTime.ToString("hh:mm tt")

        Try
            OpenConnection()

            ' Retrieve guardian's name and contact number
            Dim cmdSelectStudent As New MySqlCommand($"SELECT guardian, gdnContact FROM tbl_students WHERE studentID = {studentID}", connection)
            Dim reader As MySqlDataReader = cmdSelectStudent.ExecuteReader
            If reader.Read Then
                guardianName = reader("guardian").ToString()
                phoneNumber = reader("gdnContact").ToString()
            Else
                MessageBox.Show("Student not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                reader.Close()
                CloseConnection()
                Exit Sub
            End If
            reader.Close()

            Dim cmdGetTemplate As New MySqlCommand("SELECT template_text FROM tbl_messages WHERE template_name = 'Login Notification'", connection)
            messageTemplate = cmdGetTemplate.ExecuteScalar()?.ToString()

            If String.IsNullOrEmpty(messageTemplate) Then
                messageTemplate = "Hello {guardian}, {greeting} Your child has logged in at {time}."
            End If

            Dim greeting As String = GreetBasedOnTime()

            formattedMessage = messageTemplate.Replace("{guardian}", guardianName).Replace("{time}", formattedTime).Replace("{subject}", lblsubject.Text).Replace("{greeting}", greeting)

            Dim request As HttpWebRequest = HttpWebRequest.CreateHttp($"http://{ip}:8080/?phone={phoneNumber}&message={WebUtility.UrlEncode(formattedMessage)}")
            Dim response As HttpWebResponse

            Try
                response = DirectCast(request.GetResponse(), HttpWebResponse)
                If response.StatusCode = HttpStatusCode.OK Then
                    Debug.WriteLine("Message sent!")
                Else
                    Debug.WriteLine("Message not sent!")
                End If
            Catch ex As WebException
                response = DirectCast(ex.Response, HttpWebResponse)
                Debug.WriteLine("Error sending message: " & ex.Message)
            End Try

        Catch ex As Exception
            MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub
#End Region

    Public Function GreetBasedOnTime() As String
        If DateTime.Now.ToString("tt") = "AM" Then
            Return "Morning."
        Else
            Return "Afternoon."
        End If
    End Function


#Region "Send Log Out Message"
    Public Sub SendLogOutMessage(studentID As Integer)
        Dim phoneNumber As String = ""
        Dim messageTemplate As String = "Log Out"
        Dim guardianName As String = ""
        Dim currentTime As DateTime = DateTime.Now
        Dim formattedTime As String = currentTime.ToString("hh:mm tt")
        Dim greeting As String = GreetBasedOnTime()

        Try
            OpenConnection()

            Dim cmdSelectStudent As New MySqlCommand("SELECT guardian, gdnContact FROM tbl_students WHERE studentID = @studentID", connection)
            cmdSelectStudent.Parameters.AddWithValue("@studentID", studentID)

            Using reader As MySqlDataReader = cmdSelectStudent.ExecuteReader()
                If reader.Read() Then
                    guardianName = reader("guardian").ToString()
                    phoneNumber = reader("gdnContact").ToString()
                End If
            End Using

            Dim cmdGetMessage As New MySqlCommand("SELECT template_text FROM tbl_messages WHERE template_name = 'Logout Notification'", connection)
            Dim dbMessageTemplate As Object = cmdGetMessage.ExecuteScalar()

            If dbMessageTemplate IsNot Nothing Then
                messageTemplate = dbMessageTemplate.ToString()
            End If

            messageTemplate = messageTemplate.Replace("{guardian}", guardianName).Replace("{time}", formattedTime).Replace("{subject}", lblsubject.Text).Replace("{greeting}", greeting)

            If String.IsNullOrEmpty(phoneNumber) Then
                MessageBox.Show("Guardian's contact number is missing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim apiUrl As String = $"http://{ip}:8080/?phone={phoneNumber}&message={WebUtility.UrlEncode(messageTemplate)}"
            Dim request As HttpWebRequest = HttpWebRequest.CreateHttp(apiUrl)

            Try
                Using response As HttpWebResponse = DirectCast(request.GetResponse(), HttpWebResponse)
                    If response.StatusCode = HttpStatusCode.OK Then
                        Debug.WriteLine("Message sent successfully!")
                    Else
                        Debug.WriteLine("Failed to send message!")
                    End If
                End Using
            Catch ex As WebException
                MessageBox.Show("Failed to send message: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try

        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub
#End Region

#Region "Function To Record An Attendance For Advisory"
    Public Sub IsStudentHandledByAdviser(studentID As Integer, sectionID As Integer)
        Dim currentDate As String = Date.Today.ToString("yyyy-MM-dd")
        Dim currentTime As TimeSpan = DateTime.Now.TimeOfDay

        Try
            OpenConnection()

            Dim selectQuery As String = "SELECT e.enrolledID " &
                                    "FROM tblenrolled e " &
                                    "JOIN tbl_students s ON e.studentID = s.studentID " &
                                    "JOIN tbl_sections sec ON e.sectionID = sec.sectionID " &
                                    "LEFT JOIN tbl_employee t ON sec.ID = t.ID " &
                                    "WHERE s.studentID = @studentID AND t.ID = @teacherID AND sec.sectionID = @sectionID AND e.schoolyrID = @schoolyrID"

            Using cmdSelect As New MySqlCommand(selectQuery, connection)
                cmdSelect.Parameters.AddWithValue("@studentID", studentID)
                cmdSelect.Parameters.AddWithValue("@sectionID", sectionID)
                cmdSelect.Parameters.AddWithValue("@schoolyrID", syID)
                cmdSelect.Parameters.AddWithValue("@teacherID", teacherID)

                Using reader As MySqlDataReader = cmdSelect.ExecuteReader()
                    If reader.HasRows Then
                        reader.Close()

                        Dim checkAttendanceQuery As String = "SELECT TimeOut FROM tbl_attendanceSummary " &
                                                           "WHERE studentID = @studentID AND sectionID = @sectionID AND Date = @currentDate"
                        Using cmdCheck As New MySqlCommand(checkAttendanceQuery, connection)
                            cmdCheck.Parameters.AddWithValue("@studentID", studentID)
                            cmdCheck.Parameters.AddWithValue("@sectionID", sectionID)
                            cmdCheck.Parameters.AddWithValue("@currentDate", currentDate)

                            Using attendanceReader As MySqlDataReader = cmdCheck.ExecuteReader()
                                If attendanceReader.Read() Then
                                    If IsDBNull(attendanceReader("TimeOut")) Then
                                        attendanceReader.Close()

                                        Dim updateQuery As String = "UPDATE tbl_attendanceSummary SET TimeOut = @TimeOut " &
                                                                "WHERE studentID = @studentID AND sectionID = @sectionID AND Date = @currentDate"
                                        Using updateCmd As New MySqlCommand(updateQuery, connection)
                                            updateCmd.Parameters.AddWithValue("@TimeOut", currentTime)
                                            updateCmd.Parameters.AddWithValue("@studentID", studentID)
                                            updateCmd.Parameters.AddWithValue("@sectionID", sectionID)
                                            updateCmd.Parameters.AddWithValue("@currentDate", currentDate)
                                            updateCmd.ExecuteNonQuery()
                                        End Using
                                    Else
                                        attendanceReader.Close()
                                        'MessageBox.Show("Attendance already recorded for today.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                    End If
                                Else
                                    attendanceReader.Close()
                                    Dim insertQuery As String = "INSERT INTO tbl_attendanceSummary " &
                                                            "(status, Date, TimeIn, studentID, schoolyrID, sectionID) " &
                                                            "VALUES (@status, @Date, @TimeIn, @studentID, @schoolyrID, @sectionID)"
                                    Using insertCmd As New MySqlCommand(insertQuery, connection)
                                        insertCmd.Parameters.AddWithValue("@status", "Present")
                                        insertCmd.Parameters.AddWithValue("@Date", currentDate)
                                        insertCmd.Parameters.AddWithValue("@TimeIn", currentTime)
                                        insertCmd.Parameters.AddWithValue("@studentID", studentID)
                                        insertCmd.Parameters.AddWithValue("@schoolyrID", syID)
                                        insertCmd.Parameters.AddWithValue("@sectionID", sectionID)
                                        insertCmd.ExecuteNonQuery()
                                    End Using
                                End If
                            End Using
                        End Using

                    Else
                        reader.Close()
                        'MessageBox.Show("Student is not handled by the adviser.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

#End Region

#Region "Manual Student Attendance"
    Private Sub txtstudentnumber_TextChanged(sender As Object, e As EventArgs) Handles txtstudentnumber.TextChanged
        If String.IsNullOrWhiteSpace(txtstudentnumber.Text) Then Exit Sub

        If txtstudentnumber.Text.Length = 6 Then
            Try
                OpenConnection()

                Dim query As String = "
        SELECT 
            e.enrolledID, s.studentID, s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', s.middlename, ' ', s.lastname) AS 'Student Name',
            g.grade AS 'Grade', g.gradelvlID AS 'lvlID', sec.section AS 'Section',
            CONCAT(
                CASE 
                    WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                    WHEN t.gender = 'Female' THEN CONCAT('Mrs. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                    ELSE CONCAT(t.firstname, ' ', t.middlename, ' ', t.lastname)
                END
            ) AS 'Adviser',
            sched.scheduleID, sec.sectionID, s.fingerprint, s.imageData, sy.schoolyrID
        FROM tblenrolled e
        LEFT JOIN tbl_students s ON e.studentID = s.studentID
        LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
        LEFT JOIN tbl_subjects sub ON sched.subjectID = sub.subjectID
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_sections sec ON sched.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON sched.ID = t.ID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        WHERE t.ID = @teacherID 
          AND sec.sectionID = @sectionID
          AND g.gradelvlID = @levelID 
          AND sub.subjectID = @subjID 
          AND sy.schoolyrID = @syID
          AND s.studentNumber = @studentNumber
          AND e.status = 'Assigned'
        ORDER BY s.lastname ASC"

                Using selectCommand As New MySqlCommand(query, connection)
                    selectCommand.Parameters.AddWithValue("@teacherID", teacherID)
                    selectCommand.Parameters.AddWithValue("@sectionID", sectionID)
                    selectCommand.Parameters.AddWithValue("@levelID", levelID)
                    selectCommand.Parameters.AddWithValue("@subjID", subjID)
                    selectCommand.Parameters.AddWithValue("@syID", syID)
                    selectCommand.Parameters.AddWithValue("@studentNumber", txtstudentnumber.Text)

                    Using reader As MySqlDataReader = selectCommand.ExecuteReader()
                        If reader.HasRows Then
                            While reader.Read()
                                studentId = Convert.ToInt32(reader("studentID"))
                                fullname = reader("Student Name").ToString().ToUpper()
                                GradeLevel = reader("Grade").ToString()
                                studentNumber = reader("Student Number").ToString()
                                Section = reader("Section").ToString()

                                lblName.Text = fullname
                                lblgrade.Text = GradeLevel
                                lblstudentnumber.Text = studentNumber
                                lblsection.Text = Section

                                If Not IsDBNull(reader("imageData")) Then
                                    Dim imagePath As String = reader("imageData").ToString().Trim()
                                    If Not String.IsNullOrEmpty(imagePath) AndAlso IO.File.Exists(imagePath) Then
                                        Try
                                            Using imgStream As New IO.FileStream(imagePath, IO.FileMode.Open, IO.FileAccess.Read)
                                                studentPic.Image = Image.FromStream(imgStream)
                                            End Using
                                        Catch ex As Exception
                                            MessageBox.Show("Error loading image: " & ex.Message, "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                        End Try
                                    Else
                                        MessageBox.Show("Image not found or path is empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                    End If
                                End If
                            End While
                        Else
                            MessageBox.Show("No Student Found.", "No Results", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End Using
                End Using

                'ChangeLabel(fullname, studentNumber, GradeLevel, Section)
                RecordAttendance(studentId, sectionID)


            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                CloseConnection()
            End Try
        End If
    End Sub

#End Region
    Private Sub txtlog_TextChanged(sender As Object, e As EventArgs) Handles txtlog.TextChanged
        ' Call the methods every time the text changes
        teacherpanelstdattendance.Attendees()
        teacherpanelstdattendance.DisplayStudent()
    End Sub


End Class