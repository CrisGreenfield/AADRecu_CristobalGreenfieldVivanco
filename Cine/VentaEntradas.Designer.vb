<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class VentaEntradas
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
        LblTituloPelicula = New Label()
        LblEntradasDisponibles = New Label()
        LblCantidad = New Label()
        NudCantidad = New NumericUpDown()
        LblTotal = New Label()
        BtnComprar = New Button()
        BtnCancelar = New Button()
        CType(NudCantidad, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' LblTituloPelicula
        ' 
        LblTituloPelicula.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
        LblTituloPelicula.Location = New Point(12, 20)
        LblTituloPelicula.Name = "LblTituloPelicula"
        LblTituloPelicula.Size = New Size(376, 35)
        LblTituloPelicula.TabIndex = 0
        LblTituloPelicula.Text = "Película"
        LblTituloPelicula.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LblEntradasDisponibles
        ' 
        LblEntradasDisponibles.Font = New Font("Segoe UI", 10.0F)
        LblEntradasDisponibles.Location = New Point(12, 65)
        LblEntradasDisponibles.Name = "LblEntradasDisponibles"
        LblEntradasDisponibles.Size = New Size(376, 25)
        LblEntradasDisponibles.TabIndex = 1
        LblEntradasDisponibles.Text = "Entradas disponibles: "
        LblEntradasDisponibles.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LblCantidad
        ' 
        LblCantidad.AutoSize = True
        LblCantidad.Font = New Font("Segoe UI", 10.0F)
        LblCantidad.Location = New Point(60, 115)
        LblCantidad.Name = "LblCantidad"
        LblCantidad.Size = New Size(128, 19)
        LblCantidad.TabIndex = 2
        LblCantidad.Text = "¿Cuántas entradas?"
        ' 
        ' NudCantidad
        ' 
        NudCantidad.Font = New Font("Segoe UI", 10.0F)
        NudCantidad.Location = New Point(250, 112)
        NudCantidad.Maximum = New Decimal(New Integer() {5, 0, 0, 0})
        NudCantidad.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        NudCantidad.Name = "NudCantidad"
        NudCantidad.Size = New Size(80, 25)
        NudCantidad.TabIndex = 3
        NudCantidad.Value = New Decimal(New Integer() {1, 0, 0, 0})
        ' 
        ' LblTotal
        ' 
        LblTotal.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        LblTotal.Location = New Point(12, 160)
        LblTotal.Name = "LblTotal"
        LblTotal.Size = New Size(376, 30)
        LblTotal.TabIndex = 4
        LblTotal.Text = "Total: "
        LblTotal.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' BtnComprar
        ' 
        BtnComprar.Font = New Font("Segoe UI", 10.0F)
        BtnComprar.Location = New Point(60, 210)
        BtnComprar.Name = "BtnComprar"
        BtnComprar.Size = New Size(120, 35)
        BtnComprar.TabIndex = 5
        BtnComprar.Text = "COMPRAR"
        BtnComprar.UseVisualStyleBackColor = True
        ' 
        ' BtnCancelar
        ' 
        BtnCancelar.Font = New Font("Segoe UI", 10.0F)
        BtnCancelar.Location = New Point(210, 210)
        BtnCancelar.Name = "BtnCancelar"
        BtnCancelar.Size = New Size(120, 35)
        BtnCancelar.TabIndex = 6
        BtnCancelar.Text = "Cancelar"
        BtnCancelar.UseVisualStyleBackColor = True
        ' 
        ' VentaEntradas
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(400, 270)
        Controls.Add(BtnCancelar)
        Controls.Add(BtnComprar)
        Controls.Add(LblTotal)
        Controls.Add(NudCantidad)
        Controls.Add(LblCantidad)
        Controls.Add(LblEntradasDisponibles)
        Controls.Add(LblTituloPelicula)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "VentaEntradas"
        StartPosition = FormStartPosition.CenterParent
        Text = "Venta de entradas"
        CType(NudCantidad, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LblTituloPelicula As Label
    Friend WithEvents LblEntradasDisponibles As Label
    Friend WithEvents LblCantidad As Label
    Friend WithEvents NudCantidad As NumericUpDown
    Friend WithEvents LblTotal As Label
    Friend WithEvents BtnComprar As Button
    Friend WithEvents BtnCancelar As Button

End Class