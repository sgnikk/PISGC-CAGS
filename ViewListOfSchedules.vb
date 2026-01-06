Imports MySql.Data.MySqlClient
Public Class ViewListOfSchedules

    Public sectID As Integer
    Public lvlID As Integer

    Private Sub ViewListOfSchedules_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Guna2HtmlLabel1.Text = "Adviser :"
        Guna2HtmlLabel4.Text = "Section :"
        Guna2HtmlLabel6.Text = "Grade Level :"
        ViewSchedule()
    End Sub
    Public Sub ViewSchedule()
        Dim SchedulesQuery As String = $"
        SELECT 
            MIN(s.scheduleID) AS 'ID',
            a.academicID AS 'academicID',
            COALESCE(
                CASE 
                    WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                    WHEN t.gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                    ELSE CONCAT(t.firstname,' ', LEFT(t.middlename, 1),' ', t.lastname) 
                END, 'NONE'
            ) AS Teacher,
            GROUP_CONCAT(DISTINCT 
                CASE 
                    WHEN s.classday = 'Monday' THEN 'M'
                    WHEN s.classday = 'Tuesday' THEN 'T'
                    WHEN s.classday = 'Wednesday' THEN 'W'
                    WHEN s.classday = 'Thursday' THEN 'Th'
                    WHEN s.classday = 'Friday' THEN 'F'
                END ORDER BY FIELD(s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday') 
                SEPARATOR ', '
            ) AS 'Class Days',

            CASE 
                WHEN s.isBreak = 1 THEN 'Break Time'
                ELSE COALESCE(sub.subject, 'NONE')
            END AS Subject,

            CONCAT(
                DATE_FORMAT(s.startTime, '%h:%i %p'), ' - ', 
                DATE_FORMAT(s.endTime, '%h:%i %p')
            ) AS 'Time',
            s.startTime AS 'Start Time',
            s.endTime AS 'End Time',
            COALESCE(sec.section, 'NONE') AS Section,
            COALESCE(g.grade, 'NONE') AS Level,
            COALESCE(a.academic, 'Unknown') AS Academic,
            t.ID AS 'Teacher ID',
            sub.subjectID AS 'Subject ID',
            sec.sectionID AS 'Section ID',
            g.gradelvlID AS 'Level ID',
            s.startTime AS 'Start',
            s.endTime AS 'End',
            s.schedIdentity,
            s.isBreak AS 'Is Break'
        FROM 
            tbl_schedules s
        LEFT JOIN 
            tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN 
            tbl_sections sec ON s.sectionID = sec.sectionID
        LEFT JOIN 
            tbl_employee t ON s.ID = t.ID
        LEFT JOIN 
            tbl_subjects sub ON s.subjectID = sub.subjectID
        LEFT JOIN 
            tbl_academics a ON g.academicID = a.academicID
        LEFT JOIN 
            tbl_schoolyr sy ON s.schoolyrID = sy.schoolyrID
        WHERE 
            s.status = 'Active' AND sec.sectionID = {sectID} AND g.gradelvlID = {lvlID} AND sy.schoolyrID = {GetActiveSchoolYear()}
        GROUP BY 
            s.gradelvlID, s.sectionID, s.subjectID, s.ID, s.startTime, s.endTime, 
            a.academicID, t.ID, sub.subjectID, sec.sectionID, g.gradelvlID, s.isBreak
        ORDER BY 
            MIN(s.scheduleID), FIELD(s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday');"

        Dim hideSchedulesColumns As String() = {
        "ID", "Teacher ID", "Subject ID", "Section ID", "Level ID",
        "Start", "End", "academicID", "Academic", "Start Time", "End Time", "schedIdentity", "Is Break"
    }

        PopulateDataGridView(SchedulesQuery, connection, dgvsched, hideSchedulesColumns)

        For Each row As DataGridViewRow In dgvsched.Rows
            For Each cell As DataGridViewCell In row.Cells
                If cell.Value IsNot Nothing AndAlso Not IsDBNull(cell.Value) AndAlso cell.Value.ToString().Trim().ToUpper() = "NONE" Then
                    cell.Value = ""
                End If
            Next
        Next

    End Sub


#Region "Preschool Schedule Cell Click"

    Private Sub dgvelemsched_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvsched.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvsched.Rows.Count Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub
        Dim selectedRow = dgvsched.Rows(e.RowIndex)
        Dim scheduleID As Integer = If(IsDBNull(selectedRow.Cells("ID").Value), 0, CInt(selectedRow.Cells("ID").Value))
        Dim Academic As String = If(IsDBNull(selectedRow.Cells("Academic").Value), String.Empty, selectedRow.Cells("Academic").Value.ToString())
        If Academic IsNot Nothing AndAlso Not Academic.ToString().StartsWith("E", StringComparison.OrdinalIgnoreCase) Then
            If scheduleID > 0 Then
                Dim lvlID As Integer = If(IsDBNull(selectedRow.Cells("Level ID").Value), 0, CInt(selectedRow.Cells("Level ID").Value))
                Dim sectionID As Integer = If(IsDBNull(selectedRow.Cells("Section ID").Value), 0, CInt(selectedRow.Cells("Section ID").Value))
                Dim subjectID As Integer = If(IsDBNull(selectedRow.Cells("Subject ID").Value), 0, CInt(selectedRow.Cells("Subject ID").Value))
                Dim teacherID As Integer = If(IsDBNull(selectedRow.Cells("Teacher ID").Value), 0, CInt(selectedRow.Cells("Teacher ID").Value))
                Dim schedIdentity As Integer = If(IsDBNull(selectedRow.Cells("schedIdentity").Value), 0, CInt(selectedRow.Cells("schedIdentity").Value))
                Dim classDaysRaw As String = If(IsDBNull(selectedRow.Cells("Class Days").Value), String.Empty, selectedRow.Cells("Class Days").Value.ToString())
                Dim classDaysArray As String() = classDaysRaw.Replace(" ", "").Split({","}, StringSplitOptions.RemoveEmptyEntries)
                Dim Section As String = If(IsDBNull(selectedRow.Cells("Section").Value), String.Empty, selectedRow.Cells("Section").Value.ToString())
                Dim Proffesor As String = If(IsDBNull(selectedRow.Cells("Teacher").Value), String.Empty, selectedRow.Cells("Teacher").Value.ToString())
                Dim Level As String = If(IsDBNull(selectedRow.Cells("Level").Value), String.Empty, selectedRow.Cells("Level").Value.ToString())

                Dim starttime As DateTime = If(IsDBNull(selectedRow.Cells("Start Time").Value), DateTime.MinValue, DateTime.Today.Add(CType(selectedRow.Cells("Start Time").Value, TimeSpan)))
                Dim endtime As DateTime = If(IsDBNull(selectedRow.Cells("End Time").Value), DateTime.MinValue, DateTime.Today.Add(CType(selectedRow.Cells("End Time").Value, TimeSpan)))
                Dim isBreak As Object = selectedRow.Cells("Is Break").Value

                Dim daysMapping As New Dictionary(Of String, CheckBox) From {
                    {"M", preschoolschedule.Monday},
                    {"T", preschoolschedule.Tuesday},
                    {"W", preschoolschedule.Wednesday},
                    {"Th", preschoolschedule.Thursday},
                    {"F", preschoolschedule.Friday}
                }

                For Each chk As CheckBox In daysMapping.Values
                    chk.Checked = False
                Next

                For Each day As String In classDaysArray
                    If daysMapping.ContainsKey(day) Then
                        daysMapping(day).Checked = True
                    End If
                Next

                preschoolschedule.txtacademic.Text = Academic

                If Not IsDBNull(isBreak) Then
                    preschoolschedule.break = CBool(isBreak)

                    If preschoolschedule.break = True OrElse preschoolschedule.break = False Then
                        preschoolschedule.CheckBox1.Checked = preschoolschedule.break
                        preschoolschedule.CheckBox1.Enabled = False
                    End If
                End If

                preschoolschedule.txtgrade.ReadOnly = True
                preschoolschedule.txtsection.ReadOnly = True
                preschoolschedule.txtgrade.Text = Level
                preschoolschedule.txtsection.Text = Section
                preschoolschedule.scheduleID = scheduleID
                preschoolschedule.GradeID = lvlID
                preschoolschedule.sectionsID = sectionID
                preschoolschedule.startTime.Value = starttime
                preschoolschedule.endTime.Value = endtime
                preschoolschedule.schedidentityID = schedIdentity
                preschoolschedule.btnUpdate.Visible = True
                preschoolschedule.btnDelete.Visible = True
                preschoolschedule.btnSave.Visible = False
                preschoolschedule.txtTeacher.text = Proffesor
                preschoolschedule.PopulateComboBoxes()
                preschoolschedule.ProffesorID = teacherID
                preschoolschedule.Show()
                preschoolschedule.cmbsubject.SelectedValue = subjectID
            End If
        Else
            If scheduleID > 0 Then
                Dim lvlID As Integer = If(IsDBNull(selectedRow.Cells("Level ID").Value), 0, CInt(selectedRow.Cells("Level ID").Value))
                Dim sectionID As Integer = If(IsDBNull(selectedRow.Cells("Section ID").Value), 0, CInt(selectedRow.Cells("Section ID").Value))
                Dim subjectID As Integer = If(IsDBNull(selectedRow.Cells("Subject ID").Value), 0, CInt(selectedRow.Cells("Subject ID").Value))
                Dim teacherID As Integer = If(IsDBNull(selectedRow.Cells("Teacher ID").Value), 0, CInt(selectedRow.Cells("Teacher ID").Value))
                Dim schedIdentity As Integer = If(IsDBNull(selectedRow.Cells("schedIdentity").Value), 0, CInt(selectedRow.Cells("schedIdentity").Value))
                Dim classDaysRaw As String = If(IsDBNull(selectedRow.Cells("Class Days").Value), String.Empty, selectedRow.Cells("Class Days").Value.ToString())
                Dim classDaysArray As String() = classDaysRaw.Replace(" ", "").Split({","}, StringSplitOptions.RemoveEmptyEntries)
                Dim Section As String = If(IsDBNull(selectedRow.Cells("Section").Value), String.Empty, selectedRow.Cells("Section").Value.ToString())
                Dim Level As String = If(IsDBNull(selectedRow.Cells("Level").Value), String.Empty, selectedRow.Cells("Level").Value.ToString())

                Dim starttime As DateTime = If(IsDBNull(selectedRow.Cells("Start Time").Value), DateTime.MinValue, DateTime.Today.Add(CType(selectedRow.Cells("Start Time").Value, TimeSpan)))
                Dim endtime As DateTime = If(IsDBNull(selectedRow.Cells("End Time").Value), DateTime.MinValue, DateTime.Today.Add(CType(selectedRow.Cells("End Time").Value, TimeSpan)))
                Dim isBreak As Object = selectedRow.Cells("Is Break").Value

                Dim daysMapping As New Dictionary(Of String, CheckBox) From {
                    {"M", maintenancesched.CheckMonday},
                    {"T", maintenancesched.CheckTuesday},
                    {"W", maintenancesched.CheckWednesday},
                    {"Th", maintenancesched.CheckThursday},
                    {"F", maintenancesched.CheckFriday}
                }

                For Each chk As CheckBox In daysMapping.Values
                    chk.Checked = False
                Next

                For Each day As String In classDaysArray
                    If daysMapping.ContainsKey(day) Then
                        daysMapping(day).Checked = True
                    End If
                Next

                If Not IsDBNull(isBreak) Then
                    maintenancesched.break = CBool(isBreak)

                    If maintenancesched.break = True OrElse maintenancesched.break = False Then
                        maintenancesched.CheckBox1.Checked = maintenancesched.break
                        maintenancesched.CheckBox1.Enabled = False
                    End If
                End If

                maintenancesched.txtacademic.Text = Academic
                maintenancesched.txtgrade.ReadOnly = True
                maintenancesched.txtsection.ReadOnly = True
                maintenancesched.txtgrade.Text = Level
                maintenancesched.txtsection.Text = Section
                maintenancesched.scheduleID = scheduleID
                maintenancesched.GradeID = lvlID
                maintenancesched.sectionsID = sectionID
                maintenancesched.startTime.Value = starttime
                maintenancesched.endTime.Value = endtime
                maintenancesched.schedidentityID = schedIdentity
                maintenancesched.btnUpdate.Visible = True
                maintenancesched.btnDelete.Visible = True
                maintenancesched.btnSave.Visible = False
                maintenancesched.PopulateComboBoxes()
                maintenancesched.Show()
                maintenancesched.cmbsubject.SelectedValue = subjectID
                maintenancesched.cmbTeacher.SelectedValue = teacherID
            End If
        End If

    End Sub


#End Region
    Private Sub btnsaveelem_Click(sender As Object, e As EventArgs) Handles btnsaveelem.Click
        If GetActiveSchoolYear() = 0 Then
            MessageBox.Show("You cannot add a schedule because there is no active school year.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        maintenancesched.btnDelete.Visible = False
        maintenancesched.btnUpdate.Visible = False
        maintenancesched.btnSave.Visible = True
        maintenancesched.GradeID = lvlID
        maintenancesched.txtgrade.Text = lbllevel.Text
        maintenancesched.sectionsID = sectID
        maintenancesched.txtsection.Text = lblsection.Text
        maintenancesched.Show()
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub

    Private Sub btnsavepreschool_Click(sender As Object, e As EventArgs) Handles btnsavepreschool.Click
        If GetActiveSchoolYear() = 0 Then
            MessageBox.Show("You cannot add a schedule because there is no active school year.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        preschoolschedule.btnDelete.Visible = False
        preschoolschedule.btnUpdate.Visible = False
        preschoolschedule.btnSave.Visible = True
        preschoolschedule.GradeID = lvlID
        preschoolschedule.txtgrade.Text = lbllevel.Text
        preschoolschedule.sectionsID = sectID
        preschoolschedule.txtsection.Text = lblsection.Text
        preschoolschedule.Show()
    End Sub

    Private Sub Guna2HtmlLabel4_Click(sender As Object, e As EventArgs) Handles Guna2HtmlLabel4.Click

    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        ViewSchedule()
    End Sub

End Class