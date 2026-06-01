Public Class CustomTable
    Private Sub CustomTable_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim TheStr As String = "<table>"
        For i = 0 To ListBox1.Items.Count - 1
            Dim Line As String = ListBox1.Items(i).ToString()
            Line = Line.Replace("START TABLE", "<tr>")
            Line = Line.Replace("CONCLUDE TABLE", "</tr>")
            If Line.StartsWith("HEADER: ") Then
                Line = Line.Replace("HEADER: ", "<th>")
                Line = Line + "</th>"
            ElseIf Line.StartsWith("WORD: ") Then
                Line = Line.Replace("WORD: ", "<td>")
                Line = Line + "</td>"
            End If
            TheStr += vbNewLine + Line
        Next
        TheStr += vbNewLine + "</table>"
        Form1.AddToBody(0, TheStr)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ListBox1.Items.Remove(ListBox1.SelectedItem)
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        ListBox1.Items.Add("START TABLE")
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        ListBox1.Items.Add("CONCLUDE TABLE")
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ListBox1.Items.Add("HEADER: " + TextBox1.Text)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ListBox1.Items.Add("WORD: " + TextBox1.Text)
    End Sub
End Class