Public Class DescriptionList
    Private Sub DescriptionList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ListBox1.Items.Add("TERM: " + TextBox1.Text)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ListBox1.Items.Add("DESCRIPTION: " + TextBox1.Text)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ListBox1.Items.Remove(ListBox1.SelectedItem)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim TheStr As String = "<dl>"
        For i = 0 To ListBox1.Items.Count - 1
            Dim TheItem As String = ListBox1.Items(i).ToString()
            If TheItem.StartsWith("TERM: ") Then
                TheItem = TheItem.Replace("TERM: ", "")
                THeStr += vbNewLine + "<dt>" + TheItem + "</dt>"
            ElseIf TheItem.StartsWith("DESCRIPTION: ") Then
                TheItem = TheItem.Replace("DESCRIPTION: ", "")
                THeStr += vbNewLine + "<dd>" + TheItem + "</dd>"
            End If
        Next
        TheStr += vbNewLine + "</dl>"
        Form1.AddToBody(0, TheStr)
    End Sub
End Class