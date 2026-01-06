Imports MySql.Data.MySqlClient
Public Class stdattendancepanel
    Private Sub stdattendancepanel_Load(sender As Object, e As EventArgs) Handles Me.Load
        populate()

        Dim button As New DataGridViewButtonColumn()
        button.HeaderText = "Action"
        button.Name = "View Students"
        button.Text = "View Students"
        button.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        button.Width = 150
        button.UseColumnTextForButtonValue = True
        dgvsections.Columns.Add(button)

        Dim queryacademic As String = "
        SELECT academicID, academic FROM tbl_academics WHERE status = 'Active' ORDER BY academic ASC;"
        BindComboBox(cmboxacademic, queryacademic, "academic", "academicID")
    End Sub

    Public Sub populate()
        Dim academicID As Integer = CInt(cmboxacademic.SelectedValue)
        Dim sectionquery As String = $"
            SELECT 
            a.academic AS 'Academic',
            g.grade AS 'Grade Level',
            s.sectionID,
            s.Section,
            g.gradelvlID
            FROM tbl_sections s
            JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
            LEFT JOIN tbl_academics a ON g.academicID = a.academicID
            WHERE s.status = 'Active' AND a.academicID = {academicID}
            ORDER BY g.grade"
        Dim hidecolumns As String() = {"sectionID", "gradelvlID"}
        PopulateDataGridView(sectionquery, connection, dgvsections, hidecolumns)

        Dim acadName As String = GetAcademicName(academicID)
        If dgvsections.Columns.Contains("Grade Level") Then
            If acadName.ToLower.StartsWith("e") Then
                dgvsections.Columns("Grade Level").HeaderText = "Grade"
            ElseIf acadName.ToLower.StartsWith("p") Then
                dgvsections.Columns("Grade Level").HeaderText = "Kinder"
            Else
                dgvsections.Columns("Grade Level").HeaderText = "Level"
            End If
        End If
    End Sub

    Private Sub dgvsections_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvsections.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvsections.Rows.Count Then Exit Sub
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub
        Dim selectedRow = dgvsections.Rows(e.RowIndex)
        Dim columnName As String = dgvsections.Columns(e.ColumnIndex).Name

        Dim sectionID As Integer = If(IsDBNull(selectedRow.Cells("sectionID").Value), 0, CInt(selectedRow.Cells("sectionID").Value))
        Dim Section As String = If(IsDBNull(selectedRow.Cells("Section").Value), String.Empty, selectedRow.Cells("Section").Value.ToString())
        Dim Level As String = If(IsDBNull(selectedRow.Cells("Grade Level").Value), String.Empty, selectedRow.Cells("Grade Level").Value.ToString())

        If sectionID > 0 Then
            If columnName = "View Students" Then
                Dim gradelvlID As Integer = If(IsDBNull(selectedRow.Cells("gradelvlID").Value), 0, CInt(selectedRow.Cells("gradelvlID").Value))
                adminattendanceview.Label2.Text = Level
                adminattendanceview.Label3.Text = Section
                adminattendanceview.lvlID = gradelvlID
                adminattendanceview.sectionID = sectionID
                adminattendanceview.Show()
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
        populate()
    End Sub
End Class