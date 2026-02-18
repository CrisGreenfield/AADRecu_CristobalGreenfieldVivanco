Imports System.Net.Http

Public Class DetallePelicula

    Private PeliculaActual As Pelicula

    Public Sub New(Peli As Pelicula)
        InitializeComponent()
        PeliculaActual = Peli
    End Sub

    Private Async Sub DetallePelicula_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LblTitulo.Text = PeliculaActual.Titulo
        LblAnioEstreno.Text = "Año de estreno: " & PeliculaActual.Estreno.ToString()
        LblDuracion.Text = "Duración: " & PeliculaActual.Duracion.ToString() & " min"
        LblPrecio.Text = "Precio: " & PeliculaActual.Precio.ToString("0.00") & "€"
        TxtSinopsis.Text = PeliculaActual.Sinopsis

        Try
            Using Cliente As New HttpClient()
                Cliente.Timeout = TimeSpan.FromSeconds(15)
                Dim Bytes = Await Cliente.GetByteArrayAsync(PeliculaActual.Imagen)
                Using Ms As New IO.MemoryStream(Bytes)
                    PbPoster.Image = Image.FromStream(Ms)
                End Using
            End Using
        Catch
            PbPoster.Image = Nothing
        End Try
    End Sub

    Private Sub BtnVenderEntradas_Click(sender As Object, e As EventArgs) Handles BtnVenderEntradas.Click
        If PeliculaActual.Entradas = 0 Then
            MessageBox.Show("No hay entradas disponibles para esta película.", "Sin disponibilidad",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim FrmVenta As New VentaEntradas(PeliculaActual)
        Dim Resultado = FrmVenta.ShowDialog()
        If Resultado = DialogResult.OK Then
            Me.Close()
        End If
    End Sub
End Class