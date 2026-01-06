Imports MySql.Data.MySqlClient
Public Class usermpanel
    Dim txtboxpositions As New TextBox
    Public userID As Integer

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtemployeeID.TextChanged, txtemployeeName.TextChanged, txtpassword.TextChanged, txtusername.TextChanged
        NotAllowed(sender)
    End Sub

    Private Sub usermpanel_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtpassword.PasswordChar = "•"
        Guna2HtmlLabel1.Text = "UserName :"
        Guna2HtmlLabel2.Text = "Password:"
        Guna2HtmlLabel3.Text = "Employee ID :"
        Guna2HtmlLabel5.Text = "Name :"
        Guna2HtmlLabel4.Text = "Show Password "
        Employee()
        txtusername.MaxLength = 50
        txtpassword.MaxLength = 50
    End Sub
    Private Sub ReloadData()
        For Each ctrl As Control In Form1.MainPanel.Controls
            If TypeOf ctrl Is usermanagementpanelvb Then
                Dim panel As usermanagementpanelvb = CType(ctrl, usermanagementpanelvb)
                panel.DisplayUsers()
                Exit For
            End If
        Next
        txtpassword.Text = " "
        txtusername.Text = " "
        txtemployeeName.Text = " "
    End Sub
    Public Sub Employee()
        Dim cmd As New MySqlCommand("SELECT ID,position, employeeID FROM tbl_employee WHERE status = 'Active' ORDER BY employeeID ASC", connection)

        Try
            OpenConnection()
            Dim reader As MySqlDataReader = cmd.ExecuteReader()
            Dim suggestions As New AutoCompleteStringCollection()

            While reader.Read()
                suggestions.Add(reader("employeeID").ToString())
            End While

            txtemployeeID.AutoCompleteMode = AutoCompleteMode.SuggestAppend
            txtemployeeID.AutoCompleteSource = AutoCompleteSource.CustomSource
            txtemployeeID.AutoCompleteCustomSource = suggestions

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub



    Private Sub txtemployeeID_TextChanged(sender As Object, e As EventArgs) Handles txtemployeeID.TextChanged

        Dim query As String = "SELECT ID, position, CONCAT(firstname, ' ', middlename, ' ', lastname) AS 'Employee Name' FROM tbl_employee WHERE employeeID = @employeeID"
        Dim cmd As New MySqlCommand(query, connection)
        cmd.Parameters.AddWithValue("@employeeID", txtemployeeID.Text.Trim())

        Try
            OpenConnection()
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                txtemployeeName.Text = reader("Employee Name").ToString()
                txtboxpositions.Text = reader("position").ToString()
            Else
                txtemployeeName.Text = ""
                txtboxpositions.Text = ""
            End If

            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrWhiteSpace(txtemployeeID.Text) OrElse
       String.IsNullOrWhiteSpace(txtusername.Text) OrElse
       String.IsNullOrWhiteSpace(txtpassword.Text) Then
            MessageBox.Show("Please fill in all required fields before updating.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using conn As New MySqlConnection(connectionstring)
                conn.Open()

                Dim selectedEmployeeID As String = txtemployeeID.Text.Trim()

                Dim getEmployeeCmd As New MySqlCommand("SELECT ID, position FROM tbl_employee WHERE employeeID = @employeeID", conn)
                getEmployeeCmd.Parameters.AddWithValue("@employeeID", selectedEmployeeID)
                Dim reader As MySqlDataReader = getEmployeeCmd.ExecuteReader()

                If Not reader.Read() Then
                    MessageBox.Show("Employee not found. Please enter a valid Employee ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    reader.Close()
                    Return
                End If

                Dim selectedID As Integer = Convert.ToInt32(reader("ID"))
                Dim position As String = reader("position").ToString()
                reader.Close()

                ' Check if the position is "Admin"
                If position = "Admin" Then
                    MessageBox.Show("This employee is already an admin. Just update the existing admin user to make this employee an admin.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                Dim checkEmployeeCmd As New MySqlCommand("SELECT COUNT(*) FROM tbl_users WHERE employeeID = @employeeID", conn)
                checkEmployeeCmd.Parameters.AddWithValue("@employeeID", selectedEmployeeID)
                If Convert.ToInt32(checkEmployeeCmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show($"The employeeID '{selectedEmployeeID}' already exists in the system.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                Dim checkCredentialsCmd As New MySqlCommand("SELECT COUNT(*) FROM tbl_users WHERE username = @username AND password = @password AND status = 'Active'", conn)
                checkCredentialsCmd.Parameters.AddWithValue("@username", txtusername.Text.Trim())
                checkCredentialsCmd.Parameters.AddWithValue("@password", txtpassword.Text.Trim())
                If Convert.ToInt32(checkCredentialsCmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show("The username and password combination already exists. Please choose different credentials.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                Dim insertCmd As New MySqlCommand("INSERT INTO tbl_users (userlevel, username, password, ID, employeeID, position, status) VALUES (@userlevel, @username, @password, @ID, @employeeID, @position, @status)", conn)
                insertCmd.Parameters.AddWithValue("@userlevel", position)
                insertCmd.Parameters.AddWithValue("@username", txtusername.Text.Trim())
                insertCmd.Parameters.AddWithValue("@password", txtpassword.Text.Trim())
                insertCmd.Parameters.AddWithValue("@ID", selectedID)
                insertCmd.Parameters.AddWithValue("@employeeID", selectedEmployeeID)
                insertCmd.Parameters.AddWithValue("@position", position)
                insertCmd.Parameters.AddWithValue("@status", "Active")

                If insertCmd.ExecuteNonQuery() > 0 Then
                    MessageBox.Show("New User has been Successfully Saved", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ReloadData()
                    txtusername.Text = ""
                    txtpassword.Text = ""
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        ' Validate required fields
        If String.IsNullOrWhiteSpace(txtemployeeID.Text) OrElse
       String.IsNullOrWhiteSpace(txtusername.Text) OrElse
       String.IsNullOrWhiteSpace(txtpassword.Text) Then
            MessageBox.Show("Please fill in all required fields before updating.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selectedEmployeeID As String = txtemployeeID.Text.Trim()
        Dim position As String = ""
        Dim selectedID As Integer
        Dim currentUserLevel As String = ""

        Try
            ' Get employee info
            Using conn As New MySqlConnection(connectionstring)
                conn.Open()
                Using getEmployeeCmd As New MySqlCommand("SELECT ID, position FROM tbl_employee WHERE employeeID = @employeeID", conn)
                    getEmployeeCmd.Parameters.AddWithValue("@employeeID", selectedEmployeeID)
                    Using reader As MySqlDataReader = getEmployeeCmd.ExecuteReader()
                        If reader.Read() Then
                            selectedID = Convert.ToInt32(reader("ID"))
                            position = reader("position").ToString()
                        Else
                            MessageBox.Show("Employee not found. Please enter a valid Employee ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Return
                        End If
                    End Using
                End Using
            End Using

            ' Get current user level from tbl_users
            Using conn2 As New MySqlConnection(connectionstring)
                conn2.Open()
                Using cmdCurrent As New MySqlCommand("SELECT userlevel FROM tbl_users WHERE userID = @userID", conn2)
                    cmdCurrent.Parameters.AddWithValue("@userID", userID)
                    Dim result = cmdCurrent.ExecuteScalar()
                    If result IsNot Nothing Then
                        currentUserLevel = result.ToString()
                    End If
                End Using
            End Using

            ' If user is not currently admin, and you're trying to promote them to admin,
            ' then check if another admin already exists
            If currentUserLevel.ToLower() <> "admin" AndAlso position.ToLower() = "admin" Then
                Using connCheck As New MySqlConnection(connectionstring)
                    connCheck.Open()
                    Using cmdCheck As New MySqlCommand("SELECT COUNT(*) FROM tbl_users WHERE userlevel = 'admin' AND userID <> @currentUserID", connCheck)
                        cmdCheck.Parameters.AddWithValue("@currentUserID", userID)
                        Dim count As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())
                        If count > 0 Then
                            MessageBox.Show("There is already an admin account in the system. Only one admin is allowed.", "Admin Exists", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Return
                        End If
                    End Using
                End Using
            End If

            ' Update query
            Dim updateQuery As String = "UPDATE tbl_users SET 
                                        userlevel = @userlevel, 
                                        username = @username, 
                                        password = @password, 
                                        employeeID = @employeeID, 
                                        position = @position, 
                                        status = @status,
                                        ID = @iID
                                     WHERE userID = @ID"

            Dim parameters As MySqlParameter() = {
            New MySqlParameter("@userlevel", position),
            New MySqlParameter("@username", txtusername.Text.Trim()),
            New MySqlParameter("@password", txtpassword.Text.Trim()),
            New MySqlParameter("@employeeID", selectedEmployeeID),
            New MySqlParameter("@position", position),
            New MySqlParameter("@status", "Active"),
            New MySqlParameter("@iID", selectedID),
            New MySqlParameter("@ID", userID)
        }

            Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, parameters)

            If rowsAffected > 0 Then
                MessageBox.Show("User details have been successfully updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ReloadData()
                txtusername.Text = ""
                txtpassword.Text = ""
                Me.Close()
            Else
                MessageBox.Show("No changes were made.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub




    Public Function IsAdmin(ID As Integer) As Boolean
        Try
            Dim query As String = "SELECT userlevel FROM tbl_users WHERE ID = @id"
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


    Private Sub txtemployeeID_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtemployeeID.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub txtemployeeID_Leave(sender As Object, e As EventArgs) Handles txtemployeeID.Leave
        ValidatesInputNumber(txtemployeeID)
    End Sub

    Private Sub txtpassword_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtpassword.KeyPress
        If e.KeyChar = " "c Then
            e.Handled = True
        End If
    End Sub

    Private Sub KeyPress_TextChanged(sender As Object, e As KeyPressEventArgs) Handles txtusername.KeyPress
        If e.KeyChar = " "c Then
            e.Handled = True
        End If
    End Sub

    Private Sub tglshowpassword_CheckedChanged(sender As Object, e As EventArgs) Handles tglshowpassword.CheckedChanged
        If tglshowpassword.Checked = True Then
            txtpassword.PasswordChar = ""
        Else
            txtpassword.PasswordChar = "•"
        End If
    End Sub
End Class