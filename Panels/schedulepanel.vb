Imports MySql.Data.MySqlClient
Public Class schedulepanel
    Private Sub schedulepanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplaySchedules()
        Dim studentenrollbutton As New DataGridViewButtonColumn()
        studentenrollbutton.HeaderText = "Action"
        studentenrollbutton.Name = "View"
        studentenrollbutton.Text = "View"
        studentenrollbutton.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        studentenrollbutton.Width = 150
        studentenrollbutton.UseColumnTextForButtonValue = True
        dgvschedulelist.Columns.Add(studentenrollbutton)
        Dim queryacademic As String = "
        SELECT academicID, academic FROM tbl_academics WHERE status = 'Active' ORDER BY academic ASC;"
        BindComboBox(cmboxacademic, queryacademic, "academic", "academicID")
    End Sub

    Public Sub DisplaySchedules()
        Dim academicID As Integer = CInt(cmboxacademic.SelectedValue)
        Try
            If connection.State = ConnectionState.Closed Then
                connection.Open()
            End If

            ' Construct the query for fetching schedules
            Dim schedquery As String = $"
        SELECT 
            s.sectionID AS 'ID',
            a.academic AS 'Academic',
            COALESCE(g.grade, 'NONE') AS 'Grade Level', 
            s.section AS 'Section',
            s.capacity AS 'Student Capacity',
            COALESCE(
                CASE 
                    WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.lastname, ' ', t.firstname)
                    WHEN t.gender = 'Female' THEN CONCAT('Ms. ', t.lastname, ' ', t.firstname)
                    ELSE CONCAT(t.lastname, ' ', t.firstname)
                END, 'NONE'
            ) AS 'Adviser',
            g.gradelvlID AS 'Level ID',
            t.ID AS 'Teacher ID'
        FROM 
            tbl_sections s 
        LEFT JOIN 
            tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN 
            tbl_academics a ON g.academicID = a.academicID
        LEFT JOIN
            tbl_employee t ON s.ID = t.ID
        WHERE s.status = 'Active' AND a.academicID = {academicID}
        ORDER BY g.grade ASC;"

            Dim hiddenColumns As String() = {
            "ID", "Student Capacity", "Level ID", "Teacher ID"
        }

            PopulateDataGridView(schedquery, connection, dgvschedulelist, hiddenColumns)

            Dim acadName As String = GetAcademicName(academicID)
            If dgvschedulelist.Columns.Contains("Grade Level") Then
                If acadName.ToLower.StartsWith("e") Then
                    dgvschedulelist.Columns("Grade Level").HeaderText = "Grade"
                ElseIf acadName.ToLower.StartsWith("p") Then
                    dgvschedulelist.Columns("Grade Level").HeaderText = "Kinder"
                Else
                    dgvschedulelist.Columns("Grade Level").HeaderText = "Level"
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Sub



    Private Sub dgvschedulelist_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvschedulelist.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvschedulelist.Rows.Count Then Exit Sub
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub

        Dim selectedrow = dgvschedulelist.Rows(e.RowIndex)
        Dim columnName As String = dgvschedulelist.Columns(e.ColumnIndex).Name
        Dim sectionID As Integer = If(IsDBNull(selectedrow.Cells("ID").Value), 0, CInt(selectedrow.Cells("ID").Value))

        If sectionID > 0 Then
            If columnName = "View" Then
                Dim Section As String = If(IsDBNull(selectedrow.Cells("Section").Value), String.Empty, selectedrow.Cells("Section").Value.ToString())

                Dim Grade As String = If(IsDBNull(selectedrow.Cells("Grade Level").Value), String.Empty, selectedrow.Cells("Grade Level").Value.ToString())
                Dim levelID As Integer = If(IsDBNull(selectedrow.Cells("Level ID").Value), 0, CInt(selectedrow.Cells("Level ID").Value))

                Dim TeacherID As Integer = If(IsDBNull(selectedrow.Cells("Teacher ID").Value), 0, CInt(selectedrow.Cells("Teacher ID").Value))
                Dim Adviser As String = If(IsDBNull(selectedrow.Cells("Adviser").Value), String.Empty, selectedrow.Cells("Adviser").Value.ToString())

                ClassScheduleViewer.TeacherID = TeacherID
                ClassScheduleViewer.SectionID = sectionID
                ClassScheduleViewer.LvlID = levelID
                ClassScheduleViewer.Show()
                ClassScheduleViewer.Guna2HtmlLabel4.Text = Adviser
                ClassScheduleViewer.Guna2HtmlLabel5.Text = Grade
                ClassScheduleViewer.Guna2HtmlLabel3.Text = Section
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


    Private Sub cmboxacademic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmboxacademic.SelectedIndexChanged
        DisplaySchedules()
    End Sub
End Class