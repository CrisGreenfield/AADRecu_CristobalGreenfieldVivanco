Imports System.IO

Public Class VentaEntradas

    Private PeliculaActual As Pelicula

    Public Sub New(Peli As Pelicula)
        PeliculaActual = Peli
        InitializeComponent()
    End Sub

    Private Sub VentaEntradas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LblTituloPelicula.Text = PeliculaActual.Titulo
        LblEntradasDisponibles.Text = "Entradas disponibles: " & PeliculaActual.Entradas.ToString()
        NudCantidad.Maximum = Math.Min(5, PeliculaActual.Entradas)
        ActualizarTotal()
    End Sub

    Private Sub NudCantidad_ValueChanged(sender As Object, e As EventArgs) Handles NudCantidad.ValueChanged
        ActualizarTotal()
    End Sub

    Private Sub ActualizarTotal()
        Dim Total As Decimal = PeliculaActual.Precio * NudCantidad.Value
        LblTotal.Text = "Total: " & Total.ToString("0.00") & "€"
    End Sub

    Private Sub BtnComprar_Click(sender As Object, e As EventArgs) Handles BtnComprar.Click
        Dim Cantidad As Integer = CInt(NudCantidad.Value)
        Try
            DatabaseHelper.VenderTicket(PeliculaActual.Id, Cantidad)

            MessageBox.Show("¡Compra realizada! Has comprado " & Cantidad & " entrada(s) para '" &
                        PeliculaActual.Titulo & "'.", "Compra exitosa",
                        MessageBoxButtons.OK, MessageBoxIcon.Information)
            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch Ex As Exception
            MessageBox.Show("Error al procesar la compra: " & Ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class