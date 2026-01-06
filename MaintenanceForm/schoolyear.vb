Imports MySql.Data.MySqlClient
Public Class schoolyear

    Public yrID As Integer
    Private Sub schoolyear_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2HtmlLabel1.Text = "School Year :"
        Guna2HtmlLabel2.Text = "Start :"
        Guna2HtmlLabel3.Text = "End :"
        'Dim count As Integer = 0
        'Dim tempDate As Date = startpickeryr.Value

        'While count < 220
        '    tempDate = tempDate.AddDays(1)
        '    If tempDate.DayOfWeek <> DayOfWeek.Saturday And tempDate.DayOfWeek <> DayOfWeek.Sunday Then
        '        count += 1
        '    End If
        'End While

        'endpickeryr.Value = tempDate
    End Sub
    Public Sub LoadData(schoolyrID As Integer, startyr As Date, endyr As Date)
        yrID = schoolyrID
        startpickeryr.Value = startyr
        endpickeryr.Value = endyr
    End Sub
    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub

    Private Sub startpickeryr_ValueChanged(sender As Object, e As EventArgs)
        'Dim count As Integer = 0
        'Dim tempDate As Date = startpickeryr.Value

        'While count < 220
        '    tempDate = tempDate.AddDays(1)
        '    If tempDate.DayOfWeek <> DayOfWeek.Saturday And tempDate.DayOfWeek <> DayOfWeek.Sunday Then
        '        count += 1
        '    End If
        'End While

        'endpickeryr.Value = tempDate
    End Sub

    Private Sub ReloadData()
        For Each ctrl As Control In Form1.MainPanel.Controls
            If TypeOf ctrl Is maintenancepanel Then
                Dim panel As maintenancepanel = CType(ctrl, maintenancepanel)
                panel.DisplayData()
                Exit For
            End If
        Next
    End Sub
    Public Sub ClearFields()
        ReloadData()
    End Sub

#Region "INSERT, UPDATE AND DELETE FUNCTIONS"
    'Insert Function
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim selectedStartDate As Date = startpickeryr.Value
        Dim selectedEndDate As Date = endpickeryr.Value

        If selectedStartDate.DayOfWeek <> DayOfWeek.Monday Then
            MessageBox.Show("The start date must be on a Monday.", "Invalid Start Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            MessageBox.Show($"Selected Day For that Date is {selectedStartDate.DayOfWeek}.", "Invalid Start Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim totalMonths As Integer = ((endpickeryr.Value.Year - startpickeryr.Value.Year) * 12) + (endpickeryr.Value.Month - startpickeryr.Value.Month)

        If totalMonths <> 10 Then
            MessageBox.Show("The duration must be exactly 10 months.")
            Return
        End If


        If PreventUpdate() Then
            If Not IsAllowedToUpdateOrDeactivate() Then
                MessageBox.Show("Adding a new school year is only allowed after the school year has ended.",
                            "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If

        Dim currentDate As Date = Date.Today
        Dim desiredStatus As String = If(Guna2CheckBox1.Checked, "Active", "Inactive")

        If selectedStartDate = Date.Today Then
            MessageBox.Show("Warning: You cannot add a school year that starts on the current date. Please select a different start date.",
                    "Invalid Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)
            Exit Sub
        End If


        If selectedStartDate >= Date.Today AndAlso selectedStartDate <= Date.Today.AddDays(7) Then
            MessageBox.Show("The school year being added is very close to today's date. Are you sure you want to proceed?" &
                    vbCrLf & "Once the school year has started, its maintenance settings can no longer be modified.",
                    "Warning :",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)
        End If

        If selectedStartDate = Date.Today.AddDays(7) Then
            MessageBox.Show("The school year being added is very close to today's date. Are you sure you want to proceed?" &
                    vbCrLf & "Once the school year has started, its maintenance settings can no longer be modified.",
                    "Warning :",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)
        End If


        If selectedStartDate >= selectedEndDate Then
            MessageBox.Show("The start date must be before the end date!", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If selectedStartDate < currentDate Then
            MessageBox.Show("You cannot add a past school year!", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            OpenConnection()

            Dim cmdOverlap As New MySqlCommand("SELECT COUNT(*) FROM tbl_schoolyr 
                                             WHERE (@startyr BETWEEN startyr AND endyr) 
                                             OR (@endyr BETWEEN startyr AND endyr)", connection)
            cmdOverlap.Parameters.AddWithValue("@startyr", selectedStartDate)
            cmdOverlap.Parameters.AddWithValue("@endyr", selectedEndDate)

            If Convert.ToInt32(cmdOverlap.ExecuteScalar()) > 0 Then
                MessageBox.Show("The selected school year overlaps with an existing one!", "Invalid Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim cmdDuplicate As New MySqlCommand("SELECT COUNT(*) FROM tbl_schoolyr WHERE startyr = @startyr AND endyr = @endyr", connection)
            cmdDuplicate.Parameters.AddWithValue("@startyr", selectedStartDate)
            cmdDuplicate.Parameters.AddWithValue("@endyr", selectedEndDate)

            If Convert.ToInt32(cmdDuplicate.ExecuteScalar()) > 0 Then
                MessageBox.Show("The school year already exists!", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            If desiredStatus = "Active" Then
                Dim cmdActiveDuplicate As New MySqlCommand("SELECT COUNT(*) FROM tbl_schoolyr WHERE status = 'Active'", connection)
                If Convert.ToInt32(cmdActiveDuplicate.ExecuteScalar()) > 0 Then
                    MessageBox.Show("There is already an active school year! Setting this as 'Inactive'.", "Status Adjustment", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    desiredStatus = "Inactive"
                End If
            End If

            Dim parameters As MySqlParameter() = {
            New MySqlParameter("@startyr", selectedStartDate),
            New MySqlParameter("@endyr", selectedEndDate),
            New MySqlParameter("@status", desiredStatus)
        }

            If ExecuteInsertQuery("INSERT INTO tbl_schoolyr (startyr, endyr, status) VALUES (@startyr, @endyr, @status)", parameters) Then
                ClearFields()
                ReloadData()
                LogAuditTrail(Form1.AdminID, $"Added A New School Year '{selectedStartDate:yyyy-MM-dd} - {selectedEndDate:yyyy-MM-dd}'")
                MessageBox.Show("School year successfully inserted!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim totalMonths As Integer = ((endpickeryr.Value.Year - startpickeryr.Value.Year) * 12) + (endpickeryr.Value.Month - startpickeryr.Value.Month)

        If totalMonths <> 10 Then
            MessageBox.Show("The duration must be exactly 10 months.")
            Return
        End If

        Try
            Using connection As New MySqlConnection(connectionstring)
                connection.Open()

                If PreventUpdate() Then
                    If Not IsAllowedToUpdateOrDeactivate() Then
                        MessageBox.Show("Update or deactivation is only allowed after the school year has ended.",
                                    "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End If

                Dim selectedStartDate As Date = startpickeryr.Value.Date
                Dim selectedEndDate As Date = endpickeryr.Value.Date
                Dim currentDate As Date = Date.Today
                Dim desiredStatus As String = If(Guna2CheckBox1.Checked, "Active", "Inactive")

                If selectedStartDate = Date.Today Then
                    MessageBox.Show("You cannot update a school year that starts on the current date. Please select a different start date.", "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                If selectedStartDate >= Date.Today AndAlso selectedStartDate <= Date.Today.AddDays(7) Then
                    MessageBox.Show("The school year being updated is very close to today's date. Are you sure you want to proceed?" &
                    vbCrLf & "Once the school year has started, its maintenance settings can no longer be modified.",
                    "Warning :",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning)
                End If



                If selectedStartDate >= selectedEndDate Then
                    MessageBox.Show("Start date must be earlier than End date.",
                                "Invalid Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If

                ' Active status year check
                If desiredStatus = "Active" Then
                    If currentDate.Year <> selectedStartDate.Year Then
                        MessageBox.Show("To set the school year as Active, the school year must be within the current year.",
                                    "Invalid Year", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End If

                Dim ActiveSchoolyear As Integer = IsThereAnActiveSchoolyear()

                Dim isSchoolyearActive As String = If(Guna2CheckBox1.Checked, "Active", "Inactive")

                If isSchoolyearActive = "Inactive" AndAlso ActiveSchoolyear = 1 Then
                    MessageBox.Show("At least one School Year must remain active.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If

                If isSchoolyearActive = "Active" Then
                    Dim deactivateQuery As String = "UPDATE tbl_schoolyr SET status = 'Inactive' WHERE status = 'Active' AND schoolyrID <> @ID"
                    Using deactivateCmd As New MySqlCommand(deactivateQuery, connection)
                        deactivateCmd.Parameters.AddWithValue("@ID", yrID)
                        deactivateCmd.ExecuteNonQuery()
                    End Using
                End If

                ' Check for overlapping school years
                Using cmdOverlap As New MySqlCommand("SELECT COUNT(*) FROM tbl_schoolyr WHERE ((@startyr BETWEEN startyr AND endyr) OR (@endyr BETWEEN startyr AND endyr)) AND schoolyrID <> @ID", connection)
                    cmdOverlap.Parameters.AddWithValue("@startyr", selectedStartDate)
                    cmdOverlap.Parameters.AddWithValue("@endyr", selectedEndDate)
                    cmdOverlap.Parameters.AddWithValue("@ID", yrID)

                    If Convert.ToInt32(cmdOverlap.ExecuteScalar()) > 0 Then
                        MessageBox.Show("The selected school year overlaps with an existing school year.",
                                    "Invalid Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Exit Sub
                    End If
                End Using



                ' Confirm status switch if Active
                If desiredStatus = "Active" Then
                    If MessageBox.Show("Are you sure you want to change an active schoolyear?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                        Using cmdActiveCheck As New MySqlCommand("SELECT COUNT(*) FROM tbl_schoolyr WHERE status = 'Active' AND schoolyrID <> @ID", connection)
                            cmdActiveCheck.Parameters.AddWithValue("@ID", yrID)

                            If Convert.ToInt32(cmdActiveCheck.ExecuteScalar()) > 0 Then
                                MessageBox.Show("An active school year already exists. The selected school year will set to Active.",
                                            "Status Adjustment", MessageBoxButtons.OK, MessageBoxIcon.Information)
                                Using cmdUpdate As New MySqlCommand("UPDATE tbl_schoolyr SET status = @activestatus WHERE status = @inactivestatus", connection)
                                    cmdUpdate.Parameters.AddWithValue("@activestatus", "Active")
                                    cmdUpdate.Parameters.AddWithValue("@inactivestatus", "Inactive")
                                    cmdUpdate.Parameters.AddWithValue("@ID", yrID)

                                    Dim rowsAffected As Integer = cmdUpdate.ExecuteNonQuery()
                                End Using

                                desiredStatus = "Active"

                                Return
                            End If
                        End Using
                    Else
                        Exit Sub
                    End If
                End If

                ' Update the record
                Using cmdUpdate As New MySqlCommand("UPDATE tbl_schoolyr SET startyr = @startyr, endyr = @endyr, status = @status WHERE schoolyrID = @ID", connection)
                    cmdUpdate.Parameters.AddWithValue("@startyr", selectedStartDate)
                    cmdUpdate.Parameters.AddWithValue("@endyr", selectedEndDate)
                    cmdUpdate.Parameters.AddWithValue("@status", desiredStatus)
                    cmdUpdate.Parameters.AddWithValue("@ID", yrID)

                    Dim rowsAffected As Integer = cmdUpdate.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("School Year updated successfully.",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        If desiredStatus = "Active" Then
                            DeleteData()
                            UpdateQuarter()
                        End If

                        ReloadData()
                        Me.Close()
                    Else
                        MessageBox.Show("No changes were made.",
                                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub UpdateQuarter()
        Dim deactivateQuery As String = "UPDATE tbl_quarter SET status = @status WHERE status = @activeStatus"
        Dim deactivateParams As MySqlParameter() = {
        New MySqlParameter("@status", "Inactive"),
        New MySqlParameter("@activeStatus", "Active")
    }

        Dim rowsAffected As Integer = ExecuteUpdateQuery(deactivateQuery, deactivateParams)

        If rowsAffected > 0 Then
            Dim activateQuery As String = "UPDATE tbl_quarter SET status = @status WHERE quarter = @quarter"
            Dim activateParams As MySqlParameter() = {
            New MySqlParameter("@status", "Active"),
            New MySqlParameter("@quarter", "1st Quarter")
        }

            Dim activatedRows As Integer = ExecuteUpdateQuery(activateQuery, activateParams)

            If activatedRows > 0 Then
                ReloadData()
            Else
                'MessageBox.Show("Failed to activate 1st Quarter. It may not exist.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Else
            'MessageBox.Show("No active quarter found to deactivate.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub



    Public Function IsThereAnActiveSchoolyear() As Integer
        Try
            If connection.State = ConnectionState.Closed Then OpenConnection()

            Dim cmdcheck As New MySqlCommand("SELECT COUNT(*) FROM tbl_schoolyr WHERE status = 'Active'", connection)
            Dim count As Integer = Convert.ToInt32(cmdcheck.ExecuteScalar())

            Return count
        Catch ex As Exception
            MessageBox.Show("Error checking active schoolyr: " & ex.Message)
            Return 0
        End Try
    End Function


    Private Function HasRelatedRecords(syID As Integer) As Boolean
        Dim relatedTables As New List(Of String)

        Dim query As String = "
    SELECT TABLE_NAME, COLUMN_NAME 
    FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE 
    WHERE REFERENCED_TABLE_NAME = 'tbl_schoolyr'
    AND REFERENCED_COLUMN_NAME = 'schoolyrID'"

        OpenConnection()
        Dim cmd As New MySqlCommand(query, connection)
        Dim reader As MySqlDataReader = cmd.ExecuteReader()

        While reader.Read()
            relatedTables.Add(reader("TABLE_NAME").ToString())
        End While

        reader.Close()
        CloseConnection()

        For Each tableName In relatedTables
            If ExistsInTable(tableName, syID) Then
                Return True
            End If
        Next

        Return False
    End Function

    Private Function ExistsInTable(tableName As String, syID As Integer) As Boolean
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

        ' If "status" column exists, check for active records
        If columnExists > 0 Then
            Dim query As String = "SELECT COUNT(*) FROM " & tableName & " WHERE schoolyrID = @ID AND status = 'Active'"

            OpenConnection()
            cmd = New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@ID", syID)

            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            CloseConnection()

            Return count > 0
        End If

        ' If "status" column doesn't exist, skip the table and return False
        Return False
    End Function



    Public Sub DeleteData()
        Try
            Dim attendancepersubjectID As New List(Of Integer)
            Dim query As String = "SELECT attendanceID FROM tbl_attendance"

            OpenConnection()
            Using cmd As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        attendancepersubjectID.Add(reader.GetInt32(0))
                    End While
                End Using
            End Using
            CloseConnection()

            For Each id As Integer In attendancepersubjectID
                Dim tableName As String = "tbl_attendance"
                Dim condition As String = "attendanceID = @id"
                Dim parameters As MySqlParameter() = {
                    New MySqlParameter("@id", id)
                }

                Dim result As Boolean = ExecuteDeleteQuery(tableName, condition, parameters)

                If Not result Then
                    MessageBox.Show($"Failed to delete attendanceS: {id}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Next

            'MessageBox.Show("All Attendance records deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try

        Try
            Dim scheduleIDs As New List(Of Integer)
            Dim query As String = "SELECT scheduleID FROM tbl_schedules"

            OpenConnection()
            Using cmd As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        scheduleIDs.Add(reader.GetInt32(0))
                    End While
                End Using
            End Using
            CloseConnection()

            For Each id As Integer In scheduleIDs
                Dim tableName As String = "tbl_schedules"
                Dim condition As String = "scheduleID = @id"
                Dim parameters As MySqlParameter() = {
                    New MySqlParameter("@id", id)
                }

                Dim result As Boolean = ExecuteDeleteQuery(tableName, condition, parameters)

                If Not result Then
                    MessageBox.Show($"Failed to delete Schedules: {id}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Next

            'MessageBox.Show("All Schedules records deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Sub endpickeryr_ValueChanged(sender As Object, e As EventArgs)

    End Sub

#End Region
End Class
