Imports MySql.Data.MySqlClient
Imports Excel = Microsoft.Office.Interop.Excel
Imports System.Runtime.InteropServices


Public Class ClassScheduleViewer
    Public TeacherID As Integer
    Public SectionID As Integer
    Public LvlID As Integer
    Dim syID As Integer = GetActiveSchoolYear()

    Private Sub ClassScheduleViewer_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2HtmlLabel1.Text = "Class Adviser :"
        Guna2HtmlLabel2.Text = "Grade Level :"
        Guna2HtmlLabel6.Text = "Section :"
        LoadSchedules()
    End Sub

    Public Sub LoadSchedules()
        Dim SchedulesQuery As String = $"
      SELECT 
            MIN(s.scheduleID) AS ID,
            a.academicID,
            COALESCE(
                CASE 
                    WHEN te.gender = 'Male'   THEN CONCAT('Mr. ', te.firstname, ' ', LEFT(te.middlename, 1), '. ', te.lastname)
                    WHEN te.gender = 'Female' THEN CONCAT('Mrs. ', te.firstname, ' ', LEFT(te.middlename, 1), '. ', te.lastname)
                    ELSE CONCAT(te.firstname, ' ', LEFT(te.middlename, 1), '. ', te.lastname)
                END,
                ''
            ) AS Teacher,
            GROUP_CONCAT(
                DISTINCT 
                CASE s.classday
                    WHEN 'Monday'    THEN 'M'
                    WHEN 'Tuesday'   THEN 'T'
                    WHEN 'Wednesday' THEN 'W'
                    WHEN 'Thursday'  THEN 'Th'
                    WHEN 'Friday'    THEN 'F'
                    WHEN 'Saturday'  THEN 'Sat'
                    WHEN 'Sunday'    THEN 'Sun'
                    ELSE s.classday
                END
                ORDER BY FIELD(
                    s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday', 'Sunday'
                ) SEPARATOR ', '
            ) AS ClassDay,
            CASE 
                WHEN s.isBreak = 1 THEN 'Break Time'
                ELSE COALESCE(sub.subject, 'NONE')
            END AS Subject,
            CONCAT(DATE_FORMAT(s.startTime, '%h:%i %p'), ' - ', DATE_FORMAT(s.endTime, '%h:%i %p')) AS Time,
            COALESCE(sec.section, 'NONE') AS Section,
            COALESCE(g.grade, 'NONE') AS Level,
            COALESCE(a.academic, 'Unknown') AS Academic,
            t.ID AS TeacherID,
            sub.subjectID AS SubjectID,
            sec.sectionID AS SectionID,
            g.gradelvlID AS LevelID,
            s.startTime AS Start,
            s.endTime AS End
        FROM tbl_schedules s
        LEFT JOIN tbl_gradelvl  g   ON s.gradelvlID  = g.gradelvlID
        LEFT JOIN tbl_sections  sec ON s.sectionID   = sec.sectionID
        LEFT JOIN tbl_employee  t   ON sec.ID        = t.ID
        LEFT JOIN tbl_employee  te  ON s.ID          = te.ID
        LEFT JOIN tbl_subjects  sub ON s.subjectID   = sub.subjectID
        LEFT JOIN tbl_academics a   ON g.academicID  = a.academicID
        LEFT JOIN tbl_schoolyr sy   ON s.schoolyrID  = sy.schoolyrID
        WHERE s.status = 'Active'
          AND g.gradelvlID = {LvlID}
          AND sec.sectionID = {SectionID}
          AND sy.schoolyrID = {GetActiveSchoolYear()}
          AND t.ID = {TeacherID}
        GROUP BY 
            a.academicID,
            t.ID,
            sub.subjectID,
            sec.sectionID,
            g.gradelvlID,
            s.startTime,
            s.endTime
        ORDER BY s.startTime;"
        Dim hideSchedulesColumns As String() = {"ID", "TeacherID", "SubjectID", "SectionID", "Section", "Level", "LevelID", "Start", "End", "academicID", "Academic"}
        PopulateDataGridView(SchedulesQuery, connection, dgvschedulelist, hideSchedulesColumns)
    End Sub

    Private Sub btnPreview_Click(sender As Object, e As EventArgs) Handles btnPreview.Click
        Using form As New scheduleviewer
            form.teacherID = TeacherID
            form.lvlID = LvlID
            form.sectionID = SectionID
            form.ShowDialog()
        End Using
    End Sub

    Public Sub Excels()
        Dim xlApp As New Excel.Application
        Dim xlWorkBook As Excel.Workbook = xlApp.Workbooks.Add()
        Dim xlWorkSheet As Excel.Worksheet = CType(xlWorkBook.Sheets(1), Excel.Worksheet)

        Try
            If dgvschedulelist Is Nothing OrElse dgvschedulelist.Rows.Count = 0 Then
                MessageBox.Show("DataGridView1 is empty or not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            xlWorkSheet.Cells(1, 4).Value = "Class Schedules"
            xlWorkSheet.Range("C1:H1").Merge()
            xlWorkSheet.Range("C1:H1").Font.Size = 16
            xlWorkSheet.Range("C1:H1").Font.Bold = True
            xlWorkSheet.Range("C1:H1").HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter

            For i As Integer = 0 To dgvschedulelist.Columns.Count - 1
                xlWorkSheet.Cells(2, i + 1).Value = dgvschedulelist.Columns(i).HeaderText
            Next

            For i As Integer = 0 To dgvschedulelist.Rows.Count - 1
                For j As Integer = 0 To dgvschedulelist.Columns.Count - 1
                    Dim cellValue As String = If(dgvschedulelist.Rows(i).Cells(j).Value Is Nothing, String.Empty, dgvschedulelist.Rows(i).Cells(j).Value.ToString())
                    xlWorkSheet.Cells(i + 3, j + 1).Value = cellValue
                Next
            Next

            Dim hideSchedulesColumns As String() = {"ID", "Teacher ID", "Subject ID", "Section ID", "Level ID", "Start", "End", "academicID", "Academic"}
            For Each colName As String In hideSchedulesColumns
                For colIndex As Integer = 0 To dgvschedulelist.Columns.Count - 1
                    If dgvschedulelist.Columns(colIndex).HeaderText = colName Then
                        xlWorkSheet.Columns(colIndex + 1).Hidden = True
                    End If
                Next
            Next

            Dim saveFileDialog As New SaveFileDialog()
            saveFileDialog.Filter = "Excel Files|*.xlsx"
            saveFileDialog.Title = "Save Excel File"
            saveFileDialog.FileName = "Sched.xlsx"

            If saveFileDialog.ShowDialog() = DialogResult.OK Then
                Dim filePath As String = saveFileDialog.FileName
                xlWorkSheet.SaveAs(filePath)
                MessageBox.Show("Excel file saved: " & filePath, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Save operation canceled.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Error exporting to Excel: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            xlWorkBook.Close(False)
            xlApp.Quit()
            releaseObject(xlApp)
            releaseObject(xlWorkBook)
            releaseObject(xlWorkSheet)
        End Try
    End Sub

    Private Sub releaseObject(ByVal obj As Object)
        Try
            Marshal.ReleaseComObject(obj)
            obj = Nothing
        Catch ex As Exception
            obj = Nothing
        Finally
            GC.Collect()
        End Try
    End Sub



    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub
End Class