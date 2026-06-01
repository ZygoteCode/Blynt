Public Class OrderedList
    Private Sub OrderedList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
        ComboBox1.SelectedItem = "Number"
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ListBox1.Items.Remove(ListBox1.SelectedItem)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ListBox1.Items.Add(TextBox1.Text)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim TheStr As String = "<ol"
        If CheckBox1.Checked Then
            TheStr += " reversed"
        End If
        If CheckBox2.Checked Then
            TheStr += " start=""" + TextBox2.Text + """"
        End If
        If ComboBox1.SelectedItem = "Number" Then
            TheStr += " type=""1"""
        ElseIf ComboBox1.SelectedItem = "Letter" Then
            TheStr += " type=""A"""
        ElseIf ComboBox1.SelectedItem = "Little letter" Then
            TheStr += " type=""a"""
        ElseIf ComboBox1.SelectedItem = "Roman number" Then
            TheStr += " type=""I"""
        ElseIf ComboBox1.SelectedItem = "Little roman number" Then
            TheStr += " type=""i"""
        End If
        TheStr += ">"
        For i = 0 To ListBox1.Items.Count - 1
            Dim Line As String = ListBox1.Items(i).ToString()
            TheStr += vbNewLine + "<li>" + Line + "</li>"
        Next
        TheStr += vbNewLine + "</ol>"
        Form1.AddToBody(0, TheStr)
    End Sub
End Class