Public Class BodyEvents
    Private Sub BodyEvents_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim TheStr As String = "<body"
        If Not TextBox1.Text = "" Then
            TheStr += " onafterprint=""" + TextBox1.Text + """"
        End If
        If Not TextBox2.Text = "" Then
            TheStr += " onbeforeprint=""" + TextBox2.Text + """"
        End If
        If Not TextBox3.Text = "" Then
            TheStr += " onbeforeunload=""" + TextBox3.Text + """"
        End If
        If Not TextBox4.Text = "" Then
            TheStr += " onerror=""" + TextBox4.Text + """"
        End If
        If Not TextBox5.Text = "" Then
            TheStr += " onhashchange=""" + TextBox5.Text + """"
        End If
        If Not TextBox6.Text = "" Then
            TheStr += " onload=""" + TextBox6.Text + """"
        End If
        If Not TextBox7.Text = "" Then
            TheStr += " onmessage=""" + TextBox7.Text + """"
        End If
        If Not TextBox8.Text = "" Then
            TheStr += " onoffline=""" + TextBox8.Text + """"
        End If
        If Not TextBox9.Text = "" Then
            TheStr += " ononline=""" + TextBox9.Text + """"
        End If
        If Not TextBox10.Text = "" Then
            TheStr += " onpagehide=""" + TextBox10.Text + """"
        End If
        If Not TextBox11.Text = "" Then
            TheStr += " onpageshow=""" + TextBox11.Text + """"
        End If
        If Not TextBox12.Text = "" Then
            TheStr += " onpopstate=""" + TextBox12.Text + """"
        End If
        If Not TextBox13.Text = "" Then
            TheStr += " onresize=""" + TextBox13.Text + """"
        End If
        If Not TextBox14.Text = "" Then
            TheStr += " onunload=""" + TextBox14.Text + """"
        End If
        TheStr += ">"
        Dim Lol As New TextBox
        Lol.Text = Form1.FlatTextBox1.Text
        Dim TheBodyStr As String = ""
        Dim ll As Integer = 0
        Dim Asidin As New TextBox
        Asidin.Text = Form1.FlatTextBox1.Text
        Do Until TheBodyStr.Contains("<body")
            ll += 1
            Dim Line As String = Asidin.Lines(ll).ToString()
            TheBodyStr = Line
        Loop
        TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
        Form1.FlatTextBox1.Text = Form1.FlatTextBox1.Text.Replace(TheBodyStr, TheStr)
    End Sub
End Class