Imports MySql.Data.MySqlClient
Public Class elementaryassessment

    Public employeeID As Integer = teacherdashoard.TeacherID

    Public assessmentID As Integer
    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtperformanceTask.TextChanged, txtquarterly.TextChanged, txtwrittenTask.TextChanged
        NotAllowed(sender)
    End Sub
    Private Sub elementaryassessment_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        comboboxvalue()
        cmbgradelvl.SelectedIndex = -1
        cmbsubject.SelectedIndex = -1
        txtperformanceTask.MaxLength = 2
        txtwrittenTask.MaxLength = 2
        txtquarterly.MaxLength = 2
        Guna2HtmlLabel4.Text = "Grade Level:"
        Guna2HtmlLabel1.Text = "Subject:"
        Guna2HtmlLabel2.Text = "Written Task (%)"
        Guna2HtmlLabel3.Text = "Performance Task (%)"
        Guna2HtmlLabel5.Text = "Quarterly Exam (%)"
    End Sub
    Private Sub ReloadData()
        For Each ctrl As Control In teacherdashoard.MainPanel.Controls
            If TypeOf ctrl Is teacherpanelassessment Then
                Dim panel As teacherpanelassessment = CType(ctrl, teacherpanelassessment)
                panel.DisplayAssessment()
                Exit For
            End If
        Next
        cmbgradelvl.SelectedIndex = -1
        cmbsubject.SelectedIndex = -1
        txtperformanceTask.Text = ""
        txtwrittenTask.Text = ""
        txtquarterly.Text = ""
    End Sub
    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub
#Region "TextBoxes Validation"
    Private Sub txtperformanceTask_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtperformanceTask.KeyPress
        HandleKeyPressNumbers(sender, e)
        If e.KeyChar = " "c Then
            e.Handled = True
        End If
    End Sub
    Private Sub txtperformanceTask_Leave(sender As Object, e As EventArgs) Handles txtperformanceTask.Leave
        ValidatesInputNumber(txtperformanceTask)
    End Sub

    Private Sub txtwrittenTask_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtwrittenTask.KeyPress
        HandleKeyPressNumbers(sender, e)
        If e.KeyChar = " "c Then
            e.Handled = True
        End If
    End Sub
    Private Sub txtwrittenTask_Leave(sender As Object, e As EventArgs) Handles txtwrittenTask.Leave
        ValidatesInputNumber(txtwrittenTask)
    End Sub
    Private Sub txtquarterly_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtquarterly.KeyPress
        HandleKeyPressNumbers(sender, e)
        If e.KeyChar = " "c Then
            e.Handled = True
        End If
    End Sub
    Private Sub txtquarterly_Leave(sender As Object, e As EventArgs) Handles txtquarterly.Leave
        ValidatesInputNumber(txtwrittenTask)
    End Sub
#End Region
    Public Sub comboboxvalue()
        Dim commandS As New MySqlCommand("
        SELECT DISTINCT 
            g.gradelvlID,
            g.grade,
            s.subject,
            s.subjectID,
            a.academic
        FROM tbl_schedules sched
        LEFT JOIN tbl_employee e ON sched.ID = e.ID
        LEFT JOIN tbl_subjects s ON sched.subjectID = s.subjectID
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        WHERE e.ID = @ID AND LOWER(a.academic) LIKE 'e%'
        GROUP BY g.gradelvlID
        ORDER BY g.grade;", connection)
        commandS.Parameters.AddWithValue("@ID", employeeID)

        Dim adapter As New MySqlDataAdapter(commandS)
        Dim dt As New DataTable

        adapter.Fill(dt)
        cmbgradelvl.DataSource = dt
        cmbgradelvl.DisplayMember = "grade"
        cmbgradelvl.ValueMember = "gradelvlID"
    End Sub


    Private Sub cmbgradelvl_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbgradelvl.SelectedIndexChanged
        If cmbgradelvl.SelectedItem IsNot Nothing Then
            Dim selectedRow As DataRowView = CType(cmbgradelvl.SelectedItem, DataRowView)
            Dim levelID = Convert.ToInt32(selectedRow("gradelvlID"))

            Dim commandS As New MySqlCommand($"
            SELECT 
                s.subject,
                s.subjectID
            FROM tbl_schedules sched
            LEFT JOIN tbl_employee e ON sched.ID = e.ID
            LEFT JOIN tbl_subjects s ON sched.subjectID = s.subjectID
            LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
            WHERE e.ID = {employeeID} AND g.gradelvlID = {levelID}
            GROUP BY s.subjectID", connection)
            Dim adapter As New MySqlDataAdapter(commandS)
            Dim dt As New DataTable

            adapter.Fill(dt)
            cmbsubject.DataSource = dt
            cmbsubject.DisplayMember = "subject"
            cmbsubject.ValueMember = "subjectID"
        End If
    End Sub

#Region "INSERT, UPDATE AND DELETE FUNCTIONS"
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Validation for empty fields
        If String.IsNullOrWhiteSpace(txtperformanceTask.Text) OrElse
       String.IsNullOrWhiteSpace(txtwrittenTask.Text) OrElse
       String.IsNullOrWhiteSpace(txtquarterly.Text) OrElse
       cmbgradelvl.SelectedIndex = -1 OrElse
       cmbsubject.SelectedIndex = -1 Then
            MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Convert values
        Dim writtentask As Decimal = Convert.ToDecimal(txtwrittenTask.Text)
        Dim performancetask As Decimal = Convert.ToDecimal(txtperformanceTask.Text)
        Dim quarterly As Decimal = Convert.ToDecimal(txtquarterly.Text)
        Dim totalassessment As Decimal = writtentask + performancetask + quarterly

        ' Validate total assessment
        If totalassessment > 100 Then
            MessageBox.Show("The total assessment score cannot exceed 100.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        ElseIf totalassessment <> 100 Then
            MessageBox.Show("The total assessment score must be exactly 100.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Check if the subject already has an assessment
        Dim query As String = "SELECT COUNT(*) FROM tbl_elemAssessment WHERE gradelvlID = @lvlID AND subjectID = @subjID AND ID = @employeeID"
        Dim checkParams As MySqlParameter() = {
        New MySqlParameter("@lvlID", cmbgradelvl.SelectedValue),
        New MySqlParameter("@subjID", cmbsubject.SelectedValue),
        New MySqlParameter("@employeeID", employeeID)
    }

        Dim existingCount As Integer = Convert.ToInt32(ExecuteScalarQuery(query, checkParams))

        If existingCount > 0 Then
            MessageBox.Show("This subject already has an assessment. Duplicate entries are not allowed.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim insertParams As MySqlParameter() = {
        New MySqlParameter("@lvlID", cmbgradelvl.SelectedValue),
        New MySqlParameter("@subjID", cmbsubject.SelectedValue),
        New MySqlParameter("@writtentask", txtwrittenTask.Text),
        New MySqlParameter("@performancetask", txtperformanceTask.Text),
        New MySqlParameter("@quarterly", txtquarterly.Text),
        New MySqlParameter("@status", "Active"),
        New MySqlParameter("@ID", employeeID)
    }

        If ExecuteInsertQuery("INSERT INTO tbl_elemAssessment 
        (gradelvlID, subjectID, writtentask, performancetask, quarterly, status, ID) 
        VALUES (@lvlID, @subjID, @writtentask, @performancetask, @quarterly, @status, @ID)", insertParams) Then
            MessageBox.Show("Assessment has been successfully saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadData()
        End If
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If String.IsNullOrWhiteSpace(txtperformanceTask.Text) OrElse
           String.IsNullOrWhiteSpace(txtwrittenTask.Text) OrElse
           String.IsNullOrWhiteSpace(txtquarterly.Text) OrElse
           cmbgradelvl.SelectedIndex = -1 OrElse
           cmbsubject.SelectedIndex = -1 Then
            MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim writtentask As Decimal = Convert.ToDecimal(txtwrittenTask.Text)
        Dim performancetask As Decimal = Convert.ToDecimal(txtperformanceTask.Text)
        Dim quarterly As Decimal = Convert.ToDecimal(txtquarterly.Text)
        Dim totalassessment As Decimal = writtentask + performancetask + quarterly

        If totalassessment > 100 Then
            MessageBox.Show("The total assessment score cannot exceed 100. Please review your input.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        ElseIf totalassessment <> 100 Then
            MessageBox.Show("The total assessment score must be exactly 100. Please verify your entries.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        Else
            UpdateAssessment()
        End If
    End Sub

    Public Sub UpdateAssessment()
        Try
            OpenConnection()

            ' Check if an assessment already exists for the same subject, grade level, and employee (excluding current assessment)
            Dim query As String = "SELECT COUNT(*) FROM tbl_elemAssessment WHERE gradelvlID = @lvlID AND subjectID = @subjID AND ID = @employeeID AND assessmentID <> @assessmentID"
            Dim checkParams As MySqlParameter() = {
                New MySqlParameter("@lvlID", cmbgradelvl.SelectedValue),
                New MySqlParameter("@subjID", cmbsubject.SelectedValue),
                New MySqlParameter("@employeeID", employeeID),
                New MySqlParameter("@assessmentID", assessmentID)
            }

            Dim existingCount As Integer = Convert.ToInt32(ExecuteScalarQuery(query, checkParams))

            If existingCount > 0 Then
                MessageBox.Show("This subject already has an assessment. Duplicate entries are not allowed.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim checkIfSubjectAssessment As New MySqlCommand("
            SELECT COUNT(*) FROM tbl_elemassessment 
            WHERE subjectID = @subjectID 
            AND gradelvlID = @gradelvlID 
            AND ID = @employeeID 
            AND assessmentID <> @assessmentID", connection)
            checkIfSubjectAssessment.Parameters.AddWithValue("@subjectID", cmbsubject.SelectedValue)
            checkIfSubjectAssessment.Parameters.AddWithValue("@gradelvlID", cmbgradelvl.SelectedValue)
            checkIfSubjectAssessment.Parameters.AddWithValue("@employeeID", employeeID)
            checkIfSubjectAssessment.Parameters.AddWithValue("@assessmentID", assessmentID)

            If Convert.ToInt32(checkIfSubjectAssessment.ExecuteScalar()) > 0 Then
                MessageBox.Show($"This assessment for this subject already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            Else
                If assessmentID > 0 Then
                    Dim updateQuery As String = "
                UPDATE tbl_elemAssessment
                SET
                    gradelvlID = @gradelvlID,
                    subjectID = @subjectID,
                    writtentask = @writtentask,
                    performancetask = @performancetask,
                    quarterly = @quarterly,
                    ID = @ID
                WHERE
                    assessmentID = @assessmentID
                    AND (
                        gradelvlID <> @gradelvlID OR
                        subjectID <> @subjectID OR
                        writtentask <> @writtentask OR 
                        performancetask <> @performancetask OR
                        quarterly <> @quarterly OR
                        ID <> @ID)"

                    ' Add parameters to the update query
                    Dim updateParameters As MySqlParameter() = {
                    New MySqlParameter("@gradelvlID", cmbgradelvl.SelectedValue),
                    New MySqlParameter("@subjectID", cmbsubject.SelectedValue),
                    New MySqlParameter("@writtentask", txtwrittenTask.Text),
                    New MySqlParameter("@performancetask", txtperformanceTask.Text),
                    New MySqlParameter("@quarterly", txtquarterly.Text),
                    New MySqlParameter("@ID", employeeID),
                    New MySqlParameter("@assessmentID", assessmentID) ' Correct parameter name for assessmentID
                }

                    ' Execute the update query and get the number of affected rows
                    Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

                    ' Handle the result of the update
                    If rowsAffected > 0 Then
                        MessageBox.Show("Assessment Updated Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        ReloadData()
                        assessmentID = 0
                    End If
                Else
                    MessageBox.Show("Theres no value to update", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End If
        Catch ex As Exception
            Console.WriteLine("Error: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If PreventUpdate() Then
            MessageBox.Show("Deleting this assessment is not allowed, because this assessment is currently using in this school year.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim tableName As String = "tbl_elemAssessment"
        Dim condition As String = "assessmentID = @assessmentID"
        Dim parameters As MySqlParameter() = {New MySqlParameter("@assessmentID", assessmentID)}

        If ExecuteDeleteQuery(tableName, condition, parameters) Then
            MessageBox.Show("Assessment has been deleted .", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadData()
            assessmentID = 0
        Else
            MessageBox.Show("Failed to delete record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

#End Region
End Class