Imports MySql.Data.MySqlClient
Public Class stdgradepanel
    Public studentIDs As Integer
    Public sectID As Integer
    Public SubjctID As Integer = teacherpanelgrade.SubjectsID
    Public quarterInfo = GetActiveQuarterInfo()
    Public syID As Integer = GetActiveSchoolYear()
    Public quarter As String = quarterInfo.Item2
    Public quarterID As Integer = quarterInfo.Item1

    Public RecordIDs As Integer

#Region "All About Forms"
    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles _
    txtWrittenTaskName.TextChanged, txtwrittentaskItem.TextChanged, txtwrittenTaskScore.TextChanged,
    txtPerformanceScore.TextChanged, txtperformanceTaskItem.TextChanged, txtperformanceTaskName.TextChanged,
    txtQuarterlyExamName.TextChanged, txtQuarterlyItems.TextChanged, txtQuarterlyScore.TextChanged,
    txttotalperformancetask.TextChanged, txttotalwrittentask.TextChanged, txttotalquarterly.TextChanged,
    txtfinalgrade.TextChanged

        NotAllowed(sender)
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub
    Private Sub stdgradepanel_Load(sender As Object, e As EventArgs) Handles Me.Load
        DisplayRecord()
        Buttons()
        DisplayValue()
        txtfinalgrade.ReadOnly = True
        txttotalperformancetask.ReadOnly = True
        txttotalwrittentask.ReadOnly = True
        txttotalquarterly.ReadOnly = True
        lblsy.Text = GetActiveSchoolYearString()
        lblQuarter.Text = quarter
        Guna2HtmlLabel1.Text = "Name :"
        Guna2HtmlLabel11.Text = "Name :"
        Guna2HtmlLabel12.Text = "Name :"
        Guna2HtmlLabel15.Text = "Name :"
        Guna2HtmlLabel17.Text = "Item :"
        Guna2HtmlLabel7.Text = "Item :"
        Guna2HtmlLabel8.Text = "School Year :"
        Guna2HtmlLabel14.Text = "Item :"
        Guna2HtmlLabel10.Text = "Score :"
        Guna2HtmlLabel13.Text = "Score :"
        Guna2HtmlLabel16.Text = "Score :"
        Guna2HtmlLabel2.Text = "Subject :"
        Guna2HtmlLabel3.Text = "Grade Level :"
        Guna2HtmlLabel4.Text = "Section :"
        Guna2HtmlLabel5.Text = "Quarter :"
        lblWrittenTask.Text = "Written Task :"
        lblPerformanceTask.Text = "Performance Task :"
        lblQuarterlyExam.Text = "Quarterly Exam :"
        lbltotalwrittenTask.Text = "Total Written Task -"
        lbltotalperformancetask.Text = "Performance Task -"
        lbltotalquarterly.Text = "Total Quarterly Exam -"
        lblfinalgrade.Text = "Final Grade -"
        lblwrittentaskpercentage.Text = "0.00%"
        lblperformancepercentage.Text = "0.00%"
        lblquarterlypercentage.Text = "0.00%"

        btnSaveWrittenTask.Location = New Point(300, 44)
        btnSavePerformanceTask.Location = New Point(300, 44)
        btnSaveQuarterly.Location = New Point(300, 47)

        dgvwrittenworks.Size = New Size(480, 435)
        dgvperformancetask.Size = New Size(480, 435)
        dgvquarterly.Size = New Size(480, 435)

        lblwrittentaskpercentage.Location = New Point(120, 47)
        lblperformancepercentage.Location = New Point(665, 44)
        lblquarterlypercentage.Location = New Point(1150, 45)
        lblwrittentaskpercentage.Text = GetWrittenTaskPercentage()
        lblperformancepercentage.Text = GetPerformanceTaskPercentage()
        lblquarterlypercentage.Text = GetQuarterlyPercentage()

        txttotalwrittentask.Location = New Point(418, 630)
        lbltotalwrittenTask.Location = New Point(265, 635)

        lblfinalgrade.Location = New Point(265, 635)

        txttotalperformancetask.Location = New Point(930, 630)
        lbltotalperformancetask.Location = New Point(785, 635)

        txttotalquarterly.Location = New Point(1430, 630)
        lbltotalquarterly.Location = New Point(1250, 635)

        txtfinalgrade.Location = New Point(1430, 680)
        lblfinalgrade.Location = New Point(1315, 680)
        btnSave.Location = New Point(1435, 720)
        btnCompute.Location = New Point(1320, 720)

        btnUpdateWrittenTask.Location = New Point(300, 44)
        btnUpdatePerformanceTask.Location = New Point(300, 44)
        btnUpdateQuarterly.Location = New Point(300, 47)

        TextBoxValidations()
    End Sub

    Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles Me.Resize
        Dim spacing As Integer = 10
        Dim bottomMargin As Integer = 50
        Dim raisePanels As Integer = 30

        Dim panelWidth As Integer = (Me.ClientSize.Width - (4 * spacing)) \ 3
        Dim topMargin As Integer = 80
        Dim panelHeight As Integer = Math.Max((Me.ClientSize.Height \ 2) - bottomMargin, 200)

        WrittenTaskPanel.Width = panelWidth
        WrittenTaskPanel.Left = spacing
        WrittenTaskPanel.Top = topMargin
        WrittenTaskPanel.Height = panelHeight + 150

        PerformanceTaskPanel.Width = panelWidth
        PerformanceTaskPanel.Left = WrittenTaskPanel.Right + spacing
        PerformanceTaskPanel.Top = topMargin
        PerformanceTaskPanel.Height = panelHeight + 150

        QuarterlyExamPanel.Width = panelWidth
        QuarterlyExamPanel.Left = PerformanceTaskPanel.Right + spacing
        QuarterlyExamPanel.Top = topMargin
        QuarterlyExamPanel.Height = panelHeight + 150

        lblWrittenTask.Left = WrittenTaskPanel.Left
        lblPerformanceTask.Left = PerformanceTaskPanel.Left
        lblQuarterlyExam.Left = QuarterlyExamPanel.Left

        lblWrittenTask.Top = WrittenTaskPanel.Top - lblWrittenTask.Height - 20
        lblPerformanceTask.Top = PerformanceTaskPanel.Top - lblPerformanceTask.Height - 20
        lblQuarterlyExam.Top = QuarterlyExamPanel.Top - lblQuarterlyExam.Height - 20

        WrittenTaskPanel.BorderStyle = BorderStyle.FixedSingle
        PerformanceTaskPanel.BorderStyle = BorderStyle.FixedSingle
        QuarterlyExamPanel.BorderStyle = BorderStyle.FixedSingle

        WrittenTaskPanel.Padding = New Padding(0, 0, 0, 5)
        PerformanceTaskPanel.Padding = New Padding(0, 0, 0, 5)
        QuarterlyExamPanel.Padding = New Padding(0, 0, 0, 5)

        Me.Padding = New Padding(0, 0, 0, 10)
    End Sub

#End Region

#Region "TextBoxes Validation"
    Public Sub TextBoxValidations()
        txtQuarterlyItems.Text = txtQuarterlyItems.Text.Trim()
        txtQuarterlyScore.Text = txtQuarterlyScore.Text.Trim()
        txtperformanceTaskItem.Text = txtperformanceTaskItem.Text.Trim()
        txtPerformanceScore.Text = txtPerformanceScore.Text.Trim()
        txtwrittentaskItem.Text = txtwrittentaskItem.Text.Trim()
        txtwrittenTaskScore.Text = txtwrittenTaskScore.Text.Trim()

        AddHandler txtQuarterlyItems.KeyPress, AddressOf ValidateInput
        AddHandler txtQuarterlyScore.KeyPress, AddressOf ValidateInput
        AddHandler txtperformanceTaskItem.KeyPress, AddressOf ValidateInput
        AddHandler txtPerformanceScore.KeyPress, AddressOf ValidateInput
        AddHandler txtwrittentaskItem.KeyPress, AddressOf ValidateInput
        AddHandler txtwrittenTaskScore.KeyPress, AddressOf ValidateInput
    End Sub

    Private Sub txtQuarterlyScore_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQuarterlyScore.KeyPress
        HandleKeyPressNumbers(sender, e)
        txtQuarterlyScore.MaxLength = 3
        If e.KeyChar = " "c Then
            e.Handled = True
        End If
    End Sub
    Private Sub txtQuarterlyScore_Leave(sender As Object, e As EventArgs) Handles txtQuarterlyScore.Leave
        ValidatesInputNumber(txtQuarterlyScore)
    End Sub

    Private Sub txtQuarterlyItems_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQuarterlyItems.KeyPress
        HandleKeyPressNumbers(sender, e)
        txtQuarterlyItems.MaxLength = 3
        If e.KeyChar = " "c Then
            e.Handled = True
        End If
    End Sub
    Private Sub txtQuarterlyItems_Leave(sender As Object, e As EventArgs) Handles txtQuarterlyItems.Leave
        ValidatesInputNumber(txtQuarterlyItems)
    End Sub
    Private Sub txtperformanceTaskItem_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtperformanceTaskItem.KeyPress
        HandleKeyPressNumbers(sender, e)
        txtperformanceTaskItem.MaxLength = 3
        If e.KeyChar = " "c Then
            e.Handled = True
        End If
    End Sub
    Private Sub txtperformanceTaskItem_Leave(sender As Object, e As EventArgs) Handles txtperformanceTaskItem.Leave
        ValidatesInputNumber(txtperformanceTaskItem)
    End Sub

    Private Sub txtPerformanceScore_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPerformanceScore.KeyPress
        HandleKeyPressNumbers(sender, e)
        txtPerformanceScore.MaxLength = 3
        If e.KeyChar = " "c Then
            e.Handled = True
        End If
    End Sub
    Private Sub txtPerformanceScore_Leave(sender As Object, e As EventArgs) Handles txtPerformanceScore.Leave
        ValidatesInputNumber(txtPerformanceScore)
    End Sub
    Private Sub txtwrittentaskItem_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtwrittentaskItem.KeyPress
        HandleKeyPressNumbers(sender, e)
        txtwrittentaskItem.MaxLength = 3
        If e.KeyChar = " "c Then
            e.Handled = True
        End If
    End Sub
    Private Sub txtwrittentaskItem_Leave(sender As Object, e As EventArgs) Handles txtwrittentaskItem.Leave
        ValidatesInputNumber(txtwrittentaskItem)
    End Sub

    Private Sub txtwrittenTaskScore_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtwrittenTaskScore.KeyPress
        HandleKeyPressNumbers(sender, e)
        txtwrittenTaskScore.MaxLength = 3
        If e.KeyChar = " "c Then
            e.Handled = True
        End If
    End Sub
    Private Sub txtwrittenTaskScore_Leave(sender As Object, e As EventArgs) Handles txtwrittenTaskScore.Leave
        ValidatesInputNumber(txtwrittenTaskScore)
    End Sub
#End Region

#Region "Display WrittenTask, PerformanceTask and QuarterlyExam"
    Public Sub Buttons()
        Dim buttonColumnOne As New DataGridViewImageColumn()
        buttonColumnOne.HeaderText = "Action"
        buttonColumnOne.Name = "Delete"
        buttonColumnOne.Image = My.Resources.icons8_trash_90
        buttonColumnOne.Width = 50
        buttonColumnOne.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        buttonColumnOne.ImageLayout = DataGridViewImageCellLayout.Zoom
        dgvwrittenworks.Columns.Add(buttonColumnOne)

        Dim buttonColumnTwo As New DataGridViewImageColumn()
        buttonColumnTwo.HeaderText = "Action"
        buttonColumnTwo.Name = "Delete"
        buttonColumnTwo.Image = My.Resources.icons8_trash_90
        buttonColumnTwo.Width = 50
        buttonColumnTwo.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        buttonColumnTwo.ImageLayout = DataGridViewImageCellLayout.Zoom
        dgvperformancetask.Columns.Add(buttonColumnTwo)

        Dim buttonColumnThree As New DataGridViewImageColumn()
        buttonColumnThree.HeaderText = "Action"
        buttonColumnThree.Name = "Delete"
        buttonColumnThree.Image = My.Resources.icons8_trash_90
        buttonColumnThree.Width = 50
        buttonColumnThree.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        buttonColumnThree.ImageLayout = DataGridViewImageCellLayout.Zoom
        dgvquarterly.Columns.Add(buttonColumnThree)
    End Sub


    Public Sub DisplayRecord()
        TextBoxValidations()
        Dim writtenworkquery As String = $"
        SELECT
            tg.gradeRecordID,
            st.studentID,
            sub.subjectID,
            tg.Date,
            tg.assessmentName AS 'Assessment Name',
            tg.assessmentType,
            tg.noOfItems AS 'Number Of Items',
            tg.Score,
            q.quarterID,
            sy.schoolyrID
        FROM tbl_graderecords tg
        LEFT JOIN tbl_students st ON tg.studentID = st.studentID
        LEFT JOIN tbl_subjects sub ON tg.subjectID = sub.subjectID
        LEFT JOIN tbl_quarter q ON tg.quarterID = q.quarterID
        LEFT JOIN tbl_schoolyr sy ON tg.schoolyrID = sy.schoolyrID
        WHERE tg.assessmentType = 'Written Task' 
        AND q.quarterID = {quarterID} 
        AND sy.schoolyrID = {syID}
        AND sub.subjectID = {SubjctID}
        AND st.studentID = {studentIDs}
        ORDER BY tg.Date DESC;"

        Dim hidewrittenworkcolumns As String() = {"gradeRecordID", "studentID", "subjectID", "assessmentType", "quarterID", "schoolyrID"}
        PopulateDataGridView(writtenworkquery, connection, dgvwrittenworks, hidewrittenworkcolumns)

        Dim performancetaskquery As String = $"
        SELECT
            tg.gradeRecordID,
            st.studentID,
            sub.subjectID,
            tg.Date,
            tg.assessmentName AS 'Assessment Name',
            tg.assessmentType,
            tg.noOfItems AS 'Number Of Items',
            tg.Score,
            q.quarterID,
            sy.schoolyrID
        FROM tbl_graderecords tg
        LEFT JOIN tbl_students st ON tg.studentID = st.studentID
        LEFT JOIN tbl_subjects sub ON tg.subjectID = sub.subjectID
        LEFT JOIN tbl_quarter q ON tg.quarterID = q.quarterID
        LEFT JOIN tbl_schoolyr sy ON tg.schoolyrID = sy.schoolyrID
        WHERE tg.assessmentType = 'Performance Task'
        AND q.quarterID = {quarterID} 
        AND sy.schoolyrID = {syID}
        AND sub.subjectID = {SubjctID}
        AND st.studentID = {studentIDs}
        ORDER BY tg.Date DESC;"

        Dim hideperformancetaskcolumns As String() = {"gradeRecordID", "studentID", "subjectID", "assessmentType", "quarterID", "schoolyrID"}
        PopulateDataGridView(performancetaskquery, connection, dgvperformancetask, hideperformancetaskcolumns)


        Dim quarterlyexamquery As String = $"
        SELECT
            tg.gradeRecordID,
            st.studentID,
            sub.subjectID,
            tg.Date,
            tg.assessmentName AS 'Assessment Name',
            tg.assessmentType,
            tg.noOfItems AS 'Number Of Items',
            tg.Score,
            q.quarterID,
            sy.schoolyrID
        FROM tbl_graderecords tg
        LEFT JOIN tbl_students st ON tg.studentID = st.studentID
        LEFT JOIN tbl_subjects sub ON tg.subjectID = sub.subjectID
        LEFT JOIN tbl_quarter q ON tg.quarterID = q.quarterID
        LEFT JOIN tbl_schoolyr sy ON tg.schoolyrID = sy.schoolyrID
        WHERE tg.assessmentType = 'Quarterly Exam'
        AND q.quarterID = {quarterID} 
        AND sy.schoolyrID = {syID}
        AND sub.subjectID = {SubjctID}
        AND st.studentID = {studentIDs}
        ORDER BY tg.Date DESC;"

        Dim hidequarterlycolumns As String() = {"gradeRecordID", "studentID", "subjectID", "assessmentType", "quarterID", "schoolyrID"}
        PopulateDataGridView(quarterlyexamquery, connection, dgvquarterly, hidequarterlycolumns)
    End Sub


#End Region

#Region "Save WrittenTask, PerformanceTask and QuarterlyExam"
    Public Function CheckIfSubmitted() As Boolean
        Try
            OpenConnection()

            Dim finalGradesQuery As String = "SELECT COUNT(*) FROM tbl_finalGrades 
        WHERE studentID = @studentID AND subjectID = @subjectID
        AND quarterID = @quarterID AND schoolyrID = @schoolyrID AND status = @status"

            Dim finalGradesParams As MySqlParameter() = {
                New MySqlParameter("@studentID", studentIDs),
                New MySqlParameter("@subjectID", SubjctID),
                New MySqlParameter("@quarterID", quarterID),
                New MySqlParameter("@schoolyrID", syID),
                New MySqlParameter("@status", "Submitted")
            }

            Dim finalGradesCount As Integer = Convert.ToInt32(ExecuteScalarQuery(finalGradesQuery, finalGradesParams))

            CloseConnection()

            If finalGradesCount > 0 Then
                MessageBox.Show("Final grades for this student have already been recorded. Adding or modifying records is not allowed.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return True
            End If

            Return False

        Catch ex As Exception
            MessageBox.Show("Error in CheckIfSubmitted: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function


    Private Sub btnSaveWrittenTask_Click(sender As Object, e As EventArgs) Handles btnSaveWrittenTask.Click
        ' Check for empty fields
        If String.IsNullOrWhiteSpace(txtWrittenTaskName.Text) OrElse
       String.IsNullOrWhiteSpace(txtwrittentaskItem.Text) OrElse
       String.IsNullOrWhiteSpace(txtwrittenTaskScore.Text) Then
            MessageBox.Show("Please fill in all the required fields to record a Written Task.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not ValidateActiveQuarterAndSchoolYear(quarterID, syID) Then
            Return
        End If

        If CheckIfSubmitted() = True Then
            MessageBox.Show("CheckIfSubmitted() returned True. This means the student already has final grades recorded.", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim writtenTaskITem As Integer = Convert.ToInt32(txtwrittentaskItem.Text)
        Dim writtenTaskScore As Integer = Convert.ToInt32(txtwrittenTaskScore.Text)
        If writtenTaskScore > writtenTaskITem Then
            MessageBox.Show("Written Task Score cannot be greater than the number of Written Task Items.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        ' Check if the student has already 10 Written Tasks recorded
        Dim query As String = "SELECT COUNT(*) FROM tbl_graderecords 
                           WHERE studentID = @studentID 
                           AND subjectID = @subjectID 
                           AND quarterID = @quarterID 
                           AND assessmentType = 'Written Task'
                           AND schoolyrID = @schoolyrID"

        Dim countParams As MySqlParameter() = {
        New MySqlParameter("@studentID", studentIDs),
        New MySqlParameter("@subjectID", SubjctID),
        New MySqlParameter("@quarterID", quarterID),
        New MySqlParameter("@schoolyrID", syID)
    }

        Dim existingCount As Integer = Convert.ToInt32(ExecuteScalarQuery(query, countParams))

        If existingCount >= 10 Then
            MessageBox.Show("Maximum of 10 Written Tasks allowed per student in a subject per quarter!", "Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Check if the assessment name already exists for the same student
        Dim existingAssessmentQuery As String = "SELECT COUNT(*) FROM tbl_graderecords 
                                             WHERE studentID = @studentID 
                                             AND subjectID = @subjectID 
                                             AND quarterID = @quarterID 
                                             AND assessmentType = 'Written Task'
                                             AND LOWER(REPLACE(assessmentName, ' ', '')) = LOWER(REPLACE(@assessmentName, ' ', ''))
                                             AND schoolyrID = @schoolyrID"

        Dim countAssessmentParams As MySqlParameter() = {
        New MySqlParameter("@studentID", studentIDs),
        New MySqlParameter("@subjectID", SubjctID),
        New MySqlParameter("@quarterID", quarterID),
        New MySqlParameter("@assessmentName", txtWrittenTaskName.Text.Trim()),
        New MySqlParameter("@schoolyrID", syID)
    }

        Dim existingAssessment As Integer = Convert.ToInt32(ExecuteScalarQuery(existingAssessmentQuery, countAssessmentParams))

        If existingAssessment >= 1 Then
            MessageBox.Show($"This Assessment '{txtWrittenTaskName.Text}' for Written Task already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Insert new Written Task
        Dim parameters As MySqlParameter() = {
        New MySqlParameter("@studentID", studentIDs),
        New MySqlParameter("@assessmentType", "Written Task"),
        New MySqlParameter("@assessmentName", txtWrittenTaskName.Text),
        New MySqlParameter("@noOfItems", txtwrittentaskItem.Text),
        New MySqlParameter("@subjectID", SubjctID),
        New MySqlParameter("@score", txtwrittenTaskScore.Text),
        New MySqlParameter("@quarterID", quarterID),
        New MySqlParameter("@schoolyrID", syID),
        New MySqlParameter("@Date", DateTime.Today)
    }

        If ExecuteInsertQuery("INSERT INTO tbl_graderecords 
                          (studentID, subjectID, assessmentType, assessmentName, noOfItems, score, quarterID, schoolyrID, Date) 
                          VALUES (@studentID, @subjectID, @assessmentType, @assessmentName, @noOfItems, @score, @quarterID, @schoolyrID, @Date)", parameters) Then
            MessageBox.Show("Written Task Successfully Recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            DisplayRecord()
            txtwrittentaskItem.Text = " "
            txtwrittenTaskScore.Text = " "
            txtWrittenTaskName.Text = " "
        End If
    End Sub


    Private Sub btnSavePerformanceTask_Click(sender As Object, e As EventArgs) Handles btnSavePerformanceTask.Click
        If String.IsNullOrWhiteSpace(txtperformanceTaskName.Text) OrElse String.IsNullOrWhiteSpace(txtperformanceTaskItem.Text) OrElse String.IsNullOrWhiteSpace(txtPerformanceScore.Text) Then
            MessageBox.Show("Please fill in all the required fields to record a Performance Task.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not ValidateActiveQuarterAndSchoolYear(quarterID, syID) Then
            Return ' Stop execution if validation fails
        End If

        If CheckIfSubmitted() = True Then
            MessageBox.Show("CheckIfSubmitted() returned True. This means the student already has final grades recorded.", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If



        Dim PerformanceTaskItem As Integer = Convert.ToInt32(txtperformanceTaskItem.Text)
        Dim PerformanceTaskScore As Integer = Convert.ToInt32(txtPerformanceScore.Text)
        If PerformanceTaskScore > PerformanceTaskItem Then
            MessageBox.Show("Performance Task Score cannot be greater than the number of Performance Task Items.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim query As String = "SELECT COUNT(*) FROM tbl_graderecords 
                           WHERE studentID = @studentID 
                           AND subjectID = @subjectID 
                           AND quarterID = @quarterID 
                           AND assessmentType = 'Performance Task'
                           AND schoolyrID = @schoolyrID"

        Dim countParams As MySqlParameter() = {
        New MySqlParameter("@studentID", studentIDs),
        New MySqlParameter("@subjectID", SubjctID),
        New MySqlParameter("@quarterID", quarterID),
        New MySqlParameter("@schoolyrID", syID)
    }

        Dim existingCount As Integer = Convert.ToInt32(ExecuteScalarQuery(query, countParams))

        If existingCount >= 10 Then
            MessageBox.Show("Maximum of 10 Performance Tasks allowed per student in a subject per quarter!", "Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim existingAssessmentQuery As String = "SELECT COUNT(*) FROM tbl_graderecords 
                           WHERE studentID = @studentID 
                           AND subjectID = @subjectID 
                           AND quarterID = @quarterID 
                           AND assessmentType = 'Performance Task'
                           AND LOWER(REPLACE(assessmentName, ' ', '')) = LOWER(REPLACE(@assessmentName, ' ', ''))
                           AND schoolyrID = @schoolyrID"

        Dim countAssessmentParams As MySqlParameter() = {
        New MySqlParameter("@studentID", studentIDs),
        New MySqlParameter("@subjectID", SubjctID),
        New MySqlParameter("@quarterID", quarterID),
        New MySqlParameter("@assessmentName", txtperformanceTaskName.Text.Trim()),
        New MySqlParameter("@schoolyrID", syID)
    }

        Dim existingAssessment As Integer = Convert.ToInt32(ExecuteScalarQuery(existingAssessmentQuery, countAssessmentParams))

        If existingAssessment >= 1 Then
            MessageBox.Show($"This Assessment '{txtperformanceTaskName.Text}' for Performance Task already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim parameters As MySqlParameter() = {
        New MySqlParameter("@studentID", studentIDs),
        New MySqlParameter("@assessmentType", "Performance Task"),
        New MySqlParameter("@assessmentName", txtperformanceTaskName.Text),
        New MySqlParameter("@noOfItems", txtperformanceTaskItem.Text),
        New MySqlParameter("@subjectID", SubjctID),
        New MySqlParameter("@score", txtPerformanceScore.Text),
        New MySqlParameter("@quarterID", quarterID),
        New MySqlParameter("@schoolyrID", syID),
        New MySqlParameter("@Date", DateTime.Today)
    }

        If ExecuteInsertQuery("INSERT INTO tbl_graderecords
        (studentID, subjectID, assessmentType, assessmentName, noOfItems, score, quarterID, schoolyrID, Date) 
        VALUES (@studentID, @subjectID, @assessmentType, @assessmentName, @noOfItems, @score, @quarterID, @schoolyrID, @Date)", parameters) Then
            MessageBox.Show("Performance Task Successfully Recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            DisplayRecord()
            txtperformanceTaskItem.Text = " "
            txtperformanceTaskName.Text = " "
            txtPerformanceScore.Text = " "
        End If
    End Sub


    Private Sub btnSaveQuarterly_Click(sender As Object, e As EventArgs) Handles btnSaveQuarterly.Click
        If String.IsNullOrWhiteSpace(txtQuarterlyExamName.Text) OrElse String.IsNullOrWhiteSpace(txtQuarterlyItems.Text) OrElse String.IsNullOrWhiteSpace(txtQuarterlyScore.Text) Then
            MessageBox.Show("Please fill in all the required fields to record a Quarterly Exam.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not ValidateActiveQuarterAndSchoolYear(quarterID, syID) Then
            Return ' Stop execution if validation fails
        End If

        If CheckIfSubmitted() = True Then
            MessageBox.Show("CheckIfSubmitted() returned True. This means the student already has final grades recorded.", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If


        Dim QuarterlyItem = Convert.ToInt32(txtQuarterlyItems.Text)
        Dim QuarterlyScore = Convert.ToInt32(txtQuarterlyScore.Text)
        If QuarterlyScore > QuarterlyItem Then
            MessageBox.Show("Quarterly Exam Score cannot be greater than the number of Quarterly Exam Items.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim query As String = "SELECT COUNT(*) FROM tbl_graderecords 
                           WHERE studentID = @studentID 
                           AND subjectID = @subjectID 
                           AND quarterID = @quarterID 
                           AND assessmentType = 'Quarterly Exam'
                           AND schoolyrID = @schoolyrID"

        Dim countParams As MySqlParameter() = {
            New MySqlParameter("@studentID", studentIDs),
            New MySqlParameter("@subjectID", SubjctID),
            New MySqlParameter("@quarterID", quarterID),
            New MySqlParameter("@schoolyrID", syID)
        }


        Dim existingCount As Integer = Convert.ToInt32(ExecuteScalarQuery(query, countParams))

        If existingCount >= 1 Then
            MessageBox.Show("Only one Quarterly Exam is allowed per student in a subject per quarter!", "Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim existingAssessmentQuery As String = "SELECT COUNT(*) FROM tbl_graderecords 
                           WHERE studentID = @studentID 
                           AND subjectID = @subjectID 
                           AND quarterID = @quarterID 
                           AND assessmentType = 'Quarterly Exam'
                           AND LOWER(REPLACE(assessmentName, ' ', '')) = LOWER(REPLACE(@assessmentName, ' ', ''))
                           AND schoolyrID = @schoolyrID"

        Dim countAssessmentParams As MySqlParameter() = {
            New MySqlParameter("@studentID", studentIDs),
            New MySqlParameter("@subjectID", SubjctID),
            New MySqlParameter("@quarterID", quarterID),
            New MySqlParameter("@assessmentName", txtQuarterlyExamName.Text.Trim()),
            New MySqlParameter("@schoolyrID", syID)
        }

        Dim existingAssessment As Integer = Convert.ToInt32(ExecuteScalarQuery(existingAssessmentQuery, countAssessmentParams))

        If existingAssessment >= 1 Then
            MessageBox.Show($"This Quarterly Assessment '{txtQuarterlyExamName.Text}' are already exists.", "Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim parameters As MySqlParameter() = {
            New MySqlParameter("@studentID", studentIDs),
            New MySqlParameter("@assessmentType", "Quarterly Exam"),
            New MySqlParameter("@assessmentName", txtQuarterlyExamName.Text),
            New MySqlParameter("@noOfItems", txtQuarterlyItems.Text),
            New MySqlParameter("@subjectID", SubjctID),
            New MySqlParameter("@score", txtQuarterlyScore.Text),
            New MySqlParameter("@quarterID", quarterID),
            New MySqlParameter("@schoolyrID", syID),
            New MySqlParameter("@Date", DateTime.Today)
        }

        If ExecuteInsertQuery("INSERT INTO tbl_graderecords
    (studentID, subjectID, assessmentType, assessmentName, noOfItems, score, quarterID, schoolyrID, Date)
    VALUES (@studentID, @subjectID, @assessmentType, @assessmentName, @noOfItems, @score, @quarterID, @schoolyrID, @Date)", parameters) Then
            MessageBox.Show("Quarterly Exam Successfully Recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            DisplayRecord()
            txtQuarterlyScore.Text = " "
            txtQuarterlyItems.Text = " "
            txtQuarterlyExamName.Text = " "
        End If
    End Sub


#End Region

#Region "CellClick Event For Deletion"
    Private Sub dgvwrittenworks_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvwrittenworks.CellClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub

        Dim selectedRow = dgvwrittenworks.Rows(e.RowIndex)
        Dim RecordID As Integer = If(IsDBNull(selectedRow.Cells("gradeRecordID").Value), 0, CInt(selectedRow.Cells("gradeRecordID").Value))
        Dim columnName As String = dgvwrittenworks.Columns(e.ColumnIndex).Name

        If columnName = "Delete" Then
            If CheckIfSubmitted() = True Then
                MessageBox.Show("CheckIfSubmitted() returned True. This means the student already has final grades recorded.", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            If RecordID > 0 AndAlso MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                Dim success As Boolean = ExecuteDeleteQuery("tbl_graderecords", "gradeRecordID = @RecordID", New MySqlParameter() {New MySqlParameter("@RecordID", RecordID)})

                If success Then
                    dgvwrittenworks.Rows.RemoveAt(e.RowIndex)
                    MessageBox.Show("Record deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Failed to delete the record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Else
            If RecordID > 0 Then
                txtWrittenTaskName.Text = If(IsDBNull(selectedRow.Cells("Assessment Name").Value), String.Empty, selectedRow.Cells("Assessment Name").Value.ToString())
                txtwrittentaskItem.Text = If(IsDBNull(selectedRow.Cells("Number Of Items").Value), String.Empty, selectedRow.Cells("Number Of Items").Value.ToString())
                txtwrittenTaskScore.Text = If(IsDBNull(selectedRow.Cells("Score").Value), String.Empty, selectedRow.Cells("Score").Value.ToString())
                RecordIDs = RecordID
                btnUpdateWrittenTask.Visible = True
                btnSaveWrittenTask.Visible = False

            End If
        End If
    End Sub

    Private Sub dgvperformancetask_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvperformancetask.CellClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub

        Dim selectedRow = dgvperformancetask.Rows(e.RowIndex)
        Dim RecordID As Integer = If(IsDBNull(selectedRow.Cells("gradeRecordID").Value), 0, CInt(selectedRow.Cells("gradeRecordID").Value))
        Dim columnName As String = dgvperformancetask.Columns(e.ColumnIndex).Name

        If columnName = "Delete" Then
            If CheckIfSubmitted() = True Then
                MessageBox.Show("CheckIfSubmitted() returned True. This means the student already has final grades recorded.", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            If RecordID > 0 AndAlso MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                Dim success As Boolean = ExecuteDeleteQuery("tbl_graderecords", "gradeRecordID = @RecordID", New MySqlParameter() {New MySqlParameter("@RecordID", RecordID)})

                If success Then
                    dgvperformancetask.Rows.RemoveAt(e.RowIndex)
                    MessageBox.Show("Record deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Failed to delete the record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Else
            If RecordID > 0 Then
                txtperformanceTaskName.Text = If(IsDBNull(selectedRow.Cells("Assessment Name").Value), String.Empty, selectedRow.Cells("Assessment Name").Value.ToString())
                txtperformanceTaskItem.Text = If(IsDBNull(selectedRow.Cells("Number Of Items").Value), String.Empty, selectedRow.Cells("Number Of Items").Value.ToString())
                txtPerformanceScore.Text = If(IsDBNull(selectedRow.Cells("Score").Value), String.Empty, selectedRow.Cells("Score").Value.ToString())
                RecordIDs = RecordID
                btnUpdatePerformanceTask.Visible = True
                btnSavePerformanceTask.Visible = False

            End If
        End If
    End Sub

    Private Sub dgvquarterly_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvquarterly.CellClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub

        Dim selectedRow = dgvquarterly.Rows(e.RowIndex)
        Dim RecordID As Integer = If(IsDBNull(selectedRow.Cells("gradeRecordID").Value), 0, CInt(selectedRow.Cells("gradeRecordID").Value))
        Dim columnName As String = dgvquarterly.Columns(e.ColumnIndex).Name

        If columnName = "Delete" Then
            If CheckIfSubmitted() = True Then
                MessageBox.Show("CheckIfSubmitted() returned True. This means the student already has final grades recorded.", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            If RecordID > 0 AndAlso MessageBox.Show("Are you sure you want to delete this record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                Dim success As Boolean = ExecuteDeleteQuery("tbl_graderecords", "gradeRecordID = @RecordID", New MySqlParameter() {New MySqlParameter("@RecordID", RecordID)})

                If success Then
                    dgvquarterly.Rows.RemoveAt(e.RowIndex)
                    MessageBox.Show("Record deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("Failed to delete the record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        Else
            If RecordID > 0 Then
                txtQuarterlyExamName.Text = If(IsDBNull(selectedRow.Cells("Assessment Name").Value), String.Empty, selectedRow.Cells("Assessment Name").Value.ToString())
                txtQuarterlyItems.Text = If(IsDBNull(selectedRow.Cells("Number Of Items").Value), String.Empty, selectedRow.Cells("Number Of Items").Value.ToString())
                txtQuarterlyScore.Text = If(IsDBNull(selectedRow.Cells("Score").Value), String.Empty, selectedRow.Cells("Score").Value.ToString())
                RecordIDs = RecordID
                btnUpdateQuarterly.Visible = True
                btnSaveQuarterly.Visible = False
            End If
        End If
    End Sub

    Private Sub btnUpdateWrittenTask_Click(sender As Object, e As EventArgs) Handles btnUpdateWrittenTask.Click
        ' Check for empty fields
        If String.IsNullOrWhiteSpace(txtWrittenTaskName.Text) OrElse
       String.IsNullOrWhiteSpace(txtwrittentaskItem.Text) OrElse
       String.IsNullOrWhiteSpace(txtwrittenTaskScore.Text) Then
            MessageBox.Show("Please fill in all the required fields to record a Written Task.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        If Not ValidateActiveQuarterAndSchoolYear(quarterID, syID) Then
            Return ' Stop execution if validation fails
        End If

        If CheckIfSubmitted() = True Then
            MessageBox.Show("CheckIfSubmitted() returned True. This means the student already has final grades recorded.", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim writtenTaskITem As Integer = Convert.ToInt32(txtwrittentaskItem.Text)
        Dim writtenTaskScore As Integer = Convert.ToInt32(txtwrittenTaskScore.Text)
        If writtenTaskScore > writtenTaskITem Then
            MessageBox.Show("Written Task Score cannot be greater than the number of Written Task Items.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim query As String = "UPDATE tbl_graderecords SET assessmentName = @AssessmentName, noOfItems = @NumberOfItems, score = @Score WHERE gradeRecordID = @RecordID AND assessmentType = 'Written Task'"

        Dim parameters As MySqlParameter() = {
            New MySqlParameter("@AssessmentName", MySqlDbType.VarChar) With {.Value = txtWrittenTaskName.Text},
            New MySqlParameter("@NumberOfItems", MySqlDbType.Int32) With {.Value = If(Integer.TryParse(txtwrittentaskItem.Text, Nothing), CInt(txtwrittentaskItem.Text), 0)},
            New MySqlParameter("@Score", MySqlDbType.Int32) With {.Value = If(Integer.TryParse(txtwrittenTaskScore.Text, Nothing), CInt(txtwrittenTaskScore.Text), 0)}, ' Default to 0 if not valid
            New MySqlParameter("@RecordID", MySqlDbType.Int32) With {.Value = RecordIDs}
        }

        Dim rowsAffected As Integer = ExecuteUpdateQuery(query, parameters)

        If rowsAffected > 0 Then
            MessageBox.Show("Record updated successfully!", "Update Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
            btnUpdateWrittenTask.Visible = False
            btnSaveWrittenTask.Visible = True
            DisplayRecord()
            RecordIDs = 0
            txtwrittentaskItem.Text = " "
            txtwrittenTaskScore.Text = " "
            txtWrittenTaskName.Text = " "
        Else
            MessageBox.Show("Please Select a value to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnUpdatePerformanceTask_Click(sender As Object, e As EventArgs) Handles btnUpdatePerformanceTask.Click
        If String.IsNullOrWhiteSpace(txtperformanceTaskName.Text) OrElse String.IsNullOrWhiteSpace(txtperformanceTaskItem.Text) OrElse String.IsNullOrWhiteSpace(txtPerformanceScore.Text) Then
            MessageBox.Show("Please fill in all the required fields to record a Performance Task.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not ValidateActiveQuarterAndSchoolYear(quarterID, syID) Then
            Return ' Stop execution if validation fails
        End If

        If CheckIfSubmitted() = True Then
            MessageBox.Show("CheckIfSubmitted() returned True. This means the student already has final grades recorded.", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim PerformanceTaskItem As Integer = Convert.ToInt32(txtperformanceTaskItem.Text)
        Dim PerformanceTaskScore As Integer = Convert.ToInt32(txtPerformanceScore.Text)
        If PerformanceTaskScore > PerformanceTaskItem Then
            MessageBox.Show("Performance Task Score cannot be greater than the number of Performance Task Items.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        Dim query As String = "UPDATE tbl_graderecords SET assessmentName = @AssessmentName, noOfItems = @NumberOfItems, score = @Score WHERE gradeRecordID = @RecordID AND assessmentType = 'Performance Task'"

        Dim parameters As MySqlParameter() = {
            New MySqlParameter("@AssessmentName", MySqlDbType.VarChar) With {.Value = txtperformanceTaskName.Text},
            New MySqlParameter("@NumberOfItems", MySqlDbType.Int32) With {.Value = If(Integer.TryParse(txtperformanceTaskItem.Text, Nothing), CInt(txtperformanceTaskItem.Text), 0)},
            New MySqlParameter("@Score", MySqlDbType.Int32) With {.Value = If(Integer.TryParse(txtPerformanceScore.Text, Nothing), CInt(txtPerformanceScore.Text), 0)}, ' Default to 0 if not valid
            New MySqlParameter("@RecordID", MySqlDbType.Int32) With {.Value = RecordIDs}
        }

        Dim rowsAffected As Integer = ExecuteUpdateQuery(query, parameters)

        If rowsAffected > 0 Then
            MessageBox.Show("Record updated successfully!", "Update Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
            btnUpdatePerformanceTask.Visible = False
            btnSavePerformanceTask.Visible = True
            DisplayRecord()
            RecordIDs = 0
            txtperformanceTaskItem.Text = " "
            txtperformanceTaskName.Text = " "
            txtPerformanceScore.Text = " "
        Else
            MessageBox.Show("Please Select a value to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnUpdateQuarterly_Click(sender As Object, e As EventArgs) Handles btnUpdateQuarterly.Click
        If String.IsNullOrWhiteSpace(txtQuarterlyExamName.Text) OrElse String.IsNullOrWhiteSpace(txtQuarterlyItems.Text) OrElse String.IsNullOrWhiteSpace(txtQuarterlyScore.Text) Then
            MessageBox.Show("Please fill in all the required fields to record a Quarterly Exam.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If Not ValidateActiveQuarterAndSchoolYear(quarterID, syID) Then
            Return
        End If

        If CheckIfSubmitted() = True Then
            MessageBox.Show("CheckIfSubmitted() returned True. This means the student already has final grades recorded.", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim QuarterlyItem = Convert.ToInt32(txtQuarterlyItems.Text)
        Dim QuarterlyScore = Convert.ToInt32(txtQuarterlyScore.Text)
        If QuarterlyScore > QuarterlyItem Then
            MessageBox.Show("Quarterly Exam Score cannot be greater than the number of Quarterly Exam Items.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim query As String = "UPDATE tbl_graderecords SET assessmentName = @AssessmentName, noOfItems = @NumberOfItems, score = @Score WHERE gradeRecordID = @RecordID AND assessmentType = 'Quarterly Exam'"

        Dim parameters As MySqlParameter() = {
            New MySqlParameter("@AssessmentName", MySqlDbType.VarChar) With {.Value = txtQuarterlyExamName.Text},
            New MySqlParameter("@NumberOfItems", MySqlDbType.Int32) With {.Value = If(Integer.TryParse(txtQuarterlyItems.Text, Nothing), CInt(txtQuarterlyItems.Text), 0)},
            New MySqlParameter("@Score", MySqlDbType.Int32) With {.Value = If(Integer.TryParse(txtQuarterlyScore.Text, Nothing), CInt(txtQuarterlyScore.Text), 0)}, ' Default to 0 if not valid
            New MySqlParameter("@RecordID", MySqlDbType.Int32) With {.Value = RecordIDs}
        }

        Dim rowsAffected As Integer = ExecuteUpdateQuery(query, parameters)

        If rowsAffected > 0 Then
            MessageBox.Show("Record updated successfully!", "Update Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)
            btnUpdateQuarterly.Visible = False
            btnSaveQuarterly.Visible = True
            DisplayRecord()
            RecordIDs = 0
            txtQuarterlyScore.Text = " "
            txtQuarterlyItems.Text = " "
            txtQuarterlyExamName.Text = " "
        Else
            MessageBox.Show("Please Select a value to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
#End Region

#Region "Functions To Get The Percentage Of A Subjects"
    Public Function GetWrittenTaskPercentage() As Decimal
        Dim writtenworkspercentage As Decimal
        OpenConnection()
        Using cmdgetpercent As New MySqlCommand($"
        SELECT 
            writtentask,
            subjectID
        FROM tbl_elemassessment
        WHERE subjectID = {SubjctID} AND ID = {teacherdashoard.TeacherID} AND status = 'Active';", connection)

            Using reader As MySqlDataReader = cmdgetpercent.ExecuteReader
                If reader.Read Then
                    ' Retrieve the value and divide by 100 to convert 50.00 to 0.50
                    writtenworkspercentage = Convert.ToDecimal(reader("writtentask")) / 100
                End If
            End Using
        End Using

        CloseConnection()

        Return writtenworkspercentage
    End Function

    Public Function GetPerformanceTaskPercentage() As Decimal
        Dim performancetaskpercentage As Decimal
        OpenConnection()
        Using cmdgetpercent As New MySqlCommand($"
        SELECT 
            performancetask,
            subjectID
        FROM tbl_elemassessment
        WHERE subjectID = {SubjctID} AND ID = {teacherdashoard.TeacherID} AND status = 'Active';", connection)
            Using reader As MySqlDataReader = cmdgetpercent.ExecuteReader
                If reader.Read Then
                    performancetaskpercentage = Convert.ToDecimal(reader("performancetask")) / 100
                End If
            End Using
        End Using
        CloseConnection()

        Return performancetaskpercentage
    End Function

    Public Function GetQuarterlyPercentage() As Decimal
        Dim quarterlypercentage As Decimal
        OpenConnection()
        Using cmdgetpercent As New MySqlCommand($"
        SELECT 
            quarterly,
            subjectID
        FROM tbl_elemassessment
        WHERE subjectID = {SubjctID} AND ID = {teacherdashoard.TeacherID} AND status = 'Active';", connection)

            Using reader As MySqlDataReader = cmdgetpercent.ExecuteReader
                If reader.Read Then
                    quarterlypercentage = Convert.ToDecimal(reader("quarterly")) / 100
                End If
            End Using
        End Using

        CloseConnection()

        Return quarterlypercentage
    End Function
#End Region

#Region "Compute Functions"
    Private Sub btnCompute_Click(sender As Object, e As EventArgs) Handles btnCompute.Click
        If Not ValidateActiveQuarterAndSchoolYear(quarterID, syID) Then
            Return ' Stop execution if validation fails
        End If

        If CheckIfSubmitted() = True Then
            MessageBox.Show("CheckIfSubmitted() returned True. This means the student already has final grades recorded.", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim writtentaskpercentage = GetWrittenTaskPercentage()
        Dim performancetaskpercentage = GetPerformanceTaskPercentage()
        Dim quarterlypercentage = GetQuarterlyPercentage()

        Dim totalWrittenItems As Decimal
        Dim totalWrittenScore As Decimal

        Dim totalPerformanceItems As Decimal
        Dim totalPerformanceScore As Decimal

        Dim totalQuarterlyItems As Decimal
        Dim totalQuarterlyScore As Decimal

        Try
            OpenConnection()
            Using cmdgettotalwrittenItems As New MySqlCommand($"SELECT SUM(noOfItems) FROM tbl_graderecords 
            WHERE assessmentType = 'Written Task' AND schoolyrID = {syID} AND quarterID = {quarterID} 
            AND studentID = {studentIDs} AND subjectID = {SubjctID};", connection)
                Dim result = cmdgettotalwrittenItems.ExecuteScalar()
                totalWrittenItems = If(IsDBNull(result) OrElse result Is Nothing, 0, Convert.ToDecimal(result))
            End Using

            Using cmdgettotalWrittenScore As New MySqlCommand($"SELECT SUM(score) FROM tbl_graderecords 
            WHERE assessmentType = 'Written Task' AND schoolyrID = {syID} AND quarterID = {quarterID} 
            AND studentID = {studentIDs} AND subjectID = {SubjctID};", connection)
                Dim result = cmdgettotalWrittenScore.ExecuteScalar()
                totalWrittenScore = If(IsDBNull(result) OrElse result Is Nothing, 0, Convert.ToDecimal(result))
                'txttotalwrittentask.Text = totalWrittenScore.ToString()
            End Using

            Dim writtenworksgrade As Decimal = If(totalWrittenItems > 0, totalWrittenScore / totalWrittenItems, 0)
            Dim totalWrittenworksGrade As Decimal = writtenworksgrade * writtentaskpercentage * 100
            Dim finalWrittenworksGrade As Integer = Math.Round(totalWrittenworksGrade, 2)
            txttotalwrittentask.Text = totalWrittenworksGrade.ToString()
            'END OF WRITTEN WORKS'



            'ALL ABOUT PERFORMANCE TASK'
            Using cmdgettotalPerformanceItems As New MySqlCommand($"SELECT SUM(noOfItems) FROM tbl_graderecords 
            WHERE assessmentType = 'Performance Task' AND schoolyrID = {syID} AND quarterID = {quarterID}
            AND studentID = {studentIDs} AND subjectID = {SubjctID};", connection)
                Dim result = cmdgettotalPerformanceItems.ExecuteScalar()
                totalPerformanceItems = If(IsDBNull(result) OrElse result Is Nothing, 0, Convert.ToDecimal(result))
            End Using

            Using cmdgettotalPerformanceScore As New MySqlCommand($"SELECT SUM(score) FROM tbl_graderecords
            WHERE assessmentType = 'Performance Task' AND schoolyrID = {syID} AND quarterID = {quarterID}
            AND studentID = {studentIDs} AND subjectID = {SubjctID};", connection)
                Dim result = cmdgettotalPerformanceScore.ExecuteScalar()
                totalPerformanceScore = If(IsDBNull(result) OrElse result Is Nothing, 0, Convert.ToDecimal(result))
            End Using

            Dim performancetaskgrade As Decimal = If(totalPerformanceItems > 0, totalPerformanceScore / totalPerformanceItems, 0)
            Dim totalperformancetaskgrade As Decimal = performancetaskgrade * performancetaskpercentage * 100
            Dim finalperformancetaskgrade As Decimal = Math.Round(totalperformancetaskgrade, 2)
            txttotalperformancetask.Text = totalperformancetaskgrade.ToString
            'END OF PERFORMANCE TASK'



            'ALL ABOUT Quarterly'
            Using cmdgettotalQuarterlyItems As New MySqlCommand($"SELECT SUM(noOfItems) FROM tbl_graderecords
            WHERE assessmentType = 'Quarterly Exam' AND schoolyrID = {syID} AND quarterID = {quarterID}
            AND studentID = {studentIDs} AND subjectID = {SubjctID};", connection)
                Dim result = cmdgettotalQuarterlyItems.ExecuteScalar()
                totalQuarterlyItems = If(IsDBNull(result) OrElse result Is Nothing, 0, Convert.ToDecimal(result))
            End Using

            Using cmdgettotalQuarterlyScore As New MySqlCommand($"SELECT SUM(score) FROM tbl_graderecords 
            WHERE assessmentType = 'Quarterly Exam' AND schoolyrID = {syID} AND quarterID = {quarterID} 
            AND studentID = {studentIDs} AND subjectID = {SubjctID};", connection)

                Dim result = cmdgettotalQuarterlyScore.ExecuteScalar()
                totalQuarterlyScore = If(IsDBNull(result) OrElse result Is Nothing, 0, Convert.ToDecimal(result))
            End Using

            Dim quarterlygrade As Decimal = If(totalQuarterlyItems > 0, totalQuarterlyScore / totalQuarterlyItems, 0)
            Dim totalquarterlygrade As Decimal = quarterlygrade * quarterlypercentage * 100
            Dim finalquarterlygrade As Decimal = Math.Round(totalquarterlygrade, 2)
            txttotalquarterly.Text = totalquarterlygrade.ToString()
            'END OF Quarterly'

            'ALL ABOUT COMPUTING TRANSMUTED GRADE'
            Dim initialGrade As Decimal = finalWrittenworksGrade + finalperformancetaskgrade + finalquarterlygrade
            Dim transmuted As Integer = TransmuteGrade(initialGrade)
            txtfinalgrade.Text = transmuted
            MessageBox.Show("Initial: " & initialGrade.ToString() & " Final Grade: " & transmuted.ToString())
            'END'
        Catch ex As Exception
            MessageBox.Show("Error s: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub
#End Region
#Region "Save"
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtfinalgrade.Text <> "" Then
            btnCompute.PerformClick()
        End If

        If Not ValidateActiveQuarterAndSchoolYear(quarterID, syID) Then
            Return
        End If

        If CheckIfSubmitted() = True Then
            MessageBox.Show("CheckIfSubmitted() returned True. This means the student already has final grades recorded.", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        If String.IsNullOrWhiteSpace(txttotalwrittentask.Text) OrElse
           String.IsNullOrWhiteSpace(txttotalperformancetask.Text) OrElse
           String.IsNullOrWhiteSpace(txttotalquarterly.Text) OrElse
           String.IsNullOrWhiteSpace(txtfinalgrade.Text) Then
            MessageBox.Show("Please compute first all fields before saving.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        Dim result As DialogResult = MessageBox.Show($"Are you sure you want to save the student records? 
        This will finalize and compute the grades for {lvlSubject.Text} subject.", "Save Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.No Then Exit Sub

        ' Convert text values to numeric
        Dim totalWrittenWorks As Integer
        Dim totalPerformanceTask As Integer
        Dim totalQuarterlyExamScore As Integer
        Dim finalGrade As Decimal

        If Not Integer.TryParse(txttotalwrittentask.Text, totalWrittenWorks) OrElse
           Not Integer.TryParse(txttotalperformancetask.Text, totalPerformanceTask) OrElse
           Not Integer.TryParse(txttotalquarterly.Text, totalQuarterlyExamScore) OrElse
           Not Decimal.TryParse(txtfinalgrade.Text, finalGrade) Then
            MessageBox.Show("Please enter valid numeric values.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim query As String = "SELECT COUNT(*) FROM tbl_finalGrades WHERE studentID = @studentID AND sectionID = @sectionID AND subjectID = @subjectID AND quarterID = @quarterID AND schoolyrID = @schoolyrID AND status = @status"
        Dim checkParams As MySqlParameter() = {
            New MySqlParameter("@studentID", studentIDs),
            New MySqlParameter("@subjectID", SubjctID),
            New MySqlParameter("@quarterID", quarterID),
            New MySqlParameter("@schoolyrID", syID),
            New MySqlParameter("@sectionID", sectID),
            New MySqlParameter("@status", "Graded")
        }

        Dim existingCount As Integer = ExecuteScalarQuery(query, checkParams)

        If existingCount > 0 Then
            Dim updateQuery As String = "UPDATE tbl_finalGrades SET 
            totalWrittenWorks = @totalWrittenWorks, 
            totalPerformanceTask = @totalPerformanceTask, 
            totalQuarterlyExamScore = @totalQuarterlyExamScore, 
            finalGrade = @finalGrade 
            WHERE studentID = @studentID AND subjectID = @subjectID AND quarterID = @quarterID 
            AND schoolyrID = @schoolyrID AND sectionID = @sectionID"

            Dim updateParams As MySqlParameter() = {
            New MySqlParameter("@totalWrittenWorks", totalWrittenWorks),
            New MySqlParameter("@totalPerformanceTask", totalPerformanceTask),
            New MySqlParameter("@totalQuarterlyExamScore", totalQuarterlyExamScore),
            New MySqlParameter("@finalGrade", finalGrade),
            New MySqlParameter("@studentID", studentIDs),
            New MySqlParameter("@subjectID", SubjctID),
            New MySqlParameter("@quarterID", quarterID),
            New MySqlParameter("@sectionID", sectID),
            New MySqlParameter("@schoolyrID", syID)
        }

            If ExecuteInsertQuery(updateQuery, updateParams) Then
                MessageBox.Show("Grade record updated successfully!", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
                DisplayValue()
                teacherpanelgrade.DisplayStudent()
            End If
        Else

            Dim insertQuery As String = "INSERT INTO tbl_finalGrades 
            (totalWrittenWorks, totalPerformanceTask, totalQuarterlyExamScore, finalGrade, remarks, studentID, subjectID, quarterID, schoolyrID, status, sectionID)
            VALUES (@totalWrittenWorks, @totalPerformanceTask, @totalQuarterlyExamScore, @finalGrade, @remarks, @studentID, @subjectID, @quarterID, @schoolyrID, @status, @sectionID)"

            Dim parameters As MySqlParameter() = {
            New MySqlParameter("@totalWrittenWorks", totalWrittenWorks),
            New MySqlParameter("@totalPerformanceTask", totalPerformanceTask),
            New MySqlParameter("@totalQuarterlyExamScore", totalQuarterlyExamScore),
            New MySqlParameter("@finalGrade", finalGrade),
            New MySqlParameter("@remarks", String.Empty),
            New MySqlParameter("@studentID", studentIDs),
            New MySqlParameter("@subjectID", SubjctID),
            New MySqlParameter("@quarterID", quarterID),
            New MySqlParameter("@schoolyrID", syID),
            New MySqlParameter("@sectionID", sectID),
            New MySqlParameter("@status", "Graded")
        }

            If ExecuteInsertQuery(insertQuery, parameters) Then
                MessageBox.Show("Grade of Students is Successfully Recorded!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                DisplayValue()
                teacherpanelgrade.DisplayStudent()
            End If
        End If
    End Sub

#End Region

#Region "To Display Value in textboxes"
    Public Sub DisplayValue()
        Dim ID As Integer = studentIDs
        Try
            OpenConnection()

            Dim cmdselectgrade As New MySqlCommand($"   
            SELECT
                fg.finalGradesID,
                fg.totalWrittenWorks,
                fg.totalPerformanceTask,
                fg.totalQuarterlyExamScore,
                fg.finalGrade
            FROM tbl_finalgrades fg
            WHERE fg.studentID = {ID}
            AND fg.subjectID = {SubjctID}
            AND fg.quarterID = {quarterID}
            AND fg.schoolyrID = {syID}
            AND fg.sectionID = {sectID}", connection)

            Dim reader As MySqlDataReader = cmdselectgrade.ExecuteReader()

            If reader.Read() Then
                txtfinalgrade.Text = reader("finalGrade").ToString()
                txttotalperformancetask.Text = reader("totalPerformanceTask").ToString()
                txttotalwrittentask.Text = reader("totalWrittenWorks").ToString()
                txttotalquarterly.Text = reader("totalQuarterlyExamScore").ToString()
            Else
                txtfinalgrade.Clear()
                txttotalperformancetask.Clear()
                txttotalwrittentask.Clear()
                txttotalquarterly.Clear()
            End If

            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub


#End Region
End Class