Imports MySql.Data.MySqlClient
Public Class subjectform
    Public ID As Integer

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtsubject.TextChanged
        NotAllowed(sender)
    End Sub
    Private Sub subjectform_Load(sender As Object, e As EventArgs) Handles Me.Load
        ComboBoX()
        txtsubject.MaxLength = 50
        Guna2HtmlLabel1.Text = "Level :"
        Guna2HtmlLabel2.Text = "Subject Name :"
        Guna2HtmlLabel3.Text = "Academic"
    End Sub
    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub
    Public Sub LoadData(academicID As Integer, subject As String, gradelvlID As Integer)
        cmbacademic.SelectedValue = academicID
        txtsubject.Text = subject
        cmbgradelvl.SelectedValue = gradelvlID
    End Sub
    Private Sub ReloadData()
        For Each ctrl As Control In Form1.MainPanel.Controls
            If TypeOf ctrl Is maintenancepanel Then
                Dim panel As maintenancepanel = CType(ctrl, maintenancepanel)
                panel.DisplayData()
                Exit For
            End If
        Next
        txtsubject.Text = ""
        cmbgradelvl.SelectedIndex = -1
    End Sub
    Public Sub ComboBoX()

        Dim query As String = "
        SELECT academicID, academic 
        FROM tbl_academics 
        WHERE status = 'Active' 
        ORDER BY academic ASC;"
        BindComboBox(cmbacademic, query, "academic", "academicID")

        Dim querys As String = $"
        SELECT academicID, gradelvlID, grade FROM tbl_gradelvl WHERE academicID = '{cmbacademic.SelectedValue}' AND status = 'Active' ORDER BY grade ASC"
        BindComboBox(cmbgradelvl, querys, "grade", "gradelvlID")
        cmbgradelvl.SelectedIndex = -1

        Dim selectedLevel As String = cmbacademic.Text.ToLower()
        If selectedLevel = "elementary" Then
            Guna2HtmlLabel1.Text = "Grade"
        Else
            Guna2HtmlLabel1.Text = "Kinder"
        End If
    End Sub

    Private Sub cmbacademic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbacademic.SelectedIndexChanged
        Dim querys As String = $"SELECT academicID, gradelvlID, grade FROM tbl_gradelvl WHERE academicID = '{cmbacademic.SelectedValue}' AND status = 'Active' ORDER BY grade ASC"
        BindComboBox(cmbgradelvl, querys, "grade", "gradelvlID")
        cmbgradelvl.SelectedIndex = -1
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If PreventUpdate() Then
            If Not IsAllowedToUpdateOrDeactivate() Then
                MessageBox.Show("Adding a new Subject is not allowed because the school year is ongoing.",
                            "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If

        If cmbgradelvl.SelectedValue Is Nothing OrElse String.IsNullOrWhiteSpace(txtsubject.Text) Then
            MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        Try
            Dim formattedSubject As String = txtsubject.Text.Replace(" ", "").ToLower()

            OpenConnection()

            Dim ifSubjectExist As New MySqlCommand("SELECT COUNT(*) FROM tbl_subjects WHERE REPLACE(LOWER(subject), ' ', '') = @subject AND gradelvlID = @ID AND status = 'Active'", connection)
            ifSubjectExist.Parameters.AddWithValue("@subject", formattedSubject)
            ifSubjectExist.Parameters.AddWithValue("@ID", cmbgradelvl.SelectedValue)

            If Convert.ToInt32(ifSubjectExist.ExecuteScalar()) > 0 Then
                MessageBox.Show($"This subject '{txtsubject.Text}' is already existing", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            Else
                Dim insertparameter As MySqlParameter() = {
                        New MySqlParameter("@gradelvlID", cmbgradelvl.SelectedValue),
                        New MySqlParameter("@subject", txtsubject.Text.Trim()),
                        New MySqlParameter("@status", "Active")
                    }


                If ExecuteInsertQuery("INSERT INTO tbl_subjects (subject, gradelvlID, status) VALUES (@subject, @gradelvlID, @status)", insertparameter) Then
                    MessageBox.Show("New Subject has been Successfully Saved", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ReloadData()
                End If
            End If

        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If PreventUpdate() Then
            MessageBox.Show("Deleting is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If HasRelatedRecords(ID) Then
            MessageBox.Show("Deleting is not allowed because this subject is linked to other records.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        OpenConnection()
        Dim updateQuery As String = "
            UPDATE tbl_subjects
            SET
                status = @status
            WHERE
                subjectID = @ID"
        Dim updateParameters As MySqlParameter() = {
                New MySqlParameter("@status", "Inactive"),
                New MySqlParameter("@ID", ID)
            }

        Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

        If rowsAffected > 0 Then
            MessageBox.Show("Subject Deleted Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadData()
            ID = 0
            cmbacademic.SelectedIndex = -1
            cmbgradelvl.SelectedIndex = -1
            Me.Close()
        ElseIf rowsAffected = 0 Then
            MessageBox.Show("No Value To Delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        CloseConnection()
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If PreventUpdate() Then
            MessageBox.Show("Updating is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If HasRelatedRecords(ID) Then
            MessageBox.Show("Updating is not allowed because this subject is linked to other records.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If cmbgradelvl.SelectedValue Is Nothing OrElse String.IsNullOrWhiteSpace(txtsubject.Text) Then
            MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        Try
            Dim formattedSubject As String = txtsubject.Text.Replace(" ", "").ToLower()

            OpenConnection()

            Dim ifSubjectExist As New MySqlCommand("SELECT COUNT(*) FROM tbl_subjects WHERE REPLACE(LOWER(subject), ' ', '') = @subject AND gradelvlID = @ID AND subjectID <> @subjectID", connection)
            ifSubjectExist.Parameters.AddWithValue("@subject", formattedSubject)
            ifSubjectExist.Parameters.AddWithValue("@ID", cmbgradelvl.SelectedValue)
            ifSubjectExist.Parameters.AddWithValue("@subjectID", ID)

            If Convert.ToInt32(ifSubjectExist.ExecuteScalar()) > 0 Then
                MessageBox.Show($"This subject '{txtsubject.Text}' is already existing", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            Else

                Dim updateQuery As String = "
                UPDATE tbl_subjects
                SET
                    subject = @subject,
                    gradelvlID = @gradelvlID
                WHERE
                    subjectID = @ID
                AND (
                    subject <> @subject OR
                    gradelvlID <> @gradelvlID)"
                Dim updateParameters As MySqlParameter() = {
                    New MySqlParameter("@subject", txtsubject.Text.Trim),
                    New MySqlParameter("@gradelvlID", cmbgradelvl.SelectedValue),
                    New MySqlParameter("@ID", ID)
                    }

                Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

                If rowsAffected > 0 Then
                    MessageBox.Show("Subject Update Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ReloadData()
                    ID = 0
                    cmbacademic.SelectedIndex = -1
                    cmbgradelvl.SelectedIndex = -1
                    Me.Close()
                ElseIf rowsAffected = 0 Then
                    MessageBox.Show("No Value To Update.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If

            End If

        Catch ex As Exception
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Sub txtsubject_TextChanged(sender As Object, e As EventArgs) Handles txtsubject.TextChanged
        Dim allowedChars As String = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 "
        Dim newText As String = ""

        For Each c As Char In txtsubject.Text
            If allowedChars.Contains(c) Then
                newText &= c
            End If
        Next

        If txtsubject.Text <> newText Then
            txtsubject.Text = newText
            txtsubject.SelectionStart = txtsubject.Text.Length
        End If
    End Sub


    Private Function HasRelatedRecords(subjectID As Integer) As Boolean
        Dim relatedTables As New List(Of String)

        Dim query As String = "
        SELECT TABLE_NAME, COLUMN_NAME 
        FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE 
        WHERE REFERENCED_TABLE_NAME = 'tbl_subjects'
        AND REFERENCED_COLUMN_NAME = 'subjectID'"

        OpenConnection()
        Dim cmd As New MySqlCommand(query, connection)
        Dim reader As MySqlDataReader = cmd.ExecuteReader()

        While reader.Read()
            relatedTables.Add(reader("TABLE_NAME").ToString())
        End While

        reader.Close()
        CloseConnection()

        For Each tableName In relatedTables
            If ExistsInTable(tableName, subjectID) Then
                Return True '
            End If
        Next

        Return False
    End Function

    Private Function ExistsInTable(tableName As String, subjectID As Integer) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM " & tableName & " WHERE subjectID = @ID"

        OpenConnection()
        Dim cmd As New MySqlCommand(query, connection)
        cmd.Parameters.AddWithValue("@ID", subjectID)

        Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
        CloseConnection()

        Return count > 0
    End Function

End Class