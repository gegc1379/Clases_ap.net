Public Class Form1


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cbsignos.Items.Add("+")
        cbsignos.Items.Add("-")
        cbsignos.Items.Add("*")
        cbsignos.Items.Add("/")
        cbsignos.SelectedIndex = 0

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim num1 As Double = Val(TextBox1.Text)
        Dim num2 As Double = Val(TextBox2.Text)
        Dim signo As String = cbsignos.SelectedItem.ToString()
        Dim resultado As Double

        Select Case signo
            Case "+"
                resultado = num1 + num2
            Case "-"
                resultado = num1 - num2
            Case "*"
                resultado = num1 * num2
            Case "/"
                If num2 <> 0 Then
                    resultado = num1 / num2
                Else
                    MsgBox("No se puede dividir entre cero")
                    Exit Sub
                End If
        End Select

        MsgBox("El resultado es: " & resultado)

    End Sub

End Class
