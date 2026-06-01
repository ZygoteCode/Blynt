Public Class AudioSource
    Private Sub AudioSource_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim TheStr As String = "<audio"
        If CheckBox1.Checked Then
            TheStr += " autoplay"
        End If
        If CheckBox2.Checked Then
            TheStr += " loop"
        End If
        If CheckBox3.Checked Then
            TheStr += " muted"
        End If
        TheStr += ">"
        TheStr += vbNewLine + "<source"
        TheStr += " src=""" + TextBox1.Text + """"
        TheStr += " type=""" + ComboBox1.SelectedItem + """"
        TheStr += ">" + vbNewLine + "</audio>"
        Form1.AddToBody(0, TheStr)
    End Sub
End Class