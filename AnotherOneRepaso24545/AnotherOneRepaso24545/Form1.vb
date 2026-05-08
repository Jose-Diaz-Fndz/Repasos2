Public Class Form1
    Dim contador = 0
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles FenomenoUma.Click
        contador += 1
        TetoFwiends.Text = contador
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        contador = 0
        TetoFwiends.Text = contador
        TetoFwiends.Text = contador
    End Sub

    Private Sub Add2buh_Click(sender As Object, e As EventArgs) Handles Add2buh.Click
        contador += 2
        TetoFwiends.Text = contador
    End Sub
End Class
