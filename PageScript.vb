Public Class PageScript
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form1.AddToBody(0, "<script>" + vbNewLine + TextBox1.Text + vbNewLine + "</script>")
    End Sub

    Private Sub ParagraphText_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
    End Sub

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox1.KeyDown
        If e.KeyValue = Keys.Enter Then
            ' Button1.PerformClick()
        End If
    End Sub
End Class