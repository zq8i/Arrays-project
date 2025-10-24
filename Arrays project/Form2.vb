Public Class Form2
    Dim arr(9), i, sum As Integer
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ProgressBar1.Minimum = 0
        ProgressBar1.Maximum = UBound(arr)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        For i = 0 To arr.Length - 1
            arr(i) = InputBox("Enter number " & i + 1)
            TextBox7.Text = TextBox7.Text & arr(i) & vbCrLf

            ProgressBar1.Value = i
            Label4.Text = i + 1

        Next

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Array.Sort(arr)
        For i = 0 To arr.Length - 1
            TextBox8.Text = TextBox8.Text & arr(i) & vbCrLf
        Next

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Array.Reverse(arr)
        For i = 0 To arr.Length - 1
            TextBox9.Text = TextBox9.Text & arr(i) & vbCrLf
        Next

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        TextBox1.Text = UBound(arr)

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim max As Integer = arr(0)
        For i = 1 To arr.Length - 1
            If max < arr(i) Then max = arr(i)
        Next
        TextBox4.Text = max
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        TextBox2.Text = LBound(arr)


    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim min As Integer = arr(0)
        For i = 1 To arr.Length - 1
            If min > arr(i) Then min = arr(i)
        Next
        TextBox5.Text = min
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        For i = 0 To arr.Length - 1
            sum = sum + arr(i)
        Next
        TextBox3.Text = sum
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim average As Single
        average = sum / arr.Length - 1
        TextBox6.Text = average

    End Sub

    Private Sub TextBox9_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click

    End Sub
End Class