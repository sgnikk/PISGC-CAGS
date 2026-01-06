Imports MySql.Data.MySqlClient

Public Class assigningsection
    Public schoolyrID As Integer = GetActiveSchoolYear()

    Private Sub assigningsection_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Guna2HtmlLabel1.Text = "Academic Level :"
        Guna2HtmlLabel2.Text = "Grade Level :"

        Dim queryAcademic As String = "
            SELECT academicID, academic
            FROM tbl_academics
            WHERE status = 'Active' 
            ORDER BY academic ASC
        "
        BindComboBox(cmbacademic, queryAcademic, "academic", "academicID")


        DisplaySection()
        Dim studentenrollbutton As New DataGridViewButtonColumn()
        studentenrollbutton.HeaderText = "Assign Student"
        studentenrollbutton.Name = "Assign"
        studentenrollbutton.Text = "Assign"
        studentenrollbutton.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        studentenrollbutton.Width = 150
        studentenrollbutton.UseColumnTextForButtonValue = True
        dgvassignsection.Columns.Add(studentenrollbutton)

        Dim viewenrollstudent As New DataGridViewButtonColumn()
        viewenrollstudent.HeaderText = "Finalize student"
        viewenrollstudent.Name = "View Students"
        viewenrollstudent.Text = "View Students"
        viewenrollstudent.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        viewenrollstudent.Width = 150
        viewenrollstudent.UseColumnTextForButtonValue = True
        dgvassignsection.Columns.Add(viewenrollstudent)
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Me.Close()
    End Sub

    Public Sub DisplaySection()
        If cmbgradelvl.SelectedValue Is Nothing OrElse
       TypeOf cmbgradelvl.SelectedValue Is System.Data.DataRowView Then
            Return
        End If


        Dim academicID As Integer = CInt(cmbacademic.SelectedValue)
        Dim lvlID As Integer = CInt(cmbgradelvl.SelectedValue)

        Dim SectionsQuery As String = $"
        SELECT 
            s.sectionID,
            s.Section,
            a.academic AS 'Academic',
            g.Grade,
            g.gradelvlID,
            t.ID,
            COALESCE(
                CASE 
                    WHEN t.Gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', COALESCE(t.middlename, ''), ' ', t.lastname)
                    WHEN t.Gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', COALESCE(t.middlename, ''), ' ', t.lastname)
                    ELSE CONCAT(t.firstname, ' ', COALESCE(t.middlename, ''), ' ', t.lastname)
                END, 'NONE'
            ) AS 'Class Adviser',
            s.capacity AS 'Student Capacity',
            (SELECT COUNT(DISTINCT e.studentID) 
             FROM tblenrolled e 
             WHERE e.sectionID = s.sectionID
             AND e.schoolyrID = {schoolyrID} 
             AND e.status = 'Assigned') AS 'Assigned Count'
        FROM tbl_sections s 
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        LEFT JOIN tbl_employee t ON s.ID = t.ID
        WHERE s.status = 'Active' 
        AND g.gradelvlID = {lvlID} 
        ORDER BY 
            CAST(SUBSTRING_INDEX(g.grade, ' ', -1) AS UNSIGNED) ASC;"

        Dim hideSectionsColumns As String() = {"sectionID", "gradelvlID", "ID"}

        PopulateDataGridView(SectionsQuery, connection, dgvassignsection, hideSectionsColumns)

        Dim acadName As String = GetAcademicName(academicID)
        If dgvassignsection.Columns.Contains("Grade") Then
            If acadName.ToLower.StartsWith("e") Then
                dgvassignsection.Columns("Grade").HeaderText = "Grade"
            ElseIf acadName.ToLower.StartsWith("p") Then
                dgvassignsection.Columns("Grade").HeaderText = "Kinder"
            Else
                dgvassignsection.Columns("Grade").HeaderText = "Level"
            End If
        End If
    End Sub


    Private Sub cmbgradelvl_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbgradelvl.SelectedIndexChanged
        DisplaySection()
    End Sub

    Private Sub dgvassignsection_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvassignsection.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvassignsection.Rows.Count Then Exit Sub
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub

        Dim selectedrow = dgvassignsection.Rows(e.RowIndex)
        Dim columnName As String = dgvassignsection.Columns(e.ColumnIndex).Name
        Dim sectionID As Integer = If(IsDBNull(selectedrow.Cells("sectionID").Value), 0, CInt(selectedrow.Cells("sectionID").Value))
        Dim section As String = If(IsDBNull(selectedrow.Cells("Section").Value), String.Empty, selectedrow.Cells("Section").Value.ToString())
        Dim Grade As String = If(IsDBNull(selectedrow.Cells("Grade").Value), String.Empty, selectedrow.Cells("Grade").Value.ToString())
        Dim lvlID As Integer = If(IsDBNull(selectedrow.Cells("gradelvlID").Value), 0, CInt(selectedrow.Cells("gradelvlID").Value))

        If columnName = "Assign" Then
            If sectionID > 0 Then
                assignstudentcheckbox.Label5.Text = section
                assignstudentcheckbox.Label3.Text = Grade
                assignstudentcheckbox.levelID = lvlID
                assignstudentcheckbox.sectID = sectionID
                assignstudentcheckbox.Show()
            End If
        End If

        If columnName = "View Students" Then
            finalizedenrollstudent.Label3.Text = Grade
            finalizedenrollstudent.Label5.Text = section
            finalizedenrollstudent.sectID = sectionID
            finalizedenrollstudent.levelID = lvlID
            finalizedenrollstudent.Show()
        End If
    End Sub

    Private Sub cmbacademic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbacademic.SelectedIndexChanged
        Dim querygrade As String = $"
            SELECT gradelvlID, grade 
            FROM tbl_gradelvl 
            WHERE status = 'Active' AND academicID = {cmbacademic.SelectedValue}
            ORDER BY grade ASC
        "
        BindComboBox(cmbgradelvl, querygrade, "grade", "gradelvlID")
        DisplaySection()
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

End Class
