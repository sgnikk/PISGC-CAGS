Imports MySql.Data.MySqlClient
Public Class preschoolassessementform
    Public subjectID As Integer
    Public gradelvlID As Integer

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtcategory.TextChanged, txtEvaluation.TextChanged
        NotAllowed(sender)
    End Sub
    Private Sub preschoolassessementform_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2HtmlLabel1.Text = "Evaluation:"
        Guna2HtmlLabel2.Text = "Learnings:"
        DisplayQuestionnaire()
        Dim buttonColumnOne As New DataGridViewImageColumn()
        buttonColumnOne.HeaderText = "Action"
        buttonColumnOne.Name = "Delete"
        buttonColumnOne.Image = My.Resources.icons8_trash_90
        buttonColumnOne.Width = 50
        buttonColumnOne.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        buttonColumnOne.ImageLayout = DataGridViewImageCellLayout.Zoom
        dgvevaluation.Columns.Add(buttonColumnOne)
    End Sub
    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub

    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles Guna2Button3.Click
        If PreventUpdate() Then
            If Not IsAllowedToUpdateOrDeactivate() Then
                MessageBox.Show("Adding a new evaluation is not allowed because the school year is ongoing.",
                            "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If


        If String.IsNullOrWhiteSpace(txtEvaluation.Text) Then
            MessageBox.Show("Please fill in all fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            OpenConnection()
            Dim checkQuery As String = "SELECT COUNT(*) FROM tbl_evaluation WHERE evaluation = @evaluation AND subjectID = @subjectID AND gradelvlID = @gradelvlID"
            Using checkCmd As New MySqlCommand(checkQuery, connection)
                checkCmd.Parameters.AddWithValue("@evaluation", txtEvaluation.Text.Trim())
                checkCmd.Parameters.AddWithValue("@subjectID", subjectID)
                checkCmd.Parameters.AddWithValue("@gradelvlID", gradelvlID)

                Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                If count > 0 Then
                    MessageBox.Show("This evaluation already exists!", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End Using

            Dim insertParameter As MySqlParameter() = {
                New MySqlParameter("@evaluation", txtEvaluation.Text.Trim()),
                New MySqlParameter("@subjectID", subjectID),
                New MySqlParameter("@gradelvlID", gradelvlID)
            }

            If ExecuteInsertQuery("INSERT INTO tbl_evaluation (evaluation, subjectID, gradelvlID) VALUES (@evaluation, @subjectID, @gradelvlID)", insertParameter) Then
                MessageBox.Show("Evaluation has been successfully saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtEvaluation.Text = ""
                DisplayQuestionnaire()
                txtEvaluation.Text = ""
            Else
                MessageBox.Show("Failed to insert evaluation.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub


    Public Sub DisplayQuestionnaire()
        Dim query As String = $"
        SELECT 
            e.evaluationID,
            e.Evaluation,
            s.subject AS 'Learning',
            g.grade AS 'Level'
        FROM tbl_evaluation e
        JOIN tbl_subjects s ON e.subjectID = s.subjectID
        JOIN tbl_gradelvl g ON e.gradelvlID = g.gradelvlID
        WHERE g.gradelvlID = {gradelvlID} AND  s.subjectID = {subjectID}"
        Dim hidecolumns As String() = {"evaluationID", "Learning", "Level"}
        PopulateDataGridView(query, connection, dgvevaluation, hidecolumns)
    End Sub

    Public evaluationID As Integer

    Public Sub DeleteEvaluation(ByVal evaluationID As Integer)
        Using conn As New MySqlConnection(connectionstring)
            conn.Open()
            Dim transaction As MySqlTransaction = conn.BeginTransaction()

            Try
                Dim updateQuery As String = "
                UPDATE tbl_evaluation
                SET STATUS = @status
                WHERE evaluationID = @ID"

                Dim updateCmd As New MySqlCommand(updateQuery, conn, transaction)
                updateCmd.Parameters.AddWithValue("@status", "Inactive")
                updateCmd.Parameters.AddWithValue("@ID", evaluationID)

                Dim rowsAffected As Integer = updateCmd.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    transaction.Commit()
                    MessageBox.Show("Evaluation deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Me.Close()
                Else
                    transaction.Rollback()
                    MessageBox.Show("No value to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

            Catch ex As MySqlException
                transaction.Rollback()
                If ex.Number = 1451 Then
                    MessageBox.Show("This evaluation cannot be deleted as it is linked to existing records.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            Catch ex As Exception
                transaction.Rollback()
                MessageBox.Show("Nagkaroon ng error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub



    Private Sub dgvevaluation_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvevaluation.CellClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub
        Dim selectedrow = dgvevaluation.Rows(e.RowIndex)
        evaluationID = If(IsDBNull(selectedrow.Cells("evaluationID").Value), 0, CInt(selectedrow.Cells("evaluationID").Value))
        txtEvaluation.Text = If(IsDBNull(selectedrow.Cells("evaluation").Value), String.Empty, selectedrow.Cells("evaluation").Value.ToString())
        Dim columnName As String = dgvevaluation.Columns(e.ColumnIndex).Name
        btnUpdate.Visible = True
        Guna2Button3.Visible = False

        If columnName = "Delete" Then

            If PreventUpdate() Then
                MessageBox.Show("Deleting is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If HasRelatedRecords(evaluationID) Then
                MessageBox.Show("Deleting is not allowed because this evaluation is linked to other records.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If evaluationID = 0 Then
                MessageBox.Show("Please select an evaluation to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If


            Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to delete this evaluation?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If confirm = DialogResult.Yes Then
                Try
                    DeleteEvaluation(evaluationID) '

                    DisplayQuestionnaire()
                    evaluationID = 0
                Catch ex As Exception
                    MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End If
    End Sub


    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If PreventUpdate() Then
            MessageBox.Show("Updating is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        If HasRelatedRecords(evaluationID) Then
            MessageBox.Show("Updating is not allowed because this evaluation is linked to other records.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        If String.IsNullOrWhiteSpace(txtEvaluation.Text) Then
            MessageBox.Show("Please fill in all fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            OpenConnection()

            Dim checkQuery As String = "SELECT COUNT(*) FROM tbl_evaluation WHERE evaluation = @evaluation AND subjectID = @subjectID AND gradelvlID = @gradelvlID AND evaluationID <> @evaluationID"
            Using checkCmd As New MySqlCommand(checkQuery, connection)
                checkCmd.Parameters.AddWithValue("@evaluation", txtEvaluation.Text.Trim())
                checkCmd.Parameters.AddWithValue("@subjectID", subjectID)
                checkCmd.Parameters.AddWithValue("@gradelvlID", gradelvlID)
                checkCmd.Parameters.AddWithValue("@evaluationID", evaluationID)

                Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                If count > 0 Then
                    MessageBox.Show("This evaluation already exists!", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End Using

            Dim updateParameters As MySqlParameter() = {
            New MySqlParameter("@evaluation", txtEvaluation.Text.Trim()),
            New MySqlParameter("@subjectID", subjectID),
            New MySqlParameter("@gradelvlID", gradelvlID),
            New MySqlParameter("@evaluationID", evaluationID)
        }

            ' Execute the UPDATE query
            Dim rowsAffected As Integer = ExecuteUpdateQuery("UPDATE tbl_evaluation SET evaluation = @evaluation, subjectID = @subjectID, gradelvlID = @gradelvlID WHERE evaluationID = @evaluationID", updateParameters)

            ' Check if the update was successful
            If rowsAffected > 0 Then
                MessageBox.Show("Evaluation has been successfully updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                btnUpdate.Visible = False
                Guna2Button3.Visible = True
                DisplayQuestionnaire()
                txtEvaluation.Text = ""
                evaluationID = 0
            Else
                MessageBox.Show("No evaluation has been updated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
                btnUpdate.Visible = False
                Guna2Button3.Visible = True
            End If

        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Function HasRelatedRecords(evaluationID As Integer) As Boolean
        Dim relatedTables As New List(Of String)

        Dim query As String = "
        SELECT TABLE_NAME, COLUMN_NAME 
        FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE 
        WHERE REFERENCED_TABLE_NAME = 'tbl_evaluation'
        AND REFERENCED_COLUMN_NAME = 'evaluationID'"

        OpenConnection()
        Dim cmd As New MySqlCommand(query, connection)
        Dim reader As MySqlDataReader = cmd.ExecuteReader()

        While reader.Read()
            relatedTables.Add(reader("TABLE_NAME").ToString())
        End While

        reader.Close()
        CloseConnection()

        For Each tableName In relatedTables
            If ExistsInTable(tableName, subjectID) Then
                Return True '
            End If
        Next

        Return False
    End Function

    Private Function ExistsInTable(tableName As String, evaluationID As Integer) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM " & tableName & " WHERE evaluationID = @ID"

        OpenConnection()
        Dim cmd As New MySqlCommand(query, connection)
        cmd.Parameters.AddWithValue("@ID", evaluationID)

        Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
        CloseConnection()

        Return count > 0
    End Function


End Class