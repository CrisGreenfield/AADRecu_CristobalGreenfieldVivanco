<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Autoria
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
        PbFotoPerfil = New PictureBox()
        LblNombre = New Label()
        LblRepositorios = New Label()
        CType(PbFotoPerfil, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PbFotoPerfil
        ' 
        PbFotoPerfil.BorderStyle = BorderStyle.Fixed3D
        PbFotoPerfil.Cursor = Cursors.Hand
        PbFotoPerfil.Location = New Point(12, 12)
        PbFotoPerfil.Name = "PbFotoPerfil"
        PbFotoPerfil.Size = New Size(150, 150)
        PbFotoPerfil.SizeMode = PictureBoxSizeMode.StretchImage
        PbFotoPerfil.TabIndex = 0
        PbFotoPerfil.TabStop = False
        ' 
        ' LblNombre
        ' 
        LblNombre.Font = New Font("Segoe UI", 13F, FontStyle.Bold)
        LblNombre.Location = New Point(168, 42)
        LblNombre.Name = "LblNombre"
        LblNombre.Size = New Size(216, 35)
        LblNombre.TabIndex = 2
        LblNombre.Text = "Nombre"
        LblNombre.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LblRepositorios
        ' 
        LblRepositorios.Font = New Font("Segoe UI", 10F)
        LblRepositorios.Location = New Point(175, 104)
        LblRepositorios.Name = "LblRepositorios"
        LblRepositorios.Size = New Size(203, 25)
        LblRepositorios.TabIndex = 3
        LblRepositorios.Text = "Repositorios"
        LblRepositorios.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Autoria
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(406, 179)
        Controls.Add(LblRepositorios)
        Controls.Add(LblNombre)
        Controls.Add(PbFotoPerfil)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        Name = "Autoria"
        StartPosition = FormStartPosition.CenterParent
        Text = "Autoría"
        CType(PbFotoPerfil, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents PbFotoPerfil As PictureBox
    Friend WithEvents LblNombre As Label
    Friend WithEvents LblRepositorios As Label
    Friend WithEvents LblCargando As Label

End Class