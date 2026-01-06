Imports MySql.Data.MySqlClient
Public Class finalizedenrollstudent
    Public sectID As Integer
    Public levelID As Integer
    Private contextMenuStudent As ContextMenuStrip
    Private Sub finalizedenrollstudent_Load(sender As Object, e As EventArgs) Handles Me.Load
        StudentList()

        contextMenuStudent = New ContextMenuStrip()
        Dim RemoveStudentMenuItem As New ToolStripMenuItem("Remove Student")
        contextMenuStudent.Items.AddRange(New ToolStripItem() {RemoveStudentMenuItem})

        dgvassignsection.ContextMenuStrip = contextMenuStudent

        AddHandler RemoveStudentMenuItem.Click, AddressOf RemoveStudent
    End Sub

    Private Sub RemoveStudent(sender As Object, e As EventArgs)
        If dgvassignsection.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = dgvassignsection.SelectedRows(0)
            Dim studentID As Integer = CInt(selectedRow.Cells("studentID").Value)
            Dim studentNumber As String = If(IsDBNull(selectedRow.Cells("Student Number").Value), String.Empty, selectedRow.Cells("Student Number").Value.ToString())

            If studentID > 0 Then
                If isRemoveable(studentID) Then
                    Dim confirmResult As DialogResult = MessageBox.Show($"Are you sure you want to remove Student Number '{studentNumber}' from {Label5.Text}?", "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    If confirmResult = DialogResult.Yes Then
                        Dim parameters As MySqlParameter() = {
                        New MySqlParameter("@studentID", studentID)
                    }

                        If ExecuteDeleteQuery("tblenrolled", "studentID = @studentID", parameters) Then
                            StudentList()
                            ReloadData()
                            MessageBox.Show($"Student Number '{studentNumber}' has been successfully removed from {Label5.Text}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    End If
                Else
                    MessageBox.Show($"Student Number '{studentNumber}' cannot be removed because they are currently enrolled.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End If
        Else
            MessageBox.Show("Please select a student first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub



    Public Sub StudentList()
        Dim studentQuery As String = $"
        SELECT 
            s.studentID, 
            s.lrn AS 'LRN',
            s.studentNumber AS 'Student Number',
            CONCAT(s.lastname, ', ', s.firstname, ' ', s.middlename, '.') AS 'Full Name',
            s.lastname AS 'Last Name', 
            s.middlename AS 'Middle Name', 
            s.firstname,
            s.Gender, 
            s.guardian AS 'Guardian Name', 
            s.gdnContact,
            s.Address,
            s.fingerprint,
            s.imageData,
            s.birthDate,
            s.Status As 'Stats',
            g.gradelvlID AS 'lvlID',
            g.grade AS 'Grade',
            e.Status
        FROM tblenrolled e
        LEFT JOIN tbl_students s ON e.studentID = s.studentID
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_sections sec ON e.sectionID = sec.sectionID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        WHERE s.Status = 'Active' 
          AND g.gradelvlID = {levelID}
          AND sec.sectionID = {sectID}
          AND sy.schoolyrID = {GetActiveSchoolYear()}
        GROUP BY s.studentID, g.gradelvlID;"
        Dim hidestudentColumn As String() = {"LRN", "isRegistered", "studentID", "Last Name", "Middle Name", "firstname", "Gender", "Guardian Name", "gdnContact", "Address", "fingerprint", "imageData", "birthDate", "Stats", "lvlID"}

        PopulateDataGridView(studentQuery, connection, dgvassignsection, hidestudentColumn)
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        RegisteredStudent.DisplayStudent()
        assigningsection.DisplaySection()
        ReloadData()
        StudentList()
        Me.Close()
    End Sub
    Private Sub ReloadData()
        For Each ctrl As Control In Form1.MainPanel.Controls
            If TypeOf ctrl Is RegisteredStudent Then
                Dim panel As RegisteredStudent = CType(ctrl, RegisteredStudent)
                panel.DisplayStudent()
                Exit For
            End If
        Next
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim newSchoolYearID As Integer = GetActiveSchoolYear()

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to save all of this students in this section?",
                                                 "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            ' Declare the transaction variable before the Try block
            Dim transaction As MySqlTransaction = Nothing

            Try
                ' Use a Using block to ensure the connection is opened and disposed correctly
                Using connection As New MySqlConnection(connectionstring) ' Replace with your actual connection string
                    connection.Open() ' Open the connection

                    ' Begin the transaction
                    transaction = connection.BeginTransaction()

                    For Each row As DataGridViewRow In dgvassignsection.Rows
                        If Not row.IsNewRow Then
                            Dim studentID As Integer = Convert.ToInt32(row.Cells("studentID").Value)
                            Using cmd As New MySqlCommand("UPDATE tblenrolled SET status = @status WHERE studentID = @studentID", connection, transaction)
                                cmd.Parameters.AddWithValue("@studentID", studentID)
                                cmd.Parameters.AddWithValue("@status", "Assigned")

                                Dim affectedRows As Integer = cmd.ExecuteNonQuery()

                                If affectedRows > 0 Then
                                    RegisteredStudent.DisplayStudent()
                                    assigningsection.DisplaySection()
                                    ReloadData()
                                    StudentList()
                                Else
                                    MessageBox.Show("No rows were updated for studentID: " & studentID, "No Updates", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                End If
                            End Using
                        End If
                    Next

                    transaction.Commit()
                    MessageBox.Show("All of the students here are successfully saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                End Using

            Catch ex As Exception
                ' If an error occurs, we rollback the transaction
                If transaction IsNot Nothing Then
                    transaction.Rollback()
                End If
                MessageBox.Show("Error updating school year: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub



    Public Function isRemoveable(studentID As Integer) As Boolean
        Dim syID As Integer = GetActiveSchoolYear()
        Try
            OpenConnection()


            Using cmd As New MySqlCommand("SELECT COUNT(*) FROM tblenrolled WHERE studentID = @studentID AND status = 'Assigned' AND schoolyrID = @syID", connection)
                cmd.Parameters.AddWithValue("@studentID", studentID)
                cmd.Parameters.AddWithValue("@syID", syID)

                Dim result = cmd.ExecuteScalar()

                If result IsNot DBNull.Value Then
                    Dim count As Integer = Convert.ToInt32(result)
                    Return count = 0
                Else
                    'MessageBox.Show("Result was DBNull or empty.")
                    Return False
                End If
            End Using

        Catch ex As Exception
            'MessageBox.Show("Error checking student removability: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            CloseConnection()
        End Try
    End Function

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        StudentList()
    End Sub
End Class