Public Class UnorderedList
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ListBox1.Items.Add(TextBox1.Text)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ListBox1.Items.Remove(ListBox1.SelectedItem)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim TheStr As String = "<ul"
        TheStr += ">"
        For i = 0 To ListBox1.Items.Count - 1
            Dim Line As String = ListBox1.Items(i).ToString()
            TheStr += vbNewLine + "<li>" + Line + "</li>"
        Next
        TheStr += vbNewLine + "</ul>"
        Form1.AddToBody(0, TheStr)
    End Sub
End Class