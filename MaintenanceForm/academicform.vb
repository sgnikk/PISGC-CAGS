Imports MySql.Data.MySqlClient
Imports System.Text.RegularExpressions

Public Class academicform

    Public ID As Integer
    Private Sub academicform_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2HtmlLabel5.Text = "Academic Level :"
        txtacademic.MaxLength = 15
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub
    Private Sub txtacademic_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtacademic.KeyPress
        HandleKeyPress(sender, e)
    End Sub

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtacademic.TextChanged
        NotAllowed(sender)
    End Sub

    Private Sub txtacademic_Leave(sender As Object, e As EventArgs) Handles txtacademic.Leave
        ValidateInputLetters(txtacademic)
    End Sub


    Private Sub ReloadData()
        For Each ctrl As Control In Form1.MainPanel.Controls
            If TypeOf ctrl Is maintenancepanel Then
                Dim panel As maintenancepanel = CType(ctrl, maintenancepanel)
                panel.DisplayData()
                panel.ComboBox()
                Exit For
            End If
        Next
        txtacademic.Text = " "
    End Sub


    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If PreventUpdate() Then
            If Not IsAllowedToUpdateOrDeactivate() Then
                MessageBox.Show("Adding a new academic level is only allowed after the school year has ended.",
                            "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If

        If String.IsNullOrWhiteSpace(txtacademic.Text) Then
            MessageBox.Show("Please enter an academic name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        OpenConnection()

        Dim normalizedAcademic As String = Regex.Replace(txtacademic.Text, "\s+", "").ToLower()

        Dim ifAcademicExists As New MySqlCommand("SELECT COUNT(*) FROM tbl_academics WHERE REPLACE(LOWER(academic), ' ', '') = @academic AND status = @status", connection)
        ifAcademicExists.Parameters.AddWithValue("@academic", normalizedAcademic)
        ifAcademicExists.Parameters.AddWithValue("@status", "Active")

        If Convert.ToInt32(ifAcademicExists.ExecuteScalar()) > 0 Then
            MessageBox.Show($"{txtacademic.Text} is already existing", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Insert new academic value
        Dim academicsParameters As MySqlParameter() = {
       New MySqlParameter("@academic", txtacademic.Text),
       New MySqlParameter("@status", "Active")
    }

        If ExecuteInsertQuery("INSERT INTO tbl_academics (academic, status) VALUES (@academic, @status)", academicsParameters) Then
            ReloadData()
            MessageBox.Show("Academic Successfully Saved", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LogAuditTrail(Form1.AdminID, $"Added A New Academic '{txtacademic.Text}'")
        End If

        CloseConnection()
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If PreventUpdate() Then
            MessageBox.Show("Deleting is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If HasRelatedRecords(ID) Then
            MessageBox.Show("Deleting is not allowed because this academic level is linked to other records.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        OpenConnection()
        Dim updateQuery As String = "
        UPDATE tbl_academics
        SET status = @status
        WHERE academicID = @ID"

        Dim updateParameters As MySqlParameter() = {
        New MySqlParameter("@status", "Inactive"),
        New MySqlParameter("@ID", ID)
    }

        Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

        If rowsAffected > 0 Then
            MessageBox.Show("Academic Deleted Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadData()
            LogAuditTrail(Form1.AdminID, $"Academic Deleted Successfully '{txtacademic.Text}'")
            Me.Close()
            ID = 0
        Else
            MessageBox.Show("No Value To Delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

        CloseConnection()
    End Sub


    Private Function HasRelatedRecords(academicID As Integer) As Boolean
        Dim relatedTables As New List(Of String)

        Dim query As String = "
        SELECT TABLE_NAME, COLUMN_NAME 
        FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE 
        WHERE REFERENCED_TABLE_NAME = 'tbl_academics'
        AND REFERENCED_COLUMN_NAME = 'academicID'"

        OpenConnection()
        Dim cmd As New MySqlCommand(query, connection)
        Dim reader As MySqlDataReader = cmd.ExecuteReader()

        While reader.Read()
            relatedTables.Add(reader("TABLE_NAME").ToString())
        End While

        reader.Close()
        CloseConnection()

        For Each tableName In relatedTables
            If ExistsInTable(tableName, academicID) Then
                Return True '
            End If
        Next

        Return False
    End Function

    Private Function ExistsInTable(tableName As String, academicID As Integer) As Boolean
        Dim checkColumnsQuery As String = "
        SELECT COUNT(*) 
        FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = @tableName 
        AND COLUMN_NAME = 'status'"

        OpenConnection()
        Dim cmd As New MySqlCommand(checkColumnsQuery, connection)
        cmd.Parameters.AddWithValue("@tableName", tableName)

        Dim columnExists As Integer = Convert.ToInt32(cmd.ExecuteScalar())
        CloseConnection()

        If columnExists > 0 Then
            Dim query As String = "SELECT COUNT(*) FROM " & tableName & " WHERE academicID = @ID AND status = 'Active'"

            OpenConnection()
            cmd = New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@ID", academicID)

            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            CloseConnection()

            Return count > 0
        End If

        Return False
    End Function

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If PreventUpdate() Then
            MessageBox.Show("Updating is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If HasRelatedRecords(ID) Then
            MessageBox.Show("Updating is not allowed because this academic level is linked to other records.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            OpenConnection()

            If String.IsNullOrWhiteSpace(txtacademic.Text) Then
                MessageBox.Show("Please enter an academic name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim academicName As String = Regex.Replace(txtacademic.Text.Trim(), "\s+", " ").ToLower()

            Dim currentAcademicNameQuery As String = "SELECT academic FROM tbl_academics WHERE academicID = @ID"
            Dim currentAcademicName As String = String.Empty

            Using cmd As New MySqlCommand(currentAcademicNameQuery, connection)
                cmd.Parameters.AddWithValue("@ID", ID)
                currentAcademicName = Convert.ToString(cmd.ExecuteScalar()).Trim().ToLower()
            End Using

            If String.Equals(currentAcademicName, academicName, StringComparison.OrdinalIgnoreCase) Then
                MessageBox.Show("No changes were made.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim checkQuery As String = "SELECT COUNT(*) FROM tbl_academics 
                                    WHERE REPLACE(LOWER(academic), ' ', '') = REPLACE(LOWER(@academic), ' ', '') 
                                    AND status = 'Active' AND academicID <> @ID"
            Using checkCmd As New MySqlCommand(checkQuery, connection)
                checkCmd.Parameters.AddWithValue("@academic", academicName)
                checkCmd.Parameters.AddWithValue("@ID", ID)
                If Convert.ToInt32(checkCmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show("This academic name already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using

            Dim updateQuery As String = "UPDATE tbl_academics SET academic = @academic WHERE academicID = @ID"
            Dim updateParameters As MySqlParameter() = {
                New MySqlParameter("@academic", academicName),
                New MySqlParameter("@ID", ID)
            }
            Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

            If rowsAffected > 0 Then
                Dim logMessage As String = $"Academic updated from '{currentAcademicName}' to '{academicName}'."
                LogAuditTrail(Form1.AdminID, logMessage)

                MessageBox.Show("Academic Updated Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ReloadData()
                ID = 0
                Me.Close()
            Else
                MessageBox.Show("An error occurred while updating.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub


End Class