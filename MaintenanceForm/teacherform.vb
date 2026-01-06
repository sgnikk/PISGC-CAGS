Imports MySql.Data.MySqlClient
Public Class teacherform

    Dim thisID As Integer

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtfirstname.TextChanged, txtlastname.TextChanged, txtmiddlename.TextChanged, cmbsuffixes.TextChanged, txtteacherID.TextChanged, txtcontactNumber.TextChanged, txtaddress.TextChanged
        NotAllowed(sender)
    End Sub

    Private Sub teacherform_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is Guna.UI2.WinForms.Guna2TextBox Then
                AddHandler CType(ctrl, Guna.UI2.WinForms.Guna2TextBox).TextChanged, AddressOf CapitalizeFirstLetter
            End If
        Next
        txtcontactNumber.MaxLength = 11
        txtteacherID.MaxLength = 9

        Guna2HtmlLabel1.Text = "Last Name :"
        Guna2HtmlLabel2.Text = "First Name :"
        Guna2HtmlLabel5.Text = "Middle Name :"
        Guna2HtmlLabel11.Text = "Gender :"
        Guna2HtmlLabel3.Text = "Employee ID :"
        Guna2HtmlLabel7.Text = "Position :"
        Guna2HtmlLabel4.Text = "Contact Number :"
        Guna2HtmlLabel6.Text = "Address :"
        Guna2HtmlLabel8.Text = "Suffix :"
        txtfirstname.MaxLength = 20
        txtlastname.MaxLength = 20
        txtmiddlename.MaxLength = 15
        cmbsuffixes.MaxLength = 3
        txtaddress.MaxLength = 200
        PopulatePositions()
    End Sub

    Public Function CheckAdmin() As Boolean
        Try
            Dim cmdcheck As New MySqlCommand("SELECT COUNT(*) FROM tbl_employee WHERE position = 'Admin'", connection)
            connection.Open()
            Dim count As Integer = Convert.ToInt32(cmdcheck.ExecuteScalar())
            connection.Close()

            Return count > 0
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
            Return False
        Finally
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function


    Private Sub txtteacherID_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtteacherID.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub txtteacherID_Leave(sender As Object, e As EventArgs) Handles txtteacherID.Leave
        ValidatesInputNumber(txtteacherID)
    End Sub
    Private Sub txtcontactNumber_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcontactNumber.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub txtcontactNumber_Leave(sender As Object, e As EventArgs) Handles txtcontactNumber.Leave
        ValidatesInputNumber(txtcontactNumber)
    End Sub
    Private Sub txtfirstname_Leave(sender As Object, e As EventArgs) Handles txtfirstname.Leave
        ValidateInputLetters(txtfirstname)
    End Sub
    Private Sub txtfirstname_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtfirstname.KeyPress
        HandleKeyPress(sender, e)
    End Sub
    Private Sub txtlastname_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtlastname.KeyPress
        HandleKeyPress(sender, e)
    End Sub
    Private Sub txtlname_Leave(sender As Object, e As EventArgs) Handles txtlastname.Leave
        ValidateInputLetters(txtlastname)
    End Sub
    Private Sub txtmiddlename_Leave(sender As Object, e As EventArgs) Handles txtmiddlename.Leave
        ValidateInputLetters(txtmiddlename)
    End Sub
    Private Sub txtmiddlename_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtmiddlename.KeyPress
        HandleKeyPress(sender, e)
    End Sub

    Private Sub cmbsuffixes_Leave(sender As Object, e As EventArgs) Handles cmbsuffixes.Leave
        ValidateInputLetters(cmbsuffixes)
    End Sub
    Private Sub cmbsuffixes_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cmbsuffixes.KeyPress
        HandleKeyPress(sender, e)
    End Sub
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
        txtfirstname.Text = ""
        txtlastname.Text = ""
        txtmiddlename.Text = ""
        txtteacherID.Text = ""
        txtaddress.Text = ""
        txtcontactNumber.Text = ""
        cmbsuffixes.Text = ""
    End Sub

    Public Sub LoadData(ID As Integer, firstname As String, middlename As String, lastname As String, address As String, Contact As String, teacherID As String)
        thisID = ID
        txtfirstname.Text = firstname
        txtmiddlename.Text = middlename
        txtlastname.Text = lastname
        txtaddress.Text = address
        txtcontactNumber.Text = Contact
        txtteacherID.Text = teacherID
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrWhiteSpace(txtfirstname.Text) OrElse
       String.IsNullOrWhiteSpace(txtlastname.Text) OrElse
       String.IsNullOrWhiteSpace(txtaddress.Text) OrElse
       String.IsNullOrWhiteSpace(txtcontactNumber.Text) OrElse
       String.IsNullOrWhiteSpace(txtteacherID.Text) Then
            MessageBox.Show("Please complete all required fields before adding.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtcontactNumber.Text.Length <> 11 Then
            MessageBox.Show("Contact number must be exactly 11 digits.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim contactPattern As String = "^09\d{9}$"
        If Not System.Text.RegularExpressions.Regex.IsMatch(txtcontactNumber.Text, contactPattern) Then
            MessageBox.Show("Invalid contact number format. Use 09XXXXXXXXX.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If txtteacherID.Text.Length <> 9 OrElse Not System.Text.RegularExpressions.Regex.IsMatch(txtteacherID.Text, "^\d{9}$") Then
            MessageBox.Show("Employee ID must be exactly 9 digits and contain only numbers.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        Dim firstname As String = txtfirstname.Text.Trim().ToLower()
        Dim lastname As String = txtlastname.Text.Trim().ToLower()

        OpenConnection()

        ' Check if teacher name exists
        Dim ifNameExists As New MySqlCommand("SELECT COUNT(*) FROM tbl_employee WHERE LOWER(TRIM(firstname)) = @firstname AND LOWER(TRIM(lastname)) = @lastname AND status = 'Active'", connection)
        ifNameExists.Parameters.AddWithValue("@firstname", firstname)
        ifNameExists.Parameters.AddWithValue("@lastname", lastname)

        If Convert.ToInt32(ifNameExists.ExecuteScalar()) > 0 Then
            MessageBox.Show($"This Teacher Name '{txtfirstname.Text} {txtlastname.Text}' already exists.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            CloseConnection()
            Return
        End If

        If cmbposition.SelectedIndex = -1 Then
            MessageBox.Show($"Select A Position For this employee", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Check if another active admin exists before updating to "Admin"
        If cmbposition.SelectedItem.ToString() = "Admin" Then
            Dim adminCheckQuery As String = "SELECT COUNT(*) FROM tbl_employee WHERE position = 'Admin' AND status = 'Active'"
            Using adminCmd As New MySqlCommand(adminCheckQuery, connection)
                adminCmd.Parameters.AddWithValue("@ID", thisID)

                If Convert.ToInt32(adminCmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show("Only one admin is allowed.", "Admin Restriction", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If
            End Using
        End If

        ' Check if contact number exists
        Dim ifcontactExists As New MySqlCommand("SELECT COUNT(*) FROM tbl_employee WHERE contactNumber = @contact AND status = 'Active'", connection)
        ifcontactExists.Parameters.AddWithValue("@contact", txtcontactNumber.Text)

        If Convert.ToInt32(ifcontactExists.ExecuteScalar()) > 0 Then
            MessageBox.Show($"The Contact Number '{txtcontactNumber.Text}' is already in use.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            CloseConnection()
            Return
        End If

        ' Check if teacher ID exists
        Dim ifteacherIDExists As New MySqlCommand("SELECT COUNT(*) FROM tbl_employee WHERE employeeID = @employeeID AND status = 'Active'", connection)
        ifteacherIDExists.Parameters.AddWithValue("@employeeID", txtteacherID.Text)

        If Convert.ToInt32(ifteacherIDExists.ExecuteScalar()) > 0 Then
            MessageBox.Show($"The Teacher ID '{txtteacherID.Text}' is already in use.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            CloseConnection()
            Return
        End If

        ' Determine gender
        Dim gender As String = If(male.Checked, "Male", If(female.Checked, "Female", String.Empty))
        If gender = String.Empty Then
            MessageBox.Show("Please select a gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            CloseConnection()
            Return
        End If

        ' Insert teacher record
        Dim insertQuery As String = "
    INSERT INTO tbl_employee 
        (firstname, lastname, middlename, employeeID, address, contactNumber, status, gender, position, suffix)
    VALUES 
        (@fname, @lname, @mname, @employeeID, @address, @contactNumber, @status, @gender, @position, @suffix)
"

        Dim insertParameters As MySqlParameter() = {
    New MySqlParameter("@fname", txtfirstname.Text.Trim()),
    New MySqlParameter("@lname", txtlastname.Text.Trim()),
    New MySqlParameter("@mname", txtmiddlename.Text.Trim()),
    New MySqlParameter("@employeeID", txtteacherID.Text.Trim()),
    New MySqlParameter("@address", txtaddress.Text.Trim()),
    New MySqlParameter("@contactNumber", txtcontactNumber.Text.Trim()),
    New MySqlParameter("@status", "Active"),
    New MySqlParameter("@gender", If(male.Checked, "Male", If(female.Checked, "Female", "Unknown"))),
    New MySqlParameter("@position", If(cmbposition.SelectedItem IsNot Nothing, cmbposition.SelectedItem.ToString(), "")),
    New MySqlParameter("@suffix", cmbsuffixes.Text.Trim())
}

        Dim isSuccess As Boolean = ExecuteInsertQuery(insertQuery, insertParameters)

        If isSuccess Then
            MessageBox.Show($"Successfully added a {cmbposition.SelectedItem}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadData()
            cmbposition.Items.Clear()
            PopulatePositions()
        End If



        CloseConnection()
    End Sub

    Public Function IsAdmin(ID As Integer) As Boolean
        Try
            Dim query As String = "SELECT position FROM tbl_employee WHERE ID = @id"
            Dim cmd As New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@id", ID)

            connection.Open()
            Dim position As Object = cmd.ExecuteScalar()
            connection.Close()

            If position IsNot Nothing AndAlso position.ToString() = "Admin" Then
                Return True
            Else
                Return False
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
            Return False
        Finally
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Function


    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If thisID <= 0 Then
            MessageBox.Show("Please select a employee first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If



        Try
            If PreventUpdate() Then
                MessageBox.Show("Deleting is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If HasRelatedRecords(thisID) Then
                MessageBox.Show("Archiving is not allowed because this employee is linked to other records.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            If IsAdmin(thisID) Then
                MessageBox.Show("Cannot delete an Admin Position.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim result As DialogResult = MessageBox.Show("Are you sure you want to archive this employee?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.No Then Return

            If DeleteUser(thisID) Then
                'MessageBox.Show("Deleted Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            OpenConnection()

            ' Check if the user is already inactive
            Dim checkStatusQuery As String = "SELECT status FROM tbl_employee WHERE ID = @ID"
            Dim cmdCheck As New MySqlCommand(checkStatusQuery, connection)
            cmdCheck.Parameters.AddWithValue("@ID", thisID)
            Dim status As Object = cmdCheck.ExecuteScalar()

            If status IsNot Nothing AndAlso status.ToString() = "Inactive" Then
                MessageBox.Show("User is already inactive.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            ' Soft delete: Update status to 'Inactive'
            Dim updateQuery As String = "UPDATE tbl_employee SET status = @status WHERE ID = @ID"
            Dim updateParameters As MySqlParameter() = {
            New MySqlParameter("@status", "Inactive"),
            New MySqlParameter("@ID", thisID)
        }

            Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

            If rowsAffected > 0 Then
                ReloadData()
                thisID = 0
            Else
                MessageBox.Show("No record found to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            'MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub


    Private Function GetCurrentPosition(thisID As Integer) As String
        Dim currentPosition As String = ""
        Try
            OpenConnection()
            Dim query As String = "SELECT position FROM tbl_employee WHERE ID = @ID"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@ID", thisID)
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    currentPosition = Convert.ToString(result)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error retrieving current position: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
        Return currentPosition
    End Function

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim currentPosition As String = GetCurrentPosition(thisID)

        Dim newPosition As String = If(cmbposition.SelectedItem IsNot Nothing, cmbposition.SelectedItem.ToString(), "")


        txtfirstname.Text = txtfirstname.Text.Trim()
        txtlastname.Text = txtlastname.Text.Trim()
        txtmiddlename.Text = txtmiddlename.Text.Trim()
        txtaddress.Text = txtaddress.Text.Trim()
        txtcontactNumber.Text = txtcontactNumber.Text.Trim()
        txtteacherID.Text = txtteacherID.Text.Trim()


        If Not (male.Checked Or female.Checked) Then
            MessageBox.Show("Please select a gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If HasRelatedRecords(thisID) AndAlso currentPosition <> newPosition Then
            MessageBox.Show("Cannot change the position because the employee has related records in other tables.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If String.IsNullOrEmpty(txtfirstname.Text) OrElse
       String.IsNullOrEmpty(txtlastname.Text) OrElse
       String.IsNullOrEmpty(txtaddress.Text) OrElse
       String.IsNullOrEmpty(txtcontactNumber.Text) OrElse
       String.IsNullOrEmpty(txtteacherID.Text) Then
            MessageBox.Show("All fields are required. Please complete the form.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If cmbposition.SelectedIndex = -1 Then
            MessageBox.Show($"Select A Position For this employee", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If txtcontactNumber.Text.Length <> 11 Then
            MessageBox.Show("Contact number must be exactly 11 digits.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Ensure teacher ID is numeric
        If Not IsNumeric(txtteacherID.Text) Then
            MessageBox.Show("Employee ID must be a numeric value.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtteacherID.Text.Length <> 9 OrElse Not System.Text.RegularExpressions.Regex.IsMatch(txtteacherID.Text, "^\d{9}$") Then
            MessageBox.Show("Employee ID must be exactly 9 digits and contain only numbers.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        ' Validate contact number format (Example: 09XXXXXXXXX for PH numbers)
        Dim contactPattern As String = "^09\d{9}$"
        If Not System.Text.RegularExpressions.Regex.IsMatch(txtcontactNumber.Text, contactPattern) Then
            MessageBox.Show("Invalid contact number format. Use 09XXXXXXXXX.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Normalize name for duplicate checking
        Dim firstname As String = txtfirstname.Text.ToLower().Replace(" ", "")
        Dim lastname As String = txtlastname.Text.ToLower().Replace(" ", "")

        Try
            OpenConnection()

            ' Check if name already exists
            Dim nameCheckQuery As String = "SELECT COUNT(*) FROM tbl_employee WHERE REPLACE(LOWER(firstname), ' ', '') = @firstname AND REPLACE(LOWER(lastname), ' ', '') = @lastname AND status = 'Active' AND ID <> @ID"
            Using nameCmd As New MySqlCommand(nameCheckQuery, connection)
                nameCmd.Parameters.AddWithValue("@firstname", firstname)
                nameCmd.Parameters.AddWithValue("@lastname", lastname)
                nameCmd.Parameters.AddWithValue("@ID", thisID)

                If Convert.ToInt32(nameCmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show($"The name '{txtfirstname.Text} {txtlastname.Text}' is already in use.", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using

            ' Check if contact number already exists
            Dim contactCheckQuery As String = "SELECT COUNT(*) FROM tbl_employee WHERE contactNumber = @contact AND status = 'Active' AND ID <> @ID"
            Using contactCmd As New MySqlCommand(contactCheckQuery, connection)
                contactCmd.Parameters.AddWithValue("@contact", txtcontactNumber.Text)
                contactCmd.Parameters.AddWithValue("@ID", thisID)

                If Convert.ToInt32(contactCmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show($"The contact number '{txtcontactNumber.Text}' is already in use.", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using

            ' Check if Teacher ID already exists
            Dim teacherIDCheckQuery As String = "SELECT COUNT(*) FROM tbl_employee WHERE employeeID = @employeeID AND status = 'Active' AND ID <> @ID"
            Using teacherIDCmd As New MySqlCommand(teacherIDCheckQuery, connection)
                teacherIDCmd.Parameters.AddWithValue("@employeeID", txtteacherID.Text)
                teacherIDCmd.Parameters.AddWithValue("@ID", thisID)

                If Convert.ToInt32(teacherIDCmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show($"The Teacher ID '{txtteacherID.Text}' is already in use.", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using

            ' Check if another active admin exists before updating to "Admin"
            If cmbposition.SelectedItem.ToString() = "Admin" AndAlso currentPosition <> "Admin" Then
                Dim adminCheckQuery As String = "SELECT COUNT(*) FROM tbl_employee WHERE position = 'Admin' AND status = 'Active' AND ID <> @ID"
                Using adminCmd As New MySqlCommand(adminCheckQuery, connection)
                    adminCmd.Parameters.AddWithValue("@ID", thisID)

                    If Convert.ToInt32(adminCmd.ExecuteScalar()) > 0 Then
                        MessageBox.Show("Only one admin is allowed. Update failed.", "Admin Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using
            End If

            ' Update Query
            Dim updateQuery As String = "
        UPDATE tbl_employee
        SET
            firstname = @fname,
            lastname = @lname,
            middlename = @mname,
            employeeID = @employeeID,
            address = @address,
            suffix = @suffix,
            contactNumber = @contact,
            gender = @gender,
            position = @position
        WHERE
            ID = @ID
            AND (
                firstname <> @fname OR
                lastname <> @lname OR
                middlename <> @mname OR
                employeeID <> @employeeID OR
                address <> @address OR
                suffix <> @suffix OR
                contactNumber <> @contact OR
                gender <> @gender OR
                position <> @position OR (position IS NULL AND @position IS NOT NULL)
            )"

            Dim updateParameters As MySqlParameter() = {
                New MySqlParameter("@fname", txtfirstname.Text),
                New MySqlParameter("@lname", txtlastname.Text),
                New MySqlParameter("@mname", txtmiddlename.Text),
                New MySqlParameter("@employeeID", txtteacherID.Text),
                New MySqlParameter("@address", txtaddress.Text),
                New MySqlParameter("@contact", txtcontactNumber.Text),
                New MySqlParameter("@position", If(cmbposition.SelectedItem IsNot Nothing, cmbposition.SelectedItem.ToString(), "")),
                New MySqlParameter("@suffix", cmbsuffixes.Text),
                New MySqlParameter("@gender", If(male.Checked, "Male", If(female.Checked, "Female", "Unknown"))),
                New MySqlParameter("@ID", thisID)
            }

            Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

            If rowsAffected > 0 Then
                MessageBox.Show($"Successfully updated into {cmbposition.SelectedItem}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                UpdateTeacherID()
                ReloadData()
                thisID = 0
                Me.Close()
            ElseIf rowsAffected = 0 Then
                MessageBox.Show("No changes detected. Update canceled.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                'MessageBox.Show("An error occurred while updating.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            'MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub


    Public Sub UpdateTeacherID()
        Dim updateQuery As String = "
            UPDATE tbl_users
            SET
                employeeID = @employeeID
            WHERE
                ID = @ID
                AND (
                    employeeID <> @employeeID)"
        Dim updateParameters As MySqlParameter() = {
            New MySqlParameter("@employeeID", txtteacherID.Text),
            New MySqlParameter("@ID", thisID)
        }

        Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)
    End Sub

    Public Function DeleteUser(ID As Integer) As Boolean
        Dim isDeleted As Boolean = False

        Try
            Using conn As New MySqlConnection(connectionstring)
                conn.Open()

                ' Check if the user is active
                Dim cmdCheckActive As New MySqlCommand("SELECT 1 FROM tbl_users WHERE UPPER(TRIM(status)) = 'ACTIVE' AND ID = @ID", conn)
                cmdCheckActive.Parameters.AddWithValue("@ID", ID)
                Dim result As Object = cmdCheckActive.ExecuteScalar()

                If result IsNot Nothing Then
                    ' If result is not Nothing, the user is active
                    Return False
                End If

                ' User is not active, so proceed with deletion
                Dim cmdDelete As New MySqlCommand("DELETE FROM tbl_users WHERE ID = @ID", conn)
                cmdDelete.Parameters.AddWithValue("@ID", ID)
                isDeleted = (cmdDelete.ExecuteNonQuery() > 0)
            End Using
        Catch ex As Exception
            ' Log the exception or handle it in a way appropriate to your application
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return isDeleted
    End Function


    Private Sub PopulatePositions()
        If cmbposition.Items.Count > 0 Then
            Return
        End If

        Dim currentSelection As String = cmbposition.SelectedItem?.ToString()

        cmbposition.Items.Clear()

        cmbposition.Items.Add("Staff")
        cmbposition.Items.Add("Teacher")

        If Not CheckAdmin() Then
            cmbposition.Items.Add("Admin")
        End If

        ' Restore the previous selection if it exists
        If Not String.IsNullOrEmpty(currentSelection) AndAlso cmbposition.Items.Contains(currentSelection) Then
            cmbposition.SelectedItem = currentSelection
        End If
    End Sub

    Private Sub cmbposition_Click(sender As Object, e As EventArgs) Handles cmbposition.Click
        ' Only call PopulatePositions when the items are not populated yet
        PopulatePositions()
    End Sub




    Private Function HasRelatedRecords(sectID As Integer) As Boolean
        Dim relatedTables As New List(Of String)

        Dim query As String = "
        SELECT TABLE_NAME, COLUMN_NAME 
        FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE 
        WHERE REFERENCED_TABLE_NAME = 'tbl_employee'
        AND REFERENCED_COLUMN_NAME = 'ID'"

        OpenConnection()
        Dim cmd As New MySqlCommand(query, connection)
        Dim reader As MySqlDataReader = cmd.ExecuteReader()

        While reader.Read()
            relatedTables.Add(reader("TABLE_NAME").ToString())
        End While

        reader.Close()
        CloseConnection()

        For Each tableName In relatedTables
            If ExistsInTable(tableName, sectID) Then
                Return True '
            End If
        Next

        Return False
    End Function

    Private Function ExistsInTable(tableName As String, ID As Integer) As Boolean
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
            Dim query As String = "SELECT COUNT(*) FROM " & tableName & " WHERE ID = @ID AND status = 'Active'"

            OpenConnection()
            cmd = New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@ID", ID)

            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            CloseConnection()

            Return count > 0
        End If

        Return False
    End Function
    Private Sub female_CheckedChanged(sender As Object, e As EventArgs) Handles female.CheckedChanged
        If female.Checked Then
            cmbsuffixes.Text = ""
            cmbsuffixes.Enabled = False
        Else
            cmbsuffixes.Enabled = True
        End If
    End Sub
End Class