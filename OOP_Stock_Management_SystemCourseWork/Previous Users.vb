Public Class Previous_Users
    Structure PrevUser
        Dim tempEmpID As List(Of String)
        Dim tempdate As List(Of String)
        Dim tempAction As List(Of String)
    End Structure
    Private Sub Previous_Users_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        FileOpen(20, "C:\Users\jayde\OneDrive\Documents\Previous Users.txt", OpenMode.Input)
        Dim count As Integer
        Dim user As New PrevUser With {
     .tempEmpID = New List(Of String),
     .tempdate = New List(Of String),
     .tempAction = New List(Of String)
     }
        dgvPreviousUsers.Columns.Add("Column 1", "Employee ID")
        dgvPreviousUsers.Columns.Add("Column 2", "Day and Time")
        dgvPreviousUsers.Columns.Add("Column 3", "Action")
        Do Until EOF(20)
            count += 1
            Dim wholeline As String = LineInput(20)
            Dim tempSplit() As String = Split(wholeline, ",")

            user.tempEmpID.Add(tempSplit(0))
            user.tempdate.Add(tempSplit(1))
            user.tempAction.Add(tempSplit(2))


            Dim rowIndex As Integer = dgvPreviousUsers.Rows.Add()
            dgvPreviousUsers.Item(0, rowIndex).Value = user.tempEmpID(rowIndex)
            dgvPreviousUsers.Item(1, rowIndex).Value = user.tempdate(rowIndex)
            dgvPreviousUsers.Item(2, rowIndex).Value = user.tempAction(rowIndex)

        Loop
        FileClose(20)
    End Sub
End Class