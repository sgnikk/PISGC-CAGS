Imports MySql.Data.MySqlClient
Public Class SubjectGradingPage
    Public TeacherID As Integer = teacherdashoard.TeacherID
    Dim syID As Integer = GetActiveSchoolYear()

    Private Sub SubjectGradingPage_Load(sender As Object, e As EventArgs) Handles Me.Load
        Dim queryacademic As String = "SELECT academicID, academic FROM tbl_academics WHERE status = 'Active' ORDER BY academic ASC"
        BindComboBox(cmbacademic, queryacademic, "academic", "academicID")

        If cmbacademic.Items.Count > 0 Then
            cmbacademic.SelectedIndex = 0
        End If

        SubjectHandles()
        SubjectPreschoolHandles()

        Dim button As New DataGridViewButtonColumn()
        button.HeaderText = "Action"
        button.Name = "View Students"
        button.Text = "View Students"
        button.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        button.Width = 150
        button.UseColumnTextForButtonValue = True
        dgvelemsubjectlist.Columns.Add(button)

        Dim preskolbutton As New DataGridViewButtonColumn()
        preskolbutton.HeaderText = "Action"
        preskolbutton.Name = "View Students"
        preskolbutton.Text = "View Students"
        preskolbutton.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        preskolbutton.Width = 150
        preskolbutton.UseColumnTextForButtonValue = True
        dgvpreskol.Columns.Add(preskolbutton)

        FilterDataGridViewSchedules()
    End Sub

    Public Function GetAcademicID() As Integer
        If cmbacademic.SelectedItem Is Nothing Then
            If cmbacademic.Items.Count > 0 Then
                cmbacademic.SelectedIndex = 0
            Else
                Return 0
            End If
        End If
        Dim selectedRow As DataRowView = CType(cmbacademic.SelectedItem, DataRowView)
        Return Convert.ToInt32(selectedRow("academicID"))
    End Function

    Public Function GetAcademicName(academicID As Integer) As String
        Dim academicName As String = ""

        Try
            If connection.State = ConnectionState.Closed Then
                connection.Open()
            End If

            Dim query As String = "SELECT academic FROM tbl_academics WHERE academicID = @acadID"
            Dim cmd As New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@acadID", academicID)

            Dim result As Object = cmd.ExecuteScalar()
            If result IsNot Nothing Then
                academicName = result.ToString()
            End If

        Catch ex As Exception
            MessageBox.Show("Error fetching academic name: " & ex.Message)
        Finally
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return academicName
    End Function

    Public Sub SubjectHandles()
        Dim academicID As Integer = GetAcademicID()

        Dim SchedulesQuery As String = $"
       SELECT 
            COALESCE(a.academic, 'Unknown') AS Academic,
            g.gradelvlID AS 'Level ID',
            s.scheduleID AS 'ID',
            a.academicID AS 'academicID',
            s.classday AS 'Class Day',
            COALESCE(
                CASE 
                    WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', LEFT(t.middlename, 1), '. ', t.lastname)
                    WHEN t.gender = 'Female' THEN CONCAT('Mrs. ', t.firstname, ' ', LEFT(t.middlename, 1), '. ', t.lastname)
                    ELSE CONCAT(t.firstname, ' ', LEFT(t.middlename, 1), '. ', t.lastname) 
                END, 'NONE'
            ) AS Teacher,
            COALESCE(sub.subject, 'NONE') AS Subject,
            CONCAT(DATE_FORMAT(s.startTime, '%h:%i'), ' - ', DATE_FORMAT(s.endTime, '%h:%i')) AS 'Time',
            COALESCE(sec.section, 'NONE') AS Section,
            COALESCE(g.grade, 'NONE') AS Level,
            t.ID AS 'Teacher ID',
            sub.subjectID AS 'Subject ID',
            sec.sectionID AS 'Section ID',
            s.startTime AS 'Start',
            s.endTime AS 'End'
        FROM tbl_schedules s
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_sections sec ON s.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON s.ID = t.ID
        LEFT JOIN tbl_subjects sub ON s.subjectID = sub.subjectID
        LEFT JOIN tbl_schoolyr sy ON s.schoolyrID = sy.schoolyrID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        WHERE s.status = 'Active' 
        AND t.ID = {TeacherID} AND sy.schoolyrID = {syID} AND a.academicID = {academicID}
        GROUP BY sec.sectionID, g.gradelvlID, sub.subjectID, sy.schoolyrID
        ORDER BY s.classday ASC;"

        Dim hideSchedulesColumns As String() = {
        "ID", "Teacher", "Class Day", "Time",
        "Teacher ID", "Subject ID", "Section ID", "Level ID",
        "Start", "End", "academicID"
        }

        PopulateDataGridView(SchedulesQuery, connection, dgvelemsubjectlist, hideSchedulesColumns)

        Dim acadName As String = GetAcademicName(academicID)
        If dgvelemsubjectlist.Columns.Contains("Level") Then
            If acadName.ToLower.StartsWith("e") Then
                dgvelemsubjectlist.Columns("Level").HeaderText = "Grade"
            ElseIf acadName.ToLower.StartsWith("p") Then
                dgvelemsubjectlist.Columns("Level").HeaderText = "Kinder"
            Else
                dgvelemsubjectlist.Columns("Level").HeaderText = "Level"
            End If
        End If
    End Sub

    Public Sub SubjectPreschoolHandles()
        Dim academicID As Integer = GetAcademicID()

        Dim SchedulesQuery As String = $"
           SELECT 
                COALESCE(a.academic, 'Unknown') AS Academic,
                g.gradelvlID AS 'Level ID',
                s.scheduleID AS 'ID',
                a.academicID AS 'academicID',
                s.classday AS 'Class Day',
                COALESCE(
                    CASE 
                        WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', LEFT(t.middlename, 1), '. ', t.lastname)
                        WHEN t.gender = 'Female' THEN CONCAT('Mrs. ', t.firstname, ' ', LEFT(t.middlename, 1), '. ', t.lastname)
                        ELSE CONCAT(t.firstname, ' ', LEFT(t.middlename, 1), '. ', t.lastname) 
                    END, 'NONE'
                ) AS Teacher,
                COALESCE(sub.subject, 'NONE') AS Subject,
                CONCAT(DATE_FORMAT(s.startTime, '%h:%i'), ' - ', DATE_FORMAT(s.endTime, '%h:%i')) AS 'Time',
                COALESCE(sec.section, 'NONE') AS Section,
                COALESCE(g.grade, 'NONE') AS Level,
                t.ID AS 'Teacher ID',
                sub.subjectID AS 'Subject ID',
                sec.sectionID AS 'Section ID',
                s.startTime AS 'Start',
                s.endTime AS 'End'
            FROM tbl_schedules s
            LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
            LEFT JOIN tbl_sections sec ON s.sectionID = sec.sectionID
            LEFT JOIN tbl_employee t ON s.ID = t.ID
            LEFT JOIN tbl_subjects sub ON s.subjectID = sub.subjectID
            LEFT JOIN tbl_schoolyr sy ON s.schoolyrID = sy.schoolyrID
            LEFT JOIN tbl_academics a ON g.academicID = a.academicID
            WHERE s.status = 'Active' 
            AND t.ID = {TeacherID} AND sy.schoolyrID = {syID} AND a.academicID = {academicID}
            GROUP BY sec.sectionID, g.gradelvlID, sub.subjectID, sy.schoolyrID
            ORDER BY s.classday ASC;"

        Dim hideSchedulesColumns As String() = {
            "ID", "Teacher", "Class Day", "Time",
            "Teacher ID", "Subject ID", "Section ID", "Level ID",
            "Start", "End", "academicID"
            }

        PopulateDataGridView(SchedulesQuery, connection, dgvpreskol, hideSchedulesColumns)
    End Sub

    Private Sub dgvsubjectlist_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvelemsubjectlist.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvelemsubjectlist.Rows.Count OrElse e.ColumnIndex < 0 Then Exit Sub

        Dim selectedRow = dgvelemsubjectlist.Rows(e.RowIndex)
        Dim columnName As String = dgvelemsubjectlist.Columns(e.ColumnIndex).Name

        Dim subjectID As Integer = If(IsDBNull(selectedRow.Cells("Subject ID").Value), 0, CInt(selectedRow.Cells("Subject ID").Value))
        Dim LevelID As Integer = If(IsDBNull(selectedRow.Cells("Level ID").Value), 0, CInt(selectedRow.Cells("Level ID").Value))
        Dim SectionID As Integer = If(IsDBNull(selectedRow.Cells("Section ID").Value), 0, CInt(selectedRow.Cells("Section ID").Value))
        Dim subjectNames As String = If(IsDBNull(selectedRow.Cells("Subject").Value), String.Empty, selectedRow.Cells("Subject").Value.ToString())

        If columnName = "View Students" AndAlso subjectID > 0 Then
            teacherpanelgrade.lvlID = LevelID
            teacherpanelgrade.SubjectsID = subjectID
            teacherpanelgrade.section = SectionID
            teacherpanelgrade.Guna2HtmlLabel2.Text = subjectNames
            teacherpanelgrade.SubjectName = subjectNames
            If Not IsAllowedToGrade() Then
                MessageBox.Show("You can start grading a student if the school year is ongoing.",
                    "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If CheckIfAlreadyAssessment(subjectID, TeacherID) Then
                teacherpanelgrade.Show()
                teacherpanelgrade.DisplayStudent()
            Else
                MessageBox.Show($"There is no assessment yet for the subject '{subjectNames}'.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
        End If
    End Sub

    Public Function IsAllowedToGrade() As Boolean
        Dim currentDate As Date = Date.Now.Date
        Try
            OpenConnection()
            Dim query As String = "SELECT COUNT(*) FROM tbl_schoolyr WHERE startyr <= @currentDate AND status = 'Active'"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.Add("@currentDate", MySqlDbType.Date).Value = currentDate
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                Return count > 0
            End Using

        Catch ex As Exception
            'MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return False
    End Function


    Public Function CheckIfAlreadyAssessment(subject As Integer, teacherID As Integer) As Boolean
        Dim exists As Boolean = False

        Try
            OpenConnection()

            Dim cmdcheck As New MySqlCommand("SELECT COUNT(subjectID) FROM tbl_elemassessment WHERE subjectID = @subject AND status = @status AND ID = @ID", connection)
            cmdcheck.Parameters.AddWithValue("@subject", subject)
            cmdcheck.Parameters.AddWithValue("@ID", teacherID)
            cmdcheck.Parameters.AddWithValue("@status", "Active")

            Dim result As Object = cmdcheck.ExecuteScalar()

            If result IsNot Nothing AndAlso Not IsDBNull(result) AndAlso Convert.ToInt32(result) > 0 Then
                exists = True
            End If

        Catch ex As Exception
            MessageBox.Show("Error checking assessment: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try

        Return exists
    End Function



    Private Sub dgvpreskol_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvpreskol.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvpreskol.Rows.Count OrElse e.ColumnIndex < 0 Then Exit Sub

        Dim selectedRow = dgvpreskol.Rows(e.RowIndex)
        Dim columnName As String = dgvpreskol.Columns(e.ColumnIndex).Name

        Dim subjectID As Integer = If(IsDBNull(selectedRow.Cells("Subject ID").Value), 0, CInt(selectedRow.Cells("Subject ID").Value))
        Dim LevelID As Integer = If(IsDBNull(selectedRow.Cells("Level ID").Value), 0, CInt(selectedRow.Cells("Level ID").Value))
        Dim SectionID As Integer = If(IsDBNull(selectedRow.Cells("Section ID").Value), 0, CInt(selectedRow.Cells("Section ID").Value))
        Dim subjectNames As String = If(IsDBNull(selectedRow.Cells("Subject").Value), String.Empty, selectedRow.Cells("Subject").Value.ToString())

        If columnName = "View Students" AndAlso subjectID > 0 Then
            teacherpreschoolgrade.lvlID = LevelID
            teacherpreschoolgrade.SubjectsID = subjectID
            teacherpreschoolgrade.section = SectionID
            teacherpreschoolgrade.Guna2HtmlLabel2.Text = subjectNames
            teacherpreschoolgrade.SubjectName = subjectNames
            teacherpreschoolgrade.Show()
            teacherpreschoolgrade.DisplayStudent()
        End If
    End Sub

    Public Sub FilterDataGridViewSchedules()
        If cmbacademic.SelectedValue IsNot Nothing AndAlso IsNumeric(cmbacademic.SelectedValue) Then
            OpenConnection()
            Dim cmdselect As New MySqlCommand($"SELECT academic FROM tbl_academics WHERE status = 'Active' AND academicID = {cmbacademic.SelectedValue}", connection)
            Dim academicName As Object = cmdselect.ExecuteScalar()
            CloseConnection()

            If academicName IsNot Nothing AndAlso Not academicName.ToString().StartsWith("E", StringComparison.OrdinalIgnoreCase) Then
                dgvpreskol.Visible = True
                dgvelemsubjectlist.Visible = False
                SubjectPreschoolHandles()
            Else
                dgvpreskol.Visible = False
                dgvelemsubjectlist.Visible = True
                SubjectHandles()
            End If
        End If
    End Sub

    Private Sub cmbacademic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbacademic.SelectedIndexChanged
        FilterDataGridViewSchedules()
    End Sub
End Class