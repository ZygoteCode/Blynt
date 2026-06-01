Public Class AddTextbox
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim TheStr As String = "<textarea"
        If Not TextBox2.Text = "" Then
            TheStr += " id=""" + TextBox2.Text + """"
        End If
        If CheckBox1.Checked Then
            TheStr += " draggable=""true"""
        End If
        If CheckBox2.Checked Then
            TheStr += " dir=""rtl"""
        End If
        TheStr += " rows=""" + NumericUpDown1.Value.ToString() + """"
        TheStr += " cols=""" + NumericUpDown2.Value.ToString() + """"
        TheStr += " maxlength=""" + NumericUpDown3.Value.ToString() + """"
        If CheckBox3.Checked Then
            TheStr += " readonly"
        End If
        TheStr += ">"
        Form1.AddToBody(0, TheStr + vbNewLine + TextBox1.Text + vbNewLine + "</textarea>")
    End Sub

    Private Sub AddTextbox_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
    End Sub
End Class