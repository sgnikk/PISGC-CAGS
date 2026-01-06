Imports MySql.Data.MySqlClient
Imports System.IO
Public Class RegisteredStudent

    Public syID As Integer = GetActiveSchoolYear()

    Private Sub RegisteredStudent_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayStudent()
        Dim queryacademic As String = "
        SELECT academicID, academic FROM tbl_academics WHERE status = 'Active' ORDER BY academic ASC;"
        BindComboBox(cmboxacademic, queryacademic, "academic", "academicID")
    End Sub
    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        If GetActiveSchoolYear() = 0 Then
            MessageBox.Show("You cannot add a student, because theres no active school year")
            Return
        End If

        Using form As New studentregistration
            form.btnDelete.Visible = False
            form.btnUpdate.Visible = False
            form.btnSave.Visible = True
            form.ShowDialog()
        End Using
    End Sub
    Public Sub DisplayStudent()
        Try
            If connection.State = ConnectionState.Closed Then
                connection.Open()
            End If

            Dim query As String = "
            SELECT 
                s.studentID, 
                s.studentNumber AS 'Student Number',
                CONCAT(s.firstname, ' ', COALESCE(CONCAT(LEFT(s.middlename, 1), '.'), ''), ' ', s.lastname, ' ', COALESCE(s.suffix, '')) AS 'Full Name',
                s.lrn AS 'LRN',
                g.grade AS 'Grade',
                s.gdnContact AS 'Guardian Contact',
                s.suffix AS 'Suffix',
                s.lastname AS 'Last Name',
                s.middlename AS 'Middle Name',
                s.firstname AS 'First Name',
                s.Gender, 
                s.guardian AS 'Guardian Name', 
                s.Address,
                s.fingerprint,
                s.imageData,
                s.birthDate,
                s.Status,
                g.gradelvlID AS 'Level ID',
                a.academicID,
                s.fpimage,
                COALESCE((
                    SELECT e.status 
                    FROM tblenrolled e 
                    JOIN tbl_schoolyr sy ON e.schoolyrID = sy.schoolyrID
                    WHERE e.studentID = s.studentID 
                    AND sy.schoolyrID = @syID 
                    ORDER BY FIELD(e.status, 'Assigned', 'Pending') 
                    LIMIT 1), 'Pending') AS 'Student Status'
            FROM tbl_students s 
            LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID
            LEFT JOIN tbl_academics a ON g.academicID = a.academicID
            WHERE s.Status = 'Active' 
              AND a.academicID = @acadID
            ORDER BY s.studentNumber;
        "

            Dim cmd As New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@syID", syID)
            cmd.Parameters.AddWithValue("@acadID", cmboxacademic.SelectedValue)

            Dim adapter As New MySqlDataAdapter(cmd)
            Dim table As New DataTable()
            adapter.Fill(table)

            dgvstudent.DataSource = table

            Dim hidestudentColumn As String() = {
            "Guardian Contact", "Level ID", "Suffix", "studentID",
            "Last Name", "Middle Name", "First Name", "Gender",
            "Guardian Name", "gdnContact", "Address", "fingerprint",
            "imageData", "birthDate", "Status", "lvlID", "academicID"
        }

            For Each colName As String In hidestudentColumn
                If dgvstudent.Columns.Contains(colName) Then
                    dgvstudent.Columns(colName).Visible = False
                End If
            Next

            Dim acadName As String = ColumnHeader(CInt(cmboxacademic.SelectedValue))
            If dgvstudent.Columns.Contains("Grade") Then
                If acadName.ToLower.StartsWith("e") Then
                    dgvstudent.Columns("Grade").HeaderText = "Grade"
                ElseIf acadName.ToLower.StartsWith("p") Then
                    dgvstudent.Columns("Grade").HeaderText = "Kinder"
                Else
                    dgvstudent.Columns("Grade").HeaderText = "Level"
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try
    End Sub


    Private Sub dgvstudent_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvstudent.CellClick
        If e.RowIndex < 0 OrElse e.RowIndex >= dgvstudent.Rows.Count Then Exit Sub
        If e.RowIndex < 0 AndAlso e.ColumnIndex < 0 Then Exit Sub

        Dim selectedrow = dgvstudent.Rows(e.RowIndex)
        Dim columnName As String = dgvstudent.Columns(e.ColumnIndex).Name
        Dim studentID As Integer = If(IsDBNull(selectedrow.Cells("studentID").Value), 0, CInt(selectedrow.Cells("studentID").Value))

        If studentID <= 0 Then Exit Sub

        Dim lastname As String = If(IsDBNull(selectedrow.Cells("Last Name").Value), String.Empty, selectedrow.Cells("Last Name").Value.ToString())
        Dim firstname As String = If(IsDBNull(selectedrow.Cells("First Name").Value), String.Empty, selectedrow.Cells("First Name").Value.ToString())
        Dim middlename As String = If(IsDBNull(selectedrow.Cells("Middle Name").Value), String.Empty, selectedrow.Cells("Middle Name").Value.ToString())
        Dim lrn As String = If(IsDBNull(selectedrow.Cells("lrn").Value), String.Empty, selectedrow.Cells("lrn").Value.ToString())
        Dim studentNumber As String = If(IsDBNull(selectedrow.Cells("Student Number").Value), String.Empty, selectedrow.Cells("Student Number").Value.ToString())
        Dim suffix As String = If(IsDBNull(selectedrow.Cells("suffix").Value), String.Empty, selectedrow.Cells("suffix").Value.ToString())
        Dim Gender As String = If(IsDBNull(selectedrow.Cells("Gender").Value), String.Empty, selectedrow.Cells("Gender").Value.ToString())
        Dim guardian As String = If(IsDBNull(selectedrow.Cells("Guardian Name").Value), String.Empty, selectedrow.Cells("Guardian Name").Value.ToString())
        Dim gdnContact As String = If(IsDBNull(selectedrow.Cells("Guardian Contact").Value), String.Empty, selectedrow.Cells("Guardian Contact").Value.ToString())
        Dim Address As String = If(IsDBNull(selectedrow.Cells("Address").Value), String.Empty, selectedrow.Cells("Address").Value.ToString())
        Dim fingerprint As String = If(IsDBNull(selectedrow.Cells("fingerprint").Value), String.Empty, selectedrow.Cells("fingerprint").Value.ToString())
        Dim birthdate As DateTime = If(Convert.IsDBNull(selectedrow.Cells("birthDate").Value), DateTime.MinValue, Convert.ToDateTime(selectedrow.Cells("birthDate").Value))
        Dim imagePath As String = Convert.ToString(selectedrow.Cells("imageData").Value).Trim()
        Dim fpimage As Object = selectedrow.Cells("fpimage").Value ' BLOB field
        Dim gradelvlID As Integer = If(IsDBNull(selectedrow.Cells("Level ID").Value), 0, CInt(selectedrow.Cells("Level ID").Value))
        Dim academicID As Integer = If(IsDBNull(selectedrow.Cells("academicID").Value), 0, CInt(selectedrow.Cells("academicID").Value))


        studentregistration.studentID = studentID
        studentregistration.txtlastname.Text = lastname
        studentregistration.txtfirstname.Text = firstname
        studentregistration.txtmname.Text = middlename
        studentregistration.txtLRN.Text = lrn
        studentregistration.txtstudentNo.Text = studentNumber

        If Gender = "Male" Then
            studentregistration.male.Checked = True
        ElseIf Gender = "Female" Then
            studentregistration.female.Checked = True
        End If

        studentregistration.txtgdName.Text = guardian
        studentregistration.txtgdnContact.Text = gdnContact
        studentregistration.txtaddress.Text = Address
        studentregistration.fmdenrollmentxml = fingerprint

        If Not String.IsNullOrEmpty(imagePath) AndAlso System.IO.File.Exists(imagePath) Then
            studentregistration.studentPic.Image = Image.FromFile(imagePath)
        Else
            MessageBox.Show("Image not found or path is empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        If Not IsDBNull(fpimage) Then
            Dim imageBytes As Byte() = CType(fpimage, Byte())

            Using ms As New MemoryStream(imageBytes)
                studentregistration.fingerviewerpicture.Image = Image.FromStream(ms)
            End Using
        Else
            ' Handle case when no image is available
            MessageBox.Show("No fingerprint image available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        studentregistration.imagePath = imagePath
        studentregistration.btnDelete.Visible = True
        studentregistration.btnUpdate.Visible = True
        studentregistration.btnSave.Visible = False
        'studentregistration.levelID = gradelvlID
        studentregistration.Show()
        studentregistration.cmbgradelevel.SelectedValue = gradelvlID
        studentregistration.cmbboxacademic.SelectedValue = academicID
        studentregistration.bdate.Value = birthdate
        If Ispromotable(studentID, GetActiveSchoolYear) Then
            studentregistration.cmbgradelevel.Enabled = True
        Else
            studentregistration.cmbgradelevel.Enabled = False
        End If
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        assigningsection.Show()
    End Sub

    Public Function Ispromotable(studentID As Integer, syID As Integer) As Boolean
        Try
            OpenConnection()

            Dim query As String = $"SELECT g.Remarks FROM tbl_studentgwa g WHERE g.studentID = @studentID AND g.schoolyrID = @syID"

            Dim cmdcheck As New MySqlCommand(query, connection)

            cmdcheck.Parameters.AddWithValue("@studentID", studentID)
            cmdcheck.Parameters.AddWithValue("@syID", syID)

            If IsDBNull(cmdcheck.ExecuteScalar()) OrElse cmdcheck.ExecuteScalar Is Nothing Then
                Return True
            Else
                Return cmdcheck.ExecuteScalar() = "Passed"
            End If

            Dim result As Integer = Convert.ToInt32(cmdcheck.ExecuteScalar())
            Return result > 0
        Catch ex As Exception
            Return False
        Finally
            CloseConnection()
        End Try
    End Function

    Private Sub cmboxacademic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmboxacademic.SelectedIndexChanged
        DisplayStudent()
    End Sub

    Public Function ColumnHeader(academicID As Integer) As String
        Dim academicName As String = ""

        Try
            If connection.State = ConnectionState.Closed Then
                connection.Open()
            End If

            Dim query As String = "SELECT academic FROM tbl_academics WHERE academicID = @acadID"
            Dim cmd As New MySqlCommand(query, connection)
            cmd.Parameters.AddWithValue("@acadID", academicID)

            Dim result As Object = cmd.ExecuteScalar()
            If result IsNot Nothing Then
                academicName = result.ToString()
            End If

        Catch ex As Exception
            MessageBox.Show("Error fetching academic name: " & ex.Message)
        Finally
            If connection.State = ConnectionState.Open Then
                connection.Close()
            End If
        End Try

        Return academicName
    End Function

End Class