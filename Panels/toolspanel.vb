Imports MySql.Data.MySqlClient
Imports System.Text.RegularExpressions
Imports Guna.UI2.WinForms

Public Class toolspanel

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtipaddress.TextChanged, Guna2TextBox1.TextChanged, Guna2TextBox2.TextChanged
        Dim textBox As Guna2TextBox = DirectCast(sender, Guna2TextBox)
        Dim pattern As String = "[^a-zA-Z0-9\p{P}\s]"
        Dim cleanText As String = Regex.Replace(textBox.Text, pattern, "")

        ' Prevent cursor jump to end
        Dim selectionStart As Integer = textBox.SelectionStart
        textBox.Text = cleanText
        textBox.SelectionStart = Math.Min(selectionStart, textBox.Text.Length)
    End Sub




    Private Sub toolspanel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        GetReaders(cmbReaders)
        LoadMessageTemplates()
        LoadActiveIP()
        cmbtemplate.Items.Add("{guardian}")
        cmbtemplate.Items.Add("{time}")
        cmbtemplate.Items.Add("{subject}")
        cmbtemplate.Items.Add("{greeting}")

        cmbtemplatelogout.Items.Add("{guardian}")
        cmbtemplatelogout.Items.Add("{time}")
        cmbtemplatelogout.Items.Add("{subject}")
        cmbtemplatelogout.Items.Add("{greeting}")

        txtipaddress.MaxLength = 15
        Guna2HtmlLabel1.Text = "For Log In Message"
        Guna2HtmlLabel2.Text = "For Log Out Message"
        Guna2HtmlLabel5.Text = "Fingerprint:"
        Guna2HtmlLabel3.Text = "IP Address:"
        Guna2HtmlLabel4.Text = "SMS:"
    End Sub

    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles Guna2Button3.Click
        selectedreader = readercol(cmbReaders.SelectedIndex)
        AssignSelectedToCurrentReader()
        If selectedreader IsNot Nothing Then
            MsgBox("FingerPrint Reader is Successfully Connected")
        Else
            MsgBox("Cannot Connect The FingerPrint Reader")
        End If
    End Sub
    'Private Sub btnRefresh_Click(sender As Object, e As EventArgs)
    '    AssignSelectedToCurrentReader()
    '    GetReaders(cmbReaders)
    'End Sub
    Public Sub LoadMessageTemplates()
        Guna2TextBox1.Multiline = True
        Guna2TextBox2.Multiline = True

        Try
            OpenConnection()
            Dim cmd As New MySqlCommand("SELECT template_text FROM tbl_messages WHERE template_name = 'Login Notification'", connection)
            Dim loginTemplate As Object = cmd.ExecuteScalar()

            cmd.CommandText = "SELECT template_text FROM tbl_messages WHERE template_name = 'Logout Notification'"
            Dim logoutTemplate As Object = cmd.ExecuteScalar()

            If loginTemplate IsNot Nothing Then
                Guna2TextBox1.Text = loginTemplate.ToString()
            End If

            If logoutTemplate IsNot Nothing Then
                Guna2TextBox2.Text = logoutTemplate.ToString()
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading templates: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub


    '' Prevent deleting placeholders in Guna2TextBox1
    'Private Sub Guna2TextBox1_KeyDown(sender As Object, e As KeyEventArgs)
    '    PreventPlaceholderDeletion(Guna2TextBox1, e)
    'End Sub

    '' Prevent deleting placeholders in Guna2TextBox2
    'Private Sub Guna2TextBox2_KeyDown(sender As Object, e As KeyEventArgs)
    '    PreventPlaceholderDeletion(Guna2TextBox2, e)
    'End Sub

    '' Function to prevent deletion of placeholders
    'Private Sub PreventPlaceholderDeletion(txtBox As Guna.UI2.WinForms.Guna2TextBox, e As KeyEventArgs)
    '    Dim cursorPos As Integer = txtBox.SelectionStart
    '    Dim currentText As String = txtBox.Text

    '    ' Find all placeholders
    '    Dim matches As MatchCollection = Regex.Matches(currentText, "\{.*?\}")

    '    ' Check if the user is trying to delete a character inside a placeholder
    '    For Each match As Match In matches
    '        Dim startIndex As Integer = match.Index
    '        Dim endIndex As Integer = startIndex + match.Length

    '        ' Prevent backspace from deleting within placeholder
    '        If e.KeyCode = Keys.Back AndAlso cursorPos > startIndex AndAlso cursorPos <= endIndex Then
    '            e.SuppressKeyPress = True
    '            Exit Sub
    '        End If

    '        ' Prevent delete key from deleting within placeholder
    '        If e.KeyCode = Keys.Delete AndAlso cursorPos >= startIndex AndAlso cursorPos < endIndex Then
    '            e.SuppressKeyPress = True
    '            Exit Sub
    '        End If
    '    Next
    'End Sub

    'Private Function ContainsRequiredPlaceholders(message As String, ParamArray placeholders() As String) As Boolean
    '    For Each placeholder In placeholders
    '        If Not Regex.IsMatch(message, "\{" & placeholder & "\}") Then
    '            Return False
    '        End If
    '    Next
    '    Return True
    'End Function

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Try
            Dim newIP As String = txtipaddress.Text.Trim()

            OpenConnection()

            Dim cmdCheck As New MySqlCommand("SELECT COUNT(*) FROM tbl_api WHERE status = 'Active'", connection)
            Dim existingActiveCount As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())

            If existingActiveCount > 0 Then
                Dim cmdUpdate As New MySqlCommand("UPDATE tbl_api SET ip = @ip WHERE status = 'Active'", connection)
                cmdUpdate.Parameters.AddWithValue("@ip", newIP)
                cmdUpdate.ExecuteNonQuery()
            Else
                Dim cmdInsert As New MySqlCommand("INSERT INTO tbl_api (ip, status) VALUES (@ip, 'Active')", connection)
                cmdInsert.Parameters.AddWithValue("@ip", newIP)
                cmdInsert.ExecuteNonQuery()
            End If

            MessageBox.Show("Active IP successfully saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error updating IP: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Sub Guna2TextBox3_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtipaddress.KeyPress
        Dim regex As New Regex("^[0-9.]+$")

        If e.KeyChar = ControlChars.Back Then
            Exit Sub
        End If

        If Not regex.IsMatch(e.KeyChar.ToString()) Then
            e.Handled = True
        End If
    End Sub


    Public Sub LoadActiveIP()
        Try
            OpenConnection()
            Dim cmd As New MySqlCommand("SELECT ip FROM tbl_api WHERE status = 'Active' LIMIT 1", connection)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                txtipaddress.Text = reader("ip").ToString()
            End If

            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error retrieving IP: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Sub cmbtemplate_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbtemplate.SelectedIndexChanged
        Dim selectedText As String = cmbtemplate.SelectedItem.ToString()

        If selectedText = "{guardian}" OrElse selectedText = "{time}" OrElse selectedText = "{subject}" OrElse selectedText = "{greeting}" Then
            Guna2TextBox1.Text &= selectedText
        End If
    End Sub

    Private Sub cmbtemplatelogout_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbtemplatelogout.SelectedIndexChanged
        Dim selectedText As String = cmbtemplatelogout.SelectedItem.ToString()

        If selectedText = "{guardian}" OrElse selectedText = "{time}" OrElse selectedText = "{subject}" OrElse selectedText = "{greeting}" Then
            Guna2TextBox2.Text &= selectedText
        End If
    End Sub

    Private Sub Guna2Button1_Click_1(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Dim newLoginMessage As String = Guna2TextBox1.Text
        Dim newLogoutMessage As String = Guna2TextBox2.Text

        Try
            OpenConnection()
            Dim cmd As New MySqlCommand("UPDATE tbl_messages SET template_text = @text WHERE template_name = @name", connection)

            ' Update Login Notification
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@text", newLoginMessage)
            cmd.Parameters.AddWithValue("@name", "Login Notification")
            cmd.ExecuteNonQuery()

            ' Update Logout Notification
            cmd.Parameters.Clear()
            cmd.Parameters.AddWithValue("@text", newLogoutMessage)
            cmd.Parameters.AddWithValue("@name", "Logout Notification")
            cmd.ExecuteNonQuery()

            MessageBox.Show("Message templates successfully saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error updating templates: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub
End Class