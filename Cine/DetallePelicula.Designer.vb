<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class DetallePelicula
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        PbPoster = New PictureBox()
        LblTitulo = New Label()
        LblAnioEstreno = New Label()
        LblDuracion = New Label()
        LblPrecio = New Label()
        LblSinopsisHeader = New Label()
        TxtSinopsis = New RichTextBox()
        BtnVenderEntradas = New Button()
        CType(PbPoster, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PbPoster
        ' 
        PbPoster.BorderStyle = BorderStyle.Fixed3D
        PbPoster.Location = New Point(20, 20)
        PbPoster.Name = "PbPoster"
        PbPoster.Size = New Size(180, 270)
        PbPoster.SizeMode = PictureBoxSizeMode.StretchImage
        PbPoster.TabIndex = 0
        PbPoster.TabStop = False
        ' 
        ' LblTitulo
        ' 
        LblTitulo.AutoSize = True
        LblTitulo.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        LblTitulo.Location = New Point(215, 20)
        LblTitulo.Name = "LblTitulo"
        LblTitulo.Size = New Size(64, 25)
        LblTitulo.TabIndex = 1
        LblTitulo.Text = "Título"
        ' 
        ' LblAnioEstreno
        ' 
        LblAnioEstreno.AutoSize = True
        LblAnioEstreno.Font = New Font("Segoe UI", 10F)
        LblAnioEstreno.Location = New Point(215, 65)
        LblAnioEstreno.Name = "LblAnioEstreno"
        LblAnioEstreno.Size = New Size(41, 19)
        LblAnioEstreno.TabIndex = 2
        LblAnioEstreno.Text = "Año: "
        ' 
        ' LblDuracion
        ' 
        LblDuracion.AutoSize = True
        LblDuracion.Font = New Font("Segoe UI", 10F)
        LblDuracion.Location = New Point(215, 95)
        LblDuracion.Name = "LblDuracion"
        LblDuracion.Size = New Size(71, 19)
        LblDuracion.TabIndex = 3
        LblDuracion.Text = "Duración: "
        ' 
        ' LblPrecio
        ' 
        LblPrecio.AutoSize = True
        LblPrecio.Font = New Font("Segoe UI", 10F)
        LblPrecio.Location = New Point(215, 125)
        LblPrecio.Name = "LblPrecio"
        LblPrecio.Size = New Size(53, 19)
        LblPrecio.TabIndex = 4
        LblPrecio.Text = "Precio: "
        ' 
        ' LblSinopsisHeader
        ' 
        LblSinopsisHeader.AutoSize = True
        LblSinopsisHeader.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        LblSinopsisHeader.Location = New Point(215, 160)
        LblSinopsisHeader.Name = "LblSinopsisHeader"
        LblSinopsisHeader.Size = New Size(67, 19)
        LblSinopsisHeader.TabIndex = 5
        LblSinopsisHeader.Text = "Sinopsis:"
        ' 
        ' TxtSinopsis
        ' 
        TxtSinopsis.BackColor = SystemColors.Control
        TxtSinopsis.BorderStyle = BorderStyle.None
        TxtSinopsis.Font = New Font("Segoe UI", 9F)
        TxtSinopsis.Location = New Point(215, 185)
        TxtSinopsis.Name = "TxtSinopsis"
        TxtSinopsis.ReadOnly = True
        TxtSinopsis.Size = New Size(350, 110)
        TxtSinopsis.TabIndex = 6
        TxtSinopsis.Text = ""
        ' 
        ' BtnVenderEntradas
        ' 
        BtnVenderEntradas.Font = New Font("Segoe UI", 10F)
        BtnVenderEntradas.Location = New Point(365, 318)
        BtnVenderEntradas.Name = "BtnVenderEntradas"
        BtnVenderEntradas.Size = New Size(200, 35)
        BtnVenderEntradas.TabIndex = 7
        BtnVenderEntradas.Text = "Vender entradas"
        BtnVenderEntradas.UseVisualStyleBackColor = True
        ' 
        ' DetallePelicula
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(590, 380)
        Controls.Add(BtnVenderEntradas)
        Controls.Add(TxtSinopsis)
        Controls.Add(LblSinopsisHeader)
        Controls.Add(LblPrecio)
        Controls.Add(LblDuracion)
        Controls.Add(LblAnioEstreno)
        Controls.Add(LblTitulo)
        Controls.Add(PbPoster)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "DetallePelicula"
        StartPosition = FormStartPosition.CenterParent
        Text = "Detalle de película"
        CType(PbPoster, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PbPoster As PictureBox
    Friend WithEvents LblTitulo As Label
    Friend WithEvents LblAnioEstreno As Label
    Friend WithEvents LblDuracion As Label
    Friend WithEvents LblPrecio As Label
    Friend WithEvents LblSinopsisHeader As Label
    Friend WithEvents TxtSinopsis As RichTextBox
    Friend WithEvents BtnVenderEntradas As Button

End Class