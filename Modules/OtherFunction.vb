Imports MySql.Data.MySqlClient
Module OtherFunction

    Public Function GetGradeLevelsByMeridian(meridian As String) As List(Of Integer)
        Dim gradeLevels As New List(Of Integer)
        Dim query As String = "SELECT DISTINCT g.gradelvlID FROM tbl_sections s " &
                          "LEFT JOIN tbl_gradelvl g ON s.gradelvlID = g.gradelvlID " &
                          "WHERE g.meridian = @meridian"

        Using connection As New MySqlConnection(connectionstring)
            connection.Open()
            Using cmd As New MySqlCommand(query, connection)
                cmd.Parameters.AddWithValue("@meridian", meridian)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        gradeLevels.Add(Convert.ToInt32(reader("gradelvlID")))
                    End While
                End Using
            End Using
        End Using

        Return gradeLevels
    End Function


End Module
