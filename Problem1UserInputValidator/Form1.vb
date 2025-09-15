Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim age As Integer

        ' Clear previous messages
        lblResult.Text = ""

        Try
            ' Get the text from the TextBox and attempt to convert it to a number.
            ' This line can throw a FormatException if the input is not a number.
            age = Integer.Parse(txtAge.Text)

            ' Check for a negative age.
            If age < 0 Then
                ' Throw a custom exception to be caught below.
                Throw New ArgumentException("Age cannot be negative.")
            End If

            ' If no exception was thrown, the input is valid.
            lblResult.ForeColor = Color.Green
            lblResult.Text = "Age is valid: " & age.ToString()

        Catch ex As FormatException
            ' This block catches the error for non-numeric input.
            lblResult.ForeColor = Color.Red
            lblResult.Text = "Invalid input. Please enter a valid number."

        Catch ex As ArgumentException
            ' This block catches our custom error for negative age.
            lblResult.ForeColor = Color.Red
            lblResult.Text = ex.Message ' This will display "Age cannot be negative."

        Catch ex As Exception
            ' A generic catch for any other unexpected errors.
            lblResult.ForeColor = Color.Red
            lblResult.Text = "An unexpected error occurred: " & ex.Message

        End Try
    End Sub


End Class
