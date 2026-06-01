Public Class ImportJS
    Private Sub ImportJS_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Form1.AddToBody(0, "<script type=""text/javascript"" src=""" + TextBox1.Text + ".js""></script>")
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form1.FlatTextBox1.Text = Form1.FlatTextBox1.Text.Replace("<script type=""text/javascript"" src=""" + TextBox1.Text + ".js""></script>", "")
    End Sub
End Class