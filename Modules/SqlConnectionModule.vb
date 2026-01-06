Imports MySql.Data.MySqlClient

Module SqlConnectionModule
    Public connectionstring As String = My.Settings.connStr
    Public connection As New MySqlConnection(connectionstring)

    Public Sub OpenConnection()
        Try
            If connection Is Nothing Then
                connection = New MySqlConnection(connectionstring)
            End If

            If connection.State = ConnectionState.Closed Then
                connection.Open()
            End If
        Catch ex As Exception
            MessageBox.Show("Error opening connection: " & ex.Message)
        End Try
    End Sub

    Public Sub CloseConnection()
        Try
            If connection IsNot Nothing AndAlso connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Error closing connection: " & ex.Message)
        End Try
    End Sub


    Public Function ExecuteInsertQuery(ByVal query As String, ByVal ParamArray parameters As MySqlParameter()) As Boolean
        Try
            OpenConnection()
            Using cmd As New MySqlCommand(query, connection)
                ' Add parameters directly to the command
                cmd.Parameters.AddRange(parameters)
                cmd.ExecuteNonQuery()
            End Using
            Return True
        Catch ex As Exception
            MessageBox.Show($"Error executing query: {ex.Message}")
            Return False
        End Try
    End Function

    Public Function ExecuteDeleteQuery(ByVal tableName As String, ByVal condition As String, ByVal parameters As MySqlParameter()) As Boolean
        Try
            OpenConnection()

            ' Build the DELETE query
            Dim query As String = $"DELETE FROM {tableName} WHERE {condition}"

            ' Prepare the command
            Using cmd As New MySqlCommand(query, connection)
                ' Add parameters for the WHERE clause
                cmd.Parameters.AddRange(parameters)

                ' Execute the query
                cmd.ExecuteNonQuery()
            End Using

            Return True
        Catch ex As Exception
            MessageBox.Show($"Error executing DELETE query: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            CloseConnection()
        End Try
    End Function

    Public Function ExecuteUpdateQuery(ByVal query As String, ByVal parameters As MySqlParameter()) As Integer
        Try
            OpenConnection()

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddRange(parameters)
                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                Return rowsAffected
            End Using

        Catch ex As Exception
            MessageBox.Show($"Error executing UPDATE query: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return -1
        Finally
            CloseConnection()
        End Try
    End Function

    Public Sub PopulateDataGridView(ByVal query As String, ByVal connection As MySqlConnection, ByVal dataGridView As DataGridView, Optional ByVal hiddenColumns As String() = Nothing)
        Try
            Dim command As New MySqlCommand(query, connection)
            Dim adapter As New MySqlDataAdapter(command)
            Dim dataTable As New DataTable
            adapter.Fill(dataTable)
            dataGridView.DataSource = dataTable

            If hiddenColumns IsNot Nothing Then
                For Each columnName In hiddenColumns
                    If dataGridView.Columns.Contains(columnName) Then
                        dataGridView.Columns(columnName).Visible = False
                    End If
                Next
            End If
        Catch ex As Exception
            MessageBox.Show("An error occurred while populating the DataGridView: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub BindComboBox(comboBox As ComboBox, query As String, displayMember As String, valueMember As String)
        Try
            OpenConnection()
            Dim adapter As New MySqlDataAdapter(query, connection)
            Dim dt As New DataTable
            adapter.Fill(dt)

            comboBox.DataSource = dt
            comboBox.DisplayMember = displayMember
            comboBox.ValueMember = valueMember
        Catch ex As Exception
            MessageBox.Show("Error binding ComboBox: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    Public Function ExecuteScalarQuery(query As String, ParamArray parameters() As MySqlParameter) As Object
        Dim result As Object = Nothing

        Try
            OpenConnection() ' Ensure the connection is open
            Using cmd As New MySqlCommand(query, connection)
                If parameters IsNot Nothing Then
                    cmd.Parameters.AddRange(parameters)
                End If
                result = cmd.ExecuteScalar() ' Returns a single value
            End Using
        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection() ' Ensure connection is closed after execution
        End Try

        Return result
    End Function

    Public Sub LogoutUser(userID As Integer)
        Try
            OpenConnection()
            Dim cmd As New MySqlCommand("UPDATE tbl_users SET is_logged_in = 0 WHERE userID = @userID", connection)
            cmd.Parameters.AddWithValue("@userID", userID)
            cmd.ExecuteNonQuery()
        Catch ex As Exception
            MessageBox.Show("Logout error: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub

End Module
