Imports MySql.Data.MySqlClient
Imports System.Security.Cryptography
Imports System.Text.RegularExpressions
Imports System.Net.Http
Imports Guna.UI2.WinForms
Imports System.Text
Imports System.Net
Imports System.IO
Imports Newtonsoft.Json.Linq
Imports Newtonsoft.Json
Module GlobaFunction
    Public Sub CapitalizeFirstLetter(sender As Object, e As EventArgs)
        Dim txtBox As Guna.UI2.WinForms.Guna2TextBox = TryCast(sender, Guna.UI2.WinForms.Guna2TextBox)
        If txtBox IsNot Nothing AndAlso txtBox.Text.Length > 0 Then
            txtBox.Text = StrConv(txtBox.Text, VbStrConv.ProperCase)
            txtBox.SelectionStart = txtBox.Text.Length
        End If
    End Sub
    Public Sub ValidateInput(sender As Object, e As KeyPressEventArgs)
        If Char.IsControl(e.KeyChar) Then Return

        If Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
            Return
        End If

        Dim tb As Guna2TextBox = TryCast(sender, Guna2TextBox)
        If tb Is Nothing Then Return

        Dim selectionStart As Integer = tb.SelectionStart
        Dim selectionLength As Integer = tb.SelectionLength
        Dim newText As String = tb.Text.Substring(0, selectionStart) & e.KeyChar & tb.Text.Substring(selectionStart + selectionLength)

        Dim value As Integer
        If Integer.TryParse(newText, value) Then
            If value > 100 Then
                e.Handled = True
            End If
        End If
    End Sub
    Public Function GetActiveSchoolYear() As Integer
        Dim schoolyrID As Integer = 0
        Try
            OpenConnection()
            Using cmd As New MySqlCommand("SELECT schoolyrID FROM tbl_schoolyr WHERE status = 'Active' LIMIT 1", connection)
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    schoolyrID = Convert.ToInt32(result)
                Else
                    MessageBox.Show("No active school year found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using
        Catch ex As Exception
            'MessageBox.Show("Error fetching school year: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
        Return schoolyrID
    End Function

    ' Function to check active quarter and school year
    Public Function ValidateActiveQuarterAndSchoolYear(ByRef quarterID As Integer, ByRef syID As Integer) As Boolean
        quarterID = GetActiveQuarterInfo().Item1
        syID = GetActiveSchoolYear()

        If quarterID = 0 AndAlso syID = 0 Then
            MessageBox.Show("No active quarter and school year found.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        ElseIf quarterID = 0 Then
            MessageBox.Show("No active quarter found.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        ElseIf syID = 0 Then
            MessageBox.Show("No active school year found.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

    Public Function GetActiveSchoolYearString() As String
        Dim schoolyr As String = "N/A"
        Try
            OpenConnection()
            Using cmd As New MySqlCommand("
            SELECT 
            CONCAT(YEAR(startyr), ' - ', YEAR(endyr)) AS schoolyear
            FROM tbl_schoolyr 
            WHERE status = 'Active' 
            LIMIT 1;", connection)
                Dim result As Object = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    schoolyr = result.ToString()
                End If
            End Using
        Catch ex As Exception
            'MessageBox.Show("Error fetching school year: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try
        Return schoolyr
    End Function

    Public Function TransmuteGrade(initialGrade As Decimal) As Integer
        Dim gradeMap As (Decimal, Decimal, Integer)() = {
        (98.4, 99.99, 99), (96.8, 98.39, 98), (95.2, 96.79, 97), (93.6, 95.19, 96),
        (92.0, 93.59, 95), (90.4, 91.99, 94), (88.8, 90.39, 93), (87.2, 88.79, 92),
        (85.6, 87.19, 91), (84.0, 85.59, 90), (82.4, 83.99, 89), (80.8, 82.39, 88),
        (79.2, 80.79, 87), (77.6, 79.19, 86), (76.0, 77.59, 85), (74.4, 75.99, 84),
        (72.8, 74.39, 83), (71.2, 72.79, 82), (69.6, 71.19, 81), (68.0, 69.59, 80),
        (66.4, 67.99, 79), (64.8, 66.39, 78), (63.2, 64.79, 77), (61.6, 63.19, 76),
        (60.0, 61.59, 75), (56.0, 59.99, 74), (52.0, 55.99, 73), (48.0, 51.99, 72),
        (44.0, 47.99, 71), (40.0, 43.99, 70), (36.0, 39.99, 69), (32.0, 35.99, 68),
        (28.0, 31.99, 67), (24.0, 27.99, 66), (20.0, 23.99, 65), (16.0, 19.99, 64),
        (12.0, 15.99, 63), (8.0, 11.99, 62), (4.0, 7.99, 61), (0.0, 3.99, 60)
    }

        For Each range In gradeMap
            If initialGrade >= range.Item1 AndAlso initialGrade <= range.Item2 Then
                Return range.Item3
            End If
        Next
        Return 100
    End Function

    Public Sub LogAuditTrail(userID As Integer, actions As String)
        Dim sql As String = "INSERT INTO tbl_audit (userID, actions, Date, Time) " &
                        "VALUES (@UserID, @Actions, @Date, STR_TO_DATE(@Time, '%h:%i %p'))"
        Dim success As Boolean = ExecuteInsertQuery(sql,
        New MySqlParameter("@UserID", MySqlDbType.Int32) With {.Value = userID},
        New MySqlParameter("@Actions", MySqlDbType.VarChar) With {.Value = actions},
        New MySqlParameter("@Date", MySqlDbType.VarChar) With {.Value = DateTime.Now.ToString("yyyy-MM-dd")},
        New MySqlParameter("@Time", MySqlDbType.VarChar) With {.Value = DateTime.Now.ToString("hh:mm tt")}
    )

        If Not success Then MessageBox.Show("Error logging audit trail.")
    End Sub

    Public Function HashText(input As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = Encoding.UTF8.GetBytes(input)
            Dim hash As Byte() = sha256.ComputeHash(bytes)
            Return BitConverter.ToString(hash).Replace("-", "").ToLower()
        End Using
    End Function
    Public Function GetExactDate() As String
        Dim apiUrl As String = "https://timeapi.io/api/Time/current/zone?timeZone=Asia%2FManila"
        Try
            Using client As New HttpClient()
                ' Synchronously wait for the API response
                Dim response = client.GetAsync(apiUrl).Result
                If response.IsSuccessStatusCode Then
                    Dim jsonResult = response.Content.ReadAsStringAsync().Result
                    Dim jsonObj As JObject = JObject.Parse(jsonResult)
                    ' The API returns the date in the "date" field (e.g., "2025-03-12")
                    Dim apiDate As String = jsonObj("date").ToString()
                    Return apiDate
                Else
                    ' If the API returns a non-success status, fallback to the local system date
                    Return DateTime.Now.ToString("yyyy-MM-dd")
                End If
            End Using
        Catch ex As Exception
            ' If any exception occurs, use the local system date as a fallback
            Return DateTime.Now.ToString("yyyy-MM-dd")
        End Try
    End Function
    Public Function GetCurrentDayFromAPI() As String
        Try
            Dim url As String = "https://timeapi.io/api/Time/current/zone?timeZone=Asia%2FManila"
            Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            request.Method = "GET"
            request.Timeout = 5000

            Using response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
                Using reader As New StreamReader(response.GetResponseStream())
                    Dim jsonResponse As String = reader.ReadToEnd()
                    Dim jsonData As JObject = JObject.Parse(jsonResponse)
                    Dim currentDay As String = jsonData("dayOfWeek").ToString()
                    Return currentDay
                End Using
            End Using
        Catch ex As WebException
            'MessageBox.Show("Network error: Unable to fetch current day. Check your internet connection.", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As JsonException
            'MessageBox.Show("Error parsing API response. Response might be invalid.", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            'MessageBox.Show("Error retrieving day from API: " & ex.Message, "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        Return DateTime.Now.DayOfWeek.ToString()
    End Function

    Public Function GetTimeFromAPI() As DateTime
        Try
            Dim url As String = "https://timeapi.io/api/Time/current/zone?timeZone=Asia%2FManila"
            Dim request As HttpWebRequest = CType(WebRequest.Create(url), HttpWebRequest)
            request.Method = "GET"
            request.Timeout = 5000 ' 5-second timeout

            Using response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
                Using reader As New StreamReader(response.GetResponseStream())
                    Dim jsonResponse As String = reader.ReadToEnd()

                    ' DEBUG: Print the JSON response
                    Debug.WriteLine("API Response: " & jsonResponse)

                    Dim jsonData As JObject = JObject.Parse(jsonResponse)
                    Dim dateTimeString As String = jsonData("dateTime").ToString()
                    Dim apiDateTime As DateTime = DateTime.Parse(dateTimeString)

                    Return apiDateTime
                End Using
            End Using

        Catch ex As WebException
            'MessageBox.Show("Network error: Unable to fetch current time. Check your internet connection.", "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            'MessageBox.Show("Error retrieving time from API: " & ex.Message, "API Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' If API fails, use system time
        Return DateTime.Now
    End Function

    Public Function GetActiveQuarterInfo() As (Integer, String)
        Dim query As String = "SELECT quarterID, quarter FROM tbl_quarter WHERE status = 'Active' LIMIT 1"
        Dim quarterID As Integer = 0
        Dim quarter As String = ""

        Try
            OpenConnection()
            Using cmd As New MySqlCommand(query, connection)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        quarterID = Convert.ToInt32(reader("quarterID")) ' Ensure quarterID is Integer
                        quarter = reader("quarter").ToString()
                    Else
                        MessageBox.Show("Theres No Active Quarter.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            End Using
        Catch ex As Exception
            'MessageBox.Show("Database error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try

        Return (quarterID, quarter) ' (Integer, String)
    End Function



    Public Function EncryptText(plainText As String, key As String) As String
        Dim aes As New AesManaged()
        Dim keyBytes As Byte() = Text.Encoding.UTF8.GetBytes(key.PadRight(32))
        aes.Key = keyBytes
        aes.IV = New Byte(15) {} ' 16-byte IV

        Dim encryptor As ICryptoTransform = aes.CreateEncryptor()
        Dim inputBytes As Byte() = Text.Encoding.UTF8.GetBytes(plainText)
        Dim encryptedBytes As Byte() = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length)

        Return Convert.ToBase64String(encryptedBytes)
    End Function
    Public Function GetActiveIPAddress() As String
        Dim activeIP As String = ""

        Try
            OpenConnection()

            ' Retrieve the IP where status is Active
            Dim cmd As New MySqlCommand("SELECT ip FROM tbl_api WHERE status = 'Active' LIMIT 1", connection)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                activeIP = reader("ip").ToString()
            End If

            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error retrieving IP Address: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            CloseConnection()
        End Try

        Return activeIP
    End Function
    Public Function GetCurrentTime()
        Dim currentTime As DateTime = GetTimeFromAPI()
        Dim formattedTime As String = currentTime.ToString("hh:mm tt") ' 12-hour format with AM/PM
    End Function
End Module
