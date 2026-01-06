Imports MySql.Data.MySqlClient
Public Class quarterform
    Public quarterID As Integer

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub
    Private Sub ReloadData()
        For Each ctrl As Control In Form1.MainPanel.Controls
            If TypeOf ctrl Is maintenancepanel Then
                Dim panel As maintenancepanel = CType(ctrl, maintenancepanel)
                panel.DisplayData()
                Exit For
            End If
        Next
        QuarterChecked1.Checked = False
        QuarterChecked2.Checked = False
        QuarterChecked3.Checked = False
        QuarterChecked4.Checked = False
        checkboxisActive.Checked = False
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            OpenConnection()

            Dim checkQuarterQuery As String = "SELECT COUNT(*) FROM tbl_quarter"
            Using checkCmd As New MySqlCommand(checkQuarterQuery, connection)
                If Convert.ToInt32(checkCmd.ExecuteScalar()) >= 4 Then
                    MessageBox.Show("Only 4 Quarters are allowed to insert, You cannot add another.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
            End Using

            Dim selectedQuarter As String = ""
            Dim selectedCount As Integer = 0

            If QuarterChecked1.Checked Then
                selectedQuarter = "1st Quarter"
                selectedCount += 1
            End If
            If QuarterChecked2.Checked Then
                selectedQuarter = "2nd Quarter"
                selectedCount += 1
            End If
            If QuarterChecked3.Checked Then
                selectedQuarter = "3rd Quarter"
                selectedCount += 1
            End If
            If QuarterChecked4.Checked Then
                selectedQuarter = "4th Quarter"
                selectedCount += 1
            End If

            If selectedCount = 0 Then
                MessageBox.Show("Please select a quarter before saving.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            ElseIf selectedCount > 1 Then
                MessageBox.Show("Only one quarter can be saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim checkDuplicateQuery As String = "SELECT COUNT(*) FROM tbl_quarter WHERE quarter = @quarter"
            Using checkDuplicateCmd As New MySqlCommand(checkDuplicateQuery, connection)
                checkDuplicateCmd.Parameters.AddWithValue("@quarter", selectedQuarter)
                If Convert.ToInt32(checkDuplicateCmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show("This quarter already exists. Please choose another.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
            End Using

            Dim isQuarterActive As String = If(checkboxisActive.Checked, "Active", "Inactive")
            If isQuarterActive = "Active" Then
                Dim deactivateQuery As String = "UPDATE tbl_quarter SET status = 'Inactive' WHERE status = 'Active'"
                Using deactivateCmd As New MySqlCommand(deactivateQuery, connection)
                    deactivateCmd.ExecuteNonQuery()
                End Using
            End If

            Dim insertQuery As String = "INSERT INTO tbl_quarter (quarter, status) VALUES (@quarter, @status)"
            Using insertCmd As New MySqlCommand(insertQuery, connection)
                insertCmd.Parameters.AddWithValue("@quarter", selectedQuarter)
                insertCmd.Parameters.AddWithValue("@status", isQuarterActive)
                insertCmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("Quarter has been successfully saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadData()

        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub


    Private Sub btnDeactivate_Click(sender As Object, e As EventArgs)
        Dim activeQuarterCount As Integer = IsThereAnActiveQuarter()

        Dim isQuarterActive As String = If(checkboxisActive.Checked, "Active", "Inactive")

        If isQuarterActive = "Inactive" AndAlso activeQuarterCount = 1 Then
            MessageBox.Show("At least one quarter must remain active.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        If isQuarterActive = "Active" Then
            Dim deactivateQuery As String = "UPDATE tbl_quarter SET status = 'Inactive' WHERE status = 'Active' AND quarterID <> @ID"
            Using deactivateCmd As New MySqlCommand(deactivateQuery, connection)
                deactivateCmd.Parameters.AddWithValue("@ID", quarterID)
                deactivateCmd.ExecuteNonQuery()
            End Using
        End If

        If quarterID = 0 Then
            MessageBox.Show("No quarter selected for deactivation.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim updateQuery As String = "UPDATE tbl_quarter SET status = @status WHERE quarterID = @ID AND status <> @status"
        Dim updateParameters As MySqlParameter() = {
            New MySqlParameter("@ID", quarterID),
            New MySqlParameter("@status", "Inactive")
        }

        Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

        If rowsAffected > 0 Then
            MessageBox.Show("Quarter has been deactivated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadData()
            quarterID = 0
            Me.Close()
        Else
            MessageBox.Show("This quarter is already deactivated or does not exist.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If quarterID = 0 Then
                MessageBox.Show("No quarter selected for updating.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim selectedQuarter As String = ""
            Dim selectedCount As Integer = 0

            If QuarterChecked1.Checked Then
                selectedQuarter = "1st Quarter"
                selectedCount += 1
            End If
            If QuarterChecked2.Checked Then
                selectedQuarter = "2nd Quarter"
                selectedCount += 1
            End If
            If QuarterChecked3.Checked Then
                selectedQuarter = "3rd Quarter"
                selectedCount += 1
            End If
            If QuarterChecked4.Checked Then
                selectedQuarter = "4th Quarter"
                selectedCount += 1
            End If

            ' Validate selection
            If selectedCount = 0 Then
                MessageBox.Show("Please select a quarter before updating.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            ElseIf selectedCount > 1 Then
                MessageBox.Show("Only one quarter can be selected at a time.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If connection.State = ConnectionState.Closed Then OpenConnection()

            Dim checkDuplicateQuery As String = "SELECT COUNT(*) FROM tbl_quarter WHERE quarter = @quarter AND quarterID <> @ID"
            Using checkDuplicateCmd As New MySqlCommand(checkDuplicateQuery, connection)
                checkDuplicateCmd.Parameters.AddWithValue("@quarter", selectedQuarter)
                checkDuplicateCmd.Parameters.AddWithValue("@ID", quarterID)

                If Convert.ToInt32(checkDuplicateCmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show("This quarter already exists. Please choose another.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
            End Using

            Dim activeQuarterCount As Integer = IsThereAnActiveQuarter()

            Dim isQuarterActive As String = If(checkboxisActive.Checked, "Active", "Inactive")

            If isQuarterActive = "Inactive" AndAlso activeQuarterCount = 1 Then
                MessageBox.Show("At least one quarter must remain active.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If isQuarterActive = "Active" Then
                Dim deactivateQuery As String = "UPDATE tbl_quarter SET status = 'Inactive' WHERE status = 'Active' AND quarterID <> @ID"
                Using deactivateCmd As New MySqlCommand(deactivateQuery, connection)
                    deactivateCmd.Parameters.AddWithValue("@ID", quarterID)
                    deactivateCmd.ExecuteNonQuery()
                End Using
            End If

            Dim updateQuery As String = "UPDATE tbl_quarter SET status = @status WHERE quarterID = @ID"
            Using updateCmd As New MySqlCommand(updateQuery, connection)
                updateCmd.Parameters.AddWithValue("@status", isQuarterActive)
                updateCmd.Parameters.AddWithValue("@ID", quarterID)

                Dim rowsAffected As Integer = updateCmd.ExecuteNonQuery()
                If rowsAffected > 0 Then
                    MessageBox.Show("Quarter has been updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ReloadData()
                    Me.Close()
                    quarterID = 0
                Else
                    MessageBox.Show("No changes were made or an error occurred.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Sub quarterform_Load(sender As Object, e As EventArgs) Handles Me.Load
    End Sub

    Public Function IsThereAnActiveQuarter() As Integer
        Try
            If connection.State = ConnectionState.Closed Then OpenConnection()

            Dim cmdcheck As New MySqlCommand("SELECT COUNT(*) FROM tbl_quarter WHERE status = 'Active'", connection)
            Dim count As Integer = Convert.ToInt32(cmdcheck.ExecuteScalar())

            Return count
        Catch ex As Exception
            MessageBox.Show("Error checking active quarter: " & ex.Message)
            Return 0
        End Try
    End Function

End Class