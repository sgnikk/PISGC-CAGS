Imports MySql.Data.MySqlClient
Public Class maintenancepanel
    Private Sub maintenancepanel_Load(sender As Object, e As EventArgs) Handles Me.Load
        DisplayData()
        Dim studentenrollbutton As New DataGridViewButtonColumn()
        studentenrollbutton.HeaderText = "Action"
        studentenrollbutton.Name = "View"
        studentenrollbutton.Text = "View"
        studentenrollbutton.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        studentenrollbutton.Width = 150
        studentenrollbutton.UseColumnTextForButtonValue = True
        dgvpressassessment.Columns.Add(studentenrollbutton)

        Dim elemschedviewbtn As New DataGridViewButtonColumn()
        elemschedviewbtn.HeaderText = "Action"
        elemschedviewbtn.Name = "View Schedule"
        elemschedviewbtn.Text = "View Schedule"
        elemschedviewbtn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        elemschedviewbtn.Width = 150
        elemschedviewbtn.UseColumnTextForButtonValue = True
        grdschedule.Columns.Add(elemschedviewbtn)


        Dim preschoolschedviewbtn As New DataGridViewButtonColumn()
        preschoolschedviewbtn.HeaderText = "Action"
        preschoolschedviewbtn.Name = "View Schedule"
        preschoolschedviewbtn.Text = "View Schedule"
        preschoolschedviewbtn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        preschoolschedviewbtn.Width = 150
        preschoolschedviewbtn.UseColumnTextForButtonValue = True
        dgvpreschool.Columns.Add(preschoolschedviewbtn)
        ComboBox()
    End Sub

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

    Public Sub ComboBox()
        Dim queryacademic As String = "SELECT academicID, academic FROM tbl_academics WHERE status = 'Active' ORDER BY academic ASC"
        BindComboBox(cmbacademic, queryacademic, "academic", "academicID")

        Dim queryacademicsection As String = "SELECT academicID, academic FROM tbl_academics WHERE status = 'Active' ORDER BY academic ASC"
        BindComboBox(cmbacademicsection, queryacademicsection, "academic", "academicID")

        Dim queryacademicsubject As String = "SELECT academicID, academic FROM tbl_academics WHERE status = 'Active' ORDER BY academic ASC"
        BindComboBox(cmbacademicsubject, queryacademicsubject, "academic", "academicID")


        FilterDataGridViewSchedules()
    End Sub

#Region "Buttons To Show Forms"

    Private Sub Guna2Button6_Click(sender As Object, e As EventArgs) Handles Guna2Button6.Click
        Using dialog As New schoolyear
            dialog.btnSave.Visible = True
            dialog.btnUpdate.Visible = False
            dialog.ShowDialog()
        End Using
    End Sub
    Private Sub Guna2Button4_Click(sender As Object, e As EventArgs) Handles Guna2Button4.Click
        Using dialog As New quarterform
            dialog.btnSave.Visible = True
            dialog.btnUpdate.Visible = False
            dialog.ShowDialog()
        End Using
    End Sub

    Private Sub Guna2Button8_Click(sender As Object, e As EventArgs) Handles Guna2Button8.Click
        Using dialog As New teacherform
            dialog.btnSave.Visible = True
            dialog.btnUpdate.Visible = False
            dialog.btnDelete.Visible = False
            dialog.ShowDialog()
        End Using
    End Sub
    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Using dialog As New gradelvlform
            dialog.btnSave.Visible = True
            dialog.btnUpdate.Visible = False
            dialog.btnDelete.Visible = False
            dialog.ShowDialog()
        End Using
    End Sub
    Private Sub Guna2Button11_Click(sender As Object, e As EventArgs) Handles Guna2Button11.Click
        Using dialog As New academicform
            dialog.btnSave.Visible = True
            dialog.btnUpdate.Visible = False
            dialog.btnDelete.Visible = False
            dialog.ShowDialog()
        End Using
    End Sub
    Private Sub Guna2Button10_Click(sender As Object, e As EventArgs) Handles Guna2Button10.Click
        Using dialog As New sectionform
            dialog.btnSave.Visible = True
            dialog.btnUpdate.Visible = False
            dialog.btnDelete.Visible = False
            dialog.ShowDialog()
        End Using
    End Sub
    Private Sub Guna2Button9_Click(sender As Object, e As EventArgs) Handles Guna2Button9.Click
        Using dialog As New subjectform
            dialog.btnSave.Visible = True
            dialog.btnUpdate.Visible = False
            dialog.btnDelete.Visible = False
            dialog.ShowDialog()
        End Using
    End Sub
#End Region

#Region "Function To Fetch Data's In DataGridViews"
    Public Sub DisplayData()
        Try
            OpenConnection()
            'SCHOOL YEAR
            Dim syquery As String = "
            SELECT
                schoolyrID AS 'ID',
                DATE_FORMAT(startyr, '%M %e, %Y') AS 'Class Start', 
                DATE_FORMAT(endyr, '%M %e, %Y') AS 'End Class', 
                startyr,
                endyr,
                Status 
            FROM tbl_schoolyr
            ORDER BY Status;"
            Dim hidesycolumns As String() = {"ID", "startyr", "endyr"}
            PopulateDataGridView(syquery, connection, grdvschoolyr, hidesycolumns)


            'Academic'
            Dim academicquery As String = "
            SELECT 
                academicID AS 'ID', 
                academic AS 'Academic', 
                status AS 'Status' 
            FROM tbl_academics
            WHERE status = 'Active'"
            Dim hiddenColumns As String() = {"ID", "Status"}
            PopulateDataGridView(academicquery, connection, gridviewacademic, hiddenColumns)

            'Grade Level'
            Dim Levelquery As String = "
            SELECT 
                a.academic AS 'Academic',
                a.academicID AS 'Academic ID',
                g.gradelvlID AS 'Level ID',
                g.grade AS 'Grade',
                g.status AS 'Status',
                g.meridian As 'meridian'
            FROM tbl_gradelvl g
            LEFT JOIN tbl_academics a ON g.academicID = a.academicID
            WHERE g.status = 'Active'
            ORDER BY 
                LEFT(g.grade, 1) DESC,
                CAST(SUBSTRING_INDEX(g.grade, ' ', -1) AS UNSIGNED) ASC"
            Dim hidelvlID As String() = {"Level ID", "Academic ID", "status", "meridian"}
            PopulateDataGridView(Levelquery, connection, grdviewlvl, hidelvlID)

            'Teachers'
            Dim TeachersQuery As String = "
            SELECT 
                ID,
                employeeID AS 'Employee ID',
                COALESCE(
                    CASE 
                        WHEN Gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', t.middlename, ' ', t.lastname,' ',t.suffix)
                        WHEN Gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                        ELSE CONCAT(t.firstname, ' ', t.middlename, ' ', t.lastname)
                    END, 'NONE'
                ) AS 'Teachers Name',
                Gender,
                firstname,
                middlename,
                t.suffix AS 'suffix',
                lastname,
                address AS 'Address',
                contactNumber AS 'Contact Number',
                Position,
                status AS 'Status'
            FROM tbl_employee t 
            WHERE status = 'Active'
            ORDER BY employeeID ASC;"
            Dim hideTeachersColumns As String() = {"Status", "firstname", "middlename", "lastname", "ID", "suffix"}
            PopulateDataGridView(TeachersQuery, connection, dgvTeachers, hideTeachersColumns)

            'Sections'
            Dim academicSection As Integer = CInt(cmbacademicsection.SelectedValue)
            Dim SectionsQuery As String = $"
            SELECT 
                s.sectionID,
                a.academic AS 'Academic',
                g.Grade,
                s.Section,
                g.gradelvlID,
                t.ID,
                COALESCE(
                    CASE 
                        WHEN t.Gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                        WHEN t.Gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                        ELSE CONCAT(t.firstname, ' ', t.middlename, ' ', t.lastname)
                    END, 'NONE'
                ) AS 'Class Adviser',
                s.capacity AS 'Student Capacity'
            FROM tbl_sections s 
            LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
            LEFT JOIN tbl_academics a ON g.academicID = a.academicID
            LEFT JOIN tbl_employee t ON s.ID = t.ID
            WHERE s.status = 'Active' AND a.academicID = {academicSection}
            ORDER BY 
            LEFT(g.grade, 1) DESC,
            CAST(SUBSTRING_INDEX(g.grade, ' ', -1) AS UNSIGNED) ASC;"
            Dim hideSectionsColumns As String() = {"sectionID", "gradelvlID", "ID"}
            PopulateDataGridView(SectionsQuery, connection, gdvsection, hideSectionsColumns)
            Dim acadName As String = GetAcademicName(academicSection)
            If gdvsection.Columns.Contains("Grade") Then
                If acadName.ToLower.StartsWith("e") Then
                    gdvsection.Columns("Grade").HeaderText = "Grade"
                ElseIf acadName.ToLower.StartsWith("p") Then
                    gdvsection.Columns("Grade").HeaderText = "Kinder"
                Else
                    gdvsection.Columns("Grade").HeaderText = "Level"
                End If
            End If

            'Subjects'
            Dim academicsubject As Integer = CInt(cmbacademicsubject.SelectedValue)
            Dim SubjectsQuery As String = $"
            SELECT
                a.academic AS 'Academic',
                g.Grade,
                s.subjectID, 
                s.subject AS 'Subjects',
                g.gradelvlID,
                a.academicID 
            FROM tbl_subjects s
            LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
            LEFT JOIN tbl_academics a ON g.academicID = a.academicID
            WHERE s.status = 'Active' AND a.academicID = {academicsubject}
            ORDER BY 
                LEFT(g.grade, 1) DESC,
                CAST(SUBSTRING_INDEX(g.grade, ' ', -1) AS UNSIGNED) ASC;"
            Dim hideSubjectsColumns As String() = {"subjectID", "gradelvlID", "academicID"}
            PopulateDataGridView(SubjectsQuery, connection, dgvsubjects, hideSubjectsColumns)
            Dim acadsubjectsName As String = GetAcademicName(academicsubject)
            If dgvsubjects.Columns.Contains("Grade") Then
                If acadsubjectsName.ToLower.StartsWith("e") Then
                    dgvsubjects.Columns("Grade").HeaderText = "Grade"
                ElseIf acadsubjectsName.ToLower.StartsWith("p") Then
                    dgvsubjects.Columns("Grade").HeaderText = "Kinder"
                Else
                    dgvsubjects.Columns("Grade").HeaderText = "Level"
                End If
            End If

            Dim LearningsQuery As String = "
            SELECT
                a.academic AS 'Academic',
                g.grade AS 'Level',
                s.subjectID, 
                s.subject AS 'Learnings',
                g.gradelvlID,
                a.academicID 
            FROM tbl_subjects s
            LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
            LEFT JOIN tbl_academics a ON g.academicID = a.academicID 
            WHERE s.status = 'Active' 
            AND LOWER(a.academic) NOT LIKE '%elementary%'
            ORDER BY 
                LEFT(g.grade, 1) DESC,
                CAST(SUBSTRING_INDEX(g.grade, ' ', -1) AS UNSIGNED) ASC;"
            Dim hideLearningColumns As String() = {"subjectID", "gradelvlID", "academicID"}
            PopulateDataGridView(LearningsQuery, connection, dgvpressassessment, hideLearningColumns)

            Dim SchedulesQuery As String = "
            SELECT 
                a.academic AS 'Academic',
                s.sectionID,
                s.Section,
                g.Grade,
                g.gradelvlID,
                t.ID,
                COALESCE(
                    CASE 
                        WHEN t.Gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                        WHEN t.Gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                        ELSE CONCAT(t.firstname, ' ', t.middlename, ' ', t.lastname)
                    END, 'NONE'
                ) AS 'Class Adviser',
                s.capacity AS 'Student Capacity'
            FROM tbl_sections s 
            LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
			LEFT JOIN tbl_academics a ON g.academicID = a.academicID
            LEFT JOIN tbl_employee t ON s.ID = t.ID
            WHERE s.status = 'Active' AND LOWER(a.academic) REGEXP '(^| )[e]'
            ORDER BY 
            LEFT(g.grade, 1) DESC,
            CAST(SUBSTRING_INDEX(g.grade, ' ', -1) AS UNSIGNED) ASC;"
            Dim hideSchedulesColumns As String() = {"sectionID", "gradelvlID", "ID", "Student Capacity"}
            PopulateDataGridView(SchedulesQuery, connection, grdschedule, hideSchedulesColumns)

            Dim SchedulespreschoolQuery As String = "
            SELECT 
                a.academic AS 'Academic',
                s.sectionID,
                s.Section,
                g.Grade,
                g.gradelvlID,
                t.ID,
                COALESCE(
                    CASE 
                        WHEN t.Gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                        WHEN t.Gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                        ELSE CONCAT(t.firstname, ' ', t.middlename, ' ', t.lastname)
                    END, 'NONE'
                ) AS 'Class Adviser',
                s.capacity AS 'Student Capacity'
            FROM tbl_sections s 
            LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
			LEFT JOIN tbl_academics a ON g.academicID = a.academicID
            LEFT JOIN tbl_employee t ON s.ID = t.ID
            WHERE s.status = 'Active' AND LOWER(a.academic) NOT REGEXP '(^| )[e]'
            ORDER BY 
            LEFT(g.grade, 1) DESC,
            CAST(SUBSTRING_INDEX(g.grade, ' ', -1) AS UNSIGNED) ASC;"
            Dim hideSchedulespreschoolColumns As String() = {"sectionID", "gradelvlID", "ID", "Student Capacity"}
            PopulateDataGridView(SchedulespreschoolQuery, connection, dgvpreschool, hideSchedulespreschoolColumns)


            Dim quarterquery As String = "
            SELECT 
                quarterID,
                quarter AS 'Quarter',
                status AS 'Status' 
            FROM tbl_quarter 
            ORDER BY quarter ASC;"
            Dim hidequartercolumns As String() = {"quarterID"}
            PopulateDataGridView(quarterquery, connection, dgvquarter, hidequartercolumns)

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub
#End Region

#Region "All About School Year"

    Private Sub grdvschoolyr_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grdvschoolyr.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= grdvschoolyr.Rows.Count Then Exit Sub

        Dim selectedrow = grdvschoolyr.Rows(e.RowIndex)

        ' Safely retrieve the values
        Dim schoolyrID As Integer = If(IsDBNull(selectedrow.Cells("ID").Value), 0, Convert.ToInt32(selectedrow.Cells("ID").Value))

        ' Use TryParse to avoid exceptions and safely assign Date values
        Dim startyr As Date
        Dim endyr As Date
        Date.TryParse(Convert.ToString(selectedrow.Cells("startyr").Value), startyr)
        Date.TryParse(Convert.ToString(selectedrow.Cells("endyr").Value), endyr)

        Dim status As String = If(IsDBNull(selectedrow.Cells("Status").Value), String.Empty, selectedrow.Cells("Status").Value.ToString())

        If schoolyrID > 0 Then
            Using dialog As New schoolyear
                dialog.Guna2CheckBox1.Checked = (status = "Active")

                dialog.startpickeryr.Value = startyr
                dialog.endpickeryr.Value = endyr

                dialog.yrID = schoolyrID
                dialog.btnSave.Visible = False
                dialog.btnUpdate.Visible = True
                dialog.ShowDialog()
            End Using
        End If
    End Sub

#End Region

#Region "All About Academics"
    Private Sub gridviewacademic_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles gridviewacademic.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= gridviewacademic.Rows.Count Then Exit Sub
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub

        Dim selectedRow = gridviewacademic.Rows(e.RowIndex)
        Dim academicID As Integer = If(IsDBNull(selectedRow.Cells("ID").Value), 0, CInt(selectedRow.Cells("ID").Value))
        Dim academic As String = If(IsDBNull(selectedRow.Cells("Academic").Value), String.Empty, selectedRow.Cells("Academic").Value.ToString())

        If academicID > 0 Then
            Using form As New academicform
                form.txtacademic.Text = academic
                form.btnSave.Visible = False
                form.btnUpdate.Visible = True
                form.btnDelete.Visible = True
                form.ID = academicID
                form.ShowDialog()
            End Using
        End If
    End Sub
#End Region

#Region "All About Grade Level"
    Private Sub grdviewlvl_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grdviewlvl.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= grdviewlvl.Rows.Count Then Exit Sub

        Dim selectedrow = grdviewlvl.Rows(e.RowIndex)
        Dim academicID As Integer = If(IsDBNull(selectedrow.Cells("Academic ID").Value), 0, CInt(selectedrow.Cells("Academic ID").Value))
        Dim gradelevel As String = If(IsDBNull(selectedrow.Cells("Grade").Value), String.Empty, selectedrow.Cells("Grade").Value.ToString())
        Dim gradelevelID As Integer = If(IsDBNull(selectedrow.Cells("Level ID").Value), 0, CInt(selectedrow.Cells("Level ID").Value))
        Dim meridian As String = If(IsDBNull(selectedrow.Cells("meridian").Value), String.Empty, selectedrow.Cells("meridian").Value.ToString())



        If academicID > 0 Then
            Using gradelvlform As New gradelvlform
                If meridian = "AM" Then
                    gradelvlform.CheckAM.Checked = True
                ElseIf meridian = "PM" Then
                    gradelvlform.CheckPM.Checked = True
                End If
                gradelvlform.btnSave.Visible = False
                gradelvlform.btnDelete.Visible = True
                gradelvlform.btnUpdate.Visible = True

                gradelvlform.cmbacademic.SelectedValue = academicID

                gradelvlform.LoadData(academicID, gradelevel, gradelevelID)

                gradelvlform.ShowDialog()
            End Using
        End If
    End Sub

#End Region

#Region "All About Teachers"
    Private Sub dgvTeachers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTeachers.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvTeachers.Rows.Count Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub

        Dim selectedRow = dgvTeachers.Rows(e.RowIndex)
        Dim ID As Integer = If(IsDBNull(selectedRow.Cells("ID").Value), 0, CInt(selectedRow.Cells("ID").Value))
        Dim firstname As String = If(IsDBNull(selectedRow.Cells("firstname").Value), String.Empty, selectedRow.Cells("firstname").Value.ToString())
        Dim middlename As String = If(IsDBNull(selectedRow.Cells("middlename").Value), String.Empty, selectedRow.Cells("middlename").Value.ToString())
        Dim lastname As String = If(IsDBNull(selectedRow.Cells("lastname").Value), String.Empty, selectedRow.Cells("lastname").Value.ToString())
        Dim address As String = If(IsDBNull(selectedRow.Cells("Address").Value), String.Empty, selectedRow.Cells("Address").Value.ToString())
        Dim Contact As String = If(IsDBNull(selectedRow.Cells("Contact Number").Value), String.Empty, selectedRow.Cells("Contact Number").Value.ToString())
        Dim teacherID As String = If(IsDBNull(selectedRow.Cells("Employee ID").Value), String.Empty, selectedRow.Cells("Employee ID").Value.ToString())
        Dim Gender As String = If(IsDBNull(selectedRow.Cells("Gender").Value), String.Empty, selectedRow.Cells("Gender").Value.ToString())
        Dim Position As String = If(IsDBNull(selectedRow.Cells("Position").Value), String.Empty, selectedRow.Cells("Position").Value.ToString())
        Dim suffix As String = If(IsDBNull(selectedRow.Cells("suffix").Value), String.Empty, selectedRow.Cells("suffix").Value.ToString())

        If ID > 0 Then
            Using form As New teacherform
                form.btnDelete.Visible = True
                form.btnUpdate.Visible = True
                form.btnSave.Visible = False

                If Gender = "Male" Then
                    form.male.Checked = True
                ElseIf Gender = "Female" Then
                    form.female.Checked = True
                End If

                form.cmbsuffixes.Text = suffix

                form.LoadData(ID, firstname, middlename, lastname, address, Contact, teacherID)

                form.cmbposition.Items.Clear()
                form.cmbposition.Items.Add("Staff")
                form.cmbposition.Items.Add("Teacher")

                If Position = "Admin" Then
                    form.cmbposition.Items.Add("Admin")
                    form.cmbposition.SelectedItem = "Admin"
                    form.cmbposition.Enabled = False
                ElseIf Position = "Teacher" Then
                    form.cmbposition.Items.Add("Teacher")
                    form.cmbposition.SelectedItem = "Teacher"
                    form.cmbposition.Enabled = False
                ElseIf Position = "Staff" Then
                    form.cmbposition.Items.Add("Staff")
                    form.cmbposition.SelectedItem = "Staff"
                    form.cmbposition.Enabled = False
                Else
                    form.cmbposition.SelectedItem = Position
                    form.cmbposition.Enabled = True
                End If

                form.CheckAdmin()
                form.ShowDialog()
            End Using

        End If
    End Sub


#End Region

#Region "All About Sections"
    Private Sub gdvsection_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles gdvsection.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= gdvsection.Rows.Count Then Exit Sub
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub

        Dim selectedRow = gdvsection.Rows(e.RowIndex)

        Dim sectionID As Integer = If(IsDBNull(selectedRow.Cells("sectionID").Value), 0, CInt(selectedRow.Cells("sectionID").Value))
        Dim Section As String = If(IsDBNull(selectedRow.Cells("Section").Value), String.Empty, selectedRow.Cells("Section").Value.ToString())

        Dim lvlID As Integer = If(IsDBNull(selectedRow.Cells("gradelvlID").Value), 0, CInt(selectedRow.Cells("gradelvlID").Value))

        Dim teacherID As Integer = If(IsDBNull(selectedRow.Cells("ID").Value), 0, CInt(selectedRow.Cells("ID").Value))

        Dim capacity As String = If(IsDBNull(selectedRow.Cells("Student Capacity").Value), String.Empty, selectedRow.Cells("Student Capacity").Value.ToString())


        If sectionID > 0 Then
            sectionform.btnSave.Visible = False
            sectionform.btnDelete.Visible = True
            sectionform.btnUpdate.Visible = True
            sectionform.txtcapacity.Text = capacity
            sectionform.txtsection.Text = Section
            sectionform.Show()
            sectionform.ID = sectionID
            sectionform.cmbgradelevel.SelectedValue = lvlID
            sectionform.cmbteacher.SelectedValue = teacherID
        End If
    End Sub
#End Region

#Region "All About Subjects"
    Private Sub dgvsubjects_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvsubjects.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvsubjects.Rows.Count Then Exit Sub
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub
        Dim selectedRow = dgvsubjects.Rows(e.RowIndex)

        Dim academicID As Integer = If(IsDBNull(selectedRow.Cells("academicID").Value), 0, CInt(selectedRow.Cells("academicID").Value))
        Dim gradelvlID As Integer = If(IsDBNull(selectedRow.Cells("gradelvlID").Value), 0, CInt(selectedRow.Cells("gradelvlID").Value))

        Dim subjectID As Integer = If(IsDBNull(selectedRow.Cells("subjectID").Value), 0, CInt(selectedRow.Cells("subjectID").Value))
        Dim Subject As String = If(IsDBNull(selectedRow.Cells("Subjects").Value), String.Empty, selectedRow.Cells("Subjects").Value.ToString())

        If subjectID > 0 Then

            subjectform.txtsubject.Text = Subject
                subjectform.ID = subjectID
                subjectform.btnDelete.Visible = True
                subjectform.btnUpdate.Visible = True
                subjectform.btnSave.Visible = False
            subjectform.Show()
            subjectform.LoadData(academicID, Subject, gradelvlID)

        End If

    End Sub
#End Region

#Region "Quarter Cell Click"
    Private Sub dgvquarter_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvquarter.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvquarter.Rows.Count Then Exit Sub
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub
        Dim selectedRow = dgvquarter.Rows(e.RowIndex)
        Dim quartersID As Integer = If(IsDBNull(selectedRow.Cells("quarterID").Value), 0, CInt(selectedRow.Cells("quarterID").Value))

        If quartersID > 0 Then
            Dim Quarter As String = If(IsDBNull(selectedRow.Cells("Quarter").Value), String.Empty, selectedRow.Cells("Quarter").Value.ToString())
            Dim Status As String = If(IsDBNull(selectedRow.Cells("Status").Value), String.Empty, selectedRow.Cells("Status").Value.ToString())
            Using form As New quarterform
                If Quarter = "1st Quarter" Then
                    form.QuarterChecked1.Checked = True
                ElseIf Quarter = "2nd Quarter" Then
                    form.QuarterChecked2.Checked = True
                ElseIf Quarter = "3rd Quarter" Then
                    form.QuarterChecked3.Checked = True
                ElseIf Quarter = "4th Quarter" Then
                    form.QuarterChecked4.Checked = True
                End If

                If Status = "Active" Then
                    form.checkboxisActive.Checked = True
                Else
                    form.checkboxisActive.Checked = False
                End If
                form.btnSave.Visible = False
                form.btnUpdate.Visible = True
                form.quarterID = quartersID
                form.ShowDialog()
            End Using

        End If


    End Sub
#End Region

#Region "Elementary Schedule Cell Click"
    Private Sub grdschedule_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grdschedule.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= grdschedule.Rows.Count Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub

        Dim selectedRow = grdschedule.Rows(e.RowIndex)
        Dim columnname As String = grdschedule.Columns(e.ColumnIndex).Name
        Dim sectionID As Integer = If(IsDBNull(selectedRow.Cells("sectionID").Value), 0, CInt(selectedRow.Cells("sectionID").Value))
        Dim levelID As Integer = If(IsDBNull(selectedRow.Cells("gradelvlID").Value), 0, CInt(selectedRow.Cells("gradelvlID").Value))
        Dim Academic As String = If(IsDBNull(selectedRow.Cells("Academic").Value), String.Empty, selectedRow.Cells("Academic").Value.ToString())
        Dim Adviser As String = If(IsDBNull(selectedRow.Cells("Class Adviser").Value), String.Empty, selectedRow.Cells("Class Adviser").Value.ToString())
        Dim Level As String = If(IsDBNull(selectedRow.Cells("Grade").Value), String.Empty, selectedRow.Cells("Grade").Value.ToString())
        Dim Section As String = If(IsDBNull(selectedRow.Cells("Section").Value), String.Empty, selectedRow.Cells("Section").Value.ToString())

        If sectionID > 0 AndAlso levelID > 0 AndAlso Academic.Trim().StartsWith("e", StringComparison.OrdinalIgnoreCase) Then
            If columnname = "View Schedule" Then
                Using ViewListOfSchedules As New ViewListOfSchedules
                    ViewListOfSchedules.lvlID = levelID
                    ViewListOfSchedules.sectID = sectionID
                    ViewListOfSchedules.btnsaveelem.Visible = True
                    ViewListOfSchedules.btnsavepreschool.Visible = False
                    ViewListOfSchedules.lbladviser.Text = Adviser
                    ViewListOfSchedules.lbllevel.Text = Level
                    ViewListOfSchedules.lblsection.Text = Section
                    ViewListOfSchedules.ViewSchedule()
                    ViewListOfSchedules.ShowDialog()
                End Using
            End If
        End If
    End Sub
#End Region

#Region "Preschool Schedule Cell Click"
    Private Sub dgvpreschool_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvpreschool.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvpreschool.Rows.Count Then Exit Sub
        If e.ColumnIndex < 0 Then Exit Sub

        Dim selectedRow = dgvpreschool.Rows(e.RowIndex)
        Dim columnname As String = dgvpreschool.Columns(e.ColumnIndex).Name
        Dim sectionID As Integer = If(IsDBNull(selectedRow.Cells("sectionID").Value), 0, CInt(selectedRow.Cells("sectionID").Value))
        Dim levelID As Integer = If(IsDBNull(selectedRow.Cells("gradelvlID").Value), 0, CInt(selectedRow.Cells("gradelvlID").Value))
        Dim Academic As String = If(IsDBNull(selectedRow.Cells("Academic").Value), String.Empty, selectedRow.Cells("Academic").Value.ToString())
        Dim Adviser As String = If(IsDBNull(selectedRow.Cells("Class Adviser").Value), String.Empty, selectedRow.Cells("Class Adviser").Value.ToString())
        Dim Level As String = If(IsDBNull(selectedRow.Cells("Grade").Value), String.Empty, selectedRow.Cells("Grade").Value.ToString())
        Dim Section As String = If(IsDBNull(selectedRow.Cells("Section").Value), String.Empty, selectedRow.Cells("Section").Value.ToString())

        If sectionID > 0 AndAlso levelID > 0 AndAlso Academic.Trim().StartsWith("p", StringComparison.OrdinalIgnoreCase) Then
            If columnname = "View Schedule" Then
                Using ViewListOfSchedules As New ViewListOfSchedules
                    ViewListOfSchedules.lvlID = levelID
                    ViewListOfSchedules.sectID = sectionID
                    ViewListOfSchedules.btnsaveelem.Visible = False
                    ViewListOfSchedules.btnsavepreschool.Visible = True
                    ViewListOfSchedules.lbladviser.Text = Adviser
                    ViewListOfSchedules.lbllevel.Text = Level
                    ViewListOfSchedules.lblsection.Text = Section
                    ViewListOfSchedules.ViewSchedule()
                    ViewListOfSchedules.ShowDialog()
                End Using
            End If
        End If
    End Sub
#End Region

#Region "Pre School Assesment"
    Private Sub dgvpressassessment_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvpressassessment.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvpressassessment.Rows.Count Then Exit Sub
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub

        Dim selectedRow = dgvpressassessment.Rows(e.RowIndex)
        Dim columnName As String = dgvpressassessment.Columns(e.ColumnIndex).Name
        Dim academicID As Integer = If(IsDBNull(selectedRow.Cells("academicID").Value), 0, CInt(selectedRow.Cells("academicID").Value))
        Dim gradelvlID As Integer = If(IsDBNull(selectedRow.Cells("gradelvlID").Value), 0, CInt(selectedRow.Cells("gradelvlID").Value))
        Dim subjectID As Integer = If(IsDBNull(selectedRow.Cells("subjectID").Value), 0, CInt(selectedRow.Cells("subjectID").Value))
        Dim Subject As String = If(IsDBNull(selectedRow.Cells("Learnings").Value), String.Empty, selectedRow.Cells("Learnings").Value.ToString())


        If columnName = "View" Then
            If subjectID > 0 Then
                Using preschoolassessementdialog As New preschoolassessementform
                    preschoolassessementdialog.subjectID = subjectID
                    preschoolassessementdialog.gradelvlID = gradelvlID
                    preschoolassessementdialog.txtcategory.Text = Subject
                    preschoolassessementdialog.txtcategory.Enabled = False
                    preschoolassessementdialog.ShowDialog()
                End Using
            End If
        End If
    End Sub
    Public Sub FilterDataGridViewSchedules()
        If cmbacademic.SelectedValue IsNot Nothing AndAlso IsNumeric(cmbacademic.SelectedValue) Then
            OpenConnection()
            Dim cmdselect As New MySqlCommand($"SELECT academic FROM tbl_academics WHERE status = 'Active' AND academicID = {cmbacademic.SelectedValue}", connection)
            Dim academicName As Object = cmdselect.ExecuteScalar()
            CloseConnection()

            If academicName IsNot Nothing AndAlso Not academicName.ToString().StartsWith("E", StringComparison.OrdinalIgnoreCase) Then
                dgvpreschool.Visible = True
                grdschedule.Visible = False
            Else
                dgvpreschool.Visible = False
                grdschedule.Visible = True
            End If
        End If
    End Sub

    Private Sub cmbacademic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbacademic.SelectedIndexChanged
        FilterDataGridViewSchedules()
    End Sub

    Private Sub cmbacademicsection_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbacademicsection.SelectedIndexChanged
        DisplayData()
    End Sub



    Private Sub cmbacademicsubject_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbacademicsubject.SelectedIndexChanged
        DisplayData()
    End Sub




#End Region
End Class