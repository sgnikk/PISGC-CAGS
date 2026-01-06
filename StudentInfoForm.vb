Imports MySql.Data.MySqlClient
Public Class StudentInfoForm
    Public studentID As Integer
    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles _
            txtfirstname.TextChanged, txtlastname.TextChanged, txtmname.TextChanged,
            txtstudentNo.TextChanged, txtLRN.TextChanged, txtgdName.TextChanged,
            txtgdnContact.TextChanged, txtaddress.TextChanged

        NotAllowed(sender)
    End Sub
    Private Sub StudentInfoForm_Load(sender As Object, e As EventArgs) Handles Me.Load
        LoadStudentInfo()
        ComboBoX()
        Guna2HtmlLabel2.Text = "First Name :"
        Guna2HtmlLabel1.Text = "Last Name :"
        Guna2HtmlLabel5.Text = "Middle Name :"
        Guna2HtmlLabel3.Text = "Student Number :"
        Guna2HtmlLabel4.Text = "LRN :"
        Guna2HtmlLabel6.Text = "Address :"
        Guna2HtmlLabel7.Text = "Birth Date :"
        Guna2HtmlLabel8.Text = "Grade Level :"
        Guna2HtmlLabel9.Text = "Guardian's Name :"
        Guna2HtmlLabel10.Text = "Guardian's Contact Number :"
        Guna2HtmlLabel11.Text = "Gender :"
        Guna2HtmlLabel13.Text = "Suffix :"
        cmbgradelevel.Enabled = False
        male.Enabled = False
        female.Enabled = False
        bdate.Enabled = False
    End Sub
    Public Sub ComboBoX()
        Dim query As String = "SELECT gradelvlID, grade FROM tbl_gradelvl WHERE status = 'Active'"
        BindComboBox(cmbgradelevel, query, "grade", "gradelvlID")
    End Sub

    Public Sub LoadStudentInfo()
        Dim studentQuery As String = $"
    SELECT 
        s.studentID, 
        s.lrn AS 'LRN',
        s.studentNumber AS 'Student Number',
        CONCAT(s.firstname, ' ', COALESCE(CONCAT(LEFT(s.middlename, 1), '.'), ''), ' ', s.lastname, ' ', COALESCE(s.suffix, '')) AS 'Full Name',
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
        g.gradelvlID AS 'Level ID',
        g.grade AS 'Grade'
    FROM tbl_students s 
    LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID 
    WHERE s.studentID = {studentID}
    ORDER BY s.lastname, s.firstname;"

        ' Create a connection and command
        Dim conn As New MySqlConnection(connectionstring)
        Dim cmd As New MySqlCommand(studentQuery, conn)

        Try
            conn.Open()
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.HasRows Then
                reader.Read()
                txtfirstname.Text = reader("First Name").ToString()
                txtmname.Text = reader("Middle Name").ToString()
                txtlastname.Text = reader("Last Name").ToString()
                cmbsuffixes.Text = reader("Suffix").ToString()
                txtstudentNo.Text = reader("Student Number").ToString()
                txtLRN.Text = reader("LRN").ToString()
                txtgdName.Text = reader("Guardian Name").ToString()
                txtgdnContact.Text = reader("Guardian Contact").ToString()
                txtaddress.Text = reader("Address").ToString()

                cmbgradelevel.SelectedValue = reader("Level ID")

                Dim gender = reader("Gender").ToString()
                If gender = "Male" Then
                    male.Checked = True
                ElseIf gender = "Female" Then
                    female.Checked = True
                End If

                Dim birthdate As String = reader("birthDate").ToString().Trim()
                If Not String.IsNullOrEmpty(birthdate) Then
                    Dim parsedDate As DateTime
                    If DateTime.TryParse(birthdate, parsedDate) Then
                        bdate.Value = parsedDate
                    Else
                        MessageBox.Show("Invalid birthdate format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Else
                    MessageBox.Show("Birthdate is missing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If

                Dim imagePath As String = reader("imageData").ToString().Trim()
                If Not String.IsNullOrEmpty(imagePath) AndAlso System.IO.File.Exists(imagePath) Then
                    studentPic.Image = Image.FromFile(imagePath)
                Else
                    MessageBox.Show("Image not found or path is empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If

            Else
                MessageBox.Show("No student found with the given ID.")
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        Me.Close()
    End Sub


End Class