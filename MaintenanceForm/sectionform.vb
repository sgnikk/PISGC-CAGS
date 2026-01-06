Imports MySql.Data.MySqlClient
Public Class sectionform

    Public ID As Integer
    Public levelID As Integer
    Public teacherID As Integer

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles txtcapacity.TextChanged, txtsection.TextChanged
        NotAllowed(sender)
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub
    Private Sub sectionform_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtcapacity.MaxLength = 2
        txtsection.MaxLength = 15
        ComboBoXAcademics()
        Guna2HtmlLabel1.Text = "Class Adviser :"
        Guna2HtmlLabel2.Text = "Section Name :"
        Guna2HtmlLabel3.Text = "Grade level :"
        Guna2HtmlLabel4.Text = "Student Capacity :"
        Guna2HtmlLabel5.Text = "Academic Level :"
    End Sub

    Private Sub txtcapacity_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtcapacity.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub txtcontactNumber_Leave(sender As Object, e As EventArgs) Handles txtcapacity.Leave
        ValidatesInputNumber(txtcapacity)
    End Sub
    Public Sub ComboBoXAcademics()
        Dim queryacademic As String = "
        SELECT academicID, academic FROM tbl_academics WHERE status = 'Active' ORDER BY academic ASC;"
        BindComboBox(cmboxacademic, queryacademic, "academic", "academicID")
        Dim queryteacher As String = "SELECT ID, CONCAT(firstname,' ', middlename,' ', lastname) AS 'Teachers Name' FROM tbl_employee WHERE status = 'Active' AND position = 'Teacher' ORDER BY CONCAT(firstname,' ', middlename,' ', lastname) ASC"
        BindComboBox(cmbteacher, queryteacher, "Teachers Name", "ID")
    End Sub


    Private Sub ReloadData()
        For Each ctrl As Control In Form1.MainPanel.Controls
            If TypeOf ctrl Is maintenancepanel Then
                Dim panel As maintenancepanel = CType(ctrl, maintenancepanel)
                panel.DisplayData()
                Exit For
            End If
        Next
        txtcapacity.Text = ""
        txtsection.Text = ""
        cmbteacher.SelectedIndex = -1
        cmbgradelevel.SelectedIndex = -1
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If PreventUpdate() Then
            If Not IsAllowedToUpdateOrDeactivate() Then
                MessageBox.Show("Adding a new section is not allowed because the school year is ongoing.",
                            "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If

        OpenConnection()
        If String.IsNullOrWhiteSpace(txtsection.Text) OrElse
       String.IsNullOrWhiteSpace(txtcapacity.Text) OrElse
       cmbgradelevel.SelectedIndex = -1 OrElse
       cmbteacher.SelectedIndex = -1 Then
            MessageBox.Show("All fields are required. Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If
        Dim capacity As Integer
        If Not Integer.TryParse(txtcapacity.Text, capacity) OrElse capacity < 15 OrElse capacity > 50 Then
            MessageBox.Show("Capacity must be a number between 15 and 50.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If


        Dim normalizedSection As String = System.Text.RegularExpressions.Regex.Replace(txtsection.Text, "\s+", " ").Trim().ToLower()


        Dim CheckifSectionExists As String = "SELECT COUNT(*) FROM tbl_sections WHERE LOWER(TRIM(REPLACE(section, ' ', ''))) = LOWER(TRIM(REPLACE(@section, ' ', ''))) AND gradelvlID = @lvlID AND status = @status"
        Dim CheckCmd As New MySqlCommand(CheckifSectionExists, connection)
        CheckCmd.Parameters.AddWithValue("@section", normalizedSection)
        CheckCmd.Parameters.AddWithValue("@lvlID", cmbgradelevel.SelectedValue) ' Ensure different grade levels allow duplicate sections
        CheckCmd.Parameters.AddWithValue("@status", "Active")

        If Convert.ToInt32(CheckCmd.ExecuteScalar()) > 0 Then
            MessageBox.Show($"This Section '{txtsection.Text}' already exists in this grade level.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim CheckifTeacherHasSection As String = "SELECT COUNT(*) FROM tbl_sections WHERE ID = @employeeID AND status = @status"
        Dim CmdCheck As New MySqlCommand(CheckifTeacherHasSection, connection)
        CmdCheck.Parameters.AddWithValue("@employeeID", cmbteacher.SelectedValue)
        CmdCheck.Parameters.AddWithValue("@status", "Active")

        Dim assignedCount As Integer = Convert.ToInt32(CmdCheck.ExecuteScalar())
        If assignedCount >= 2 Then
            MessageBox.Show("This teacher is already assigned to two active sections.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If


        ' Insert new section (Use normalized input)
        Dim insertParameter As MySqlParameter() = {
        New MySqlParameter("@section", normalizedSection),
        New MySqlParameter("@capacity", txtcapacity.Text),
        New MySqlParameter("@lvlID", cmbgradelevel.SelectedValue),
        New MySqlParameter("@employeeID", cmbteacher.SelectedValue),
        New MySqlParameter("@status", "Active")
    }

        If ExecuteInsertQuery("INSERT INTO tbl_sections (section, capacity, gradelvlID, ID, status) VALUES (@section, @capacity, @lvlID, @employeeID, @status)", insertParameter) Then
            MessageBox.Show("Successfully Added a Section")
            ReloadData()
        End If

        CloseConnection()
    End Sub



    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If PreventUpdate() Then
            MessageBox.Show("Updating is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If HasRelatedRecords(ID) Then
            MessageBox.Show("Updating is not allowed because this section is linked to other records.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If


        OpenConnection()

        If String.IsNullOrWhiteSpace(txtsection.Text) OrElse
       String.IsNullOrWhiteSpace(txtcapacity.Text) OrElse
       cmbgradelevel.SelectedIndex = -1 OrElse
       cmbteacher.SelectedIndex = -1 Then
            MessageBox.Show("All fields are required. Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim capacity As Integer
        If Not Integer.TryParse(txtcapacity.Text, capacity) OrElse capacity < 15 OrElse capacity > 50 Then
            MessageBox.Show("Capacity must be a number between 15 and 50.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim normalizedSection As String = System.Text.RegularExpressions.Regex.Replace(txtsection.Text, "\s+", " ").Trim().ToLower()

        Dim CheckifSectionExists As String = "SELECT COUNT(*) FROM tbl_sections 
        WHERE LOWER(TRIM(REPLACE(section, ' ', ''))) = LOWER(TRIM(REPLACE(@section, ' ', ''))) 
        AND gradelvlID = @lvlID 
        AND status = @status 
        AND sectionID <> @ID"

        Dim CheckCmd As New MySqlCommand(CheckifSectionExists, connection)
        CheckCmd.Parameters.AddWithValue("@section", normalizedSection)
        CheckCmd.Parameters.AddWithValue("@lvlID", cmbgradelevel.SelectedValue)
        CheckCmd.Parameters.AddWithValue("@status", "Active")
        CheckCmd.Parameters.AddWithValue("@ID", ID)

        If Convert.ToInt32(CheckCmd.ExecuteScalar()) > 0 Then
            MessageBox.Show($"This Section '{txtsection.Text}' already exists in this grade level.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim CheckifTeacherHasSection As String = "
        SELECT COUNT(*) FROM tbl_sections WHERE ID = @employeeID AND sectionID <> @ID AND status = @status"

        Dim CmdCheck As New MySqlCommand(CheckifTeacherHasSection, connection)
        CmdCheck.Parameters.AddWithValue("@employeeID", cmbteacher.SelectedValue)
        CmdCheck.Parameters.AddWithValue("@ID", ID)
        CmdCheck.Parameters.AddWithValue("@status", "Active")

        If Convert.ToInt32(CmdCheck.ExecuteScalar()) >= 2 Then
            MessageBox.Show("This teacher is already assigned to two active sections.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If


        ' Update only if changes exist
        Dim updateQuery As String = "
        UPDATE tbl_sections
        SET section = @section,
            gradelvlID = @lvlID,
            capacity = @capacity
        WHERE sectionID = @ID
        AND (section <> @section OR gradelvlID <> @lvlID OR capacity <> @capacity)"

        Dim updateParameters As MySqlParameter() = {
        New MySqlParameter("@section", normalizedSection),
        New MySqlParameter("@lvlID", cmbgradelevel.SelectedValue),
        New MySqlParameter("@capacity", txtcapacity.Text),
        New MySqlParameter("@ID", ID)
    }

        Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

        If rowsAffected > 0 Then
            MessageBox.Show("Section updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadData()
            ID = 0
            Me.Close()
        ElseIf rowsAffected = 0 Then
            MessageBox.Show("No changes were made.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("An error occurred while updating.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        CloseConnection()
    End Sub


    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If PreventUpdate() Then
            MessageBox.Show("Deleting is not allowed because the school year is still ongoing.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If HasRelatedRecords(ID) Then
            MessageBox.Show("Deleting is not allowed because this section is linked to other records.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        OpenConnection()
        Dim updateQuery As String = "
            UPDATE tbl_sections
            SET
                status = @status
            WHERE
                sectionID = @ID
"
        Dim updateParameters As MySqlParameter() = {
            New MySqlParameter("@status", "Inactive"),
            New MySqlParameter("@ID", ID)
        }

        Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

        If rowsAffected > 0 Then
            MessageBox.Show("Teacher Deleted Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadData()
            ID = 0
            Me.Close()
        ElseIf rowsAffected = 0 Then
            MessageBox.Show("No Value To Delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
        CloseConnection()
    End Sub



    Private Function HasRelatedRecords(sectID As Integer) As Boolean
        Dim relatedTables As New List(Of String)

        Dim query As String = "
        SELECT TABLE_NAME, COLUMN_NAME 
        FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE 
        WHERE REFERENCED_TABLE_NAME = 'tbl_sections'
        AND REFERENCED_COLUMN_NAME = 'sectionID'"

        OpenConnection()
        Dim cmd As New MySqlCommand(query, connection)
        Dim reader As MySqlDataReader = cmd.ExecuteReader()

        While reader.Read()
            relatedTables.Add(reader("TABLE_NAME").ToString())
        End While

        reader.Close()
        CloseConnection()

        For Each tableName In relatedTables
            If ExistsInTable(tableName, sectID) Then
                Return True '
            End If
        Next

        Return False
    End Function

    Private Function ExistsInTable(tableName As String, sectionID As Integer) As Boolean
        Dim checkColumnsQuery As String = "
        SELECT COUNT(*) 
        FROM INFORMATION_SCHEMA.COLUMNS 
        WHERE TABLE_NAME = @tableName 
        AND COLUMN_NAME = 'status'"

        OpenConnection()
        Dim cmd As New MySqlCommand(checkColumnsQuery, connection)
        cmd.Parameters.AddWithValue("@tableName", tableName)

        ' Check if the "status" column exists
        Dim columnExists As Integer = Convert.ToInt32(cmd.ExecuteScalar())
        CloseConnection()

        If columnExists > 0 Then
            Dim query As String = "SELECT COUNT(*) FROM " & tableName & " WHERE sectionID = @ID AND status = 'Active'"

            OpenConnection()
            cmd = New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@ID", sectionID)

            Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
            CloseConnection()

            Return count > 0
        End If

        Return False
    End Function

    Private Sub cmboxacademic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmboxacademic.SelectedIndexChanged
        Dim query As String = $"
        SELECT gradelvlID, grade FROM tbl_gradelvl WHERE status = 'Active' AND academicID = {cmboxacademic.SelectedValue} ORDER BY grade ASC;"
        BindComboBox(cmbgradelevel, query, "grade", "gradelvlID")

        Dim selectedLevel As String = cmboxacademic.Text.ToLower()

        If selectedLevel = "elementary" Then
            Guna2HtmlLabel3.Text = "Grade"
        Else
            Guna2HtmlLabel3.Text = "Kinder"
        End If
    End Sub


End Class