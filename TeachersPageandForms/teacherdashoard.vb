Imports System.Net
Imports MySql.Data.MySqlClient

Public Class teacherdashoard

    Dim isCollapsed As Boolean = True
    Dim activeButton As Guna.UI2.WinForms.Guna2Button = Nothing
    Private OriginalMainPanelLeft As Integer
    Private OriginalMainPanelWidth As Integer

    Public TeacherID As Integer
    Public usersID As Integer
    Private Sub teacherdashoard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Guna2HtmlToolTip2.SetToolTip(Guna2Button10, "<b>Log Out</b>")
        Guna2HtmlToolTip2.SetToolTip(btnSchedule, "<b>Schedule</b>")
        Guna2HtmlToolTip2.SetToolTip(btnstdList, "<b>Advisory Class</b>")
        Guna2HtmlToolTip2.SetToolTip(btnstdAttendance, "<b>Student Attendance</b>")
        Guna2HtmlToolTip2.SetToolTip(btnstdgrade, "<b>Student Grade</b>")
        Guna2HtmlToolTip2.SetToolTip(btnassessment, "<b>Assessment</b>")
        Guna2HtmlToolTip2.SetToolTip(btntools, "<b>Tools</b>")
        pnlMenu.Width = 45
        OriginalMainPanelLeft = MainPanel.Left
        OriginalMainPanelWidth = MainPanel.Width
        AdjustMainPanel()
        btnSchedule.PerformClick()
        Me.Controls.Add(btn)
        logInForm.Hide()
        ComputeQuartersAndCheckDeadlines()
    End Sub

    Private Sub btnToggle_Click(sender As Object, e As EventArgs) Handles btnToggle.Click
        isCollapsed = Not isCollapsed
        AdjustMenu()
        SetActiveButton(btnToggle)
    End Sub
    Private Sub AdjustMenu()
        If isCollapsed Then
            pnlMenu.Width = 45
            Guna2HtmlToolTip2.Active = True
            Guna2HtmlToolTip1.SetToolTip(btnToggle, "<b>Expand Menu")

        Else
            pnlMenu.Width = 200
        Guna2HtmlToolTip2.Active = False
        Guna2HtmlToolTip1.SetToolTip(btnToggle, "<b>Collapse Menu")

        End If
        AdjustMainPanel()
    End Sub

    Private Sub AdjustMainPanel()
        If isCollapsed Then
            MainPanel.Left = OriginalMainPanelLeft
            MainPanel.Width = 1500
            MainPanel.Height = 597
            MainPanel.Dock = DockStyle.Fill
        Else
            MainPanel.Left = pnlMenu.Width
            MainPanel.Width = Me.ClientSize.Width - pnlMenu.Width
        End If
    End Sub

    Private Sub teacherdashoard_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        AdjustMainPanel()
    End Sub

    Private Sub SetActiveButton(btn As Guna.UI2.WinForms.Guna2Button)
        If activeButton IsNot Nothing Then
            activeButton.FillColor = Color.FromArgb(248, 249, 250)
            activeButton.BorderThickness = 0

            For Each control As Control In activeButton.Controls
                If TypeOf control Is Panel Then
                    control.Dispose()
                End If
            Next
        End If

        activeButton = btn
        btn.FillColor = Color.FromArgb(233, 236, 239)

        Dim leftBorder As New Panel With {
        .Dock = DockStyle.Left,
        .BackColor = Color.Black,
        .Width = 3
    }
        btn.Controls.Add(leftBorder)
    End Sub


    Private Sub btnstdgrade_Click(sender As Object, e As EventArgs) Handles btnstdgrade.Click
        SetActiveButton(btnstdgrade)
        Timer1.Interval = 10
        Dim newForm As New SubjectGradingPage With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Show()
        ComputeQuartersAndCheckDeadlines()
    End Sub

    Private Sub btnSchedule_Click(sender As Object, e As EventArgs) Handles btnSchedule.Click
        SetActiveButton(btnSchedule)
        Timer1.Interval = 10
        Dim newForm As New teacherpanelsched With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub btntools_Click(sender As Object, e As EventArgs) Handles btntools.Click
        SetActiveButton(btntools)
        Timer1.Interval = 10
        Dim newForm As New toolspanel With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Guna2TextBox1.Visible = False
        newForm.Guna2HtmlLabel1.Visible = False
        newForm.Guna2TextBox2.Visible = False
        newForm.Guna2Button1.Visible = False
        newForm.Guna2Button2.Visible = False
        newForm.Guna2CustomGradientPanel2.Visible = False
        newForm.Guna2CustomGradientPanel3.Visible = False
        newForm.txtipaddress.Visible = False
        newForm.Guna2HtmlLabel3.Visible = False
        newForm.Guna2HtmlLabel4.Visible = False
        newForm.cmbtemplate.Visible = False
        newForm.cmbtemplatelogout.Visible = False
        newForm.Show()
    End Sub

    Private Sub btnstdList_Click(sender As Object, e As EventArgs) Handles btnstdList.Click
        SetActiveButton(btnstdList)
        Timer1.Interval = 10
        Dim newForm As New teacherpanelstdlist With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub btnstdAttendance_Click(sender As Object, e As EventArgs) Handles btnstdAttendance.Click
        SetActiveButton(btnstdAttendance)
        Timer1.Interval = 10
        Dim newForm As New SubjectAttendancePage With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub btnassessment_Click(sender As Object, e As EventArgs) Handles btnassessment.Click
        SetActiveButton(btnassessment)
        Timer1.Interval = 10
        Dim newForm As New teacherpanelassessment With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Guna2Button10_Click(sender As Object, e As EventArgs) Handles Guna2Button10.Click
        SetActiveButton(Guna2Button10)
        Timer1.Interval = 10
        Me.Close()
        logInForm.txtusername.Text = ""
        logInForm.txtpassword.Text = ""
        logInForm.Show()
        LogoutUser(usersID)
    End Sub

    Public WithEvents btn As New Button

    Private Sub btn_Click(sender As Object, e As EventArgs) Handles btn.Click
        Using forms As New logInForm
            forms.Close()
            forms.Visible = False
            forms.Hide()
        End Using
    End Sub

    Private Sub ComputeQuartersAndCheckDeadlines()

        Dim query As String = $"
            SELECT startyr, endyr
            FROM tbl_schoolyr
            WHERE schoolyrID = {GetActiveSchoolYear()};
        "

        Using conn As New MySqlConnection(connectionString)
            Using cmd As New MySqlCommand(query, conn)
                Try
                    conn.Open()
                    Dim reader As MySqlDataReader = cmd.ExecuteReader()

                    If reader.Read() Then
                        Dim startDate As Date = CDate(reader("startyr"))
                        Dim endDate As Date = CDate(reader("endyr"))

                        Dim totalDays As Integer = (endDate - startDate).Days
                        Dim daysPerQuarter As Integer = totalDays \ 4

                        Dim Q1Start As Date = startDate
                        Dim Q1End As Date = Q1Start.AddDays(daysPerQuarter - 1)

                        Dim Q2Start As Date = Q1End.AddDays(1)
                        Dim Q2End As Date = Q2Start.AddDays(daysPerQuarter - 1)

                        Dim Q3Start As Date = Q2End.AddDays(1)
                        Dim Q3End As Date = Q3Start.AddDays(daysPerQuarter - 1)

                        Dim Q4Start As Date = Q3End.AddDays(1)
                        Dim Q4End As Date = endDate

                        'MessageBox.Show(
                        '    $"Q1: {Q1Start:d} - {Q1End:d}" & vbCrLf &
                        '    $"Q2: {Q2Start:d} - {Q2End:d}" & vbCrLf &
                        '    $"Q3: {Q3Start:d} - {Q3End:d}" & vbCrLf &
                        '    $"Q4: {Q4Start:d} - {Q4End:d}"
                        ')

                        Dim today As Date = Date.Today
                        Dim warningMessage As String = ""

                        If (Q1End - today).Days <= 7 AndAlso today <= Q1End Then
                            warningMessage = "Reminder: 1st Quarter is about to end. Please submit all of the student grades."
                        ElseIf (Q2End - today).Days <= 7 AndAlso today <= Q2End Then
                            warningMessage = "Reminder: 2nd Quarter is about to end. Please submit all of the student grades."
                        ElseIf (Q3End - today).Days <= 7 AndAlso today <= Q3End Then
                            warningMessage = "Reminder: 3rd Quarter is about to end. Please submit all of the student grades."
                        ElseIf (Q4End - today).Days <= 7 AndAlso today <= Q4End Then
                            warningMessage = "Reminder: 4th Quarter is about to end. Please submit all of the student grades."
                        End If

                        If warningMessage <> "" Then
                            MessageBox.Show(warningMessage, "⚠️ Grade Submission Reminder", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        End If

                    Else
                        MessageBox.Show("School year not found.")
                    End If

                Catch ex As Exception
                    'MessageBox.Show("Error: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    'Public Function GetActiveQuarter() As String
    '    Dim activeQuarter As String = String.Empty
    '    Dim cmdCheck As New MySqlCommand("SELECT quarter FROM tbl_quarter WHERE status = 'Active'", connection)

    '    Try
    '        connection.Open()
    '        Dim reader As MySqlDataReader = cmdCheck.ExecuteReader()
    '        If reader.Read() Then
    '            activeQuarter = reader("quarter").ToString()
    '        End If
    '        reader.Close()
    '    Catch ex As Exception
    '        MessageBox.Show("Error retrieving active quarter: " & ex.Message)
    '    Finally
    '        connection.Close()
    '    End Try

    '    Return activeQuarter
    'End Function

End Class
