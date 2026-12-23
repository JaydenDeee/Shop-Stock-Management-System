Public Class EditSoldOutStockForm
    Private CurrentSoldoutStock As SoldOutStock

    Sub DisplayEditSoldOutStockForm(ByRef inprod As SoldOutStock)
        CurrentSoldoutStock = inprod

        EditProductIDBox.Text = CurrentSoldoutStock.GetProdID
        EditProductNameBox.Text = CurrentSoldoutStock.GetProdName
        EditRestockCostBox.Text = CurrentSoldoutStock.GetRestockCost
        EditRestockAmountBox.Text = CurrentSoldoutStock.GetRestockAmount()
        EditSupplierBox.Text = CurrentSoldoutStock.GetSupplier()

    End Sub
    Private Sub ConfirmNewSoldoutStockButton_Click(sender As System.Object, e As System.EventArgs) Handles ConfirmNewSoldoutStockButton.Click

        Dim numCount As Integer = 0
        Dim CostCount As Integer = 0

        For looper = 0 To EditRestockAmountBox.Text.Length - 1
            If InStr("1234567890", EditRestockAmountBox.Text(looper)) > 0 Then
                numCount += 1
            End If
        Next

        For looper = 0 To EditRestockCostBox.Text.Length - 1
            If InStr("1234567890.", EditRestockCostBox.Text(looper)) > 0 Then
                CostCount += 1
            End If
        Next

        If EditProductIDBox.Text.Length > 5 Or EditProductIDBox.Text.Length < 3 Then
            MsgBox("Invalid Product ID, Length must be < 5 and > 3")
        ElseIf numCount <> EditRestockAmountBox.Text.Length Or EditRestockAmountBox.Text.Length = 0 Then
            MsgBox("Invalid Restock Amount, must only include numbers")
        ElseIf CostCount <> EditRestockCostBox.Text.Length Or EditRestockCostBox.Text.Length = 0 Then
            MsgBox("Invalid Restock Cost, must only include numbers")
        Else
            Dim count As Integer = 0
            For looper = 0 To EditProductIDBox.Text.Length - 1
                If InStr("`¬!£$%^&*()_+=-{}[]:@;'~~<>,.?/\|", EditProductIDBox.Text(looper)) > 0 Then
                    count += 1
                End If
            Next
            If count > 0 Then
                MsgBox("Invalid Product ID, Must not include special characters")
            Else
                CurrentSoldoutStock.SetProdID(EditProductIDBox.Text)
                CurrentSoldoutStock.SetProdName(EditProductNameBox.Text)
                CurrentSoldoutStock.SetRestockAmount(EditRestockAmountBox.Text)
                CurrentSoldoutStock.SetRestockPrice(EditRestockCostBox.Text)
                CurrentSoldoutStock.SetSupplier(EditSupplierBox.Text)

                Dim Print As String
                Print = Form1.MySession.currentUser & "," & Date.Now.ToString("dd/MM/yyyy HH:mm:ss") & "," & "Sold Out Product Edited"
                IO.File.AppendAllText("C:\Users\jayde\OneDrive\Documents\Previous Users.txt", Print & Environment.NewLine)

                If Form1.MySession.QuantShown = True Then
                    Form1.ReloadQuantChart()
                ElseIf Form1.MySession.PriceShown = True Then
                    Form1.ReloadPriceChart()
                End If
                Form1.MySession.FillDeleteProdCombo()
            End If
        End If

        Form1.dgvCurrentStock.Rows.Clear()
        Form1.MySession.FillSoldOutStock()
        Me.Close()
    End Sub

End Class