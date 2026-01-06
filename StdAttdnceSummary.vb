Imports MySql.Data.MySqlClient
Public Class StdAttdnceSummary
    Public StudentID As Integer
    Public levelID As Integer
    Public subjectID As Integer
    Public syID As Integer = GetActiveSchoolYear()

    Private Sub StdAttdnceSummary_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2HtmlLabel1.Text = "Name :"
        DisplayAttendancePerStudent()
    End Sub

    Private Sub dgvlistOfAttendance_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles dgvlistOfAttendance.CellFormatting
        If e.ColumnIndex = dgvlistOfAttendance.Columns("TimeIn").Index Or e.ColumnIndex = dgvlistOfAttendance.Columns("TimeOut").Index Then
            If e.Value IsNot Nothing AndAlso e.Value.ToString() = "12:00 AM" Then
                e.Value = "00:00"
            End If
        End If
    End Sub

    Public Sub DisplayAttendancePerStudent()
        Dim query As String = $"
        SELECT
            a.attendanceID,
            a.Date,
            a.status AS 'Remarks',
            CASE 
                WHEN a.TimeIn = '00:00:00' THEN '00:00:00' 
                ELSE DATE_FORMAT(a.TimeIn, '%h:%i %p') 
            END AS TimeIn,
            CASE 
                WHEN a.TimeOut = '00:00:00' THEN '00:00:00'
                ELSE DATE_FORMAT(a.TimeOut, '%h:%i %p') 
            END AS TimeOut,
            st.studentID,
            CONCAT(st.firstname, ' ', st.middlename, ' ', st.lastname) AS 'Full Name',
            sec.sectionID,
            sec.section,
            sy.schoolyrID
        FROM tbl_attendance a
        LEFT JOIN tbl_students st ON a.studentID = st.studentID
        LEFT JOIN tbl_gradelvl g ON st.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_sections sec ON a.sectionID = sec.sectionID
        LEFT JOIN tbl_subjects sub ON a.subjectID = sub.subjectID
        LEFT JOIN tbl_schoolyr sy ON a.schoolyrID = sy.schoolyrID
        WHERE st.studentID = {StudentID} AND sub.subjectID = {subjectID} AND sy.schoolyrID = {syID} AND g.gradelvlID = {levelID}"
        Dim hiddenColumns As String() = {"attendanceID", "subjectID", "studentID", "schoolyrID", "Full Name", "sectionID", "section"}
        PopulateDataGridView(query, connection, dgvlistOfAttendance, hiddenColumns)
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Me.Close()
    End Sub
End Class