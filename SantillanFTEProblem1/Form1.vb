Imports Microsoft.VisualBasic.Devices

Public Class Form1
    Private Sub btnStore_Click(sender As Object, e As EventArgs) Handles btnAddArt.Click
        Dim Artwork As List(Of String) = New List(Of String)() From {ComboBox.Text}
        ListBox.Items.AddRange(Artwork.ToArray())







    End Sub

    Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles btnAnalyze.Click

    End Sub

End Class
