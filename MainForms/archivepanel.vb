Imports MySql.Data.MySqlClient
Public Class archivepanel
    Private contextMenuActive As ContextMenuStrip
    Private employeecontextMenuActive As ContextMenuStrip

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles Guna2TextBox1.TextChanged, Guna2TextBox2.TextChanged
        NotAllowed(sender)
    End Sub


    Private Sub archivepanel_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2TextBox2.MaxLength = 6
        Guna2TextBox1.MaxLength = 9
        PopulateDataGridViews()

        contextMenuActive = New ContextMenuStrip()
        Dim Active As New ToolStripMenuItem("Set As Active")
        Dim ViwInactiveInfo As New ToolStripMenuItem("View Information")
        contextMenuActive.Items.AddRange(New ToolStripItem() {Active, ViwInactiveInfo})
        dgvinactivestudent.ContextMenuStrip = contextMenuActive

        AddHandler Active.Click, AddressOf SetActive
        AddHandler ViwInactiveInfo.Click, AddressOf ViwInactiveInfos

        SetupContextMenu()
    End Sub

    Private Sub SetupContextMenu()
        Dim employeecontextMenuActive As New ContextMenuStrip()

        Dim Active As New ToolStripMenuItem("Set As Active")

        employeecontextMenuActive.Items.Add(Active)

        dgvemployee.ContextMenuStrip = employeecontextMenuActive

        AddHandler Active.Click, AddressOf SetActives
    End Sub

    Private Sub SetActives(sender As Object, e As EventArgs)
        If dgvemployee.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = dgvemployee.SelectedRows(0)
            Dim EmployeeID As Integer = If(IsDBNull(selectedRow.Cells("ID").Value), 0, CInt(selectedRow.Cells("ID").Value))
            Dim EmployeeNumber As String = If(IsDBNull(selectedRow.Cells("Employee ID").Value), String.Empty, selectedRow.Cells("Employee ID").Value.ToString())

            If EmployeeID > 0 Then
                Dim confirmResult As DialogResult = MessageBox.Show(
                $"Are you sure you want to Set As Active Employee Number: {EmployeeNumber}?",
                "Confirm Un-Drop",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

                If confirmResult = DialogResult.Yes Then
                    Dim updateQuery As String = "
                    UPDATE tbl_employee
                    SET status = @status
                    WHERE ID = @ID"
                    Dim updateParameters As MySqlParameter() = {
                    New MySqlParameter("@status", "Active"),
                    New MySqlParameter("@ID", EmployeeID)
                }

                    Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)
                    If rowsAffected > 0 Then
                        PopulateDataGridViews()
                        MessageBox.Show($"Employee Number {EmployeeNumber} has been successfully set as Active.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If
            End If
        End If
    End Sub


    Public Sub PopulateDataGridViews()
        Dim Inactiveenrolledquery As String = $"
        SELECT 
            a.academic AS 'Academic',
            s.studentID, 
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', COALESCE(CONCAT(LEFT(s.middlename, 1), '.'), ''), ' ', s.lastname, ' ', COALESCE(s.suffix, '')) AS 'Full Name',
            s.lrn AS 'LRN',
            g.grade AS 'Grade',
            s.suffix AS 'Suffix',
            s.lastname AS 'Last Name',
            s.middlename AS 'Middle Name',
            s.firstname AS 'First Name',
            s.Gender, 
            s.guardian AS 'Guardian Name', 
            s.gdnContact AS 'Guardian Contact',
            s.Address,
            s.fingerprint,
            s.imageData,
            s.birthDate,
            s.Status AS 'Status',
            g.gradelvlID AS 'Level ID'
        FROM tbl_students s 
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID 
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        WHERE s.Status = 'Inactive'
        ORDER BY s.studentNumber, s.lastname, s.firstname;"
        Dim InactivehiddenColumns As String() = {
            "Guardian Contact", "Level ID", "suffix", "studentID", "Last Name", "Middle Name", "First Name", "Gender", "Guardian Name", "gdnContact", "Address", "fingerprint", "imageData", "birthDate", "Status", "lvlID"
        }
        PopulateDataGridView(Inactiveenrolledquery, connection, dgvinactivestudent, InactivehiddenColumns)


        Dim TeachersQuery As String = "
            SELECT 
                ID,
                employeeID AS 'Employee ID',
                COALESCE(
                    CASE 
                        WHEN Gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', t.middlename, ' ', t.lastname,' ',t.suffix)
                        WHEN Gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                        ELSE CONCAT(t.firstname, ' ', t.middlename, ' ', t.lastname)
                    END, 'NONE'
                ) AS 'Teachers Name',
                Gender,
                firstname,
                middlename,
                t.suffix AS 'suffix',
                lastname,
                address AS 'Address',
                contactNumber AS 'Contact Number',
                Position,
                status AS 'Status'
            FROM tbl_employee t 
            WHERE status = 'Inactive'
            ORDER BY employeeID ASC;"
        Dim hideTeachersColumns As String() = {"Status", "firstname", "middlename", "lastname", "ID", "suffix"}
        PopulateDataGridView(TeachersQuery, connection, dgvemployee, hideTeachersColumns)
    End Sub


#Region "Inactive Student"
    Private Sub SetActive(sender As Object, e As EventArgs)
        If dgvinactivestudent.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = dgvinactivestudent.SelectedRows(0)
            Dim studentID As Integer = If(IsDBNull(selectedRow.Cells("studentID").Value), 0, CInt(selectedRow.Cells("studentID").Value))
            Dim StudentNumber As String = If(IsDBNull(selectedRow.Cells("Student Number").Value), String.Empty, selectedRow.Cells("Student Number").Value.ToString())

            If studentID > 0 Then
                Dim confirmResult As DialogResult = MessageBox.Show(
                $"Are you sure you want to Set As Active {StudentNumber}?",
                "Confirm Un-Drop",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

                If confirmResult = DialogResult.Yes Then
                    Dim updateQuery As String = "
                    UPDATE tbl_students
                    SET status = @status
                    WHERE studentID = @ID"
                    Dim updateParameters As MySqlParameter() = {
                    New MySqlParameter("@status", "Active"),
                    New MySqlParameter("@ID", studentID)
                }

                    Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)
                    If rowsAffected > 0 Then
                        PopulateDataGridViews()
                        MessageBox.Show($"{StudentNumber} has been successfully set as Active.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub ViwInactiveInfos(sender As Object, e As EventArgs)
        If dgvinactivestudent.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = dgvinactivestudent.SelectedRows(0)
            Dim studentID As Integer = CInt(selectedRow.Cells("studentID").Value)
            Using form As New StudentInfoForm
                form.studentID = studentID
                form.ShowDialog()
            End Using
        Else
            MessageBox.Show("Please select a student first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

#End Region

    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        Dim searchText As String = Guna2TextBox2.Text.Trim()

        Dim Inactiveenrolledquery As String = $"
        SELECT 
            a.academic AS 'Academic',
            s.studentID, 
            s.studentNumber AS 'Student Number',
            CONCAT(s.firstname, ' ', COALESCE(CONCAT(LEFT(s.middlename, 1), '.'), ''), ' ', s.lastname, ' ', COALESCE(s.suffix, '')) AS 'Full Name',
            s.lrn AS 'LRN',
            g.grade AS 'Grade',
            s.suffix AS 'Suffix',
            s.lastname AS 'Last Name',
            s.middlename AS 'Middle Name',
            s.firstname AS 'First Name',
            s.Gender, 
            s.guardian AS 'Guardian Name', 
            s.gdnContact AS 'Guardian Contact',
            s.Address,
            s.fingerprint,
            s.imageData,
            s.birthDate,
            s.Status AS 'Status',
            g.gradelvlID AS 'Level ID'
        FROM tbl_students s 
        LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID 
        LEFT JOIN tbl_academics a ON g.academicID = a.academicID
        WHERE s.Status = 'Inactive' AND s.studentNumber = @searchText
        ORDER BY s.studentNumber, s.lastname, s.firstname;"

        Dim InactivehiddenColumns As String() = {
            "Guardian Contact", "Level ID", "suffix", "studentID", "Last Name", "Middle Name", "First Name", "Gender", "Guardian Name", "gdnContact", "Address", "fingerprint", "imageData", "birthDate", "Status", "lvlID"
        }

        Using conn As New MySqlConnection(connection.ConnectionString)
            conn.Open()
            Using cmd As New MySqlCommand(Inactiveenrolledquery, conn)
                cmd.Parameters.AddWithValue("@searchText", searchText)
                Using adapter As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvinactivestudent.DataSource = dt
                End Using
            End Using
        End Using

        For Each col As String In InactivehiddenColumns
            If dgvinactivestudent.Columns.Contains(col) Then
                dgvinactivestudent.Columns(col).Visible = False
            End If
        Next
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Dim searchText As String = Guna2TextBox1.Text.Trim()

        Dim TeachersQuery As String = "
        SELECT 
            ID,
            employeeID AS 'Employee ID',
            COALESCE(
                CASE 
                    WHEN Gender = 'Male' THEN CONCAT('Mr. ', t.firstname, ' ', t.middlename, ' ', t.lastname, ' ', t.suffix)
                    WHEN Gender = 'Female' THEN CONCAT('Ms. ', t.firstname, ' ', t.middlename, ' ', t.lastname)
                    ELSE CONCAT(t.firstname, ' ', t.middlename, ' ', t.lastname)
                END, 'NONE'
            ) AS 'Teachers Name',
            Gender,
            firstname,
            middlename,
            t.suffix AS 'suffix',
            lastname,
            address AS 'Address',
            contactNumber AS 'Contact Number',
            Position,
            status AS 'Status'
        FROM tbl_employee t 
        WHERE status = 'Inactive' AND employeeID = @searchText
        ORDER BY employeeID ASC;"

        Using conn As New MySqlConnection(connection.ConnectionString)
            conn.Open()
            Using cmd As New MySqlCommand(TeachersQuery, conn)
                cmd.Parameters.AddWithValue("@searchText", searchText)
                Using adapter As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    dgvemployee.DataSource = dt
                End Using
            End Using
        End Using

        Dim hideTeachersColumns As String() = {"Status", "firstname", "middlename", "lastname", "ID", "suffix"}
        For Each col As String In hideTeachersColumns
            If dgvemployee.Columns.Contains(col) Then
                dgvemployee.Columns(col).Visible = False
            End If
        Next
    End Sub

    Private Sub Guna2TextBox1_TextChanged(sender As Object, e As EventArgs) Handles Guna2TextBox1.TextChanged
        If Guna2TextBox1.Text = "" Then
            PopulateDataGridViews()
        End If
    End Sub

    Private Sub Guna2TextBox2_TextChanged(sender As Object, e As EventArgs) Handles Guna2TextBox2.TextChanged
        If Guna2TextBox2.Text = "" Then
            PopulateDataGridViews()
        End If
    End Sub

    Private Sub Guna2TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Guna2TextBox1.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub Guna2TextBox1_Leave(sender As Object, e As EventArgs) Handles Guna2TextBox1.Leave
        ValidatesInputNumber(Guna2TextBox1)
    End Sub

    Private Sub Guna2TextBox2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles Guna2TextBox2.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub Guna2TextBox2_Leave(sender As Object, e As EventArgs) Handles Guna2TextBox2.Leave
        ValidatesInputNumber(Guna2TextBox2)
    End Sub
End Class