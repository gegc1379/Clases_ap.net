<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        txtcarga = New TextBox()
        Button1 = New Button()
        lbestado = New Label()
        SuspendLayout()
        ' 
        ' txtcarga
        ' 
        txtcarga.Location = New Point(28, 133)
        txtcarga.Name = "txtcarga"
        txtcarga.Size = New Size(248, 23)
        txtcarga.TabIndex = 0
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(118, 73)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 1
        Button1.Text = "Cargar"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' lbestado
        ' 
        lbestado.AutoSize = True
        lbestado.Location = New Point(37, 45)
        lbestado.Name = "lbestado"
        lbestado.Size = New Size(41, 15)
        lbestado.TabIndex = 2
        lbestado.Text = "Label1"
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(307, 190)
        Controls.Add(lbestado)
        Controls.Add(Button1)
        Controls.Add(txtcarga)
        Name = "Form2"
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtcarga As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents lbestado As Label

    Public Sub New()

        ' Esta llamada es exigida por el diseñador.
        InitializeComponent()

        ' Agregue cualquier inicialización después de la llamada a InitializeComponent().

    End Sub
End Class
