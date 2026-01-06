Imports MySql.Data.MySqlClient
Imports DPUruNet
Imports DPUruNet.Constants
Imports System.IO

Public Class studentregistration
    Public EnrollFmds As New List(Of Fmd)
    Public count As Integer 'To Count On How Many Times Fingerprints Captured'
    Public fmdenrollmentxml As String 'To handle the Value of xml fingerprints Captured'
    Public imagePath As String 'To handle the value of image path'


    Public studentID As Integer 'TODO - TO STORE THE studentID for updating and deleting STUDENT'

    Private Function ResizeImage(img As Image, targetSize As Size) As Image
        Dim newImage As New Bitmap(targetSize.Width, targetSize.Height)
        Using g As Graphics = Graphics.FromImage(newImage)
            ' Use high-quality settings for resizing
            g.InterpolationMode = Drawing.Drawing2D.InterpolationMode.HighQualityBicubic
            g.CompositingQuality = Drawing.Drawing2D.CompositingQuality.HighQuality
            g.SmoothingMode = Drawing.Drawing2D.SmoothingMode.HighQuality
            g.DrawImage(img, 0, 0, targetSize.Width, targetSize.Height)
        End Using
        Return newImage
    End Function

    Private Sub textbox_TextChanged(sender As Object, e As EventArgs) Handles _
        txtfirstname.TextChanged, txtlastname.TextChanged, txtmname.TextChanged, cmbsuffixes.TextChanged, txtstudentNo.TextChanged,
        txtLRN.TextChanged, txtgdName.TextChanged, txtgdnContact.TextChanged,
        txtaddress.TextChanged

        NotAllowed(sender)
    End Sub

    Private Sub txtlastname_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtlastname.KeyPress
        HandleKeyPress(sender, e)
    End Sub

    Private Sub txtlastname_Leave(sender As Object, e As EventArgs) Handles txtlastname.Leave
        ValidateInputLetters(txtlastname)
    End Sub
    Private Sub txtfirstname_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtfirstname.KeyPress
        HandleKeyPress(sender, e)
    End Sub
    Private Sub txtfirstname_Leave(sender As Object, e As EventArgs) Handles txtfirstname.Leave
        ValidateInputLetters(txtfirstname)
    End Sub
    Private Sub txtmname_KeyPress(sender As Object, e As EventArgs) Handles txtmname.KeyPress
        HandleKeyPress(sender, e)
    End Sub
    Private Sub txtmname_Leave(sender As Object, e As EventArgs) Handles txtmname.Leave
        ValidateInputLetters(txtmname)
    End Sub
    Private Sub txtgdName_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtgdName.KeyPress
        HandleKeyPress(sender, e)
    End Sub
    Private Sub txtgdName_Leave(sender As Object, e As EventArgs) Handles txtgdName.Leave
        ValidateInputLetters(txtgdName)
    End Sub
    Private Sub txtLRN_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtLRN.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub txtlrn_Leave(sender As Object, e As EventArgs) Handles txtLRN.Leave
        ValidatesInputNumber(txtLRN)
    End Sub
    Private Sub txtstudentNo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtstudentNo.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub txtstudentNo_Leave(sender As Object, e As EventArgs) Handles txtstudentNo.Leave
        ValidatesInputNumber(txtstudentNo)
    End Sub
    Private Sub txtgdnContact_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtgdnContact.KeyPress
        HandleKeyPressNumbers(sender, e)
    End Sub
    Private Sub txtguardiannumber_Leave(sender As Object, e As EventArgs) Handles txtgdnContact.Leave
        ValidatesInputNumber(txtgdnContact)
    End Sub

    Private Sub StudentRegistration_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Guna2HtmlLabel25.Text = "Student Personal Informaton"
        Guna2HtmlLabel24.Text = "Fingerprint"
        FixLabel()
        ValidationForBirthDate()
        txtcount.ReadOnly = True
        txtcount.Multiline = True
        txtcount.ScrollBars = ScrollBars.Vertical
        Dim maxLength As Integer = 1000
        If txtcount.Text.Length > maxLength Then
            txtcount.Text = txtcount.Text.Substring(txtcount.Text.Length - maxLength)
        End If


        txtcount.Text = txtcount.Text.ToLower()

        txtLRN.MaxLength = 12
        txtstudentNo.MaxLength = 6
        txtgdName.MaxLength = 30
        txtgdnContact.MaxLength = 11
        txtaddress.MaxLength = 50
        txtlastname.MaxLength = 15
        txtfirstname.MaxLength = 15
        txtmname.MaxLength = 10
        cmbsuffixes.MaxLength = 3
        ComboBoX()

        EnrollFmds = New List(Of Fmd)()
        AssignSelectedToCurrentReader()

        Try
            AssignSelectedToCurrentReader()
            If selectedreader Is Nothing Then
                SendMessage(Action.SendMessage, "No reader selected")
            Else
                SendMessage(Action.SendMessage, "Place the finger on the reader")
            End If
        Catch ex As Exception
            'SendMessage(Action.SendMessage, "Error: " & ex.Message)
        End Try

        bdate.MinDate = New DateTime(1990, 1, 1)

        bdate.MaxDate = DateTime.Now

        If Not OpenReader() Then
            Me.Close()
            Exit Sub
        End If

        If Not StartCaptureAsync(AddressOf OnCapturedRegistration) Then
            MessageBox.Show("Error on fingerprint device")
            Exit Sub
        End If
    End Sub

    Public Sub FixLabel()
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
    End Sub

    Public Sub ValidationForBirthDate()
        Dim currentDate As DateTime = DateTime.Now
        Dim defaultYear As Integer = currentDate.Year

        If defaultYear < 2020 Then
            defaultYear += 1
        End If

        If defaultYear = 2026 Then
            defaultYear += 1
        End If

        bdate.Value = New DateTime(defaultYear, currentDate.Month, currentDate.Day)
    End Sub

#Region "All About To Capture A Fingerprint and Convert Fingerprint to xml string"
    Public Sub OnCapturedRegistration(ByVal captureResult As CaptureResult)
        Try
            If Not CheckCaptureResult(captureResult) Then Return

            For Each fiv As Fid.Fiv In captureResult.Data.Views
                SendMessage1(Action.SendBitmap, CreateBitmap(fiv.RawImage, fiv.Width, fiv.Height))
            Next
            count += 1

            Dim resultConversion As DataResult(Of Fmd) = FeatureExtraction.CreateFmdFromFid(captureResult.Data, Formats.Fmd.ANSI)

            If resultConversion.ResultCode <> Constants.ResultCode.DP_SUCCESS Then
                Throw New Exception("" & resultConversion.ResultCode.ToString())
            End If

            EnrollFmds.Add(resultConversion.Data)

            SendMessage(Action.SendMessage, "A finger was captured.  " & vbCrLf & "Count:  " & (count.ToString()))

            If count >= 3 Then
                Dim resultEnrollment As DataResult(Of Fmd) = DPUruNet.Enrollment.CreateEnrollmentFmd(Formats.Fmd.ANSI, EnrollFmds)

                If resultEnrollment.ResultCode = ResultCode.DP_SUCCESS Then
                    fmdenrollmentxml = Fmd.SerializeXml(resultEnrollment.Data)

                    SendMessage(Action.SendMessage, "An enrollment of fingerprint was successfully created.")
                    SendMessage(Action.SendMessage, "Place a finger on the reader.")
                    count = 0
                    EnrollFmds.Clear()
                    Return
                ElseIf (resultEnrollment.ResultCode = Constants.ResultCode.DP_ENROLLMENT_INVALID_SET) Then
                    SendMessage(Action.SendMessage, "Enrollment of fingerprint was unsuccessful. Please try again.")
                    SendMessage(Action.SendMessage, "Place a finger on the reader.")
                    count = 0
                    EnrollFmds.Clear()
                    Return
                End If
            End If

            SendMessage(Action.SendMessage, "Now place the same finger on the reader.")
        Catch ex As Exception
            SendMessage(Action.SendMessage, "" & ex.Message)
        End Try
    End Sub

    Private Enum Action
        SendMessage
        SendBitmap
    End Enum

    Private Delegate Sub SendMessageCallback(ByVal action As Action, ByVal payload As String)

    Private Sub SendMessage(ByVal action As Action, ByVal payload As String)
        On Error Resume Next

        If Me.txtcount.InvokeRequired Then
            Dim d As New SendMessageCallback(AddressOf SendMessage)
            Me.Invoke(d, New Object() {action, payload})
        Else
            Select Case action
                Case Action.SendMessage
                    ' Add the new message
                    Me.txtcount.Text += payload & vbCrLf & vbCrLf

                    Dim maxLength As Integer = 1000
                    If txtcount.Text.Length > maxLength Then
                        txtcount.Text = txtcount.Text.Substring(txtcount.Text.Length - maxLength)
                    End If

                    ' Automatically scroll to the bottom
                    Me.txtcount.SelectionStart = Me.txtcount.TextLength
                    Me.txtcount.ScrollToCaret()
            End Select
        End If
    End Sub


    Private Delegate Sub SendMessageCallbackImage(ByVal action As Action, ByVal payload As Object)
    Private Sub SendMessage1(ByVal action As Action, ByVal payload As Object)
        On Error Resume Next

        If Me.fingerviewerpicture.InvokeRequired Then
            Dim d As New SendMessageCallbackImage(AddressOf SendMessage1)
            Me.Invoke(d, New Object() {action, payload})
        Else
            Select Case action
                Case Action.SendBitmap
                    Me.fingerviewerpicture.Image = DirectCast(payload, Bitmap)
                    Me.fingerviewerpicture.Refresh()
                Case Action.SendMessage
                    MessageBox.Show(DirectCast(payload, String))
            End Select
        End If
    End Sub

    Private Sub FormStudentRegistration_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        CancelCaptureAndCloseReader(AddressOf Me.OnCapturedRegistration)
    End Sub
#End Region

    Private Sub ReloadData()
        For Each ctrl As Control In Form1.MainPanel.Controls
            If TypeOf ctrl Is RegisteredStudent Then
                Dim panel As RegisteredStudent = CType(ctrl, RegisteredStudent)
                panel.DisplayStudent()
                Exit For
            End If
        Next
        txtlastname.Text = ""
        txtfirstname.Text = ""
        txtmname.Text = ""
        txtLRN.Text = ""
        txtstudentNo.Text = ""
        male.Checked = False
        female.Checked = False
        txtgdName.Text = ""
        txtgdnContact.Text = ""
        txtaddress.Text = ""
        fmdenrollmentxml = ""
        imagePath = ""
        cmbgradelevel.SelectedIndex = -1
        fmdenrollmentxml = ""
        fingerviewerpicture.Image = Nothing
        studentPic.Image = Nothing
        cmbsuffixes.Text = ""
    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub


#Region "Save And Update Function"
    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Using openFileDialog As New OpenFileDialog()
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp|All Files|*.*"
            openFileDialog.Title = "Select an Image"
            If openFileDialog.ShowDialog() = DialogResult.OK Then
                imagePath = openFileDialog.FileName
                studentPic.Image = Image.FromFile(imagePath)
            Else
                imagePath = String.Empty
            End If
        End Using
    End Sub
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If GetActiveSchoolYear() = 0 Then
            MessageBox.Show("You cannot add a schedule because there is no active school year.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Dim gender As String = If(male.Checked, "Male", "Female")
        Dim bdates As String = bdate.Value.ToString("yyyy-MM-dd")
        Dim age As Integer = DateTime.Now.Year - bdate.Value.Year

        If age < 5 Then
            MessageBox.Show("Birthdate must be at least 5 years old.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If String.IsNullOrWhiteSpace(txtlastname.Text) OrElse
       String.IsNullOrWhiteSpace(txtfirstname.Text) OrElse
       String.IsNullOrWhiteSpace(txtLRN.Text) OrElse
       String.IsNullOrWhiteSpace(txtstudentNo.Text) OrElse
       String.IsNullOrWhiteSpace(txtaddress.Text) OrElse
       String.IsNullOrWhiteSpace(txtgdName.Text) OrElse
       String.IsNullOrWhiteSpace(txtgdnContact.Text) Then

            MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If txtstudentNo.Text.Length <> 6 Then
            MessageBox.Show("Student number must be exactly 6 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtstudentNo.Focus()
            Return
        End If

        If txtLRN.Text.Length <> 12 Then
            MessageBox.Show("LRN must be exactly 12 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLRN.Focus()
            Return
        End If

        Dim contactPattern As String = "^09\d{9}$"
        If Not System.Text.RegularExpressions.Regex.IsMatch(txtgdnContact.Text, contactPattern) Then
            MessageBox.Show("Invalid contact number format. Use 09XXXXXXXXX.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not (male.Checked Or female.Checked) Then
            MessageBox.Show("Please Select A Gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        If String.IsNullOrWhiteSpace(fmdenrollmentxml) Then
            MessageBox.Show("Please register your fingerprint first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim fingerprintImageBytes As Byte()
        If fingerviewerpicture.Image IsNot Nothing Then
            Dim resizedFingerprint As Image = ResizeImage(fingerviewerpicture.Image, New Size(300, 300))
            Using ms As New MemoryStream()
                resizedFingerprint.Save(ms, Imaging.ImageFormat.Png)
                fingerprintImageBytes = ms.ToArray()
                If fingerprintImageBytes.Length > (64 * 1024 * 1024) Then
                    MessageBox.Show("Fingerprint image is too large.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using
        Else
            MessageBox.Show("Fingerprint image not found or blank.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' === Convert student photo to byte array (with resizing) ===
        Dim studentImageBytes As Byte()
        If studentPic.Image IsNot Nothing Then
            ' Resize the student photo to a target size (adjust dimensions as needed)
            Dim resizedStudentPhoto As Image = ResizeImage(studentPic.Image, New Size(300, 300))
            Using ms As New MemoryStream()
                resizedStudentPhoto.Save(ms, Imaging.ImageFormat.Png)
                studentImageBytes = ms.ToArray()
                If studentImageBytes.Length > (64 * 1024 * 1024) Then
                    MessageBox.Show("Student photo is too large.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
            End Using
        Else
            MessageBox.Show("Student photo is missing.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' === Use Using block for safe connection handling ===
        Using conn As New MySqlConnection(connection.ConnectionString)
            conn.Open()
            Try
                ' Check for duplicates
                Using checkLRNCmd As New MySqlCommand("SELECT COUNT(*) FROM tbl_students WHERE lrn = @lrn", conn)
                    checkLRNCmd.Parameters.AddWithValue("@lrn", txtLRN.Text.Trim)
                    If Convert.ToInt32(checkLRNCmd.ExecuteScalar()) > 0 Then
                        MessageBox.Show($"This LRN '{txtLRN.Text}' is already existing.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                Using checkStudentNoCmd As New MySqlCommand("SELECT COUNT(*) FROM tbl_students WHERE studentNumber = @no", conn)
                    checkStudentNoCmd.Parameters.AddWithValue("@no", txtstudentNo.Text.Trim)
                    If Convert.ToInt32(checkStudentNoCmd.ExecuteScalar()) > 0 Then
                        MessageBox.Show($"This Student Number '{txtstudentNo.Text}' is already existing.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                Using checkNameCmd As New MySqlCommand("SELECT COUNT(*) FROM tbl_students WHERE lastname = @lastname AND firstname = @firstname", conn)
                    checkNameCmd.Parameters.AddWithValue("@lastname", txtlastname.Text.Trim)
                    checkNameCmd.Parameters.AddWithValue("@firstname", txtfirstname.Text.Trim)
                    If Convert.ToInt32(checkNameCmd.ExecuteScalar()) > 0 Then
                        MessageBox.Show($"A student with this Name '{txtfirstname.Text} {txtlastname.Text}' is already existing.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' Insert the student
                Dim insertQuery As String = "
            INSERT INTO tbl_students (
                lastname, firstname, middlename, lrn, studentNumber, gender,
                guardian, gdnContact, address, fingerprint, fpimage, imageData, birthDate,
                status, gradelvlID, suffix, schoolyrID, isPromoted
            ) VALUES (
                @lname, @fname, @mname, @lrn, @studentNo, @gender,
                @guardian, @gdnContact, @address, @fp, @fpimage, @image, @bDate,
                @status, @gradelvlID, @suffix, @syID, @isPromoted
            )"

                Using insertCmd As New MySqlCommand(insertQuery, conn)
                    insertCmd.Parameters.AddWithValue("@lname", txtlastname.Text.Trim)
                    insertCmd.Parameters.AddWithValue("@fname", txtfirstname.Text.Trim)
                    insertCmd.Parameters.AddWithValue("@mname", txtmname.Text.Trim)
                    insertCmd.Parameters.AddWithValue("@lrn", txtLRN.Text.Trim)
                    insertCmd.Parameters.AddWithValue("@studentNo", txtstudentNo.Text.Trim)
                    insertCmd.Parameters.AddWithValue("@gender", gender)
                    insertCmd.Parameters.AddWithValue("@guardian", txtgdName.Text.Trim)
                    insertCmd.Parameters.AddWithValue("@gdnContact", txtgdnContact.Text.Trim)
                    insertCmd.Parameters.AddWithValue("@address", txtaddress.Text.Trim)
                    insertCmd.Parameters.AddWithValue("@fp", fmdenrollmentxml)
                    insertCmd.Parameters.AddWithValue("@fpimage", fingerprintImageBytes)
                    insertCmd.Parameters.AddWithValue("@image", studentImageBytes)
                    insertCmd.Parameters.AddWithValue("@bDate", bdates)
                    insertCmd.Parameters.AddWithValue("@status", "Active")
                    insertCmd.Parameters.AddWithValue("@gradelvlID", cmbgradelevel.SelectedValue)
                    insertCmd.Parameters.AddWithValue("@suffix", cmbsuffixes.Text.Trim)
                    insertCmd.Parameters.AddWithValue("@syID", GetActiveSchoolYear())
                    insertCmd.Parameters.AddWithValue("@isPromoted", "TRUE")

                    If insertCmd.ExecuteNonQuery() > 0 Then
                        MessageBox.Show("Student Successfully Registered", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        ReloadData()
                    Else
                        MessageBox.Show("Failed to register student.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using

            Catch ex As Exception
                MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim updateQuery As String = "
            UPDATE tbl_students
            SET
                status = @status
            WHERE
                studentID = @ID
"
        Dim updateParameters As MySqlParameter() = {
            New MySqlParameter("@status", "Inactive"),
            New MySqlParameter("@ID", studentID)
        }

        Dim rowsAffected As Integer = ExecuteUpdateQuery(updateQuery, updateParameters)

        If rowsAffected > 0 Then
            MessageBox.Show("Student Deleted Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ReloadData()
            studentID = 0
        ElseIf rowsAffected = 0 Then
            MessageBox.Show("No Value To Delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub



    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim contactPattern As String = "^09\d{9}$"
        If Not System.Text.RegularExpressions.Regex.IsMatch(txtgdnContact.Text, contactPattern) Then
            MessageBox.Show("Invalid contact number format. Use 09XXXXXXXXX.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim age As Integer = DateTime.Now.Year - bdate.Value.Year
        If age < 5 Then
            MessageBox.Show("Birthdate must be at least 5 years old.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Dim gender As String = If(male.Checked, "Male", "Female")
        Dim bdates As String = bdate.Value.ToString("yyyy-MM-dd")

        Try
            ' Basic Validations
            If Not (male.Checked Or female.Checked) Then
                MessageBox.Show("Please select a gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If String.IsNullOrWhiteSpace(txtlastname.Text) OrElse
           String.IsNullOrWhiteSpace(txtfirstname.Text) OrElse
           String.IsNullOrWhiteSpace(txtLRN.Text) OrElse
           String.IsNullOrWhiteSpace(txtstudentNo.Text) OrElse
           String.IsNullOrWhiteSpace(txtaddress.Text) OrElse
           String.IsNullOrWhiteSpace(txtgdName.Text) OrElse
           String.IsNullOrWhiteSpace(txtgdnContact.Text) Then

                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If txtstudentNo.Text.Length <> 6 Then
                MessageBox.Show("Student number must be exactly 12 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtstudentNo.Focus()
                Return
            End If

            If txtLRN.Text.Length <> 12 Then
                MessageBox.Show("LRN must be exactly 12 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtLRN.Focus()
                Return
            End If

            If String.IsNullOrWhiteSpace(imagePath) Then
                MessageBox.Show("Please add an image.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If String.IsNullOrWhiteSpace(fmdenrollmentxml) Then
                MessageBox.Show("Please register your fingerprint.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' Gamit ang Using block para sa connection
            Using connection As New MySqlConnection(connectionString)
                connection.Open()

                ' Validate Unique LRN
                Dim checkLRNQuery As String = "SELECT COUNT(*) FROM tbl_students WHERE lrn = @lrn AND studentID <> @ID AND status = 'Active'"
                Using checkLRNCmd As New MySqlCommand(checkLRNQuery, connection)
                    checkLRNCmd.Parameters.AddWithValue("@lrn", txtLRN.Text.Trim)
                    checkLRNCmd.Parameters.AddWithValue("@ID", studentID)
                    If Convert.ToInt32(checkLRNCmd.ExecuteScalar()) > 0 Then
                        MessageBox.Show($"This LRN '{txtLRN.Text}' already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' Validate Unique Student Number
                Dim checkStudentNoQuery As String = "SELECT COUNT(*) FROM tbl_students WHERE studentNumber = @no AND studentID <> @ID AND status = 'Active'"
                Using checkStudentNoCmd As New MySqlCommand(checkStudentNoQuery, connection)
                    checkStudentNoCmd.Parameters.AddWithValue("@no", txtstudentNo.Text.Trim)
                    checkStudentNoCmd.Parameters.AddWithValue("@ID", studentID)
                    If Convert.ToInt32(checkStudentNoCmd.ExecuteScalar()) > 0 Then
                        MessageBox.Show($"This Student Number '{txtstudentNo.Text}' already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                ' Validate Unique Name
                Dim checkNameQuery As String = "SELECT COUNT(*) FROM tbl_students WHERE lastname = @lastname AND firstname = @firstname AND studentID <> @ID AND status = 'Active'"
                Using checkNameCmd As New MySqlCommand(checkNameQuery, connection)
                    checkNameCmd.Parameters.AddWithValue("@lastname", txtlastname.Text.Trim)
                    checkNameCmd.Parameters.AddWithValue("@firstname", txtfirstname.Text.Trim)
                    checkNameCmd.Parameters.AddWithValue("@ID", studentID)
                    If Convert.ToInt32(checkNameCmd.ExecuteScalar()) > 0 Then
                        MessageBox.Show($"A student with this name '{txtfirstname.Text} {txtlastname.Text}' already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End Using

                If Checkifalreadyenrolled(studentID, connection) Then
                    If cmbgradelevel.SelectedValue <> GetStudentGradeLevel(studentID, connection) Then
                        MessageBox.Show("You cannot update the grade level for this student because they are already assigned or pending enrollment.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                End If

                ' Prepare the update query.
                Dim updateQuery As String = "
                UPDATE tbl_students
                SET
                    lrn = @lrn,
                    studentNumber = @studentNo,
                    lastname = @lastname,
                    firstname = @firstname,   
                    middlename = @middlename,
                    gender = @gender,
                    suffix = @suffix,
                    guardian = @guardian,
                    gdnContact = @gdnContact,
                    address = @address,
                    fingerprint = @fingerprint,
                    imageData = @imageData,
                    birthDate = @birthDate,
                    gradelvlID = @gradelvlID
                WHERE studentID = @ID"

                Using updateCmd As New MySqlCommand(updateQuery, connection)
                    updateCmd.Parameters.AddWithValue("@lrn", txtLRN.Text)
                    updateCmd.Parameters.AddWithValue("@studentNo", txtstudentNo.Text)
                    updateCmd.Parameters.AddWithValue("@lastname", txtlastname.Text)
                    updateCmd.Parameters.AddWithValue("@firstname", txtfirstname.Text)
                    updateCmd.Parameters.AddWithValue("@middlename", txtmname.Text)
                    updateCmd.Parameters.AddWithValue("@gender", gender)
                    updateCmd.Parameters.AddWithValue("@guardian", txtgdName.Text)
                    updateCmd.Parameters.AddWithValue("@gdnContact", txtgdnContact.Text)
                    updateCmd.Parameters.AddWithValue("@address", txtaddress.Text)
                    updateCmd.Parameters.AddWithValue("@fingerprint", fmdenrollmentxml)
                    updateCmd.Parameters.AddWithValue("@imageData", imagePath)
                    updateCmd.Parameters.AddWithValue("@birthDate", bdate.Value.ToString("yyyy-MM-dd"))
                    updateCmd.Parameters.AddWithValue("@gradelvlID", cmbgradelevel.SelectedValue)
                    updateCmd.Parameters.AddWithValue("@suffix", cmbsuffixes.Text)
                    updateCmd.Parameters.AddWithValue("@ID", studentID)

                    Dim rowsAffected As Integer = updateCmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        MessageBox.Show("Student record updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        ReloadData()
                        studentID = 0
                    Else
                        MessageBox.Show("No changes were made.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function Checkifalreadyenrolled(ID As Integer, conn As MySqlConnection) As Boolean
        Try
            Dim query As String = "SELECT COUNT(*) FROM tblenrolled WHERE studentID = @ID AND schoolyrID = @schoolyrID AND status IN ('Assigned', 'Pending')"
            Using cmdcheck As New MySqlCommand(query, conn)
                cmdcheck.Parameters.Add("@ID", MySqlDbType.Int32).Value = ID
                cmdcheck.Parameters.Add("@schoolyrID", MySqlDbType.Int32).Value = GetActiveSchoolYear()
                Dim count As Integer = Convert.ToInt32(cmdcheck.ExecuteScalar())
                Return count > 0
            End Using
        Catch ex As Exception
            MessageBox.Show("Error in Checkifalreadyenrolled: " & ex.Message)
        End Try
        Return False
    End Function


    Private Function GetStudentGradeLevel(studentID As Integer, conn As MySqlConnection) As Integer
        Dim gradeLevelID As Integer = -1
        Try
            Dim query As String = "SELECT gradelvlID FROM tbl_students WHERE studentID = @studentID"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@studentID", studentID)
                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing Then
                    gradeLevelID = Convert.ToInt32(result)
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error getting student's grade level: " & ex.Message)
        End Try
        Return gradeLevelID
    End Function


    Public Function CheckIfPromoted(studentID As Integer, syID As Integer) As Boolean
        Try
            OpenConnection()

            Dim query As String = $"SELECT isPromoted FROM tbl_student WHERE studentID = @studentID"

            Dim cmdcheck As New MySqlCommand(query, connection)

            cmdcheck.Parameters.AddWithValue("@studentID", studentID)

            If IsDBNull(cmdcheck.ExecuteScalar()) OrElse cmdcheck.ExecuteScalar Is Nothing Then
                Return True
            Else
                Return cmdcheck.ExecuteScalar() = "TRUE"
            End If

            Dim result As Integer = Convert.ToInt32(cmdcheck.ExecuteScalar())
            Return result > 0
        Catch ex As Exception
            Return False
        Finally
            CloseConnection()
        End Try
    End Function



    Private Sub female_CheckedChanged(sender As Object, e As EventArgs) Handles female.CheckedChanged
        If female.Checked = True Then
            cmbsuffixes.Text = " "
            cmbsuffixes.Enabled = False
        Else
            cmbsuffixes.Enabled = True
        End If
    End Sub
    Public Sub ComboBoX()
        Dim query As String = "SELECT academicID, academic FROM tbl_academics WHERE status = 'Active'"
        BindComboBox(cmbboxacademic, query, "academic", "academicID")
    End Sub



    Public Function GetStudentGrade(studentID As Integer) As Integer
        Dim grade As Integer = 0
        Dim query As String = "SELECT grade FROM tbl_gradelvl WHERE gradelvlID = (SELECT gradelvlID FROM tbl_studentgwa WHERE studentID = @studentID)"

        Try
            If connection.State = ConnectionState.Closed Then connection.Open()

            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@studentID", studentID)

                grade = Convert.ToInt32(cmd.ExecuteScalar()) ' Assuming only one result is returned
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            If connection.State = ConnectionState.Open Then connection.Close()
        End Try

        Return grade
    End Function



    Private Sub cmbboxacademic_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbboxacademic.SelectedIndexChanged
        Dim querygrade As String = $"SELECT grade, gradelvlID FROM tbl_gradelvl WHERE academicID = {cmbboxacademic.SelectedValue} AND status = 'Active'"
        BindComboBox(cmbgradelevel, querygrade, "grade", "gradelvlID")

        Dim selectedLevel As String = cmbboxacademic.Text.ToLower()
        If selectedLevel = "elementary" Then
            Guna2HtmlLabel8.Text = "Grade"
        Else
            Guna2HtmlLabel8.Text = "Kinder"
        End If
    End Sub




#End Region
End Class
