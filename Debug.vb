Public Class Debug
    Private Sub Debug_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Form1.BunifuMaterialTextbox1.Text.EndsWith("\") Then
            If System.IO.File.Exists(Form1.BunifuMaterialTextbox1.Text + "index.html") Then
                Dim fileReader As System.IO.StreamReader
                fileReader =
                My.Computer.FileSystem.OpenTextFileReader(Form1.BunifuMaterialTextbox1.Text + "\" + "index.html")
                Dim stringReader As String
                stringReader = fileReader.ReadToEnd()
                WebBrowser1.DocumentText = stringReader.ToString()
            ElseIf System.IO.File.Exists(Form1.BunifuMaterialTextbox1.Text + "index.htm") Then
                Dim fileReader As System.IO.StreamReader
                fileReader =
                My.Computer.FileSystem.OpenTextFileReader(Form1.BunifuMaterialTextbox1.Text + "\" + "index.htm")
                Dim stringReader As String
                stringReader = fileReader.ReadToEnd()
                WebBrowser1.DocumentText = stringReader.ToString()
            ElseIf System.IO.File.Exists(Form1.BunifuMaterialTextbox1.Text + "index.php") Then
                Dim fileReader As System.IO.StreamReader
                fileReader =
                My.Computer.FileSystem.OpenTextFileReader(Form1.BunifuMaterialTextbox1.Text + "index.php")
                Dim stringReader As String
                stringReader = fileReader.ReadToEnd()
                WebBrowser1.DocumentText = stringReader.ToString()
            Else
                MessageBox.Show("There's no index file!", "Blynt", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
            End If
        Else
            If System.IO.File.Exists(Form1.BunifuMaterialTextbox1.Text + "\" + "index.html") Then
                Dim fileReader As System.IO.StreamReader
                fileReader =
                My.Computer.FileSystem.OpenTextFileReader(Form1.BunifuMaterialTextbox1.Text + "\" + "index.html")
                Dim stringReader As String
                stringReader = fileReader.ReadToEnd()
                WebBrowser1.DocumentText = stringReader.ToString()
            ElseIf System.IO.File.Exists(Form1.BunifuMaterialTextbox1.Text + "\" + "index.htm") Then
                Dim fileReader As System.IO.StreamReader
                fileReader =
                My.Computer.FileSystem.OpenTextFileReader(Form1.BunifuMaterialTextbox1.Text + "\" + "index.htm")
                Dim stringReader As String
                stringReader = fileReader.ReadToEnd()
                WebBrowser1.DocumentText = stringReader.ToString()
            ElseIf System.IO.File.Exists(Form1.BunifuMaterialTextbox1.Text + "\" + "index.php") Then
                Dim fileReader As System.IO.StreamReader
                fileReader =
                My.Computer.FileSystem.OpenTextFileReader(Form1.BunifuMaterialTextbox1.Text + "\" + "index.php")
                Dim stringReader As String
                stringReader = fileReader.ReadToEnd()
                WebBrowser1.DocumentText = stringReader.ToString()
            Else
                MessageBox.Show("There's no index file!", "Blynt", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
            End If
        End If
        Timer1.Start()
    End Sub

    Private Sub ToolStripButton1_Click(sender As Object, e As EventArgs) Handles ToolStripButton1.Click
        WebBrowser1.GoBack()
    End Sub

    Private Sub ToolStripButton2_Click(sender As Object, e As EventArgs) Handles ToolStripButton2.Click
        WebBrowser1.GoForward()
    End Sub

    Private Sub ToolStripButton3_Click(sender As Object, e As EventArgs) Handles ToolStripButton3.Click
        WebBrowser1.Refresh()
    End Sub

    Private Sub ToolStripButton4_Click(sender As Object, e As EventArgs) Handles ToolStripButton4.Click
        WebBrowser1.Stop()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If Not WebBrowser1.Document.Title = "" Then
            Me.Text = "Blynt - Debug - " + WebBrowser1.Document.Title
        Else
            Me.Text = "Blynt - Debug"
        End If
    End Sub
End Class