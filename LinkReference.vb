Public Class LinkReference
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim TheStr As String = "<a"
        If Not TextBox2.Text = "" Then
            TheStr += " href=""" + TextBox2.Text + """"
        End If
        If Not TextBox3.Text = "" Then
            TheStr += " id=""" + TextBox3.Text + """"
        End If
        If CheckBox1.Checked Then
            TheStr += " draggable=""" + "true" + """"
        End If
        If CheckBox2.Checked Then
            TheStr += " dir=""" + "rtl" + """"
        End If
        TheStr += ">"
        Form1.AddToBody(0, TheStr + TextBox1.Text + "</a>")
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