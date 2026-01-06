Imports MySql.Data.MySqlClient
Public Class pending_drop
    Private contextMenu As ContextMenuStrip
    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Me.Close()
    End Sub
    Private Sub pending_drop_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        contextMenu = New ContextMenuStrip()
        Dim dropItem As New ToolStripMenuItem("Remove From Drop Requested")
        contextMenu.Items.AddRange(New ToolStripItem() {dropItem})
        dgvstudent.ContextMenuStrip = contextMenu
        AddHandler dropItem.Click, AddressOf Remove

        DropRequestedList()
    End Sub

    Private Sub dgvstudent_MouseDown(sender As Object, e As MouseEventArgs) Handles dgvstudent.MouseDown
        If e.Button = MouseButtons.Right Then
            Dim hit As DataGridView.HitTestInfo = dgvstudent.HitTest(e.X, e.Y)
            If hit.RowIndex >= 0 Then
                dgvstudent.ClearSelection()
                dgvstudent.Rows(hit.RowIndex).Selected = True
                contextMenu.Show(dgvstudent, e.Location)
            End If
        End If
    End Sub

    Private Sub Remove(sender As Object, e As EventArgs)
        If dgvstudent.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = dgvstudent.SelectedRows(0)
            Dim studentID As Integer = CInt(selectedRow.Cells("studentID").Value)

            If MessageBox.Show("Are you sure you want to remove this student to the requested drop?",
                           "Confirm Drop Request",
                           MessageBoxButtons.YesNo,
                           MessageBoxIcon.Warning) = DialogResult.Yes Then

                Dim query As String = "
                UPDATE tblenrolled SET status = 'Assigned' WHERE studentID = @studentID AND status = 'DROP REQUEST';"

                Using cmd As New MySqlCommand(query, connection)
                    cmd.Parameters.AddWithValue("@studentID", studentID)
                    OpenConnection()
                    If cmd.ExecuteNonQuery() > 0 Then
                        MessageBox.Show("Successfully Remove From Drop Requested.", "Drop Request Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        DropRequestedList()
                        Dropform.CountDropRequested()
                    End If
                    CloseConnection()
                End Using
            End If
        Else
            MessageBox.Show("Please select a student first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub
    Public Sub DropRequestedList()
        Dim enrolledquery As String = $"
        SELECT 
            e.enrolledID,
            s.studentID,
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', s.middlename, ' ', s.lastname) AS 'Student Name',
            g.grade AS 'Grade',
            g.gradelvlID AS 'lvlID',
            sec.section AS 'Section',
            CONCAT(
                CASE 
                    WHEN t.gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                    WHEN t.gender = 'Female' THEN CONCAT('Mrs. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                    ELSE CONCAT(t.firstname, ' ', t.middlename, ' ', t.lastname)
                END
            ) AS 'Adviser',
            sched.scheduleID,
            sec.sectionID,
            sy.schoolyrID
        FROM tblenrolled e
        LEFT JOIN tbl_students s ON e.studentID = s.studentID
        LEFT JOIN tbl_schedules sched ON e.scheduleID = sched.scheduleID
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
        LEFT JOIN tbl_sections sec ON sched.sectionID = sec.sectionID
        LEFT JOIN tbl_employee t ON sec.ID = t.ID
        LEFT JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
        WHERE sy.schoolyrID = {GetActiveSchoolYear()} AND e.status = 'DROP REQUEST'
        GROUP BY s.studentID
        ORDER BY s.lastname ASC"
        Dim hiddenColumns As String() = {
            "enrolledID", "studentID", "scheduleID", "sectionID", "schoolyrID", "lvlID", "Adviser"
        }
        PopulateDataGridView(enrolledquery, connection, dgvstudent, hiddenColumns)
    End Sub

    Private Sub ReloadData()
        For Each ctrl As Control In Form1.MainPanel.Controls
            If TypeOf ctrl Is stdtlistpanel Then
                Dim panel As stdtlistpanel = CType(ctrl, stdtlistpanel)
                panel.DisplayEnrolledStudent()
                Exit For
            End If
        Next
    End Sub


    Private Sub btnDrop_Click(sender As Object, e As EventArgs) Handles btnDrop.Click
        Try
            Using conn As New MySqlConnection(connectionstring)
                conn.Open()
                Using transaction As MySqlTransaction = conn.BeginTransaction()
                    Try
                        Dim dropCount As Integer = 0

                        For Each row As DataGridViewRow In dgvstudent.Rows
                            If Not row.IsNewRow AndAlso row.Cells("studentID").Value IsNot Nothing Then
                                Dim studentID As Integer = Convert.ToInt32(row.Cells("studentID").Value)

                                Dim deleteQuery As String = "DELETE FROM tblenrolled WHERE studentID = @studentID AND schoolyrID = @sy"
                                Using cmd As New MySqlCommand(deleteQuery, conn, transaction)
                                    cmd.Parameters.AddWithValue("@studentID", studentID)
                                    cmd.Parameters.AddWithValue("@sy", GetActiveSchoolYear())
                                    cmd.ExecuteNonQuery()
                                End Using

                                Dim updateQuery As String = "UPDATE tbl_students SET status = 'DROPPED' WHERE studentID = @studentID"
                                Using cmd As New MySqlCommand(updateQuery, conn, transaction)
                                    cmd.Parameters.AddWithValue("@studentID", studentID)
                                    If cmd.ExecuteNonQuery() > 0 Then
                                        dropCount += 1
                                        Dropform.DroppedList()
                                    End If
                                End Using
                            End If
                        Next

                        transaction.Commit()

                        If dropCount > 0 Then
                            MessageBox.Show("Successfully Dropped all of the student.", "Drop Request Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Dropform.DroppedList()
                            ReloadData()
                        Else
                            ReloadData()
                            MessageBox.Show("No student has been Dropped.", "Drop Request", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        End If
                    Catch ex As Exception
                        transaction.Rollback()
                        MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End Try
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Database connection error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


End Class