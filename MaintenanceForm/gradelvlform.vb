Imports MySql.Data.MySqlClient
Imports System.Text.RegularExpressions

Public Class gradelvlform

    Dim lvlID As Integer

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtlevel.TextChanged
        NotAllowed(sender)
    End Sub

    Private Sub txtlevel_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtlevel.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub
    Private Sub gradelvlform_Load(sender As Object, e As EventArgs) Handles Me.Load
        ComboBoXAcademics()
        txtlevel.MaxLength = 2
        Guna2HtmlLabel4.Text = "Academic Level :"
        Guna2HtmlLabel1.Text = "Level :"
    End Sub
    Public Sub ComboBoXAcademics()
        Dim query As String = "SELECT academicID, academic FROM tbl_academics WHERE status = 'Active'"
        BindComboBox(cmbacademic, query, "academic", "academicID")
    End Sub
    Private Sub ReloadData()
        For Each ctrl As Control In Form1.MainPanel.Controls
            If TypeOf ctrl Is maintenancepanel Then
                Dim panel As maintenancepanel = CType(ctrl, maintenancepanel)
                panel.DisplayData()
                Exit For
            End If
        Next
        cmbacademic.SelectedIndex = -1
        txtlevel.Text = ""
    End Sub
    Public Sub LoadData(academicID As Integer, gradelevel As String, gradelevelID As Integer)
        cmbacademic.SelectedValue = academicID
        txtlevel.Text = gradelevel
        lvlID = gradelevelID
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim timePeriod As String = ""

        If Not String.IsNullOrEmpty(txtlevel.Text) AndAlso Not Regex.IsMatch(txtlevel.Text, "^\d+$") Then
            MessageBox.Show("Year level only accepts number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If CheckAM.Checked Then
            timePeriod = "AM"
        ElseIf CheckPM.Checked Then
            timePeriod = "PM"
        End If

        If Not CheckAM.Checked AndAlso Not CheckPM.Checked Then
            MessageBox.Show("Please select AM or PM.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If PreventUpdate() Then
            If Not IsAllowedToUpdateOrDeactivate() Then
                MessageBox.Show("Adding a new grade level is not allowed because the school year is ongoing",
                        "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If

        Try
            OpenConnection()

            If String.IsNullOrWhiteSpace(txtlevel.Text) Then
                MessageBox.Show("Please enter a Grade Level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If cmbacademic.SelectedIndex = -1 Then
                MessageBox.Show("Please select an academic name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim countQuery As String = "SELECT COUNT(*) FROM tbl_gradelvl 
                                    WHERE meridian = @meridian AND academicID = @academicID AND status = 'Active'"

            Using countCmd As New MySqlCommand(countQuery, connection)
                countCmd.Parameters.AddWithValue("@meridian", timePeriod)
                countCmd.Parameters.AddWithValue("@academicID", cmbacademic.SelectedValue)

                Dim countResult As Integer = Convert.ToInt32(countCmd.ExecuteScalar())
                If countResult >= 4 Then
                    MessageBox.Show($"Only 4 {timePeriod} grade levels are allowed per academic year.", "Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using

            Dim normalizedGrade As String = Regex.Replace(txtlevel.Text.Trim(), "\s+", " ").ToLower()

            Dim checkQuery As String = $"SELECT COUNT(*) FROM tbl_gradelvl 
                                    WHERE REPLACE(LOWER(grade), ' ', '') = REPLACE(LOWER(@normalizedGrade), ' ', '') 
                                    AND status = 'Active' AND academicID = {cmbacademic.SelectedValue}"

            Using ifGradeLevelExists As New MySqlCommand(checkQuery, connection)
                ifGradeLevelExists.Parameters.AddWithValue("@normalizedGrade", normalizedGrade)

                If Convert.ToInt32(ifGradeLevelExists.ExecuteScalar()) > 0 Then
                    MessageBox.Show($"The grade level '{txtlevel.Text.Trim()}' already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using

            Dim insertQuery As String = "INSERT INTO tbl_gradelvl (academicID, grade, status, meridian) 
                                     VALUES (@academicID, @grade, @status, @meridian)"

            Dim insertParameters As MySqlParameter() = {
            New MySqlParameter("@academicID", cmbacademic.SelectedValue),
            New MySqlParameter("@grade", txtlevel.Text.Trim()),
            New MySqlParameter("@status", "Active"),
            New MySqlParameter("@meridian", timePeriod)
        }

            If ExecuteInsertQuery(insertQuery, insertParameters) Then
                MessageBox.Show("Grade Level Successfully Saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LogAuditTrail(Form1.AdminID, $"Added A New Grade Level '{txtlevel.Text}' for '{cmbacademic.SelectedItem}'")
                ReloadData()
                CheckAM.Checked = False
                CheckPM.Checked = False
            Else
                MessageBox.Show("An error occurred while saving.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub


    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If Not String.IsNullOrEmpty(txtlevel.Text) AndAlso Not Regex.IsMatch(txtlevel.Text, "^\d+$") Then
            MessageBox.Show("Year level only accepts number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim timePeriod As String = ""

        If PreventUpdate() Then
            MessageBox.Show("Updating is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If HasRelatedRecords(lvlID) Then
            MessageBox.Show("Updating is not allowed because this gradelevel is linked to other records.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            OpenConnection()

            If String.IsNullOrWhiteSpace(txtlevel.Text) Then
                MessageBox.Show("Please enter a grade level name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If CheckAM.Checked Then
                timePeriod = "AM"
            ElseIf CheckPM.Checked Then
                timePeriod = "PM"
            End If

            If Not CheckAM.Checked AndAlso Not CheckPM.Checked Then
                MessageBox.Show("Please select AM or PM.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim countQuery As String = "SELECT COUNT(*) FROM tbl_gradelvl 
                                    WHERE meridian = @meridian 
                                    AND academicID = @academicID 
                                    AND status = 'Active' 
                                    AND gradelvlID <> @ID"

            Using countCmd As New MySqlCommand(countQuery, connection)
                countCmd.Parameters.AddWithValue("@meridian", timePeriod)
                countCmd.Parameters.AddWithValue("@academicID", cmbacademic.SelectedValue)
                countCmd.Parameters.AddWithValue("@ID", lvlID)

                Dim currentCount As Integer = Convert.ToInt32(countCmd.ExecuteScalar())
                If currentCount >= 4 Then
                    MessageBox.Show($"Only 4 {timePeriod} grade levels are allowed per academic year.", "Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using

            Dim normalizedGrade As String = Regex.Replace(txtlevel.Text.Trim(), "\s+", " ").ToLower()

            Dim checkQuery As String = $"SELECT COUNT(*) FROM tbl_gradelvl 
                                    WHERE REPLACE(LOWER(grade), ' ', '') = REPLACE(LOWER(@grade), ' ', '') 
                                    AND status = 'Active'
                                    AND academicID = {cmbacademic.SelectedValue}
                                    AND gradelvlID <> @ID"

            Using checkCmd As New MySqlCommand(checkQuery, connection)
                checkCmd.Parameters.AddWithValue("@grade", normalizedGrade)
                checkCmd.Parameters.AddWithValue("@ID", lvlID)

                If Convert.ToInt32(checkCmd.ExecuteScalar()) > 0 Then
                    If lvlID > 0 Then
                        MessageBox.Show("Select A Grade Level To Update")
                        Return
                    End If
                    MessageBox.Show($"The grade level '{txtlevel.Text.Trim()}' already exists as an active entry.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using

            Dim updateQuery As String = "
        UPDATE tbl_gradelvl
        SET academicID = @academic, grade = @grade, meridian = @meridian
        WHERE gradelvlID = @ID AND (academicID <> @academic OR grade <> @grade OR meridian <> @meridian)"

            Dim updateParameters As MySqlParameter() = {
            New MySqlParameter("@academic", cmbacademic.SelectedValue),
            New MySqlParameter("@grade", txtlevel.Text.Trim()),
            New MySqlParameter("@ID", lvlID),
            New MySqlParameter("@meridian", timePeriod)
        }

            Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

            If rowsAffected > 0 Then
                MessageBox.Show("Grade Level Updated Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ReloadData()
                Me.Close()
                CheckAM.Checked = False
                CheckPM.Checked = False
                lvlID = 0
            Else
                MessageBox.Show("No changes were made.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                If lvlID = 0 Then
                    MessageBox.Show("Select A Grade Level To Update")
                    Return
                End If
            End If

        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub


    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If PreventUpdate() Then
            MessageBox.Show("Deleting is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If HasRelatedRecords(lvlID) Then
            MessageBox.Show("Deleting is not allowed because this gradelevel is linked to other records.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        OpenConnection()
        Dim updateQuery As String = "
            UPDATE tbl_gradelvl
            SET
                status = @status
            WHERE
                gradelvlID = @ID"
        Dim updateParameters As MySqlParameter() = {
                New MySqlParameter("@status", "Inactive"),
                New MySqlParameter("@ID", lvlID)
        }

        Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

        If rowsAffected > 0 Then
            MessageBox.Show("Grade Level Deleted Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadData()
            Me.Close()
            lvlID = 0
        ElseIf rowsAffected = 0 Then
            MessageBox.Show("No Value To Delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        CloseConnection()
    End Sub

    Private Function HasRelatedRecords(gradelvlID As Integer) As Boolean
        Dim relatedTables As New List(Of String)

        Dim query As String = "
        SELECT TABLE_NAME, COLUMN_NAME 
        FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE 
        WHERE REFERENCED_TABLE_NAME = 'tbl_gradelvl'
        AND REFERENCED_COLUMN_NAME = 'gradelvlID'"

        OpenConnection()
        Dim cmd As New MySqlCommand(query, connection)
        Dim reader As MySqlDataReader = cmd.ExecuteReader()

        While reader.Read()
            relatedTables.Add(reader("TABLE_NAME").ToString())
        End While

        reader.Close()
        CloseConnection()

        For Each tableName In relatedTables
            If ExistsInTable(tableName, gradelvlID) Then
                Return True '
            End If
        Next

        Return False
    End Function

    Private Function ExistsInTable(tableName As String, gradelvlID As Integer) As Boolean
        Dim checkColumnsQuery As String = "
        SELECT COUNT(*) 
        FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = @tableName 
        AND COLUMN_NAME = 'status'"

        OpenConnection()
        Dim cmd As New MySqlCommand(checkColumnsQuery, connection)
        cmd.Parameters.AddWithValue("@tableName", tableName)

        ' Check if the "status" column exists
        Dim columnExists As Integer = Convert.ToInt32(cmd.ExecuteScalar())
        CloseConnection()

        If columnExists > 0 Then
            Dim query As String = "SELECT COUNT(*) FROM " & tableName & " WHERE gradelvlID = @ID AND status = 'Active'"

            OpenConnection()
            cmd = New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@ID", gradelvlID)

            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            CloseConnection()

            Return count > 0
        End If

        Return False
    End Function

    Private Sub cmbacademic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbacademic.SelectedIndexChanged
        Dim selectedLevel As String = cmbacademic.Text.ToLower()

        If selectedLevel = "elementary" Then
            Guna2HtmlLabel1.Text = "Grade"
        Else
            Guna2HtmlLabel1.Text = "Kinder"
        End If
    End Sub
End Class