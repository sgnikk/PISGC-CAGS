Imports MySql.Data.MySqlClient
Imports System.Text.RegularExpressions

Module ValidationsModule
    Public Sub ValidateInputLetters(textBox As Guna.UI2.WinForms.Guna2TextBox)
        Dim regex As New System.Text.RegularExpressions.Regex("[^a-zA-Z ]")
        textBox.Text = regex.Replace(textBox.Text, "")
        textBox.SelectionStart = textBox.Text.Length
    End Sub

    Public Sub HandleKeyPress(sender As Object, e As KeyPressEventArgs)
        If Not Char.IsLetter(e.KeyChar) And Not Char.IsControl(e.KeyChar) And e.KeyChar <> " "c Then
            e.Handled = True
        End If
    End Sub


    Public Sub ValidatesInputNumber(textBox As Guna.UI2.WinForms.Guna2TextBox)
        Dim regex As New System.Text.RegularExpressions.Regex("[^0-9\s-]")
        textBox.Text = regex.Replace(textBox.Text, "")
        textBox.SelectionStart = textBox.Text.Length
    End Sub

    Public Sub HandleKeyPressNumbers(sender As Object, e As KeyPressEventArgs)
        If Not Char.IsDigit(e.KeyChar) And Not Char.IsControl(e.KeyChar) And e.KeyChar <> " "c And e.KeyChar <> "-"c Then
            e.Handled = True
        End If
    End Sub

    Public Function PreventUpdate() As Boolean
        Dim currentDate As Date = Date.Now.Date
        Try
            If connection.State = ConnectionState.Closed Then OpenConnection()

            Dim query As String = "SELECT COUNT(*) FROM tbl_schoolyr WHERE startyr <= @currentDate AND endyr >= @currentDate AND status = 'Active'"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.Add("@currentDate", MySqlDbType.Date).Value = currentDate
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using

        Catch ex As Exception
            ' Consider logging ex.Message
        Finally
            If connection.State = ConnectionState.Open Then connection.Close()
        End Try

        Return False
    End Function

    Public Function IsAllowedToUpdateOrDeactivate() As Boolean
        Dim currentDate As Date = Date.Now.Date
        Try
            If connection.State = ConnectionState.Closed Then OpenConnection()

            Dim query As String = "SELECT COUNT(*) FROM tbl_schoolyr WHERE endyr < @currentDate AND status = 'Active'"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.Add("@currentDate", MySqlDbType.Date).Value = currentDate
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using

        Catch ex As Exception
            ' Consider logging ex.Message
        Finally
            If connection.State = ConnectionState.Open Then connection.Close()
        End Try

        Return False
    End Function


    Public Function HasSchoolYearStarted() As Boolean
        Dim currentDate As Date = Date.Now.Date
        Try
            If connection.State = ConnectionState.Closed Then OpenConnection()

            ' Query to check if the school year has started (startyr <= current date)
            Dim query As String = "SELECT COUNT(*) FROM tbl_schoolyr WHERE startyr <= @currentDate AND status = 'Active'"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.Add("@currentDate", MySqlDbType.Date).Value = currentDate
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                Return count > 0
            End Using
        Catch ex As Exception
            ' Handle any exceptions as needed
        End Try

        Return False
    End Function


    Public Sub NotAllowed(sender As Object)
        Try
            If String.IsNullOrEmpty(sender.Text) Then
                sender.Clear()
                Exit Sub
            End If

            Dim inputValue As String = sender.Text

            If Regex.IsMatch(inputValue, "[^a-zA-Z0-9\p{P}\s]") Then
                sender.Text = inputValue.Substring(0, inputValue.Length - 1)
                sender.SelectionStart = sender.Text.Length
                Exit Sub
            End If

            If Not Regex.IsMatch(inputValue, "^[a-zA-Z0-9][a-zA-Z0-9\s]*$") Then
                sender.Text = inputValue.Substring(0, inputValue.Length - 1)
                sender.SelectionStart = sender.Text.Length
            End If

        Catch ex As Exception
            Logger.Logger(ex)
        End Try
    End Sub



    Public Class Logger
        Public Shared Sub Logger(ex As Exception)
            Console.WriteLine("Exception: " & ex.Message)
        End Sub
    End Class

End Module
