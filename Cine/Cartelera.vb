Imports System.Net.Http

Public Class Cartelera

    Private ListaPeliculas As List(Of Pelicula)

    Private Sub Cartelera_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarPeliculas()
    End Sub

    Private Sub CargarPeliculas()
        Try
            ListaPeliculas = DatabaseHelper.GetListaPelis()

            Dim ArrayPictureBoxes As PictureBox() = {
                Pelicula1, Pelicula2, Pelicula3, Pelicula4, Pelicula5,
                Pelicula6, Pelicula7, Pelicula8, Pelicula9, Pelicula10
            }
            Dim ArrayLabels As Label() = {
                LblTitulo1, LblTitulo2, LblTitulo3, LblTitulo4, LblTitulo5,
                LblTitulo6, LblTitulo7, LblTitulo8, LblTitulo9, LblTitulo10
            }

            For I As Integer = 0 To Math.Min(ListaPeliculas.Count - 1, 9)
                Dim Pelis = ListaPeliculas(I)
                ArrayLabels(I).Text = Pelis.Titulo
                CargarImagenAsync(ArrayPictureBoxes(I), Pelis.Imagen)
            Next

        Catch Ex As Exception
            MessageBox.Show("Error al cargar las películas: " & Ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Sub CargarImagenAsync(Pb As PictureBox, Url As String)
        Try
            Using Cliente As New HttpClient()
                Cliente.Timeout = TimeSpan.FromSeconds(30)
                Dim Bytes = Await Cliente.GetByteArrayAsync(Url)
                Using Ms As New IO.MemoryStream(Bytes)
                    Dim Img = Image.FromStream(Ms)
                    If Not IsDisposed Then
                        Pb.Image = Img
                    End If
                End Using
            End Using
        Catch
            If Not IsDisposed Then
                Pb.Image = Nothing
            End If
        End Try
    End Sub

    Private Sub AbrirDetalle(Indice As Integer)
        If ListaPeliculas Is Nothing OrElse Indice >= ListaPeliculas.Count Then Return
        Dim FrmDetalle As New DetallePelicula(ListaPeliculas(Indice))
        FrmDetalle.ShowDialog()
        CargarPeliculas()
    End Sub

    Private Sub Pelicula1_Click(sender As Object, e As EventArgs) Handles Pelicula1.Click
        AbrirDetalle(0)
    End Sub
    Private Sub Pelicula2_Click(sender As Object, e As EventArgs) Handles Pelicula2.Click
        AbrirDetalle(1)
    End Sub
    Private Sub Pelicula3_Click(sender As Object, e As EventArgs) Handles Pelicula3.Click
        AbrirDetalle(2)
    End Sub
    Private Sub Pelicula4_Click(sender As Object, e As EventArgs) Handles Pelicula4.Click
        AbrirDetalle(3)
    End Sub
    Private Sub Pelicula5_Click(sender As Object, e As EventArgs) Handles Pelicula5.Click
        AbrirDetalle(4)
    End Sub
    Private Sub Pelicula6_Click(sender As Object, e As EventArgs) Handles Pelicula6.Click
        AbrirDetalle(5)
    End Sub
    Private Sub Pelicula7_Click(sender As Object, e As EventArgs) Handles Pelicula7.Click
        AbrirDetalle(6)
    End Sub
    Private Sub Pelicula8_Click(sender As Object, e As EventArgs) Handles Pelicula8.Click
        AbrirDetalle(7)
    End Sub
    Private Sub Pelicula9_Click(sender As Object, e As EventArgs) Handles Pelicula9.Click
        AbrirDetalle(8)
    End Sub
    Private Sub Pelicula10_Click(sender As Object, e As EventArgs) Handles Pelicula10.Click
        AbrirDetalle(9)
    End Sub

    Private Sub BtnAutoria_Click(sender As Object, e As EventArgs) Handles BtnAutoria.Click
        Dim FrmAutoria As New Autoria()
        FrmAutoria.ShowDialog()
    End Sub
End Class