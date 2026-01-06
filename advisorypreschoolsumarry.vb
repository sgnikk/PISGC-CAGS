Public Class advisorypreschoolsumarry
    Public studentID As Integer
    Public lvlID As Integer
    Public syID As Integer = GetActiveSchoolYear()

    Private selectedSubjectID As Integer = 0
    Private Sub advisorypreschoolsumarry_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dgvattendanceRecord.Location = New Point(780, 170)
        dgvGrades.Location = New Point(50, 170)

        dgvattendanceRecord.Size = New Size(700, 700)
        dgvGrades.Size = New Size(700, 700)

        Guna2HtmlLabel1.Text = "Name :"
        Guna2HtmlLabel3.Text = "Grade Level :"
        Guna2HtmlLabel4.Text = "Section :"
        Guna2HtmlLabel5.Text = "Student Number :"
        LoadRecords()
        combobox()
        cmbsubject.SelectedIndex = -1
    End Sub

    Public Sub combobox()
        Dim querysubject As String = $"
    SELECT sub.subjectID AS 'subjectID', sub.subject 
FROM tblenrolled e
JOIN tbl_schedules sch ON e.scheduleID = sch.scheduleID
JOIN tbl_subjects sub ON sch.subjectID = sub.subjectID
WHERE e.studentID = {studentID}
GROUP BY sub.subjectID, sub.subject;"
        BindComboBox(cmbsubject, querysubject, "subject", "subjectID")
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



        Dim GradeRecordQuery As String

        If selectedSubjectID > 0 Then
            GradeRecordQuery = $"
            SELECT 
                e.Evaluation,
                MAX(CASE WHEN q.quarter = '1st Quarter' THEN r.rating END) AS 'Quarter 1',
                MAX(CASE WHEN q.quarter = '2nd Quarter' THEN r.rating END) AS 'Quarter 2',
                MAX(CASE WHEN q.quarter = '3rd Quarter' THEN r.rating END) AS 'Quarter 3',
                MAX(CASE WHEN q.quarter = '4th Quarter' THEN r.rating END) AS 'Quarter 4'
            FROM tblratings r
            JOIN tbl_students s ON r.studentID = s.studentID
            JOIN tbl_subjects sub ON r.subjectID = sub.subjectID
            JOIN tbl_evaluation e ON r.evaluationID = e.evaluationID
            JOIN tbl_quarter q ON r.quarterID = q.quarterID
            JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
            WHERE 
                r.schoolyrID = {GetActiveSchoolYear()} AND
                s.studentID = {studentID} AND
                g.gradelvlID = {lvlID} AND
                sub.subjectID = {selectedSubjectID}
            GROUP BY e.Evaluation
            ORDER BY e.Evaluation;"
        Else
            GradeRecordQuery = "SELECT '' AS Evaluation, '' AS 'Quarter 1', '' AS 'Quarter 2', '' AS 'Quarter 3', '' AS 'Quarter 4' LIMIT 0;"
        End If

        Dim hiddenGradeColumns As String() = {"subjectID", "studentID"}
        PopulateDataGridView(GradeRecordQuery, connection, dgvGrades, hiddenGradeColumns)

    End Sub


    Private Sub cmbsubject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbsubject.SelectedIndexChanged
        If cmbsubject.SelectedIndex = -1 Then
            selectedSubjectID = 0
            LoadRecords()
            Exit Sub
        End If

        If cmbsubject.SelectedValue IsNot Nothing AndAlso Not TypeOf cmbsubject.SelectedValue Is DataRowView Then
            selectedSubjectID = Convert.ToInt32(cmbsubject.SelectedValue)
        ElseIf cmbsubject.SelectedItem IsNot Nothing Then
            Dim drv As DataRowView = CType(cmbsubject.SelectedItem, DataRowView)
            selectedSubjectID = Convert.ToInt32(drv("subjectID"))
        Else
            selectedSubjectID = 0
        End If

        LoadRecords()
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Me.Close()
    End Sub



End Class