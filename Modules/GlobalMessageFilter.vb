Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Public Class GlobalMessageFilter
    Implements IMessageFilter

    Public Function PreFilterMessage(ByRef m As Message) As Boolean Implements IMessageFilter.PreFilterMessage
        If m.Msg = &H201 OrElse m.Msg = &H203 Then
            If Not IsUserActive() Then
                MessageBox.Show("Your account is Inactive. Access blocked.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Application.Exit()
                Return True
            End If
        End If
        Return False
    End Function

    Public Function IsUserActive() As Boolean
        Try
            OpenConnection()

            Dim query As String = "SELECT status, userID FROM tbl_users WHERE BINARY userID = @userID"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@userID", SessionManager.CurrentUserID)

                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.HasRows Then
                        reader.Read()
                        Dim status As String = reader("status").ToString().Trim()
                        Dim userID As Integer = Convert.ToInt32(reader("userID"))

                        If status.Equals("Active", StringComparison.OrdinalIgnoreCase) Then
                            Return True
                        Else
                            reader.Close()
                            UpdateUserStatus()
                        End If
                    Else
                        'MessageBox.Show("User not found or inactive.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return False
                    End If
                End Using
            End Using
        Catch ex As MySqlException
            'MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            'MessageBox.Show("Unexpected error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try

        Return False
    End Function

    Private Sub UpdateUserStatus()
        Try
            OpenConnection()

            Dim query As String = "UPDATE tbl_users SET is_logged_in = @status WHERE userID = @userID"
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@status", False)
                cmd.Parameters.AddWithValue("@userID", SessionManager.CurrentUserID)

                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            'MessageBox.Show("Error updating user status: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub



End Class
