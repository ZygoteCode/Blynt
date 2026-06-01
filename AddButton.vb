Public Class AddButton
    Private Sub AddButton_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim TheStr As String = "<button type=""button"""
        If Not TextBox2.Text = "" Then
            TheStr += " id=""" + TextBox2.Text + """"
        End If
        If CheckBox1.Checked Then
            TheStr += " draggable=""true"""
        End If
        If CheckBox2.Checked Then
            TheStr += " dir=""rtl"""
        End If
        If Not TextBox3.Text = "" Then
            TheStr += " onclick=""" + TextBox3.Text + """"
        End If
        TheStr += ">"
        Form1.AddToBody(0, TheStr + TextBox1.Text + "</button>")
    End Sub
End Class