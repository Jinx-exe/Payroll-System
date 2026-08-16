Imports MySql.Data.MySqlClient

Module DatabaseConnection

    Public conn As MySqlConnection

    Public Sub Connect()

        Try

            If conn Is Nothing Then

                conn = New MySqlConnection(
                    "server=localhost;userid=root;password=;database=paypro.db"
                )

            End If

            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If

        Catch ex As Exception

            MessageBox.Show("Database connection failed: " & ex.Message,
                            "Database Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

        End Try

    End Sub

    Public Sub Disconnect()

        If conn IsNot Nothing AndAlso
           conn.State = ConnectionState.Open Then

            conn.Close()

        End If

    End Sub

End Module