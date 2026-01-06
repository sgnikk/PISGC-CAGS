Imports MySql.Data.MySqlClient
Public Class teacherpanelassessment

    Public employeeID As Integer = teacherdashoard.TeacherID

    Private Sub btnAddAssessment_Click(sender As Object, e As EventArgs) Handles btnAddAssessment.Click
        elementaryassessment.Show()
        elementaryassessment.btnDelete.Visible = False
        elementaryassessment.btnUpdate.Visible = False
        elementaryassessment.btnSave.Visible = True
        DisplayAssessment()
    End Sub
    Private Sub teacherpanelassessment_Load(sender As Object, e As EventArgs) Handles Me.Load
        DisplayAssessment()
    End Sub
    Private Sub ReloadData()
        For Each ctrl As Control In teacherdashoard.MainPanel.Controls
            If TypeOf ctrl Is teacherpanelassessment Then
                Dim panel As teacherpanelassessment = CType(ctrl, teacherpanelassessment)
                panel.DisplayAssessment()
                Exit For
            End If
        Next
    End Sub
    Public Sub DisplayAssessment()
        Dim AssessmentQuery As String = $"
        SELECT 
            assessmentID,
            sub.subjectID,
            sub.subject AS 'Subject',
            g.gradelvlID,
            g.grade AS 'Grade Level',
            CONCAT (a.writtentask, '%') AS 'Written Task Percentage',
            CONCAT (a.performancetask, '%')AS 'Performance Task Percentage',
            CONCAT (a.quarterly, '%') AS 'Quarterly Percentage',
            a.status,
            e.ID
        FROM tbl_elemassessment a
        LEFT JOIN tbl_gradelvl g ON a.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_subjects sub ON a.subjectID = sub.subjectID
        LEFT JOIN tbl_employee e ON a.ID = e.ID
        WHERE a.status = 'Active' AND e.ID = {employeeID}"
        Dim hideAssessmentColumn As String() = {"assessmentID", "subjectID", "gradelvlID", "status", "ID"}
        PopulateDataGridView(AssessmentQuery, connection, dgvassessment, hideAssessmentColumn)
    End Sub

    Private Sub dgvassessment_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvassessment.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvassessment.Rows.Count Then Exit Sub
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub

        Dim selectedrow = dgvassessment.Rows(e.RowIndex)
        Dim assessmentID As Integer = If(IsDBNull(selectedrow.Cells("assessmentID").Value), 0, CInt(selectedrow.Cells("assessmentID").Value))
        Dim subjectID As Integer = If(IsDBNull(selectedrow.Cells("subjectID").Value), 0, CInt(selectedrow.Cells("subjectID").Value))
        Dim lvlID As Integer = If(IsDBNull(selectedrow.Cells("gradelvlID").Value), 0, CInt(selectedrow.Cells("gradelvlID").Value))

        Dim WrittenTask As String = If(IsDBNull(selectedrow.Cells("Written Task Percentage").Value), String.Empty, selectedrow.Cells("Written Task Percentage").Value.ToString())
        Dim PerformanceTask As String = If(IsDBNull(selectedrow.Cells("Performance Task Percentage").Value), String.Empty, selectedrow.Cells("Performance Task Percentage").Value.ToString())
        Dim Quarterly As String = If(IsDBNull(selectedrow.Cells("Quarterly Percentage").Value), String.Empty, selectedrow.Cells("Quarterly Percentage").Value.ToString())

        WrittenTask = WrittenTask.Replace("%", String.Empty)
        PerformanceTask = PerformanceTask.Replace("%", String.Empty)
        Quarterly = Quarterly.Replace("%", String.Empty)

        WrittenTask = Math.Floor(Convert.ToDecimal(WrittenTask)).ToString()
        PerformanceTask = Math.Floor(Convert.ToDecimal(PerformanceTask)).ToString()
        Quarterly = Math.Floor(Convert.ToDecimal(Quarterly)).ToString()

        If assessmentID > 0 Then
            elementaryassessment.txtperformanceTask.Text = PerformanceTask
            elementaryassessment.txtquarterly.Text = Quarterly
            elementaryassessment.txtwrittenTask.Text = WrittenTask
            elementaryassessment.Show()
            elementaryassessment.cmbgradelvl.SelectedValue = lvlID
            elementaryassessment.cmbsubject.SelectedValue = subjectID
            elementaryassessment.assessmentID = assessmentID
            elementaryassessment.btnDelete.Visible = True
            elementaryassessment.btnUpdate.Visible = True
            elementaryassessment.btnSave.Visible = False
        End If
    End Sub


End Class