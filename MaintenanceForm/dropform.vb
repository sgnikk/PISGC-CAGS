Imports MySql.Data.MySqlClient
Public Class Dropform

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles Guna2TextBox1.TextChanged
        NotAllowed(sender)
    End Sub
    Private Sub Dropform_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2TextBox1.MaxLength = 6
        CountDropRequested()
        DroppedList()
        Dim button As New DataGridViewButtonColumn()
        button.HeaderText = "Action"
        button.Name = "Un-Dropped"
        button.Text = "Un-Dropped"
        button.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        button.Width = 150
        button.UseColumnTextForButtonValue = True
        dgvstudent.Columns.Add(button)
    End Sub

    Public Sub DroppedList()
        Dim studentQuery As String = $"
        SELECT 
            s.studentID, 
            s.lrn AS 'LRN',
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', COALESCE(CONCAT(LEFT(s.middlename, 1), '.'), ''), ' ', s.lastname, ' ', COALESCE(s.suffix, '')) AS 'Full Name',
            s.suffix AS 'Suffix',
            s.lastname AS 'Last Name',
            s.middlename AS 'Middle Name',
            s.firstname AS 'First Name',
            s.Gender, 
            s.guardian AS 'Guardian Name', 
            s.gdnContact AS 'Guardian Contact',
            s.Address,
            s.fingerprint,
            s.imageData,
            s.birthDate,
            s.Status AS 'Status',
            g.gradelvlID AS 'Level ID',
            g.grade AS 'Grade'
        FROM tbl_students s 
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID 
        WHERE s.Status = 'DROPPED'
        ORDER BY s.lastname, s.firstname;"
        Dim hidestudentColumn As String() = {"Level ID", "suffix", "studentID", "Last Name", "Middle Name", "First Name", "Gender", "Guardian Name", "gdnContact", "Address", "fingerprint", "imageData", "birthDate", "Status", "lvlID"}
        PopulateDataGridView(studentQuery, connection, dgvstudent, hidestudentColumn)
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Me.Close()
    End Sub

    Public Sub CountDropRequested()
        Dim query As String = "SELECT COUNT(DISTINCT studentID) FROM tblenrolled WHERE status = 'DROP REQUEST'"
        Dim cmd As New MySqlCommand(query, connection)
        Try
            OpenConnection()
            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            If count > 0 Then
                Label2.Text = count.ToString()
            Else
                Label2.Text = 0
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        pending_drop.Show()
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Dim searchText As String = Guna2TextBox1.Text.Trim()

        If searchText = "" Then
            MessageBox.Show("Please enter a student number.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim enrolledquery As String = "
        SELECT 
            s.studentID, 
            s.lrn AS 'LRN',
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', COALESCE(CONCAT(LEFT(s.middlename, 1), '.'), ''), ' ', s.lastname, ' ', COALESCE(s.suffix, '')) AS 'Full Name',
            s.suffix AS 'Suffix',
            s.lastname AS 'Last Name',
            s.middlename AS 'Middle Name',
            s.firstname AS 'First Name',
            s.Gender, 
            s.guardian AS 'Guardian Name', 
            s.gdnContact AS 'Guardian Contact',
            s.Address,
            s.fingerprint,
            s.imageData,
            s.birthDate,
            s.Status AS 'Status',
            g.gradelvlID AS 'Level ID',
            g.grade AS 'Grade'
        FROM tbl_students s 
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        WHERE s.Status = 'Inactive' AND s.studentNumber = @searchText
        ORDER BY s.lastname, s.firstname;"

        Dim hiddenColumns As String() = {"enrolledID", "studentID", "scheduleID", "sectionID", "schoolyrID", "lvlID"}

        Using conn As New MySqlConnection(connection.ConnectionString)
            conn.Open()
            Using cmd As New MySqlCommand(enrolledquery, conn)
                cmd.Parameters.AddWithValue("@searchText", searchText)
                Using adapter As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvstudent.DataSource = dt
                End Using
            End Using
        End Using

        For Each col As String In hiddenColumns
            If dgvstudent.Columns.Contains(col) Then
                dgvstudent.Columns(col).Visible = False
            End If
        Next
    End Sub

    Private Sub dgvstudent_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvstudent.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvstudent.Rows.Count Then Exit Sub

        Dim selectedRow As DataGridViewRow = dgvstudent.Rows(e.RowIndex)
        Dim studentID As Integer = If(IsDBNull(selectedRow.Cells("studentID").Value), 0, CInt(selectedRow.Cells("studentID").Value))
        Dim StudentNumber As String = If(IsDBNull(selectedRow.Cells("Student Number").Value), String.Empty, selectedRow.Cells("Student Number").Value.ToString())

        Dim columnName As String = dgvstudent.Columns(e.ColumnIndex).Name

        If studentID > 0 Then
            If columnName = "Un-Dropped" Then
                Dim updateQuery As String = "
            UPDATE tbl_students
            SET
                status = @status
            WHERE
                studentID = @ID"
                Dim updateParameters As MySqlParameter() = {
                        New MySqlParameter("@status", "Active"),
                        New MySqlParameter("@ID", studentID)
                    }

                Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)
                If rowsAffected > 0 Then
                    MessageBox.Show($"{StudentNumber} has been Successfully Un-Dropped")
                    DroppedList()
                End If
            End If
        End If
    End Sub
End Class