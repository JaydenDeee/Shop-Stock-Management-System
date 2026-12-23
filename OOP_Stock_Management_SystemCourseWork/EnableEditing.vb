Public Class EnableEditing

    Private Sub PasswordConfirmButton_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasswordConfirmButton.Click

        Dim validPassword As Boolean = False
        Dim validID As Boolean = False
        Form1.MySession.currentUser = EmployeeIDBox.Text
        If PasswordBox.Text = Form1.Password Then
            validPassword = True
        End If

        For looper = 0 To Form1.MySession.EmployeeID.Count - 1
            If EmployeeIDBox.Text = Form1.MySession.EmployeeID(looper) Then

                validID = True
            End If
        Next

        If validID = True And validPassword = True Then
            Form1.editing = True
            MsgBox("Editing Enabled")
            Me.Close()

            Dim PrintLine As String
            PrintLine = Form1.MySession.currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Signed In"
            IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", PrintLine & Environment.NewLine)

        End If
    End Sub

End Class