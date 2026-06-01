Public Class CodeComment
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If RadioButton1.Checked Then
            Form1.FlatTextBox1.Text += vbNewLine + "<!--" + TextBox1.Text + "-->"
        ElseIf RadioButton2.Checked Then
            Form1.AddToHead(0, "<!--" + TextBox1.Text + "-->")
        ElseIf RadioButton3.Checked Then
            Form1.AddToStyle(0, "<!--" + TextBox1.Text + "-->")
        ElseIf RadioButton4.Checked Then
            Form1.AddToBody(0, "<!--" + TextBox1.Text + "-->")
        ElseIf RadioButton5.Checked Then
            Form1.AddInitially(0, "<!--" + TextBox1.Text + "-->")
        ElseIf RadioButton6.Checked Then
            Form1.AddEndly(0, "<!--" + TextBox1.Text + "-->")
        End If
    End Sub

    Private Sub ParagraphText_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
    End Sub

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox1.KeyDown
        If e.KeyValue = Keys.Enter Then
            Button1.PerformClick()
        End If
    End Sub
End Class