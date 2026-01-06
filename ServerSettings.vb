Imports MySql.Data.MySqlClient
Imports System.Text.RegularExpressions

Public Class ServerSettings
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Validate IP address format
        Dim ipPattern As String = "^\d{1,3}(\.\d{1,3}){3}$"
        If Not Regex.IsMatch(txthostname.Text.Trim(), ipPattern) Then
            MessageBox.Show("Invalid IP address format. Please enter a valid IP address (e.g., 192.168.0.1).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim constr As String = $"Server={txthostname.Text}; Port=3306; Database=pisgccags_db; Uid={txtusername.Text}; Pwd={txtpassword.Text};"
        Try
            Using conn As New MySqlConnection(constr)
                conn.Open()
                My.Settings.connStr = constr
                My.Settings.Save()
                logInForm.Show()
                Me.Hide()
            End Using
        Catch ex As Exception
            MessageBox.Show("Unable to connect to the server, please try again.", "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub ServerSettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Guna2HtmlLabel2.Text = "Hostname:"
        Guna2HtmlLabel1.Text = "Username:"
        Guna2HtmlLabel2.Text = "Password:"
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub
End Class
