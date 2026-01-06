Imports MySql.Data.MySqlClient

Public Class advisorysummary

    Public studentID As Integer
    Public lvlID As Integer
    Public syID As Integer = GetActiveSchoolYear()

    Private Sub advisorysummary_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadRecords()
        ComputeGWA()
        dgvattendanceRecord.Size = New Size(700, 700)
        dgvattendanceRecord.Location = New Point(780, 130)
        dgvGrades.Size = New Size(700, 700)
        dgvGrades.Location = New Point(50, 130)

        Guna2HtmlLabel1.Text = "Name :"
        Guna2HtmlLabel3.Text = "Grade Level :"
        Guna2HtmlLabel4.Text = "Section :"
        Guna2HtmlLabel5.Text = "Student Number :"
    End Sub

    Public Sub LoadRecords()
        Dim attendanceRecordQuery As String = $"
        SELECT
            CONCAT(st.lastname, ', ', st.firstname) AS 'Student Name',
            DATE_FORMAT(a.Date, '%M') AS Month,
            SUM(CASE WHEN a.status = 'Present' THEN 1 ELSE 0 END) AS 'No. Of Days Present',
            SUM(CASE WHEN a.status = 'Absent' THEN 1 ELSE 0 END) AS 'No. Of Days Absent',
            COUNT(DISTINCT a.Date) AS 'No. Of School Days'
        FROM tbl_attendancesummary a
        LEFT JOIN tbl_students st ON a.studentID = st.studentID
        LEFT JOIN tbl_gradelvl g ON st.gradelvlID = g.gradelvlID
        WHERE a.studentID = {studentID} AND a.schoolyrID = {syID} AND g.gradelvlID = {lvlID}
        GROUP BY st.studentID, Month
        ORDER BY st.lastname, FIELD(Month, 'June', 'July', 'August', 'September', 'October', 'November', 'December', 'January', 'February', 'March', 'April')"

        Dim hiddenColumns As String() = {"Student Name"}
        PopulateDataGridView(attendanceRecordQuery, connection, dgvattendanceRecord, hiddenColumns)

        LoadGrades()
    End Sub

    Private Sub LoadGrades()
        Dim GradeRecordQuery As String = $"
    WITH StudentGrades AS (
        SELECT
            sub.subjectID AS 'subjectID',
            s.studentID AS studentID,
            CONCAT(s.firstName, ' ', s.lastName) AS `Student Name`,
            sub.Subject,
            ROUND(MAX(CASE WHEN q.quarter = '1st Quarter' THEN fg.finalGrade END), 0) AS `1`,
            ROUND(MAX(CASE WHEN q.quarter = '2nd Quarter' THEN fg.finalGrade END), 0) AS `2`,
            ROUND(MAX(CASE WHEN q.quarter = '3rd Quarter' THEN fg.finalGrade END), 0) AS `3`,
            ROUND(MAX(CASE WHEN q.quarter = '4th Quarter' THEN fg.finalGrade END), 0) AS `4`,
            CASE 
                WHEN COUNT(fg.finalGrade) = 4 THEN ROUND(AVG(fg.finalGrade), 0)
                ELSE NULL
            END AS `Final`,
            CASE 
                WHEN COUNT(fg.finalGrade) = 4 THEN 
                    CASE
                        WHEN AVG(fg.finalGrade) >= 75 THEN 'Passed' 
                        ELSE 'Failed' 
                    END
                ELSE NULL
            END AS `Remarks`
        FROM
            tbl_finalGrades fg
        JOIN tbl_students s ON fg.studentID = s.studentID
        JOIN tbl_subjects sub ON fg.subjectID = sub.subjectID
        JOIN tbl_quarter q ON fg.quarterID = q.quarterID
        WHERE s.studentID = {studentID} 
            AND fg.status = 'Submitted' 
            AND fg.schoolyrID = {syID}
        GROUP BY
            s.studentID, s.firstName, s.lastName, sub.Subject
    )
    SELECT 
        studentID, 
        subjectID,
        `Student Name`, 
        `Subject`, 
        `1`, `2`, `3`, `4`, 
        `Final`, 
        `Remarks`
    FROM StudentGrades
    ORDER BY 
        `Student Name`, 
        `Subject`;"

        ' Populate the DataGridView.
        Dim hiddenGradeColumns As String() = {"Student Name", "studentID", "subjectID"}
        PopulateDataGridView(GradeRecordQuery, connection, dgvGrades, hiddenGradeColumns)

        ' After populating, add the overall GWA summary row.
        AddGwaSummaryRow()
    End Sub

    Private Sub AddGwaSummaryRow()
        Dim queryGWA As String = "SELECT ROUND(gwa, 0) AS gwa, remarks FROM tbl_studentgwa WHERE studentID = @studentID AND schoolyrID = @syID"
        Dim overallGWA As Object = Nothing
        Dim overallRemarks As Object = Nothing

        Using conn As New MySqlConnection(connectionstring)
            Try
                conn.Open()
                Dim cmd As New MySqlCommand(queryGWA, conn)
                cmd.Parameters.AddWithValue("@studentID", studentID)
                cmd.Parameters.AddWithValue("@syID", syID)

                Dim reader As MySqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    overallGWA = reader("gwa")
                    overallRemarks = reader("remarks")
                Else
                    'MessageBox.Show("Overall GWA not found for the student.", "Information")
                    reader.Close()
                    Exit Sub
                End If
                reader.Close()
            Catch ex As Exception
                'MessageBox.Show("Error retrieving overall GWA: " & ex.Message)
                Exit Sub
            End Try
        End Using

        Dim dt As DataTable = TryCast(dgvGrades.DataSource, DataTable)
        If dt IsNot Nothing Then
            Dim newRow As DataRow = dt.NewRow()
            newRow("Student Name") = "Overall GWA"
            newRow("Subject") = "GWA"
            newRow("1") = DBNull.Value
            newRow("2") = DBNull.Value
            newRow("3") = DBNull.Value
            newRow("4") = DBNull.Value
            newRow("Final") = overallGWA
            newRow("Remarks") = overallRemarks

            dt.Rows.Add(newRow)
            dt.AcceptChanges()

            dgvGrades.DataSource = dt
        Else
            'MessageBox.Show("DataGridView is not bound to a DataTable.", "Error")
        End If
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Me.Close()
    End Sub

    Public Sub ComputeGWA()
        Dim enrolledSubject As Integer = GetEnrolledSubjects()
        Dim gradedSubject As Integer = CountSubjectID()
        Dim remarks As String

        ' Optional: feedback for debugging
        ' MessageBox.Show($"Enrolled: {enrolledSubject}, Graded: {gradedSubject}")

        ' Only proceed if ALL enrolled subjects have grades
        If enrolledSubject = 0 OrElse gradedSubject = 0 OrElse enrolledSubject <> gradedSubject Then
            'MessageBox.Show("GWA computation skipped: Not all subjects have final grades.", "Incomplete Grades", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim Gwa As Double = FinalGrade()

        If Gwa > 74 Then
            remarks = "Passed"
        Else
            remarks = "Failed"
        End If

        Using connection As New MySqlConnection(connectionstring)
            Try
                connection.Open()

                ' Check if GWA already exists
                Dim checkQuery As String = "SELECT COUNT(*) FROM tbl_studentgwa WHERE studentID = @studentID AND schoolyrID = @syID"
                Using checkCommand As New MySqlCommand(checkQuery, connection)
                    checkCommand.Parameters.AddWithValue("@studentID", studentID)
                    checkCommand.Parameters.AddWithValue("@syID", GetActiveSchoolYear())

                    Dim exists As Integer = Convert.ToInt32(checkCommand.ExecuteScalar())
                    If exists > 0 Then
                        'MessageBox.Show("GWA already recorded for this school year.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        Return
                    End If
                End Using

                ' Insert new GWA record
                Dim insertQuery As String = "
                INSERT INTO tbl_studentgwa (gwa, schoolyrID, studentID, gradelvlID, remarks)
                VALUES (@gwa, @syID, @studentID, @lvlID, @remarks)"
                Using insertCommand As New MySqlCommand(insertQuery, connection)
                    insertCommand.Parameters.AddWithValue("@studentID", studentID)
                    insertCommand.Parameters.AddWithValue("@gwa", Gwa)
                    insertCommand.Parameters.AddWithValue("@syID", GetActiveSchoolYear())
                    insertCommand.Parameters.AddWithValue("@lvlID", lvlID)
                    insertCommand.Parameters.AddWithValue("@remarks", remarks)

                    If insertCommand.ExecuteNonQuery() > 0 Then
                        LoadGrades()
                        LoadRecords()

                        ' Optionally update promotion status
                        Dim updateQuery As String = "UPDATE tbl_students SET isPromoted = @promoted WHERE studentID = @ID"
                        Dim updateParams As MySqlParameter() = {
                        New MySqlParameter("@promoted", "FALSE"),
                        New MySqlParameter("@ID", studentID)
                    }

                        If ExecuteUpdateQuery(updateQuery, updateParams) > 0 Then
                            Me.Close()
                        Else
                            'MessageBox.Show("An error occurred while updating promotion status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End If
                End Using

            Catch ex As Exception
                'MessageBox.Show($"Error computing GWA: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub





    Public Function GetEnrolledSubjects() As Integer
        Dim enrolledSubjectsQuery As String = $"
        SELECT COUNT(DISTINCT s.subjectID) AS totalSubjects 
        FROM tblenrolled e 
        LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID 
        LEFT JOIN tbl_subjects s ON sched.subjectID = s.subjectID 
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        WHERE e.studentID = {studentID} AND sy.schoolyrID = {GetActiveSchoolYear()}"

        Dim enrolledSubjects As Integer = 0
        OpenConnection()
        Using cmd As New MySqlCommand(enrolledSubjectsQuery, connection)
            Dim result = cmd.ExecuteScalar()
            If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                enrolledSubjects = Convert.ToInt32(result)
            End If
        End Using
        Return enrolledSubjects
    End Function


    Public Function FinalGrade() As Double
        Dim total As Double = 0
        Dim count As Integer = 0

        For Each row As DataGridViewRow In dgvGrades.Rows
            If Not row.IsNewRow Then
                If row.Cells("Student Name").Value IsNot Nothing AndAlso
               row.Cells("Student Name").Value.ToString() = "Overall GWA" Then
                    Continue For
                End If

                Dim value As Object = row.Cells("Final").Value
                If IsNumeric(value) Then
                    total += Convert.ToDouble(value)
                    count += 1
                End If
            End If
        Next

        Return If(count > 0, Math.Round(total / count, 0), 0)
    End Function



    Public Function CountSubjectID() As Integer
        Dim count As Integer = 0

        For Each row As DataGridViewRow In dgvGrades.Rows
            If Not row.IsNewRow AndAlso row.Cells("subjectID").Value IsNot Nothing Then
                If row.Cells("Student Name").Value IsNot Nothing AndAlso
                   row.Cells("Student Name").Value.ToString() = "Overall GWA" Then
                    Continue For
                End If

                ' Only count if Final has a valid grade.
                Dim finalValue As Object = row.Cells("Final").Value
                If finalValue IsNot Nothing AndAlso IsNumeric(finalValue) Then
                    count += 1
                End If
            End If
        Next

        Return count
    End Function



End Class
