Public Class ImportCSS
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form1.AddToHead(0, "<link rel=""stylesheet"" type=""text/css"" href=""" + TextBox1.Text + ".css"">")
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form1.FlatTextBox1.Text = Form1.FlatTextBox1.Text.Replace("<link rel=""stylesheet"" type=""text/css"" href=""" + TextBox1.Text + ".css"">", "")
    End Sub

    Private Sub ImportCSS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
    End Sub
End Class