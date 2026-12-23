Public Class AddSoldOutStockForm
    Private NewSoldOutStock As SoldOutStock
    Private Sub ConfirmNewSoldoutStockButton_Click(sender As System.Object, e As System.EventArgs) Handles ConfirmNewSoldoutStockButton.Click
        Dim numCount As Integer = 0
        Dim CostCount As Integer = 0

        For looper = 0 To RestockAmount.Text.Length - 1
            If InStr("1234567890", RestockAmount.Text(looper)) > 0 Then
                numCount += 1
            End If
        Next

        For looper = 0 To RestockCostBox.Text.Length - 1
            If InStr("1234567890.", RestockCostBox.Text(looper)) > 0 Then
                CostCount += 1
            End If
        Next

        If ProductIDBox.Text.Length > 5 Or ProductIDBox.Text.Length < 3 Then
            MsgBox("Invalid Product ID, Length must be < 5 and > 3")
        ElseIf numCount <> RestockAmount.Text.Length Or RestockAmount.Text.Length = 0 Then
            MsgBox("Invalid Restock Amount, must only include numbers")
        ElseIf CostCount <> RestockCostBox.Text.Length Or RestockCostBox.Text.Length = 0 Then
            MsgBox("Invalid Restock Cost, must only include numbers")
        Else
            Dim count As Integer = 0
            For looper = 0 To ProductIDBox.Text.Length - 1
                If InStr("`¬!£$%^&*()_+=-{}[]:@;'~~<>,.?/\|", ProductIDBox.Text(looper)) > 0 Then
                    count += 1
                End If
            Next
            If count > 0 Then
                MsgBox("Invalid Product ID, Must not include special characters")
            Else
                Form1.MySession.AddNewSoldOutStock(ProductIDBox.Text, ProductNameBox.Text, RestockCostBox.Text, RestockAmount.Text, SupplierBox.Text)
                If Form1.MySession.QuantShown = True Then
                    Form1.ReloadQuantChart()
                ElseIf Form1.MySession.PriceShown = True Then
                    Form1.ReloadPriceChart()
                End If
                Form1.MySession.FillDeleteProdCombo()
            End If
        End If

    End Sub
    Private Function ConfirmNewSoldOutStock() As SoldOutStock
        Return NewSoldOutStock
    End Function

    Private Sub AddSoldOutStockForm_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load

    End Sub
End Class 