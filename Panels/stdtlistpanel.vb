Imports MySql.Data.MySqlClient
Public Class stdtlistpanel


    Public syID As Integer = GetActiveSchoolYear()
    Private contextMenuStudent As ContextMenuStrip
    Private contextMenuDropped As ContextMenuStrip
    Private contextMenuActive As ContextMenuStrip

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles Guna2TextBox1.TextChanged, Guna2TextBox2.TextChanged, Guna2TextBox3.TextChanged
        NotAllowed(sender)
    End Sub

    Private Sub stdtlistpanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayEnrolledStudent()
        CountDropRequested()
        ListOfPassedStudent()
        'FetchYearLevel()
        Dim queryacademic As String = "
        SELECT academicID, academic FROM tbl_academics WHERE status = 'Active' ORDER BY academic ASC;"
        BindComboBox(cmboxacademic, queryacademic, "academic", "academicID")

        Guna2TextBox1.MaxLength = 6
        Guna2TextBox2.MaxLength = 6
        Guna2TextBox3.MaxLength = 6

        ' LOADED ONLY ONCE


        ' ==== Context Menu for dgvstudent ====
        contextMenuStudent = New ContextMenuStrip()
        Dim ViewInfos As New ToolStripMenuItem("View Information")
        Dim ViewScheds As New ToolStripMenuItem("View Schedules")
        contextMenuStudent.Items.AddRange(New ToolStripItem() {ViewInfos, ViewScheds})
        dgvstudent.ContextMenuStrip = contextMenuStudent

        AddHandler ViewInfos.Click, AddressOf ViewInfo
        AddHandler ViewScheds.Click, AddressOf ViewSched



        ' ==== Context Menu for dgvdroppedstudent ====
        contextMenuDropped = New ContextMenuStrip()
        Dim UnDroppedd As New ToolStripMenuItem("Un-Dropped")
        Dim DroppedInfo As New ToolStripMenuItem("View Information")
        contextMenuDropped.Items.AddRange(New ToolStripItem() {UnDroppedd, DroppedInfo})
        dgvdroppedstudent.ContextMenuStrip = contextMenuDropped

        AddHandler UnDroppedd.Click, AddressOf UnDropped
        AddHandler DroppedInfo.Click, AddressOf DroppedInfos

    End Sub

#Region "Active Student"

    Private Sub ViewInfo(sender As Object, e As EventArgs)
        If dgvstudent.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = dgvstudent.SelectedRows(0)
            Dim studentID As Integer = CInt(selectedRow.Cells("studentID").Value)
            Using form As New StudentInfoForm
                form.studentID = studentID
                form.ShowDialog()
            End Using
        Else
            MessageBox.Show("Please select a student first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub


    Private Sub ViewSched(sender As Object, e As EventArgs)
        If dgvstudent.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = dgvstudent.SelectedRows(0)
            Dim studentID As Integer = CInt(selectedRow.Cells("studentID").Value)

            If studentID > 0 Then
                Dim StudentName As String = If(IsDBNull(selectedRow.Cells("Student Name").Value), String.Empty, selectedRow.Cells("Student Name").Value.ToString())
                Dim StudentNumber As String = If(IsDBNull(selectedRow.Cells("Student Number").Value), String.Empty, selectedRow.Cells("Student Number").Value.ToString())
                Dim lvlID As Integer = If(IsDBNull(selectedRow.Cells("lvlID").Value), 0, CInt(selectedRow.Cells("lvlID").Value))
                Dim Grade As String = If(IsDBNull(selectedRow.Cells("Grade").Value), String.Empty, selectedRow.Cells("Grade").Value.ToString())
                Dim sectionID As Integer = If(IsDBNull(selectedRow.Cells("sectionID").Value), 0, CInt(selectedRow.Cells("sectionID").Value))
                Dim Section As String = If(IsDBNull(selectedRow.Cells("Section").Value), String.Empty, selectedRow.Cells("Section").Value.ToString())
                Dim Adviser As String = If(IsDBNull(selectedRow.Cells("Adviser").Value), String.Empty, selectedRow.Cells("Adviser").Value.ToString())

                With StdListOfSubjForm
                    .Guna2HtmlLabel4.Text = StudentName
                    .Guna2HtmlLabel5.Text = Grade
                    .Guna2HtmlLabel6.Text = Section
                    .Guna2HtmlLabel8.Text = Adviser
                    .studentID = studentID
                    .lvlID = lvlID
                    .sectionID = sectionID
                    .Show()
                End With
            End If
        Else
            MessageBox.Show("Please select a student first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

#End Region

#Region "Dropped Student"
    Private Sub UnDropped(sender As Object, e As EventArgs)
        If dgvdroppedstudent.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = dgvdroppedstudent.SelectedRows(0)
            Dim studentID As Integer = If(IsDBNull(selectedRow.Cells("studentID").Value), 0, CInt(selectedRow.Cells("studentID").Value))
            Dim StudentNumber As String = If(IsDBNull(selectedRow.Cells("Student Number").Value), String.Empty, selectedRow.Cells("Student Number").Value.ToString())

            If studentID > 0 Then
                Dim confirmResult As DialogResult = MessageBox.Show(
                $"Are you sure you want to Un-Drop {StudentNumber}?",
                "Confirm Un-Drop",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

                If confirmResult = DialogResult.Yes Then
                    Dim updateQuery As String = "
                    UPDATE tbl_students
                    SET status = @status
                    WHERE studentID = @ID"
                    Dim updateParameters As MySqlParameter() = {
                    New MySqlParameter("@status", "Active"),
                    New MySqlParameter("@ID", studentID)
                }

                    Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)
                    If rowsAffected > 0 Then
                        MessageBox.Show($"{StudentNumber} has been successfully Un-Dropped.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        DisplayEnrolledStudent()
                        CountDropRequested()
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub DroppedInfos(sender As Object, e As EventArgs)
        If dgvdroppedstudent.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = dgvdroppedstudent.SelectedRows(0)
            Dim studentID As Integer = CInt(selectedRow.Cells("studentID").Value)
            Using form As New StudentInfoForm
                form.studentID = studentID
                form.ShowDialog()
            End Using
        Else
            MessageBox.Show("Please select a student first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
#End Region


    Public Sub DisplayEnrolledStudent()
        Dim academicID As Integer = CInt(cmboxacademic.SelectedValue)

        Dim enrolledquery As String = $"
        SELECT 
            e.enrolledID,
            s.studentID,
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', s.middlename, ' ', s.lastname) AS 'Student Name',
            a.academic AS 'Academic',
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
            sy.schoolyrID
        FROM tblenrolled e
        LEFT JOIN tbl_students s ON e.studentID = s.studentID
        LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        LEFT JOIN tbl_sections sec ON sched.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON sec.ID = t.ID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        WHERE sy.schoolyrID = {syID} AND s.status = 'Active' AND e.status = 'Assigned' AND a.academicID = {academicID}
        GROUP BY s.studentID
        ORDER BY s.lastname ASC"
        Dim hiddenColumns As String() = {
            "enrolledID", "studentID", "scheduleID", "sectionID", "schoolyrID", "lvlID"
        }
        PopulateDataGridView(enrolledquery, connection, dgvstudent, hiddenColumns)

        Dim acadName As String = GetAcademicName(academicID)
        If dgvstudent.Columns.Contains("Grade") Then
            If acadName.ToLower.StartsWith("e") Then
                dgvstudent.Columns("Grade").HeaderText = "Grade"
            ElseIf acadName.ToLower.StartsWith("p") Then
                dgvstudent.Columns("Grade").HeaderText = "Kinder"
            Else
                dgvstudent.Columns("Grade").HeaderText = "Level"
            End If
        End If

        Dim studentQuery As String = $"
        SELECT 
            s.studentID, 
            s.studentNumber AS 'Student Number',
            a.academic AS 'Academic',
            CONCAT(s.firstname, ' ', COALESCE(CONCAT(LEFT(s.middlename, 1), '.'), ''), ' ', s.lastname, ' ', COALESCE(s.suffix, '')) AS 'Full Name',
            s.lrn AS 'LRN',
            g.grade AS 'Grade',
            s.suffix AS 'Suffix',
            s.lastname AS 'Last Name',
            s.middlename AS 'Middle Name',
            s.firstname AS 'First Name',
            s.Gender, 
            s.guardian AS 'Guardian Name', 
            s.gdnContact AS 'Guardian Contact',
            s.Address,
            s.fingerprint,
            s.imageData,
            s.birthDate,
            s.Status AS 'Status',
            g.gradelvlID AS 'Level ID'
        FROM tbl_students s 
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        WHERE s.Status = 'DROPPED'
        ORDER BY s.lastname, s.firstname;"
        Dim hidestudentColumn As String() = {"Guardian Contact", "Level ID", "suffix", "studentID", "Last Name", "Middle Name", "First Name", "Gender", "Guardian Name", "gdnContact", "Address", "fingerprint", "imageData", "birthDate", "Status", "lvlID"}
        PopulateDataGridView(studentQuery, connection, dgvdroppedstudent, hidestudentColumn) '


    End Sub


    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Dim academicID As Integer = CInt(cmboxacademic.SelectedValue)
        Dim searchText As String = Guna2TextBox1.Text.Trim()

        If searchText = "" Then
            DisplayEnrolledStudent()
            Exit Sub
        End If

        Dim enrolledquery As String = $"
    SELECT 
        a.academic AS 'Academic',
        e.enrolledID,
        s.studentID,
        s.studentNumber AS 'Student Number',
        CONCAT(s.firstname, ' ', IFNULL(s.middlename, ''), ' ', s.lastname) AS 'Student Name',
        g.grade AS 'Grade',
        g.gradelvlID AS 'lvlID',
        sec.section AS 'Section',
        CONCAT(
            CASE 
                WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', IFNULL(t.middlename, ''), ' ', t.lastname)
                WHEN t.gender = 'Female' THEN CONCAT('Mrs. ', t.firstname, ' ', IFNULL(t.middlename, ''), ' ', t.lastname)
                ELSE CONCAT(t.firstname, ' ', IFNULL(t.middlename, ''), ' ', t.lastname)
            END
        ) AS 'Adviser',
        sched.scheduleID,
        sec.sectionID,
        sy.schoolyrID
    FROM tblenrolled e
    LEFT JOIN tbl_students s ON e.studentID = s.studentID
    LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
    LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
    LEFT JOIN tbl_academics a ON g.academicID = a.academicID
    LEFT JOIN tbl_sections sec ON sched.sectionID = sec.sectionID
    LEFT JOIN tbl_employee t ON sec.ID = t.ID
    LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
    WHERE (s.status = 'Active' OR s.status = 'Assigned') AND (
        s.firstname LIKE @searchText OR 
        g.grade LIKE @searchText OR 
        s.studentNumber LIKE @searchText OR 
        sec.section LIKE @searchText OR 
        s.lastname LIKE @searchText OR 
        CONCAT(s.firstname, ' ', IFNULL(s.middlename, ''), ' ', s.lastname) LIKE @searchText OR 
        CONCAT(s.firstname, ' ', s.lastname) LIKE @searchText OR 
        CONCAT(g.grade, ' ', sec.section) LIKE @searchText
    ) AND a.academicID = @academicID
    GROUP BY s.studentID
    ORDER BY s.lastname ASC;"

        Dim hiddenColumns As String() = {"enrolledID", "studentID", "scheduleID", "sectionID", "schoolyrID", "lvlID"}

        Using conn As New MySqlConnection(connection.ConnectionString)
            conn.Open()
            Using cmd As New MySqlCommand(enrolledquery, conn)
                cmd.Parameters.AddWithValue("@searchText", "%" & searchText & "%")
                cmd.Parameters.AddWithValue("@academicID", academicID)
                Using adapter As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvstudent.DataSource = dt
                End Using
            End Using
        End Using

        For Each col As String In hiddenColumns
            If dgvstudent.Columns.Contains(col) Then
                dgvstudent.Columns(col).Visible = False
            End If
        Next

    End Sub

#Region "Dropped"
    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Dim searchText As String = Guna2TextBox2.Text.Trim()

        If searchText = "" Then
            DisplayEnrolledStudent()
        End If
        Dim enrolledquery As String = "
        SELECT 
            s.studentID, 
            a.academicID AS 'Academic',
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', COALESCE(CONCAT(LEFT(s.middlename, 1), '.'), ''), ' ', s.lastname, ' ', COALESCE(s.suffix, '')) AS 'Full Name',
            s.lrn AS 'LRN',
            g.grade AS 'Grade',
            s.gdnContact AS 'Guardian Contact',
            s.suffix AS 'Suffix',
            s.lastname AS 'Last Name',
            s.middlename AS 'Middle Name',
            s.firstname AS 'First Name',
            s.Gender, 
            s.guardian AS 'Guardian Name', 
            s.Address,
            s.fingerprint,
            s.imageData,
            s.birthDate,
            s.Status AS 'Status',
            g.gradelvlID AS 'Level ID'
        FROM tbl_students s 
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        WHERE s.Status = 'DROPPED' AND s.studentNumber = @searchText
        GROUP BY s.studentID
        ORDER BY s.lastname, s.firstname;"

        Dim hiddenColumns As String() = {"Guardian Contact", "Guardian Name", "enrolledID", "studentID", "scheduleID", "sectionID", "schoolyrID", "lvlID"}

        Using conn As New MySqlConnection(connection.ConnectionString)
            conn.Open()
            Using cmd As New MySqlCommand(enrolledquery, conn)
                cmd.Parameters.AddWithValue("@searchText", searchText)
                Using adapter As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvdroppedstudent.DataSource = dt
                End Using
            End Using
        End Using

        For Each col As String In hiddenColumns
            If dgvdroppedstudent.Columns.Contains(col) Then
                dgvdroppedstudent.Columns(col).Visible = False
            End If
        Next
    End Sub


    Private Sub btnShowDropRequest_Click(sender As Object, e As EventArgs) Handles btnShowDropRequest.Click
        Using dialog As New pending_drop
            dialog.ShowDialog()
        End Using
    End Sub


    Public Sub CountDropRequested()
        Dim query As String = "SELECT COUNT(DISTINCT studentID) FROM tblenrolled WHERE status = 'DROP REQUEST'"
        Dim cmd As New MySqlCommand(query, connection)
        Try
            OpenConnection()
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            If count > 0 Then
                Label2.Text = count.ToString()
            Else
                Label2.Text = 0
                Label2.Visible = False
                Guna2Shapes1.Visible = False
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
#End Region

#Region "Passed / Promote Student"

    Public Function GetPassedStudentIDs() As List(Of Integer)
        Dim passedStudentIDs As New List(Of Integer)

        Dim query As String = "
        SELECT st.studentID 
        FROM tbl_studentgwa g
        JOIN tbl_students st ON g.studentID = st.studentID
        JOIN tbl_schoolyr sy ON g.schoolyrID = sy.schoolyrID
        WHERE g.remarks = 'Passed' AND sy.schoolyrID = @syID AND LOWER(st.isPromoted) = LOWER('FALSE')"

        Using conn As New MySqlConnection(connectionstring)
            conn.Open()
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@syID", GetActiveSchoolYear)

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        passedStudentIDs.Add(reader.GetInt32("studentID"))
                    End While
                End Using
            End Using
        End Using

        Return passedStudentIDs
    End Function

    Public Function CountSubjectIDs() As Integer
        Dim query As String = "
        SELECT COUNT(DISTINCT sub.subjectID) AS subjectCount
        FROM tblenrolled e
        LEFT JOIN tbl_students s ON e.studentID = s.studentID
        LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
        LEFT JOIN tbl_subjects sub ON sched.subjectID = sub.subjectID
        INNER JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        INNER JOIN tbl_academics a ON g.academicID = a.academicID
        WHERE LOWER(a.academic) LIKE 'p%'"

        Try
            Using conn As New MySqlConnection(connectionstring)
                Using cmd As New MySqlCommand(query, conn)
                    conn.Open()
                    Dim count As Object = cmd.ExecuteScalar()
                    Return Convert.ToInt32(count)
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Error counting SubjectIDs: " & ex.Message, ex)
        End Try
    End Function




    Public Function GetPassedStudentkINDERIDs() As List(Of Integer)
        Dim passedStudentIDs As New List(Of Integer)

        Dim query As String = "
        SELECT s.studentID
        FROM tbl_students s
        INNER JOIN (
            SELECT COUNT(*) AS rate_count, r.studentID, r.schoolyrID
            FROM tblratings r
            WHERE LOWER(r.status) = 'submitted'
            GROUP BY r.studentID, r.schoolyrID
        ) AS ratings ON ratings.studentID = s.studentID
        WHERE ratings.rate_count = 4 AND ratings.schoolyrID = @syID AND LOWER(s.isPromoted) = LOWER('FALSE')
        "

        Using conn As New MySqlConnection(connectionstring)
            conn.Open()
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@syID", GetActiveSchoolYear)
                'cmd.Parameters.AddWithValue("@aid", acadID)

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        passedStudentIDs.Add(reader.GetInt32("studentID"))
                    End While
                End Using
            End Using
        End Using

        Return passedStudentIDs
    End Function




    Public Sub ListOfPassedStudent()
        Dim passedStudentIDs As List(Of Integer) = GetPassedStudentIDs()
        Dim passedKinderIDs As List(Of Integer) = GetPassedStudentkINDERIDs()
        passedStudentIDs.AddRange(passedKinderIDs)

        If passedStudentIDs.Count = 0 Then
            dgvpromotestudent.DataSource = Nothing
            'MessageBox.Show("No more students to display. All have been promoted.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim studentIDs As String = String.Join(",", passedStudentIDs)

        If String.IsNullOrEmpty(studentIDs) Then
            dgvpromotestudent.DataSource = Nothing
            'MessageBox.Show("No passed students found for the previous school year.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim studentQuery As String = $"
        SELECT 
            s.studentID, 
            a.academic AS 'Academic',
            s.lrn AS 'LRN',
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', COALESCE(CONCAT(LEFT(s.middlename, 1), '.'), ''), ' ', s.lastname, ' ', COALESCE(s.suffix, '')) AS 'Full Name',
            s.suffix AS 'Suffix',
            s.lastname AS 'Last Name',
            s.middlename AS 'Middle Name',
            s.firstname AS 'First Name',
            s.Gender, 
            s.guardian AS 'Guardian Name', 
            s.gdnContact AS 'Guardian Contact',
            s.Address,
            s.fingerprint,
            s.imageData,
            s.birthDate,
            s.Status AS 'Status',
            g.gradelvlID AS 'Level ID',
            g.grade AS 'Grade'
        FROM tbl_students s 
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID 
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        WHERE s.Status = 'Active' AND s.isPromoted = 'FALSE' AND s.studentID IN ({studentIDs})
        ORDER BY s.lastname, s.firstname;"

        Dim hidestudentColumn As String() = {"Guardian Contact", "LRN", "Level ID", "suffix", "studentID", "Last Name", "Middle Name", "First Name", "Gender", "Guardian Name", "gdnContact", "Address", "fingerprint", "imageData", "birthDate", "Status", "lvlID"}

        PopulateDataGridView(studentQuery, connection, dgvpromotestudent, hidestudentColumn)
    End Sub


#End Region


    Private Sub Guna2Button4_Click(sender As Object, e As EventArgs) Handles Guna2Button4.Click
        If PreventUpdate() Then
            If Not IsAllowedToUpdateOrDeactivate() Then
                MessageBox.Show("You're allowed to promote all of the students, once the school year is ended.",
                            "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If

        PromoteStudents()
    End Sub


    Public Sub PromoteStudents()
        Try
            Dim passedStudentIDs As List(Of Integer) = GetPassedStudentIDs()
            Dim passedKinderIDs As List(Of Integer) = GetPassedStudentkINDERIDs()
            passedStudentIDs.AddRange(passedKinderIDs)

            If passedStudentIDs.Count = 0 Then
                MessageBox.Show("No students to promote.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim updateCount As Integer = 0
            Dim skippedCount As Integer = 0

            Using conn As New MySqlConnection(connectionstring)
                conn.Open()
                Using transaction = conn.BeginTransaction()
                    For Each studID As Integer In passedStudentIDs
                        Dim academicID As Integer = 0
                        Dim currentYearLevel As Integer = 0
                        Dim highestGrade As Integer = 0

                        ' Get academicID
                        Using cmd As New MySqlCommand("SELECT g.academicID FROM tbl_gradelvl g JOIN tbl_students s ON g.gradelvlID = s.gradelvlID WHERE s.studentID = @sid", conn, transaction)
                            cmd.Parameters.AddWithValue("@sid", studID)
                            academicID = Convert.ToInt32(cmd.ExecuteScalar())
                        End Using

                        ' Get current grade
                        Using cmd As New MySqlCommand("SELECT g.grade FROM tbl_gradelvl g JOIN tbl_students s ON g.gradelvlID = s.gradelvlID WHERE s.studentID = @sid", conn, transaction)
                            cmd.Parameters.AddWithValue("@sid", studID)
                            currentYearLevel = Convert.ToInt32(cmd.ExecuteScalar())
                        End Using

                        ' Get highest grade in academic level
                        Using cmd As New MySqlCommand("SELECT MAX(g.grade) FROM tbl_gradelvl g WHERE g.academicID = @cid", conn, transaction)
                            cmd.Parameters.AddWithValue("@cid", academicID)
                            highestGrade = Convert.ToInt32(cmd.ExecuteScalar())
                        End Using

                        ' Promote if not at highest grade
                        If currentYearLevel < highestGrade Then
                            Dim nextGradeLvlID As Integer = 0
                            Using cmd As New MySqlCommand("SELECT g.gradelvlID FROM tbl_gradelvl g WHERE g.academicID = @cid AND g.grade > @cur ORDER BY g.grade ASC LIMIT 1", conn, transaction)
                                cmd.Parameters.AddWithValue("@cid", academicID)
                                cmd.Parameters.AddWithValue("@cur", currentYearLevel)
                                nextGradeLvlID = Convert.ToInt32(cmd.ExecuteScalar())
                            End Using

                            Using cmd As New MySqlCommand("UPDATE tbl_students SET gradelvlID = @nxt, isPromoted = 'TRUE' WHERE studentID = @sid", conn, transaction)
                                cmd.Parameters.AddWithValue("@nxt", nextGradeLvlID)
                                cmd.Parameters.AddWithValue("@sid", studID)
                                cmd.ExecuteNonQuery()
                                updateCount += 1
                            End Using
                        Else
                            skippedCount += 1
                        End If
                    Next

                    transaction.Commit()
                End Using
            End Using

            If updateCount > 0 Then
                MessageBox.Show(updateCount & " student(s) have been promoted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            If skippedCount > 0 Then
                MessageBox.Show(skippedCount & " student(s) were already at the highest level and skipped.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            ListOfPassedStudent()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub




    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles Guna2Button3.Click
        If Guna2TextBox3.Text = "" Then
            Return
        End If

        Dim passedStudentIDs As List(Of Integer) = GetPassedStudentIDs()
        Dim passedKinderIDs As List(Of Integer) = GetPassedStudentkINDERIDs()
        passedStudentIDs.AddRange(passedKinderIDs)

        Dim searchText As String = Guna2TextBox3.Text.Trim()

        If passedStudentIDs.Count = 0 Then
            'MessageBox.Show("No passed students found for the previous school year.")
            Return
        End If

        Dim studentIDs As String = String.Join(",", passedStudentIDs)

        Dim studentQuery As String = $"
        SELECT 
            s.studentID, 
            a.academic AS 'Academic',
            s.lrn AS 'LRN',
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', COALESCE(CONCAT(LEFT(s.middlename, 1), '.'), ''), ' ', s.lastname, ' ', COALESCE(s.suffix, '')) AS 'Full Name',
            s.suffix AS 'Suffix',
            s.lastname AS 'Last Name',
            s.middlename AS 'Middle Name',
            s.firstname AS 'First Name',
            s.Gender, 
            s.guardian AS 'Guardian Name', 
            s.gdnContact AS 'Guardian Contact',
            s.Address,
            s.fingerprint,
            s.imageData,
            s.birthDate,
            s.Status AS 'Status',
            g.gradelvlID AS 'Level ID',
            g.grade AS 'Grade'
        FROM tbl_students s 
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID 
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        WHERE s.Status = 'Active' 
          AND s.studentNumber = '{searchText}' 
          AND s.isPromoted = 'FALSE' 
          AND s.studentID IN ({studentIDs})
        GROUP BY s.studentID
        ORDER BY s.lastname, s.firstname;"

        Dim hidestudentColumn As String() = {
            "LRN", "Level ID", "Suffix", "studentID", "Last Name", "Middle Name",
            "First Name", "Gender", "Guardian Name",
            "Address", "fingerprint", "imageData", "birthDate", "Status"
        }

        PopulateDataGridView(studentQuery, connection, dgvpromotestudent, hidestudentColumn)
    End Sub

    Private Sub Guna2TextBox3_TextChanged(sender As Object, e As EventArgs) Handles Guna2TextBox3.TextChanged
        If Guna2TextBox3.Text = "" Then
            ListOfPassedStudent()
        End If
    End Sub

    Private Sub Guna2TextBox1_TextChanged(sender As Object, e As EventArgs) Handles Guna2TextBox1.TextChanged
        If Guna2TextBox1.Text = "" Then
            DisplayEnrolledStudent()
        End If
    End Sub

    Private Sub Guna2TextBox2_TextChanged(sender As Object, e As EventArgs) Handles Guna2TextBox2.TextChanged
        If Guna2TextBox2.Text = "" Then
            DisplayEnrolledStudent()
        End If
    End Sub

    Private Sub Guna2TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Guna2TextBox1.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub Guna2TextBox1_Leave(sender As Object, e As EventArgs) Handles Guna2TextBox1.Leave
        ValidatesInputNumber(Guna2TextBox1)
    End Sub

    Private Sub Guna2TextBox2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Guna2TextBox2.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub Guna2TextBox2_Leave(sender As Object, e As EventArgs) Handles Guna2TextBox2.Leave
        ValidatesInputNumber(Guna2TextBox2)
    End Sub

    Private Sub Guna2TextBox3_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Guna2TextBox3.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub Guna2TextBox3_Leave(sender As Object, e As EventArgs) Handles Guna2TextBox3.Leave
        ValidatesInputNumber(Guna2TextBox3)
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

    Private Sub cmboxacademic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmboxacademic.SelectedIndexChanged
        DisplayEnrolledStudent()
    End Sub
End Class