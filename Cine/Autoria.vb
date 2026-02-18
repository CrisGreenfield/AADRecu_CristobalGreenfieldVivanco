Imports System.Net.Http
Imports System.Text.Json

Public Class Autoria
    Private Const UsuarioGitHub As String = "CrisGreenfield"

    Private UrlPerfil As String = "https://github.com/" & UsuarioGitHub

    Private Sub Autoria_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatosGitHub()
    End Sub

    Private Async Sub CargarDatosGitHub()
        Try
            Using Cliente As New HttpClient()
                Cliente.DefaultRequestHeaders.Add("User-Agent", "CineMundo-App")

                Dim Url As String = "https://api.github.com/users/" & UsuarioGitHub
                Dim Respuesta As String = Await Cliente.GetStringAsync(Url)

                Dim Json = JsonDocument.Parse(Respuesta)
                Dim Raiz = Json.RootElement

                Dim Nombre As String = Raiz.GetProperty("name").GetString()
                If String.IsNullOrEmpty(Nombre) Then
                    Nombre = Raiz.GetProperty("login").GetString()
                End If

                Dim Repositorios As Integer = Raiz.GetProperty("public_repos").GetInt32()
                Dim UrlAvatar As String = Raiz.GetProperty("avatar_url").GetString()
                UrlPerfil = Raiz.GetProperty("html_url").GetString()

                Me.Invoke(Sub()
                              LblNombre.Text = Nombre
                              LblRepositorios.Text = "Repositorios públicos: " & Repositorios.ToString()
                          End Sub)

                Dim BytesImagen = Await Cliente.GetByteArrayAsync(UrlAvatar)
                Using Ms As New IO.MemoryStream(BytesImagen)
                    Dim Imagen = Image.FromStream(Ms)
                    Me.Invoke(Sub()
                                  PbFotoPerfil.Image = Imagen
                              End Sub)
                End Using
            End Using

        Catch Ex As Exception
            Me.Invoke(Sub()
                          LblCargando.Text = "Error al cargar datos de GitHub."
                          LblCargando.ForeColor = Color.Red
                      End Sub)
        End Try
    End Sub

    Private Sub PbFotoPerfil_Click(sender As Object, e As EventArgs) Handles PbFotoPerfil.Click
        If Not String.IsNullOrEmpty(UrlPerfil) Then
            Process.Start(New ProcessStartInfo() With {
                .FileName = UrlPerfil,
                .UseShellExecute = True
            })
        End If
    End Sub
End Class