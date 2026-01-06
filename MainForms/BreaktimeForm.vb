Imports MySql.Data.MySqlClient
Public Class BreaktimeForm
    Private Sub BreaktimeForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Guna2HtmlLabel5.Text = "For AM Class:"
        Guna2HtmlLabel1.Text = "For PM Class:"
        Guna2HtmlLabel5.Text = "For AM Class:"
        Guna2HtmlLabel2.Text = "Start"
        Guna2HtmlLabel4.Text = "End"
        Guna2HtmlLabel2.Text = "Start"
        Guna2HtmlLabel6.Text = "End"

    End Sub

    Private Sub Guna2Button1_Click(sender As Object, e As EventArgs) Handles Guna2Button1.Click
        Me.Close()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click

    End Sub

    Public Function GetAMClASS() As Integer
        Dim count As Integer = 0
        Dim query As String = "SELECT COUNT(*) FROM tbl_sections s " &
                              "LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID " &
                              "WHERE g.meridian = 'AM'"

        Using connection As New MySqlConnection(connectionstring)
            connection.Open()
            Using cmd As New MySqlCommand(query, connection)
                count = Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Using

        Return count
    End Function

End Class