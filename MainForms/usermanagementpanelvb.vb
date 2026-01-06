Imports MySql.Data.MySqlClient

Public Class usermanagementpanelvb


    Private Shared rnd As New Random()

    Private passwordMasks As New Dictionary(Of Integer, String)()

    Private Sub usermanagementpanelvb_Load(sender As Object, e As EventArgs) Handles Me.Load
        DisplayUsers()
        Dim button As New DataGridViewButtonColumn()
        button.HeaderText = "Action"
        button.Name = "Action"
        button.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        button.Width = 150
        button.UseColumnTextForButtonValue = False
        gdvaccount.Columns.Add(button)
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        usermpanel.btnUpdate.Visible = False
        usermpanel.btnSave.Visible = True
        usermpanel.Show()
    End Sub
    Public Function IsAdmin(ID As Integer) As Boolean
        Try
            Dim query As String = "SELECT userlevel FROM tbl_users WHERE userID = @id"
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
    Private Sub gdvaccount_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles gdvaccount.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= gdvaccount.Rows.Count Then Exit Sub
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub

        Dim selectedrow = gdvaccount.Rows(e.RowIndex)
        Dim columnName As String = gdvaccount.Columns(e.ColumnIndex).Name

        Dim userID As Integer = If(IsDBNull(selectedrow.Cells("userID").Value), 0, CInt(selectedrow.Cells("userID").Value))
        Dim Username As String = If(IsDBNull(selectedrow.Cells("Username").Value), String.Empty, selectedrow.Cells("Username").Value.ToString())
        Dim Password As String = If(IsDBNull(selectedrow.Cells("Password").Value), String.Empty, selectedrow.Cells("Password").Value.ToString())
        Dim employeeID As String = If(IsDBNull(selectedrow.Cells("Employee ID").Value), String.Empty, selectedrow.Cells("Employee ID").Value.ToString())

        If columnName = "Action" Then
            Dim buttonText As String = selectedrow.Cells("Action").Value.ToString()
            If buttonText = "Deactivate" Then
                If IsAdmin(userID) Then
                    MessageBox.Show("Admin User are not allowed to deactivate.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                If MessageBox.Show("Are you sure you want to deactivate this user?", "Confirm Deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    ExecuteUpdateQuery("UPDATE tbl_users SET status = @updateValue WHERE userID = @conditionValue",
                        New MySqlParameter() {New MySqlParameter("@updateValue", "Inactive"), New MySqlParameter("@conditionValue", userID)})
                    MessageBox.Show($"{employeeID} successfully deactivated")
                    DisplayUsers()
                End If
            ElseIf buttonText = "Activate" Then
                If MessageBox.Show("Are you sure you want to activate this user?", "Confirm Activation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    ExecuteUpdateQuery("UPDATE tbl_users SET status = @updateValue WHERE userID = @conditionValue",
                        New MySqlParameter() {New MySqlParameter("@updateValue", "Active"), New MySqlParameter("@conditionValue", userID)})
                    MessageBox.Show($"{employeeID} successfully activated")
                    DisplayUsers()
                End If
            End If
            Exit Sub
        End If

        If userID > 0 Then
            usermpanel.userID = userID
            usermpanel.txtemployeeID.Text = employeeID
            usermpanel.txtpassword.Text = Password
            usermpanel.txtusername.Text = Username
            usermpanel.btnUpdate.Visible = True
            usermpanel.btnSave.Visible = False
            usermpanel.Label1.Visible = False
            usermpanel.Show()
        End If
    End Sub

    Public Sub DisplayUsers()
        Dim query As String = "
    SELECT
        u.userID,
        u.employeeID AS 'Employee ID',
        CONCAT(t.firstname,' ',t.middlename,' ',t.lastname,' ',t.suffix) AS 'Employee Name',
        u.username AS 'Username',
        u.password AS 'Password',
        u.userlevel AS 'User Level',
        t.ID,
        u.position AS 'Position',
        u.status AS 'Status'
    FROM tbl_users u
    LEFT JOIN tbl_employee t ON u.ID = t.ID"

        Dim hidecolumns As String() = {"userID", "ID", "Position"}
        PopulateDataGridView(query, connection, gdvaccount, hidecolumns)
        AddHandler gdvaccount.DataError, AddressOf gdvaccount_DataError
        AddHandler gdvaccount.DataBindingComplete, AddressOf gdvaccount_DataBindingComplete
        For Each row As DataGridViewRow In gdvaccount.Rows
            For Each cell As DataGridViewCell In row.Cells
                If cell.Value Is DBNull.Value OrElse cell.Value Is Nothing Then
                    If cell.OwningColumn.ValueType Is GetType(String) Then
                        cell.Value = "N/A"
                    End If
                End If
            Next
        Next

    End Sub


    Private Sub gdvaccount_DataError(sender As Object, e As DataGridViewDataErrorEventArgs)
        ' Prevent crashing due to data type conversion issues
        e.ThrowException = False
    End Sub

    Private Sub gdvaccount_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs)
        For Each row As DataGridViewRow In gdvaccount.Rows
            SetActionButtonText(row)
        Next
    End Sub


    Private Sub SetActionButtonText(ByVal row As DataGridViewRow)
        Dim status As String = row.Cells("Status").Value.ToString()
        If status = "Active" Then
            row.Cells("Action").Value = "Deactivate"
        ElseIf status = "Inactive" Then
            row.Cells("Action").Value = "Activate"
        Else
            row.Cells("Action").Value = "N/A"
        End If
    End Sub

    Private Sub gdvaccount_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles gdvaccount.CellFormatting
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Exit Sub

        If gdvaccount.Columns(e.ColumnIndex).Name = "Password" AndAlso e.Value IsNot Nothing Then
            e.Value = String.Empty
            e.FormattingApplied = True
        End If
    End Sub


End Class
