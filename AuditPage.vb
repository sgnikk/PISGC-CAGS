Imports MySql.Data.MySqlClient
Public Class AuditPage
    Private Sub AuditPage_Load(sender As Object, e As EventArgs) Handles Me.Load
        Audit()
    End Sub

    Public Sub Audit()
        Dim auditquery As String = "
        SELECT
            a.auditID,
            u.userID,
            CONCAT(u.Username,' - ',u.position) AS 'User',
            a.actions AS 'Actions',
            CONCAT(a.Date,' - ', DATE_FORMAT(a.Time, '%h:%i %p')) AS 'Date'
        FROM tbl_audit a
        JOIN tbl_users u ON a.userID = u.userID
        ORDER BY a.Date ASC, a.Time ASC"
        Dim hiddenColumns As String() = {"auditID", "userID"}
        PopulateDataGridView(auditquery, connection, dgvaudit, hiddenColumns)
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim auditIDs As New List(Of Integer)
            Dim query As String = "SELECT auditID FROM tbl_audit"

            OpenConnection()
            Using cmd As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        auditIDs.Add(reader.GetInt32(0))
                    End While
                End Using
            End Using
            CloseConnection()

            For Each id As Integer In auditIDs
                Dim tableName As String = "tbl_audit"
                Dim condition As String = "auditID = @id"
                Dim parameters As MySqlParameter() = {
                    New MySqlParameter("@id", id)
                }

                Dim result As Boolean = ExecuteDeleteQuery(tableName, condition, parameters)

                If Not result Then
                    MessageBox.Show($"Failed to delete auditID: {id}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Next

            MessageBox.Show("All audit records deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Audit()
        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub


End Class