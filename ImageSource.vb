Public Class ImageSource
    Private Sub ImageSource_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim TheStr As String = "<img"
        TheStr += " src=""" + TextBox1.Text + """"
        If Not TextBox2.Text = "" Then
            TheStr += " alt=""" + TextBox2.Text + """"
        End If
        TheStr += " width=""" + NumericUpDown1.Value.ToString() + """"
        TheStr += " height=""" + NumericUpDown2.Value.ToString() + """"
        If Not ComboBox1.SelectedItem = "" Then
            TheStr += " align=""" + ComboBox1.SelectedItem + """"
        End If
        TheStr += ">"
        Form1.AddToBody(0, TheStr)
    End Sub
End Class