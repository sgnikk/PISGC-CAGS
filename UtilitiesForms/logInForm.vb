Imports MySql.Data.MySqlClient

Public Class logInForm

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtpassword.TextChanged, txtusername.TextChanged
        NotAllowed(sender)

    End Sub
    Private Sub logInForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtpassword.PasswordChar = "•"

        Label3.Text = "Password :"
        Label2.Text = "Username : "
        Guna2HtmlLabel2.Text = "Show Password"
        If Not CheckIfUserExist() Then
            Me.Hide()
            Dim defaultForm As New DefaultUserForm()
            defaultForm.ShowDialog()
            Return
        End If
        GetFirstAuditDate()
    End Sub

    Public Function CheckIfUserExist() As Boolean
        Try
            OpenConnection()
            Dim query As String = "SELECT COUNT(*) FROM tbl_users WHERE position = 'Admin'"
            Using cmdcheck As New MySqlCommand(query, connection)
                Dim count As Integer = Convert.ToInt32(cmdcheck.ExecuteScalar())
                Return count > 0
            End Using
        Catch ex As Exception
            MessageBox.Show("Error checking user existence: " & ex.Message)
            Return False
        Finally
            CloseConnection()
        End Try
    End Function

    Private Sub logInForm_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnLogIn.PerformClick()
        End If
    End Sub

    Private Sub btnclose_Click(sender As Object, e As EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub

    Private Sub tglshowpassword_CheckedChanged(sender As Object, e As EventArgs) Handles tglshowpassword.CheckedChanged
        If tglshowpassword.Checked = True Then
            txtpassword.PasswordChar = ""
        Else
            txtpassword.PasswordChar = "•"
        End If
    End Sub

    Private Sub btnLogIn_Click(sender As Object, e As EventArgs) Handles btnLogIn.Click
        Try
            OpenConnection()

            Dim query As String = "
        SELECT
            u.userID,
            u.ID,
            u.username, 
            u.password, 
            u.position,
            u.is_logged_in
        FROM tbl_users u
        LEFT JOIN tbl_employee e ON u.employeeID = e.employeeID
        WHERE BINARY u.username = @username AND u.password = @password AND u.status = @status"

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@username", txtusername.Text)
                cmd.Parameters.AddWithValue("@password", txtpassword.Text)
                cmd.Parameters.AddWithValue("@status", "Active")

                Dim userID As Integer = 0
                Dim ID As Integer
                Dim position As String = String.Empty
                Dim isLoggedIn As Boolean = False

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.HasRows Then
                        reader.Read()
                        userID = Convert.ToInt32(reader("userID"))
                        ID = If(IsDBNull(reader("ID")), 0, Convert.ToInt32(reader("ID")))
                        position = reader("position").ToString()
                        isLoggedIn = Convert.ToBoolean(reader("is_logged_in"))
                        SessionManager.CurrentUsername = txtusername.Text
                        SessionManager.CurrentUserID = userID
                        SessionManager.CurrentPosition = position
                    Else
                        MessageBox.Show("Invalid username or password. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return
                    End If
                End Using

                Application.AddMessageFilter(New GlobalMessageFilter())

                If isLoggedIn Then
                    MessageBox.Show("This user is already logged in from another session.", "Login Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If

                Dim updateCmd As New MySqlCommand("UPDATE tbl_users SET is_logged_in = 1 WHERE userID = @userID", connection)
                updateCmd.Parameters.AddWithValue("@userID", userID)
                updateCmd.ExecuteNonQuery()

                ' Proceed based on role
                If position = "Teacher" Then
                    LogAuditTrail(userID, "Successfully Logged in as " & position)
                    teacherdashoard.TeacherID = ID
                    teacherdashoard.usersID = userID
                    teacherdashoard.btn.PerformClick()
                    teacherdashoard.Show()
                    toolspanel.Guna2TextBox1.Visible = False
                    toolspanel.Guna2TextBox2.Visible = False
                    toolspanel.Guna2Button1.Visible = False
                    toolspanel.Guna2Button2.Visible = False
                ElseIf position = "Admin" Then
                    Form1.AdminID = userID
                    Form1.btnToggle.PerformClick()
                    Form1.btn.PerformClick()
                    Form1.Show()
                    LogAuditTrail(userID, "Successfully Logged in as " & position)
                ElseIf position = "Staff" Then
                    Form1.StaffID = userID
                    Form1.Guna2Button9.Visible = False
                    MessageBox.Show(Form1.Guna2Button8.Location.ToString())

                    Form1.Guna2Button11.Visible = False
                    Form1.Guna2Button7.Location = New Point(2, 78)
                    Form1.Guna2Button1.Location = New Point(2, 113)
                    Form1.Guna2Button2.Location = New Point(2, 148)
                    Form1.Guna2Button3.Location = New Point(2, 183)
                    Form1.Guna2Button4.Location = New Point(2, 218)
                    Form1.Guna2Button5.Location = New Point(2, 253)
                    Form1.Guna2Button6.Location = New Point(2, 288)
                    Form1.Guna2Button12.Location = New Point(2, 323)


                    Form1.Guna2Button1.Location = New Point(2, 113)
                    Form1.Guna2Button1.Location = New Point(2, 113)
                    Form1.Guna2Button1.Location = New Point(2, 113)
                    Form1.Guna2Button1.Location = New Point(2, 113)
                    Me.Hide()
                    Form1.Show()
                    LogAuditTrail(userID, "Successfully Logged in as " & position)
                End If
            End Using
        Catch ex As MySqlException
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("An unexpected error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub



    Function GetFirstAuditDate() As Boolean
        Dim firstDate As Date = Date.MinValue
        Dim query As String = "SELECT MIN(Date) FROM tbl_audit"

        Try
            Using conn As New MySqlConnection(connectionstring)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot DBNull.Value AndAlso result IsNot Nothing Then
                        firstDate = Convert.ToDateTime(result).Date
                    End If
                End Using
            End Using
        Catch ex As Exception
            'MessageBox.Show("Error: " & ex.Message)
            Return False
        End Try

        Dim threeMonthsAgo As Date = Date.Today.AddMonths(-3)
        If firstDate <= threeMonthsAgo Then
            DeleteOldAuditRecords(threeMonthsAgo)
            Return True
        End If

        Return False
    End Function

    Sub DeleteOldAuditRecords(cutoffDate As Date)
        Dim query As String = "DELETE FROM tbl_audit WHERE Date <= @cutoffDate"

        Try
            Using conn As New MySqlConnection(connectionstring)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@cutoffDate", cutoffDate)
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            'MessageBox.Show("Error while deleting records: " & ex.Message)
        End Try
    End Sub



End Class