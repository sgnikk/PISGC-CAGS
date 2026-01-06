Imports System.Text.RegularExpressions

Imports MySql.Data.MySqlClient

Public Class DefaultUserForm

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtemployeeID.TextChanged, txtpassword.TextChanged, txtusername.TextChanged
        NotAllowed(sender)
    End Sub
    Private Sub txtemployeeID_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtemployeeID.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub txtemployeeID_Leave(sender As Object, e As EventArgs) Handles txtemployeeID.Leave
        ValidatesInputNumber(txtemployeeID)
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim pattern As String = "\s+"
        If Regex.IsMatch(txtemployeeID.Text, pattern) Then
            MessageBox.Show("Employee ID must not contain spaces.")
            txtemployeeID.Focus()
            Return
        End If

        If Regex.IsMatch(txtusername.Text, pattern) Then
            MessageBox.Show("Username must not contain spaces.")
            txtusername.Focus()
            Return
        End If

        If Regex.IsMatch(txtpassword.Text, pattern) Then
            MessageBox.Show("Password must not contain spaces.")
            txtpassword.Focus()
            Return
        End If


        If txtemployeeID.Text = "" Then
            MessageBox.Show("Employee ID is required.", "Important", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtemployeeID.Text.Length <> 9 Then
            MessageBox.Show("Employee ID must have exactly 9 characters.", "Important", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtusername.Text = "" Then
            MessageBox.Show("Username is required.", "Important", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If txtpassword.Text = "" Then
            MessageBox.Show("Password is required.", "Important", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim insertedID As Integer = -1

        Try
            connection.Open()

            Dim insertQuery As String = "INSERT INTO tbl_employee 
            (employeeID, firstname, middlename, suffix, gender, address, contactNumber, status, position) 
            VALUES (@employeeID, @firstname, @middlename, @suffix, @gender, @address, @contactNumber, @status, @position)"

            Dim cmd As New MySqlCommand(insertQuery, connection)
            cmd.Parameters.AddWithValue("@employeeID", txtemployeeID.Text)
            cmd.Parameters.AddWithValue("@firstname", "")
            cmd.Parameters.AddWithValue("@middlename", "")
            cmd.Parameters.AddWithValue("@suffix", "")
            cmd.Parameters.AddWithValue("@gender", "")
            cmd.Parameters.AddWithValue("@address", "")
            cmd.Parameters.AddWithValue("@contactNumber", "")
            cmd.Parameters.AddWithValue("@status", "Active")
            cmd.Parameters.AddWithValue("@position", "Admin")
            cmd.ExecuteNonQuery()

            ' Get last inserted ID
            insertedID = CInt(cmd.LastInsertedId)

        Catch ex As Exception
            MessageBox.Show("Error inserting employee: " & ex.Message)
            Exit Sub
        Finally
            connection.Close()
        End Try

        ' Now insert into tbl_users
        Dim userInsertQuery As String = "INSERT INTO tbl_users 
        (ID, employeeID, username, password, userlevel, status, position) 
        VALUES (@ID, @employeeID, @username, @password, @userlevel, @status, @position)"

        Dim parameters As MySqlParameter() = {
        New MySqlParameter("@ID", insertedID),
        New MySqlParameter("@employeeID", txtemployeeID.Text),
        New MySqlParameter("@username", txtusername.Text.Trim),
        New MySqlParameter("@password", txtpassword.Text.Trim),
        New MySqlParameter("@userlevel", "Admin"),
        New MySqlParameter("@status", "Active"),
        New MySqlParameter("@position", "Admin")
    }

        If ExecuteInsertQuery(userInsertQuery, parameters) Then
            MessageBox.Show("Admin Account Successfully Created!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Clear fields
            txtpassword.Clear()
            txtemployeeID.Clear()
            txtusername.Clear()

            ' Redirect
            Me.Hide()
            Using form As New logInForm
                form.ShowDialog()
            End Using
        Else
            MessageBox.Show("Failed to insert user data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub


    Private Sub txtpassword_TextChanged(sender As Object, e As EventArgs) Handles txtpassword.TextChanged
        Dim cursorPosition As Integer = txtpassword.SelectionStart
        txtpassword.Text = txtpassword.Text.Replace(" ", "")

        If cursorPosition > txtpassword.Text.Length Then
            cursorPosition = txtpassword.Text.Length
        ElseIf cursorPosition < 0 Then
            cursorPosition = 0
        End If

        txtpassword.SelectionStart = cursorPosition
    End Sub

    Private Sub DefaultUserForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtemployeeID.Focus()
        txtpassword.PasswordChar = "•"
        Guna2HtmlLabel1.Text = "Username :"
        Guna2HtmlLabel2.Text = "Password :"
        Guna2HtmlLabel4.Text = "Show Password"
        Guna2HtmlLabel3.Text = "Employee ID:"
        txtemployeeID.MaxLength = 9
    End Sub

    Private Sub DefaultUserForm_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        txtemployeeID.Focus()
    End Sub

    Private Sub tglshowpassword_CheckedChanged(sender As Object, e As EventArgs) Handles tglshowpassword.CheckedChanged
        If tglshowpassword.Checked = True Then
            txtpassword.PasswordChar = ""
        Else
            txtpassword.PasswordChar = "•"
        End If
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close
    End Sub
End Class
