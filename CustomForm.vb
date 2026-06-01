Public Class CustomForm
    Private Sub CustomForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim TheStr As String = "<form"
        If Not TextBox3.Text = "" Then
            TheStr += " action=""" + TextBox3.Text + """"
        End If
        TheStr += ">"
        For i = 0 To ListBox1.Items.Count - 1
            Dim Line As String = ListBox1.Items(i).ToString()
            Dim array() As String = Split(Line, " ")
            Dim mType As String = array(0)
            Dim mWidth As String = array(1)
            Dim mHeight As String = array(2)
            Dim mName As String = array(3)
            Dim mMaxLength As String = array(4)
            Dim mValue As String = Line
            mType = mType.Replace("(", "")
            mType = mType.Replace(")", "")
            mWidth = mWidth.Replace("(", "")
            mWidth = mWidth.Replace(")", "")
            mHeight = mHeight.Replace("(", "")
            mHeight = mHeight.Replace(")", "")
            mName = mName.Replace("(", "")
            mName = mName.Replace(")", "")
            mMaxLength = mMaxLength.Replace("(", "")
            mMaxLength = mMaxLength.Replace(")", "")
            mValue = mValue.Replace("(" + mType + ") (" + mWidth + ") (" + mHeight + ") (" + mName + ") (" + mMaxLength + ") ", "")
            TheStr += vbNewLine + "<input type=""" + mType + """ value=""" + mValue + """ width=""" + mWidth + """ height=""" + mHeight + """ name=""" + mName + """ maxlength=""" + mMaxLength + """>"
        Next
        TheStr += vbNewLine + "</form>"
        Form1.AddToBody(0, TheStr)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim TheStr As String = ""
        TheStr = "(" + ComboBox1.SelectedItem + ") (" + NumericUpDown1.Value.ToString() + ") (" + NumericUpDown2.Value.ToString() + ") (" + TextBox4.Text + ") (" + NumericUpDown4.Value.ToString() + ") " + TextBox2.Text
        ListBox1.Items.Add(TheStr)
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        ListBox1.Items.Remove(ListBox1.SelectedItem)
    End Sub
End Class