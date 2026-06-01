Public Class CustomNavigation
    Private Sub CustomNavigation_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If RadioButton1.Checked Then
            Dim TheStr As String = "<a"
            TheStr += " href=""" + TextBox1.Text + """"
            If Not TextBox2.Text = "" Then
                TheStr += " id=""" + TextBox2.Text + """"
            End If
            If CheckBox1.Checked Then
                TheStr += " draggable=""true"""
            End If
            If CheckBox2.Checked Then
                TheStr += " dir=""rtl"""
            End If
            TheStr += ">"
            Form1.AddToBody(0, TheStr + TextBox3.Text + "</a>")
        ElseIf RadioButton2.Checked Then
            Dim TheStr As String = "<button"
            TheStr += " onclick=""window.open('" + TextBox1.Text + "')"""
            If Not TextBox2.Text = "" Then
                TheStr += " id=""" + TextBox2.Text + """"
            End If
            If CheckBox1.Checked Then
                TheStr += " draggable=""true"""
            End If
            If CheckBox2.Checked Then
                TheStr += " dir=""rtl"""
            End If
            TheStr += ">"
            Form1.AddToBody(0, TheStr + TextBox3.Text + "</button>")
        End If
    End Sub
End Class