Public Class Form1
    Private Sub GetSumSunna_Click(sender As Object, e As EventArgs) Handles GetSumSunna.Click
        Dim Teto1 = Val(Luxury.Text)
        Dim Teto2 = Val(StartAnewChapter.Text)
        Dim NeruGives = Teto1 + Teto2
        Ourfavoritesong.Text = NeruGives.ToString
    End Sub

    Private Sub HachimiHachimiHachimi_Click(sender As Object, e As EventArgs) Handles HachimiHachimiHachimi.Click
        Dim Goldship = Val(Luxury.Text)
        Dim DreamJourney = Val(StartAnewChapter.Text)
        Dim HaruUrara = Goldship - DreamJourney
        Ourfavoritesong.Text = HaruUrara.ToString
    End Sub

    Private Sub Hoshino_Click(sender As Object, e As EventArgs) Handles Hoshino.Click
        Dim Shiroko = Val(Luxury.Text)
        Dim Midori = Val(StartAnewChapter.Text)
        Dim Momoi = Shiroko * Midori
        Ourfavoritesong.Text = Momoi.ToString
    End Sub

    Private Sub Rulsaka_Click(sender As Object, e As EventArgs) Handles Rulsaka.Click
        Dim SBilly = Val(Luxury.Text)
        Dim BellePat = Val(StartAnewChapter.Text)
        If BellePat = 0 Then
            Ourfavoritesong.Text = "Error💢💢💢"
        Else
            Dim CunningHares = SBilly / BellePat
            Ourfavoritesong.Text = CunningHares
        End If
    End Sub
End Class