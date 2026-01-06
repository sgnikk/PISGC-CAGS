Imports MySql.Data.MySqlClient
Public Class teacherpanelsched
    Public employeeID As Integer = teacherdashoard.TeacherID
    Public syID As Integer = GetActiveSchoolYear()

    Private Sub teacherpanelsched_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadTeacherSchedule()
        Guna2HtmlLabel4.Text = "Grade Level :"
        Guna2HtmlLabel1.Text = "Section :"
        Guna2HtmlLabel2.Text = "Academic Level :"

        Dim queryacademic As String = $"
        SELECT DISTINCT 
            a.academicID,
            a.academic AS 'Academic'
        FROM tbl_schedules s
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        LEFT JOIN tbl_schoolyr sy ON s.schoolyrID = sy.schoolyrID
        LEFT JOIN tbl_employee t ON s.ID = t.ID
        WHERE s.status = 'Active'
          AND t.ID = {employeeID}
          AND sy.schoolyrID = {syID}
        ORDER BY g.grade ASC"
        BindComboBox(cmboxacademic, queryacademic, "Academic", "academicID")
    End Sub

    Private Sub cmboxacademic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmboxacademic.SelectedIndexChanged
        Dim queryGrade As String = $"
        SELECT DISTINCT 
            g.gradelvlID,
            g.grade AS Level
        FROM tbl_schedules s
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        LEFT JOIN tbl_schoolyr sy ON s.schoolyrID = sy.schoolyrID
        LEFT JOIN tbl_employee t ON s.ID = t.ID
        WHERE s.status = 'Active'
          AND t.ID = {employeeID}
          AND sy.schoolyrID = {syID}
          AND a.academicID = {cmboxacademic.SelectedValue}
        ORDER BY g.grade ASC"
        BindComboBox(cmbGrade, queryGrade, "Level", "gradelvlID")
    End Sub

    Private Sub cmbGrade_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbGrade.SelectedIndexChanged
        If cmbGrade.SelectedItem IsNot Nothing Then
            Dim selectedRow As DataRowView = CType(cmbGrade.SelectedItem, DataRowView)
            Dim levelID = Convert.ToInt32(selectedRow("gradelvlID"))


            Dim commandS As New MySqlCommand($"
            SELECT DISTINCT 
              sec.sectionID,
              sec.section AS Section,
              g.gradelvlID,
              g.grade AS Level
            FROM tbl_schedules s
            LEFT JOIN tbl_sections sec ON s.sectionID = sec.sectionID
            LEFT JOIN tbl_gradelvl g ON sec.gradelvlID = g.gradelvlID
            LEFT JOIN tbl_schoolyr sy ON s.schoolyrID = sy.schoolyrID
            LEFT JOIN tbl_employee t ON s.ID = t.ID
            WHERE s.status = 'Active'
              AND t.ID = {employeeID}
              AND sy.schoolyrID = {syID}
              AND g.gradelvlID = {levelID}
            ORDER BY sec.section ASC;", connection)

            Dim adapter As New MySqlDataAdapter(commandS)
            Dim dt As New DataTable

            adapter.Fill(dt)
            cmbSection.DataSource = dt
            cmbSection.DisplayMember = "Section"
            cmbSection.ValueMember = "sectionID"
        End If
    End Sub

    Public Sub LoadTeacherSchedule()
        Dim SchedulesQuery As String = $"
        SELECT 
              MIN(s.scheduleID) AS 'ID',
              a.academicID AS 'academicID',
              COALESCE(
                CASE 
                  WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                  WHEN t.gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                  ELSE CONCAT(t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                END, 'NONE'
              ) AS Teacher,
              GROUP_CONCAT(DISTINCT 
                CASE 
                  WHEN s.classday = 'Monday' THEN 'M'
                  WHEN s.classday = 'Tuesday' THEN 'T'
                  WHEN s.classday = 'Wednesday' THEN 'W'
                  WHEN s.classday = 'Thursday' THEN 'Th'
                  WHEN s.classday = 'Friday' THEN 'F'
                END
                ORDER BY FIELD(s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday')
                SEPARATOR ', '
              ) AS 'Class Days',
              COALESCE(sub.subject, 'NONE') AS Subject,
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
              s.schedIdentity
            FROM tbl_schedules s
            LEFT JOIN tbl_gradelvl   g   ON s.gradelvlID = g.gradelvlID
            LEFT JOIN tbl_sections   sec ON s.sectionID = sec.sectionID
            LEFT JOIN tbl_employee   t   ON s.ID = t.ID
            LEFT JOIN tbl_subjects   sub ON s.subjectID = sub.subjectID
            LEFT JOIN tbl_academics  a   ON g.academicID = a.academicID
            LEFT JOIN tbl_schoolyr   sy  ON s.schoolyrID = sy.schoolyrID
            WHERE s.status = 'Active' 
              AND t.ID = {employeeID} 
              AND sy.schoolyrID = {syID}
            GROUP BY 
              s.gradelvlID, s.sectionID, s.subjectID, s.ID, s.startTime, s.endTime, 
              a.academicID, t.ID, sub.subjectID, sec.sectionID, g.gradelvlID
            ORDER BY 
              MIN(s.startTime) ASC, 
              FIELD(s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday') ASC;"
        Dim hideSchedulesColumns As String() = {"schedIdentity", "ID", "Teacher ID", "Subject ID", "Section ID", "Level ID", "Start Time", "End Time", "Start", "End", "academicID", "Academic"}
        PopulateDataGridView(SchedulesQuery, connection, dgvschedulelist, hideSchedulesColumns)
    End Sub

    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        Dim levelID As Integer = 0
        Dim sectionID As Integer = 0
        Dim gradeSelected As Boolean = False
        Dim sectionSelected As Boolean = False

        If cmbGrade.SelectedItem IsNot Nothing Then
            Dim selectedRow As DataRowView = CType(cmbGrade.SelectedItem, DataRowView)
            levelID = Convert.ToInt32(selectedRow("gradelvlID"))
            gradeSelected = True
        End If

        If cmbSection.SelectedItem IsNot Nothing Then
            Dim selectedRow As DataRowView = CType(cmbSection.SelectedItem, DataRowView)
            sectionID = Convert.ToInt32(selectedRow("sectionID"))
            sectionSelected = True
        End If

        If gradeSelected AndAlso Not sectionSelected Then
            FilterSchedByGrade(levelID)
        ElseIf sectionSelected AndAlso Not gradeSelected Then
            FilterSchedBySection(sectionID)
        ElseIf gradeSelected AndAlso sectionSelected Then
            FilterSchedByGradeAndSection(sectionID, levelID)
        Else
            LoadTeacherSchedule()
        End If
    End Sub


    Public Sub FilterSchedByGrade(GradeLevel As Integer)
        Dim SchedulesQuery As String = $"
        SELECT 
              MIN(s.scheduleID) AS 'ID',
              a.academicID AS 'academicID',
              COALESCE(
                CASE 
                  WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                  WHEN t.gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                  ELSE CONCAT(t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                END, 'NONE'
              ) AS Teacher,
              GROUP_CONCAT(DISTINCT 
                CASE 
                  WHEN s.classday = 'Monday' THEN 'M'
                  WHEN s.classday = 'Tuesday' THEN 'T'
                  WHEN s.classday = 'Wednesday' THEN 'W'
                  WHEN s.classday = 'Thursday' THEN 'Th'
                  WHEN s.classday = 'Friday' THEN 'F'
                END
                ORDER BY FIELD(s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday')
                SEPARATOR ', '
              ) AS 'Class Days',
              COALESCE(sub.subject, 'NONE') AS Subject,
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
              s.schedIdentity
            FROM tbl_schedules s
            LEFT JOIN tbl_gradelvl   g   ON s.gradelvlID = g.gradelvlID
            LEFT JOIN tbl_sections   sec ON s.sectionID = sec.sectionID
            LEFT JOIN tbl_employee   t   ON s.ID = t.ID
            LEFT JOIN tbl_subjects   sub ON s.subjectID = sub.subjectID
            LEFT JOIN tbl_academics  a   ON g.academicID = a.academicID
            LEFT JOIN tbl_schoolyr   sy  ON s.schoolyrID = sy.schoolyrID
            WHERE s.status = 'Active' 
              AND t.ID = {employeeID} 
              AND sy.schoolyrID = {syID}
              AND g.gradelvlID = {GradeLevel}
            GROUP BY 
              s.gradelvlID, s.sectionID, s.subjectID, s.ID, s.startTime, s.endTime, 
              a.academicID, t.ID, sub.subjectID, sec.sectionID, g.gradelvlID
            ORDER BY 
              MIN(s.startTime) ASC, 
              FIELD(s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday') ASC;"
        Dim hideSchedulesColumns As String() = {"schedIdentity", "ID", "Teacher ID", "Subject ID", "Section ID", "Level ID", "Start", "End", "academicID", "Academic"}
        PopulateDataGridView(SchedulesQuery, connection, dgvschedulelist, hideSchedulesColumns)
    End Sub

    Public Sub FilterSchedBySection(Section As Integer)
        Dim SchedulesQuery As String = $"
        SELECT 
              MIN(s.scheduleID) AS 'ID',
              a.academicID AS 'academicID',
              COALESCE(
                CASE 
                  WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                  WHEN t.gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                  ELSE CONCAT(t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                END, 'NONE'
              ) AS Teacher,
              GROUP_CONCAT(DISTINCT 
                CASE 
                  WHEN s.classday = 'Monday' THEN 'M'
                  WHEN s.classday = 'Tuesday' THEN 'T'
                  WHEN s.classday = 'Wednesday' THEN 'W'
                  WHEN s.classday = 'Thursday' THEN 'Th'
                  WHEN s.classday = 'Friday' THEN 'F'
                END
                ORDER BY FIELD(s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday')
                SEPARATOR ', '
              ) AS 'Class Days',
              COALESCE(sub.subject, 'NONE') AS Subject,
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
              s.schedIdentity
            FROM tbl_schedules s
            LEFT JOIN tbl_gradelvl   g   ON s.gradelvlID = g.gradelvlID
            LEFT JOIN tbl_sections   sec ON s.sectionID = sec.sectionID
            LEFT JOIN tbl_employee   t   ON s.ID = t.ID
            LEFT JOIN tbl_subjects   sub ON s.subjectID = sub.subjectID
            LEFT JOIN tbl_academics  a   ON g.academicID = a.academicID
            LEFT JOIN tbl_schoolyr   sy  ON s.schoolyrID = sy.schoolyrID
            WHERE s.status = 'Active' 
              AND t.ID = {employeeID} 
              AND sy.schoolyrID = {syID}
              AND sec.sectionID = {Section}
            GROUP BY 
              s.gradelvlID, s.sectionID, s.subjectID, s.ID, s.startTime, s.endTime, 
              a.academicID, t.ID, sub.subjectID, sec.sectionID, g.gradelvlID
            ORDER BY 
              MIN(s.startTime) ASC, 
              FIELD(s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday') ASC;"
        Dim hideSchedulesColumns As String() = {"schedIdentity", "ID", "Teacher ID", "Subject ID", "Section ID", "Level ID", "Start", "End", "academicID", "Academic"}
        PopulateDataGridView(SchedulesQuery, connection, dgvschedulelist, hideSchedulesColumns)
    End Sub

    Public Sub FilterSchedByGradeAndSection(Section As Integer, GradeLevel As Integer)
        Dim SchedulesQuery As String = $"
        SELECT 
              MIN(s.scheduleID) AS 'ID',
              a.academicID AS 'academicID',
              COALESCE(
                CASE 
                  WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                  WHEN t.gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                  ELSE CONCAT(t.firstname, ' ', LEFT(t.middlename, 1), ' ', t.lastname)
                END, 'NONE'
              ) AS Teacher,
              GROUP_CONCAT(DISTINCT 
                CASE 
                  WHEN s.classday = 'Monday' THEN 'M'
                  WHEN s.classday = 'Tuesday' THEN 'T'
                  WHEN s.classday = 'Wednesday' THEN 'W'
                  WHEN s.classday = 'Thursday' THEN 'Th'
                  WHEN s.classday = 'Friday' THEN 'F'
                END
                ORDER BY FIELD(s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday')
                SEPARATOR ', '
              ) AS 'Class Days',
              COALESCE(sub.subject, 'NONE') AS Subject,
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
              s.schedIdentity
            FROM tbl_schedules s
            LEFT JOIN tbl_gradelvl   g   ON s.gradelvlID = g.gradelvlID
            LEFT JOIN tbl_sections   sec ON s.sectionID = sec.sectionID
            LEFT JOIN tbl_employee   t   ON s.ID = t.ID
            LEFT JOIN tbl_subjects   sub ON s.subjectID = sub.subjectID
            LEFT JOIN tbl_academics  a   ON g.academicID = a.academicID
            LEFT JOIN tbl_schoolyr   sy  ON s.schoolyrID = sy.schoolyrID
            WHERE s.status = 'Active' 
              AND t.ID = {employeeID} 
              AND sy.schoolyrID = {syID}
              AND sec.sectionID = {Section}
              AND g.gradelvlID = {GradeLevel}
            GROUP BY 
              s.gradelvlID, s.sectionID, s.subjectID, s.ID, s.startTime, s.endTime, 
              a.academicID, t.ID, sub.subjectID, sec.sectionID, g.gradelvlID
            ORDER BY 
              MIN(s.startTime) ASC, 
              FIELD(s.classday, 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday') ASC;"
        Dim hideSchedulesColumns As String() = {"schedIdentity", "ID", "Teacher ID", "Subject ID", "Section ID", "Level ID", "Start", "End", "academicID", "Academic"}
        PopulateDataGridView(SchedulesQuery, connection, dgvschedulelist, hideSchedulesColumns)
    End Sub


End Class