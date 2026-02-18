Imports MySql.Data.MySqlClient

Public Class DatabaseHelper

    ' Cambiar configuracion para probar
    Private Shared ReadOnly ConnectionString As String =
        "Server=192.168.1.1;Database=CINE;User Id=root;Password=root;"

    Public Shared Function GetListaPelis() As List(Of Pelicula)
        Dim pelis As New List(Of Pelicula)
        Using conn As New MySqlConnection(ConnectionString)
            conn.Open()
            Dim query As String = "SELECT * FROM PELICULAS"
            Using cmd As New MySqlCommand(query, conn)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    While reader.Read()
                        Dim movie As New Pelicula(
                        Convert.ToInt32(reader("id")),
                        reader("titulo").ToString(),
                        Convert.ToInt32(reader("estreno")),
                        Convert.ToInt32(reader("duracion")),
                        reader("sinopsis").ToString(),
                        reader("imagen").ToString(),
                        Convert.ToInt32(reader("entradas")),
                        Convert.ToInt32(reader("sala")),
                        Convert.ToDouble(reader("precio"))
                    )
                        pelis.Add(movie)
                    End While
                End Using
            End Using
        End Using
        Return pelis
    End Function

    Public Shared Function GetIdPeliElegida(movieId As Integer) As Pelicula
        Using conn As New MySqlConnection(ConnectionString)
            conn.Open()
            Dim query As String = "SELECT * FROM PELICULAS WHERE id = @id"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@id", movieId)
                Using reader As MySqlDataReader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Return New Pelicula(
                            Convert.ToInt32(reader("id")),
                            reader("titulo").ToString(),
                            Convert.ToInt32(reader("estreno")),
                            Convert.ToInt32(reader("duracion")),
                            reader("sinopsis").ToString(),
                            reader("imagen").ToString(),
                            Convert.ToInt32(reader("entradas")),
                            Convert.ToInt32(reader("sala")),
                            Convert.ToDouble(reader("precio"))
                        )
                    End If
                End Using
            End Using
        End Using
        Return Nothing
    End Function

    Public Shared Function VenderTicket(idPeli As Integer, cantidad As Integer) As Boolean
        Using conn As New MySqlConnection(ConnectionString)
            conn.Open()
            Dim updateDB As String = "UPDATE PELICULAS SET entradas = entradas - @vendido WHERE id = @id"
            Using cmd As New MySqlCommand(updateDB, conn)
                cmd.Parameters.AddWithValue("@vendido", cantidad)
                cmd.Parameters.AddWithValue("@id", idPeli)
                cmd.ExecuteNonQuery()
            End Using
            Return True
        End Using
    End Function

End Class