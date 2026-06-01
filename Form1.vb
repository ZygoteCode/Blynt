Public Class Form1
    Dim CurrentFile As String = ""
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer, True)
        Me.CheckForIllegalCrossThreadCalls = False
        Timer1.Start()
        My.Settings.Reload()
        If Not My.Settings.LastDirectory = "" Then
            If System.IO.Directory.Exists(My.Settings.LastDirectory) Then
                BunifuMaterialTextbox1.Text = My.Settings.LastDirectory
                FlatListBox1.Clear()
                For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
                    f = f.Replace(BunifuMaterialTextbox1.Text, "")
                    f = f.Replace("\", "")
                    f = f.Replace(" ", "")
                    FlatListBox1.AddItem(f)
                Next
            Else
                BunifuMaterialTextbox1.Text = ""
            End If
        End If
    End Sub

    Private Sub BunifuThinButton21_Click(sender As Object, e As EventArgs) Handles BunifuThinButton21.Click
        FolderBrowserDialog1.SelectedPath = My.Computer.FileSystem.SpecialDirectories.Desktop.ToString()
        If FolderBrowserDialog1.ShowDialog() = DialogResult.OK Then
            BunifuMaterialTextbox1.Text = FolderBrowserDialog1.SelectedPath.ToString()
            FlatListBox1.Clear()
            For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
                f = f.Replace(BunifuMaterialTextbox1.Text, "")
                f = f.Replace("\", "")
                f = f.Replace(" ", "")
                FlatListBox1.AddItem(f)
            Next
            My.Settings.LastDirectory = BunifuMaterialTextbox1.Text
            My.Settings.Save()
            My.Settings.Reload()
        End If
    End Sub

    Private Sub BunifuThinButton22_Click(sender As Object, e As EventArgs) Handles BunifuThinButton22.Click
        If BunifuMaterialTextbox1.Text.EndsWith("\") Then
            If Not System.IO.File.Exists(BunifuMaterialTextbox1.Text + BunifuMaterialTextbox2.Text) Then
                System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + BunifuMaterialTextbox2.Text, "")
                MessageBox.Show("Succesfully created new file!", "Blynt", MessageBoxButtons.OK, MessageBoxIcon.Information)
                FlatListBox1.Clear()
                For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
                    f = f.Replace(BunifuMaterialTextbox1.Text, "")
                    f = f.Replace("\", "")
                    f = f.Replace(" ", "")
                    FlatListBox1.AddItem(f)
                Next
            Else
                MessageBox.Show("This file already exists!", "Blynt", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            If Not System.IO.File.Exists(BunifuMaterialTextbox1.Text + "\" + BunifuMaterialTextbox2.Text) Then
                System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + "\" + BunifuMaterialTextbox2.Text, "")
                MessageBox.Show("Succesfully created new file!", "Blynt", MessageBoxButtons.OK, MessageBoxIcon.Information)
                FlatListBox1.Clear()
                For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
                    f = f.Replace(BunifuMaterialTextbox1.Text, "")
                    f = f.Replace("\", "")
                    f = f.Replace(" ", "")
                    FlatListBox1.AddItem(f)
                Next
            Else
                MessageBox.Show("This file already exists!", "Blynt", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

    Private Sub BunifuThinButton23_Click(sender As Object, e As EventArgs) Handles BunifuThinButton23.Click
        If BunifuMaterialTextbox1.Text.EndsWith("\") Then
            If System.IO.File.Exists(BunifuMaterialTextbox1.Text + FlatListBox1.SelectedItem.ToString()) Then
                System.IO.File.Delete(BunifuMaterialTextbox1.Text + FlatListBox1.SelectedItem.ToString())
                MessageBox.Show("Succesfully deleted the selected file!", "Blynt", MessageBoxButtons.OK, MessageBoxIcon.Information)
                CurrentFile = ""
                FlatListBox1.Clear()
                For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
                    f = f.Replace(BunifuMaterialTextbox1.Text, "")
                    f = f.Replace("\", "")
                    f = f.Replace(" ", "")
                    FlatListBox1.AddItem(f)
                Next
            Else
                MessageBox.Show("This file does not exists!", "Blynt", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            If System.IO.File.Exists(BunifuMaterialTextbox1.Text + "\" + FlatListBox1.SelectedItem.ToString()) Then
                System.IO.File.Delete(BunifuMaterialTextbox1.Text + "\" + FlatListBox1.SelectedItem.ToString())
                MessageBox.Show("Succesfully deleted the selected file!", "Blynt", MessageBoxButtons.OK, MessageBoxIcon.Information)
                FlatListBox1.Clear()
                For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
                    f = f.Replace(BunifuMaterialTextbox1.Text, "")
                    f = f.Replace("\", "")
                    f = f.Replace(" ", "")
                    FlatListBox1.AddItem(f)
                Next
            Else
                MessageBox.Show("This file does not exists!", "Blynt", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

    Private Sub BunifuThinButton24_Click(sender As Object, e As EventArgs) Handles BunifuThinButton24.Click
        FlatListBox1.Clear()
        For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
            f = f.Replace(BunifuMaterialTextbox1.Text, "")
            f = f.Replace("\", "")
            f = f.Replace(" ", "")
            FlatListBox1.AddItem(f)
        Next
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        FlatLabel3.Text = "Current file:" + vbNewLine + CurrentFile
        If Not FlatListBox1.SelectedItem = Nothing Then
            CurrentFile = FlatListBox1.SelectedItem.ToString()
        Else
            CurrentFile = ""
        End If
        FlatLabel3.Text = "Current file:" + vbNewLine + CurrentFile
        If FlatListBox1.SelectedItem = Nothing Or Not System.IO.File.Exists(BunifuMaterialTextbox1.Text + "\" + CurrentFile) Then
            TabPage1.Enabled = False
            TabPage2.Enabled = False
            TabPage3.Enabled = False
            TabPage4.Enabled = False
            TabPage5.Enabled = False
        Else
            TabPage1.Enabled = True
            TabPage2.Enabled = True
            TabPage3.Enabled = True
            TabPage4.Enabled = True
            TabPage5.Enabled = True
        End If
        Dim Ast As Boolean = False
        If Not System.IO.File.Exists(BunifuMaterialTextbox1.Text + "\index.html") And Not System.IO.File.Exists(BunifuMaterialTextbox1.Text + "\index.php") Then
            BunifuThinButton25.Visible = False
        Else
            BunifuThinButton25.Visible = True
            Ast = True
        End If
        If Not Ast Then
            If Not System.IO.File.Exists(BunifuMaterialTextbox1.Text + "\index.php") Then
                BunifuThinButton25.Visible = False
            Else
                BunifuThinButton25.Visible = True
            End If
        End If
    End Sub

    Private Sub BunifuThinButton25_Click(sender As Object, e As EventArgs) Handles BunifuThinButton25.Click
        Debug.Show()
    End Sub

    Private Sub BunifuThinButton26_Click(sender As Object, e As EventArgs) Handles BunifuThinButton26.Click
        If BunifuMaterialTextbox1.Text.EndsWith("\") Then
            System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + CurrentFile, FlatTextBox1.Text)
            FlatListBox1.Clear()
            For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
                f = f.Replace(BunifuMaterialTextbox1.Text, "")
                f = f.Replace("\", "")
                f = f.Replace(" ", "")
                FlatListBox1.AddItem(f)
            Next
        Else
            System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile, FlatTextBox1.Text)
            FlatListBox1.Clear()
            For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
                f = f.Replace(BunifuMaterialTextbox1.Text, "")
                f = f.Replace("\", "")
                f = f.Replace(" ", "")
                FlatListBox1.AddItem(f)
            Next
        End If
    End Sub

    Private Sub DONOTTOUCH()
        If FirefoxMainTabControl1.SelectedIndex = 1 Then
            If Not CurrentFile = "" Then
                If CurrentFile.EndsWith(".html") Then
                    Me.FirefoxMainTabControl1.TabPages(1).Enabled = True
                ElseIf CurrentFile.EndsWith(".htm") Then
                    Me.FirefoxMainTabControl1.TabPages(1).Enabled = True
                ElseIf CurrentFile.EndsWith(".php") Then
                    Me.FirefoxMainTabControl1.TabPages(1).Enabled = True
                Else
                    Me.FirefoxMainTabControl1.TabPages(1).Enabled = False
                End If
            Else
                Me.FirefoxMainTabControl1.TabPages(1).Enabled = False
            End If
        ElseIf FirefoxMainTabControl1.SelectedIndex = 2 Then
            If Not CurrentFile = "" Then
                If CurrentFile.EndsWith(".php") Then
                    Me.FirefoxMainTabControl1.TabPages(2).Enabled = True
                Else
                    Me.FirefoxMainTabControl1.TabPages(2).Enabled = False
                End If
            Else
                Me.FirefoxMainTabControl1.TabPages(2).Enabled = False
            End If
        ElseIf FirefoxMainTabControl1.SelectedIndex = 3 Then
            If Not CurrentFile = "" Then
                If CurrentFile.EndsWith(".js") Then
                    Me.FirefoxMainTabControl1.TabPages(3).Enabled = True
                Else
                    Me.FirefoxMainTabControl1.TabPages(3).Enabled = False
                End If
            Else
                Me.FirefoxMainTabControl1.TabPages(3).Enabled = False
            End If
        ElseIf FirefoxMainTabControl1.SelectedIndex = 4 Then
            If Not CurrentFile = "" Then
                If CurrentFile.EndsWith(".css") Or CurrentFile.EndsWith(".htm") Or CurrentFile.EndsWith(".html") Or CurrentFile.EndsWith(".php") Then
                    Me.FirefoxMainTabControl1.TabPages(4).Enabled = True
                Else
                    Me.FirefoxMainTabControl1.TabPages(4).Enabled = False
                End If
            Else
                Me.FirefoxMainTabControl1.TabPages(4).Enabled = False
            End If
        End If
    End Sub

    Private Sub FirefoxMainTabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles FirefoxMainTabControl1.SelectedIndexChanged
        If FirefoxMainTabControl1.SelectedIndex = 1 Then
            If Me.FirefoxMainTabControl1.TabPages(1).Enabled Then
                If Not CurrentFile = "" Then
                    If BunifuMaterialTextbox1.Text.EndsWith("\") Then
                        If Not System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + CurrentFile).Contains("html") Then
                            If System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + CurrentFile) = "" Then
                                System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + CurrentFile, TextBox1.Text)
                                FlatTextBox1.Text = TextBox1.Text
                            Else
                                System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + CurrentFile, System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + CurrentFile) + vbNewLine + vbNewLine + TextBox1.Text)
                                FlatTextBox1.Text = System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + CurrentFile)
                            End If
                        End If
                        FlatTextBox1.Text = System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + CurrentFile)
                    Else
                        If Not System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile).Contains("html") Then
                            If System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile) = "" Then
                                System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile, TextBox1.Text)
                                FlatTextBox1.Text = TextBox1.Text
                            Else
                                System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile, System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile) + vbNewLine + vbNewLine + TextBox1.Text)
                                FlatTextBox1.Text = System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile)
                            End If
                        End If
                        FlatTextBox1.Text = System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile)
                    End If
                End If
            End If
        ElseIf FirefoxMainTabControl1.SelectedIndex = 2 Then
            If Me.FirefoxMainTabControl1.TabPages(2).Enabled Then
                If Not CurrentFile = "" Then
                    If BunifuMaterialTextbox1.Text.EndsWith("\") Then
                        If Not System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + CurrentFile).Contains("php") Then
                            If System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + CurrentFile) = "" Then
                                System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + CurrentFile, TextBox2.Text)
                                FlatTextBox2.Text = TextBox2.Text
                            Else
                                System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + CurrentFile, System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + CurrentFile) + vbNewLine + vbNewLine + TextBox2.Text)
                                FlatTextBox2.Text = System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + CurrentFile)
                            End If
                        End If
                        FlatTextBox2.Text = System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + CurrentFile)
                    Else
                        If Not System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile).Contains("php") Then
                            If System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile) = "" Then
                                System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile, TextBox2.Text)
                                FlatTextBox2.Text = TextBox2.Text
                            Else
                                System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile, System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile) + vbNewLine + vbNewLine + TextBox2.Text)
                                FlatTextBox2.Text = System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile)
                            End If
                        End If
                        FlatTextBox2.Text = System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile)
                    End If
                End If
            End If
        ElseIf FirefoxMainTabControl1.SelectedIndex = 3 Then
            If Me.FirefoxMainTabControl1.TabPages(3).Enabled Then
                If Not CurrentFile = "" Then
                    If BunifuMaterialTextbox1.Text.EndsWith("\") Then
                        FlatTextBox3.Text = System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + CurrentFile)
                    Else
                        FlatTextBox3.Text = System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile)
                    End If
                End If
            End If
        ElseIf FirefoxMainTabControl1.SelectedIndex = 4 Then
            If Me.FirefoxMainTabControl1.TabPages(4).Enabled Then
                If Not CurrentFile = "" Then
                    If BunifuMaterialTextbox1.Text.EndsWith("\") Then
                        FlatTextBox4.Text = System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + CurrentFile)
                    Else
                        FlatTextBox4.Text = System.IO.File.ReadAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile)
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub BunifuThinButton27_Click(sender As Object, e As EventArgs) Handles BunifuThinButton27.Click
        If BunifuMaterialTextbox1.Text.EndsWith("\") Then
            System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + CurrentFile, FlatTextBox2.Text)
            FlatListBox1.Clear()
            For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
                f = f.Replace(BunifuMaterialTextbox1.Text, "")
                f = f.Replace("\", "")
                f = f.Replace(" ", "")
                FlatListBox1.AddItem(f)
            Next
        Else
            System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile, FlatTextBox2.Text)
            FlatListBox1.Clear()
            For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
                f = f.Replace(BunifuMaterialTextbox1.Text, "")
                f = f.Replace("\", "")
                f = f.Replace(" ", "")
                FlatListBox1.AddItem(f)
            Next
        End If
    End Sub

    Private Sub BunifuThinButton29_Click(sender As Object, e As EventArgs) Handles BunifuThinButton29.Click
        If BunifuMaterialTextbox1.Text.EndsWith("\") Then
            System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + CurrentFile, FlatTextBox4.Text)
            FlatListBox1.Clear()
            For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
                f = f.Replace(BunifuMaterialTextbox1.Text, "")
                f = f.Replace("\", "")
                f = f.Replace(" ", "")
                FlatListBox1.AddItem(f)
            Next
        Else
            System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile, FlatTextBox4.Text)
            FlatListBox1.Clear()
            For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
                f = f.Replace(BunifuMaterialTextbox1.Text, "")
                f = f.Replace("\", "")
                f = f.Replace(" ", "")
                FlatListBox1.AddItem(f)
            Next
        End If
    End Sub

    Private Sub BunifuThinButton28_Click(sender As Object, e As EventArgs) Handles BunifuThinButton28.Click
        If BunifuMaterialTextbox1.Text.EndsWith("\") Then
            System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + CurrentFile, FlatTextBox3.Text)
            FlatListBox1.Clear()
            For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
                f = f.Replace(BunifuMaterialTextbox1.Text, "")
                f = f.Replace("\", "")
                f = f.Replace(" ", "")
                FlatListBox1.AddItem(f)
            Next
        Else
            System.IO.File.WriteAllText(BunifuMaterialTextbox1.Text + "\" + CurrentFile, FlatTextBox3.Text)
            FlatListBox1.Clear()
            For Each f As String In System.IO.Directory.GetFiles(BunifuMaterialTextbox1.Text)
                f = f.Replace(BunifuMaterialTextbox1.Text, "")
                f = f.Replace("\", "")
                f = f.Replace(" ", "")
                FlatListBox1.AddItem(f)
            Next
        End If
    End Sub

    Private Sub BunifuThinButton210_Click(sender As Object, e As EventArgs) Handles BunifuThinButton210.Click
        ParagraphText.Show()
    End Sub

    Public Sub AddToHead(ByVal TheText As Integer, ByVal Lines As String)
        If TheText = 0 Then
            ' HTML
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox1.Text
            Do Until TheBodyStr.Contains("<head")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox1.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "</head>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "</head>" + array2(1)
            FlatTextBox1.Text = Elaborated
        ElseIf TheText = 1 Then
            ' PHP
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox2.Text
            Do Until TheBodyStr.Contains("<head")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox2.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "</head>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "</head>" + array2(1)
            FlatTextBox2.Text = Elaborated
        ElseIf TheText = 2 Then
            ' JS
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox3.Text
            Do Until TheBodyStr.Contains("<head")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox3.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "</head>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "</head>" + array2(1)
            FlatTextBox3.Text = Elaborated
        ElseIf TheText = 3 Then
            ' CSS
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox4.Text
            Do Until TheBodyStr.Contains("<head")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox4.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "</head>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "</head>" + array2(1)
            FlatTextBox4.Text = Elaborated
        End If
    End Sub

    Public Sub AddToPHP(ByVal TheText As Integer, ByVal Lines As String)
        If TheText = 0 Then
            ' HTML
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox1.Text
            Do Until TheBodyStr.Contains("<?php")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox1.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "?>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "?>" + array2(1)
            FlatTextBox1.Text = Elaborated
        ElseIf TheText = 1 Then
            ' PHP
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox2.Text
            Do Until TheBodyStr.Contains("<?php")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox2.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "?>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "?>" + array2(1)
            FlatTextBox2.Text = Elaborated
        ElseIf TheText = 2 Then
            ' JS
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox3.Text
            Do Until TheBodyStr.Contains("<?php")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox3.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "?>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "?>" + array2(1)
            FlatTextBox3.Text = Elaborated
        ElseIf TheText = 3 Then
            ' CSS
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox4.Text
            Do Until TheBodyStr.Contains("<?php")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox4.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "?>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "?>" + array2(1)
            FlatTextBox4.Text = Elaborated
        End If
    End Sub

    Public Sub AddToBody(ByVal TheText As Integer, ByVal Lines As String)
        If TheText = 0 Then
            ' HTML
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox1.Text
            Do Until TheBodyStr.Contains("<body")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox1.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "</body>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "</body>" + array2(1)
            FlatTextBox1.Text = Elaborated
        ElseIf TheText = 1 Then
            ' PHP
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox2.Text
            Do Until TheBodyStr.Contains("<body")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox2.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "</body>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "</body>" + array2(1)
            FlatTextBox2.Text = Elaborated
        ElseIf TheText = 2 Then
            ' JS
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox3.Text
            Do Until TheBodyStr.Contains("<body")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox3.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "</body>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "</body>" + array2(1)
            FlatTextBox3.Text = Elaborated
        ElseIf TheText = 3 Then
            ' CSS
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox4.Text
            Do Until TheBodyStr.Contains("<body")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox4.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "</body>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "</body>" + array2(1)
            FlatTextBox4.Text = Elaborated
        End If
    End Sub

    Public Sub AddToStyle(ByVal TheText As Integer, ByVal Lines As String)
        If TheText = 0 Then
            ' HTML
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox1.Text
            Do Until TheBodyStr.Contains("<style")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox1.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "</style>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "</style>" + array2(1)
            FlatTextBox1.Text = Elaborated
        ElseIf TheText = 1 Then
            ' PHP
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox2.Text
            Do Until TheBodyStr.Contains("<style")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox2.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "</style>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "</style>" + array2(1)
            FlatTextBox2.Text = Elaborated
        ElseIf TheText = 2 Then
            ' JS
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox3.Text
            Do Until TheBodyStr.Contains("<style")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox3.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "</style>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "</style>" + array2(1)
            FlatTextBox3.Text = Elaborated
        ElseIf TheText = 3 Then
            ' CSS
            Dim TheBodyStr As String = ""
            Dim ll As Integer = 0
            Dim Asidin As New TextBox
            Asidin.Text = FlatTextBox4.Text
            Do Until TheBodyStr.Contains("<style")
                ll += 1
                Dim Line As String = Asidin.Lines(ll).ToString()
                TheBodyStr = Line
            Loop
            TheBodyStr = TheBodyStr.Replace(vbNewLine, "")
            Dim array1() As String = Split(FlatTextBox4.Text, TheBodyStr)
            Dim BeforeText As String = array1(0)
            Dim NextlyText As String = array1(1)
            Dim array2() As String = Split(NextlyText, "</style>")
            Dim Elaborated As String = ""
            Dim ToInsert As String = array2(0)
            ToInsert = ToInsert + Lines
            Elaborated = BeforeText + TheBodyStr + ToInsert + vbNewLine + "</style>" + array2(1)
            FlatTextBox4.Text = Elaborated
        End If
    End Sub

    Public Sub AddInitially(ByVal TheText As Integer, ByVal Lines As String)
        If TheText = 0 Then
            ' HTML
            Dim Currently As String = FlatTextBox1.Text
            FlatTextBox1.Text = Lines + vbNewLine + Currently
        ElseIf TheText = 1 Then
            ' PHP
            Dim Currently As String = FlatTextBox2.Text
            FlatTextBox2.Text = Lines + vbNewLine + Currently
        ElseIf TheText = 2 Then
            ' JS
            Dim Currently As String = FlatTextBox3.Text
            FlatTextBox3.Text = Lines + vbNewLine + Currently
        ElseIf TheText = 3 Then
            ' CSS
            Dim Currently As String = FlatTextBox4.Text
            FlatTextBox4.Text = Lines + vbNewLine + Currently
        End If
    End Sub

    Public Sub AddEndly(ByVal TheText As Integer, ByVal Lines As String)
        If TheText = 0 Then
            ' HTML
            Dim Currently As String = FlatTextBox1.Text
            FlatTextBox1.Text = Currently + vbNewLine + Lines
        ElseIf TheText = 1 Then
            ' PHP
            Dim Currently As String = FlatTextBox2.Text
            FlatTextBox2.Text = Currently + vbNewLine + Lines
        ElseIf TheText = 2 Then
            ' JS
            Dim Currently As String = FlatTextBox3.Text
            FlatTextBox3.Text = Currently + vbNewLine + Lines
        ElseIf TheText = 3 Then
            ' CSS
            Dim Currently As String = FlatTextBox4.Text
            FlatTextBox4.Text = Currently + vbNewLine + Lines
        End If
    End Sub

    Private Sub BunifuThinButton211_Click(sender As Object, e As EventArgs) Handles BunifuThinButton211.Click
        PageTitle.Show()
    End Sub

    Private Sub BunifuThinButton212_Click(sender As Object, e As EventArgs) Handles BunifuThinButton212.Click
        HighTexts.Show()
    End Sub

    Private Sub BunifuThinButton213_Click(sender As Object, e As EventArgs) Handles BunifuThinButton213.Click
        ItalicsText.Show()
    End Sub

    Private Sub BunifuThinButton214_Click(sender As Object, e As EventArgs) Handles BunifuThinButton214.Click
        StriketroughText.Show()
    End Sub

    Private Sub BunifuThinButton216_Click(sender As Object, e As EventArgs) Handles BunifuThinButton216.Click
        CodeComment.Show()
    End Sub

    Private Sub BunifuThinButton217_Click(sender As Object, e As EventArgs) Handles BunifuThinButton217.Click
        SmallText.Show()
    End Sub

    Private Sub BunifuThinButton218_Click(sender As Object, e As EventArgs) Handles BunifuThinButton218.Click
        AddToBody(0, "<br>")
    End Sub

    Private Sub BunifuThinButton219_Click(sender As Object, e As EventArgs) Handles BunifuThinButton219.Click
        BoldText.Show()
    End Sub

    Private Sub BunifuThinButton221_Click(sender As Object, e As EventArgs) Handles BunifuThinButton221.Click
        SuperscriptText.Show()
    End Sub

    Private Sub BunifuThinButton222_Click(sender As Object, e As EventArgs) Handles BunifuThinButton222.Click
        SubscriptText.Show()
    End Sub

    Private Sub BunifuThinButton215_Click(sender As Object, e As EventArgs) Handles BunifuThinButton215.Click
        CustomText.Show()
    End Sub

    Private Sub BunifuThinButton220_Click(sender As Object, e As EventArgs) Handles BunifuThinButton220.Click
        CenterText.Show()
    End Sub

    Private Sub BunifuThinButton223_Click(sender As Object, e As EventArgs) Handles BunifuThinButton223.Click
        UnderlineText.Show()
    End Sub

    Private Sub BunifuThinButton224_Click(sender As Object, e As EventArgs) Handles BunifuThinButton224.Click
        DescriptionList.Show()
    End Sub

    Private Sub BunifuThinButton225_Click(sender As Object, e As EventArgs) Handles BunifuThinButton225.Click
        OutputText.Show()
    End Sub

    Private Sub BunifuThinButton226_Click(sender As Object, e As EventArgs) Handles BunifuThinButton226.Click
        LinkReference.Show()
    End Sub

    Private Sub BunifuThinButton227_Click(sender As Object, e As EventArgs) Handles BunifuThinButton227.Click
        PageScript.Show()
    End Sub

    Private Sub BunifuThinButton228_Click(sender As Object, e As EventArgs) Handles BunifuThinButton228.Click
        BodyEvents.Show()
    End Sub

    Private Sub BunifuThinButton229_Click(sender As Object, e As EventArgs) Handles BunifuThinButton229.Click
        Abbreviatio.Show()
    End Sub

    Private Sub BunifuThinButton230_Click(sender As Object, e As EventArgs) Handles BunifuThinButton230.Click
        OrderedList.Show()
    End Sub

    Private Sub BunifuThinButton231_Click(sender As Object, e As EventArgs) Handles BunifuThinButton231.Click
        AddToBody(0, "<hr>")
    End Sub

    Private Sub BunifuThinButton232_Click(sender As Object, e As EventArgs) Handles BunifuThinButton232.Click
        ImportCSS.Show()
    End Sub

    Private Sub BunifuThinButton233_Click(sender As Object, e As EventArgs) Handles BunifuThinButton233.Click
        UnorderedList.Show()
    End Sub

    Private Sub BunifuThinButton234_Click(sender As Object, e As EventArgs) Handles BunifuThinButton234.Click
        AddTextbox.Show()
    End Sub

    Private Sub BunifuThinButton235_Click(sender As Object, e As EventArgs) Handles BunifuThinButton235.Click
        CustomSeparator.Show()
    End Sub

    Private Sub BunifuThinButton236_Click(sender As Object, e As EventArgs) Handles BunifuThinButton236.Click
        AddButton.Show()
    End Sub

    Private Sub BunifuThinButton237_Click(sender As Object, e As EventArgs) Handles BunifuThinButton237.Click
        CustomNavigation.Show()
    End Sub

    Private Sub BunifuThinButton238_Click(sender As Object, e As EventArgs) Handles BunifuThinButton238.Click
        CustomForm.Show()
    End Sub

    Private Sub BunifuThinButton239_Click(sender As Object, e As EventArgs) Handles BunifuThinButton239.Click
        AudioSource.Show()
    End Sub

    Private Sub BunifuThinButton240_Click(sender As Object, e As EventArgs) Handles BunifuThinButton240.Click
        ImageSource.Show()
    End Sub

    Private Sub BunifuThinButton241_Click(sender As Object, e As EventArgs) Handles BunifuThinButton241.Click
        CustomTable.Show()
    End Sub

    Private Sub BunifuThinButton242_Click(sender As Object, e As EventArgs) Handles BunifuThinButton242.Click
        ImportJS.Show()
    End Sub

    Private Sub BunifuThinButton243_Click(sender As Object, e As EventArgs) Handles BunifuThinButton243.Click
        AddToBody(2, "<script>")
    End Sub

    Private Sub BunifuThinButton244_Click(sender As Object, e As EventArgs) Handles BunifuThinButton244.Click
        AddToBody(2, "</script>")
    End Sub
End Class
