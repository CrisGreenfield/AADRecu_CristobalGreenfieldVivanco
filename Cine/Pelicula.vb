Public Class Pelicula

    Public Property Id As Integer
    Public Property Titulo As String
    Public Property Estreno As Integer
    Public Property Duracion As Integer
    Public Property Sinopsis As String
    Public Property Imagen As String
    Public Property Entradas As Integer
    Public Property Sala As Integer
    Public Property Precio As Double

    Public Sub New(Id As Integer, Titulo As String, Estreno As Integer, Duracion As Integer,
                   Sinopsis As String, Imagen As String, Entradas As Integer,
                   Sala As Integer, Precio As Double)
        Me.Id = Id
        Me.Titulo = Titulo
        Me.Estreno = Estreno
        Me.Duracion = Duracion
        Me.Sinopsis = Sinopsis
        Me.Imagen = Imagen
        Me.Entradas = Entradas
        Me.Sala = Sala
        Me.Precio = Precio
    End Sub
End Class