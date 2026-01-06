Imports MySql.Data.MySqlClient
Public Class reportpanel

    Private contextMenu As ContextMenuStrip
    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles Guna2TextBox1.TextChanged
        NotAllowed(sender)
    End Sub
    Private Sub reportpanel_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2TextBox1.MaxLength = 6
        PopulateSections()
        PopulatePastRecords()
        Dim button As New DataGridViewButtonColumn()
        button.HeaderText = "Action"
        button.Name = "View Students"
        button.Text = "View Students"
        button.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        button.Width = 150
        button.UseColumnTextForButtonValue = True
        dgvmasterlist.Columns.Add(button)
        Guna2HtmlLabel6.Text = "School Year :"

        Dim query As String = "
        SELECT 
            schoolyrID, 
            CONCAT(YEAR(startyr), ' - ', YEAR(endyr)) AS schoolyear
        FROM tbl_schoolyr "
        BindComboBox(cmbsy, query, "schoolyear", "schoolyrID")

        Dim contextMenu As New ContextMenuStrip()
        Dim viewRecordsItem As New ToolStripMenuItem("View Record")

        contextMenu.Items.Add(viewRecordsItem)
        dgvpastrecords.ContextMenuStrip = contextMenu
        AddHandler viewRecordsItem.Click, AddressOf ViewStudentRecords

        Dim queryacademic As String = "
        SELECT academicID, academic FROM tbl_academics WHERE status = 'Active' ORDER BY academic ASC;"
        BindComboBox(cmboxacademic, queryacademic, "academic", "academicID")
    End Sub

    Private Sub Guna2TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Guna2TextBox1.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub Guna2TextBox1_Leave(sender As Object, e As EventArgs) Handles Guna2TextBox1.Leave
        ValidatesInputNumber(Guna2TextBox1)
    End Sub

    Private Sub ViewStudentRecords(sender As Object, e As EventArgs)
        If dgvpastrecords.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = dgvpastrecords.SelectedRows(0)
            Dim studentID As Integer = CInt(selectedRow.Cells("studentID").Value)
            Dim studentnumber As String = selectedRow.Cells("Student Number").Value.ToString()

            If cmbsy.SelectedIndex = -1 Then
                MessageBox.Show("Please select a school year first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim selectedSchoolYearID As Integer = CInt(cmbsy.SelectedValue)
            Dim syString As String = SchoolYearString(selectedSchoolYearID)
            If Not isRecordExist(studentID, selectedSchoolYearID) Then
                MessageBox.Show(selectedSchoolYearID)
                MessageBox.Show($"This Student Number '{studentnumber}' has no records for School Year '{syString}'.",
                "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Using form As New pastrecordviewer
                form.studentID = studentID
                form.SchoolYearID = selectedSchoolYearID
                form.ShowDialog()
            End Using
        Else
            MessageBox.Show("Please select a student first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Public Function SchoolYearString(sy As Integer) As String
        Dim result As String = ""

        Try
            connection.Open()
            Dim cmdselect As New MySqlCommand("
            SELECT 
                CONCAT(YEAR(startyr), ' - ', YEAR(endyr)) AS schoolyear
            FROM tbl_schoolyr
            WHERE schoolyrID = @sy", connection)

            cmdselect.Parameters.AddWithValue("@sy", sy)

            Dim reader As MySqlDataReader = cmdselect.ExecuteReader()
            If reader.Read() Then
                result = reader("schoolyear").ToString()
            End If
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            connection.Close()
        End Try

        Return result
    End Function


    Public Function isRecordExist(studentID As Integer, SchoolYearID As Integer) As Boolean
        Dim cmdcheck As New MySqlCommand("SELECT COUNT(*) FROM tbl_studentgwa WHERE studentID = @studentID AND schoolyrID = @schoolyrID", connection)

        cmdcheck.Parameters.AddWithValue("@studentID", studentID)
        cmdcheck.Parameters.AddWithValue("@schoolyrID", SchoolYearID)

        If connection.State = ConnectionState.Closed Then
            connection.Open()
        End If

        Dim count As Integer = Convert.ToInt32(cmdcheck.ExecuteScalar())

        connection.Close()

        Return count > 0
    End Function


    Public Sub PopulateSections()
        Dim academicID As Integer = CInt(cmboxacademic.SelectedValue)
        Dim sectionquery As String = $"
            SELECT 
            a.academic AS 'Academic',
            g.grade AS 'Grade Level',
            s.sectionID,
            s.Section,
            g.gradelvlID,
            CONCAT(t.firstname,' ', t.lastname) AS 'Teacher',
            t.ID
            FROM tbl_sections s
            JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
            JOIN tbl_academics a ON g.academicID = a.academicID
            JOIN tbl_employee t ON s.ID = t.ID
            WHERE s.status = 'Active' AND a.academicID = {academicID}
            ORDER BY g.grade"
        Dim hidecolumns As String() = {"sectionID", "gradelvlID", "ID"}
        PopulateDataGridView(sectionquery, connection, dgvmasterlist, hidecolumns)

        Dim acadName As String = GetAcademicName(academicID)
        If dgvmasterlist.Columns.Contains("Grade Level") Then
            If acadName.ToLower.StartsWith("e") Then
                dgvmasterlist.Columns("Grade Level").HeaderText = "Grade"
            ElseIf acadName.ToLower.StartsWith("p") Then
                dgvmasterlist.Columns("Grade Level").HeaderText = "Kinder"
            Else
                dgvmasterlist.Columns("Grade Level").HeaderText = "Level"
            End If
        End If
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

    Public Sub PopulatePastRecords()
        Dim sectionquery As String = "
        SELECT 
            s.studentID,
            s.studentNumber AS 'Student Number',
            s.lrn AS 'LRN',
            CONCAT(s.firstname, ' ', COALESCE(CONCAT(LEFT(s.middlename, 1), '.'), ''), ' ', s.lastname, ' ', COALESCE(s.suffix, '')) AS 'Full Name'
        FROM tbl_studentgwa gw
        JOIN tbl_students s ON gw.studentID = s.studentID
        ORDER BY s.studentNumber, s.lastname, s.firstname;"
        Dim hidecolumns As String() = {"studentID"}
        PopulateDataGridView(sectionquery, connection, dgvpastrecords, hidecolumns)
    End Sub


    Private Sub dgvmasterlist_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvmasterlist.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvmasterlist.Rows.Count Then Exit Sub
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub
        Dim selectedRow = dgvmasterlist.Rows(e.RowIndex)
        Dim columnName As String = dgvmasterlist.Columns(e.ColumnIndex).Name

        Dim sectionID As Integer = If(IsDBNull(selectedRow.Cells("sectionID").Value), 0, CInt(selectedRow.Cells("sectionID").Value))
        Dim teacherID As Integer = If(IsDBNull(selectedRow.Cells("ID").Value), 0, CInt(selectedRow.Cells("ID").Value))
        Dim gradelvlID As Integer = If(IsDBNull(selectedRow.Cells("gradelvlID").Value), 0, CInt(selectedRow.Cells("gradelvlID").Value))
        If sectionID > 0 Then
            If columnName = "View Students" Then
                masterlistviewer.sectionID = sectionID
                masterlistviewer.lvlID = gradelvlID
                masterlistviewer.teacherID = teacherID
                masterlistviewer.ShowDialog()
            End If
        End If
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Dim searchtext As String = Guna2TextBox1.Text
        If searchtext = "" Then
            Dim sectionquery As String = "
            SELECT 
                s.studentID,
                s.studentNumber AS 'Student Number',
                s.lrn AS 'LRN',
                CONCAT(s.firstname, ' ', COALESCE(CONCAT(LEFT(s.middlename, 1), '.'), ''), ' ', s.lastname, ' ', COALESCE(s.suffix, '')) AS 'Full Name'
            FROM tbl_students s
            ORDER BY s.lastname, s.firstname;"
            Dim hidecolumns As String() = {"studentID"}
            PopulateDataGridView(sectionquery, connection, dgvpastrecords, hidecolumns)
        Else
            Dim sectionquery As String = $"
            SELECT 
                s.studentID,
                s.studentNumber AS 'Student Number',
                s.lrn AS 'LRN',
                CONCAT(s.firstname, ' ', COALESCE(CONCAT(LEFT(s.middlename, 1), '.'), ''), ' ', s.lastname, ' ', COALESCE(s.suffix, '')) AS 'Full Name'
            FROM tbl_students s
            WHERE s.studentNumber = '{searchtext}'
            ORDER BY s.lastname, s.firstname;"
            Dim hidecolumns As String() = {"studentID"}
            PopulateDataGridView(sectionquery, connection, dgvpastrecords, hidecolumns)
        End If
    End Sub

    Private Sub cmboxacademic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmboxacademic.SelectedIndexChanged
        PopulateSections()
    End Sub
End Class