Imports MySql.Data.MySqlClient

Public Class preschoolgradeform
    Public studentIDs As Integer
    Public sectionID As Integer
    Public subjID As Integer
    Public lvlID As Integer
    Public syID As Integer = GetActiveSchoolYear()
    Public sy As String = GetActiveSchoolYearString()
    Public quarterInfo = GetActiveQuarterInfo()
    Public quarter As String = quarterInfo.Item2
    Public quarterID As Integer = quarterInfo.Item1

    Private Sub preschoolgradeform_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2HtmlLabel1.Text = "Name :"
        Guna2HtmlLabel2.Text = "Learnings :"
        Guna2HtmlLabel4.Text = "Section :"
        Guna2HtmlLabel3.Text = "Grade Level :"
        Guna2HtmlLabel8.Text = "School Year :"
        Guna2HtmlLabel5.Text = "Quarter :"
        Guna2HtmlLabel6.Text = "B - Beginning    |    D - Developing    |    C - Consistent"

        lblsy.Text = sy
        lblQuarter.Text = quarter
        DisplayQuestionnaire()
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        teacherpreschoolgrade.DisplayStudent()
        Me.Close()
    End Sub

    Public Sub DisplayQuestionnaire()
        ' Modify the query to include r.status as Status.
        Dim enrolledquery As String = $"
            SELECT
                e.evaluationID, 
                e.evaluation AS 'Evaluation',
                g.grade AS 'Grade', 
                g.gradelvlID,
                sub.subject AS 'Learning', 
                sub.subjectID,
                r.rating AS 'RatingValue',
                r.status AS 'Status'
            FROM tbl_evaluation e
            JOIN tbl_gradelvl g ON e.gradelvlID = g.gradelvlID
            JOIN tbl_subjects sub ON e.subjectID = sub.subjectID
            LEFT JOIN tblratings r ON r.evaluationID = e.evaluationID 
                AND r.studentID = {studentIDs}
                AND r.subjectID = {subjID}
                AND r.quarterID = {quarterID}
                AND r.schoolyrID = {syID}
            WHERE sub.subjectID = {subjID} AND g.gradelvlID = {lvlID}"

        ' Hide extra columns including RatingValue and Status.
        Dim hiddenColumns As String() = {"subjectID", "Learning", "gradelvlID", "Grade", "evaluationID", "RatingValue", "Status"}
        PopulateDataGridView(enrolledquery, connection, dgvpreschoolgrade, hiddenColumns)

        dgvpreschoolgrade.ReadOnly = False
        dgvpreschoolgrade.AllowUserToAddRows = False
        dgvpreschoolgrade.AllowUserToDeleteRows = False

        ' Add the "Letter" column if it does not exist.
        If Not dgvpreschoolgrade.Columns.Contains("Letter") Then
            Dim letterColumn As New DataGridViewTextBoxColumn()
            letterColumn.Name = "Letter"
            letterColumn.HeaderText = "Letter"
            letterColumn.ReadOnly = False
            dgvpreschoolgrade.Columns.Add(letterColumn)
        End If

        ' Make all columns except "Letter" read-only.
        For Each col As DataGridViewColumn In dgvpreschoolgrade.Columns
            If col.Name <> "Letter" Then
                col.ReadOnly = True
            End If
        Next

        dgvpreschoolgrade.EditMode = DataGridViewEditMode.EditOnEnter

        ' Loop through each row and set up the Letter cell.
        For Each row As DataGridViewRow In dgvpreschoolgrade.Rows
            If Not row.IsNewRow Then
                ' If a rating exists, display it.
                If row.Cells("RatingValue").Value IsNot Nothing Then
                    row.Cells("Letter").Value = row.Cells("RatingValue").Value.ToString()
                End If

                ' If the status is "Submitted", prevent editing by making the cell read-only.
                If row.Cells("Status").Value IsNot Nothing AndAlso
                   row.Cells("Status").Value.ToString().Trim().ToUpper() = "SUBMITTED" Then
                    row.Cells("Letter").ReadOnly = True
                Else
                    row.Cells("Letter").ReadOnly = False
                End If
            End If
        Next
    End Sub

    Private Sub dgvpreschoolgrade_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles dgvpreschoolgrade.EditingControlShowing
        ' Only attach the KeyPress event if the cell is in the "Letter" column and is not read-only.
        If dgvpreschoolgrade.CurrentCell IsNot Nothing AndAlso dgvpreschoolgrade.CurrentCell.ColumnIndex = dgvpreschoolgrade.Columns("Letter").Index Then
            If Not dgvpreschoolgrade.CurrentCell.ReadOnly Then
                Dim txt As TextBox = CType(e.Control, TextBox)
                RemoveHandler txt.KeyPress, AddressOf LetterTextBox_KeyPress
                AddHandler txt.KeyPress, AddressOf LetterTextBox_KeyPress
            End If
        End If
    End Sub

    Private Sub LetterTextBox_KeyPress(sender As Object, e As KeyPressEventArgs)
        Dim txt As TextBox = CType(sender, TextBox)
        If Char.IsControl(e.KeyChar) Then Return

        Dim ch As Char = Char.ToUpper(e.KeyChar)
        If Not (ch = "B"c Or ch = "C"c Or ch = "D"c) Then
            e.Handled = True
            Return
        End If

        If txt.Text.Length >= 1 Then
            e.Handled = True
        Else
            e.KeyChar = ch
        End If
    End Sub

    ' Helper function: Check if a record exists for the given keys.
    Private Function RecordExists(studentID As Integer, subjectID As Integer, evaluationID As String, quarterID As Integer, schoolyrID As Integer) As Boolean
        Dim existsQuery As String = "SELECT COUNT(*) FROM tblratings WHERE studentID = @studentID 
            AND subjectID = @subjectID AND evaluationID = @evaluationID AND quarterID = @quarterID 
            AND schoolyrID = @schoolyrID AND sectionID = @sectionID"
        Dim parameters As MySqlParameter() = {
            New MySqlParameter("@studentID", studentID),
            New MySqlParameter("@subjectID", subjectID),
            New MySqlParameter("@evaluationID", evaluationID),
            New MySqlParameter("@quarterID", quarterID),
            New MySqlParameter("@schoolyrID", schoolyrID),
            New MySqlParameter("@sectionID", sectionID)
        }
        Dim count As Integer = Convert.ToInt32(ExecuteScalarQuery(existsQuery, parameters))
        Return count > 0
    End Function

    ' Helper function: Retrieve the status of an existing record.
    Private Function GetRatingStatus(studentID As Integer, subjectID As Integer, evaluationID As String, quarterID As Integer, schoolyrID As Integer) As String
        Dim statusQuery As String = "SELECT status FROM tblratings WHERE studentID = @studentID 
            AND subjectID = @subjectID AND evaluationID = @evaluationID AND quarterID = @quarterID 
            AND schoolyrID = @schoolyrID AND sectionID = @sectionID LIMIT 1"
        Dim parameters As MySqlParameter() = {
            New MySqlParameter("@studentID", studentID),
            New MySqlParameter("@subjectID", subjectID),
            New MySqlParameter("@evaluationID", evaluationID),
            New MySqlParameter("@quarterID", quarterID),
            New MySqlParameter("@schoolyrID", schoolyrID),
            New MySqlParameter("@sectionID", sectionID)
        }
        Dim result As Object = ExecuteScalarQuery(statusQuery, parameters)
        If result IsNot Nothing AndAlso Not IsDBNull(result) Then
            Return result.ToString()
        Else
            Return String.Empty
        End If
    End Function

    ' btnSave_Click:
    ' - If a record exists:
    '     * If its status is "Graded": update the record.
    '     * If its status is "Submitted": do nothing.
    ' - If no record exists: insert a new record.
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        dgvpreschoolgrade.EndEdit()

        Dim atLeastOneGrade As Boolean = False
        ' Validation loop: Ensure every row has a valid grade.
        For Each row As DataGridViewRow In dgvpreschoolgrade.Rows
            If Not row.IsNewRow Then
                Dim letterValue As String = ""
                If row.Cells("Letter").Value IsNot Nothing Then
                    letterValue = row.Cells("Letter").Value.ToString().Trim().ToUpper()
                End If

                If String.IsNullOrEmpty(letterValue) Then
                    MessageBox.Show("All evaluations must have a valid grade before saving.")
                    Return
                End If

                If letterValue <> "B" AndAlso letterValue <> "C" AndAlso letterValue <> "D" Then
                    MessageBox.Show("Invalid grade entry in row " & (row.Index + 1).ToString() & ". Please enter B, C, or D.")
                    Return
                End If

                atLeastOneGrade = True
            End If
        Next

        If Not atLeastOneGrade Then
            MessageBox.Show("Please enter at least one grade before saving.")
            Return
        End If

        Dim insertCount As Integer = 0
        Dim updateCount As Integer = 0
        Dim skipCount As Integer = 0

        ' Process each row for update/insert.
        For Each row As DataGridViewRow In dgvpreschoolgrade.Rows
            If Not row.IsNewRow Then
                Dim letterValue As String = ""
                If row.Cells("Letter").Value IsNot Nothing Then
                    letterValue = row.Cells("Letter").Value.ToString().Trim().ToUpper()
                End If

                If Not String.IsNullOrEmpty(letterValue) Then
                    Dim evaluationID As String = ""
                    If row.Cells("evaluationID").Value IsNot Nothing Then
                        evaluationID = row.Cells("evaluationID").Value.ToString()
                    End If

                    If RecordExists(studentIDs, subjID, evaluationID, quarterID, syID) Then
                        Dim status As String = GetRatingStatus(studentIDs, subjID, evaluationID, quarterID, syID)
                        If status = "Graded" Then
                            Dim updateQuery As String = "
                                UPDATE tblratings 
                                SET rating = @rating 
                                WHERE studentID = @studentID 
                                  AND subjectID = @subjectID 
                                  AND evaluationID = @evaluationID 
                                  AND quarterID = @quarterID 
                                  AND schoolyrID = @schoolyrID
                                  AND sectionID = @sectionID"
                            Dim updateParameters As MySqlParameter() = {
                                New MySqlParameter("@rating", letterValue),
                                New MySqlParameter("@studentID", studentIDs),
                                New MySqlParameter("@subjectID", subjID),
                                New MySqlParameter("@evaluationID", evaluationID),
                                New MySqlParameter("@quarterID", quarterID),
                                New MySqlParameter("@schoolyrID", syID),
                                New MySqlParameter("@sectionID", sectionID)
                            }
                            Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)
                            If rowsAffected > 0 Then
                                updateCount += 1
                                teacherpreschoolgrade.DisplayStudent()
                            Else
                                MessageBox.Show("Failed to update record for evaluation ID " & evaluationID)
                            End If
                        ElseIf status = "Submitted" Then
                            skipCount += 1
                        End If
                    Else
                        Dim insertQuery As String = "
                            INSERT INTO tblratings 
                            (studentID, subjectID, evaluationID, quarterID, schoolyrID, rating, status, sectionID) 
                            VALUES (@studentID, @subjectID, @evaluationID, @quarterID, @schoolyrID, @rating, @status, @sectionID)"
                        Dim insertParameters As MySqlParameter() = {
                            New MySqlParameter("@studentID", studentIDs),
                            New MySqlParameter("@subjectID", subjID),
                            New MySqlParameter("@evaluationID", evaluationID),
                            New MySqlParameter("@quarterID", quarterID),
                            New MySqlParameter("@schoolyrID", syID),
                            New MySqlParameter("@rating", letterValue),
                            New MySqlParameter("@sectionID", sectionID),
                            New MySqlParameter("@status", "Graded")
                        }
                        If ExecuteInsertQuery(insertQuery, insertParameters) Then
                            insertCount += 1
                        Else
                            MessageBox.Show("Failed to insert record for evaluation ID " & evaluationID)
                        End If
                    End If
                End If
            End If
        Next

        Dim message As String = "Records updated: " & updateCount & ", new records inserted: " & insertCount
        teacherpreschoolgrade.DisplayStudent()
        If skipCount > 0 Then
            message &= vbCrLf & skipCount & " record(s) were already submitted and skipped."
        End If

        MessageBox.Show(message)
    End Sub
End Class
