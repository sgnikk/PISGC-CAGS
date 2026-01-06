Imports MySql.Data.MySqlClient
Public Class Form1

    Public AdminID As Integer
    Public StaffID As Integer
    Dim isCollapsed As Boolean = True
    Dim activeButton As Guna.UI2.WinForms.Guna2Button = Nothing
    Private OriginalMainPanelLeft As Integer
    Private OriginalMainPanelWidth As Integer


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

    Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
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

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        SetActiveButton(Guna2Button1)
        Timer1.Interval = 10

        Dim newForm As New RegisteredStudent With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Show()

        Using forms As New logInForm
            forms.Close()
            forms.Visible = False
            forms.Hide()
        End Using
    End Sub

    Private Sub Guna2Button2_Click(sender As Object, e As EventArgs) Handles Guna2Button2.Click
        SetActiveButton(Guna2Button2)
        Timer1.Interval = 10

        Dim newForm As New schedulepanel With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Guna2Button3_Click(sender As Object, e As EventArgs) Handles Guna2Button3.Click
        SetActiveButton(Guna2Button3)
        Timer1.Interval = 10
        Dim newForm As New stdtlistpanel With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Guna2Button4_Click(sender As Object, e As EventArgs) Handles Guna2Button4.Click
        SetActiveButton(Guna2Button4)
        Timer1.Interval = 10
        Dim newForm As New stdattendancepanel With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Guna2Button5_Click(sender As Object, e As EventArgs) Handles Guna2Button5.Click
        SetActiveButton(Guna2Button5)
        Timer1.Interval = 10
        Dim newForm As New studentgradepanel With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Guna2Button6_Click(sender As Object, e As EventArgs) Handles Guna2Button6.Click
        SetActiveButton(Guna2Button6)
        Dim newForm As New reportpanel With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Guna2Button7_Click(sender As Object, e As EventArgs) Handles Guna2Button7.Click
        SetActiveButton(Guna2Button7)
        Timer1.Interval = 10
        Dim newForm As New toolspanel With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.LoadMessageTemplates()
        newForm.LoadActiveIP()
        newForm.Show()
    End Sub

    Private Sub Guna2Button8_Click(sender As Object, e As EventArgs) Handles Guna2Button8.Click
        SetActiveButton(Guna2Button8)

        Timer1.Interval = 10

        Dim newForm As New maintenancepanel With {
        .TopLevel = False,
        .Dock = DockStyle.None,
        .Size = MainPanel.ClientSize
    }

        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Show()

        Dim userLevel As String = IsStaff(StaffID)

        If userLevel = "Staff" Then
            Dim staffForm As maintenancepanel = CType(newForm, maintenancepanel)
            For i As Integer = staffForm.Guna2TabControl2.TabPages.Count - 1 To 0 Step -1
                If i <> 7 Then
                    staffForm.Guna2TabControl2.TabPages.RemoveAt(i)
                End If
            Next
        End If
    End Sub






    Private Sub Guna2Button9_Click(sender As Object, e As EventArgs) Handles Guna2Button9.Click
        SetActiveButton(Guna2Button9)
        Timer1.Interval = 10
        Dim newForm As New usermanagementpanelvb With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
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
        LogoutUser(AdminID)
        LogoutUser(StaffID)
    End Sub




    Private Sub Guna2Button11_Click(sender As Object, e As EventArgs) Handles Guna2Button11.Click
        SetActiveButton(Guna2Button11)
        Timer1.Interval = 10
        Dim newForm As New AuditPage With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load
        Guna2HtmlToolTip2.SetToolTip(Guna2Button8, "<b>Maintenance</b>")
        Guna2HtmlToolTip2.SetToolTip(Guna2Button9, "<b>User Management</b>")
        Guna2HtmlToolTip2.SetToolTip(Guna2Button1, "<b>Student Register</b>")
        Guna2HtmlToolTip2.SetToolTip(Guna2Button2, "<b>Schedule</b>")
        Guna2HtmlToolTip2.SetToolTip(Guna2Button3, "<b>Student List</b>")
        Guna2HtmlToolTip2.SetToolTip(Guna2Button4, "<b>Student Attendance</b>")
        Guna2HtmlToolTip2.SetToolTip(Guna2Button5, "<b>Student Grade</b>")
        Guna2HtmlToolTip2.SetToolTip(Guna2Button6, "<b>Report</b>")
        Guna2HtmlToolTip2.SetToolTip(Guna2Button7, "<b>Tools</b>")
        Guna2HtmlToolTip2.SetToolTip(Guna2Button11, "<b>Audit Trail</b>")
        Guna2HtmlToolTip2.SetToolTip(Guna2Button10, "<b>Log Out</b>")
        Guna2HtmlToolTip2.SetToolTip(Guna2Button12, "<b>Archive</b>")
        Label1.Visible = False
        Guna2CirclePictureBox1.Visible = False
        pnlMenu.Width = 45
        OriginalMainPanelLeft = MainPanel.Left
        OriginalMainPanelWidth = MainPanel.Width
        AdjustMainPanel()
        Guna2Button8.PerformClick()
        logInForm.Hide()
        Me.Controls.Add(btn)
        btn.Visible = False

    End Sub

    Public WithEvents btn As New Button

    Private Sub btn_Click(sender As Object, e As EventArgs) Handles btn.Click
        Using forms As New logInForm
            forms.Close()
            forms.Visible = False
            forms.Hide()
        End Using
    End Sub

    Public Function IsStaff(userID As Integer) As String
        Dim con As New MySqlConnection(connectionstring)
        Dim cmd As New MySqlCommand("SELECT userlevel FROM tbl_users WHERE userID = @id", con)

        cmd.Parameters.AddWithValue("@id", userID)

        Try
            con.Open()
            Dim result As Object = cmd.ExecuteScalar()

            If result IsNot Nothing AndAlso result.ToString().ToLower() = "staff" Then
                Return "Staff"
            Else
                Return "Not Staff"
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
            Return "Error"
        Finally
            con.Close()
        End Try
    End Function

    Private Sub Guna2Button12_Click(sender As Object, e As EventArgs) Handles Guna2Button12.Click
        SetActiveButton(Guna2Button12)
        Timer1.Interval = 10
        Dim newForm As New archivepanel With {.TopLevel = False, .Dock = DockStyle.None, .Size = MainPanel.ClientSize}
        MainPanel.Controls.Clear()
        MainPanel.Controls.Add(newForm)
        newForm.Show()
    End Sub
End Class
