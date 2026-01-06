Imports MySql.Data.MySqlClient

Public Class assignstudentcheckbox
    Public levelID As Integer
    Public sectID As Integer
    Public syID As Integer = GetActiveSchoolYear()
    Public schoolyear As String = GetActiveSchoolYearString()
    Private PersistCheckedIDs As New List(Of Integer)()
    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtstudentID.TextChanged
        NotAllowed(sender)
    End Sub

    Private Sub assignstudentcheckbox_Load(sender As Object, e As EventArgs) Handles Me.Load
        Label4.Text = "Section :"
        Label6.Text = "Grade Level :"
        Label7.Text = "Added to this section:"
        txtstudentID.MaxLength = 6
        DisplayStudent()
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Me.Close()
    End Sub

    Public Sub DisplayStudent()
        Dim studentQuery As String = $"
        SELECT 
            s.studentID, 
            s.lrn AS 'LRN',
            s.studentNumber AS 'Student Number',
            CONCAT(s.lastname, ', ', s.firstname, ' ', LEFT(s.middlename, 1), '.') AS 'Full Name',
            s.lastname AS 'Last Name', 
            s.middlename AS 'Middle Name', 
            s.firstname,
            s.Gender, 
            s.guardian AS 'Guardian Name', 
            s.gdnContact,
            s.Address,
            s.fingerprint,
            s.imageData,
            s.birthDate,
            s.Status,
            g.gradelvlID AS 'lvlID',
            g.grade AS 'Grade',
            'Pending' AS 'Enrollment Status'
        FROM tbl_students s 
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        WHERE s.Status = 'Active' 
          AND g.gradelvlID = {levelID}
          AND NOT EXISTS (
              SELECT 1 FROM tblenrolled e 
              WHERE e.studentID = s.studentID AND e.schoolyrID = {syID}
          )
        GROUP BY s.studentID, g.gradelvlID;"
        Dim hidestudentColumn As String() = {"Enrollment Status", "LRN", "studentID", "Last Name", "Middle Name", "firstname", "Gender", "Guardian Name", "gdnContact", "Address", "fingerprint", "imageData", "birthDate", "Status", "lvlID"}

        PopulateDataGridView(studentQuery, connection, dgvassignsection, hidestudentColumn)

        dgvassignsection.ReadOnly = False
        dgvassignsection.EditMode = DataGridViewEditMode.EditOnEnter
        dgvassignsection.AllowUserToAddRows = False

        If dgvassignsection.Columns("Add") IsNot Nothing Then
            dgvassignsection.Columns.Remove("Add")
        End If

        Dim studentenrollcheckbox As New DataGridViewCheckBoxColumn()
        studentenrollcheckbox.HeaderText = ""
        studentenrollcheckbox.Name = "Add"
        studentenrollcheckbox.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        studentenrollcheckbox.Width = 150
        studentenrollcheckbox.FalseValue = False
        studentenrollcheckbox.TrueValue = True
        studentenrollcheckbox.ThreeState = False
        studentenrollcheckbox.ReadOnly = False

        dgvassignsection.Columns.Add(studentenrollcheckbox)

        For Each row As DataGridViewRow In dgvassignsection.Rows
            Dim currentStudentID As Integer = Convert.ToInt32(row.Cells("studentID").Value)
            row.Cells("Add").Value = PersistCheckedIDs.Contains(currentStudentID)
        Next
    End Sub



    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If IsEnrollAllowed() Then
            MessageBox.Show("Enrolling a new student is not allowed because the school year is already started.",
                            "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim checkedIDs As List(Of Integer) = GetCheckedStudentIDs()
        Dim scheduleIDs As List(Of Integer) = GetScheduleIDs()

        If scheduleIDs.Count = 0 Then
            MessageBox.Show("This section has no schedule, so you cannot add the students in this section.", "No Schedule", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If checkedIDs.Count = 0 Then
            MessageBox.Show("Please Choose A student")
            Return
        End If
        Using conn As New MySqlConnection(connectionstring)
            conn.Open()

            Dim alreadyEnrolled As New List(Of Integer)()
            For Each studID As Integer In checkedIDs
                Dim checkQuery As String = "
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM tblenrolled 
                    WHERE studentID = @studentID AND schoolyrID = @schoolyrID
                )
                THEN 1 ELSE 0 END AS enrolled"
                Using cmdCheck As New MySqlCommand(checkQuery, conn)
                    cmdCheck.Parameters.AddWithValue("@studentID", studID)
                    cmdCheck.Parameters.AddWithValue("@schoolyrID", syID)
                    Dim result As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())
                    If result > 0 Then
                        alreadyEnrolled.Add(studID)
                    End If
                End Using
            Next

            If alreadyEnrolled.Count > 0 Then
                Dim enrolledNames As New List(Of String)()
                For Each studID As Integer In alreadyEnrolled
                    For Each row As DataGridViewRow In dgvassignsection.Rows
                        If Not row.IsNewRow Then
                            If Convert.ToInt32(row.Cells("studentID").Value) = studID Then
                                enrolledNames.Add(row.Cells("Full Name").Value.ToString())
                                Exit For
                            End If
                        End If
                    Next
                Next

                MessageBox.Show("The following students are already enrolled: " & String.Join(", ", enrolledNames) & Environment.NewLine & "Please deselect them before proceeding.", "Enrollment Conflict", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim sectioncapacity As Integer = LoadSectionCapacity()

            Dim count As Integer
            Dim countQuery As String = "SELECT COUNT(DISTINCT studentID) AS StudentCount FROM tblenrolled WHERE sectionID = @sectionID"
            Using cmdSelect As New MySqlCommand(countQuery, conn)
                cmdSelect.Parameters.AddWithValue("@sectionID", sectID)
                count = Convert.ToInt32(cmdSelect.ExecuteScalar())
            End Using

            If count >= sectioncapacity Then
                MessageBox.Show("The '" & Label5.Text & "' section cannot accept more students.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                Dim insertQuery As String = "INSERT INTO tblenrolled (scheduleID, studentID, sectionID, schoolyrID, status, gradelvlID) VALUES (@scheduleID, @studentID, @sectionID, @sy, @status, @gradelvlID)"
                Using cmdInsert As New MySqlCommand(insertQuery, conn)
                    For Each scheduleID As Integer In scheduleIDs
                        For Each studID As Integer In checkedIDs
                            cmdInsert.Parameters.Clear()
                            cmdInsert.Parameters.AddWithValue("@scheduleID", scheduleID)
                            cmdInsert.Parameters.AddWithValue("@studentID", studID)
                            cmdInsert.Parameters.AddWithValue("@sectionID", sectID)
                            cmdInsert.Parameters.AddWithValue("@sy", GetActiveSchoolYear())
                            cmdInsert.Parameters.AddWithValue("@status", "Pending")
                            cmdInsert.Parameters.AddWithValue("@gradelvlID", levelID)
                            If cmdInsert.ExecuteNonQuery() > 0 Then
                                UpdateGuna2DataGridView1()
                                assigningsection.DisplaySection()
                                DisplayStudent()
                            End If
                        Next
                    Next
                End Using

                MessageBox.Show("Records inserted successfully.", "Insert Status")
            End If

            conn.Close()
        End Using
    End Sub

    Public Function LoadSectionCapacity() As Integer
        Dim sectionCapacity As Integer = 0
        OpenConnection()
        Using cmdcheck As New MySqlCommand("SELECT capacity FROM tbl_sections WHERE sectionID = @sectionID", connection)
            cmdcheck.Parameters.AddWithValue("@sectionID", sectID)
            Using reader As MySqlDataReader = cmdcheck.ExecuteReader()
                If reader.Read() Then
                    sectionCapacity = Convert.ToInt32(reader("capacity"))
                Else
                    MessageBox.Show("Section not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using
        End Using
        CloseConnection()
        Return sectionCapacity
    End Function


    Private Sub dgvassignsection_CurrentCellDirtyStateChanged(sender As Object, e As EventArgs) Handles dgvassignsection.CurrentCellDirtyStateChanged
        If dgvassignsection.IsCurrentCellDirty Then
            dgvassignsection.CommitEdit(DataGridViewDataErrorContexts.Commit)
        End If
    End Sub

    Private ignoreCellValueChanged As Boolean = False
    Private Sub dgvassignsection_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles dgvassignsection.CellValueChanged
        If ignoreCellValueChanged Then Exit Sub

        If e.ColumnIndex = dgvassignsection.Columns("Add").Index Then
            Dim row As DataGridViewRow = dgvassignsection.Rows(e.RowIndex)
            Dim studentID As Integer = Convert.ToInt32(row.Cells("studentID").Value)
            Dim isChecked As Boolean = Convert.ToBoolean(row.Cells("Add").Value)

            ' I-update ang global listahan depende sa estado ng checkbox
            If isChecked Then
                If Not PersistCheckedIDs.Contains(studentID) Then
                    PersistCheckedIDs.Add(studentID)
                End If
            Else
                If PersistCheckedIDs.Contains(studentID) Then
                    PersistCheckedIDs.Remove(studentID)
                End If
            End If

            ' Capacity check (huwag baguhin kung lampas sa capacity)
            dgvassignsection.CommitEdit(DataGridViewDataErrorContexts.Commit)
            Dim checkedIDs As List(Of Integer) = GetCheckedStudentIDs()
            Dim capacity As Integer = LoadSectionCapacity()

            If checkedIDs.Count > capacity Then
                MessageBox.Show($"The number of selected students exceeds the section capacity {capacity} ", "Capacity Exceeded", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                ignoreCellValueChanged = True

                Me.BeginInvoke(New Action(Sub()
                                              row.Cells("Add").Value = False
                                              dgvassignsection.EndEdit()
                                              dgvassignsection.UpdateCellValue(e.ColumnIndex, e.RowIndex)
                                              dgvassignsection.CurrentCell = Nothing
                                              dgvassignsection.RefreshEdit()
                                              ignoreCellValueChanged = False
                                              ' Siguraduhing tanggalin sa global listahan kapag na-undo ang selection
                                              If PersistCheckedIDs.Contains(studentID) Then
                                                  PersistCheckedIDs.Remove(studentID)
                                              End If
                                          End Sub))
            End If
            UpdateGuna2DataGridView1()
        End If
    End Sub

    Public Function GetCheckedStudentIDs() As List(Of Integer)

        Dim checkedIDs As New List(Of Integer)()
        For Each row As DataGridViewRow In dgvassignsection.Rows
            If Not row.IsNewRow Then
                If row.Cells("Add").Value IsNot Nothing AndAlso Convert.ToBoolean(row.Cells("Add").Value) = True Then
                    Dim id As Integer = Convert.ToInt32(row.Cells("studentID").Value)
                    checkedIDs.Add(id)
                End If
            End If
        Next
        Return checkedIDs
    End Function

    Public Function GetScheduleIDs() As List(Of Integer)
        Dim scheduleIDs As New List(Of Integer)()
        Try
            Dim SchedulesQuery As String = "
                SELECT 
                    s.scheduleID,
                    a.academicID AS 'academicID',
                    COALESCE(
                        CASE 
                            WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.lastname, ' ', t.firstname)
                            WHEN t.gender = 'Female' THEN CONCAT('Mrs. ', t.lastname, ' ', t.firstname)
                            ELSE CONCAT(t.lastname, ' ', t.firstname)
                        END, 'NONE'
                    ) AS Teacher,
                    s.classday AS 'Class Day',
                    COALESCE(sub.subject, 'NONE') AS Subject,
                    CONCAT(DATE_FORMAT(s.startTime, '%h:%i'), ' - ', DATE_FORMAT(s.endTime, '%h:%i')) AS 'Time',
                    COALESCE(sec.section, 'NONE') AS Section,
                    COALESCE(g.grade, 'NONE') AS Level,
                    COALESCE(a.academic, 'NONE') AS Academic,
                    t.ID AS 'Teacher ID',
                    sub.subjectID AS 'Subject ID',
                    sec.sectionID AS 'Section ID',
                    g.gradelvlID AS 'Level ID',
                    s.startTime AS 'Start',
                    s.endTime AS 'End'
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
                    AND g.gradelvlID = @lvlID 
                    AND sec.sectionID = @sectionID
                    AND sy.schoolyrID = @syID
                ORDER BY 
                    s.classday ASC"

            Dim checkCmd As New MySqlCommand(SchedulesQuery, connection)
            checkCmd.Parameters.AddWithValue("@lvlID", levelID)
            checkCmd.Parameters.AddWithValue("@sectionID", sectID)
            checkCmd.Parameters.AddWithValue("@syID", syID)

            OpenConnection()

            Dim reader As MySqlDataReader = checkCmd.ExecuteReader()
            While reader.Read()
                scheduleIDs.Add(Convert.ToInt32(reader("scheduleID")))
            End While
            reader.Close()
            CloseConnection()

        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            CloseConnection()
        End Try

        Return scheduleIDs
    End Function

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click

        SubjEnrollmenfForm.sectionID = sectID
        SubjEnrollmenfForm.lvlID = levelID
        SubjEnrollmenfForm.Guna2HtmlLabel5.Text = Label3.Text
        SubjEnrollmenfForm.Label5.Text = Label5.Text
        SubjEnrollmenfForm.Show()
    End Sub

    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles Guna2Button3.Click
        ' Construct the SQL query as a string
        Dim studentQuery As String = "
    SELECT 
        s.studentID, 
        s.lrn AS 'LRN',
        s.studentNumber AS 'Student Number',
        CONCAT(s.lastname, ', ', s.firstname, ' ', LEFT(s.middlename, 1), '.') AS 'Full Name',
        s.lastname AS 'Last Name', 
        s.middlename AS 'Middle Name', 
        s.firstname,
        s.Gender, 
        s.guardian AS 'Guardian Name', 
        s.gdnContact,
        s.Address,
        s.fingerprint,
        s.imageData,
        s.birthDate,
        s.Status,
        g.gradelvlID AS 'lvlID',
        g.grade AS 'Grade',
        'Pending' AS 'Enrollment Status' -- Since these students are NOT enrolled
    FROM tbl_students s 
    LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
    WHERE s.Status = 'Active' 
      AND g.gradelvlID = " & levelID & "
      AND NOT EXISTS (
          SELECT 1 FROM tblenrolled e 
          WHERE e.studentID = s.studentID AND e.schoolyrID = " & syID & "
      )"

        If Not String.IsNullOrWhiteSpace(txtstudentID.Text) Then
            studentQuery &= " AND s.studentNumber = '" & txtstudentID.Text.Replace("'", "''") & "'"
        End If

        studentQuery &= " GROUP BY s.studentID, g.gradelvlID;"

        Dim hidestudentColumn As String() = {
        "LRN", "studentID", "Last Name", "Middle Name",
        "firstname", "Gender", "Guardian Name", "gdnContact", "Address",
        "fingerprint", "imageData", "birthDate", "Status", "lvlID"
    }

        PopulateDataGridView(studentQuery, connection, dgvassignsection, hidestudentColumn)

        dgvassignsection.ReadOnly = False
        dgvassignsection.EditMode = DataGridViewEditMode.EditOnEnter
        dgvassignsection.AllowUserToAddRows = False

        If dgvassignsection.Columns("Add") Is Nothing Then
            Dim studentenrollcheckbox As New DataGridViewCheckBoxColumn() With {
            .HeaderText = "",
            .Name = "Add",
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            .Width = 150,
            .FalseValue = False,
            .TrueValue = True,
            .ThreeState = False,
            .ReadOnly = False
        }
            dgvassignsection.Columns.Add(studentenrollcheckbox)
        End If

        For Each row As DataGridViewRow In dgvassignsection.Rows
            Dim currentID As Integer = Convert.ToInt32(row.Cells("studentID").Value)
            row.Cells("Add").Value = PersistCheckedIDs.Contains(currentID)
        Next
    End Sub

    Private Sub txtstudentID_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtstudentID.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub txtstudentID_Leave(sender As Object, e As EventArgs) Handles txtstudentID.Leave
        ValidatesInputNumber(txtstudentID)
    End Sub
    Private Sub txtstudentID_TextChanged(sender As Object, e As EventArgs) Handles txtstudentID.TextChanged
        If txtstudentID.Text = "" Then
            DisplayStudent()
        End If
    End Sub

    Private Sub UpdateGuna2DataGridView1()

        Guna2DataGridView1.Rows.Clear()

        ' If the DataGridView has no columns, add the numbering column along with others.
        If Guna2DataGridView1.Columns.Count = 0 Then
            Guna2DataGridView1.Columns.Add("No", "No.")
            Guna2DataGridView1.Columns.Add("StudentInfo", "Student Number - Grade")
            Guna2DataGridView1.Columns.Add("StudentName", "Student Name")
        End If

        Dim rowNumber As Integer = 1

        ' Loop through each row in dgvassignsection
        For Each row As DataGridViewRow In dgvassignsection.Rows
            If Not row.IsNewRow AndAlso Convert.ToBoolean(row.Cells("Add").Value) = True Then
                Dim studentName As String = row.Cells("Full Name").Value.ToString()
                Dim studentNumber As String = row.Cells("Student Number").Value.ToString()
                Dim gradeLevel As String = row.Cells("Grade").Value.ToString()

                Dim studentInfo As String = gradeLevel & " - " & studentNumber

                ' Add the row with the sequential number
                Guna2DataGridView1.Rows.Add(rowNumber.ToString(), studentInfo, studentName)
                rowNumber += 1
            End If
        Next
    End Sub


    Public Function IsEnrollAllowed() As Boolean
        Dim currentDate As Date = Date.Now.Date
        Try
            If connection.State = ConnectionState.Closed Then OpenConnection()

            Dim query As String = "SELECT COUNT(*) 
            FROM tbl_schoolyr 
            WHERE @currentDate > DATE_ADD(startyr, INTERVAL 14 DAY) 
              AND endyr >= @currentDate 
              AND status = 'Active'
              AND DAYOFWEEK(@currentDate) BETWEEN 2 AND 6;"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.Add("@currentDate", MySqlDbType.Date).Value = currentDate
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                ' If count > 0, it means the school year has exceeded the 14-day window
                Return count > 0
            End Using

        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return False
    End Function



End Class
