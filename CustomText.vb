Public Class CustomText
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim First As String = ""
        Dim Second As String = ""
        Dim Text As String = TextBox1.Text
        If CheckBox2.Checked Then
            First += "<p"
            If CheckBox15.Checked Then
                First += " dir=""rtl"""
            End If
            If CheckBox16.Checked Then
                First += " draggable=""true"""
            End If
            First += ">"
            Second = "</p>" + Second
        End If
        If CheckBox1.Checked Then
            First += "<i"
            If CheckBox15.Checked Then
                First += " dir=""rtl"""
            End If
            If CheckBox16.Checked Then
                First += " draggable=""true"""
            End If
            First += ">"
            Second = "</i>" + Second
        End If
        If CheckBox3.Checked Then
            First += "<h" + NumericUpDown1.Value.ToString()
            If CheckBox15.Checked Then
                First += " dir=""rtl"""
            End If
            If CheckBox16.Checked Then
                First += " draggable=""true"""
            End If
            First += ">"
            Second = "</h" + NumericUpDown1.Value.ToString() + ">" + Second
        End If
        If CheckBox4.Checked Then
            First += "<small"
            If CheckBox15.Checked Then
                First += " dir=""rtl"""
            End If
            If CheckBox16.Checked Then
                First += " draggable=""true"""
            End If
            First += ">"
            Second = "</small>" + Second
        End If
        If CheckBox5.Checked Then
            First += "<s"
            If CheckBox15.Checked Then
                First += " dir=""rtl"""
            End If
            If CheckBox16.Checked Then
                First += " draggable=""true"""
            End If
            First += ">"
            Second = "</s>" + Second
        End If
        If CheckBox6.Checked Then
            First += "<b"
            If CheckBox15.Checked Then
                First += " dir=""rtl"""
            End If
            If CheckBox16.Checked Then
                First += " draggable=""true"""
            End If
            First += ">"
            Second = "</b>" + Second
        End If
        If CheckBox7.Checked Then
            First += "<sup"
            If CheckBox15.Checked Then
                First += " dir=""rtl"""
            End If
            If CheckBox16.Checked Then
                First += " draggable=""true"""
            End If
            First += ">"
            Second = "</sup>" + Second
        End If
        If CheckBox8.Checked Then
            First += "<sub"
            If CheckBox15.Checked Then
                First += " dir=""rtl"""
            End If
            If CheckBox16.Checked Then
                First += " draggable=""true"""
            End If
            First += ">"
            Second = "</sub>" + Second
        End If
        If CheckBox12.Checked Then
            First += "<u"
            If CheckBox15.Checked Then
                First += " dir=""rtl"""
            End If
            If CheckBox16.Checked Then
                First += " draggable=""true"""
            End If
            First += ">"
            Second = "</u>" + Second
        End If
        If CheckBox13.Checked Then
            First += "<center"
            If CheckBox15.Checked Then
                First += " dir=""rtl"""
            End If
            If CheckBox16.Checked Then
                First += " draggable=""true"""
            End If
            First += ">"
            Second = "</center>" + Second
        End If
        If CheckBox14.Checked Then
            First += "<samp"
            If CheckBox15.Checked Then
                First += " dir=""rtl"""
            End If
            If CheckBox16.Checked Then
                First += " draggable=""true"""
            End If
            First += ">"
            Second = "</samp>" + Second
        End If
        If CheckBox9.Checked Or CheckBox10.Checked Or CheckBox11.Checked Then
            Dim TheStr As String = "<font"
            If CheckBox9.Checked Then
                TheStr += " size=""" + NumericUpDown2.Value.ToString() + """"
            End If
            If CheckBox10.Checked Then
                TheStr += " face=""" + TextBox2.Text.ToLower() + """"
            End If
            If CheckBox11.Checked Then
                TheStr += " color=""" + ComboBox1.SelectedItem.ToString().ToLower() + """"
            End If
            TheStr += ">"
            First = First + TheStr
            Second = "</font>" + Second
        End If
        Form1.AddToBody(0, First + Text + Second)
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