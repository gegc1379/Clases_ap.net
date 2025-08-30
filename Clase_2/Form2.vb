Public Class Form2
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim rutaArchivo As String = "C:\Users\alumnos.republica\Downloads\carga.txt"

        Try
            If My.Computer.FileSystem.FileExists(rutaArchivo) Then
                Dim contenido As String = My.Computer.FileSystem.ReadAllText(rutaArchivo)
                txtcarga.Text = contenido
                lbestado.Text = "Archivo cargado correctamente...."
            Else
                lbestado.Text = "El archivo no fue encontrado."
            End If
        Catch ex As Exception
            lbestado.Text = "Error al cargar el archivo: " & ex.Message
        End Try
    End Sub
End Class