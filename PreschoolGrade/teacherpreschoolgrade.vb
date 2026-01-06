Imports MySql.Data.MySqlClient
Public Class teacherpreschoolgrade
    Public lvlID As Integer
    Public section As Integer
    Public SubjectsID As Integer
    Public SubjectName As String
    Public syID As Integer = GetActiveSchoolYear()
    Public quarterInfo = GetActiveQuarterInfo()
    Public quarter As String = quarterInfo.Item2
    Public quarterID As Integer = quarterInfo.Item1

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Me.Close()
    End Sub

    Private Sub teacherpreschoolgrade_Load(sender As Object, e As EventArgs) Handles Me.Load
        DisplayStudent()
        Dim button As New DataGridViewButtonColumn()
        button.HeaderText = "Action"
        button.Name = "View Grade"
        button.Text = "View Grade"
        button.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        button.Width = 150
        button.UseColumnTextForButtonValue = True
        dgvstudentlist.Columns.Add(button)
        Guna2HtmlLabel1.Text = "Subject :"
        lblquarter.Text = quarter
        Guna2HtmlLabel4.Text = "Active Quarter :"
    End Sub

    Public Sub DisplayStudent()
        Dim enrolledquery As String = $"
        SELECT 
            e.enrolledID,
            s.studentID,
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', s.middlename, ' ', s.lastname) AS 'Student Name',
            MAX(g.grade) AS 'Grade',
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
            sy.schoolyrID,
	        CASE 
                WHEN tr.status IS NULL OR tr.status = '' THEN ''
                WHEN tr.status LIKE '%Graded%' THEN 'Graded'
                WHEN tr.status LIKE '%Submitted%' THEN 'Submitted'
                ELSE tr.status
            END AS 'Status'
        FROM tblenrolled e
        LEFT JOIN tbl_students s      ON e.studentID   = s.studentID
        LEFT JOIN tbl_schedules sched ON e.scheduleID  = sched.scheduleID
        LEFT JOIN tbl_subjects sub    ON sched.subjectID = sub.subjectID
        LEFT JOIN tbl_gradelvl g      ON s.gradelvlID  = g.gradelvlID
        LEFT JOIN tbl_sections sec    ON sched.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t      ON sec.ID        = t.ID
        LEFT JOIN tbl_schoolyr sy     ON e.schoolyrID  = sy.schoolyrID
        LEFT JOIN tblratings tr 
	        ON s.studentID = tr.studentID
            AND sub.subjectID = tr.subjectID
            AND sy.schoolyrID = tr.schoolyrID
            AND tr.quarterID = {quarterID}
        WHERE g.gradelvlID  = {lvlID}
          AND sec.sectionID = {section}
          AND sub.subjectID = {SubjectsID}
          AND sy.schoolyrID = {syID}
          AND e.status = 'Assigned'
        GROUP BY s.studentID, sub.subjectID
        ORDER BY s.lastname ASC;"
        Dim hiddenColumns As String() = {
            "enrolledID", "studentID", "scheduleID", "sectionID", "schoolyrID", "lvlID", "subjectID", "Teacher"
        }
        PopulateDataGridView(enrolledquery, connection, dgvstudentlist, hiddenColumns)
    End Sub

    Private Sub dgvstudentlist_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvstudentlist.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvstudentlist.Rows.Count OrElse e.ColumnIndex < 0 Then Exit Sub
        Dim columnName As String = dgvstudentlist.Columns(e.ColumnIndex).Name
        Dim selectedrow = dgvstudentlist.Rows(e.RowIndex)

        Dim studentID As Integer = If(IsDBNull(selectedrow.Cells("studentID").Value), 0, CInt(selectedrow.Cells("studentID").Value))
        If columnName = "View Grade" Then
            Dim StudentName As String = If(IsDBNull(selectedrow.Cells("Student Name").Value), String.Empty, selectedrow.Cells("Student Name").Value.ToString())
            Dim Grade As String = If(IsDBNull(selectedrow.Cells("Grade").Value), String.Empty, selectedrow.Cells("Grade").Value.ToString())
            Dim Section As String = If(IsDBNull(selectedrow.Cells("Section").Value), String.Empty, selectedrow.Cells("Section").Value.ToString())
            Dim subjectID As Integer = If(IsDBNull(selectedrow.Cells("subjectID").Value), 0, CInt(selectedrow.Cells("subjectID").Value))
            Dim levelID As Integer = If(IsDBNull(selectedrow.Cells("lvlID").Value), 0, CInt(selectedrow.Cells("lvlID").Value))
            Dim sectID As Integer = If(IsDBNull(selectedrow.Cells("sectionID").Value), 0, CInt(selectedrow.Cells("sectionID").Value))

            If studentID > 0 Then
                preschoolgradeform.studentIDs = studentID
                preschoolgradeform.sectionID = sectID
                preschoolgradeform.lvlID = levelID
                preschoolgradeform.subjID = subjectID
                preschoolgradeform.Show()
                preschoolgradeform.lblName.Text = StudentName
                preschoolgradeform.lbllevel.Text = Grade
                preschoolgradeform.lblSubject.Text = SubjectName
                preschoolgradeform.lblSection.Text = Section
            End If
        End If

    End Sub

    Private Sub btnTurnIn_Click(sender As Object, e As EventArgs) Handles btnTurnIn.Click
        ' Check if all students have been graded
        If GetStudentsNotGraded() = True Then
            Return
        End If

        ' Check if grades are already submitted
        If AreGradesAlreadySubmitted(syID, quarterID, SubjectsID, section) Then
            MessageBox.Show("The grades for this subject and quarter have already been submitted.", "Submission Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to mark all student records as 'Submitted' for this subject?",
                                                     "Confirm Submission", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.No Then Exit Sub
            If String.IsNullOrEmpty(syID) OrElse String.IsNullOrEmpty(quarterID) OrElse String.IsNullOrEmpty(SubjectsID) Then
                MessageBox.Show("Missing required values (syID, quarterID, or subjectID).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Update status to "Submitted"
            Dim updateQuery As String = "UPDATE tblratings SET 
                                    status = @status
                                    WHERE subjectID = @subjectID 
                                    AND quarterID = @quarterID 
                                    AND schoolyrID = @schoolyrID
                                    AND sectionID = @sectionID"
            Dim updateParams As MySqlParameter() = {
            New MySqlParameter("@schoolyrID", syID),
            New MySqlParameter("@quarterID", quarterID),
            New MySqlParameter("@subjectID", SubjectsID),
            New MySqlParameter("@sectionID", section),
            New MySqlParameter("@status", "Submitted")
        }

            If ExecuteUpdateQuery(updateQuery, updateParams) Then
                MessageBox.Show("Student records have been successfully submitted.",
                            "Update Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
                DisplayStudent()
            Else
                MessageBox.Show("No records were submitted. Please ensure that all students' records exist for the selected subject and quarter before proceeding.",
                            "Update Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred: " & ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function AreGradesAlreadySubmitted(schoolYearID As Integer, quarterID As Integer, subjectID As Integer, sectionID As Integer) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM tblratings
                           WHERE schoolyrID = @schoolyrID 
                           AND quarterID = @quarterID 
                           AND subjectID = @subjectID 
                           AND status = @status
                           AND sectionID = @sectionID"

        Try
            OpenConnection()
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@schoolyrID", schoolYearID)
                cmd.Parameters.AddWithValue("@quarterID", quarterID)
                cmd.Parameters.AddWithValue("@subjectID", subjectID)
                cmd.Parameters.AddWithValue("@sectionID", sectionID)
                cmd.Parameters.AddWithValue("@status", "Submitted")

                Dim result As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return result > 0
            End Using
        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            CloseConnection()
        End Try
    End Function

    Public Function GetStudentsNotGraded() As Boolean
        Dim query As String = $"
        SELECT
            e.enrolledID,
            s.studentID,
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', s.middlename, ' ', s.lastname) AS 'Student Name',
            sec.section AS 'Section',
            sub.subjectID,
            sy.schoolyrID,
            q.quarterID
        FROM tblenrolled e
        LEFT JOIN tbl_students s ON e.studentID = s.studentID
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
        LEFT JOIN tbl_subjects sub ON sched.subjectID = sub.subjectID
        LEFT JOIN tbl_sections sec ON sched.sectionID = sec.sectionID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        LEFT JOIN tbl_quarter q ON q.quarterID = {quarterID}
        LEFT JOIN tblratings tr
            ON s.studentID = tr.studentID 
            AND sub.subjectID = tr.subjectID
            AND sy.schoolyrID = tr.schoolyrID  
            AND tr.quarterID = q.quarterID
        WHERE g.gradelvlID = {lvlID}
            AND sec.sectionID = {section}
            AND sub.subjectID = {SubjectsID}
            AND sy.schoolyrID = {syID}
            AND tr.studentID IS NULL
        ORDER BY s.lastname ASC;"
        Dim cmd As New MySqlCommand(query, connection)
        OpenConnection()
        If Convert.ToInt32(cmd.ExecuteScalar()) > 0 Then
            MessageBox.Show($"There are students who are not graded yet in this {Guna2HtmlLabel2.Text} subject, so you cannot turn it in.")
            Return True
        Else
            Return False
        End If
        CloseConnection()
    End Function

End Class