Public Class Form1
    Dim a(9), i, sum As Integer
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = UBound(a)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        For i = 0 To 9
            a(i) = InputBox("Enter number " & i + 1)
            ListBox1.Items.Add(a(i))
            ProgressBar1.Value = i
            Label4.Text = i + 1

        Next

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Array.Sort(a)
        For i = 0 To 9
            ListBox2.Items.Add(a(i))
        Next

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Array.Reverse(a)
        For i = 0 To 9
            ListBox3.Items.Add(a(i))
        Next

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        TextBox1.Text = UBound(a)

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim max As Integer = a(0)
        For i = 1 To 9
            If max < a(i) Then max = a(i)
        Next
        TextBox4.Text = max
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        TextBox2.Text = LBound(a)


    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim min As Integer = a(0)
        For i = 1 To 9
            If min > a(i) Then min = a(i)
        Next
        TextBox5.Text = min
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        For i = 0 To 9
            sum = sum + a(i)
        Next
        TextBox3.Text = sum
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim average As Single
        average = sum / 10
        TextBox6.Text = average

    End Sub

    Private Sub TextBox9_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Me.Hide()
        Form2.Show()

    End Sub
End Class